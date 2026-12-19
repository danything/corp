using Microsoft.AspNetCore.Html;

namespace Doany.Corp;

/// <summary>ページ 1 枚を描くのに要るもの。Path は /en/works/ のような URL のパス (言語の部分も含む)</summary>
public sealed record CorpPage(Lang Lang, string Path, Assets Assets)
{
    public Text T => Text.Of(Lang);

    /// <summary>言語の部分を除いたパス (日本語版と英語版で同じ)</summary>
    public string BasePath => Langs.StripLang(Path);

    /// <summary>サイト内のパスを、このページの言語のパスにする</summary>
    public string L(string path) => Langs.LocaleUrl(path, Lang);

    public string Asset(string name) => Assets.Url(name);

    /// <summary>名前の前に置くアイコン (40px)。無ければ何も出さない</summary>
    public IHtmlContent Icon(Logo? logo) => logo is null ? HtmlString.Empty : new HtmlString(
        $"<span class=\"row-icon{(logo.Plate ? " plate" : "")}\"><img src=\"{Asset("img/logos/" + logo.File)}\" alt=\"\" loading=\"lazy\" decoding=\"async\" width=\"40\" height=\"40\"></span>");
}

/// <summary>枠 (Layout.cshtml) に渡すもの</summary>
/// <param name="Title">ページの題。無ければ (トップ) サイト名と一言</param>
/// <param name="NoIndex">検索に出さないページ (送信完了)</param>
/// <param name="Css">このページで足して読む CSS (assets/ の下の名前)</param>
/// <param name="Turnstile">Turnstile のスクリプトを読む (お問い合わせのページだけ)</param>
public sealed record LayoutModel(CorpPage Page, string? Title = null, string? Description = null, bool NoIndex = false, string[]? Css = null, bool Turnstile = false);

/// <summary>窓の枠 (Shot.cshtml) に入れる画面</summary>
/// <param name="Image">assets/img/ の下の名前 (幅と拡張子を除く。tama-light など)</param>
/// <param name="Dark">暗いとき (OS か ThemeSwitch) に出す画面</param>
/// <param name="Priority">優先して取る (トップの前の 1 枚。ページでいちばん大きい絵)</param>
/// <param name="Class">置き方 (重ねる・ずらす) を決める class</param>
public sealed record ShotModel(CorpPage Page, string Label, string? Href, string Image, string? Dark, string Alt, string Sizes, int Width, int Height,
    bool Priority = false, string? Class = null, string? Style = null)
{
    /// <summary>書き出しておいた幅 (wwwroot/assets/img/&lt;名前&gt;-&lt;幅&gt;.avif・.webp)。img の src は 960</summary>
    public static readonly int[] Widths = [480, 720, 960, 1280];

    public string SrcSet(string image, string ext) =>
        string.Join(", ", Widths.Select(w => $"{Page.Asset($"img/{image}-{w}.{ext}")} {w}w"));
}

/// <summary>名前の前に置くアイコン。アプリのアイコンはそのまま、ほかの物のロゴは白い台に載せる (Plate)</summary>
public sealed record Logo(string File, bool Plate = false)
{
    /// <summary>実績・OSS のアイコン (wwwroot/assets/img/logos/)</summary>
    public static readonly Dictionary<string, Logo> All = new()
    {
        ["denpa"] = new("denpa.svg"),
        ["sonae"] = new("sonae.webp"),
        ["noren"] = new("noren.svg"),
        ["mado"] = new("mado.svg"),
        ["aizuchi"] = new("aizuchi.webp"),
        ["worklog"] = new("worklog.svg"),
        ["yuzuriha"] = new("yuzuriha.svg"),
        ["xool"] = new("xool.svg"),
        ["lgtm"] = new("lgtm.svg"),
        ["helmMosp"] = new("helm.svg", true),
        ["gitops"] = new("kubernetes.svg", true),
        ["ffmpeg"] = new("ffmpeg.svg", true),
        ["blades"] = new("blades.webp", true),
        ["talos"] = new("talos.svg", true),
        ["epgstation"] = new("epgstation.webp", true),
    };
}

/// <summary>件 1 つ (Item.cshtml)。Row で横長の行 (実績・OSS)。Mono はリンクの字を等幅に</summary>
public sealed record ItemModel(CorpPage Page, string Name, string? Href, string Body, Logo? Logo, IReadOnlyList<LabelUrl>? Links, bool Mono = false, bool Row = false);

/// <summary>横長の件 (Feature.cshtml)。説明の隣に画面を置く</summary>
public sealed record FeatureModel(CorpPage Page, string Name, string? Href, string Body, Logo? Logo, LabelUrl? Source, ShotModel Frame);

/// <summary>お問い合わせのページ。State は JavaScript を使わない送信が失敗したときに書き戻すもの</summary>
public sealed record ContactPageModel(CorpPage Page, string TurnstileSiteKey, FormState? State = null);
