import {lessons, terms, registerGroups, motionExamples, editorNotes} from "./lessons.js";
import {load, save, setupLayout} from "./layout.js";
import {recordMono, MAX_SECONDS} from "./voice.js";
import {startLab} from "./lab.js";

const get = (id) => document.getElementById(id);
const progressKey = "pdtwin-bai2-v3-progress";
const saved = load(progressKey, {});
const completed = new Set(Array.isArray(saved.completed) ? saved.completed : []);
const checks = saved.checks && typeof saved.checks === "object" ? saved.checks : {};
const cards = saved.cards && typeof saved.cards === "object" ? saved.cards : {};
const tasks = lessons.flatMap((item) => item.tasks ?? []);
const cardNames = ["Hiểu", "Xem mẫu", "Tự làm", "Kiểm tra"];
const cardFields = ["understand", "example", "work", "check"];
const sessionId = crypto.randomUUID();
let lesson = lessons.find((item) => item.id === saved.lesson) ?? lessons[0];
let selected = "";

function node(tag, text, className) {
  const el = document.createElement(tag);
  if (text) el.textContent = text;
  if (className) el.className = className;
  return el;
}

const svgSpace = "http://www.w3.org/2000/svg";
function svg(tag, attrs = {}, text = "") {
  const el = document.createElementNS(svgSpace, tag);
  for (const [key, value] of Object.entries(attrs)) el.setAttribute(key, value);
  if (text) el.textContent = text;
  return el;
}

function icon(name, className = "icon") {
  const drawing = svg("svg", {class: className, "aria-hidden": "true"});
  drawing.append(svg("use", {href: "#i-" + name}));
  return drawing;
}

function glossaryText(host, text) {
  for (const part of text.split(/\b([XYMDK])\b/)) {
    if (!Object.hasOwn(terms, part)) {
      host.append(document.createTextNode(part));
      continue;
    }
    const term = node("abbr", part);
    term.dataset.term = part;
    term.title = terms[part];
    term.setAttribute("aria-label", part + " · " + terms[part]);
    term.tabIndex = 0;
    host.append(term);
  }
  return host;
}

function sentences(text) {
  return text.split(/(?<=[.!?])\s+/u);
}

function checklistItems(item) {
  return item.id === "T01" ? [...sentences(item.example), ...sentences(item.work), ...sentences(item.check)] : sentences(item.check);
}

function cardIndex() {
  const index = cards[lesson.id];
  return Number.isInteger(index) && index >= 0 && index < cardNames.length ? index : 0;
}

function isDone(item) {
  return Boolean(item.tasks?.length && item.tasks.every((task) => completed.has(task.id))) ||
    checklistItems(item).every((_, i) => checks[item.id + "-" + i] === true);
}

function persist() {
  save(progressKey, {lesson: lesson.id, completed: [...completed], checks, cards});
  const count = tasks.filter((task) => completed.has(task.id)).length;
  get("progress").textContent = count + " / 6 nhiệm vụ";
  get("overall-progress").textContent = "Tiến độ · " + count + " / 6 nhiệm vụ";
  for (const button of get("lesson-steps").children) {
    const item = lessons.find((entry) => entry.id === button.dataset.lesson);
    const done = isDone(item);
    button.classList.toggle("done", done);
    button.title = item.id + " · " + item.title + (done ? " · Xong" : item === lesson ? " · Đang học" : "");
    button.setAttribute("aria-label", button.title);
    button.textContent = item.id + (done ? " ✓" : "");
    if (item === lesson) button.setAttribute("aria-current", "step");
    else button.removeAttribute("aria-current");
  }
}

