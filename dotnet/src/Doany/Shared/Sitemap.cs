using System.Security;
using System.Text;

namespace Doany;

/// <summary>
/// サイトマップ (sitemap-index.xml と sitemap-0.xml)。日本語版と英語版 (/en/ を除いて同じパス) に hreflang の対応を付け、
/// 既定 (x-default) は日本語版にする (ページの &lt;head&gt; と同じ)
/// </summary>
public static class Sitemap
{
    const string Head = """<?xml version="1.0" encoding="UTF-8"?>""";

    public static string Index(string origin) =>
        $"""{Head}<sitemapindex xmlns="http://www.sitemaps.org/schemas/sitemap/0.9"><sitemap><loc>{origin}/sitemap-0.xml</loc></sitemap></sitemapindex>""";

    /// <param name="paths">言語の部分を除いたページのパス</param>
    public static string Urls(string origin, IEnumerable<string> paths)
    {
        var sb = new StringBuilder(Head).Append("""<urlset xmlns="http://www.sitemaps.org/schemas/sitemap/0.9" xmlns:xhtml="http://www.w3.org/1999/xhtml">""");
        var pages = paths.SelectMany(p => Langs.All.Select(lang => (Url: Langs.LocaleUrl(p, lang), Base: p))).OrderBy(x => x.Url, StringComparer.Ordinal);
        foreach (var (url, basePath) in pages)
        {
            sb.Append("<url><loc>").Append(SecurityElement.Escape(origin + url)).Append("</loc>");
            foreach (var lang in Langs.All)
                Link(sb, lang.Code(), origin + Langs.LocaleUrl(basePath, lang));
            Link(sb, "x-default", origin + basePath);
            sb.Append("</url>");
        }
        return sb.Append("</urlset>").ToString();
    }

    static void Link(StringBuilder sb, string lang, string href) =>
        sb.Append("<xhtml:link rel=\"alternate\" hreflang=\"").Append(lang).Append("\" href=\"").Append(SecurityElement.Escape(href)).Append("\"/>");
}
