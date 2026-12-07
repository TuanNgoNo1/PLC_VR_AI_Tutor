import {mountCourse} from "./course.js?v=11";
import {setupLayout} from "./layout.js?v=11";
import {recordMono, MAX_SECONDS} from "./voice.js?v=11";
import {startLab, latestTelemetry} from "./lab.js?v=11";

// ?staff=1 hiện trạng thái Lab và chế độ AI cho người quản trị; sinh viên không cần thấy.
if (new URLSearchParams(location.search).has("staff")) document.body.classList.add("staff");

// Chọn giao diện: lưu trong trình duyệt, mặc định PTIT.
const THEME_KEY = "bai2-theme";
const THEMES = ["ptit", "paper", "glass"];
function applyTheme(name) {
  const theme = THEMES.includes(name) ? name : "ptit";
  document.documentElement.dataset.theme = theme;
  for (const b of document.querySelectorAll("[data-theme-choice]")) b.setAttribute("aria-checked", String(b.dataset.themeChoice === theme));
  try { localStorage.setItem(THEME_KEY, theme); } catch {}
}
let savedTheme = "ptit";
try { savedTheme = localStorage.getItem(THEME_KEY) || "ptit"; } catch {}
applyTheme(savedTheme);
{
  const toggle = document.getElementById("open-theme"), menu = document.getElementById("theme-menu");
  const close = () => { menu.hidden = true; toggle.setAttribute("aria-expanded", "false"); };
  toggle.addEventListener("click", (e) => { e.stopPropagation(); menu.hidden = !menu.hidden; toggle.setAttribute("aria-expanded", String(!menu.hidden)); });
  menu.addEventListener("click", (e) => { const b = e.target.closest("[data-theme-choice]"); if (b) { applyTheme(b.dataset.themeChoice); close(); } });
  document.addEventListener("click", (e) => { if (!menu.hidden && !menu.contains(e.target)) close(); });
  document.addEventListener("keydown", (e) => { if (e.key === "Escape") close(); });
}

const get = (id) => document.getElementById(id);
// crypto.randomUUID chỉ có trên HTTPS/localhost; trang Lab chạy HTTP nên cần phương án dự phòng.
const sessionId = globalThis.crypto?.randomUUID?.() ??
  Array.from(crypto.getRandomValues(new Uint8Array(16)), (b) => b.toString(16).padStart(2, "0")).join("");
let ready = false;

function node(tag, text, className) {
  const el = document.createElement(tag);
  if (text) el.textContent = text;
  if (className) el.className = className;
  return el;
}

const svgSpace = "http://www.w3.org/2000/svg";
function icon(name, className = "icon") {
  const drawing = document.createElementNS(svgSpace, "svg");
  drawing.setAttribute("class", className);
  drawing.setAttribute("aria-hidden", "true");
  const use = document.createElementNS(svgSpace, "use");
  use.setAttribute("href", "#i-" + name);
  drawing.append(use);
  return drawing;
}

// Ngữ cảnh gửi AI: module, bước, lệnh đang chọn, bài tập, câu trả lời sai, mức gợi ý, tiến độ, telemetry hợp lệ.
function withTelemetry(ctx) {
  const telemetry = document.body.classList.contains("lab-mode") ? latestTelemetry() : null;
  if (telemetry) ctx.practice_state = Object.assign({}, ctx.practice_state, {telemetry});
  return ctx;
}
function context() { return withTelemetry(course.context()); }

function updateContextBadge() {
  const c = course.current();
  get("chat-context").textContent = "Đang học: " + c.title;
}

const course = mountCourse(get("course"), {
  onAsk(text, ctx) {
    if (busy || stopCapture) { state("AI đang trả lời câu trước. Chờ một chút rồi bấm lại."); return; }
    if (document.body.classList.contains("mode-practice") === false) {
      document.querySelector("#ai-panel").scrollIntoView({block: "nearest"});
    }
    message(true, text);
    void runJob({text, context: withTelemetry(ctx)});
  },
  onChange(info) {
    if (info && Number.isInteger(info.completed)) {
      get("overall-progress").textContent = `Tiến độ · ${info.completed}/${info.total} bài`;
      get("progress").textContent = `${info.completed}/${info.total} bài hoàn thành`;
    }
    if (ready) { updateContextBadge(); renderSuggestions(); }
  }
});

