import { describe, expect, test } from "bun:test";

import {
  langCookie,
  prefersOverJapanese,
  shouldRedirectToEnglish,
} from "../server/lang";

describe("prefersOverJapanese", () => {
  test("ヘッダが無い・空なら送らない", () => {
    expect(prefersOverJapanese(null)).toBe(false);
    expect(prefersOverJapanese("")).toBe(false);
  });

  test("いちばん前が日本語なら送らない", () => {
    expect(prefersOverJapanese("ja")).toBe(false);
    expect(prefersOverJapanese("ja-JP,ja;q=0.9,en-US;q=0.8,en;q=0.7")).toBe(
      false,
    );
    expect(prefersOverJapanese("en;q=0.5, JA")).toBe(false);
  });

  test("日本語より英語などを好むなら送る", () => {
    expect(prefersOverJapanese("en-US")).toBe(true);
    expect(prefersOverJapanese("en-US,en;q=0.9,ja;q=0.8")).toBe(true);
    expect(prefersOverJapanese("fr-FR,fr;q=0.9")).toBe(true);
    expect(prefersOverJapanese("ja;q=0.5, zh-TW")).toBe(true);
  });

  test("同じ q なら先に書いたもの", () => {
    expect(prefersOverJapanese("en, ja")).toBe(true);
    expect(prefersOverJapanese("ja, en")).toBe(false);
  });

  test("* だけや q=0 の断りでは送らない", () => {
    expect(prefersOverJapanese("*")).toBe(false);
    expect(prefersOverJapanese("en;q=0")).toBe(false);
    expect(prefersOverJapanese("en;q=0, ja;q=0.1")).toBe(false);
    expect(prefersOverJapanese("en;q=abc")).toBe(false);
  });
});

describe("langCookie", () => {
  test("lang の ja・en を読む", () => {
    expect(langCookie("lang=en")).toBe("en");
    expect(langCookie("a=1; lang=ja; b=2")).toBe("ja");
  });

  test("無い・知らない値・似た名前は undefined", () => {
    expect(langCookie(null)).toBeUndefined();
    expect(langCookie("lang=fr")).toBeUndefined();
    expect(langCookie("xlang=en")).toBeUndefined();
  });
});

describe("shouldRedirectToEnglish", () => {
  const req = (headers: Record<string, string>) =>
    new Request("https://doany.io/", { headers });

  test("Cookie の選択が Accept-Language より勝つ", () => {
    expect(
      shouldRedirectToEnglish(
        req({ "Accept-Language": "en-US", Cookie: "lang=ja" }),
      ),
    ).toBe(false);
    expect(
      shouldRedirectToEnglish(
        req({ "Accept-Language": "ja", Cookie: "lang=en" }),
      ),
    ).toBe(true);
  });

  test("サイトの中から来たら送らない", () => {
    expect(
      shouldRedirectToEnglish(
        req({
          "Accept-Language": "en-US",
          Referer: "https://doany.io/en/company/",
        }),
      ),
    ).toBe(false);
  });

  test("ほかのサイトから来たら Accept-Language で決める", () => {
    expect(
      shouldRedirectToEnglish(
        req({ "Accept-Language": "en-US", Referer: "https://example.com/" }),
      ),
    ).toBe(true);
    expect(
      shouldRedirectToEnglish(
        req({ "Accept-Language": "en-US", Referer: "not a url" }),
      ),
    ).toBe(true);
  });
});
