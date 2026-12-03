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
    if (!details || !details.test1 || !details.test2 ||
        typeof details.test1 !== "object" || typeof details.test2 !== "object") return null;
  } catch { return null; }
  return {score: message.score, submitted: true};
}

function renderTelemetry(frame) {
  const live = liveFrame(frame);
  find("unity-status").textContent = live ? "Dữ liệu mới" : "Chưa có dữ liệu mới";
  find("set-rpm").textContent = live ? frame.setSpeedRpm.toFixed(1) + " RPM" : "—";
  find("actual-rpm").textContent = live ? frame.speedRpm.toFixed(1) + " RPM" : "—";
  find("encoder").textContent = live ? String(frame.encoderCount) : "—";
}

export async function startLab() {
  const checkAccess = async () => {
    try {
      const response = await fetch("/tutor-api/v1/lab-access", {cache: "no-store", signal: AbortSignal.timeout(4000)});
      return response.ok && (await response.json()).authorized === true;
    } catch { return false; }
  };
  if (!await checkAccess()) return;

  find("lab-status").textContent = "Lab Mode · Phiên được cấp quyền";
  find("program-mode").textContent = "Phiên GX Works2";
  for (const id of ["unity-placeholder", "camera-placeholder"]) find(id).hidden = true;
  const gx = mount("gx");
  const gxLink = document.createElement("a");
  gxLink.href = gx.getAttribute("src");
  gxLink.target = "_blank";
  gxLink.rel = "noopener noreferrer";
  gxLink.textContent = "Mở GX Works2 ở tab riêng";
  find("program-mode").replaceChildren(gxLink);
  const unity = mount("unity");
  mount("camera");
  find("camera-status").textContent = "Đã nhúng trang camera";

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
    if (polls++ % 8 === 0 && !await checkAccess()) {
      window.removeEventListener("message", onMessage);
      for (const key of Object.keys(paths)) {
        find(key + "-frame").replaceChildren();
        find(key + "-frame").hidden = true;
      }
      find("lab-status").textContent = "Tutor Mode · Phiên Lab đã đóng";
      find("program-mode").textContent = "Luyện tập offline";
      for (const id of ["unity-placeholder", "camera-placeholder"]) find(id).hidden = false;
      for (const id of ["unity-score", "lms-status"]) find(id).hidden = true;
      find("camera-status").textContent = "Chưa kết nối";
      renderTelemetry(null);
      return;
    }
    try {
      const response = await fetch("/rs485/telemetry", {cache: "no-store", signal: AbortSignal.timeout(2200)});
      renderTelemetry(response.ok ? await response.json() : null);
    } catch { renderTelemetry(null); }
    setTimeout(poll, 750);
  };
  void poll();
}
