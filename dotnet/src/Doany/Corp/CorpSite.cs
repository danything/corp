using System.Text;
using Doany.Pages.Corp;
using RazorSlices;

namespace Doany.Corp;

/// <summary>
/// doany.io。ページは起動時に言語ごとに一度だけ描いて持ち、ほかに次のことをする
/// <list type="bullet">
/// <item>POST /api/contact: 問い合わせフォーム (Contact.cs)。/api/ の下のほかは JSON の 404</item>
/// <item>GET /: 日本語より英語などを好む人を /en/ へ 302 (Shared/Lang.cs)</item>
/// <item>無くなったページ (/business/) はトップの節へ 301</item>
/// <item>ページのパスに / が無ければ / 付きへ 301 (/contact → /contact/)</item>
/// <item>どれでもないパス: 旧ブログの URL とみなして https://b.doany.io の同じパス (とクエリ) へ 301。
/// 足すページの名前は、ブログのパス (/about/・/archive/・/posts/ など) とぶつけないこと</item>
/// </list>
/// GET と HEAD のほかは 405。判定はページと静的なファイルの一覧だけで決め、ファイルシステムには触らない
/// </summary>
public sealed class CorpSite
{
    /// <summary>移った先のブログ。どれでもないパスはここの同じパスへ送る</summary>
    public const string BlogOrigin = "https://b.doany.io";

    /// <summary>
    /// 無くなったページの移り先。事業内容 (/business/) はトップの節にした。/ で終わる形と終わらない形の両方を受け、クエリは残す。
    /// 移り先の # (節) は、元の URL の # より先に効く (# はサーバーに届かないので、元の # を引き継ぐ形にはできない)
    /// </summary>
    public static readonly Dictionary<string, (string Path, string Hash)> Moved = new()
    {
        ["/business/"] = ("/", "#business"),
        ["/en/business/"] = ("/en/", "#business"),
    };

    /// <summary>言語ごとのページ (言語の部分を除いたパス)。/contact/thanks/ は検索に出さないのでサイトマップに入れない</summary>
    static readonly string[] PagePaths = ["/", "/works/", "/company/", "/privacy/", "/contact/", "/contact/thanks/"];

    readonly Assets assets;
    readonly Contact contact;
    readonly string turnstileSiteKey;
    readonly Dictionary<string, Served> files = new(StringComparer.Ordinal);

    CorpSite(Assets assets, Contact contact, string turnstileSiteKey)
    {
        this.assets = assets;
        this.contact = contact;
        this.turnstileSiteKey = turnstileSiteKey;
    }

    public static async Task<CorpSite> Create(Assets assets, Contact contact, string turnstileSiteKey)
    {
        var site = new CorpSite(assets, contact, turnstileSiteKey);
        foreach (var lang in Langs.All)
            foreach (var path in PagePaths)
            {
                var page = new CorpPage(lang, Langs.LocaleUrl(path, lang), assets);
                site.files[page.Path] = Served.Html(await Render(site.Slice(page)));
            }
        site.files["/robots.txt"] = new(Encoding.UTF8.GetBytes($"User-agent: *\nAllow: /\nDisallow: /api/\n\nSitemap: {Site.Origin}/sitemap-index.xml"), "text/plain; charset=utf-8", Cache.Revalidate);
        site.files["/sitemap-index.xml"] = new(Encoding.UTF8.GetBytes(Sitemap.Index(Site.Origin)), "application/xml", Cache.Revalidate);
        site.files["/sitemap-0.xml"] = new(Encoding.UTF8.GetBytes(Sitemap.Urls(Site.Origin, PagePaths.Where(p => p != "/contact/thanks/"))), "application/xml", Cache.Revalidate);
        return site;
    }

    RazorSlice Slice(CorpPage page) => page.BasePath switch
    {
        "/" => Home.Create(page),
        "/works/" => Works.Create(page),
        "/company/" => Company.Create(page),
        "/privacy/" => Privacy.Create(page),
        "/contact/" => ContactPage.Create(new(page, turnstileSiteKey)),
        _ => Thanks.Create(page),
    };

    static async Task<string> Render(RazorSlice slice)
    {
        var sb = new StringBuilder();
        await slice.RenderAsync(sb, App.Html);
        return sb.ToString();
    }

    /// <summary>パスがページ・ファイルにあるか (ページは /contact/ の形)</summary>
    bool Has(string path) => files.ContainsKey(path) || assets.TryGet(path, out _);

    public async Task Handle(HttpContext http)
    {
        var req = http.Request;
        var res = http.Response;
        var path = req.Path.Value ?? "/";

        if (path == "/api/contact")
        {
            if (!HttpMethods.IsPost(req.Method))
            {
                res.StatusCode = 405;
                res.Headers.Allow = "POST";
                res.ContentType = "application/json; charset=utf-8";
                await res.WriteAsync("""{"ok":false,"error":"method_not_allowed"}""");
                return;
            }
            await contact.Handle(http, async (lang, state, status) =>
            {
                var page = new CorpPage(lang, Langs.LocaleUrl("/contact/", lang), assets);
                res.StatusCode = status;
                await Served.Html(await Render(ContactPage.Create(new(page, turnstileSiteKey, state))), "no-store").Write(http);
            });
            return;
        }
        if (path.StartsWith("/api/", StringComparison.Ordinal))
        {
            res.StatusCode = 404;
            res.ContentType = "application/json; charset=utf-8";
            await res.WriteAsync("""{"ok":false,"error":"not_found"}""");
            return;
        }
        if (!HttpMethods.IsGet(req.Method) && !HttpMethods.IsHead(req.Method))
        {
            res.StatusCode = 405;
            res.Headers.Allow = "GET, HEAD";
            res.ContentType = "text/plain; charset=utf-8";
            await res.WriteAsync("Method Not Allowed\n");
            return;
        }

        // クエリ。"?" だけのときは無いのと同じ (URL の search と同じ)
        var search = req.QueryString.Value is { Length: > 1 } q ? q : "";

        // トップは言語で振り分ける。答えは Cookie と Accept-Language で変わるので Vary を付ける
        // (Referer は付けない。HTML は都度検証させているので、共有のキャッシュが同じサイトから来た人の答えを使い回すことは無い)
        if (path == "/")
        {
            if (Langs.ShouldRedirectToEnglish(req))
            {
                res.StatusCode = 302;
                res.Headers.Location = "/en/" + search;
                res.Headers.Vary = Langs.TopVary;
                res.Headers.CacheControl = "private, no-cache";
                return;
            }
            await files["/"].Write(http, Langs.TopVary);
            return;
        }

        var key = path.EndsWith('/') ? path : path + "/";
        if (Moved.TryGetValue(key, out var moved))
        {
            Redirect(res, moved.Path + search + moved.Hash);
            return;
        }
        if (path.EndsWith('/') ? files.TryGetValue(path, out var page) : files.TryGetValue(path, out page) || assets.TryGet(path, out page))
        {
            await page.Write(http);
            return;
        }
        if (!path.EndsWith('/') && Has(path + "/"))
        {
            Redirect(res, req.Path.ToUriComponent() + "/" + search);
            return;
        }
        Redirect(res, BlogOrigin + req.Path.ToUriComponent() + search);
    }

    static void Redirect(HttpResponse res, string location)
    {
        res.StatusCode = 301;
        res.Headers.Location = location;
    }
}