async function request(path, init) {
  const response = await fetch("/tutor-api" + path, {...init, signal: AbortSignal.timeout(52000)});
  const body = await response.json().catch(() => ({}));
  if (!response.ok) throw Object.assign(new Error(typeof body.detail === "string" ? body.detail : "Không xử lý được yêu cầu."), {
    status: response.status
  });
  return body;
}

async function health() {
  try {
    const state = await request("/health", {cache: "no-store"});
    get("ai-status").textContent = state.mode === "real" ? "AI · Real" : "AI · Mock";
  } catch {
    // Chỉ lỗi kết nối mới cần sinh viên biết; trạng thái bình thường chỉ hiện với ?staff=1.
    get("ai-status").textContent = "AI tạm chưa kết nối";
    get("ai-status").classList.remove("staff-only");
  }
}

const tick = String.fromCharCode(96);
const inlineMarkdown = new RegExp("(\\*\\*[^*]+\\*\\*|" + tick + "[^" + tick + "]+" + tick + ")");
function formatInline(host, text) {
  for (const part of text.split(inlineMarkdown)) {
    if (part.startsWith("**") && part.endsWith("**") && part.length > 4) {
      host.append(node("strong", part.slice(2, -2)));
    } else if (part.startsWith(tick) && part.endsWith(tick) && part.length > 2) {
      host.append(node("code", part.slice(1, -1)));
    } else host.append(document.createTextNode(part));
  }
  return host;
}

function formatMarkdown(host, text) {
  let list;
  let code;
  for (const line of text.split(/\r?\n/)) {
    if (line.trimStart().startsWith(tick.repeat(3))) {
      list = null;
      if (code) code = null;
      else {
        code = node("code");
        const block = node("pre");
        block.append(code);
        host.append(block);
      }
      continue;
    }
    if (code) {
      code.append(document.createTextNode(line + "\n"));
      continue;
    }
    const item = line.match(/^\s*(?:(\d+)[.)]|[-*+])\s+(.+)/);
    if (item) {
      const tag = item[1] ? "ol" : "ul";
      if (list?.localName !== tag) {
        list = node(tag);
        if (item[1]) list.start = Number(item[1]);
        host.append(list);
      }
      list.append(formatInline(node("li"), item[2]));
      continue;
    }
    list = null;
    if (line.trim()) host.append(formatInline(node("p"), line));
  }
}

function message(user, text, sources = []) {
  get("chat-empty").hidden = true;
  const log = get("chat-log");
  const item = node("article", null, "message" + (user ? " user" : ""));
  const avatar = node("span", null, "avatar");
  avatar.append(icon(user ? "person" : "robot"));
  const bubble = node("div", null, "bubble");
  const metadata = node("div", null, "message-meta");
  const now = new Date();
  const time = node("time", now.toLocaleTimeString("vi-VN", {hour: "2-digit", minute: "2-digit"}));
  time.dateTime = now.toISOString();
  metadata.append(node("strong", user ? "Sinh viên" : "AI Tutor"), time);
  const content = node("div", null, "message-content");
  if (user) content.append(node("p", text));
  else formatMarkdown(content, text);
  bubble.append(metadata, content);
  if (sources.length) {
    const citations = node("div", null, "sources");
    for (const source of sources) {
      const details = node("details");
      details.append(node("summary", source.id || source.title || "Nguồn"), node("p", [source.title, source.reference].filter(Boolean).join(" · ")));
      citations.append(details);
    }
    bubble.append(citations);
  }
  item.append(avatar, bubble);
  log.append(item);
  log.scrollTop = log.scrollHeight;
}

const question = get("question");
const record = get("record");
let busy = false;
let pendingRetry = null;
let stopCapture = null;
let captureContext;
let timer;

function renderSuggestions() {
  const buttons = (course.suggestions() || []).map((text) => {
    const button = node("button", text, "chip");
    button.type = "button";
    button.title = text;
    button.disabled = Boolean(busy || stopCapture);
    button.onclick = () => {
      question.value = text;
      question.focus();
    };
    return button;
  });
  get("suggestions").replaceChildren(...buttons);
}

