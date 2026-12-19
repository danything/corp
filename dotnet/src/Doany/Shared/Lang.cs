namespace Doany;

/// <summary>サイトの言語。日本語が既定で、英語版は /en/ 以下に置く (ブログと同じ)</summary>
public enum Lang { Ja, En }

public static class Langs
{
    public static readonly Lang[] All = [Lang.Ja, Lang.En];

    public static string Code(this Lang lang) => lang == Lang.En ? "en" : "ja";

    /// <summary>サイト内のパスを、その言語のページのパスにする (英語は /en/ 以下)</summary>
    public static string LocaleUrl(string path, Lang lang) => lang == Lang.En ? "/en" + path : path;

    /// <summary>言語の部分 (/en/) を除いたパス。日本語版と英語版で同じページなら同じ値になる</summary>
    public static string StripLang(string path) =>
        path == "/en" || path.StartsWith("/en/", StringComparison.Ordinal) ? path[3..] is "" ? "/" : path[3..] : path;

    /// <summary>言語の切り替えが置く Cookie の名前。値は "ja" か "en"</summary>
    public const string Cookie = "lang";

    /// <summary>/ の答えに付ける Vary</summary>
    public const string TopVary = "Accept-Encoding, Accept-Language, Cookie";

    /// <summary>Cookie の lang の値。ja か en でなければ null</summary>
    public static Lang? FromCookie(string? cookie)
    {
        if (string.IsNullOrEmpty(cookie)) return null;
        foreach (var part in cookie.Split(';'))
        {
            var eq = part.IndexOf('=', StringComparison.Ordinal);
            if (eq < 0 || part[..eq].Trim() != Cookie) continue;
            switch (part[(eq + 1)..].Trim())
            {
                case "ja": return Lang.Ja;
                case "en": return Lang.En;
            }
        }
        return null;
    }

    /// <summary>
    /// Accept-Language で日本語より好む言語があるか。q の大きいものが先、同じ q なら先に書いたものが先。
    /// いちばん前が ja (ja-JP なども) か * なら日本語のまま。q=0 (断り) は数えない
    /// </summary>
    public static bool PrefersOverJapanese(string? acceptLanguage)
    {
        if (string.IsNullOrEmpty(acceptLanguage)) return false;
        string? top = null;
        var topQ = 0.0;
        foreach (var part in acceptLanguage.Split(','))
        {
            var pieces = part.Trim().Split(';');
            var tag = pieces[0].Trim().ToLowerInvariant();
            if (tag == "") continue;
            var q = 1.0;
            foreach (var p in pieces.Skip(1))
            {
                var kv = p.Split('=', 2);
                if (kv[0].Trim().Equals("q", StringComparison.OrdinalIgnoreCase))
                    q = double.TryParse(kv.Length > 1 ? kv[1].Trim() : "", System.Globalization.NumberStyles.Float, System.Globalization.CultureInfo.InvariantCulture, out var v) ? v : double.NaN;
            }
            if (!double.IsFinite(q) || q <= 0) continue;
            // q が大きいものだけが前に出る (同じ q なら先に書いたもの)
            if (top is null || q > topQ) (top, topQ) = (tag, q);
        }
        return top is not null && !(top == "*" || top == "ja" || top.StartsWith("ja-", StringComparison.Ordinal));
    }

    /// <summary>
    /// / に来た要求を /en/ へ送るか。決め方 (上から順に、最初に当てはまったもの)
    /// 1. Cookie の lang (ヘッダーの言語の切り替えが置く、人が選んだ言語)
    /// 2. Referer が同じホスト。サイトの中を移っている人は送らない (Cookie を置けなかったときの受け)
    /// 3. Accept-Language。無ければ (クローラーなど) 送らない
    /// </summary>
    public static bool ShouldRedirectToEnglish(HttpRequest req)
    {
        if (FromCookie(req.Headers.Cookie) is { } chosen) return chosen == Lang.En;
        if (Uri.TryCreate(req.Headers.Referer, UriKind.Absolute, out var referer)
            && string.Equals(referer.Authority, req.Host.Value, StringComparison.OrdinalIgnoreCase)) return false;
        return PrefersOverJapanese(req.Headers.AcceptLanguage);
    }
}
