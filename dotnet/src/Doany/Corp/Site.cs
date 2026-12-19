namespace Doany.Corp;

// 事業者の情報と、ページに出すリンク。文言 (日本語・英語) は Text.Ja.cs・Text.En.cs にある

public sealed record Link(string Name, string Url);

/// <summary>自社サービス (運用中のもの)。Legal は特定商取引法に基づく表記 (サービスの /legal) があるもの (足のリンクに出す)</summary>
public sealed record Service(string Id, string Url, bool Legal);

/// <summary>制作実績。Url の無いもの (提供を終えた worklog) は見出しをリンクにしない</summary>
public sealed record Work(string Id, string? Url = null, string? Source = null);

/// <summary>OSS への貢献。Merged は取り込まれた PR の本数 (トップの数字はこの合計)</summary>
public sealed record Contribution(string Id, int Merged, LabelUrl[] Links);

/// <summary>代表の経歴。From・To は "2020-01" か、年だけの "2016"。To が無いものは今も続いている</summary>
public sealed record Career(string Id, string From, string? To = null);

public sealed record License(string Id, string Date);

public static class Site
{
    public const string Name = "Doa";
    public const string Origin = "https://doany.io";
    public const string Email = "info@doany.io";
    public const string Blog = "https://b.doany.io";
    public const string OgImage = "/static/images/og.png";
    /// <summary>古物商許可 (表記はこのまま出す)</summary>
    public const string KobutsuNumber = "第481012400049号";
    /// <summary>適格請求書発行事業者の登録番号 (国税庁の公表サイトで確かめられる。2025 年 1 月 1 日登録)</summary>
    public const string InvoiceNumber = "T3810315051206";
    /// <summary>開業 (JSON-LD と、トップの開業からの年数)</summary>
    public const string FoundingDate = "2018-10";

    public static readonly Link GitHubOrg = new("DAnything", "https://github.com/DAnything");
    public static readonly Link GitHubUser = new("5ym", "https://github.com/5ym");

    /// <summary>SNS (ブログの profileConfig と同じ)</summary>
    public static readonly Link[] Social =
    [
        new("GitHub", "https://github.com/5ym/"),
        new("X", "https://x.com/5yuim"),
        new("Facebook", "https://www.facebook.com/5yuim/"),
        new("Instagram", "https://www.instagram.com/5yuim/"),
        new("Threads", "https://www.threads.com/@5yuim"),
        new("LinkedIn", "https://www.linkedin.com/in/yui/"),
        new("YouTube", "https://www.youtube.com/channel/UCJWogAotKEJ70bs_e19yMyQ"),
    ];

    /// <summary>事業内容の並び (トップの事業の件の #id にもなる)</summary>
    public static readonly string[] Business = ["dev", "web", "cars", "registration", "services"];

    public static readonly Service[] Services =
    [
        new("todoroku", "https://tk.doany.io/", true),
        new("tama", "https://ts.doany.io/", false),
    ];

    public static readonly Work[] Works =
    [
        new("denpa", "https://github.com/DAnything/denpa"),
        new("sonae", "https://github.com/danything/sonae"),
        new("noren", "https://github.com/5ym/noren"),
        new("mado", "https://github.com/danything/mado"),
        new("aizuchi", "https://github.com/danything/aizuchi"),
        new("worklog"),
        new("yuzuriha", "https://y.doany.io/", "https://github.com/DAnything/yuzuriha"),
        new("xool", "https://x.doany.io/", "https://github.com/danything/xool"),
        new("lgtm", "https://l.doany.io/", "https://github.com/danything/lgtm"),
        new("helmMosp", "https://github.com/DAnything/helm-mosp"),
        new("gitops", "https://github.com/danything/gitops"),
    ];

    /// <summary>数え直すときは `gh pr list -R &lt;repo&gt; --author 5ym --state merged`、FFmpeg は code.ffmpeg.org の PR</summary>
    public static readonly Contribution[] Oss =
    [
        new("ffmpeg", 3,
        [
            L("FFmpeg/FFmpeg#24067", "https://code.ffmpeg.org/FFmpeg/FFmpeg/pulls/24067"),
            L("FFmpeg/FFmpeg#24992", "https://code.ffmpeg.org/FFmpeg/FFmpeg/pulls/24992"),
            L("FFmpeg/FFmpeg#25651", "https://code.ffmpeg.org/FFmpeg/FFmpeg/pulls/25651"),
        ]),
        new("libaribcaption", 2,
        [
            L("xqq/libaribcaption#30", "https://github.com/xqq/libaribcaption/pull/30"),
            L("xqq/libaribcaption#31", "https://github.com/xqq/libaribcaption/pull/31"),
        ]),
        new("blades", 25, [L("open-sveti/blades", "https://github.com/open-sveti/blades/pulls?q=is%3Apr+author%3A5ym+is%3Amerged")]),
        new("talos", 2,
        [
            L("siderolabs/extensions#1238", "https://github.com/siderolabs/extensions/pull/1238"),
            L("siderolabs/pkgs#1682", "https://github.com/siderolabs/pkgs/pull/1682"),
        ]),
        new("epgstation", 28,
        [
            L("l3tnun/EPGStation", "https://github.com/l3tnun/EPGStation/pulls?q=is%3Apr+author%3A5ym+is%3Amerged"),
            L("l3tnun/docker-mirakurun-epgstation", "https://github.com/l3tnun/docker-mirakurun-epgstation/pulls?q=is%3Apr+author%3A5ym+is%3Amerged"),
        ]),
    ];

    /// <summary>代表の経歴 (/company/#profile)。始まった順</summary>
    public static readonly Career[] Career =
    [
        new("kosen", "2016", "2018"),
        new("webProduction", "2017-11", "2018-10"),
        new("ses", "2018-10", "2019-12"),
        new("doa", "2018-10"),
        new("payment", "2020-01", "2023-05"),
        new("toyo", "2020", "2023"),
        new("prm", "2023-06", "2025-04"),
        new("autoParts", "2024-09"),
        new("transport", "2025-04", "2026-05"),
    ];

    /// <summary>代表の資格・免許。取った順</summary>
    public static readonly License[] Licenses =
    [
        new("motorcycle", "2016-09"),
        new("ordinary", "2019-04"),
        new("kobutsu", "2025-01"),
        new("medium", "2025-07"),
    ];

    static LabelUrl L(string label, string url) => new() { Label = label, Url = url };
}
