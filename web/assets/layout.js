const defaults = {left: 30, right: 28, lesson: 56, monitor: 53};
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
  }

  for (const key of Object.keys(defaults)) change(key, saved[key] ?? defaults[key]);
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
    });
    handle.addEventListener("pointermove", (event) => {
      if (!drag) return;
      const point = column ? event.clientX : event.clientY;
      change(key, drag.initial + sign * 100 * (point - drag.start) / drag.span);
    });
    handle.addEventListener("lostpointercapture", () => {
      drag = null;
      document.body.classList.remove("dragging");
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
  document.querySelector("#reset-layout").addEventListener("click", () => {
    Object.assign(sizes, defaults);
    change("left", defaults.left);
    save(layoutKey, sizes);
  });
}
