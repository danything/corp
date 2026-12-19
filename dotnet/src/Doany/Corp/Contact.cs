using System.Globalization;
using System.Text;
using System.Text.Json;
using System.Text.RegularExpressions;
using Microsoft.AspNetCore.WebUtilities;

namespace Doany.Corp;

public sealed record ContactInput(string Name, string Email, string Company, string Message, string Honeypot, string Token, Lang Lang);

/// <summary>JavaScript を使わない送信が失敗したときに、フォームに書き戻すもの</summary>
public sealed record FormState(string Error, ContactInput? Input, IReadOnlyList<string> Invalid);

/// <summary>問い合わせの設定 (環境変数)</summary>
/// <param name="WebhookUrl">hookshot の汎用 webhook (CONTACT_WEBHOOK_URL)。Twenty に記録できなかったときの送り先</param>
/// <param name="Twenty">Twenty の接続先。無ければ Twenty を使わず webhook に送る</param>
/// <param name="TurnstileSecret">Turnstile のシークレットキー (TURNSTILE_SECRET)</param>
public sealed record ContactEnv(string? WebhookUrl, TwentyEnv? Twenty, string? TurnstileSecret);

/// <summary>
/// POST /api/contact。問い合わせフォームを受け、Turnstile を確かめてから Twenty に記録する (Twenty.cs)。
/// 通知は Twenty のワークフローが Matrix (hookshot の webhook) へ送る。Twenty に記録できなかったとき (落ちている・設定が無い) は、
/// corp から hookshot へ直接送り、問い合わせを落とさない。
/// 受け付けるのは JSON と、フォームの送信そのもの (application/x-www-form-urlencoded) の 2 通り。
/// <list type="bullet">
/// <item>JSON で送られたか、Accept に application/json があれば JSON で返す ({ ok } か { ok: false, error, fields })。ページの JavaScript はこちら</item>
/// <item>それ以外 (JavaScript を使わないフォームの送信) は、成功なら完了のページへ 303、失敗ならフォームのページに入力とエラーを書き戻して返す</item>
/// </list>
/// 利用者の入力 (名前・メール・本文) はログに出さない
/// </summary>
public sealed partial class Contact(HttpClient client, ContactEnv env, RateLimiter limiter, TimeProvider time, ILogger logger)
{
    public static readonly string[] Fields = ["name", "email", "company", "message"];
    /// <summary>項目ごとの上限 (文字数)。名前・本文は必須</summary>
    public static readonly Dictionary<string, int> Limits = new() { ["name"] = 100, ["email"] = 254, ["company"] = 100, ["message"] = 5000 };
    /// <summary>受け付ける本文の大きさ (バイト)。上限いっぱいの入力でも収まる</summary>
    public const int MaxBodyBytes = 64 * 1024;
    /// <summary>ボット除けの見えない項目。人には見えないので、値があればボットとみなす</summary>
    public const string HoneypotField = "website";
    /// <summary>Turnstile のウィジェットがフォームに足す項目</summary>
    public const string TokenField = "cf-turnstile-response";
    public const string TurnstileVerifyUrl = "https://challenges.cloudflare.com/turnstile/v0/siteverify";

    static int Status(string error) => error switch
    {
        "invalid" or "turnstile" => 400,
        "rate_limited" => 429,
        "too_large" => 413,
        "unsupported" => 415,
        "unavailable" => 503,
        _ => 502, // send_failed
    };

    /// <summary>フォームの値を取り出す。文字列でない値は空とみなす</summary>
    public static ContactInput ParseInput(Func<string, string?> get)
    {
        string S(string key) => get(key) ?? "";
        return new(
            S("name").Trim(), S("email").Trim(), S("company").Trim(),
            Newlines().Replace(S("message"), "\n").Trim(),
            S(HoneypotField), S(TokenField), S("lang") == "en" ? Lang.En : Lang.Ja);
    }

    // 形だけを見る (@ の前後に空白と @ 以外があり、ドメインに . がある)。届くかどうかは返信で分かる
    [GeneratedRegex(@"^[^\s@]+@[^\s@]+\.[^\s@]+$")]
    private static partial Regex EmailPattern();

    [GeneratedRegex(@"\r\n?")]
    private static partial Regex Newlines();

    /// <summary>文字数 (サロゲートペアも 1 文字)</summary>
    static int Length(string s) => s.EnumerateRunes().Count();

    /// <summary>誤りのある項目を返す。空なら問題なし</summary>
    public static List<string> Validate(ContactInput input)
    {
        var invalid = new List<string>();
        if (input.Name == "" || Length(input.Name) > Limits["name"]) invalid.Add("name");
        if (input.Email == "" || Length(input.Email) > Limits["email"] || !EmailPattern().IsMatch(input.Email)) invalid.Add("email");
        if (Length(input.Company) > Limits["company"]) invalid.Add("company");
        if (input.Message == "" || Length(input.Message) > Limits["message"]) invalid.Add("message");
        return invalid;
    }

