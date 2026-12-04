const defaults = {left: 30, right: 28, lesson: 56, monitor: 53};
const presets = {
  default: defaults,
  learn: {left: 39, right: 23, lesson: 49, monitor: 53},
  code: {left: 25, right: 23, lesson: 58, monitor: 54},
  monitor: {left: 25, right: 39, lesson: 52, monitor: 63}
};
const layoutKey = "pdtwin-bai2-v3-layout";

export function load(key, fallback) {
  try { return JSON.parse(localStorage.getItem(key)) ?? fallback; }
  catch { return fallback; }
}

export function save(key, value) {
  try { localStorage.setItem(key, JSON.stringify(value)); }
  catch { /* Storage can be disabled in private or embedded contexts. */ }
}

export function setupLayout() {
  const workspace = document.querySelector("#workspace");
  const stacks = {
    lesson: document.querySelector("#lesson-stack"),
    monitor: document.querySelector("#monitor-stack")
  };
  const handles = [...document.querySelectorAll("[data-resize]")];
  const buttons = [...document.querySelectorAll("[data-preset]")];
  const sizes = {...defaults};
  const saved = load(layoutKey, {});
  const clamp = (value, min, max) => Math.max(min, Math.min(max, value));

  function change(key, value) {
    if (!Number.isFinite(value)) return;
    const vertical = key === "left" || key === "right";
    const opposite = key === "left" ? "right" : "left";
    sizes[key] = vertical ? clamp(value, 21, 74 - sizes[opposite]) : clamp(value, 33, 68);
    workspace.style.setProperty("--left", sizes.left + "fr");
    workspace.style.setProperty("--right", sizes.right + "fr");
    workspace.style.setProperty("--center", (100 - sizes.left - sizes.right) + "fr");
    for (const [panel, stack] of Object.entries(stacks)) {
      stack.style.setProperty("--top", sizes[panel] + "fr");
      stack.style.setProperty("--bottom", (100 - sizes[panel]) + "fr");
    }
    for (const handle of handles) {
      const id = handle.dataset.resize;
      const isColumn = id === "left" || id === "right";
      handle.setAttribute("aria-valuemin", isColumn ? "21" : "33");
      handle.setAttribute("aria-valuemax", isColumn ? String(Math.round(74 - sizes[id === "left" ? "right" : "left"])) : "68");
      handle.setAttribute("aria-valuenow", String(Math.round(sizes[id])));
    }
    for (const button of buttons) {
      const preset = presets[button.dataset.preset];
      button.setAttribute("aria-pressed", String(Object.keys(preset).every((key) => sizes[key] === preset[key])));
    }
  }

  for (const key of Object.keys(defaults)) {
    if (Number.isFinite(saved[key])) sizes[key] = saved[key];
  }
  sizes.left = clamp(sizes.left, 21, 53);
  sizes.right = clamp(sizes.right, 21, 74 - sizes.left);
  for (const key of Object.keys(defaults)) change(key, sizes[key]);
  for (const handle of handles) {
    const key = handle.dataset.resize;
    const column = key === "left" || key === "right";
    const sign = key === "right" ? -1 : 1;
    let drag = null;
    handle.addEventListener("pointerdown", (event) => {
      if (event.button !== 0 || drag) return;
      const rect = (column ? workspace : stacks[key]).getBoundingClientRect();
      drag = {start: column ? event.clientX : event.clientY, span: column ? rect.width : rect.height, initial: sizes[key]};
      handle.setPointerCapture(event.pointerId);
      document.body.classList.add("dragging");
      handle.classList.add("is-dragging");
    });
    handle.addEventListener("pointermove", (event) => {
      if (!drag) return;
      const point = column ? event.clientX : event.clientY;
      change(key, drag.initial + sign * 100 * (point - drag.start) / drag.span);
    });
    handle.addEventListener("lostpointercapture", () => {
      drag = null;
      document.body.classList.remove("dragging");
      handle.classList.remove("is-dragging");
      save(layoutKey, sizes);
    });
    handle.addEventListener("keydown", (event) => {
      const keys = column ? ["ArrowLeft", "ArrowRight"] : ["ArrowUp", "ArrowDown"];
      if (!keys.includes(event.key)) return;
      event.preventDefault();
      change(key, sizes[key] + (event.key === keys[0] ? -2 : 2) * sign);
      save(layoutKey, sizes);
    });
  }
  for (const button of buttons) {
    button.addEventListener("click", () => {
      Object.assign(sizes, presets[button.dataset.preset]);
      change("left", sizes.left);
      save(layoutKey, sizes);
    });
  }

  const expanders = document.querySelectorAll("[data-expand]");
  let expanded;
  function closePanel() {
    if (!expanded) return;
    document.getElementById(expanded.dataset.expand).classList.remove("expanded");
    expanded.querySelector("use").setAttribute("href", "#i-expand");
    expanded.setAttribute("aria-pressed", "false");
    expanded.setAttribute("aria-label", expanded.title);
    expanded.focus();
    expanded = null;
  }
  for (const button of expanders) {
    button.setAttribute("aria-pressed", "false");
    button.addEventListener("click", () => {
      const same = expanded === button;
      closePanel();
      if (same) return;
      expanded = button;
      document.getElementById(button.dataset.expand).classList.add("expanded");
      button.querySelector("use").setAttribute("href", "#i-close");
      button.setAttribute("aria-pressed", "true");
      button.setAttribute("aria-label", "Thu nhỏ panel");
      button.focus();
    });
  }
  document.addEventListener("keydown", (event) => {
    if (event.key === "Escape" && !document.querySelector("dialog[open]")) closePanel();
  });
  document.querySelector("#open-help").addEventListener("click", () => document.querySelector("#help-dialog").showModal());
}
