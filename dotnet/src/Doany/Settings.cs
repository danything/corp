using Doany.Corp;

namespace Doany;

/// <summary>設定。すべて環境変数で、起動時に一度だけ読む</summary>
public sealed record Settings
{
    /// <summary>待ち受けるところ (PORT。既定 8080)</summary>
    public string Urls { get; init; } = "http://0.0.0.0:8080";
    /// <summary>wwwroot (static/ と assets/) の場所</summary>
    public string WebRoot { get; init; } = Path.Combine(AppContext.BaseDirectory, "wwwroot");
    public ContactEnv Contact { get; init; } = new(null, null, null);
    /// <summary>Cloudflare Turnstile の「doany.io」ウィジェット (公開値。yosegaki と同じ)。手元ではテスト用のキー (1x00000000000000000000AA) にする</summary>
    public string TurnstileSiteKey { get; init; } = "0x4AAAAAAEoiKxn884OxoH4h";
    /// <summary>外へ出る HTTP (Turnstile・Twenty・webhook)。テストは差し替える</summary>
    public HttpMessageHandler? Handler { get; init; }
    public TimeProvider Time { get; init; } = TimeProvider.System;

    /// <summary>
    /// PORT・CONTACT_WEBHOOK_URL・TWENTY_API_KEY (無ければ Twenty を使わない)・TWENTY_URL (既定 https://t.doany.io)・
    /// TWENTY_ASSIGNEE_ID (タスクの担当。任意)・TURNSTILE_SECRET・TURNSTILE_SITE_KEY
    /// </summary>
    public static Settings FromEnvironment(Func<string, string?> env)
    {
        string? Get(string name) => env(name) is { Length: > 0 } v ? v : null;
        var settings = new Settings
        {
            Urls = $"http://0.0.0.0:{Get("PORT") ?? "8080"}",
            Contact = new(
                Get("CONTACT_WEBHOOK_URL"),
                Get("TWENTY_API_KEY") is { } key ? new(Get("TWENTY_URL") ?? "https://t.doany.io", key, Get("TWENTY_ASSIGNEE_ID")) : null,
                Get("TURNSTILE_SECRET")),
        };
        return Get("TURNSTILE_SITE_KEY") is { } siteKey ? settings with { TurnstileSiteKey = siteKey } : settings;
    }
}
