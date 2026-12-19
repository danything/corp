namespace Doany;

/// <summary>
/// どのサイトでも同じ &lt;head&gt; の中身 (Pages/Head.cshtml)。題・説明・正規の URL・言語ごとの URL (hreflang)・OGP・明暗のスクリプト・アイコン。
/// サイトが違っても (doany.io と、後で足す b.doany.io) 同じ形で書く
/// </summary>
/// <param name="Origin">https://doany.io のような、サイトのオリジン</param>
/// <param name="Path">ページのパス (言語の部分も含む)</param>
/// <param name="SpeculationRules">先読みの決まり (JSON)。サイトごとに読まないパスが違う</param>
/// <param name="JsonLd">検索エンジン向けの情報 (JSON)。無ければ出さない</param>
public sealed record HeadModel(Lang Lang, string Origin, string Path, string SiteName, string Title, string Description, bool NoIndex,
    string OgImage, string SpeculationRules, string? JsonLd)
{
    public string Canonical => Origin + Path;

    public string Alternate(Lang lang) => Origin + Langs.LocaleUrl(Langs.StripLang(Path), lang);
}
