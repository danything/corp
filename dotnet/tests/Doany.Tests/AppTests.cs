using System.Net;
using System.Text;
using System.Text.Json;
using System.Text.RegularExpressions;
using Doany.Corp;
using Microsoft.AspNetCore.Builder;

namespace Doany.Tests;

/// <summary>
/// アプリ全体 (問い合わせ・転送・配信)。本物の Kestrel を空いているポートで立てて叩き、外への HTTP (Turnstile・Twenty・webhook) は差し替える。
/// ページは本物の wwwroot から描く (Blades の CSS は Dockerfile が置くので、テストは Docker の test の段で動かす)
/// </summary>
[TestClass]
public sealed partial class AppTests
{
    const string WebhookUrl = "https://m.example/webhook/abc";
    const string TwentyGraphql = "http://twenty.test:3000/graphql";

    public TestContext TestContext { get; set; } = null!;

    /// <summary>外への HTTP の受け手。呼ばれた順に (URL・本文) を残す</summary>
    sealed class Fake : HttpMessageHandler
    {
        public readonly List<(string Url, string Body)> Calls = [];
        public object TurnstileResult = new { success = true };
        public HttpStatusCode WebhookStatus = HttpStatusCode.OK;
        public bool TwentyUp = true;

        protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
        {
            var url = request.RequestUri!.ToString();
            var body = request.Content is null ? "" : await request.Content.ReadAsStringAsync(cancellationToken);
            lock (Calls) Calls.Add((url, body));
            if (url == Contact.TurnstileVerifyUrl)
            {
                if (TurnstileResult is Exception e) throw e;
                return Json(JsonSerializer.Serialize(TurnstileResult));
            }
            if (url == WebhookUrl) return new(WebhookStatus);
            if (url == TwentyGraphql)
            {
                if (!TwentyUp) return new(HttpStatusCode.ServiceUnavailable);
                // 人も会社も見つからない Twenty。作れば ID を返す
                var query = JsonDocument.Parse(body).RootElement.GetProperty("query").GetString()!;
                var op = Operation().Match(query).Groups[1].Value;
                var data = op is "people" or "companies" ? """{"edges":[]}""" : $$"""{"id":"{{op}}-id"}""";
                return Json("{\"data\":{\"" + op + "\":" + data + "}}");
            }
            throw new InvalidOperationException($"unexpected {url}");
        }

        static HttpResponseMessage Json(string json) => new(HttpStatusCode.OK) { Content = new StringContent(json, Encoding.UTF8, "application/json") };
    }

    [GeneratedRegex(@"(?:query|mutation)[^{]*\{\s*(\w+)")]
    private static partial Regex Operation();

    static readonly string WebRoot = FindWebRoot();

    static string FindWebRoot()
    {
        for (var dir = new DirectoryInfo(AppContext.BaseDirectory); dir is not null; dir = dir.Parent)
        {
            var root = Path.Combine(dir.FullName, "src", "Doany", "wwwroot");
            if (Directory.Exists(root)) return root;
        }
        throw new DirectoryNotFoundException("src/Doany/wwwroot");
    }

    readonly Fake fake = new();
    readonly List<WebApplication> apps = [];

    [TestCleanup]
    public async Task Stop()
    {
        foreach (var app in apps) await app.DisposeAsync();
    }

    async Task<HttpClient> Start(ContactEnv? env = null)
    {
        var app = await App.Build(new Settings
        {
            Urls = "http://127.0.0.1:0",
            WebRoot = WebRoot,
            Handler = fake,
            Contact = env ?? new(WebhookUrl, null, "secret"),
        });
        await app.StartAsync(TestContext.CancellationToken);
        apps.Add(app);
        return new HttpClient(new SocketsHttpHandler { AllowAutoRedirect = false, AutomaticDecompression = DecompressionMethods.None }) { BaseAddress = new Uri(app.Urls.First()) };
    }

    static readonly TwentyEnv TwentyEnv = new("http://twenty.test:3000", "key", null);

