# site

[doany.io](https://doany.io) — 屋号 Doa の事業者サイト。ASP.NET Core (Native AOT) の 1 つの実行ファイルが、ページ (RazorSlices) の配信と問い合わせを受ける。
見た目は [Blades](https://blades.dev/) (Pico CSS の後継) の部品だけを読み、その上に denpa の [見た目の決まり](https://github.com/danything/denpa/blob/main/docs/design.md) (塗らない・層で浮かせる・動きは CSS だけ) を土台に当てている。
トップは事業者サイトとして見せるため決まりから一歩出て、主の色の淡い光・大きさの違う件の並び (ベント)・件の中で動き続ける小さな見本・重なっていく自社サービスの画面・数え上がる数字・縁を光が回るお問い合わせのボタンを足している。
どれも CSS だけで、動かすのは透明度と transform (と数字の @property) だけ。動き続けるもの (見本と縁の光) は、画面の外では `content-visibility: auto` で止め、
ソフトウェアで描いている端末 (GPU が無い・ハードウェアアクセラレーションを切った) では`site.js` が見分けて `<html data-lite>` を付け、回さない
(そうした端末では合成まで CPU がやるので、見本 4 つが見えているだけで 1 コアの 2 割ほど使う)。
ページの移り変わりは cross-document view transitions、巻いて出る件とヘッダーの浮き方は scroll-driven animations で、動きに JS は使わない。動きを減らす設定では全部止める。

日本語は `/`、英語は `/en/` 以下。

ブログは [b.doany.io](https://b.doany.io) ([danything/blog](https://github.com/danything/blog)) にある。のちにこのアプリの `/blog/` に移す見込みで、サイトごとの中身 (`Pages/Corp`・`Corp/`) と共通の部品 (`Shared/`・`Pages/Head.cshtml`) を分けてある。

## 構成

ソースは `dotnet/src/Doany/`。

|                              |                                                                                                                                       |
| ---------------------------- | ------------------------------------------------------------------------------------------------------------------------------------- |
| `Pages/Corp/`                | ページ (`Home`・`Works`・`Company`・`Privacy`・`ContactPage`・`Thanks`) と枠 (`Layout`)・部品。起動時に言語ごとに一度だけ描いて持つ |
| `Corp/Text.*.cs`             | 文言 (`Text.Ja.cs`・`Text.En.cs`)。英語版は日本語版と同じ形にする                                                                    |
| `Corp/Site.cs`               | 事業者の情報とリンク (サービス・実績・OSS・SNS)                                                                                       |
| `Corp/CorpSite.cs`           | 道 (配信・転送・言語の振り分け・サイトマップ・robots.txt)                                                                             |
| `Corp/Contact.cs`            | 問い合わせ (`Twenty.cs`・`ContactMarkdown.cs`)                                                                                        |
| `wwwroot/static/`            | そのままの URL で返すファイル (favicon・OG 画像)                                                                                       |
| `wwwroot/assets/`            | CSS・JS・画像。`/assets/<名前>.<ハッシュ>.<拡張子>` で長期キャッシュ。Blades の CSS は Dockerfile が npm の配布物から置く (版は Renovate)。画面の絵 (`img/`) は幅 480・720・960・1280 の avif と webp を置く |
| `dotnet/tests/Doany.Tests/`  | テスト (MSTest)                                                                                                                       |
| `deploy/`                    | k8s のマニフェスト。Argo CD が同期する (`deploy/argocd.yaml`)                                                                         |

## サーバー

ページとファイルを返すほかに、次のことだけをする。

- **旧ブログの URL の転送。** GET・HEAD でページにもファイルにも無いパスは、`https://b.doany.io` の同じパス (とクエリ) へ 301 で送る。
  ページのパスに `/` が無ければ `/` 付きへ 301 (`/contact` → `/contact/`)。`/.well-known/matrix/*` は Gateway で Matrix へ向けているので来ない。
  **足すページの名前は、ブログのパス (`/about/`・`/archive/`・`/posts/` など) と `/blog/` とぶつけないこと**
- **無くなったページの転送。** 事業内容 (`/business/`・`/en/business/`) はトップの `#business` へ 301 (クエリは残す)
- **`POST /api/contact`** — 問い合わせ。JSON かフォームの送信 (`application/x-www-form-urlencoded`) を受け、
  入力を確かめ (名前・メール・本文は必須、会社は任意)、見えない項目 (`website`) に値があればボットとみなして送ったふりをし、
  IP ごとに 1 時間 5 回まで (`CF-Connecting-IP`、無ければ `X-Forwarded-For`)、Turnstile のトークンを Cloudflare に確かめてから、
  Twenty (`TWENTY_API_KEY` があるとき) に記録する (`Corp/Twenty.cs`。GraphQL で、人をメールで探して無ければ作り、
  会社の欄があれば名前で探して無ければ作り、独自のオブジェクト「お問い合わせ」(`inquiry`) とタスクを作る)。
  通知は Twenty のワークフロー「お問い合わせを Matrix に通知」が、お問い合わせの `notification` の文面を hookshot の webhook に送る。
  Twenty に記録できなかった (落ちている・キーが無い) ときは、今までどおり `CONTACT_WEBHOOK_URL` (matrix-hookshot の汎用 webhook) に
  `{"text": "<Markdown>"}` を直接送る (Twenty に記録できなかった、と書き添える)。
  文面の入力は Markdown として解釈されないよう、すべてコード (インラインコードとコードブロック) に入れ、`@` の後ろに幅の無い空白を挟む
  (`@room` で部屋全員に通知させない)。入力の中身はログに出さない。
  JavaScript があればページが fetch で送り、無ければ普通のフォームの送信になる (成功は完了のページへ 303、失敗はフォームに入力とエラーを書き戻して返す)
- **トップの言語の振り分け。** `/` (GET・HEAD) で、日本語より英語などを好む人 (`Accept-Language` のいちばん前が `ja`・`ja-*`・`*` 以外) を `/en/` へ 302 で送る (クエリは残す。`Shared/Lang.cs`)。
  ヘッダが無い (クローラーなど) ときは送らない。ヘッダーの言語の切り替えを押すと Cookie `lang` (`ja`・`en`、1 年) が置かれ、これが `Accept-Language` より勝つ。
  Cookie が無くても、サイトの中から (`Referer` が同じホスト) 来たときは送らない。`/` の答えには `Vary: Accept-Encoding, Accept-Language, Cookie` を付ける
- **`GET /healthz`** — 200 を返す (k8s のプローブ)


ページは都度検証、`/assets/` は長期キャッシュ、`/static/` は 1 週間。ブラウザが br を受け付ければ br で返す (最初に求められたときに一度だけ圧縮する)。

### 環境変数

| 名前                  |                                                                                                     |
| --------------------- | --------------------------------------------------------------------------------------------------- |
| `CONTACT_WEBHOOK_URL` | 問い合わせを送る hookshot の汎用 webhook の URL                                                     |
| `TWENTY_API_KEY`      | 問い合わせを記録する Twenty の API キー (ロール「corp のお問い合わせ」)。無ければ Twenty を使わない |
| `TWENTY_URL`          | Twenty の URL (既定 `https://t.doany.io`。クラスタでは `http://twenty.twenty.svc:3000`)             |
| `TWENTY_ASSIGNEE_ID`  | タスクの担当にする Twenty のワークスペースのメンバーの ID (任意)                                    |
| `TURNSTILE_SECRET`    | Cloudflare Turnstile の「doany.io」ウィジェット (yosegaki と同じ) のシークレットキー                |
| `TURNSTILE_SITE_KEY`  | 同じウィジェットのサイトキー (既定は本番のキー)                                                     |
| `PORT`                | 待ち受けるポート (既定 8080)                                                                        |

`TURNSTILE_SECRET` か、送り先 (`CONTACT_WEBHOOK_URL` と `TWENTY_API_KEY` のどちらも) が無ければ、問い合わせは 503 を返す (ページの配信はできる)。

## 開発

Docker だけで足りる。Turnstile は Cloudflare のテスト用のキー (常に通る) を使う。

```shell
docker build --target test .   # テスト
docker build -t site .
docker run --rm -p 8080:8080 -e TURNSTILE_SITE_KEY=1x00000000000000000000AA -e TURNSTILE_SECRET=1x0000000000000000000000000000000AA -e CONTACT_WEBHOOK_URL=https://... site
```

http://localhost:8080 。整形は `dotnet format dotnet/Doany.slnx` (CI は `--verify-no-changes` で確かめる)。

## デプロイ

main に push すると GitHub Actions (`.github/workflows/docker.yml`) がイメージを ghcr.io に公開し、
`deploy/deployment.yaml` のタグを書き換えて push する。Argo CD (danything/gitops の ApplicationSet) が `deploy/` を namespace `corp` に同期する (リポジトリは 2026-12 に corp から site に改名した。namespace・Secret の名前は corp のまま)。

- `deploy/httproute.yaml` — Cilium Gateway `doany` の `https-apex` リスナー、`doany.io`
- `deploy/secrets.sops.yaml` — `SopsSecret` (値は SOPS で暗号化)。Secret `corp-secrets` (`contact-webhook-url`・`turnstile-secret`・`twenty-api-key`) を作る (`twenty-api-key` は無くてもよい)。直すときは管理者の鍵で `sops edit` して push する

Twenty (https://t.doany.io) の側には、次のものを手で作ってある (2026-11-27)。

- 独自のオブジェクト「お問い合わせ」(`inquiry`): 名前・メール・会社・団体 (入力)・本文・言語・状態 (新規・返信済み・完了・スパム)・送信元 IP・通知の文面 (Matrix)・人・会社
- ロール「corp のお問い合わせ」: 人・会社・お問い合わせ・タスク・タスクのつながりを読んで作るだけ (消せない・設定は触れない)。`twenty-api-key` はこのロールの API キー
- ワークフロー「お問い合わせを Matrix に通知」: `inquiry.created` で、`notification` と Twenty へのリンクを hookshot の webhook (`contact-webhook-url` と同じ URL) に POST する (失敗したら 3 回やり直す)

イメージは .NET の runtime-deps の chiseled (シェルも無い) に Native AOT の実行ファイル (`/app/Doany`) と `wwwroot/` だけを置き、uid 65532 で、ルートを読み取り専用にして動かす。
