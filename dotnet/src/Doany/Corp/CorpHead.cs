using System.Text;
using System.Text.Encodings.Web;
using System.Text.Json;

namespace Doany.Corp;

/// <summary>doany.io の &lt;head&gt; (Pages/Head.cshtml に渡すもの)</summary>
public static class CorpHead
{
    /*
     * ブラウザの Speculation Rules で、サイトの中のページを開かれる前に読んでおく (ブログと同じ)。
     * スマホでは画面に見えているリンク (eagerness は eager)。
     * - prerender (裏で描画まで済ませる): 押したら待たずに切り替わる
     * - prefetch (HTML だけを取る): prerender が間に合わない・数の上限で捨てられたときも、通信は待たずに済む
     * お問い合わせ (/contact/) は prefetch だけにする。裏で描くとボット対策 (Turnstile) の枠を開く前に作ってしまい、
     * 確かめの期限が開いたときに切れていることがある。読まないのはページではないもの (サイトマップ・画像・問い合わせの API など) と、
     * 同じページの中への移動・新しいタブで開くもの・ダウンロード
     */
    const string Targets = """{"source":"document","where":{"and":[{"href_matches":"/*"},{"not":{"href_matches":["/*.xml","/*.txt","/static/*","/assets/*","/api/*"]}},{"not":{"selector_matches":["[href^=\"#\"]","[target]","[download]"]}}""";
    const string SpeculationRules = "{\"prefetch\":[" + Targets + "]},\"eagerness\":\"eager\"}],\"prerender\":[" + Targets
        + """,{"not":{"href_matches":["/contact/*","/en/contact/*"]}}]},"eagerness":"eager"}]}""";

    public static HeadModel Of(LayoutModel m)
    {
        var p = m.Page;
        var title = m.Title is { } t ? $"{t} | {Site.Name}" : $"{Site.Name} | {p.T.Home.Title}";
        return new(p.Lang, Site.Origin, p.Path, Site.Name, title, m.Description ?? p.T.SiteDescription, m.NoIndex,
            Site.OgImage, SpeculationRules, p.BasePath == "/" ? JsonLd(p) : null);
    }

    /// <summary>検索エンジン向けの事業者の情報 (トップだけ)。JSON.stringify と同じく日本語はそのまま書く</summary>
    static string JsonLd(CorpPage p)
    {
        using var buffer = new MemoryStream();
        using (var w = new Utf8JsonWriter(buffer, new() { Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping }))
        {
            var en = p.Lang == Lang.En;
            w.WriteStartObject();
            w.WriteString("@context", "https://schema.org");
            w.WriteString("@type", "Organization");
            w.WriteString("name", Site.Name);
            w.WriteString("url", Site.Origin + p.L("/"));
            w.WriteString("logo", Site.Origin + "/static/favicons/apple-touch-icon.png");
            w.WriteString("email", Site.Email);
            w.WriteString("foundingDate", Site.FoundingDate);
            w.WriteStartObject("founder");
            w.WriteString("@type", "Person");
            var name = p.T.Company.RepresentativeName;
            w.WriteString("name", name.IndexOf('（', StringComparison.Ordinal) is var i and >= 0 ? name[..i] : name);
            w.WriteEndObject();
            w.WriteStartObject("address");
            w.WriteString("@type", "PostalAddress");
            w.WriteString("addressLocality", en ? "Atsugi" : "厚木市");
            w.WriteString("addressRegion", en ? "Kanagawa" : "神奈川県");
            w.WriteString("addressCountry", "JP");
            w.WriteEndObject();
            w.WriteStartArray("sameAs");
            foreach (var s in Site.Social) w.WriteStringValue(s.Url);
            w.WriteEndArray();
            w.WriteEndObject();
        }
        // UnsafeRelaxedJsonEscaping は < を逃がさないので、</script> で抜けないようにする
        return Encoding.UTF8.GetString(buffer.ToArray()).Replace("<", "\\u003c", StringComparison.Ordinal);
    }
}