    static Dictionary<string, string> Valid(params (string Key, string Value)[] changes)
    {
        var d = new Dictionary<string, string>
        {
            ["name"] = "山田 太郎",
            ["email"] = "taro@example.com",
            ["company"] = "",
            ["message"] = "見積もりをお願いします。",
            ["website"] = "",
            ["cf-turnstile-response"] = "token",
            ["lang"] = "ja",
        };
        foreach (var (k, v) in changes) d[k] = v;
        return d;
    }

    Task<HttpResponseMessage> PostJson(HttpClient http, object body, params (string Name, string Value)[] headers) =>
        Send(http, new StringContent(JsonSerializer.Serialize(body), Encoding.UTF8, "application/json"), headers);

    Task<HttpResponseMessage> PostForm(HttpClient http, Dictionary<string, string> body, params (string Name, string Value)[] headers) =>
        Send(http, new FormUrlEncodedContent(body), headers);

    Task<HttpResponseMessage> Send(HttpClient http, HttpContent content, (string Name, string Value)[] headers)
    {
        var req = new HttpRequestMessage(HttpMethod.Post, "/api/contact") { Content = content };
        foreach (var (name, value) in headers) req.Headers.TryAddWithoutValidation(name, value);
        return http.SendAsync(req, TestContext.CancellationToken);
    }

    async Task<string> Text(HttpResponseMessage res) => await res.Content.ReadAsStringAsync(TestContext.CancellationToken);

    List<string> Urls() => [.. fake.Calls.Select(c => c.Url)];

    [TestMethod]
    public async Task 正しい送信はTurnstileを確かめてwebhookに送る()
    {
        using var http = await Start();
        using var res = await PostJson(http, Valid(), ("CF-Connecting-IP", "203.0.113.5"));
        Assert.AreEqual(HttpStatusCode.OK, res.StatusCode);
        Assert.AreEqual("""{"ok":true}""", await Text(res));
        Assert.AreSequenceEqual(new[] { Contact.TurnstileVerifyUrl, WebhookUrl }, Urls());
        var verify = Microsoft.AspNetCore.WebUtilities.QueryHelpers.ParseQuery(fake.Calls[0].Body);
        Assert.AreEqual("secret", verify["secret"].ToString());
        Assert.AreEqual("token", verify["response"].ToString());
        Assert.AreEqual("203.0.113.5", verify["remoteip"].ToString());
        using var payload = JsonDocument.Parse(fake.Calls[1].Body);
        Assert.AreSequenceEqual(new[] { "text" }, payload.RootElement.EnumerateObject().Select(p => p.Name).ToArray());
        var text = payload.RootElement.GetProperty("text").GetString()!;
        Assert.Contains("`山田 太郎`", text);
        Assert.Contains("```\n見積もりをお願いします。\n```", text);
    }

    [TestMethod]
    public async Task webhookへの本文は入力のMarkdownを崩してある()
    {
        using var http = await Start();
        using var _ = await PostJson(http, Valid(("name", "**緊急** [こちら](https://evil.example) @room")));
        var text = JsonDocument.Parse(fake.Calls[1].Body).RootElement.GetProperty("text").GetString()!;
        Assert.Contains("`**緊急** [こちら](https://evil.example) @\u200Broom`", text);
        Assert.DoesNotContain("@room", text);
    }

    [TestMethod]
    public async Task 入力の誤りは400と項目名()
    {
        using var http = await Start();
        using var res = await PostJson(http, Valid(("name", ""), ("email", "not-an-email"), ("message", new string('あ', 5001))));
        Assert.AreEqual(HttpStatusCode.BadRequest, res.StatusCode);
        Assert.AreEqual("""{"ok":false,"error":"invalid","fields":["name","email","message"]}""", await Text(res));
        Assert.IsEmpty(fake.Calls);
    }

    [TestMethod]
    public async Task トークンが無ければ400()
    {
        using var http = await Start();
        using var res = await PostJson(http, Valid(("cf-turnstile-response", "")));
        Assert.AreEqual(HttpStatusCode.BadRequest, res.StatusCode);
        Assert.AreEqual("""{"ok":false,"error":"turnstile"}""", await Text(res));
        Assert.IsEmpty(fake.Calls);
    }