    public enum Verify { Ok, Rejected, Error }

    /// <summary>Turnstile のトークンを Cloudflare に確かめる</summary>
    public async Task<Verify> VerifyTurnstile(string token, string secret, string? ip, CancellationToken cancel)
    {
        var form = new List<KeyValuePair<string, string>> { new("secret", secret), new("response", token) };
        if (ip is not null) form.Add(new("remoteip", ip));
        try
        {
            using var timeout = CancellationTokenSource.CreateLinkedTokenSource(cancel);
            timeout.CancelAfter(TimeSpan.FromSeconds(10));
            using var res = await client.PostAsync(TurnstileVerifyUrl, new FormUrlEncodedContent(form), timeout.Token);
            if (!res.IsSuccessStatusCode) return Verify.Error;
            using var doc = await JsonDocument.ParseAsync(await res.Content.ReadAsStreamAsync(timeout.Token), cancellationToken: timeout.Token);
            return doc.RootElement.ValueKind == JsonValueKind.Object && doc.RootElement.TryGetProperty("success", out var s) && s.ValueKind == JsonValueKind.True
                ? Verify.Ok : Verify.Rejected;
        }
        catch (Exception e) when (e is HttpRequestException or JsonException or OperationCanceledException)
        {
            return Verify.Error;
        }
    }

    /// <summary>利用者の IP。前段の Cloudflare が付ける CF-Connecting-IP、無ければ X-Forwarded-For の先頭、無ければつないできた相手</summary>
    public static string? ClientIp(HttpContext http)
    {
        var h = http.Request.Headers;
        if (h["cf-connecting-ip"].ToString().Trim() is { Length: > 0 } cf) return cf;
        if (h["x-forwarded-for"].ToString().Split(',')[0].Trim() is { Length: > 0 } xff) return xff;
        return http.Connection.RemoteIpAddress?.ToString();
    }

    /// <summary>本文を読む。失敗したらエラーの名前を返す</summary>
    static async Task<(bool Json, Func<string, string?>? Get, string? Error)> ReadBody(HttpRequest req)
    {
        var type = (req.ContentType ?? "").Split(';')[0].Trim().ToLowerInvariant();
        if (req.ContentLength > MaxBodyBytes) return (false, null, "too_large");
        if (type is not ("application/json" or "application/x-www-form-urlencoded")) return (false, null, "unsupported");
        using var buffer = new MemoryStream();
        var chunk = new byte[8192];
        int n;
        while ((n = await req.Body.ReadAsync(chunk, req.HttpContext.RequestAborted)) > 0)
        {
            buffer.Write(chunk, 0, n);
            if (buffer.Length > MaxBodyBytes) return (false, null, "too_large");
        }
        var text = Encoding.UTF8.GetString(buffer.GetBuffer(), 0, (int)buffer.Length);
        if (type == "application/json")
        {
            try
            {
                using var doc = JsonDocument.Parse(text);
                if (doc.RootElement.ValueKind != JsonValueKind.Object) return (false, null, "invalid");
                var values = new Dictionary<string, string?>(StringComparer.Ordinal);
                foreach (var p in doc.RootElement.EnumerateObject())
                    values[p.Name] = p.Value.ValueKind == JsonValueKind.String ? p.Value.GetString() : null;
                return (true, k => values.GetValueOrDefault(k), null);
            }
            catch (JsonException)
            {
                return (false, null, "invalid");
            }
        }
        // URLSearchParams と同じく、同じ名前が並んだら最初の値
        var form = QueryHelpers.ParseQuery(text);
        return (false, k => form.TryGetValue(k, out var v) ? v[0] : null, null);
    }

    /// <summary>完了のページ</summary>
    public static string ThanksPath(Lang lang) => Langs.LocaleUrl("/contact/thanks/", lang);