function renderChecklist(host) {
  const list = node("div", null, "lesson-checks");
  list.setAttribute("aria-label", "Tự đối chiếu");
  host.append(node("strong", "Tự đối chiếu"), list);
  checklistItems(lesson).forEach((text, i) => {
    const key = lesson.id + "-" + i;
    const label = node("label");
    const input = node("input");
    input.type = "checkbox";
    input.checked = checks[key] === true;
    input.addEventListener("change", () => {
      checks[key] = input.checked;
      persist();
    });
    label.append(input, glossaryText(node("span"), text));
    list.append(label);
  });
  if (lesson.id === "T01") host.append(node("p", "Kết quả chính thức do bộ chấm Unity quyết định"));
}

function renderCard() {
  const index = cardIndex();
  const article = get("lesson-content");
  article.replaceChildren(node("h3", lesson.title), node("span", cardNames[index], "card-label"));
  switch (index) {
    case 3:
      renderChecklist(article);
      break;
    case 2: {
      const assignment = node("div", null, "assignment");
      assignment.append(node("strong", "Nhiệm vụ"), glossaryText(node("p"), lesson.work));
      article.append(assignment);
      break;
    }
    default:
      article.append(glossaryText(node("p"), lesson[cardFields[index]]));
  }
  if (index === 1) {
    const excerpt = node("details", null, "lesson-code");
    excerpt.open = true;
    excerpt.append(node("summary", "Ladder minh họa"), node("pre", lesson.rungs.join("\n")));
    const meaning = node("div", null, "meaning");
    const text = node("div");
    text.append(node("strong", "Ý nghĩa"), glossaryText(node("p"), lesson.understand));
    meaning.append(icon("info"), text);
    article.append(excerpt, meaning);
  }
  for (const [i, button] of [...get("lesson-cards").children].entries()) {
    if (i === index) button.setAttribute("aria-current", "step");
    else button.removeAttribute("aria-current");
  }
  get("card-prev").disabled = index === 0;
  get("card-next").disabled = index === 3;
  get("lesson-scroll").scrollTop = 0;
  persist();
}

function chooseCard(index) {
  cards[lesson.id] = index;
  renderCard();
}

cardNames.forEach((title, i) => {
  const button = node("button");
  button.type = "button";
  button.append(node("span", String(i + 1), "number"), node("span", title));
  button.addEventListener("click", () => chooseCard(i));
  get("lesson-cards").append(button);
});
get("card-prev").onclick = () => chooseCard(cardIndex() - 1);
get("card-next").onclick = () => chooseCard(cardIndex() + 1);

function rails() {
  const drawing = svg("svg", {class: "rung-rails", viewBox: "0 0 100 54", preserveAspectRatio: "none", "aria-hidden": "true"});
  drawing.append(svg("path", {
    d: "M2 0v54M98 0v54M2 32h96", stroke: "currentColor", "stroke-width": 1.2,
    fill: "none", "vector-effect": "non-scaling-stroke"
  }));
  return drawing;
}

function contact(label, coil = false) {
  const drawing = svg("svg", {class: coil ? "coil" : "contact", viewBox: "0 0 50 52", role: "img", "aria-label": label});
  const path = coil ? "M0 33h15m20 0h15M20 24q-10 9 0 18m10-18q10 9 0 18" : "M0 33h19m12 0h19M19 23v20m12-20v20";
  drawing.append(svg("rect", {x: 2, y: 14, width: 46, height: 33, fill: "white"}));
  drawing.append(svg("path", {d: path, stroke: "currentColor", "stroke-width": 1.5, fill: "none"}));
  drawing.append(svg("text", {x: 25, y: 16, "text-anchor": "middle", "font-size": 13, fill: "currentColor"}, label));
  return drawing;
}

function holdingContact() {
  const drawing = svg("svg", {class: "contact parallel", viewBox: "0 0 126 65", role: "img", "aria-label": "M1 hoặc M11, nối tiếp tiếp điểm thường đóng M8029"});
  drawing.append(svg("rect", {x: 0, y: 0, width: 126, height: 65, fill: "white"}));
  drawing.append(svg("path", {d: "M0 42h29m10 0h52m10 0h25M12 42V13h17m10 0h20v29M29 6v14m10-14v14M29 35v14m10-14v14M91 35v14m10-14v14m3-16L88 51", stroke: "currentColor", "stroke-width": 1.5, fill: "none"}));
  for (const [label, x, y] of [["M1", 35, 30], ["M11", 38, 62], ["M8029", 96, 27]]) {
    drawing.append(svg("text", {x, y, "text-anchor": "middle", "font-size": 12, fill: "currentColor"}, label));
  }
  return drawing;
}