    [TestMethod]
    public async Task Turnstileに断られたら送らない()
    {
        fake.TurnstileResult = new Dictionary<string, object> { ["success"] = false, ["error-codes"] = new[] { "invalid-input-response" } };
        using var http = await Start();
        using var res = await PostJson(http, Valid());
        Assert.AreEqual(HttpStatusCode.BadRequest, res.StatusCode);
        Assert.AreEqual("""{"ok":false,"error":"turnstile"}""", await Text(res));
        Assert.AreSequenceEqual(new[] { Contact.TurnstileVerifyUrl }, Urls());
    }

    [TestMethod]
    public async Task Turnstileに問い合わせられなければ503()
    {
        fake.TurnstileResult = new HttpRequestException("network");
        using var http = await Start();
        using var res = await PostJson(http, Valid());
        Assert.AreEqual(HttpStatusCode.ServiceUnavailable, res.StatusCode);
        Assert.AreSequenceEqual(new[] { Contact.TurnstileVerifyUrl }, Urls());
    }

    [TestMethod]
    public async Task 見えない項目に値があれば成功を装って何も送らない()
    {
        using var http = await Start();
        using var res = await PostJson(http, Valid(("website", "https://spam.example")));
        Assert.AreEqual(HttpStatusCode.OK, res.StatusCode);
        Assert.AreEqual("""{"ok":true}""", await Text(res));
        Assert.IsEmpty(fake.Calls);
    }

    [TestMethod]
    public async Task IPごとに1時間5回まで()
    {
        using var http = await Start();
        for (var i = 0; i < 5; i++)
        {
            using var ok = await PostJson(http, Valid(), ("X-Forwarded-For", "198.51.100.7, 10.0.0.1"));
            Assert.AreEqual(HttpStatusCode.OK, ok.StatusCode);
        }
        using var res = await PostJson(http, Valid(), ("X-Forwarded-For", "198.51.100.7, 10.0.0.1"));
        Assert.AreEqual(HttpStatusCode.TooManyRequests, res.StatusCode);
        Assert.IsGreaterThan(0, int.Parse(res.Headers.GetValues("Retry-After").Single(), System.Globalization.CultureInfo.InvariantCulture));
        Assert.AreEqual("""{"ok":false,"error":"rate_limited"}""", await Text(res));
        using var other = await PostJson(http, Valid(), ("X-Forwarded-For", "198.51.100.8"));
        Assert.AreEqual(HttpStatusCode.OK, other.StatusCode);
    }

    [TestMethod]
    public async Task webhookが失敗したら502()
    {
        fake.WebhookStatus = HttpStatusCode.InternalServerError;
        using var http = await Start();
        using var res = await PostJson(http, Valid());
        Assert.AreEqual(HttpStatusCode.BadGateway, res.StatusCode);
        Assert.AreEqual("""{"ok":false,"error":"send_failed"}""", await Text(res));
    }

    [TestMethod]
    public async Task Twentyに記録したらwebhookには送らない()
    {
        using var http = await Start(new(WebhookUrl, TwentyEnv, "secret"));
        using var res = await PostJson(http, Valid(), ("CF-Connecting-IP", "203.0.113.5"));
        Assert.AreEqual(HttpStatusCode.OK, res.StatusCode);
        var urls = Urls();
        Assert.AreEqual(Contact.TurnstileVerifyUrl, urls[0]);
        Assert.IsTrue(urls.Skip(1).All(u => u == TwentyGraphql));
        // お問い合わせには、webhook に送っていたのと同じ無害にした文面を入れる
        var inquiry = fake.Calls.Where(c => c.Url == TwentyGraphql).Select(c => JsonDocument.Parse(c.Body).RootElement)
            .Single(b => b.GetProperty("query").GetString()!.Contains("createInquiry", StringComparison.Ordinal))
            .GetProperty("variables").GetProperty("data");
        Assert.Contains("`山田 太郎`", inquiry.GetProperty("notification").GetString()!);
        Assert.AreEqual("203.0.113.5", inquiry.GetProperty("ip").GetString());
    }