    /// <param name="renderForm">JavaScript を使わない送信が失敗したときに返すページ (言語・書き戻すもの・状態コード)</param>
    public async Task Handle(HttpContext http, Func<Lang, FormState, int, Task> renderForm)
    {
        var req = http.Request;
        var res = http.Response;
        var (json, get, readError) = await ReadBody(req);
        var wantsJson = json || req.Headers.Accept.ToString().Contains("application/json", StringComparison.Ordinal);
        var input = get is null ? null : ParseInput(get);
        var lang = input?.Lang ?? Lang.Ja;

        Task Fail(string error, IReadOnlyList<string>? invalid = null)
        {
            invalid ??= [];
            if (!wantsJson) return renderForm(lang, new(error, input, invalid), Status(error));
            res.StatusCode = Status(error);
            var fields = invalid.Count > 0 ? $",\"fields\":[{string.Join(",", invalid.Select(f => $"\"{f}\""))}]" : "";
            return Json(res, $"{{\"ok\":false,\"error\":\"{error}\"{fields}}}");
        }
        Task Succeed()
        {
            if (wantsJson) return Json(res, "{\"ok\":true}");
            res.StatusCode = 303;
            res.Headers.Location = ThanksPath(lang);
            res.Headers.CacheControl = "no-store";
            return Task.CompletedTask;
        }

        if (input is null)
        {
            await Fail(readError ?? "invalid");
            return;
        }

        // ボット (見えない項目に値がある) には成功と同じ応答を返し、何も送らない
        if (input.Honeypot != "")
        {
            logger.LogInformation("contact: honeypot に値があったので捨てた");
            await Succeed();
            return;
        }

        var invalidFields = Validate(input);
        if (invalidFields.Count > 0)
        {
            await Fail("invalid", invalidFields);
            return;
        }
        if (input.Token == "" || input.Token.Length > 2048)
        {
            await Fail("turnstile");
            return;
        }

        if ((env.WebhookUrl is null && env.Twenty is null) || env.TurnstileSecret is null)
        {
            logger.LogError("contact: 送り先 (CONTACT_WEBHOOK_URL か TWENTY_API_KEY) か TURNSTILE_SECRET が設定されていない");
            await Fail("unavailable");
            return;
        }

        // 数えるのは形の整った送信だけ (入力の誤りを直して送り直す人を締め出さない)。
        // Turnstile の確認より前に数えて、Cloudflare への問い合わせも回数で抑える
        var ip = ClientIp(http);
        if (limiter.Take(ip ?? "unknown", time.GetUtcNow().ToUnixTimeMilliseconds()) is { } retryAfter)
        {
            logger.LogWarning("contact: 回数制限で断った");
            res.Headers.RetryAfter = retryAfter.ToString(CultureInfo.InvariantCulture);
            await Fail("rate_limited");
            return;
        }

        switch (await VerifyTurnstile(input.Token, env.TurnstileSecret, ip, http.RequestAborted))
        {
            case Verify.Error:
                logger.LogError("contact: Turnstile の確認に失敗した");
                await Fail("unavailable");
                return;
            case Verify.Rejected:
                logger.LogWarning("contact: Turnstile のトークンが通らなかった");
                await Fail("turnstile");
                return;
        }

        var text = ContactMarkdown.Build(input, ip);
        if (env.Twenty is { } twenty && await new Twenty(client, twenty, logger).Record(input, ip, text, http.RequestAborted))
        {
            logger.LogInformation("contact: Twenty に記録した ({Lang})", lang.Code());
            await Succeed();
            return;
        }
        // Twenty が無ければ webhook はある (上で確かめた)。ここで無いのは Twenty に記録できなかったとき
        if (env.WebhookUrl is null)
        {
            await Fail("send_failed");
            return;
        }

        // Twenty を使わないか、Twenty に記録できなかった。通知に直接送る
        var fallback = env.Twenty is not null ? $"{text}\n\n(Twenty に記録できなかったので、corp から直接送った)" : text;
        try
        {
            using var timeout = CancellationTokenSource.CreateLinkedTokenSource(http.RequestAborted);
            timeout.CancelAfter(TimeSpan.FromSeconds(10));
            using var content = new ByteArrayContent(JsonSerializer.SerializeToUtf8Bytes(new Webhook(fallback), ContactJson.Default.Webhook))
            {
                Headers = { ContentType = new("application/json") },
            };
            using var sent = await client.PostAsync(env.WebhookUrl, content, timeout.Token);
            if (!sent.IsSuccessStatusCode)
            {
                logger.LogError("contact: webhook が {Status} を返した", (int)sent.StatusCode);
                await Fail("send_failed");
                return;
            }
        }
        catch (Exception e) when (e is HttpRequestException or OperationCanceledException)
        {
            logger.LogError("contact: webhook に送れなかった ({Error})", e is OperationCanceledException ? "TimeoutError" : "TypeError");
            await Fail("send_failed");
            return;
        }
        logger.LogInformation("contact: 送信した ({Lang})", lang.Code());
        await Succeed();
    }

    static Task Json(HttpResponse res, string body)
    {
        res.ContentType = "application/json; charset=utf-8";
        res.Headers.CacheControl = "no-store";
        return res.WriteAsync(body);
    }
}

public sealed record Webhook(string Text);

[System.Text.Json.Serialization.JsonSourceGenerationOptions(PropertyNamingPolicy = System.Text.Json.Serialization.JsonKnownNamingPolicy.CamelCase)]
[System.Text.Json.Serialization.JsonSerializable(typeof(Webhook))]
public sealed partial class ContactJson : System.Text.Json.Serialization.JsonSerializerContext;