function taskField(task, feedback) {
  const form = node("form");
  const input = node("input", null, "rung-answer");
  input.id = "answer-" + task.id;
  input.maxLength = 32;
  input.autocomplete = "off";
  input.setAttribute("aria-label", task.label);
  input.setAttribute("aria-describedby", feedback.id);
  const check = node("button", "Kiểm tra", "rung-check");
  const normalize = (value) => value.trim().toUpperCase().replace(/\s+/g, " ");
  function result(right) {
    input.dataset.result = right ? "right" : "wrong";
    input.setAttribute("aria-invalid", String(!right));
    feedback.dataset.result = input.dataset.result;
    feedback.textContent = right ? "Đúng · " + task.answer : task.hint;
  }
  if (completed.has(task.id)) {
    input.value = task.answer;
    result(true);
  }
  input.addEventListener("input", () => {
    if (normalize(input.value) !== task.answer && completed.delete(task.id)) persist();
    delete input.dataset.result;
    input.removeAttribute("aria-invalid");
    feedback.textContent = "";
  });
  form.addEventListener("submit", (event) => {
    event.preventDefault();
    const right = normalize(input.value) === task.answer;
    if (right) completed.add(task.id);
    else completed.delete(task.id);
    result(right);
    persist();
  });
  form.append(input, check);
  return form;
}

function splitRung(text, index) {
  const step = text.match(/^Step (\d+)\s+/);
  const expression = step ? text.slice(step[0].length) : text;
  if (lesson.id === "F00") {
    const labels = expression.match(/\bM\d+\b/g);
    return {expression, contactId: labels[0], coil: labels[1]};
  }
  if (lesson.id === "P01") {
    const [condition, instructions] = expression.split(" → ");
    return {step: index === 0 ? "21" : "25–26", expression, contactId: condition, commands: instructions.split(" · ")};
  }
  if (lesson.id === "P04") return {step: "0–3", commands: [lesson.rungs[1].replace(/^Step 3\s+/, "")], hold: true};
  const contactId = lesson.id === "P03" ? ({"111": "M4", "143": "M5"})[step?.[1]] : null;
  return {step: step?.[1], expression, contactId, commands: [expression]};
}

function renderRung(text, index) {
  const rung = node("article", null, "rung");
  rung.tabIndex = 0;
  rung.dataset.selected = "false";
  const row = splitRung(text, index);
  const header = node("div", null, "rung-head");
  const note = lesson.id === "P04" ? editorNotes.P04.join(" · ") : editorNotes[lesson.id][index];
  header.append(node("code", row.step ?? "—", "step-number"), node("span", "// " + note));
  rung.append(header);
  if (lesson.id !== "T01") {
    const line = node("div", null, "rung-line");
    line.append(rails());
    if (row.contactId) line.append(contact(row.contactId));
    if (row.coil) line.append(contact(row.coil, true));
    if (row.hold) line.append(holdingContact());
    const commands = node("div", null, "command-container");
    const hints = [];
    let field = 0;
    const rowTasks = (lesson.tasks ?? []).filter((task) => task.label.startsWith(
      "Step " + (lesson.id === "P01" ? "26" : row.hold ? "3" : row.step) + " ·"
    ));
    for (const command of row.commands ?? []) {
      const block = node("div", null, "command");
      const outline = svg("svg", {class: "command-outline", "aria-hidden": "true"});
      outline.append(svg("rect", {x: 0.5, y: 0.5, rx: 4}));
      block.append(outline);
      for (const piece of command.split(/(\[[^\]]+\])/g).filter(Boolean)) {
        if (!piece.startsWith("[")) {
          block.append(node("code", piece.trim()));
          continue;
        }
        const task = rowTasks[field++];
        const feedback = node("p", null, "rung-hint");
        feedback.id = "hint-" + task.id;
        feedback.setAttribute("role", "status");
        hints.push(feedback);
        block.append(taskField(task, feedback));
      }
      commands.append(block);
    }
    line.append(commands);
    rung.append(line, ...hints);
  }
  rung.append(node("div", text, "mnemonic"));
  const selectRung = () => {
    selected = text;
    for (const item of get("program").querySelectorAll(".rung")) item.dataset.selected = String(item === rung);
  };
  rung.addEventListener("click", selectRung);
  rung.addEventListener("focusin", selectRung);
  return rung;
}