    [TestMethod]
    public async Task Twentyが落ちていたらwebhookに直接送る()
    {
        fake.TwentyUp = false;
        using var http = await Start(new(WebhookUrl, TwentyEnv, "secret"));
        using var res = await PostJson(http, Valid());
        Assert.AreEqual(HttpStatusCode.OK, res.StatusCode);
        Assert.AreEqual(WebhookUrl, fake.Calls[^1].Url);
        var text = JsonDocument.Parse(fake.Calls[^1].Body).RootElement.GetProperty("text").GetString()!;
        Assert.Contains("`山田 太郎`", text);
        Assert.Contains("Twenty に記録できなかった", text);
    }

    [TestMethod]
    public async Task Twentyが落ちていてwebhookも無ければ502()
    {
        fake.TwentyUp = false;
        using var http = await Start(new(null, TwentyEnv, "secret"));
        using var res = await PostJson(http, Valid());
        Assert.AreEqual(HttpStatusCode.BadGateway, res.StatusCode);
    }

    [TestMethod]
    public async Task webhookが無くてもTwentyがあれば受け付ける()
    {
        using var http = await Start(new(null, TwentyEnv, "secret"));
        using var res = await PostJson(http, Valid());
        Assert.AreEqual(HttpStatusCode.OK, res.StatusCode);
    }

    [TestMethod]
    public async Task 設定が無ければ503()
    {
        using var http = await Start(new(WebhookUrl, null, null));
        using var res = await PostJson(http, Valid());
        Assert.AreEqual(HttpStatusCode.ServiceUnavailable, res.StatusCode);
        Assert.IsEmpty(fake.Calls);
    }

    [TestMethod]
    public async Task JSONでもフォームでもない送信は415で壊れたJSONは400()
    {
        using var http = await Start();
        using var plain = await Send(http, new StringContent("hello", Encoding.UTF8, "text/plain"), []);
        Assert.AreEqual(HttpStatusCode.UnsupportedMediaType, plain.StatusCode);
        using var broken = await Send(http, new StringContent("{", Encoding.UTF8, "application/json"), []);
        Assert.AreEqual(HttpStatusCode.BadRequest, broken.StatusCode);
    }

    [TestMethod]
    public async Task 大きすぎる本文は413()
    {
        using var http = await Start();
        using var res = await PostJson(http, Valid(("message", new string('a', 70_000))));
        Assert.AreEqual(HttpStatusCode.RequestEntityTooLarge, res.StatusCode);
    }

    [TestMethod]
    public async Task 問い合わせのGETは405()
    {
        using var http = await Start();
        using var res = await http.GetAsync("/api/contact", TestContext.CancellationToken);
        Assert.AreEqual(HttpStatusCode.MethodNotAllowed, res.StatusCode);
        Assert.AreEqual("POST", string.Join(",", res.Content.Headers.Allow));
    }

    [TestMethod]
    public async Task フォームの送信が成功したら完了のページへ303()
    {
        using var http = await Start();
        using var res = await PostForm(http, Valid());
        Assert.AreEqual(HttpStatusCode.SeeOther, res.StatusCode);
        Assert.AreEqual("/contact/thanks/", res.Headers.Location!.OriginalString);
        using var en = await PostForm(http, Valid(("lang", "en")));
        Assert.AreEqual("/en/contact/thanks/", en.Headers.Location!.OriginalString);
    }

