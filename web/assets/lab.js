const paths = {
  gx: ["/gxworks2/", "GX Works2"],
  unity: ["/unity/demo-Bai2/index.html", "Unity Bài 2"],
  camera: ["/cam1/", "Camera trạm"]
};

const find = (id) => document.getElementById(id);

function mount(key) {
  const [url, title] = paths[key];
  const panel = find(key + "-frame");
  const frame = document.createElement("iframe");
  frame.title = title;
  frame.src = url;
  frame.allow = "fullscreen";
  frame.referrerPolicy = "no-referrer";
  panel.append(frame);
  panel.hidden = false;
  return frame;
}

export function liveFrame(data, now = Date.now()) {
  if (!data || typeof data.timestamp !== "string") return false;
  const age = now - Date.parse(data.timestamp);
  return data.backendSynced === true && Number.isFinite(age) && age >= -1000 && age <= 3000 &&
    typeof data.running === "boolean" && Number.isFinite(data.speedRpm) &&
    Number.isFinite(data.setSpeedRpm) && Number.isInteger(data.encoderCount);
}

export function unityScore(event, origin, frame) {
  const message = event.data;
  if (event.origin !== origin || event.source !== frame || !message ||
      !Number.isFinite(message.score) || message.score < 0 || message.score > 10) return null;
  if (message.type === "PDTWIN_PROGRESS") return {score: message.score, submitted: false};
  if (message.type !== "PDTWIN_SUBMIT" || typeof message.details !== "string" || message.details.length > 12000) return null;
  try {
    const details = JSON.parse(message.details);
    const validTest = (test) => test && typeof test.passed === "boolean" &&
      typeof test.state === "string" && Number.isFinite(test.bestScore) &&
      test.bestScore >= 0 && test.bestScore <= 5;
    if (!details || details.schemaVersion !== 2 || details.lesson !== "BAI_2" ||
        !Number.isFinite(details.totalScore) || Math.abs(details.totalScore - message.score) > .01 ||
        !validTest(details.test1) || !validTest(details.test2)) return null;
  } catch { return null; }
  return {score: message.score, submitted: true};
}

let lastLive = null;
export function latestTelemetry() {
  return lastLive && liveFrame(lastLive) ? {
    running: lastLive.running, setSpeedRpm: lastLive.setSpeedRpm, speedRpm: lastLive.speedRpm,
    encoderCount: lastLive.encoderCount, timestamp: lastLive.timestamp
  } : null;
}

function renderTelemetry(frame) {
  const live = liveFrame(frame);
  lastLive = live ? frame : null;
  find("unity-status").textContent = live ? "Dữ liệu mới" : "Chưa có dữ liệu mới";
  find("set-rpm").textContent = live ? frame.setSpeedRpm.toFixed(1) + " RPM" : "—";
  find("actual-rpm").textContent = live ? frame.speedRpm.toFixed(1) + " RPM" : "—";
  find("encoder").textContent = live ? String(frame.encoderCount) : "—";
}

const WAIT = "Phòng thực hành chưa mở";
function showLab(isLab) {
  document.body.classList.toggle("lab-mode", isLab);
  for (const id of ["gx-wait", "unity-wait", "camera-wait"]) find(id).hidden = isLab;
  for (const element of document.querySelectorAll(".lab-only")) element.hidden = !isLab;
  if (!isLab) {
    for (const id of ["gx-status", "unity-status", "camera-status"]) find(id).textContent = WAIT;
    lastLive = null;
    document.dispatchEvent(new Event("tutor:lab-closed"));
  }
}

export async function startLab() {
  const checkAccess = async () => {
    try {
      const response = await fetch("/tutor-api/v1/lab-access", {cache: "no-store", signal: AbortSignal.timeout(10000)});
      return response.ok && (await response.json()).authorized === true;
    } catch { return false; }
  };
  // Qua đường hầm HTTPS lần gọi đầu có thể chậm hoặc lỗi tạm: thử lại mỗi 5 giây thay vì khóa luôn.
  while (!await checkAccess()) {
    find("lab-status").textContent = "Lab · đóng";
    await new Promise((resolve) => setTimeout(resolve, 5000));
  }

  find("lab-status").textContent = "Lab · mở";
  find("lab-status").classList.add("ok");
  find("gx-status").textContent = "Phiên GX Works2";
  showLab(true);
  document.dispatchEvent(new Event("tutor:lab-opened"));
  const gx = mount("gx");
  const gxLink = document.createElement("a");
  gxLink.href = gx.getAttribute("src");
  gxLink.target = "_blank";
  gxLink.rel = "noopener noreferrer";
  gxLink.textContent = "Mở GX Works2 ở tab riêng";
  find("gx-status").replaceChildren(gxLink);
  const unity = mount("unity");
  mount("camera");
  find("camera-status").textContent = "Đã nhúng trang camera";
  const gatewayStatus = find("gateway-status");
  gatewayStatus.hidden = false;

  const readStatus = async (path) => {
    try {
      const response = await fetch(path, {cache: "no-store", signal: AbortSignal.timeout(1800)});
      return response.ok ? await response.json() : null;
    } catch { return null; }
  };

  const onMessage = (event) => {
    const data = unityScore(event, location.origin, unity.contentWindow);
    if (!data) return;
    find("unity-score").hidden = false;
    find("lms-status").hidden = false;
    find("unity-score").textContent = (data.submitted ? "Kết quả gửi từ Unity" : "Tiến độ Unity") + " · " + data.score + "/10";
  };
  window.addEventListener("message", onMessage);
  let polls = 0;
  const poll = async () => {
    const checkSession = polls++ % 8 === 0;
    if (checkSession && !await checkAccess()) {
      window.removeEventListener("message", onMessage);
      for (const key of Object.keys(paths)) {
        find(key + "-frame").replaceChildren();
        find(key + "-frame").hidden = true;
      }
      find("lab-status").textContent = "Lab · phiên đã đóng";
      find("lab-status").classList.remove("ok");
      for (const id of ["unity-score", "lms-status"]) find(id).hidden = true;
      gatewayStatus.hidden = true;
      renderTelemetry(null);
      showLab(false);
      return;
    }
    try {
      const response = await fetch("/rs485/telemetry", {cache: "no-store", signal: AbortSignal.timeout(2200)});
      renderTelemetry(response.ok ? await response.json() : null);
    } catch { renderTelemetry(null); }
    if (checkSession) {
      const [health, mode] = await Promise.all([readStatus("/rs485/health"), readStatus("/gateway_status/mode.json")]);
      const label = health ? "Gateway phản hồi" : "Chưa đọc được Gateway";
      gatewayStatus.textContent = label + (typeof mode?.mode === "string" ? " · COM3 " + mode.mode.slice(0, 24) : "");
    }
    setTimeout(poll, 750);
  };
  void poll();
}