function state(status = "", waiting = false) {
  get("chat-feedback").hidden = !status;
  get("chat-feedback").classList.toggle("is-waiting", waiting);
  if (get("chat-status").textContent !== status) get("chat-status").textContent = status;
  get("retry").hidden = busy || Boolean(stopCapture) || !pendingRetry;
  get("send").disabled = busy || Boolean(stopCapture);
  record.disabled = busy;
  record.setAttribute("aria-pressed", String(Boolean(stopCapture)));
  const label = stopCapture ? "Dừng thu âm và gửi" : "Thu âm câu hỏi";
  record.setAttribute("aria-label", label);
  record.title = label;
  for (const button of get("suggestions").children) button.disabled = get("send").disabled;
}

function errorMessage(error) {
  if (error.status === 429) return "Đã gửi quá nhiều yêu cầu. Chờ một lát rồi thử lại.";
  if (error.status === 503) return "AI Tutor tạm thời không sẵn sàng. Hãy thử lại.";
  if (error.status === 504 || error.name === "TimeoutError") return "Yêu cầu quá thời gian. Hãy thử lại.";
  if (error instanceof TypeError) return "Mất kết nối với AI Tutor. Kiểm tra mạng rồi thử lại.";
  if (error.name === "NotAllowedError") return "Hãy cấp quyền dùng mic trong trình duyệt rồi thử lại.";
  if (error.name === "NotFoundError") return "Chưa thấy micro kết nối.";
  return error.message || "Không gửi được yêu cầu.";
}

async function runJob(job) {
  busy = true;
  pendingRetry = null;
  let status = "";
  try {
    if (job.wav) {
      state("Đang chép lời", true);
      const data = new FormData();
      data.append("audio", job.wav, "cau-hoi.wav");
      const transcript = await request("/v1/transcribe", {
        method: "POST", body: data, headers: {"X-Tutor-Request": "1"}
      });
      const text = typeof transcript.text === "string" ? transcript.text.trim().slice(0, 1000) : "";
      if (!text) throw new Error("Chưa nhận ra lời nói. Hãy thu lại gần micro.");
      job = {text, context: job.context};
      message(true, text);
    }
    state("Đang trả lời", true);
    const result = await request("/v1/chat", {
      method: "POST", headers: {"Content-Type": "application/json", "X-Tutor-Request": "1"},
      body: JSON.stringify({lesson_id: "bai2", session_id: sessionId, question: job.text, context: job.context})
    });
    if (typeof result.answer !== "string") throw new Error("Backend chưa trả câu trả lời hợp lệ.");
    message(false, result.answer, Array.isArray(result.sources) ? result.sources : []);
  } catch (error) {
    status = errorMessage(error);
    if ([429, 503, 504].includes(error.status) || error.name === "TimeoutError" || error instanceof TypeError) pendingRetry = job;
  } finally {
    busy = false;
    state(status);
  }
}

get("chat-form").onsubmit = (event) => {
  event.preventDefault();
  const text = question.value.trim();
  if (!text || busy || stopCapture) return;
  question.value = "";
  message(true, text);
  void runJob({text, context: context()});
};
question.addEventListener("keydown", (event) => {
  if (event.key === "Enter" && !event.shiftKey && !event.isComposing) {
    event.preventDefault();
    if (!busy && !stopCapture) get("chat-form").requestSubmit();
  }
});
get("retry").onclick = () => { if (pendingRetry && !busy && !stopCapture) void runJob(pendingRetry); };

async function toggleRecord() {
  if (busy) return;
  busy = true;
  pendingRetry = null;
  if (stopCapture) {
    clearInterval(timer);
    const stop = stopCapture;
    stopCapture = null;
    state("Đang chép lời", true);
    try {
      await runJob({wav: await stop(), context: captureContext});
    } catch (error) {
      busy = false;
      state(errorMessage(error));
    }
    return;
  }
  state("Đang mở micro", true);
  try {
    captureContext = context();
    stopCapture = await recordMono(toggleRecord);
    busy = false;
    const startedAt = performance.now();
    function clock() {
      const remaining = Math.max(0, MAX_SECONDS - Math.floor((performance.now() - startedAt) / 1000));
      state("Đang nghe · 00:" + String(remaining).padStart(2, "0"));
    }
    clock();
    timer = setInterval(clock, 250);
  } catch (error) {
    busy = false;
    state(errorMessage(error));
  }
}
record.addEventListener("click", toggleRecord);

ready = true;
setupLayout();
updateContextBadge();
renderSuggestions();
state();
void health();
void startLab();