    [TestMethod]
    public async Task フォームの送信が失敗したらフォームに入力とエラーを書き戻す()
    {
        using var http = await Start();
        using var res = await PostForm(http, Valid(("lang", "en"), ("email", "bad"), ("name", "\"><script>alert(1)</script>"), ("message", "</textarea><b>x</b>")));
        Assert.AreEqual(HttpStatusCode.BadRequest, res.StatusCode);
        Assert.AreEqual("text/html", res.Content.Headers.ContentType!.MediaType);
        var html = await Text(res);
        Assert.Contains("<html lang=\"en\"", html);
        Assert.MatchesRegex(new Regex("data-contact-status[^>]*>Check the highlighted fields"), html);
        Assert.DoesNotMatchRegex(new Regex("data-contact-status[^>]*hidden"), html);
        Assert.Contains("name=\"email\" type=\"email\" autocomplete=\"email\" required=\"required\" maxlength=\"254\" value=\"bad\" aria-invalid=\"true\" aria-describedby=\"email-error\"", html);
        // 値は逃がす
        Assert.Contains("value=\"&quot;&gt;&lt;script&gt;alert(1)&lt;/script&gt;\"", html);
        Assert.Contains("&lt;/textarea&gt;&lt;b&gt;x&lt;/b&gt;</textarea>", html);
    }

    [TestMethod]
    public async Task AcceptがJSONならフォームの送信でもJSONで返す()
    {
        using var http = await Start();
        using var res = await PostForm(http, Valid(("cf-turnstile-response", "")), ("Accept", "application/json"));
        Assert.AreEqual(HttpStatusCode.BadRequest, res.StatusCode);
        Assert.AreEqual("""{"ok":false,"error":"turnstile"}""", await Text(res));
    }

    async Task<HttpResponseMessage> Get(HttpClient http, string path, params (string Name, string Value)[] headers)
    {
        var req = new HttpRequestMessage(HttpMethod.Get, path);
        foreach (var (name, value) in headers) req.Headers.TryAddWithoutValidation(name, value);
        return await http.SendAsync(req, TestContext.CancellationToken);
    }

    [TestMethod]
    public async Task トップと英語版を返す()
    {
        using var http = await Start();
        using var res = await Get(http, "/");
        Assert.AreEqual(HttpStatusCode.OK, res.StatusCode);
        Assert.AreEqual("text/html", res.Content.Headers.ContentType!.MediaType);
        Assert.AreEqual("public, max-age=0, must-revalidate", res.Headers.NonValidated["Cache-Control"].ToString());
        Assert.AreEqual("nosniff", res.Headers.GetValues("X-Content-Type-Options").Single());
        Assert.Contains("<html lang=\"ja\"", await Text(res));
        using var en = await Get(http, "/en/");
        Assert.Contains("<html lang=\"en\"", await Text(en));
    }

    [TestMethod]
    public async Task brを受け付けるならbrで返す()
    {
        using var http = await Start();
        using var res = await Get(http, "/", ("Accept-Encoding", "gzip, br"));
        Assert.AreEqual("br", res.Content.Headers.ContentEncoding.Single());
        Assert.AreEqual("text/html", res.Content.Headers.ContentType!.MediaType);
    }

    [TestMethod]
    public async Task 組んだ資産は長期キャッシュ()
    {
        using var http = await Start();
        var css = Regex.Match(await Text(await Get(http, "/")), "/assets/site\\.[^\"]+\\.css").Value;
        using var res = await Get(http, css);
        Assert.AreEqual(HttpStatusCode.OK, res.StatusCode);
        Assert.Contains("immutable", res.Headers.NonValidated["Cache-Control"].ToString());
        Assert.AreEqual("text/css", res.Content.Headers.ContentType!.MediaType);
    }

    [TestMethod]
    [DataRow("/posts/renewal/?utm=x", "https://b.doany.io/posts/renewal/?utm=x")]
    [DataRow("/about/", "https://b.doany.io/about/")]
    [DataRow("/%E3%81%82/", "https://b.doany.io/%E3%81%82/")]
    [DataRow("/contact", "/contact/")]
    [DataRow("/works?a=1", "/works/?a=1")]
    [DataRow("/en", "/en/")]
    [DataRow("/business", "/#business")]
    [DataRow("/business/?q=1", "/?q=1#business")]
    [DataRow("/en/business/", "/en/#business")]
    public async Task 転送(string path, string location)
    {
        using var http = await Start();
        using var res = await Get(http, path);
        Assert.AreEqual(HttpStatusCode.MovedPermanently, res.StatusCode);
        Assert.AreEqual(location, res.Headers.Location!.OriginalString);
    }

