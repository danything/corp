# syntax=docker/dockerfile:1@sha256:572cebbc2b15e6f84c077742952674889cb63cd5e9b80abdffcbe587b6f19183
FROM oven/bun:1.5.0-slim@sha256:87bb0c95059d336a4f0eeb75385e4035a6027e7323ac0d91587c2fa83e44123d AS base

FROM base AS builder
WORKDIR /usr/src/app

COPY package.json bun.lock ./
RUN bun i --frozen-lockfile

COPY . .
# 手元で試すときは --build-arg PUBLIC_TURNSTILE_SITE_KEY=1x00000000000000000000AA (Cloudflare のテスト用。常に通る)。
# 空なら本番の「doany.io」ウィジェットのキー (src/config.ts)
ARG PUBLIC_TURNSTILE_SITE_KEY
# dist/ (サイトと配信用の .br) と build/server (server.ts を bun build --compile --trim で 1 つの実行ファイルにしたもの) を作る
RUN bun run build

# 配信用はシェルもパッケージマネージャも無い distroless (glibc だけ) に、実行ファイルと dist/ だけを置く。
# uid 65532 (distroless の nonroot) で動かし、ファイルは root のもののまま (読むだけ)。
# 書き込む場所は要らないので、k8s ではルートを読み取り専用にする
FROM gcr.io/distroless/base-nossl-debian13:latest@sha256:aab9cf53da97798026be648b5437aedac7ea65ef03cdc43b2a5f362e07f4f603
WORKDIR /app
COPY --from=builder /usr/src/app/build/server ./server
COPY --from=builder /usr/src/app/dist ./dist
ENV NODE_ENV=production
USER 65532:65532
EXPOSE 8080
# 死活の確認は k8s のプローブ (deploy/deployment.yaml の /healthz) でする
ENTRYPOINT ["/app/server"]