function renderEncoder() {
  const block = node("section", null, "encoder-check");
  block.append(node("h3", "Tự đối chiếu mốc encoder · Test 2"));
  const row = node("div", null, "encoder-inputs");
  const inputs = ["E0 · Bắt đầu", "E1 · Sau pha A", "E2 · Sau pha B"].map((labelText, i) => {
    const label = node("label", labelText);
    const input = node("input");
    input.id = "encoder-e" + i;
    input.type = "number";
    input.step = "1";
    label.append(input);
    row.append(label);
    return input;
  });
  const result = node("div", "Nhập đủ ba mốc encoder.", "encoder-result");
  result.setAttribute("aria-live", "polite");
  const target = motionExamples.test2Angle * motionExamples.pulsesPerTurn / motionExamples.degreesPerTurn;
  const tolerance = motionExamples.encoderTolerance;
  function update() {
    const values = inputs.map((input) => input.value === "" ? NaN : Number(input.value));
    if (!values.every(Number.isSafeInteger)) { result.textContent = "Nhập đủ ba mốc encoder nguyên."; return; }
    const [e0, e1, e2] = values;
    const differences = [e1 - e0, e2 - e1, e2 - e0];
    if (!differences.every(Number.isSafeInteger)) { result.textContent = "Mốc encoder vượt miền tính chính xác."; return; }
    const targets = [target, -target, 0];
    const names = ["ΔA", "ΔB", "E2 − E0"];
    const within = differences.map((value, i) => Math.abs(value - targets[i]) <= tolerance);
    result.replaceChildren(...differences.map((value, i) =>
      node("div", names[i] + " = " + value + " xung · mục tiêu " + (targets[i] > 0 ? "+" : "") + targets[i] +
        " ±" + tolerance + " · " + (within[i] ? "Khớp" : "Không khớp"))
    ));
    result.append(node("strong", within.every(Boolean) ? "Khớp mục tiêu tự kiểm" : "Không khớp mục tiêu tự kiểm"));
  }
  for (const input of inputs) input.addEventListener("input", update);
  block.append(row, result, node("p", "Kết quả chính thức do bộ chấm Unity quyết định"));
  return block;
}

