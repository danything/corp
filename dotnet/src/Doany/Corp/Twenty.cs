using System.Text.Json;

namespace Doany.Corp;

/// <summary>Twenty の接続先 (TWENTY_URL・TWENTY_API_KEY・TWENTY_ASSIGNEE_ID)</summary>
public sealed record TwentyEnv(string Url, string ApiKey, string? AssigneeId);

/// <summary>
/// 問い合わせを Twenty (https://t.doany.io、家のクラスタの CRM) に記録する。GraphQL (/graphql) で次の順に作り、値はすべて変数で渡す。
/// <list type="number">
/// <item>人 (person): メールのアドレスで探し、無ければ作る (名前は firstName にまとめて入れる)</item>
/// <item>会社 (company): 会社・団体の欄が空でなければ、名前で探し、無ければ作る。空なら人の会社を使う</item>
/// <item>お問い合わせ (inquiry、Twenty に足した独自のオブジェクト): 入力そのものと、Matrix 向けの通知の文面</item>
/// <item>タスク (task) と、そのつながり (taskTarget: お問い合わせと人)</item>
/// </list>
/// 3 ができれば記録できたとみなす。Twenty のワークフロー「お問い合わせを Matrix に通知」が、inquiry が作られたのを受けて
/// 通知の文面を hookshot の webhook に送る。4 の失敗はログに残すだけにする。
/// API キーは Twenty のロール「corp のお問い合わせ」のもの。利用者の入力はログに出さない
/// </summary>
public sealed class Twenty(HttpClient http, TwentyEnv env, ILogger logger)
{
    sealed class TwentyException(string message) : Exception(message);

    /// <summary>ILIKE の % と _ と \ を文字どおりに比べるようにする</summary>
    public static string EscapeLike(string value) =>
        value.Replace("\\", "\\\\", StringComparison.Ordinal).Replace("%", "\\%", StringComparison.Ordinal).Replace("_", "\\_", StringComparison.Ordinal);

    async Task<JsonElement> Gql(string query, Action<Utf8JsonWriter> variables, CancellationToken cancel)
    {
        using var body = new MemoryStream();
        using (var w = new Utf8JsonWriter(body))
        {
            w.WriteStartObject();
            w.WriteString("query", query);
            w.WritePropertyName("variables");
            w.WriteStartObject();
            variables(w);
            w.WriteEndObject();
            w.WriteEndObject();
        }
        using var req = new HttpRequestMessage(HttpMethod.Post, new Uri(new Uri(env.Url), "/graphql"))
        {
            Content = new ByteArrayContent(body.ToArray()) { Headers = { ContentType = new("application/json") } },
        };
        req.Headers.Authorization = new("Bearer", env.ApiKey);
        using var timeout = CancellationTokenSource.CreateLinkedTokenSource(cancel);
        timeout.CancelAfter(TimeSpan.FromSeconds(10));
        HttpResponseMessage res;
        try
        {
            res = await http.SendAsync(req, timeout.Token);
        }
        catch (Exception e) when (e is HttpRequestException or OperationCanceledException)
        {
            throw new TwentyException(e is OperationCanceledException ? "TimeoutError" : "TypeError");
        }
        using (res)
        {
            if (!res.IsSuccessStatusCode) throw new TwentyException($"HTTP {(int)res.StatusCode}");
            JsonDocument? doc = null;
            try
            {
                doc = await JsonDocument.ParseAsync(await res.Content.ReadAsStreamAsync(timeout.Token), cancellationToken: timeout.Token);
            }
            catch (Exception e) when (e is JsonException or HttpRequestException or OperationCanceledException) { }
            using (doc)
            {
                var root = doc?.RootElement;
                var errors = root is { ValueKind: JsonValueKind.Object } r && r.TryGetProperty("errors", out var es) && es.ValueKind == JsonValueKind.Array ? es.GetArrayLength() : 0;
                // エラーの文面に入力が混ざることがあるので、件数だけ出す
                if (root is not { ValueKind: JsonValueKind.Object } o || !o.TryGetProperty("data", out var data) || data.ValueKind != JsonValueKind.Object || errors > 0)
                    throw new TwentyException($"GraphQL errors: {errors}");
                return data.Clone();
            }
        }
    }

    static string? FirstId(JsonElement data, string name, out string? companyId)
    {
        companyId = null;
        var edges = data.GetProperty(name).GetProperty("edges");
        if (edges.GetArrayLength() == 0) return null;
        var node = edges[0].GetProperty("node");
        if (node.TryGetProperty("companyId", out var c) && c.ValueKind == JsonValueKind.String) companyId = c.GetString();
        return node.GetProperty("id").GetString();
    }

