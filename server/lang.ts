// トップ (/) の言語の振り分け。名刺の QR などで / に来た人のうち、日本語より英語などを好む人を /en/ へ送る。
//
// 決め方 (上から順に、最初に当てはまったもの)
// 1. Cookie の lang (ja か en)。サイトの言語の切り替え (Header.astro) が置く、人が選んだ言語。これが一番強い
// 2. Referer が同じサイト。サイトの中を移っている人 (/en/ から「日本語」を押したなど) は送らない
//    (Cookie を置けなかったときの受け)
// 3. Accept-Language。無ければ (クローラーなど) 送らない。日本語より好む言語があれば /en/ へ
//
// 答えは Cookie と Accept-Language で変わるので、/ の答えには Vary を付ける (Referer は付けない。
// HTML は都度検証させているので、共有のキャッシュが同じサイトから来た人の答えを使い回すことは無い)

/** 言語の切り替えが置く Cookie の名前。値は "ja" か "en" */
export const LANG_COOKIE = "lang";

/** / の答えに付ける Vary (Accept-Encoding は serveFile が付けるもの) */
export const TOP_VARY = "Accept-Encoding, Accept-Language, Cookie";

/** Cookie の lang の値。ja か en でなければ undefined */
export function langCookie(cookie: string | null): "ja" | "en" | undefined {
  if (!cookie) return undefined;
  for (const part of cookie.split(";")) {
    const eq = part.indexOf("=");
    if (eq < 0 || part.slice(0, eq).trim() !== LANG_COOKIE) continue;
    const v = part.slice(eq + 1).trim();
    if (v === "ja" || v === "en") return v;
  }
  return undefined;
}

/**
 * Accept-Language で日本語より好む言語があるか。q の大きいものが先、同じ q なら先に書いたものが先。
 * いちばん前が ja (ja-JP なども) か * なら日本語のまま。q=0 (断り) は数えない
 */
export function prefersOverJapanese(acceptLanguage: string | null): boolean {
  if (!acceptLanguage) return false;
  const ranges: { tag: string; q: number; i: number }[] = [];
  acceptLanguage.split(",").forEach((part, i) => {
    const [tag, ...params] = part.trim().split(";");
    const name = tag?.trim().toLowerCase();
    if (!name) return;
    let q = 1;
    for (const p of params) {
      const [k, v] = p.split("=");
      if (k?.trim().toLowerCase() === "q") q = Number(v?.trim());
    }
    if (!Number.isFinite(q) || q <= 0) return;
    ranges.push({ tag: name, q, i });
  });
  if (ranges.length === 0) return false;
  ranges.sort((a, b) => b.q - a.q || a.i - b.i);
  const top = ranges[0]?.tag ?? "*";
  return !(top === "*" || top === "ja" || top.startsWith("ja-"));
}

/** Referer が要求と同じホストか (サイトの中からの移動か) */
function fromSameSite(req: Request): boolean {
  const referer = req.headers.get("referer");
  if (!referer) return false;
  try {
    return new URL(referer).host === new URL(req.url).host;
  } catch {
    return false;
  }
}

/** / に来た要求を /en/ へ送るか */
export function shouldRedirectToEnglish(req: Request): boolean {
  const chosen = langCookie(req.headers.get("cookie"));
  if (chosen) return chosen === "en";
  if (fromSameSite(req)) return false;
  return prefersOverJapanese(req.headers.get("accept-language"));
}
