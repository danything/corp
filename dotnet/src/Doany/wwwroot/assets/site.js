/*
 * 全ページで読む 1 本のスクリプト。動きは CSS だけで、ここは次の 4 つだけ。どれも data 属性のある要素があるときだけ動く
 * - 言語の切り替え ([data-lang-switch]): 選んだ言語を Cookie の lang に置く (1 年)。トップ (/) を開いたときに
 *   サーバーが Accept-Language より先にこれを見る (Shared/Lang.cs)。言語の設定のほかには使わない
 * - 明暗の切り替え ([data-theme-switch]): 押すたびに OS に合わせる → OS と逆 → OS と同じ → OS に合わせる と回る。
 *   選んだものは localStorage の theme に置き、<html data-theme> で CSS に効かせる (描く前に戻すのは Head.cshtml)
 * - トップ (.bento): ソフトウェアで描いている端末を見分けて <html data-lite> を付け、動き続ける飾りを止める
 * - 問い合わせ (form[data-contact]): fetch で送る (JavaScript が無ければ普通のフォームの送信になる)
 */

for (const link of document.querySelectorAll("[data-lang-switch]")) {
  link.addEventListener("click", () => {
    const secure = location.protocol === "https:" ? "; Secure" : "";
    document.cookie = `lang=${link.dataset.langSwitch}; Path=/; Max-Age=31536000; SameSite=Lax${secure}`;
  });
}

/* 回る順。OS に合わせるの次は OS と逆の明暗にして、1 回目の押下で必ず見た目が変わるようにする */
const themeOrder = () =>
  matchMedia("(prefers-color-scheme: dark)").matches ? ["auto", "light", "dark"] : ["auto", "dark", "light"];

const currentTheme = () => {
  const t = document.documentElement.dataset.theme;
  return t === "light" || t === "dark" ? t : "auto";
};

const showTheme = (button, mode) => {
  button.dataset.mode = mode;
  const label = button.dataset[`label${mode[0].toUpperCase()}${mode.slice(1)}`] ?? "";
  button.setAttribute("aria-label", label);
  button.title = label;
};

for (const button of document.querySelectorAll("[data-theme-switch]")) {
  showTheme(button, currentTheme());
  /* 裏で描いたページが開かれたら、合わせ直した明暗 (Head.cshtml) をボタンにも出す */
  document.addEventListener("prerenderingchange", () => showTheme(button, currentTheme()), { once: true });
  button.addEventListener("click", () => {
    const modes = themeOrder();
    const next = modes[(modes.indexOf(currentTheme()) + 1) % modes.length];
    if (next === "auto") delete document.documentElement.dataset.theme;
    else document.documentElement.dataset.theme = next;
    try {
      if (next === "auto") localStorage.removeItem("theme");
      else localStorage.setItem("theme", next);
    } catch {
      /* 保存できない (プライベートブラウズなど) ときは、このページの間だけ効く */
    }
    showTheme(button, next);
  });
}

/*
 * ソフトウェアで描いている端末 (GPU が無い・ハードウェアアクセラレーションを切ったブラウザ) では合成まで CPU がやるので、
 * 止まって見ているだけで CPU を使い続ける (GPU を切った Chrome で、見本 4 つが見えていると 1 コアの 2 割ほど)。
 * WebGL の描き手の名前で見分ける (Chrome は SwiftShader、Mesa は llvmpipe・softpipe、Windows は Microsoft Basic Render Driver)。
 * WebGL を作れないときもソフトウェアとみなす。結果はどこにも残さず、トップを開くたびに手の空いたときに 1 回だけ見る
 */
if (document.querySelector(".bento")) {
  const detect = () => {
    const gl = document.createElement("canvas").getContext("webgl");
    const info = gl?.getExtension("WEBGL_debug_renderer_info");
    const renderer = info ? String(gl?.getParameter(info.UNMASKED_RENDERER_WEBGL)) : "";
    gl?.getExtension("WEBGL_lose_context")?.loseContext();
    if (!gl || /swiftshader|llvmpipe|softpipe|basic render/i.test(renderer)) document.documentElement.dataset.lite = "";
  };
  if ("requestIdleCallback" in window) requestIdleCallback(detect);
  else setTimeout(detect, 0);
}

/*
 * 入力の検査はブラウザ (required・maxlength・type="email") に任せ、サーバーの結果だけを表示する。
 * 応答は Contact.cs の { ok } か { ok: false, error, fields }
 */
const form = document.querySelector("form[data-contact]");
if (form) {
  const fields = ["name", "email", "company", "message"];
  const status = form.querySelector("[data-contact-status]");
  const button = form.querySelector("button[type=submit]");

  const showError = (code, invalid = []) => {
    for (const name of fields) {
      const el = form.elements.namedItem(name);
      if (!(el instanceof HTMLInputElement || el instanceof HTMLTextAreaElement)) continue;
      if (invalid.includes(name)) {
        el.setAttribute("aria-invalid", "true");
        el.setAttribute("aria-describedby", `${name}-error`);
      } else {
        el.removeAttribute("aria-invalid");
        el.removeAttribute("aria-describedby");
      }
    }
    status.textContent = status.getAttribute(`data-msg-${code}`) ?? status.getAttribute("data-msg-unavailable") ?? "";
    status.hidden = false;
    status.focus();
  };

  form.addEventListener("submit", async (event) => {
    event.preventDefault();
    if (button.disabled) return;
    const label = button.textContent;
    button.disabled = true;
    button.setAttribute("aria-busy", "true");
    button.textContent = button.dataset.sending ?? label;
    try {
      const res = await fetch(form.action, {
        method: "POST",
        headers: { Accept: "application/json" },
        body: new URLSearchParams(new FormData(form)),
      });
      const data = await res.json().catch(() => ({}));
      if (res.ok && data.ok) {
        location.assign(form.dataset.thanks ?? "/");
        return;
      }
      showError(data.error ?? "unavailable", data.fields);
    } catch {
      showError("network");
    }
    /* トークンは 1 回しか使えないので、送り直せるように取り直す */
    window.turnstile?.reset();
    button.disabled = false;
    button.removeAttribute("aria-busy");
    button.textContent = label;
  });
}
