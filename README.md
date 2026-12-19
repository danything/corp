# corp

[doany.io](https://doany.io) — 屋号 Doa の事業者サイト。Astro で書き出した静的なページを、小さな Bun のサーバー (`server.ts`) が配信する。
見た目は [Blades](https://blades.dev/) (Pico CSS の後継) の部品だけを読み、その上に denpa の [見た目の決まり](https://github.com/danything/denpa/blob/main/docs/design.md) (塗らない・層で浮かせる・動きは CSS だけ) を土台に当てている。
トップは事業者サイトとして見せるため決まりから一歩出て、主の色の淡い光・大きさの違う件の並び (ベント)・件の中で動き続ける小さな見本・重なっていく自社サービスの画面・数え上がる数字・縁を光が回るお問い合わせのボタンを足している。
どれも CSS だけで、動かすのは透明度と transform (と数字の @property) だけ。動き続けるもの (見本と縁の光) は、画面の外では `content-visibility: auto` で止め、
ソフトウェアで描いている端末 (GPU が無い・ハードウェアアクセラレーションを切った) ではトップの小さなスクリプトが見分けて `<html data-lite>` を付け、回さない
(そうした端末では合成まで CPU がやるので、見本 4 つが見えているだけで 1 コアの 2 割ほど使う)。
ページの移り変わりは cross-document view transitions、巻いて出る件とヘッダーの浮き方は scroll-driven animations で、動きに JS は使わない。動きを減らす設定では全部止める。

日本語は `/`、英語は `/en/` 以下 (ブログと同じ作り)。

ブログは [b.doany.io](https://b.doany.io) ([danything/blog](https://github.com/danything/blog)) に移った。

## 構成

|                                    |                                                                                                                                                                                                                              |
| ---------------------------------- | ---------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------- |
| `src/pages/[...lang]/`             | ページ (`/` (事業内容は `#business`。旧 `/business/` はサーバーがここへ送る)・`/works/`・`/company/` (代表のプロフィールは `#profile`)・`/privacy/`・`/contact/`・`/contact/thanks/`)。`getStaticPaths` で日本語と英語を作る |
| `src/i18n/languages/`              | 文言 (`ja.ts`・`en.ts`)。英語版は日本語版と同じ形にする                                                                                                                                                                      |
| `src/config.ts`                    | 事業者の情報とリンク (サービス・実績・OSS・SNS)                                                                                                                                                                              |
| `src/components/ContactForm.astro` | 問い合わせフォーム。Turnstile のスクリプトは `/contact/` でだけ読む                                                                                                                                                          |
| `src/styles/main.css`              | 全ページの土台 (`Layout.astro` が読む)。全ページで使う Blades の部品・トークン (`--doa-*`)・地と字・ボタン・動き。ほかの見た目は各 `.astro` の `<style>`                                                                     |
| `server.ts`                        | 配信サーバー。`server/` に中身 (`static.ts`・`contact.ts`・`contact-page.ts`・`markdown.ts`・`rate-limit.ts`)                                                                                                                |
| `tests/`                           | サーバーのテスト (`bun test`)                                                                                                                                                                                                |
| `deploy/`                          | k8s のマニフェスト。Argo CD が同期する (`deploy/argocd.yaml`)                                                                                                                                                                |

## サーバー

`dist/` のファイルを返すほかに、次のことだけをする。

- **旧ブログの URL の転送。** GET・HEAD で `dist/` に無いパスは、`https://b.doany.io` の同じパス (とクエリ) へ 301 で送る
  (`/posts/renewal/` → `https://b.doany.io/posts/renewal/`)。ページのパスに `/` が無ければ `/` 付きへ 301 (`/contact` → `/contact/`)。
  判定は起動時に読んだ `dist/` のファイルの一覧だけで決める。`/.well-known/matrix/*` は Gateway で Matrix へ向けているので来ない。
  **事業者サイトに足すページの名前は、ブログのパス (`/about/`・`/archive/`・`/posts/` など) とぶつけないこと** (ぶつけると旧ブログの URL が転送されなくなる)
- **無くなったページの転送。** 事業内容 (`/business/`・`/en/business/`) はトップの節にしたので、ブログへ送る前にトップの `#business` へ 301 で送る (クエリは残す。`server/static.ts` の `MOVED`)
- **`POST /api/contact`** — 問い合わせ。JSON かフォームの送信 (`application/x-www-form-urlencoded`) を受け、
  入力を確かめ (名前・メール・本文は必須、会社は任意)、見えない項目 (`website`) に値があればボットとみなして送ったふりをし、
  IP ごとに 1 時間 5 回まで (`CF-Connecting-IP`、無ければ `X-Forwarded-For`)、Turnstile のトークンを Cloudflare に確かめてから、
  Twenty (`TWENTY_API_KEY` があるとき) に記録する (`server/twenty.ts`。GraphQL で、人をメールで探して無ければ作り、
  会社の欄があれば名前で探して無ければ作り、独自のオブジェクト「お問い合わせ」(`inquiry`) とタスクを作る)。
  通知は Twenty のワークフロー「お問い合わせを Matrix に通知」が、お問い合わせの `notification` の文面を hookshot の webhook に送る。
  Twenty に記録できなかった (落ちている・キーが無い) ときは、今までどおり `CONTACT_WEBHOOK_URL` (matrix-hookshot の汎用 webhook) に
  `{"text": "<Markdown>"}` を直接送る (Twenty に記録できなかった、と書き添える)。
  文面の入力は Markdown として解釈されないよう、すべてコード (インラインコードとコードブロック) に入れ、`@` の後ろに幅の無い空白を挟む
  (`@room` で部屋全員に通知させない)。入力の中身はログに出さない。
  JavaScript があればページが fetch で送り、無ければ普通のフォームの送信になる (成功は完了のページへ 303、失敗はフォームに入力とエラーを書き戻して返す)
- **トップの言語の振り分け。** `/` (GET・HEAD) で、日本語より英語などを好む人 (`Accept-Language` のいちばん前が `ja`・`ja-*`・`*` 以外) を `/en/` へ 302 で送る (クエリは残す。`server/lang.ts`)。
  ヘッダが無い (クローラーなど) ときは送らない。ヘッダーの言語の切り替えを押すと Cookie `lang` (`ja`・`en`、1 年) が置かれ、これが `Accept-Language` より勝つ。
  Cookie が無くても、サイトの中から (`Referer` が同じホスト) 来たときは送らない。`/` の答えには `Vary: Accept-Encoding, Accept-Language, Cookie` を付ける
- **`GET /healthz`** — 200 を返す (k8s のプローブ)

`_astro/` は長期キャッシュ、HTML などは都度検証。ビルドで書き出した `.br` があり、ブラウザが受け付ければそちらを返す。

### 環境変数

| 名前                  |                                                                                                     |
| --------------------- | --------------------------------------------------------------------------------------------------- |
| `CONTACT_WEBHOOK_URL` | 問い合わせを送る hookshot の汎用 webhook の URL                                                     |
| `TWENTY_API_KEY`      | 問い合わせを記録する Twenty の API キー (ロール「corp のお問い合わせ」)。無ければ Twenty を使わない |
| `TWENTY_URL`          | Twenty の URL (既定 `https://t.doany.io`。クラスタでは `http://twenty.twenty.svc:3000`)             |
| `TWENTY_ASSIGNEE_ID`  | タスクの担当にする Twenty のワークスペースのメンバーの ID (任意)                                    |
| `TURNSTILE_SECRET`    | Cloudflare Turnstile の「doany.io」ウィジェット (yosegaki と同じ) のシークレットキー                |
| `PORT`                | 待ち受けるポート (既定 8080)                                                                        |
| `DIST_DIR`            | 配信するディレクトリ (既定 `./dist`)                                                                |

`TURNSTILE_SECRET` か、送り先 (`CONTACT_WEBHOOK_URL` と `TWENTY_API_KEY` のどちらも) が無ければ、問い合わせは 503 を返す (ページの配信はできる)。
ビルド時の `PUBLIC_TURNSTILE_SITE_KEY` でサイトキーを差し替えられる (無ければ本番のキー)。

## 開発

```shell
bun install
bun run dev        # http://localhost:4321 (Astro の開発サーバー。/api/contact と転送は無い)
```

サーバーごと試すときはビルドしてから起動する。Turnstile は Cloudflare のテスト用のキー (常に通る) を使う。

```shell
PUBLIC_TURNSTILE_SITE_KEY=1x00000000000000000000AA bun run build
TURNSTILE_SECRET=1x0000000000000000000000000000000AA CONTACT_WEBHOOK_URL=https://... bun server.ts
```

http://localhost:8080

```shell
bun run lint       # bun lint (Bun の既定の規則)・整形の確かめ (bun fmt --check)・型チェック (bun check。.astro は @astrojs/ts-content-mapper で)
bun run format     # bun lint --fix で直せるものを直し、bun fmt で整形する
bun test           # サーバーのテスト
bun run build      # dist/ (サイトと .br) と build/server (server.ts を 1 つの実行ファイルにしたもの)
```

Docker で動かす場合:

```shell
docker build -t corp --build-arg PUBLIC_TURNSTILE_SITE_KEY=1x00000000000000000000AA .
docker run --rm -p 8080:8080 -e TURNSTILE_SECRET=1x0000000000000000000000000000000AA -e CONTACT_WEBHOOK_URL=https://... corp
```

## デプロイ

main に push すると GitHub Actions (`.github/workflows/docker.yml`) がイメージを ghcr.io に公開し、
`deploy/deployment.yaml` のタグを書き換えて push する。Argo CD (danything/gitops の ApplicationSet) が `deploy/` を namespace `corp` に同期する。

- `deploy/httproute.yaml` — Cilium Gateway `doany` の `https-apex` リスナー、`doany.io`
- `deploy/secrets.sops.yaml` — `SopsSecret` (値は SOPS で暗号化)。Secret `corp-secrets` (`contact-webhook-url`・`turnstile-secret`・`twenty-api-key`) を作る (`twenty-api-key` は無くてもよい)。直すときは管理者の鍵で `sops edit` して push する

Twenty (https://t.doany.io) の側には、次のものを手で作ってある (2026-11-27)。

- 独自のオブジェクト「お問い合わせ」(`inquiry`): 名前・メール・会社・団体 (入力)・本文・言語・状態 (新規・返信済み・完了・スパム)・送信元 IP・通知の文面 (Matrix)・人・会社
- ロール「corp のお問い合わせ」: 人・会社・お問い合わせ・タスク・タスクのつながりを読んで作るだけ (消せない・設定は触れない)。`twenty-api-key` はこのロールの API キー
- ワークフロー「お問い合わせを Matrix に通知」: `inquiry.created` で、`notification` と Twenty へのリンクを hookshot の webhook (`contact-webhook-url` と同じ URL) に POST する (失敗したら 3 回やり直す)

イメージは distroless (glibc だけ。Bun は入れない) に `build/server` (`bun build --compile --trim` の実行ファイル) と `dist/` だけを置き、uid 65532 で、ルートを読み取り専用にして動かす。
