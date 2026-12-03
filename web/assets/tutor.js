import {lessons} from "./lessons.js";
import {load, save, setupLayout} from "./layout.js";
import {recordMono} from "./voice.js";
import {startLab} from "./lab.js";

const get = (id) => document.getElementById(id);
const progressKey = "pdtwin-bai2-v3-progress";
const saved = load(progressKey, {}) || {};
const completed = new Set(Array.isArray(saved.completed) ? saved.completed : []);
const taskIds = new Set(lessons.flatMap((item) => item.tasks ?? []).map((task) => task.id));
const sessionId = crypto.randomUUID();
let lesson = lessons.find((item) => item.id === saved.lesson) ?? lessons[0];
let selected = "";
let busy = false;
let stopCapture = null;
let captureContext;

function element(tag, text, className) {
  const node = document.createElement(tag);
  if (text) node.textContent = text;
  if (className) node.className = className;
  return node;
}

function persist() {
  save(progressKey, {lesson: lesson.id, completed: [...completed]});
  const count = [...taskIds].filter((id) => completed.has(id)).length;
  get("progress").textContent = count + " / " + taskIds.size + " nhiệm vụ";
}

function context() {
  return {
    module_id: lesson.id,
    step_id: lesson.id + "_review",
    selected_text: (selected || lesson.rungs.join("\n")).slice(0, 1500)
  };
}

function renderIllustration() {
  const host = get("illustration");
  host.replaceChildren();
  if (lesson.demo === "circuit") {
    const chain = element("div", null, "row");
    for (const part of ["PLC", "Driver", "Motor", "Encoder"]) chain.append(element("span", part));
    host.append(chain, element("p", "Lệnh đi từ PLC tới motor. Encoder trả về thông tin chuyển động."));
  }
  if (["circuit", "direction", "run"].includes(lesson.demo)) {
    const toggle = element("button", null);
    const output = element("p", null);
    let on = false;
    toggle.type = "button";
    function render() {
      toggle.setAttribute("aria-pressed", String(on));
      if (lesson.demo === "direction") {
        toggle.textContent = "Đổi trạng thái Y001";
        output.textContent = on ? "Y001 ON · Thuận · M9 ON · M10 OFF" : "Y001 OFF · Ngược · M9 OFF · M10 ON";
      } else if (lesson.demo === "run") {
        toggle.textContent = "Đổi cờ hoàn tất";
        output.textContent = on ? "M8029 ON · Điều kiện chạy bị ngắt" : "M8029 OFF · Rung còn xét M1 hoặc M11";
      } else {
        toggle.textContent = "Đổi trạng thái tiếp điểm";
        output.textContent = on ? "M0 ON · OUT M20 bật" : "M0 OFF · OUT M20 tắt";
      }
    }
    toggle.addEventListener("click", () => { on = !on; render(); });
    host.append(toggle, output);
    render();
  }
  if (lesson.demo === "speed" || lesson.demo === "angle") {
    const speed = lesson.demo === "speed";
    const label = element("label", speed ? "Tốc độ minh họa" : "Góc quay minh họa", "label");
    const input = element("input");
    const output = element("output");
    const dial = element("span", null, "angle-dial");
    dial.setAttribute("aria-hidden", "true");
    input.id = "demo-value";
    input.type = "range";
    input.min = speed ? "1" : "0";
    input.max = speed ? "20" : "360";
    input.value = speed ? "5" : "180";
    label.htmlFor = input.id;
    function update() {
      const value = Number(input.value);
      const result = Math.floor(value * 5000 / (speed ? 60 : 360));
      output.textContent = value + (speed ? " RPM → " : "° → ") + result.toLocaleString("vi-VN") + (speed ? " Hz" : " xung");
      if (!speed) dial.style.setProperty("--angle", value + "deg");
    }
    input.addEventListener("input", update);
    host.append(label, input, output);
    if (!speed) host.prepend(dial);
    update();
  }
}

function taskForm(task) {
  const form = element("form", null, "task");
  const id = "answer-" + task.id;
  const label = element("label", task.label, "label");
  label.htmlFor = id;
  const input = element("input");
  input.id = id;
  input.required = true;
  input.maxLength = 32;
  input.autocomplete = "off";
  const check = element("button", "Kiểm tra");
  const line = element("div", null, "row");
  const outcome = element("output", completed.has(task.id) ? "Đã hoàn thành" : "");
  outcome.setAttribute("aria-live", "polite");
  line.append(input, check);
  form.append(label, line, outcome);
  form.addEventListener("submit", (event) => {
    event.preventDefault();
    const value = input.value.trim().toUpperCase().replace(/\s+/g, " ");
    if (value !== task.answer) { outcome.textContent = task.hint; return; }
    completed.add(task.id);
    outcome.textContent = "Đúng · " + task.answer;
    persist();
  });
  return form;
}