function drawBench() {
  const drawing = svg("svg", {class: "rig", viewBox: "0 0 320 154", role: "img",
    "aria-label": "Bàn thực hành gồm PLC FX3U, driver servo, servo motor và encoder"});
  drawing.append(svg("rect", {x: 7, y: 28, width: 306, height: 117, rx: 9, fill: "#eeece9", stroke: "#cac6c0"}));
  drawing.append(svg("path", {d: "M77 95h33m66 0h58m22-15V49", fill: "none", stroke: "#575761", "stroke-width": 4}));
  for (const [x, width, label] of [[17, 60, "PLC FX3U"], [110, 66, "Driver servo"]]) {
    drawing.append(svg("rect", {x, y: 66, width, height: 51, rx: 5, fill: "#343c49"}));
    drawing.append(svg("rect", {x: x + 7, y: 74, width: width - 14, height: 11, rx: 2, fill: "#d8e2e8"}));
    drawing.append(svg("path", {d: "M" + (x + 10) + " 105h" + (width - 20), stroke: "#c6cad0", "stroke-width": 5, "stroke-dasharray": "3 3"}));
    drawing.append(svg("text", {x: x + width / 2, y: 133, "text-anchor": "middle", "font-size": 14}, label));
  }
  drawing.append(svg("rect", {x: 228, y: 36, width: 56, height: 18, rx: 4, fill: "#b2b9c2", stroke: "#737985"}));
  drawing.append(svg("text", {x: 256, y: 22, "text-anchor": "middle", "font-size": 14}, "Encoder"));
  drawing.append(svg("circle", {cx: 256, cy: 94, r: 25, fill: "#bbc5d0", stroke: "#5c6570", "stroke-width": 3}));
  const rotor = svg("g");
  rotor.append(svg("path", {d: "M240 94h32m-16-16v32", stroke: "#475363", "stroke-width": 4, "stroke-linecap": "round"}));
  rotor.append(svg("circle", {cx: 256, cy: 79, r: 4, fill: "#b71920"}));
  drawing.append(rotor, svg("text", {x: 256, y: 133, "text-anchor": "middle", "font-size": 14}, "Servo motor"));
  return {drawing, rotor};
}

function valueTable(headings, entries) {
  const table = node("table", null, "values");
  const header = table.createTHead().insertRow();
  for (const heading of headings) {
    const cell = node("th", heading);
    cell.scope = "col";
    header.append(cell);
  }
  const body = table.createTBody();
  const values = new Map();
  for (const [key, value] of entries) {
    const row = body.insertRow();
    row.insertCell().append(node("code", key));
    const cell = row.insertCell();
    cell.textContent = value;
    values.set(key, cell);
  }
  return {table, values};
}