    static string CreatedId(JsonElement data, string name) => data.GetProperty(name).GetProperty("id").GetString()!;

    /// <summary>記録する。お問い合わせ (inquiry) までできたら true</summary>
    public async Task<bool> Record(ContactInput input, string? ip, string notification, CancellationToken cancel)
    {
        var stage = "person";
        try
        {
            // 1. 人
            var found = await Gql("""
                query ($email: String!) {
                  people(filter: { emails: { primaryEmail: { ilike: $email } } }, first: 1) {
                    edges { node { id companyId } }
                  }
                }
                """, w => w.WriteString("email", EscapeLike(input.Email)), cancel);
            var personId = FirstId(found, "people", out var companyId);

            // 2. 会社 (人を作る前に決めて、新しい人はその会社に入れる)
            stage = "company";
            if (input.Company != "")
            {
                var companies = await Gql("""
                    query ($name: String!) {
                      companies(filter: { name: { ilike: $name } }, first: 1) {
                        edges { node { id } }
                      }
                    }
                    """, w => w.WriteString("name", EscapeLike(input.Company)), cancel);
                companyId = FirstId(companies, "companies", out _)
                    ?? CreatedId(await Gql("mutation ($data: CompanyCreateInput!) { createCompany(data: $data) { id } }",
                        w => Data(w, d => d.WriteString("name", input.Company)), cancel), "createCompany");
            }

            stage = "person";
            personId ??= CreatedId(await Gql("mutation ($data: PersonCreateInput!) { createPerson(data: $data) { id } }", w => Data(w, d =>
            {
                d.WriteStartObject("name");
                d.WriteString("firstName", input.Name);
                d.WriteString("lastName", "");
                d.WriteEndObject();
                d.WriteStartObject("emails");
                d.WriteString("primaryEmail", input.Email);
                d.WriteEndObject();
                if (companyId is not null) d.WriteString("companyId", companyId);
            }), cancel), "createPerson");

            // 3. お問い合わせ
            stage = "inquiry";
            var inquiryId = CreatedId(await Gql("mutation ($data: InquiryCreateInput!) { createInquiry(data: $data) { id } }", w => Data(w, d =>
            {
                d.WriteString("name", input.Name);
                d.WriteStartObject("email");
                d.WriteString("primaryEmail", input.Email);
                d.WriteEndObject();
                d.WriteString("companyName", input.Company);
                d.WriteString("message", input.Message);
                d.WriteString("lang", input.Lang == Lang.En ? "EN" : "JA");
                d.WriteString("ip", ip ?? "");
                d.WriteString("notification", notification);
                d.WriteString("personId", personId);
                if (companyId is not null) d.WriteString("companyId", companyId);
            }), cancel), "createInquiry");

            // 4. タスク
            try
            {
                var taskId = CreatedId(await Gql("mutation ($data: TaskCreateInput!) { createTask(data: $data) { id } }", w => Data(w, d =>
                {
                    d.WriteString("title", $"お問い合わせに返信する: {input.Name}");
                    d.WriteString("status", "TODO");
                    d.WriteStartObject("bodyV2");
                    d.WriteString("markdown", "doany.io のお問い合わせフォームから届いた。中身はつながっている「お問い合わせ」を見る。");
                    d.WriteEndObject();
                    if (env.AssigneeId is { } a) d.WriteString("assigneeId", a);
                }), cancel), "createTask");
                await Gql("mutation ($data: [TaskTargetCreateInput!]!) { createTaskTargets(data: $data) { id } }", w =>
                {
                    w.WriteStartArray("data");
                    w.WriteStartObject();
                    w.WriteString("taskId", taskId);
                    w.WriteString("targetInquiryId", inquiryId);
                    w.WriteEndObject();
                    w.WriteStartObject();
                    w.WriteString("taskId", taskId);
                    w.WriteString("targetPersonId", personId);
                    w.WriteEndObject();
                    w.WriteEndArray();
                }, cancel);
            }
            catch (Exception e) when (e is TwentyException or KeyNotFoundException or InvalidOperationException)
            {
                logger.LogWarning("contact: Twenty にタスクを作れなかった ({Error})", e is TwentyException ? e.Message : "error");
            }
            return true;
        }
        catch (Exception e) when (e is TwentyException or KeyNotFoundException or InvalidOperationException)
        {
            logger.LogError("contact: Twenty に記録できなかった ({Stage}: {Error})", stage, e is TwentyException ? e.Message : "error");
            return false;
        }
    }

    static void Data(Utf8JsonWriter w, Action<Utf8JsonWriter> fields)
    {
        w.WriteStartObject("data");
        fields(w);
        w.WriteEndObject();
    }
}
