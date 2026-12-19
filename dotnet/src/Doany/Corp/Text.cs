namespace Doany.Corp;

// 文言の形。日本語 (Text.Ja.cs) と英語 (Text.En.cs) は同じ形で、足りない項目はビルドで落ちる (required)。
// 辞書のキーは Site.cs の id (事業・サービス・実績・OSS・経歴・資格)。{link}・{user}・{org} はページがリンクに差し替える

public sealed partial class Text
{
    public required string SiteDescription { get; init; }
    public required NavText Nav { get; init; }
    public required string SkipToContent { get; init; }
    /// <summary>ヘッダーの明暗の切り替え。読み上げは「表示の明暗: ライト」の形</summary>
    public required ThemeText Theme { get; init; }
    public required HomeText Home { get; init; }
    /// <summary>事業内容。トップの事業の件に出す (受託開発は Body、ほかは Summary)</summary>
    public required Dictionary<string, BusinessText> Business { get; init; }
    public required Dictionary<string, NameBody> Services { get; init; }
    public required WorksPageText WorksPage { get; init; }
    public required Dictionary<string, NameBody> Works { get; init; }
    public required Dictionary<string, NameBody> Oss { get; init; }
    public required CompanyText Company { get; init; }
    /// <summary>代表のプロフィール (/company/#profile)。並びと年月は Site.cs の Career・Licenses</summary>
    public required ProfileText Profile { get; init; }
    public required ContactText Contact { get; init; }
    public required ThanksText Thanks { get; init; }
    public required FooterText Footer { get; init; }
    /// <summary>プライバシーポリシー。節の Items は箇条書き、Links はその節の後ろに付けるリンク</summary>
    public required PrivacyText Privacy { get; init; }

    public static Text Of(Lang lang) => lang == Lang.En ? En : Ja;
}

public sealed class NameBody
{
    public required string Name { get; init; }
    public required string Body { get; init; }
}

public sealed class TitleBody
{
    public required string Title { get; init; }
    public required string Body { get; init; }
}

public sealed class LabelValue
{
    public required string Label { get; init; }
    public required string Value { get; init; }
}

public sealed class LabelUrl
{
    public required string Label { get; init; }
    public required string Url { get; init; }
}

public sealed class NavText
{
    public required string Label { get; init; }
    public required string Home { get; init; }
    public required string Company { get; init; }
    public required string Business { get; init; }
    public required string Works { get; init; }
    public required string Blog { get; init; }
    public required string Contact { get; init; }
    public required string SwitchLang { get; init; }
    public required string SwitchLangLabel { get; init; }
}

public sealed class ThemeText
{
    public required string Label { get; init; }
    public required string Auto { get; init; }
    public required string Light { get; init; }
    public required string Dark { get; init; }
}

public sealed class HomeText
{
    /// <summary>ページの題 (&lt;title&gt;) でサイト名に添える</summary>
    public required string Title { get; init; }
    /// <summary>名前の上に控えた字で添える事実</summary>
    public required string[] Facts { get; init; }
    public required string Lead { get; init; }
    public required string CtaContact { get; init; }
    public required string CtaBusiness { get; init; }
    /// <summary>頭の右に出す自社サービスの画面。alt は映っているものを書く</summary>
    public required string ShotsLabel { get; init; }
    public required Dictionary<string, string> Shots { get; init; }
    public required string BusinessTitle { get; init; }
    public required string BusinessLead { get; init; }
    /// <summary>事業の件の左上に添える分野</summary>
    public required GroupsText Groups { get; init; }
    public required string TechTitle { get; init; }
    public required string[] Tech { get; init; }
    public required string LicenseNote { get; init; }
    public required string LicenseLink { get; init; }
    public required string ServicesLink { get; init; }
    /// <summary>事業の件の中で動く小さな見本 (飾り。読み上げない)</summary>
    public required DemoText Demo { get; init; }
    public required string ServicesTitle { get; init; }
    public required string ServicesLead { get; init; }
    /// <summary>サービスの件の下に添える目印 (ホスト名を後ろに付ける)</summary>
    public required string OpenSite { get; init; }
    public required string WorksTitle { get; init; }
    public required string WorksLead { get; init; }
    /// <summary>実績の数字。数は Site.cs から数える</summary>
    public required StatText[] Stats { get; init; }
    public required string WorksLink { get; init; }
    public required string ProcessTitle { get; init; }
    public required TitleBody[] Process { get; init; }
    public required string ContactTitle { get; init; }
    public required string ContactBody { get; init; }
}

