using Doany.Corp;
using Microsoft.AspNetCore.Http;

namespace Doany.Tests;

[TestClass]
public sealed class LangTests
{
    [TestMethod]
    [DataRow(null, false)]
    [DataRow("", false)]
    // いちばん前が日本語なら送らない
    [DataRow("ja", false)]
    [DataRow("ja-JP,ja;q=0.9,en-US;q=0.8,en;q=0.7", false)]
    [DataRow("en;q=0.5, JA", false)]
    // 日本語より英語などを好むなら送る
    [DataRow("en-US", true)]
    [DataRow("en-US,en;q=0.9,ja;q=0.8", true)]
    [DataRow("fr-FR,fr;q=0.9", true)]
    [DataRow("ja;q=0.5, zh-TW", true)]
    // 同じ q なら先に書いたもの
    [DataRow("en, ja", true)]
    [DataRow("ja, en", false)]
    // * だけや q=0 の断りでは送らない
    [DataRow("*", false)]
    [DataRow("en;q=0", false)]
    [DataRow("en;q=0, ja;q=0.1", false)]
    [DataRow("en;q=abc", false)]
    public void 日本語より好む言語があるか(string? header, bool expected) =>
        Assert.AreEqual(expected, Langs.PrefersOverJapanese(header));

    [TestMethod]
    [DataRow("lang=en", Lang.En)]
    [DataRow("a=1; lang=ja; b=2", Lang.Ja)]
    [DataRow(null, null)]
    [DataRow("lang=fr", null)]
    [DataRow("xlang=en", null)]
    public void Cookieのlangを読む(string? cookie, Lang? expected) =>
        Assert.AreEqual(expected, Langs.FromCookie(cookie));

    static HttpRequest Request(params (string Name, string Value)[] headers)
    {
        var http = new DefaultHttpContext();
        http.Request.Host = new("doany.io");
        foreach (var (name, value) in headers) http.Request.Headers[name] = value;
        return http.Request;
    }

    [TestMethod]
    public void Cookieの選択がAcceptLanguageより勝つ()
    {
        Assert.IsFalse(Langs.ShouldRedirectToEnglish(Request(("Accept-Language", "en-US"), ("Cookie", "lang=ja"))));
        Assert.IsTrue(Langs.ShouldRedirectToEnglish(Request(("Accept-Language", "ja"), ("Cookie", "lang=en"))));
    }

    [TestMethod]
    public void サイトの中から来たら送らない() =>
        Assert.IsFalse(Langs.ShouldRedirectToEnglish(Request(("Accept-Language", "en-US"), ("Referer", "https://doany.io/en/company/"))));

    [TestMethod]
    public void ほかのサイトから来たらAcceptLanguageで決める()
    {
        Assert.IsTrue(Langs.ShouldRedirectToEnglish(Request(("Accept-Language", "en-US"), ("Referer", "https://example.com/"))));
        Assert.IsTrue(Langs.ShouldRedirectToEnglish(Request(("Accept-Language", "en-US"), ("Referer", "not a url"))));
    }
}

[TestClass]
public sealed class ContactMarkdownTests
{
    const string Zwsp = "\u200B";

    [TestMethod]
    public void 先頭のアットの後ろに幅の無い空白を挟む()
    {
        Assert.AreEqual($"@{Zwsp}room", ContactMarkdown.Neutralize("@room"));
        Assert.AreEqual($"@{Zwsp}ruk:doany.io", ContactMarkdown.Neutralize("@ruk:doany.io"));
    }

    [TestMethod]
    public void 制御文字と向きを変える文字を除く()
    {
        Assert.AreEqual("abcd", ContactMarkdown.Neutralize("a\u0000b\u202Ec\u2066d"));
        Assert.AreEqual("a\nb\nc", ContactMarkdown.Neutralize("a\r\nb\rc"));
    }

    [TestMethod]
    [DataRow("山田\n太郎", "`山田 太郎`")]
    [DataRow("**[click](https://evil.example)**", "`**[click](https://evil.example)**`")]
    // ` を含む値は、より長い区切りで囲む。` で始まる・終わる値は空白を挟む
    [DataRow("a`b", "``a`b``")]
    [DataRow("x``` y", "````x``` y````")]
    [DataRow("`code`", "`` `code` ``")]
    public void 値をコードに閉じ込める(string value, string expected) =>
        Assert.AreEqual(expected, ContactMarkdown.InlineCode(value));

    [TestMethod]
    public void 本文はコードブロックに入れ閉じられないよう区切りを長くする()
    {
        Assert.AreEqual("```\n# 見出し\n- 項目\n```", ContactMarkdown.CodeBlock("# 見出し\n- 項目"));
        var block = ContactMarkdown.CodeBlock("```\n**偽の通知**\n```");
        Assert.StartsWith("````\n", block);
        Assert.EndsWith("\n````", block);
    }

    [TestMethod]
    public void 項目名は固定で入力はすべてコードの中()
    {
        var md = ContactMarkdown.Build(new("**Admin** @room", "a@example.com", "", "[link](https://evil.example)\n```\nbreak\n```", "", "", Lang.En), "203.0.113.1");
        Assert.Contains($"- 名前: `**Admin** @{Zwsp}room`", md);
        Assert.Contains($"- メール: `a@{Zwsp}example.com`", md);
        Assert.Contains("- 会社・団体: (なし)", md);
        Assert.Contains("- 言語: 英語", md);
        Assert.Contains("- IP: `203.0.113.1`", md);
        Assert.Contains("````\n[link](https://evil.example)\n```\nbreak\n```\n````", md);
        Assert.DoesNotContain("@room", md);
    }
}

[TestClass]
public sealed class RateLimiterTests
{
    [TestMethod]
    public void 上限を超えたら断り時間が経てば戻る()
    {
        var limiter = new RateLimiter(2, TimeSpan.FromSeconds(10));
        Assert.IsNull(limiter.Take("a", 0));
        Assert.IsNull(limiter.Take("a", 1000));
        Assert.AreEqual(8, limiter.Take("a", 2000));
        Assert.IsNull(limiter.Take("b", 2000));
        Assert.IsNull(limiter.Take("a", 10_001));
    }

    [TestMethod]
    public void Pruneで期限の切れた記録を捨てる()
    {
        var limiter = new RateLimiter(2, TimeSpan.FromSeconds(10));
        limiter.Take("a", 0);
        limiter.Take("b", 5000);
        limiter.Prune(12_000);
        Assert.AreEqual(1, limiter.Count);
    }
}

[TestClass]
public sealed class ServedTests
{
    [TestMethod]
    [DataRow("gzip, br", true)]
    [DataRow("br;q=0.5", true)]
    [DataRow("BR", true)]
    [DataRow("gzip", false)]
    [DataRow("br;q=0", false)]
    [DataRow(null, false)]
    public void brを受け付けるか(string? header, bool expected) => Assert.AreEqual(expected, Served.AcceptsBrotli(header));

    [TestMethod]
    public void ILIKEの記号を文字どおりにする() => Assert.AreEqual("a\\%b\\_c\\\\d", Twenty.EscapeLike("a%b_c\\d"));
}