function renderLesson() {
  const article = get("lesson-content");
  article.replaceChildren(element("h3", lesson.title));
  for (const [heading, body] of [
    ["Hiểu", lesson.understand], ["Xem mẫu", lesson.example], ["Tự làm", lesson.work], ["Kiểm tra", lesson.check]
  ]) {
    const block = element("section", null, "lesson-block");
    block.append(element("h4", heading), element("p", body));
    article.append(block);
  }
  get("chat-context").textContent = lesson.title;
  get("program-reference").textContent = lesson.reference;
  const program = get("program");
  program.replaceChildren(...lesson.rungs.map((text) => {
    const button = element("button", null, "rung");
    button.type = "button";
    button.setAttribute("aria-pressed", "false");
    button.append(element("code", text));
    button.addEventListener("click", () => {
      selected = selected === text ? "" : text;
      for (const row of program.children) row.setAttribute("aria-pressed", String(row.textContent === selected));
    });
    return button;
  }));
  renderIllustration();
  get("practice").replaceChildren(...(lesson.tasks ?? []).map(taskForm));
  persist();
}

const picker = get("lesson-picker");
picker.replaceChildren(...lessons.map((item) => {
  const option = element("option", item.title);
  option.value = item.id;
  return option;
}));
picker.value = lesson.id;
picker.addEventListener("change", () => {
  lesson = lessons.find((item) => item.id === picker.value);
  selected = "";
  renderLesson();
});
renderLesson();
setupLayout();
void startLab();

async function request(path, init) {
  const result = await fetch("/tutor-api" + path, {...init, signal: AbortSignal.timeout(52000)});
  const payload = await result.json().catch(() => ({}));
  if (!result.ok) throw new Error(typeof payload.detail === "string" ? payload.detail : "Yêu cầu lỗi HTTP " + result.status + ".");
  return payload;
}

async function health() {
  try {
    const state = await request("/health", {cache: "no-store"});
    get("ai-status").textContent = state.mode === "real" ? "AI đã kết nối · BM25" : "AI ở chế độ Mock";
  } catch { get("ai-status").textContent = "AI chưa kết nối"; }
}
void health();

function message(user, text, sources = []) {
  get("chat-empty").hidden = true;
  const log = get("chat-log");
  const item = element("div", null, "message" + (user ? " user" : ""));
  item.append(element("b", user ? "Bạn" : "AI Tutor"), element("p", text));
  if (sources.length) {
    const list = element("ul");
    for (const source of sources) list.append(element("li", source.title + " · " + source.reference));
    item.append(list);
  }
  log.append(item);
  log.scrollTop = log.scrollHeight;
}

function changeBusy(value, status = "") {
  busy = value;
  get("chat-status").textContent = status;
  for (const id of ["send", "record", "explain", "help"]) get(id).disabled = busy;
}

async function ask(text, lessonContext) {
  message(true, text);
  get("chat-status").textContent = "Đang tìm nguồn và trả lời...";
  const result = await request("/v1/chat", {
    method: "POST", headers: {"Content-Type": "application/json", "X-Tutor-Request": "1"},
    body: JSON.stringify({lesson_id: "bai2", session_id: sessionId, question: text, context: lessonContext})
  });
  if (typeof result.answer !== "string") throw new Error("Backend chưa trả câu trả lời hợp lệ.");
  message(false, result.answer, Array.isArray(result.sources) ? result.sources : []);
  get("chat-status").textContent = "";
}

function showError(error) {
  if (error.name === "NotAllowedError") return "Hãy cấp quyền dùng mic trong trình duyệt rồi thử lại.";
  if (error.name === "NotFoundError") return "Chưa thấy micro kết nối.";
  if (error.name === "TimeoutError") return "Yêu cầu quá thời gian. Hãy thử lại.";
  return error.message || "Không gửi được yêu cầu.";
}

get("chat-form").addEventListener("submit", async (event) => {
  event.preventDefault();
  const field = get("question");
  const text = field.value.trim();
  if (!text || busy || stopCapture) return;
  changeBusy(true);
  try {
    await ask(text, context());
    if (field.value.trim() === text) field.value = "";
  } catch (error) { get("chat-status").textContent = showError(error); }
  finally { changeBusy(false, get("chat-status").textContent); }
});

for (const [id, property] of [["explain", "focus"], ["help", "hint"]]) {
  get(id).addEventListener("click", () => {
    get("question").value = lesson[property];
    get("question").focus();
  });
}

const record = get("record");
async function toggleRecord() {
  if (busy) return;
  if (!stopCapture) {
    changeBusy(true, "Đang mở micro...");
    try {
      captureContext = context();
      stopCapture = await recordMono(toggleRecord);
      changeBusy(false, "Đang thu âm, tối đa 30 giây.");
      record.textContent = "Dừng và gửi";
      record.setAttribute("aria-pressed", "true");
      for (const id of ["send", "explain", "help"]) get(id).disabled = true;
    } catch (error) { changeBusy(false, showError(error)); }
    return;
  }
  const stop = stopCapture;
  stopCapture = null;
  record.textContent = "Thu âm";
  record.setAttribute("aria-pressed", "false");
  changeBusy(true, "Đang nhận diện giọng nói...");
  try {
    const data = new FormData();
    data.append("audio", await stop(), "cau-hoi.wav");
    const result = await request("/v1/transcribe", {method: "POST", body: data, headers: {"X-Tutor-Request": "1"}});
    const text = typeof result.text === "string" ? result.text.trim().slice(0, 1000) : "";
    if (!text) throw new Error("Chưa nhận ra lời nói. Hãy thu lại gần micro.");
    await ask(text, captureContext);
  } catch (error) { get("chat-status").textContent = showError(error); }
  finally { changeBusy(false, get("chat-status").textContent); }
}
record.addEventListener("click", toggleRecord);
