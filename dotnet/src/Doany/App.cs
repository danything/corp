using System.Text.Encodings.Web;
using System.Text.Unicode;
using Doany.Corp;

namespace Doany;

/// <summary>
/// アプリを組む。Program.cs とテストが同じものを使う (テストは設定を直に渡す)。
/// サイトの中身は Pages/&lt;サイト&gt; と &lt;サイト&gt;/ に分け、共通の部品 (Head・言語・サイトマップ・静的なファイル・応答のヘッダ) は Shared/ に置く。
/// 今は doany.io (Corp) だけ。ブログは doany.io/blog/ に足す見込みで、/blog/ の下は Corp のページに使わない
/// </summary>
public static class App
{
    /// <summary>すべての応答に付けるヘッダ (ブログの Caddyfile と同じ)</summary>
    public static readonly (string Name, string Value)[] SecurityHeaders =
    [
        ("X-Content-Type-Options", "nosniff"),
        ("Referrer-Policy", "strict-origin-when-cross-origin"),
        ("X-Frame-Options", "DENY"),
        ("Content-Security-Policy", "frame-ancestors 'none'"),
        ("Permissions-Policy", "camera=(), microphone=(), geolocation=()"),
    ];

    public static async Task<WebApplication> Build(Settings settings)
    {
        var builder = WebApplication.CreateSlimBuilder();
        builder.WebHost.UseUrls(settings.Urls).ConfigureKestrel(k => k.AddServerHeader = false);
        builder.Logging.AddFilter("Microsoft.AspNetCore", LogLevel.Warning);
        builder.Logging.AddFilter("System.Net.Http.HttpClient", LogLevel.Warning);
        var app = builder.Build();

        // 外へ出る HTTP (Turnstile・Twenty・webhook)。持ち続けるので、接続は 5 分で作り直して DNS の変化を拾う
        var http = new HttpClient(settings.Handler ?? new SocketsHttpHandler { PooledConnectionLifetime = TimeSpan.FromMinutes(5) });
        // 1 時間に 5 回まで (IP ごと)
        var limiter = new RateLimiter(5, TimeSpan.FromHours(1));
        var contact = new Contact(http, settings.Contact, limiter, settings.Time, app.Logger);
        var corp = await CorpSite.Create(new Assets(settings.WebRoot), contact, settings.TurnstileSiteKey);
        var prune = settings.Time.CreateTimer(_ => limiter.Prune(settings.Time.GetUtcNow().ToUnixTimeMilliseconds()), null, TimeSpan.FromMinutes(10), TimeSpan.FromMinutes(10));
        app.Lifetime.ApplicationStopping.Register(prune.Dispose);

        app.Run(async ctx =>
        {
            foreach (var (name, value) in SecurityHeaders) ctx.Response.Headers[name] = value;
            try
            {
                if (ctx.Request.Path == "/healthz")
                {
                    ctx.Response.ContentType = "text/plain; charset=utf-8";
                    ctx.Response.Headers.CacheControl = "no-store";
                    await ctx.Response.WriteAsync("ok\n");
                    return;
                }
                await corp.Handle(ctx);
            }
            catch (Exception e) when (!ctx.Response.HasStarted && e is not OperationCanceledException)
            {
                app.Logger.LogError("error: {Method} {Path}: {Message}", ctx.Request.Method, ctx.Request.Path, e.Message);
                ctx.Response.Clear();
                foreach (var (name, value) in SecurityHeaders) ctx.Response.Headers[name] = value;
                ctx.Response.StatusCode = 500;
                ctx.Response.ContentType = "text/plain; charset=utf-8";
                await ctx.Response.WriteAsync("Internal Server Error\n");
            }
        });
        return app;
    }

    /// <summary>ページの HTML の書き出しで日本語を &amp;#x..; にしない (&lt; &gt; &amp; " は変わらず逃がす)</summary>
    public static readonly HtmlEncoder Html = HtmlEncoder.Create(UnicodeRanges.All);
}