function setupSimulation() {
  const host = get("unity-placeholder");
  const {drawing, rotor} = drawBench();
  const grid = node("div", null, "sim-grid");
  const card = node("section", null, "sim-card");
  const readout = node("dl");
  const output = {};
  for (const [key, label] of [["state", "Trạng thái"], ["rpm", "RPM đặt"], ["hz", "Hz (D100)"],
    ["direction", "Chiều (Y001)"], ["target", "Đích (D110)"], ["count", "Xung đã đếm"]]) {
    output[key] = node("dd");
    readout.append(node("dt", label), output[key]);
  }
  card.append(node("h3", "Thông số (mô phỏng)"), readout);
  grid.append(drawing, card);
  const controls = node("div", null, "sim-form");
  function select(id, title, options) {
    const label = node("label", title);
    const field = node("select");
    field.id = id;
    for (const [value, display] of options) {
      const option = node("option", display);
      option.value = value;
      field.append(option);
    }
    label.append(field);
    controls.append(label);
    return field;
  }
  const rpmSelect = select("sim-rpm", "RPM đặt", motionExamples.rpm.map((rpm) => [rpm, String(rpm)]));
  const turnSelect = select("sim-target", "Quãng quay", [
    ...motionExamples.turns.map((turns) => ["turn-" + turns, turns + " vòng"]),
    ...motionExamples.angles.map((angle) => ["angle-" + angle, angle + "°"])
  ]);
  const direction = select("sim-direction", "Chiều (Y001)", [["ON", "Thuận"], ["OFF", "Ngược"]]);
  const start = node("button", "Chạy", "primary");
  const stop = node("button", "Dừng");
  const reset = node("button", "Đặt lại");
  controls.append(start, stop, reset);
  const {table, values} = valueTable(["Địa chỉ", "Giá trị mô phỏng"],
    ["D146", "D150", "D128", "D100", "D104", "D110", "Y001"].map((key) => [key, ""]));
  host.append(node("p", "Mô phỏng trên trình duyệt – không phải dữ liệu trạm", "sim-notice"), grid, controls, table);
  let frame = null;
  let pulses = 0;
  let hz, target, sign;
  function refreshMotion() {
    const running = frame !== null;
    output.state.textContent = running ? "RUN" : "STOP";
    output.count.textContent = String(pulses);
    const angle = sign * pulses / motionExamples.pulsesPerTurn * motionExamples.degreesPerTurn;
    rotor.setAttribute("transform", "rotate(" + angle + " 256 94)");
    start.disabled = running || pulses >= target;
    stop.disabled = !running;
    for (const control of [rpmSelect, turnSelect, direction]) control.disabled = running;
  }
  function stopMotion() {
    if (frame !== null) cancelAnimationFrame(frame);
    frame = null;
    refreshMotion();
  }
  function configure() {
    const rpm = Number(rpmSelect.value);
    const pulsesPerMinute = rpm * motionExamples.pulsesPerTurn;
    hz = Math.trunc(pulsesPerMinute / motionExamples.secondsPerMinute);
    const [type, amount] = turnSelect.value.split("-");
    const divisor = type === "turn" ? 1 : motionExamples.degreesPerTurn;
    target = Math.trunc(Number(amount) * motionExamples.pulsesPerTurn / divisor);
    sign = direction.value === "ON" ? 1 : -1;
    pulses = 0;
    for (const [key, value] of Object.entries({
      D146: rpm, D150: pulsesPerMinute, D128: hz, D100: hz, D104: target, D110: target, Y001: direction.value
    })) values.get(key).textContent = String(value);
    output.rpm.textContent = String(rpm);
    output.hz.textContent = String(hz);
    output.direction.textContent = sign === 1 ? "Thuận" : "Ngược";
    output.target.textContent = String(target);
    stopMotion();
  }
  start.onclick = () => {
    const baseline = pulses;
    const startedAt = performance.now();
    function advance(now) {
      pulses = Math.min(target, baseline + Math.trunc((now - startedAt) * hz / 1000));
      frame = pulses < target ? requestAnimationFrame(advance) : null;
      refreshMotion();
    }
    frame = requestAnimationFrame(advance);
    refreshMotion();
  };
  stop.onclick = stopMotion;
  reset.onclick = configure;
  for (const control of [rpmSelect, turnSelect, direction]) control.onchange = configure;
  document.addEventListener("tutor:lab-opened", stopMotion);
  configure();
}

function renderLesson() {
  selected = "";
  get("program-reference").textContent = lesson.reference;
  const rungs = lesson.id === "P04" ? [lesson.rungs.join("\n")] : lesson.rungs;
  get("program").replaceChildren(...rungs.map(renderRung));
  if (lesson.id === "T01") get("program").append(renderEncoder());
  get("program").scrollTop = 0;
  const {table} = valueTable(["Địa chỉ", "Ý nghĩa"], registerGroups[lesson.id]);
  get("camera-placeholder").replaceChildren(table);
  if (!document.body.classList.contains("lab-mode")) get("camera-status").textContent = lesson.id;
  get("chat-context").textContent = "Ngữ cảnh: " + lesson.id;
  renderSuggestions();
  renderCard();
}

for (const item of lessons) {
  const button = node("button", item.id);
  button.type = "button";
  button.dataset.lesson = item.id;
  button.onclick = () => {
    lesson = item;
    renderLesson();
  };
  get("lesson-steps").append(button);
}
document.addEventListener("tutor:lab-closed", () => { get("camera-status").textContent = lesson.id; });

function context() {
  return {module_id: lesson.id, step_id: lesson.id + "_review",
    selected_text: (selected || lesson.rungs.join("\n")).slice(0, 1500)};
}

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
  } catch { get("ai-status").textContent = "AI chưa kết nối"; }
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
  const buttons = [lesson.focus, lesson.hint, "Giải thích dễ hiểu bước này"].map((text) => {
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

setupLayout();
setupSimulation();
renderLesson();
state();
void health();
void startLab();
