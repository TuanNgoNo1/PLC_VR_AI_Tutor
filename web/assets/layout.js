// Bố cục hai chế độ: Học (Học + AI, ba panel Lab thu gọn) và Thực hành (đủ năm panel, đổi kích thước).
const layoutKey = "pdtwin-bai2-v8-layout";
const defaults = {mode: "learn", learn: 64, left: 27, right: 29, lesson: 62, monitor: 64};

export function load(key, fallback) {
  try { return JSON.parse(localStorage.getItem(key)) ?? fallback; }
  catch { return fallback; }
}

export function save(key, value) {
  try { localStorage.setItem(key, JSON.stringify(value)); }
  catch { /* Storage có thể bị tắt trong chế độ riêng tư hoặc khi nhúng. */ }
}

export function setupLayout(onMode = () => {}) {
  const body = document.body;
  const workspace = document.querySelector("#workspace");
  const lessonStack = document.querySelector("#lesson-stack");
  const monitorStack = document.querySelector("#monitor-stack");
  const lessonHandle = document.querySelector('[data-resize="lesson"]');
  const sizes = Object.assign({...defaults}, load(layoutKey, {}));
  const clamp = (v, a, b) => Math.max(a, Math.min(b, v));
  const learn = () => sizes.mode === "learn";

  function apply() {
    sizes.learn = clamp(sizes.learn, 40, 78);
    sizes.left = clamp(sizes.left, 20, 55);
    sizes.right = clamp(sizes.right, 18, 75 - sizes.left);
    sizes.lesson = clamp(sizes.lesson, 30, 75);
    sizes.monitor = clamp(sizes.monitor, 25, 75);
    workspace.style.setProperty("--left", sizes.left + "fr");
    workspace.style.setProperty("--right", sizes.right + "fr");
    workspace.style.setProperty("--center", (100 - sizes.left - sizes.right) + "fr");
    const top = learn() ? sizes.learn : sizes.lesson;
    lessonStack.style.setProperty("--top", top + "fr");
    lessonStack.style.setProperty("--bottom", (100 - top) + "fr");
    monitorStack.style.setProperty("--top", sizes.monitor + "fr");
    monitorStack.style.setProperty("--bottom", (100 - sizes.monitor) + "fr");
    lessonHandle.setAttribute("aria-orientation", learn() ? "vertical" : "horizontal");
    for (const h of document.querySelectorAll("[data-resize]")) {
      const k = h.dataset.resize === "lesson" && learn() ? "learn" : h.dataset.resize;
      h.setAttribute("aria-valuenow", String(Math.round(sizes[k])));
    }
  }

  function setMode(mode) {
    closePanel();
    sizes.mode = mode === "practice" ? "practice" : "learn";
    body.classList.toggle("mode-learn", learn());
    body.classList.toggle("mode-practice", !learn());
    for (const b of document.querySelectorAll("[data-mode]")) b.setAttribute("aria-pressed", String(b.dataset.mode === sizes.mode));
    apply();
    save(layoutKey, sizes);
    onMode(sizes.mode);
  }

  for (const handle of document.querySelectorAll("[data-resize]")) {
    let drag = null;
    const keyOf = () => handle.dataset.resize === "lesson" && learn() ? "learn" : handle.dataset.resize;
    const horizontalDrag = () => ["left", "right", "learn"].includes(keyOf());
    const host = () => ({left: workspace, right: workspace, learn: lessonStack, lesson: lessonStack, monitor: monitorStack})[keyOf()];
    handle.addEventListener("pointerdown", (event) => {
      if (event.button !== 0 || drag) return;
      const rect = host().getBoundingClientRect(), x = horizontalDrag();
      drag = {start: x ? event.clientX : event.clientY, span: x ? rect.width : rect.height, initial: sizes[keyOf()], key: keyOf()};
      handle.setPointerCapture(event.pointerId);
      body.classList.add("dragging"); handle.classList.add("is-dragging");
    });
    handle.addEventListener("pointermove", (event) => {
      if (!drag) return;
      const sign = drag.key === "right" ? -1 : 1;
      const point = horizontalDrag() ? event.clientX : event.clientY;
      sizes[drag.key] = drag.initial + sign * 100 * (point - drag.start) / drag.span;
      apply();
    });
    handle.addEventListener("lostpointercapture", () => {
      drag = null; body.classList.remove("dragging"); handle.classList.remove("is-dragging"); save(layoutKey, sizes);
    });
    handle.addEventListener("keydown", (event) => {
      const x = horizontalDrag(), keys = x ? ["ArrowLeft", "ArrowRight"] : ["ArrowUp", "ArrowDown"];
      if (!keys.includes(event.key)) return;
      event.preventDefault();
      const k = keyOf(), sign = k === "right" ? -1 : 1;
      sizes[k] += (event.key === keys[0] ? -2 : 2) * sign; apply(); save(layoutKey, sizes);
    });
  }

  // Phóng to / thu nhỏ panel. Panel giữ nguyên trong DOM nên không mất tiến độ, hội thoại hay iframe.
  let expanded = null;
  function closePanel() {
    if (!expanded) return;
    const button = expanded;
    expanded = null;
    document.getElementById(button.dataset.expand).classList.remove("expanded");
    workspace.classList.remove("has-expanded");
    button.querySelector("use").setAttribute("href", "#i-expand");
    button.setAttribute("aria-pressed", "false");
    button.setAttribute("aria-label", button.title);
    button.focus({preventScroll: true});
  }
  for (const button of document.querySelectorAll("[data-expand]")) {
    button.setAttribute("aria-pressed", "false");
    button.addEventListener("click", () => {
      const same = expanded === button;
      closePanel();
      if (same) return;
      expanded = button;
      document.getElementById(button.dataset.expand).classList.add("expanded");
      workspace.classList.add("has-expanded");
      button.querySelector("use").setAttribute("href", "#i-close");
      button.setAttribute("aria-pressed", "true");
      button.setAttribute("aria-label", "Thu nhỏ panel");
    });
  }
  // Bấm vào thanh tiêu đề của panel Lab đang thu gọn cũng mở nó.
  for (const head of document.querySelectorAll(".lab-panel .panel-head")) {
    head.addEventListener("click", (event) => {
      if (!learn() || event.target.closest("button, a")) return;
      head.querySelector("[data-expand]").click();
    });
  }
  document.addEventListener("keydown", (event) => {
    if (event.key === "Escape" && !document.querySelector("dialog[open]")) closePanel();
  });
  for (const b of document.querySelectorAll("[data-mode]")) b.addEventListener("click", () => setMode(b.dataset.mode));
  document.querySelector("#open-help").addEventListener("click", () => document.querySelector("#help-dialog").showModal());
  setMode(sizes.mode);
  return {setMode, mode: () => sizes.mode};
}
