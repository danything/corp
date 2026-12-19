using System.Text;
using System.Text.RegularExpressions;

namespace Doany.Corp;

/// <summary>
/// 問い合わせを Matrix の部屋へ送る文面 (Markdown)。送り先は matrix-hookshot の汎用 webhook で、{"text": "..."} の text を HTML にする。
/// 利用者の入力をそのまま混ぜると太字や見出し・リンクで通知の見た目を偽れるので、入力はすべてコード (1 行のものはインラインコード、
/// 本文はコードブロック) に入れる。入力に ` が並んでいても閉じられないよう、区切りはその最長の並びより長くする。
/// "@room" は部屋全員への通知になるので、@ の後ろに幅の無い空白を挟んで崩す
/// </summary>
public static partial class ContactMarkdown
{
    const string Zwsp = "\u200B";

    /// <summary>制御文字と表示の向きを変える文字を除き、改行を \n にそろえ、@ の後ろに幅の無い空白を挟む</summary>
    public static string Neutralize(string value) =>
        Bidi().Replace(Control().Replace(Newlines().Replace(value, "\n"), ""), "").Replace("@", "@" + Zwsp, StringComparison.Ordinal);

    static int LongestBacktickRun(string value) => Backticks().Matches(value).Select(m => m.Length).DefaultIfEmpty(0).Max();

    /// <summary>1 行の値をインラインコードにする。改行やタブは空白 1 つにする</summary>
    public static string InlineCode(string value)
    {
        var text = Spaces().Replace(Neutralize(value), " ").Trim();
        var fence = new string('`', LongestBacktickRun(text) + 1);
        // ` で始まる・終わる値は、区切りとくっつかないよう空白を挟む (CommonMark は両端の空白 1 つを取り除く)
        var pad = text.StartsWith('`') || text.EndsWith('`') ? " " : "";
        return fence + pad + text + pad + fence;
    }

    /// <summary>複数行の値をコードブロックにする</summary>
    public static string CodeBlock(string value)
    {
        var text = Neutralize(value).TrimEnd('\n');
        var fence = new string('`', Math.Max(3, LongestBacktickRun(text) + 1));
        return $"{fence}\n{text}\n{fence}";
    }

    /// <summary>通知の文面。見出しと項目名は固定の文字列で、利用者の入力はすべてコードに入れる</summary>
    public static string Build(ContactInput m, string? ip)
    {
        var sb = new StringBuilder()
            .Append("**doany.io のお問い合わせ**\n\n")
            .Append("- 名前: ").Append(InlineCode(m.Name)).Append('\n')
            .Append("- メール: ").Append(InlineCode(m.Email)).Append('\n')
            .Append("- 会社・団体: ").Append(m.Company != "" ? InlineCode(m.Company) : "(なし)").Append('\n')
            .Append("- 言語: ").Append(m.Lang == Lang.En ? "英語" : "日本語");
        if (!string.IsNullOrEmpty(ip)) sb.Append("\n- IP: ").Append(InlineCode(ip));
        return sb.Append("\n\n").Append(CodeBlock(m.Message)).ToString();
    }

    [GeneratedRegex(@"\r\n?")]
    private static partial Regex Newlines();

    [GeneratedRegex(@"[\u0000-\u0008\u000b-\u001f\u007f-\u009f]")]
    private static partial Regex Control();

    [GeneratedRegex(@"[\u061C\u200E\u200F\u202A-\u202E\u2066-\u2069]")]
    private static partial Regex Bidi();

    [GeneratedRegex("`+")]
    private static partial Regex Backticks();

    // JavaScript の \s と同じ (.NET の \s は Unicode の空白で、ほぼ同じ)
    [GeneratedRegex(@"\s+")]
    private static partial Regex Spaces();
}
