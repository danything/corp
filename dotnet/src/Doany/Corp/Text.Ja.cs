namespace Doany.Corp;

// 日本語の文言。英語版と日本語版は同じ形にする (Text.cs)
public sealed partial class Text
{
    public static readonly Text Ja = new()
    {
        SiteDescription = "Doa は神奈川県厚木市の個人事業です。Web システム・アプリの受託開発と、中古車や自動車の登録手続きの相談を受けています。",
        Nav = new()
        {
            Label = "メイン",
            Home = "ホーム",
            Company = "事業者情報",
            Business = "事業内容",
            Works = "実績",
            Blog = "ブログ",
            Contact = "お問い合わせ",
            SwitchLang = "English",
            SwitchLangLabel = "English version",
        },
        SkipToContent = "本文へ移動",
        Theme = new()
        {
            Label = "表示の明暗",
            Auto = "OS に合わせる",
            Light = "ライト",
            Dark = "ダーク",
        },
        Home = new()
        {
            Title = "Web システムの開発と、中古車・登録手続きの相談",
            Facts = ["神奈川県厚木市", "2018年開業", "古物商許可・インボイス登録"],
            Lead = "業務システムや Web アプリを作っています。中古車の売り買いや、貨物登録などの手続きの相談にも乗ります。",
            CtaContact = "お問い合わせ",
            CtaBusiness = "事業内容",
            ShotsLabel = "自社サービス",
            Shots = new()
            {
                ["todoroku"] = "トドロクのトップページ。車両台帳に車名・型式などを入れている画面が映っている",
                ["tama"] = "tama 車両カタログで「プリウス」を探した画面。型式・通称名・区分・掲載年・排気量・燃費の表に 21 型式が並んでいる",
            },
            BusinessTitle = "事業内容",
            BusinessLead = "Web の開発と、自動車の売り買い・手続きの相談の 2 本立てです。",
            Groups = new()
            {
                It = "IT",
                Cars = "自動車",
            },
            TechTitle = "これまで使ってきた技術",
            Tech = [
                "PHP / Laravel",
                "Java / Spring",
                "C# / .NET",
                "Go",
                "Python",
                "TypeScript / Bun",
                "React / Next.js",
                "Svelte / SvelteKit",
                "AWS",
                "Kubernetes",
                "Cloudflare",
                "Pulumi",
            ],
            LicenseNote = "古物商許可の番号は{link}に載せています。",
            LicenseLink = "事業者情報",
            ServicesLink = "サービスを見る",
            Demo = new()
            {
                Deploy = [
                    "$ git push origin main",
                    "✓ リント・型チェック",
                    "✓ テスト 128 件",
                    "✓ イメージを作成 (distroless)",
                    "✓ ghcr.io に登録",
                    "↻ Argo CD が同期",
                    "→ 反映しました",
                ],
                Auction = new()
                {
                    Label = "落札",
                    Lot = "出品番号 40312",
                },
                Cert = [
                    new()
                    {
                        Label = "車名",
                        Value = "トヨタ",
                    },
                    new()
                    {
                        Label = "型式",
                        Value = "3DF-GDH201V",
                    },
                    new()
                    {
                        Label = "用途",
                        Value = "貨物",
                    },
                ],
            },
            ServicesTitle = "自社サービス",
            ServicesLead = "自社で開発し、運営とサポートもしています。",
            OpenSite = "サイトを開く",
            WorksTitle = "実績",
            WorksLead = "自社で作ったものは、ほとんどソースごと公開しています。使っている OSS の不具合は、直して本家に送ってきました。",
            Stats = [
                new()
                {
                    Id = "years",
                    Label = "開業から",
                    Unit = "年",
                },
                new()
                {
                    Id = "works",
                    Label = "公開している制作物",
                    Unit = "件",
                },
                new()
                {
                    Id = "oss",
                    Label = "OSS に取り込まれた変更",
                    Unit = "本",
                },
                new()
                {
                    Id = "services",
                    Label = "運営中の自社サービス",
                    Unit = "件",
                },
            ],
            WorksLink = "実績をすべて見る",
            ProcessTitle = "開発の進め方",
            Process = [
                new()
                {
                    Title = "ご相談",
                    Body = "困っていることを、フォームかメールでそのまま送ってください。まだ固まっていない段階でも構いません。",
                },
                new()
                {
                    Title = "お見積もり",
                    Body = "作るものの範囲・期間・金額をまとめてお出しします。",
                },
                new()
                {
                    Title = "開発",
                    Body = "動く画面を早めにお見せしながら、少しずつ作ります。",
                },
                new()
                {
                    Title = "運用",
                    Body = "公開後の保守や、サーバー・インフラの運用も相談できます。",
                },
            ],
            ContactTitle = "お問い合わせ",
            ContactBody = "開発のご依頼も、中古車や登録手続きのご相談も、フォームかメールでどうぞ。",
        },
        Business = new()
        {
            ["dev"] = new()
            {
                Title = "Web システム・アプリの受託開発",
                Body = "業務システムや Web アプリを、要件の整理から設計・実装・運用まで引き受けます。言語やフレームワークは問いません。動かす基盤（Kubernetes・IaC・クラウド）の構築と運用も含めて相談できます。",
            },
            ["web"] = new()
            {
                Title = "Web サイト・LP 制作",
                Summary = "WordPress などでのサイトや LP の制作と改修です。",
            },
            ["cars"] = new()
            {
                Title = "中古車の買取・販売の相談",
                Summary = "古物商許可を持ち、業者オークション（オートサーバー）で中古車の仕入れと売却を手伝います。",
            },
            ["registration"] = new()
            {
                Title = "自動車の登録手続きの相談",
                Summary = "貨物登録など、自動車の登録手続きの相談に乗ります。",
            },
            ["services"] = new()
            {
                Title = "自社サービスの開発・運営",
                Summary = "車両台帳のトドロクと、車両カタログの tama を運営しています。",
            },
        },
        Services = new()
        {
            ["todoroku"] = new()
            {
                Name = "トドロク",
                Body = "車両台帳と、登録・届出の書類作成のサービスです。車検証の項目を一度入れれば、車検・自賠責・税の期限、1 台ごとの原価と利益（消費税区分付き）、仕入れから貨物登録・販売までの工程を 1 か所で持ち、構造変更の重量分布計算書を印刷できます。自分で書類を作る人のための道具で、代書はしません。",
            },
            ["tama"] = new()
            {
                Name = "tama 車両カタログ",
                Body = "日本で型式指定を受けた自動車 2 万型式超のカタログです。型式・通称名・型式指定番号から、諸元・燃費・販売期間・官報の型式指定・リコール届出を横断して探せます。トドロクの車両の情報もここから引いています。",
            },
        },
        WorksPage = new()
        {
            Title = "実績",
            Description = "Doa の制作実績と OSS への貢献です。",
            WorksTitle = "制作実績",
            Source = "ソース",
            Others = "ほかにも wslc-compose・genkan・seisho・slidely などの小さなツールを GitHub（{user}・{org}）に置いています。",
            OssTitle = "OSS への貢献",
            OssLead = "使っているソフトウェアで不具合を見つけたら、直して上流に送っています。",
            Shots = new()
            {
                ["denpa"] = "denpa の録画の一覧。架空の番組の録画と予約が並び、右に月のカレンダーと絞り込みがある",
                ["sonae"] = "sonae の画面。試験用のデータで、日本の衛星写真の地図に津波注意報の海岸と気象の警報の地域が出ていて、右に津波・地震・緊急地震速報・警報の一覧がある",
                ["noren"] = "noren の商品一覧。店の名前と一言の下に、見本のダウンロード商品・T シャツ (会場で受け取り)・入場チケットのカードが価格つきで並び、下に購入の流れの 3 段階がある",
                ["worklog"] = "worklog のトップページ。Slack や GitHub のログから作った稼働表のサンプルが出ている",
                ["yuzuriha"] = "譲葉の画面。日本の衛星写真の地図に物件の数が地域ごとにまとまって出ていて、上に検索の欄、右に件数つきの絞り込みがある",
            },
        },
        Works = new()
        {
            ["denpa"] = new()
            {
                Name = "denpa",
                Body = "チューナーを挿して起動すれば使える、自宅用のテレビ録画サーバです。設定ファイルは書かず、番組表から予約し、CM は自動で飛ばし、ライブも録画もブラウザで字幕・データ放送つきで観られます。チューナーを扱って素の TS を流すエージェントと、それ以外の全部を受け持つ本体の 2 つで完結していて、Mirakurun やメディアサーバは要りません。Linux・Mac・Windows・Kubernetes で動きます。テレビで観る Android TV のアプリ（denpa-tv）と、字幕・番組表のための丸ゴシックの書体（Denpa Font）も作っています。",
            },
            ["sonae"] = new()
            {
                Name = "sonae（備え）",
                Body = "地震・津波・火山・気象の情報を家のサーバーで受けて、ブラウザで見たり、Web Push で知らせを受けたりするアプリです。緊急地震速報・地震・津波・噴火・気象の警報を気象庁などから受け、地図と一覧に出し、開いている画面では短い音と VOICEVOX の声で読み上げます。Windows・Mac・Linux には 1 行で入り、Kubernetes には Helm chart で置けます。",
            },
            ["noren"] = new()
            {
                Name = "noren（暖簾）",
                Body = "小さな店や催しで商品を売るための Web アプリです。ダウンロード商品は支払いのあとメールで届け、グッズとチケットは会場で QR を見せて受け取ってもらいます。スタッフ向けには、受け取りと入場の QR 読み取りと、現金・Square での当日販売の画面があり、ログインは OIDC です。ダウンロード販売の noren に、QR での入場受付・受け取り・当日販売をしていた mogiri を統合しました。.NET（ASP.NET Core）の Native AOT と SQLite の 1 つのアプリです。",
            },
            ["mado"] = new()
            {
                Name = "mado（窓）",
                Body = "OIDC でログインして、ブラウザから Windows にリモートデスクトップでつなぐゲートウェイです。RDP はブラウザの中の TypeScript の実装が話し、サーバーはログインの確認と中継だけをするので、画面を描きません。中継はまず WebTransport（HTTP/3）で試し、開けなければ WebSocket に移ります。サーバーは .NET 10 の Native AOT で、MSI で入れて Windows のサービスとして動きます。Intel AMT の機械の電源の操作・シリアルの端末・ISO からの起動もブラウザからできます。",
            },
            ["aizuchi"] = new()
            {
                Name = "aizuchi（相槌）",
                Body = "チャットで話しかけると AI が答えるボットです。つなぐ先（Slack）、モデル（Claude）、使う道具（GitHub・OpenProject を読む）を差し替えられます。外部サービスの webhook を受けてチャンネルに流せるので、有料の Slack 連携の代わりにもなります。.NET 10 の Native AOT の 1 つのバイナリで、Helm chart で Kubernetes に置けます。",
            },
            ["worklog"] = new()
            {
                Name = "worklog",
                Body = "Slack・GitHub・GitLab・Backlog・Jira・OpenProject・Redmine の API のログを横断して、日ごとの稼働の開始・終了・休憩・実働を推定し、日報と月末の稼働表の下書きを作るサービスでした。常駐エージェントを入れずに、過去の月にもさかのぼって作れました。2026 年に提供を終えました。",
            },
            ["yuzuriha"] = new()
            {
                Name = "yuzuriha（譲葉）",
                Body = "0 円物件を複数の掲載サイトから毎日集めて、衛星写真の地図の上に出すサイトです。",
            },
            ["xool"] = new()
            {
                Name = "𝕏ool",
                Body = "前の日に 𝕏 にした自分のポストを集計して、件数・反応・インプレッションなどを通信簿として毎日自動でポストするサービスです。API が 1 件ごとに課金されるので、ポストしなかった日は何もポストしません。",
            },
            ["lgtm"] = new()
            {
                Name = "lgtm",
                Body = "画像に LGTM の文字を重ねて共有するサービスです。変換はブラウザの中でします。wasm にした giflib と libwebp で、アニメーションの GIF・WebP も動きを残したまま WebP にし、読み込みと書き出しは 2 つの Web Worker で同時に進めます。できあがると、貼り付け用の img タグがクリップボードに入ります。",
            },
            ["helmMosp"] = new()
            {
                Name = "helm-mosp",
                Body = "オープンソースの勤怠管理 MosP を Kubernetes で動かすためのイメージと Helm chart です。毎月本家の更新を確かめてイメージを作り直し、GHCR に置いています。DB の初期構築は init container がやります。",
            },
            ["gitops"] = new()
            {
                Name = "gitops",
                Body = "自社のサービスを動かしている Kubernetes 基盤のリポジトリです。Talos Linux のクラスタを Argo CD で GitOps 管理しています。公開は Cilium の Gateway API、秘密は SOPS で暗号化して git に置き、バックアップは VolSync で Cloudflare R2 へ。ログインは Entra ID のシングルサインオンで、Cloudflare と Entra の設定は Pulumi で持っています。Matrix や Forgejo もここで動かしています。",
            },
        },
        Oss = new()
        {
            ["ffmpeg"] = new()
            {
                Name = "FFmpeg",
                Body = "libaribcaption を使う ARIB 字幕デコーダの修正 (字幕を消す処理とメモリの不具合) と、VAAPI の AV1 エンコーダで CQP のときにループフィルタと CDEF を有効にする修正が取り込まれました。",
            },
            ["libaribcaption"] = new()
            {
                Name = "libaribcaption",
                Body = "ARIB 字幕を描くライブラリです。字幕の外字（DRCS）を普通の文字や絵文字に置き換える対応表に、地上波で見つけた字と、電話・テレビ・ラジオ・スピーカーの記号を足す変更が取り込まれました。",
            },
            ["blades"] = new()
            {
                Name = "Blades CSS",
                Body = "Pico CSS の後継の CSS フレームワークです。light-dark() での配色、フォーカスリングなどのコントラストの修正、オプトインのコンパクト表示、dialog と popover の部品、ビルドを lightningcss だけにして開発用の依存を 9 個から 2 個に減らす変更、部品ごとの層付きビルドとそれを既定の読み込み先にする変更、フレームワークでの使い方の例などが取り込まれました。",
            },
            ["talos"] = new()
            {
                Name = "Talos Linux",
                Body = "テレビチューナー PT3 のドライバを Talos の拡張として使えるようにする変更が、siderolabs/pkgs と siderolabs/extensions に取り込まれました。",
            },
            ["epgstation"] = new()
            {
                Name = "EPGStation",
                Body = "録画管理の EPGStation と、その Docker 構成（docker-mirakurun-epgstation）に、エンコードの不具合の修正や、字幕とハードウェアエンコードの対応が取り込まれました。",
            },
        },
        Company = new()
        {
            Title = "事業者情報",
            Description = "Doa の屋号・所在地・古物商許可などと、代表のプロフィールです。",
            TradeName = "屋号",
            Representative = "代表",
            RepresentativeName = "丸山 竜輝（まるやま りゅうき）",
            Location = "所在地",
            LocationValue = "神奈川県厚木市",
            Founded = "開業",
            FoundedValue = "2018年10月",
            Business = "事業内容",
            License = "古物商許可",
            LicenseValue = "長野県公安委員会",
            Invoice = "適格請求書発行事業者 登録番号",
            Email = "メール",
        },
        Profile = new()
        {
            Title = "代表のプロフィール",
            Lead = "代表 丸山 竜輝の経歴と資格です。",
            CareerTitle = "経歴",
            Present = "現在",
            Career = new()
            {
                ["kosen"] = new()
                {
                    Title = "国立木更津工業高等専門学校 情報工学科（中退）",
                    Body = "在学中に PC 販売のアルバイト（2016年10月〜2017年11月）。",
                },
                ["webProduction"] = new()
                {
                    Title = "Web 制作会社",
                    Body = "WordPress のメディアサイトの構築などの受託開発。",
                },
                ["ses"] = new()
                {
                    Title = "SES 企業",
                    Body = "出向先で EC サイト、業務向けのダッシュボード、チケット発行システムなどを、要件の整理から実装・インフラまで担当。PHP / Laravel / React / AWS ECS。",
                },
                ["doa"] = new()
                {
                    Title = "Doa を個人事業として開業",
                    Body = "受託開発と、自社サービスの開発・運営。",
                },
                ["payment"] = new()
                {
                    Title = "決済代行会社",
                    Body = "社内 SE としてインフラと運用保守を担当したあと、開発部へ。加盟店コンソールと決済ウィジェット（React）、精算システム（Spring）、EC-CUBE・WooCommerce 用の決済プラグインを開発。",
                },
                ["toyo"] = new()
                {
                    Title = "東洋大学 法学部法律学科 イブニングコース（中退）",
                    Body = "",
                },
                ["prm"] = new()
                {
                    Title = "PRM SaaS の会社",
                    Body = "スクラムチームで、DB とバックエンドの移行（Amplify から MySQL / Laravel へ）、メール配信の C# / .NET への切り出し、Next.js へのフロントエンドの作り直しと Go / OpenSearch での全文検索を担当。所属チームが Findy Team+ Award 2024 を受賞。",
                },
                ["autoParts"] = new()
                {
                    Title = "自動車部品を扱う会社",
                    Body = "部品販売 SaaS の開発を業務委託で始め、2026年6月から正社員。API（Laravel）、フロントエンド（React / TypeScript）、インフラ（AWS CloudFormation）、データ連携（Python）を担当。",
                },
                ["transport"] = new()
                {
                    Title = "自動車の陸送会社",
                    Body = "ドライバーとして、3台積載車とセーフティローダーで陸送。輸出向けの中古車をヤードへ定期的に搬入し、レクサスの新車の陸送では新人の指導も担当。",
                },
            },
            LicensesTitle = "資格・免許",
            Licenses = new()
            {
                ["motorcycle"] = "普通自動二輪車免許",
                ["ordinary"] = "普通自動車第一種運転免許",
                ["kobutsu"] = "古物商許可",
                ["medium"] = "中型自動車第一種運転免許",
            },
            Oss = "OSS への貢献は{link}に載せています。",
            OssLink = "実績",
        },
        Contact = new()
        {
            Title = "お問い合わせ",
            Description = "Doa への問い合わせのフォームです。開発の依頼と、中古車や登録手続きの相談を受け付けています。",
            Lead = "開発のご依頼や、中古車・登録手続きのご相談はこちらからお送りください。返信はメールでいたします。",
            EmailAlt = "メールでも受け付けています:",
            Name = "お名前",
            Email = "メールアドレス",
            Company = "会社・団体名",
            Message = "お問い合わせ内容",
            Optional = "任意",
            Required = "必須",
            Honeypot = "この欄は空のままにしてください",
            Submit = "送信",
            Sending = "送信しています…",
            Noscript = "このフォームはボット対策の確認に JavaScript を使います。JavaScript を使わない場合はメールで送ってください。",
            Privacy = "お送りいただいた内容は、返信のためだけに使います。",
            PrivacyLink = "プライバシーポリシー",
            Errors = new()
            {
                ["invalid"] = "入力を確認してください。",
                ["turnstile"] = "ボット対策の確認ができませんでした。確認が終わってから、もう一度送ってください。",
                ["rate_limited"] = "短い時間に何度も送られたため、いまは受け付けていません。時間をおいて送るか、メールで送ってください。",
                ["too_large"] = "長すぎます。短くして送ってください。",
                ["unsupported"] = "送れませんでした。ページを読み込み直して、もう一度送ってください。",
                ["unavailable"] = "いまはフォームから送れません。メールで送ってください。",
                ["send_failed"] = "送れませんでした。時間をおいて送るか、メールで送ってください。",
                ["network"] = "通信に失敗しました。接続を確かめて、もう一度送ってください。",
            },
            FieldErrors = new()
            {
                ["name"] = "お名前を 100 文字以内で入力してください。",
                ["email"] = "メールアドレスを正しい形式で入力してください。",
                ["company"] = "会社・団体名は 100 文字以内にしてください。",
                ["message"] = "お問い合わせ内容を 5000 文字以内で入力してください。",
            },
        },
        Thanks = new()
        {
            Title = "送信しました",
            Description = "お問い合わせを受け付けました。",
            Body = "受け付けました。内容を確認し、ご入力いただいたメールアドレスに返信いたします。",
            Back = "ホームへ戻る",
        },
        Footer = new()
        {
            Copyright = "© Doa",
            Blog = "ブログ",
            Social = "SNS",
            Privacy = "プライバシーポリシー",
            Tokushoho = "特定商取引法に基づく表記",
        },
        Privacy = new()
        {
            Title = "プライバシーポリシー",
            Description = "doany.io で受け取る個人情報の取り扱いです。",
            Updated = "2026年10月24日 制定・2026年11月27日 改定",
            Lead = "Doa（以下「当方」）は、このサイト（doany.io）で受け取る個人情報を、次のとおり取り扱います。トドロクなど自社サービスでの取り扱いは、各サービスの利用規約・プライバシーポリシーに定めています。",
            Sections = [
                new()
                {
                    Title = "受け取る情報",
                    Body = [],
                    Items = [
                        "お問い合わせフォームに入力された、お名前・メールアドレス・会社・団体名（任意）・お問い合わせ内容",
                        "フォームを送信したときの接続元の IP アドレス",
                        "メールでお問い合わせいただいた場合は、そのメールの内容と送信元のアドレス",
                    ],
                    Links = [],
                },
                new()
                {
                    Title = "使う目的",
                    Body = [
                        "お問い合わせへの返信と、その後のやり取りのためだけに使います。IP アドレスは、同じ接続元からの短い時間の続けての送信を断ることと、迷惑な送信を見分けることにだけ使います。",
                    ],
                    Items = [],
                    Links = [],
                },
                new()
                {
                    Title = "第三者への提供",
                    Body = ["ご本人の同意がある場合と、法令に基づく場合を除き、第三者には渡しません。"],
                    Items = [],
                    Links = [],
                },
                new()
                {
                    Title = "外部のサービス",
                    Body = [
                        "このサイトの通信は Cloudflare を経由します。お問い合わせフォームのボット対策には Cloudflare Turnstile を使っていて、確認のためにブラウザや端末の情報と IP アドレスが Cloudflare, Inc. に送られます。これらの取り扱いは Cloudflare のプライバシーポリシーによります。",
                    ],
                    Items = [],
                    Links = [
                        new()
                        {
                            Label = "Cloudflare のプライバシーポリシー",
                            Url = "https://www.cloudflare.com/ja-jp/privacypolicy/",
                        },
                    ],
                },
                new()
                {
                    Title = "保管",
                    Body = [
                        "お問い合わせの内容は、当方が管理するサーバーの顧客管理のシステム（Twenty）に記録し、同じく当方が管理するサーバーの通知用のチャットに届きます。やり取りに必要な間だけ保管し、不要になったものは削除します。",
                    ],
                    Items = [],
                    Links = [],
                },
                new()
                {
                    Title = "Cookie とアクセス解析",
                    Body = [
                        "このサイトはアクセス解析を使っていません。当方が使う Cookie は、言語を切り替えたときにその選択を覚える lang だけです（ほかに Cloudflare Turnstile が動作のために使うことがあります）。表示の明暗を選んだときは、その選択だけをブラウザ（localStorage）に保存します。",
                    ],
                    Items = [],
                    Links = [],
                },
                new()
                {
                    Title = "開示・訂正・削除",
                    Body = ["ご本人から求めがあれば、受け取った情報の開示・訂正・削除に応じます。下の連絡先までお知らせください。"],
                    Items = [],
                    Links = [],
                },
                new()
                {
                    Title = "改定",
                    Body = ["内容を変えるときは、このページを書き換えてお知らせします。"],
                    Items = [],
                    Links = [],
                },
            ],
            ContactTitle = "お問い合わせ先",
            ContactBody = "Doa（代表 丸山 竜輝）・神奈川県厚木市",
        },
    };
}