public sealed class GroupsText
{
    public required string It { get; init; }
    public required string Cars { get; init; }
}

public sealed class DemoText
{
    public required string[] Deploy { get; init; }
    public required AuctionText Auction { get; init; }
    public required LabelValue[] Cert { get; init; }
}

public sealed class AuctionText
{
    public required string Label { get; init; }
    public required string Lot { get; init; }
}

public sealed class StatText
{
    public required string Id { get; init; }
    public required string Label { get; init; }
    public required string Unit { get; init; }
}

public sealed class BusinessText
{
    public required string Title { get; init; }
    public string Body { get; init; } = "";
    public string Summary { get; init; } = "";
}

public sealed class WorksPageText
{
    public required string Title { get; init; }
    public required string Description { get; init; }
    public required string WorksTitle { get; init; }
    public required string Source { get; init; }
    public required string Others { get; init; }
    public required string OssTitle { get; init; }
    public required string OssLead { get; init; }
    /// <summary>実績に添える画面の説明 (alt)</summary>
    public required Dictionary<string, string> Shots { get; init; }
}

public sealed class CompanyText
{
    public required string Title { get; init; }
    public required string Description { get; init; }
    public required string TradeName { get; init; }
    public required string Representative { get; init; }
    public required string RepresentativeName { get; init; }
    public required string Location { get; init; }
    public required string LocationValue { get; init; }
    public required string Founded { get; init; }
    public required string FoundedValue { get; init; }
    public required string Business { get; init; }
    public required string License { get; init; }
    public required string LicenseValue { get; init; }
    public required string Invoice { get; init; }
    public required string Email { get; init; }
}

public sealed class ProfileText
{
    public required string Title { get; init; }
    public required string Lead { get; init; }
    public required string CareerTitle { get; init; }
    public required string Present { get; init; }
    public required Dictionary<string, TitleBody> Career { get; init; }
    public required string LicensesTitle { get; init; }
    public required Dictionary<string, string> Licenses { get; init; }
    public required string Oss { get; init; }
    public required string OssLink { get; init; }
}

public sealed class ContactText
{
    public required string Title { get; init; }
    public required string Description { get; init; }
    public required string Lead { get; init; }
    public required string EmailAlt { get; init; }
    public required string Name { get; init; }
    public required string Email { get; init; }
    public required string Company { get; init; }
    public required string Message { get; init; }
    public required string Optional { get; init; }
    public required string Required { get; init; }
    public required string Honeypot { get; init; }
    public required string Submit { get; init; }
    public required string Sending { get; init; }
    public required string Noscript { get; init; }
    public required string Privacy { get; init; }
    public required string PrivacyLink { get; init; }
    /// <summary>送れなかったときの一言 (キーは Contact.cs の ErrorCode と、ページの JavaScript の network)</summary>
    public required Dictionary<string, string> Errors { get; init; }
    public required Dictionary<string, string> FieldErrors { get; init; }
}

public sealed class ThanksText
{
    public required string Title { get; init; }
    public required string Description { get; init; }
    public required string Body { get; init; }
    public required string Back { get; init; }
}

public sealed class FooterText
{
    public required string Copyright { get; init; }
    public required string Blog { get; init; }
    public required string Social { get; init; }
    public required string Privacy { get; init; }
    /// <summary>特定商取引法に基づく表記は、売っている自社サービスの側に置いてある</summary>
    public required string Tokushoho { get; init; }
}

public sealed class PrivacyText
{
    public required string Title { get; init; }
    public required string Description { get; init; }
    public required string Updated { get; init; }
    public required string Lead { get; init; }
    public required PolicySection[] Sections { get; init; }
    public required string ContactTitle { get; init; }
    public required string ContactBody { get; init; }
}

public sealed class PolicySection
{
    public required string Title { get; init; }
    public required string[] Body { get; init; }
    public required string[] Items { get; init; }
    public required LabelUrl[] Links { get; init; }
}