    [TestMethod]
    public async Task HEADは本文なしで長さだけ()
    {
        using var http = await Start();
        using var get = await Get(http, "/robots.txt");
        var length = (await get.Content.ReadAsByteArrayAsync(TestContext.CancellationToken)).Length;
        using var res = await http.SendAsync(new HttpRequestMessage(HttpMethod.Head, "/robots.txt"), TestContext.CancellationToken);
        Assert.AreEqual(HttpStatusCode.OK, res.StatusCode);
        Assert.AreEqual(length, res.Content.Headers.ContentLength);
        Assert.IsEmpty(await res.Content.ReadAsByteArrayAsync(TestContext.CancellationToken));
    }

    [TestMethod]
    public async Task GETとHEAD以外は405で知らないAPIは404()
    {
        using var http = await Start();
        using var post = await http.PostAsync("/", null, TestContext.CancellationToken);
        Assert.AreEqual(HttpStatusCode.MethodNotAllowed, post.StatusCode);
        Assert.AreEqual("GET, HEAD", string.Join(", ", post.Content.Headers.Allow));
        using var api = await Get(http, "/api/nope");
        Assert.AreEqual(HttpStatusCode.NotFound, api.StatusCode);
        Assert.AreEqual("""{"ok":false,"error":"not_found"}""", await Text(api));
    }

    [TestMethod]
    public async Task トップは英語を好む人を英語版へ302()
    {
        using var http = await Start();
        using var res = await Get(http, "/?from=card", ("Accept-Language", "en-US,en;q=0.9"));
        Assert.AreEqual(HttpStatusCode.Found, res.StatusCode);
        Assert.AreEqual("/en/?from=card", res.Headers.Location!.OriginalString);
        CollectionAssert.IsSubsetOf(new[] { "Accept-Language", "Cookie" }, res.Headers.Vary.ToArray());
    }

    [TestMethod]
    [DataRow("Accept-Language", "ja", null, null)]
    [DataRow(null, null, null, null)]
    [DataRow("Accept-Language", "en-US", "Cookie", "lang=ja")]
    public async Task トップは日本語を選んだ人には日本語を返す(string? h1, string? v1, string? h2, string? v2)
    {
        using var http = await Start();
        (string, string)[] headers = [.. new[] { (h1, v1), (h2, v2) }.Where(h => h.Item1 is not null).Select(h => (h.Item1!, h.Item2!))];
        using var res = await Get(http, "/", headers);
        Assert.AreEqual(HttpStatusCode.OK, res.StatusCode);
        CollectionAssert.IsSubsetOf(new[] { "Accept-Encoding", "Accept-Language", "Cookie" }, res.Headers.Vary.ToArray());
    }

    [TestMethod]
    public async Task 言語の振り分けはトップだけ()
    {
        using var http = await Start();
        using var res = await Get(http, "/contact/", ("Accept-Language", "en-US"));
        Assert.AreEqual(HttpStatusCode.OK, res.StatusCode);
    }

    [TestMethod]
    public async Task healthzは200()
    {
        using var http = await Start();
        using var res = await Get(http, "/healthz");
        Assert.AreEqual(HttpStatusCode.OK, res.StatusCode);
        Assert.AreEqual("ok\n", await Text(res));
    }

    [TestMethod]
    public async Task サイトマップは日本語版と英語版を対にする()
    {
        using var http = await Start();
        var xml = await Text(await Get(http, "/sitemap-0.xml"));
        Assert.Contains("<loc>https://doany.io/en/works/</loc><xhtml:link rel=\"alternate\" hreflang=\"ja\" href=\"https://doany.io/works/\"/><xhtml:link rel=\"alternate\" hreflang=\"en\" href=\"https://doany.io/en/works/\"/><xhtml:link rel=\"alternate\" hreflang=\"x-default\" href=\"https://doany.io/works/\"/>", xml);
        Assert.DoesNotContain("thanks", xml);
    }
}
