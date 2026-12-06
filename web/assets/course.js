// Giáo trình Bài 2: 7 module dựng quanh chương trình MAIN thật (Step 0–340).
// Mã module nội bộ (F00…T01) chỉ dùng cho backend/KB, không hiển thị cho sinh viên.

const KEY = "pdtwin-bai2-v4-progress";
const loadP = () => { try { return JSON.parse(localStorage.getItem(KEY)) || {}; } catch { return {}; } };
const P = Object.assign({mod: "F00", done: {}}, loadP());
if (!P.done || typeof P.done !== "object") P.done = {};
const saveP = () => { try { localStorage.setItem(KEY, JSON.stringify(P)); } catch { /* storage có thể bị tắt */ } };
const last = {};
const fmt = (n) => Number(n).toLocaleString("vi-VN");
const fmt2 = (n) => Number(n).toLocaleString("vi-VN", {maximumFractionDigits: 2});

/* ------------------------------------------------------------------ Từ điển */
const GL = {
  M1: "Bit nội bộ (M = rơ-le phụ trong bộ nhớ PLC). Theo mapping dự án: yêu cầu bắt đầu chạy, do HMI ghi.",
  M11: "Bit duy trì. OUT M11 nằm cùng rung với DPLSY; tiếp điểm M11 mắc song song với M1 nên rung vẫn thông sau khi M1 về OFF.",
  M8029: "Bit hệ thống của PLC (vùng M8xxx), là cờ liên quan đến hoàn thành lệnh. Ở Step 0 dùng tiếp điểm thường đóng; ở Step 17 dùng tiếp điểm cạnh lên. Không phải nút bấm.",
  DPLSY: "PLSY = Pulse Y output: phát chuỗi xung ra một cổng Y. Chữ D đứng đầu: các toán hạng là double-word 32 bit. Ba toán hạng: tần số (Hz), tổng số xung, cổng ra.",
  PLSY: "Lệnh phát xung dùng toán hạng 16 bit. MAIN dùng bản 32 bit DPLSY.",
  D100: "D100–D101 (32 bit): tần số xung lệnh, đơn vị Hz. Được chép từ D128 bằng DMOV ở Step 30.",
  D110: "D110–D111 (32 bit): tổng số xung cần phát. Được chép từ D104 bằng DMOV ở Step 39.",
  Y000: "Đầu ra PLC phát xung lệnh tới Servo Driver.",
  OUT: "Cuộn dây: bit ON khi rung thông, OFF ngay khi rung không thông. Không giữ trạng thái.",
  M2: "Yêu cầu chọn chiều thuận, do HMI ghi.", M8: "Yêu cầu chọn chiều nghịch, do HMI ghi.",
  SET: "Đặt bit lên ON và giữ ON, kể cả khi điều kiện của rung đã mất.",
  RST: "Reset: đưa bit (hoặc bộ đếm) về OFF/0 và giữ như vậy.",
  Y001: "Đầu ra chọn chiều quay gửi tới Driver. Theo cấu hình bộ thực hành: ON = thuận, OFF = nghịch.",
  M9: "Cờ ghi nhận lần chọn chiều thuận gần nhất. Không phải cảm biến đo chiều quay thật.",
  M10: "Cờ ghi nhận lần chọn chiều nghịch gần nhất. Không phải cảm biến đo chiều quay thật.",
  M8000: "Bit hệ thống: ON suốt thời gian PLC ở chế độ RUN, nên các lệnh sau nó chạy trong mọi vòng quét.",
  MUL: "Multiply: nhân hai số 16 bit, kết quả 32 bit lưu vào 2 thanh ghi liên tiếp (đích và đích+1).",
  DIV: "Divide: chia số nguyên 16 bit. Thương vào đích, số dư vào đích+1.",
  DDIV: "DIV = Divide, chữ D = double-word 32 bit. Chia nguyên: thương vào 2 word đích, số dư vào 2 word kế tiếp.",
  DMOV: "MOV = Move (sao chép). Chữ D = sao chép 32 bit, tức 2 word liền nhau.",
  MOV: "Sao chép 16 bit (1 word). Word cao kế tiếp không bị ghi.",
  DMUL: "Nhân hai số 32 bit, kết quả 64 bit chiếm 4 word liên tiếp.",
  D146: "Tốc độ đặt (RPM), nhập từ HMI. D146 là địa chỉ ô nhớ; giá trị bên trong mới là 5 hay 10.",
  K5000: "Hằng số thập phân 5000: số xung lệnh cho 1 vòng theo chương trình mẫu. Không đồng nhất với độ phân giải vật lý của encoder.",
  D150: "D150–D151: RPM × 5000 = xung/phút. Cần 2 word vì 50.000 vượt giới hạn số nguyên có dấu 16 bit (32.767).",
  K60: "Hằng số 60: số giây trong một phút.",
  D128: "D128–D129: thương của phép chia = tần số Hz (số nguyên). Số dư nằm ở D130–D131.",
  D130: "D130–D131: số dư của DDIV ở Step 158, nhưng vùng này cũng bị DMUL ở Step 83 (khối encoder) ghi trong mỗi vòng quét.",
  D112: "Số vòng đặt, nhập từ HMI.", D104: "D104–D105: số xung trung gian, được chép sang D110 ở Step 39.",
  D114: "Góc đặt (độ), nhập từ HMI.", D154: "D154–D155: góc × 5000.", K360: "Hằng số 360: số độ của một vòng.",
  D160: "D160–D161: thương = số xung theo góc. Số dư ở D162–D163.",
  M4: "Yêu cầu chọn chế độ số vòng (từ HMI).", M5: "Yêu cầu chọn chế độ góc (từ HMI).",
  M6: "Cờ ghi nhận chế độ số vòng.", M7: "Cờ ghi nhận chế độ góc.",
  M3: "Bit nội bộ; tiếp điểm thường đóng M3 cho phép hai bộ đếm tốc độ cao hoạt động.",
  C251: "Bộ đếm tốc độ cao 32 bit, đếm tín hiệu encoder đưa vào đầu vào X của PLC.",
  C253: "Bộ đếm tốc độ cao dùng để lấy mẫu biến thiên encoder theo thời gian.",
  D120: "D120–D121: bản sao số đếm C251.", D124: "D124–D125: số vòng nguyên theo quy đổi 5000 của MAIN.",
  D230: "Góc tích lũy quy đổi = số đếm × 72 / 1000 (= × 360 / 5000). Không tự giới hạn trong 0–360°.",
  K72: "Hằng số 72 (= 360 × 1000 / 5000).", K1000: "Hằng số 1000.",
  M8012: "Bit hệ thống dao động chu kỳ 100 ms. Step 171 dùng cạnh xuống của bit này để lấy mẫu.",
  D210: "Bản sao C253 tại thời điểm lấy mẫu.", D220: "D210 × (−1). Không khẳng định đây là RPM thực tế.",
  "K-1": "Hằng số −1.", M12: "Yêu cầu reset bộ đếm encoder.", K0: "Hằng số 0.",
  M13: "Yêu cầu xóa dữ liệu và dừng (cạnh lên).", FMOV: "Fill Move: ghi cùng một giá trị vào nhiều thanh ghi liên tiếp.",
  D0: "Thanh ghi đầu vùng bị FMOV xóa (D0–D499).", K500: "Hằng số 500: số thanh ghi bị xóa.",
  M14: "Bit điều khiển đầu ra phụ trợ Y003.", Y003: "Đầu ra phụ trợ. Chức năng vật lý chưa được xác nhận từ sơ đồ đấu dây.",
  M15: "Tăng RPM đặt thêm 1 (cạnh lên).", M16: "Giảm RPM đặt 1 (cạnh lên).", ADD: "Cộng.", SUB: "Subtract: trừ.", K1: "Hằng số 1.",
  M17: "Logic dừng hiện tại: SET M8029. Không phải dừng khẩn cấp đạt chuẩn an toàn.",
  M8161: "Bit hệ thống chọn chế độ xử lý dữ liệu 8 bit cho lệnh RS.",
  RS: "Lệnh truyền thông nối tiếp: gửi 9 byte từ D500, nhận vào D600.", D500: "Vùng dữ liệu gửi qua RS485 (D500–D508).",
  K9: "Gửi 9 byte.", D600: "Vùng nhận.", M8013: "Bit hệ thống dao động chu kỳ 1 s.",
  PLS: "Tạo xung ON đúng một vòng quét khi điều kiện chuyển lên.", M502: "Xung 1 s dùng để gửi khung dữ liệu.",
  M501: "Điều kiện được phép đóng gói và gửi khung.", M8122: "Cờ yêu cầu gửi của lệnh RS.", M8121: "Cờ trạng thái chờ gửi của lệnh RS.",
  H50: "Hằng hệ 16: 0x50 = ký tự 'P'.", H4C: "0x4C = ký tự 'L'.", K1M9: "Nhóm 4 bit M9–M12 đọc như một số.",
  ROR: "Rotate Right: quay vòng bit sang phải.", K8: "Quay 8 bit.", H0D: "CR (xuống dòng).", H0A: "LF (dòng mới).",
  D126: "Số dư xung của phép chia encoder.", D520: "Thanh ghi tạm để tách byte cao.", END: "Kết thúc chương trình, PLC quay lại Step 0."
};
const generic = (op) => /^K-?\d/.test(op) ? "Hằng số thập phân." : /^H/.test(op) ? "Hằng số hệ 16." :
  /^D\d/.test(op) ? "Thanh ghi dữ liệu 16 bit." : /^M\d/.test(op) ? "Bit nội bộ." : /^Y/.test(op) ? "Đầu ra PLC." : "Lệnh trong MAIN.";
const gl = (op) => `<b>${op}</b> — ${GL[op] || generic(op)}`;

/* ------------------------------------------------------------------ Ladder */
const CS = (t) => `<svg viewBox="0 0 40 24" class="cs" aria-hidden="true"><path d="M0 12H14M26 12H40M14 2V22M26 2V22${
  t === "nc" ? "M9 22L31 2" : t === "p" ? "M20 20V5M16 9L20 4L24 9" : t === "f" ? "M20 4V19M16 15L20 20L24 15" : ""}"/></svg>`;
const KIND = {nc: "thường đóng", p: "cạnh lên", f: "cạnh xuống", no: "thường mở"};
const ct = (op, t, on) => `<button type="button" class="ct op${on ? " on" : ""}" data-op="${op}" aria-label="${op}, tiếp điểm ${KIND[t || "no"]}"><small>${op}</small>${CS(t)}</button>`;
const tk = (t) => {
  const k = /^[KH]-?\d|^H[0-9A-F]/.test(t) && t !== "K1M9" ? "tk" : /^[DC]\d/.test(t) ? "td" : /^[MXY]\d|^K1M/.test(t) ? "tb" : "ti";
  return t === "…" ? `<span class="ti">…</span>` : `<button type="button" class="op ${k}" data-op="${t}">${t}</button>`;
};
function rung(r, st) {
  let p = true, L = r.c.length ? `<span class="cell"><span class="w on lead"></span></span>` : "";
  for (const c of r.c) {
    if (c.or) {
      const vs = c.or.map((o) => !!st[o]); const v = vs.some(Boolean);
      L += `<span class="or${p && v ? " on" : ""}">${c.or.map((o, i) => `<span class="cell">${ct(o, "no", vs[i])}<span class="w${p && vs[i] ? " on" : ""}"></span></span>`).join("")}</span>`;
      p = p && v;
    } else {
      const v = c.t === "nc" ? !st[c.op] : !!st[c.op];
      L += `<span class="cell">${ct(c.op, c.t, v)}</span>`; p = p && v;
      L += `<span class="cell"><span class="w${p ? " on" : ""}"></span></span>`;
    }
  }
  const O = r.o.map((o) => {
    const q = p && (!o.c || (o.ct === "nc" ? !st[o.c] : !!st[o.c]));
    const coil = o.t[0] === "OUT";
    return `<div class="ol${q ? " on" : ""}${o.dim ? " dim" : ""}"><span class="w"></span>${o.c ? ct(o.c, o.ct, o.ct === "nc" ? !st[o.c] : !!st[o.c]) + '<span class="w"></span>' : ""}<span class="w g"></span><span class="ins${coil ? " coil" : ""}">${(coil ? o.t.slice(1) : o.t).map(tk).join("")}</span><span class="sn">${o.s ?? ""}</span></div>`;
  }).join("");
  return `<div class="rung"><span class="sn0">${r.s}</span><div class="ctz">${L}</div><div class="outs${p ? " on" : ""}">${O}</div></div>`;
}
function ladder(el, rs, st = {}, note = "") {
  if (!el) return;
  el.setAttribute("data-lad", "");
  el.innerHTML = `<div class="lad"><div class="lad-scroll"><div class="rail">${rs.map((r) => rung(r, st)).join("")}</div></div>${note ? `<p class="lad-note">${note}</p>` : ""}<div class="gl" aria-live="polite">${el.dataset.op ? gl(el.dataset.op) : "Bấm vào lệnh hoặc toán hạng để xem giải thích."}</div></div>`;
  if (el.dataset.op) el.querySelectorAll(`.op[data-op="${el.dataset.op}"]`).forEach((b) => b.classList.add("cur"));
}

/* Các rung đối chiếu PDF MAIN (trang 7–15) */
const R0 = {s: 0, c: [{or: ["M1", "M11"]}, {op: "M8029", t: "nc"}], o: [{t: ["DPLSY", "D100", "D110", "Y000"]}, {t: ["OUT", "M11"]}]};
const R17 = {s: 17, c: [{op: "M8029", t: "p"}], o: [{t: ["RST", "M6"]}, {t: ["RST", "M7"]}]};
const R21 = {s: 21, c: [{op: "M2"}], o: [{t: ["SET", "Y001"]}, {t: ["SET", "M9"]}, {t: ["RST", "M10"]}]};
const R25 = {s: 25, c: [{op: "M8"}], o: [{t: ["RST", "Y001"]}, {t: ["SET", "M10"]}, {t: ["RST", "M9"]}]};
const M8K = {
  copy: [{s: 30, t: ["DMOV", "D128", "D100"]}, {s: 39, t: ["DMOV", "D104", "D110"]}, {c: "M3", ct: "nc", t: ["OUT", "C251", "K1000"]}, {c: "M3", ct: "nc", t: ["OUT", "C253", "K1000"]}],
  enc: [{s: 61, t: ["DMOV", "C251", "D120"]}, {s: 70, t: ["DDIV", "D120", "K5000", "D124"]}, {s: 83, t: ["DMUL", "D120", "K72", "D130"]}, {s: 96, t: ["DDIV", "D130", "K1000", "D230"]}],
  pulse: [{s: 111, c: "M4", t: ["MUL", "D112", "K5000", "D104"]}, {s: 118, c: "M4", t: ["SET", "M6"]}, {s: 119, c: "M4", t: ["RST", "M7"]},
    {s: 121, t: ["MUL", "D114", "K5000", "D154"]}, {s: 128, t: ["DDIV", "D154", "K360", "D160"]},
    {s: 143, c: "M5", t: ["MOV", "D160", "D104"]}, {s: 148, c: "M5", t: ["SET", "M7"]}, {s: 149, c: "M5", t: ["RST", "M6"]}],
  speed: [{s: 151, t: ["MUL", "D146", "K5000", "D150"]}, {s: 158, t: ["DDIV", "D150", "K60", "D128"]}]
};
const R29 = (parts) => ({s: 29, c: [{op: "M8000"}], o: parts});
const RX = {
  r171: {s: 171, c: [{op: "M8012", t: "f"}], o: [{t: ["DMOV", "C253", "D210"]}, {t: ["DMUL", "D210", "K-1", "D220"]}, {t: ["RST", "C253"]}]},
  r197: {s: 197, c: [{op: "M12"}], o: [{t: ["DMOV", "K0", "C251"]}, {t: ["DMOV", "K0", "C253"]}]},
  r216: {s: 216, c: [{op: "M13", t: "p"}], o: [{t: ["FMOV", "K0", "D0", "K500"]}, {t: ["SET", "M8029"]}, {t: ["RST", "M11"]}]},
  r228: {s: 228, c: [{op: "M14"}], o: [{t: ["OUT", "Y003"]}]},
  r230: {s: 230, c: [{op: "M15", t: "p"}], o: [{t: ["ADD", "D146", "K1", "D146"]}]},
  r239: {s: 239, c: [{op: "M16", t: "p"}], o: [{t: ["SUB", "D146", "K1", "D146"]}]},
  r248: {s: 248, c: [{op: "M17"}], o: [{t: ["SET", "M8029"]}]},
  r251: {s: 251, c: [{op: "M8000"}], o: [{t: ["OUT", "M8161"]}]},
  r254: {s: 254, c: [{op: "M8000"}], o: [{t: ["RS", "D500", "K9", "D600", "K0"]}]},
  r264: {s: 264, c: [{op: "M8013"}], o: [{t: ["PLS", "M502"]}]},
  r267: {s: 267, c: [{op: "M502"}, {op: "M8122", t: "nc"}, {op: "M8121", t: "nc"}], o: [{t: ["OUT", "M501"]}]}
};
const R501 = [[271, ["MOV", "H50", "D500"]], [277, ["MOV", "H4C", "D501"]], [283, ["MOV", "D146", "D502"]], [289, ["MOV", "K1M9", "D503"]],
  [295, ["MOV", "D124", "D504"]], [301, ["MOV", "D126", "D505"]], [307, ["MOV", "D126", "D520"]], [313, ["ROR", "D520", "K8"]],
  [319, ["MOV", "D520", "D506"]], [325, ["MOV", "H0D", "D507"]], [331, ["MOV", "H0A", "D508"]], [337, ["SET", "M8122"]]].map(([s, t]) => ({s, c: [{op: "M501"}], o: [{t}]}));

/* ------------------------------------------------------------------ Khung thành phần */
let api = {onAsk: () => {}, onChange: () => {}};
let cur;            // module đang mở
let sel = "";       // lệnh/toán hạng đang chọn
const loops = new Set();
const stopLoops = () => { for (const id of loops) cancelAnimationFrame(id); loops.clear(); for (const t of timers) clearTimeout(t); timers.clear(); };
const timers = new Set();
const later = (fn, ms) => { const t = setTimeout(() => { timers.delete(t); fn(); }, ms); timers.add(t); };

function ctx(exId, extra = {}) {
  const req = cur.req.filter((id) => P.done[id]).length;
  return {
    module_id: cur.id,
    step_id: exId || cur.id + "_doc",
    selected_text: (sel ? sel + ": " + (GL[sel] || "") : cur.title).slice(0, 1500),
    practice_state: Object.assign({module_title: cur.title, exercise_id: exId || null, progress: `${req}/${cur.req.length}`}, last[exId] || {}, extra)
  };
}
function ask(q, exId, extra) { api.onAsk(q, ctx(exId, extra)); }

function mark(id) {
  if (P.done[id]) return;
  P.done[id] = 1; saveP(); refreshNav();
}
const doneTag = (id) => `<span class="ex-done" data-for="${id}" ${P.done[id] ? "" : "hidden"}>✓ Đã đạt</span>`;
const showDone = (root, id) => root.querySelectorAll(`.ex-done[data-for="${id}"]`).forEach((e) => { e.hidden = false; });

function predict(el, id, q, opts, after) {
  el.innerHTML = `<div class="pc"><p class="q">${q} ${doneTag(id)}</p><div class="opts">${opts.map((o, i) => `<button type="button" data-i="${i}">${o.t}</button>`).join("")}</div><p class="fb" aria-live="polite"></p><div class="ask-row"></div></div>`;
  const show = (i) => {
    const o = opts[i], f = el.querySelector(".fb");
    el.querySelectorAll(".opts button").forEach((x) => x.classList.toggle("sel", +x.dataset.i === i));
    f.className = "fb " + (o.ok ? "good" : "bad"); f.textContent = (o.ok ? "✓ " : "✗ ") + o.fb;
    const ar = el.querySelector(".ask-row");
    ar.innerHTML = o.ok ? "" : `<button type="button" class="link-ask">Hỏi AI vì sao lựa chọn này chưa đúng</button>`;
    const b = ar.querySelector("button");
    if (b) b.onclick = () => ask(`Câu hỏi: "${q}". Em đã chọn "${o.t}". Vì sao chưa đúng? Giải thích ngắn gọn, đừng nói luôn đáp án.`, id);
  };
  el.querySelectorAll(".opts button").forEach((b) => b.onclick = () => {
    const i = +b.dataset.i, o = opts[i];
    last[id] = {answer: o.t, wrong: !o.ok};
    show(i);
    if (o.ok) { mark(id); showDone(el, id); if (after) after(); }
  });
  if (P.done[id]) { const i = opts.findIndex((o) => o.ok); show(i); if (after) after(true); }
}

function fill(el, id, cfg) {
  const S = cfg.slots; let v = S.map(() => null), res = null;
  const check = cfg.accept || ((vals) => vals.map((x, i) => x === cfg.ok[i]));
  if (P.done[id]) { v = [...cfg.ok]; res = v.map(() => true); }
  const msg = () => res.every(Boolean) ? "✓ " + cfg.win :
    v.map((x, i) => res[i] ? "" : "✗ " + ((cfg.why?.[i]?.[x]) || cfg.why?.[x] || `Ô “${S[i]}” chưa đúng.`)).filter(Boolean).join(" ");
  const r = () => {
    el.innerHTML = `<div class="bf">${cfg.q ? `<p class="q">${cfg.q} ${doneTag(id)}</p>` : doneTag(id)}<div class="slots">${S.map((s, i) => `<button type="button" class="slot${v[i] ? " full" : ""}${res ? (res[i] ? " good" : " bad") : ""}" data-i="${i}" aria-label="Ô ${s}: ${v[i] || "trống"}"><small>${s}</small><b>${v[i] || "?"}</b></button>`).join("")}</div>
      <div class="pool">${cfg.pool.map((t) => `<button type="button" class="blk" data-t="${t}" ${!cfg.reuse && v.includes(t) ? "disabled" : ""}>${t}</button>`).join("")}</div>
      <div class="row"><button type="button" class="btn pri chk">Kiểm tra</button><button type="button" class="btn ghost clr">Làm lại</button></div>
      <p class="fb ${res ? (res.every(Boolean) ? "good" : "bad") : ""}" aria-live="polite">${res ? msg() : ""}</p></div>`;
    el.querySelectorAll(".blk").forEach((b) => b.onclick = () => { const i = v.indexOf(null); if (i < 0) return; v[i] = b.dataset.t; res = null; r(); });
    el.querySelectorAll(".slot").forEach((b) => b.onclick = () => { v[b.dataset.i] = null; res = null; r(); });
    el.querySelector(".chk").onclick = () => {
      if (v.includes(null)) { res = null; r(); el.querySelector(".fb").textContent = "Còn ô trống."; return; }
      res = check(v); last[id] = {answer: v.join(" "), wrong: !res.every(Boolean)}; r();
      if (res.every(Boolean)) { mark(id); if (cfg.done) cfg.done(); }
    };
    el.querySelector(".clr").onclick = () => { v = S.map(() => null); res = null; r(); };
  };
  r();
}

function hints(el, id, hs, question) {
  let n = 0;
  const r = () => {
    el.innerHTML = `<div class="hn">${hs.slice(0, n).map((h, i) => `<p><b>Gợi ý ${i + 1}${i === hs.length - 1 ? " · đáp án" : ""}:</b> ${h}</p>`).join("")}<div class="row">${n < hs.length ? `<button type="button" class="btn ghost hb">${n ? "Gợi ý mức tiếp theo" : "Cần gợi ý?"}</button>` : ""}${n >= 2 ? `<button type="button" class="btn ai">Hỏi AI Tutor về bài này</button>` : ""}</div></div>`;
    const hb = el.querySelector(".hb"); if (hb) hb.onclick = () => { n++; r(); };
    const a = el.querySelector(".ai"); if (a) a.onclick = () => ask(question, id, {hint_level: n});
  };
  r();
}

function numq(el, id, cfg) {
  const norm = (s) => s.replace(/[.\s]/g, "").replace(",", ".");
  el.innerHTML = `<div class="nq"><p class="q">${cfg.q} ${doneTag(id)}</p><div class="nq-grid">${cfg.f.map((f, i) => `<label>${f.l}<input inputmode="numeric" autocomplete="off" data-i="${i}" ${P.done[id] ? `value="${f.a}"` : ""}></label>`).join("")}</div>
    <div class="row"><button type="button" class="btn pri chk">Kiểm tra</button></div><p class="fb" aria-live="polite"></p><div class="ask-row"></div></div>`;
  el.querySelector(".chk").onclick = () => {
    const ins = [...el.querySelectorAll("input")], out = [];
    let all = true;
    ins.forEach((inp, i) => {
      const raw = norm(inp.value.trim()), f = cfg.f[i];
      let ok = false, m;
      if (!/^-?\d+$/.test(raw)) m = `${f.l}: nhập một số nguyên.`;
      else if (+raw === f.a) ok = true;
      else m = `${f.l}: ${f.why ? f.why(+raw) : "chưa đúng."}`;
      inp.setAttribute("aria-invalid", String(!ok)); inp.classList.toggle("bad", !ok); inp.classList.toggle("good", ok);
      if (!ok) { all = false; out.push(m); }
    });
    last[id] = {answer: ins.map((x) => x.value).join(", "), wrong: !all};
    const fb = el.querySelector(".fb");
    fb.className = "fb " + (all ? "good" : "bad");
    fb.textContent = all ? "✓ " + cfg.win : "✗ " + out.join(" ");
    const ar = el.querySelector(".ask-row");
    ar.innerHTML = all ? "" : `<button type="button" class="link-ask">Hỏi AI cách tính</button>`;
    const b = ar.querySelector("button"); if (b) b.onclick = () => ask(`${cfg.q} Em nhập: ${last[id].answer}. Em sai ở bước nào? Hướng dẫn từng bước, đừng đưa đáp án ngay.`, id);
    if (all) { mark(id); showDone(el, id); }
  };
}

function disk(svg, deg, label, dir = 1) {
  if (!svg) return;
  const a = ((deg % 360) + 360) % 360, rad = (dir * a - 90) * Math.PI / 180;
  const ex = 90 + 70 * Math.cos(rad), ey = 90 + 70 * Math.sin(rad), big = a > 180 ? 1 : 0;
  const arc = deg < 0.5 ? "" : a < 0.5 ? `<circle class="arc" cx="90" cy="90" r="70"/>` : `<path class="arc" d="M90 20A70 70 0 ${big} ${dir > 0 ? 1 : 0} ${ex.toFixed(1)} ${ey.toFixed(1)}"/>`;
  svg.innerHTML = `<circle class="rim" cx="90" cy="90" r="70"/>${[0, 90, 180, 270].map((t) => { const q = (t - 90) * Math.PI / 180; return `<line class="tick" x1="${90 + 60 * Math.cos(q)}" y1="${90 + 60 * Math.sin(q)}" x2="${90 + 80 * Math.cos(q)}" y2="${90 + 80 * Math.sin(q)}"/>`; }).join("")}${arc}<line class="hand" x1="90" y1="90" x2="${(90 + 58 * Math.cos(rad)).toFixed(1)}" y2="${(90 + 58 * Math.sin(rad)).toFixed(1)}"/><circle cx="90" cy="90" r="6" class="hub"/><text x="90" y="128">${label}</text>`;
}
const sec = (lbl, title, body) => `<section class="sec"><p class="lbl">${lbl}</p>${title ? `<h3>${title}</h3>` : ""}${body}</section>`;
const lamps = (keys, st) => keys.map((k) => `<span class="lamp${st[k] ? " on" : ""}">${k}</span>`).join("");

/* ================================================================== MODULE 1 */
const M_F00 = {
  id: "F00", title: "Nhập môn PLC và Ladder", req: ["f-mem", "f-logic", "f-pred"],
  html: () => `
<p class="lead">Bạn nhập tốc độ trên màn hình HMI và bấm Start, trục động cơ bắt đầu quay. Giữa cú bấm và chuyển động đó đã xảy ra những gì?</p>
${sec("Quan sát", "Các thiết bị trong bộ thực hành", `
<div class="row"><button type="button" class="btn ghost" data-flow="ctrl">Xem luồng điều khiển</button><button type="button" class="btn ghost" data-flow="fb">Xem luồng phản hồi</button></div>
<svg class="sys" id="sys" viewBox="0 0 700 300" role="img" aria-label="Sơ đồ HMI, PLC, Driver, Servo, Encoder, RS485, Gateway, Unity">
<defs><marker id="ar" viewBox="0 0 10 10" refX="9" refY="5" markerWidth="7" markerHeight="7" orient="auto"><path d="M0 0L10 5L0 10z" fill="context-stroke"/></marker></defs>
<path class="fl ctrl" d="M140 54H196"/><path class="fl ctrl" d="M320 54H376"/><path class="fl ctrl" d="M500 54H556"/>
<path class="fl shaft" d="M620 78V128"/>
<path class="fl fbk" d="M556 152H290V82"/><path class="fl fbk" d="M240 78V226"/><path class="fl fbk" d="M320 250H376"/><path class="fl fbk" d="M500 250H556"/>
<text class="fx" x="170" y="98">ghi M, D</text><text class="fx" x="350" y="98">Y000, Y001</text><text class="fx" x="420" y="144">đếm bằng C251</text><text class="fx" x="634" y="108">trục</text>
${[["hmi", 20, 30, "HMI"], ["plc", 200, 30, "PLC FX3U"], ["drv", 380, 30, "Servo Driver"], ["mot", 560, 30, "Servo Motor"], ["enc", 560, 128, "Encoder"], ["rs", 180, 226, "RS485"], ["gw", 380, 226, "Gateway"], ["un", 560, 226, "Unity"]]
    .map(([k, x, y, t]) => `<g class="nd" data-n="${k}" tabindex="0" role="button" aria-label="${t}"><rect x="${x}" y="${y}" width="120" height="48" rx="10"/><text x="${x + 60}" y="${y + 29}">${t}</text></g>`).join("")}
</svg>
<p class="explain" id="sysx">Bấm vào một thiết bị để xem nó làm gì.</p>`)}
${sec("Hiểu", "PLC xử lý yêu cầu theo vòng quét", `
<div class="scan"><div class="ph" data-ph="0"><b>1</b>Đọc trạng thái đầu vào và các bit do HMI ghi</div><div class="ph" data-ph="1"><b>2</b>Thực hiện MAIN từ Step <span id="scs">0</span> tới END (340), lần lượt từng rung</div><div class="ph" data-ph="2"><b>3</b>Cập nhật các đầu ra như Y000, Y001</div></div>
<div class="row"><button type="button" class="btn pri" id="scanbtn">Chạy thử một vòng quét</button><span class="note">Ở chế độ RUN, PLC lặp lại ba bước này liên tục và rất nhanh.</span></div>
<p class="note">Hệ quả quan trọng sẽ gặp lại ở bài Tốc độ: lệnh đứng ở Step nhỏ chạy trước lệnh đứng ở Step lớn trong cùng một vòng quét.</p>`)}
${sec("Hiểu", "Vùng nhớ: X, Y, M, D, C, K, H", `
<div class="memk" id="memk">${["X", "Y", "M", "D", "C", "K", "H"].map((k) => `<button type="button" data-k="${k}">${k}</button>`).join("")}</div>
<p class="explain" id="memx">Bấm vào từng ký hiệu.</p>
<div class="mem"><div><b class="mono">M9</b><div class="cells"><span class="bit">1</span></div><span class="note">Bit: chỉ ON (1) hoặc OFF (0)</span></div>
<div><b class="mono">D146</b><div class="cells"><span>10</span></div><span class="note">Word 16 bit: số nguyên có dấu từ −32.768 đến 32.767. <b>D146</b> là tên ô nhớ, <b>10</b> là giá trị bên trong.</span></div>
<div><b class="mono">D150 + D151</b><div class="cells"><span>D151: 0</span><span>D150: 50.000</span></div><span class="note">Double-word 32 bit: ghép 2 word liền nhau để chứa số lớn hơn 32.767</span></div></div>
<div id="f-mem" class="ex"></div>`)}
${sec("Thử", "Rung đơn giản nhất: một tiếp điểm, một cuộn dây", `
<p>Ladder mượn hình ảnh mạch điện. Ta nói rung <b>thông</b> khi điều kiện logic bên trái đúng; đó là logic trong PLC, không phải dòng điện thật chạy qua. Các rung dưới đây chỉ để minh họa, không thuộc MAIN.</p>
<div class="seg" id="lpat"><button type="button" data-p="one" class="on">Một tiếp điểm</button><button type="button" data-p="and">VÀ (nối tiếp)</button><button type="button" data-p="or">HOẶC (song song)</button><button type="button" data-p="not">KHÔNG (thường đóng)</button></div>
<div class="tg" id="ltg"></div><div id="llad"></div><p class="explain" id="lx"></p>`)}
${sec("Áp dụng", "Rung Step 0 thật của MAIN", `
<p>Bây giờ đọc rung đầu tiên của MAIN: <b>(M1 HOẶC M11) VÀ KHÔNG M8029</b>. Lệnh DPLSY bên phải sẽ học ở bài Chạy và dừng; lúc này chỉ cần biết khi nào rung thông.</p>
<div id="f-pred" class="ex"></div>
<p class="q">Thử thách: bật/tắt các bit để tìm <b>cả 3</b> tổ hợp làm rung thông. ${doneTag("f-logic")}</p>
<div class="tg" id="ftg"></div><div id="flad"></div><p class="fb" id="ffound"></p>
<p class="note">Trên PLC thật, M11 do lệnh OUT ghi; ở đây bạn bật tay để tập đọc logic.</p>`)}`,
  bind(root) {
    const NX = {hmi: "HMI: màn hình cảm ứng. Sinh viên nhập RPM, chọn chiều, bấm Start; HMI ghi các giá trị đó vào bit M và thanh ghi D của PLC.", plc: "PLC FX3U: đọc các ô nhớ, thực hiện MAIN theo vòng quét rồi xuất tín hiệu ra cổng Y.", drv: "Servo Driver: nhận xung lệnh từ Y000 và tín hiệu chiều từ Y001, cấp dòng điện cho động cơ.", mot: "Servo Motor: quay theo xung lệnh. Mỗi xung là một bước nhỏ; càng nhiều xung mỗi giây thì quay càng nhanh.", enc: "Encoder: gắn trên trục, đo chuyển động thật rồi gửi tín hiệu về bộ đếm tốc độ cao C251 của PLC. Đây là giá trị đo, khác với giá trị đặt.", rs: "RS485: PLC gửi khung 9 byte dữ liệu giám sát mỗi giây.", gw: "Gateway: nhận và giải mã khung RS485 thành dữ liệu telemetry.", un: "Unity Digital Twin: hiển thị trạng thái và chuyển động, và bộ chấm điểm Test chạy ở đây."};
    const sys = root.querySelector("#sys");
    sys.querySelectorAll(".nd").forEach((g) => { const go = () => { sys.querySelectorAll(".nd").forEach((x) => x.classList.toggle("cur", x === g)); root.querySelector("#sysx").textContent = NX[g.dataset.n]; }; g.onclick = go; g.onkeydown = (e) => { if (e.key === "Enter" || e.key === " ") { e.preventDefault(); go(); } }; });
    root.querySelectorAll("[data-flow]").forEach((b) => b.onclick = () => {
      const f = b.dataset.flow; sys.classList.toggle("show-ctrl", f === "ctrl"); sys.classList.toggle("show-fb", f === "fb");
      root.querySelector("#sysx").textContent = f === "ctrl" ? "Luồng điều khiển: HMI → PLC → Driver → Motor. Đây là đường đi của lệnh (giá trị đặt)." : "Luồng phản hồi: Encoder → PLC → RS485 → Gateway → Unity. Đây là đường đi của dữ liệu đo, dùng để giám sát và chấm điểm.";
    });
    const scb = root.querySelector("#scanbtn");
    scb.onclick = () => {
      scb.disabled = true; const ph = root.querySelectorAll(".ph"); let k = 0;
      const step = () => { ph.forEach((p, i) => p.classList.toggle("on", i === k));
        if (k === 1) { let s = 0; const run = () => { s = Math.min(340, s + 12); root.querySelector("#scs").textContent = s; if (s < 340) later(run, 30); else { k = 2; later(step, 250); } }; run(); return; }
        if (k < 2) { k++; later(step, 700); } else later(() => { ph.forEach((p) => p.classList.remove("on")); root.querySelector("#scs").textContent = "0"; scb.disabled = false; }, 900); };
      step();
    };
    const MX = {X: "X: đầu vào PLC (tín hiệu từ bên ngoài đi vào). Ví dụ: các bộ đếm tốc độ cao như C251 đếm tín hiệu encoder đưa vào đầu vào X.", Y: "Y: đầu ra PLC. Trong MAIN: Y000 phát xung lệnh, Y001 chọn chiều quay.", M: "M: bit nhớ nội bộ, chỉ tồn tại trong PLC. M1 là yêu cầu chạy do HMI ghi; M8000 là bit hệ thống luôn ON khi RUN.", D: "D: thanh ghi dữ liệu 16 bit, chứa số. D146 chứa RPM đặt.", C: "C: bộ đếm (Counter). C251 và C253 là bộ đếm tốc độ cao 32 bit dùng cho encoder.", K: "K: tiền tố hằng số thập phân. K5000 là con số 5000, không phải ô nhớ.", H: "H: tiền tố hằng số hệ 16. H50 = 0x50 = ký tự 'P' trong khung RS485."};
    root.querySelector("#memk").onclick = (e) => { const b = e.target.closest("button"); if (!b) return; root.querySelectorAll("#memk button").forEach((x) => x.classList.toggle("on", x === b)); root.querySelector("#memx").textContent = MX[b.dataset.k]; };
    predict(root.querySelector("#f-mem"), "f-mem", "Trong lệnh MUL D146 K5000 D150, con số 146 và con số 5000 khác nhau thế nào?", [
      {t: "Cả hai đều là giá trị để nhân", fb: "Chưa đúng. Chữ D đứng trước cho biết 146 là số hiệu ô nhớ. Giá trị thật nằm bên trong ô D146."},
      {t: "146 là số hiệu ô nhớ, 5000 là giá trị hằng", ok: 1, fb: "Đúng. D146 là địa chỉ (bên trong có thể là 5 hay 10), còn K5000 là chính con số 5000."},
      {t: "Cả hai đều là địa chỉ ô nhớ", fb: "Chưa đúng. Tiền tố K nghĩa là hằng số thập phân, không phải ô nhớ."}]);
    // Phòng thí nghiệm logic
    const PAT = {
      one: {r: {s: "—", c: [{op: "M0"}], o: [{t: ["OUT", "M20"]}]}, k: ["M0"], x: "Tiếp điểm thường mở: M0 = ON thì rung thông và cuộn dây M20 bật. M0 = OFF thì M20 tắt."},
      and: {r: {s: "—", c: [{op: "M0"}, {op: "M1"}], o: [{t: ["OUT", "M20"]}]}, k: ["M0", "M1"], x: "Nối tiếp = VÀ: phải có cả M0 và M1 thì rung mới thông."},
      or: {r: {s: "—", c: [{or: ["M0", "M1"]}], o: [{t: ["OUT", "M20"]}]}, k: ["M0", "M1"], x: "Song song = HOẶC: chỉ cần một trong hai nhánh thông."},
      not: {r: {s: "—", c: [{op: "M0", t: "nc"}], o: [{t: ["OUT", "M20"]}]}, k: ["M0"], x: "Tiếp điểm thường đóng (có gạch chéo) = KHÔNG: thông khi M0 = OFF, ngắt khi M0 = ON."}};
    let pat = "one"; const ls = {M0: 0, M1: 0};
    const lr = () => { const p = PAT[pat]; root.querySelector("#ltg").innerHTML = p.k.map((k) => `<button type="button" class="${ls[k] ? "on" : ""}" data-k="${k}" aria-pressed="${!!ls[k]}">${k} = ${ls[k] ? "ON" : "OFF"}</button>`).join("");
      ladder(root.querySelector("#llad"), [p.r], ls); root.querySelector("#lx").textContent = p.x; };
    root.querySelector("#ltg").onclick = (e) => { const b = e.target.closest("button"); if (!b) return; ls[b.dataset.k] ^= 1; lr(); };
    root.querySelector("#lpat").onclick = (e) => { const b = e.target.closest("button"); if (!b) return; pat = b.dataset.p; root.querySelectorAll("#lpat button").forEach((x) => x.classList.toggle("on", x === b)); lr(); };
    lr();
    predict(root.querySelector("#f-pred"), "f-pred", "M1 = ON và M8029 = ON. Rung Step 0 có thông tới DPLSY không?", [
      {t: "Có, vì M1 đang ON", fb: "Chưa đúng. M8029 dùng tiếp điểm thường đóng: bit ON thì tiếp điểm mở ra và rung bị ngắt."},
      {t: "Không", ok: 1, fb: "Đúng. Tiếp điểm thường đóng chỉ thông khi bit OFF. Rung đọc là (M1 HOẶC M11) VÀ KHÔNG M8029."}]);
    const fs = {M1: 0, M11: 0, M8029: 0}; const found = new Set();
    const fr = () => {
      const on = (fs.M1 || fs.M11) && !fs.M8029; if (on) found.add(`${fs.M1}${fs.M11}${fs.M8029}`);
      root.querySelector("#ftg").innerHTML = Object.keys(fs).map((k) => `<button type="button" class="${fs[k] ? "on" : ""}" data-k="${k}" aria-pressed="${!!fs[k]}">${k} = ${fs[k] ? "ON" : "OFF"}</button>`).join("");
      ladder(root.querySelector("#flad"), [R0], fs);
      const f = root.querySelector("#ffound"); f.className = "fb " + (found.size >= 3 || P.done["f-logic"] ? "good" : "");
      f.textContent = P.done["f-logic"] || found.size >= 3 ? "✓ Đủ 3 tổ hợp: M8029 phải OFF, và M1 hoặc M11 (hoặc cả hai) ON." : `Rung ${on ? "đang thông" : "chưa thông"} · đã tìm ${found.size}/3 tổ hợp.`;
      if (found.size >= 3) { mark("f-logic"); showDone(root, "f-logic"); }
    };
    root.querySelector("#ftg").onclick = (e) => { const b = e.target.closest("button"); if (!b) return; fs[b.dataset.k] ^= 1; fr(); };
    fr();
  }
};

/* ================================================================== MODULE 2 */
const M_P01 = {
  id: "P01", title: "Điều khiển chiều quay", req: ["c-pred", "c-build"],
  html: () => `
<p class="lead">Test 2 yêu cầu quay thuận 180° rồi quay nghịch 180°. Nút chọn chiều trên HMI chỉ được nhấn rồi nhả. Làm sao PLC nhớ chiều đã chọn, và tín hiệu chiều đi tới đâu?</p>
${sec("Quan sát", "Y001 quyết định chiều, Y000 quyết định có quay hay không", `
<div class="dirbox"><svg viewBox="0 0 420 170" class="dirsvg" role="img" aria-label="PLC gửi Y000 và Y001 tới Driver, Driver điều khiển động cơ">
<rect x="10" y="40" width="100" height="80" rx="10" class="bx"/><text x="60" y="34" class="cap">PLC</text>
<text x="60" y="72" class="pin" id="py0">Y000</text><text x="60" y="104" class="pin" id="py1">Y001</text>
<path d="M110 68H200" class="wire" id="w0"/><path d="M110 100H200" class="wire" id="w1"/>
<rect x="200" y="40" width="90" height="80" rx="10" class="bx"/><text x="245" y="34" class="cap">Driver</text>
<path d="M290 80H318" class="wire on"/></svg>
<svg class="disk spin" id="dmot" viewBox="0 0 180 180"></svg></div>
<div class="row"><button type="button" class="btn" id="ty1" aria-pressed="true">Y001 = ON (thuận)</button><button type="button" class="btn" id="ty0" aria-pressed="false">Phát xung Y000</button></div>
<p class="explain" id="dirx"></p>
<p class="note">Theo cấu hình bộ thực hành: Y001 ON là chiều thuận, OFF là chiều nghịch. Chọn chiều <b>không</b> làm động cơ chạy; chỉ khi có xung từ Y000 động cơ mới quay.</p>`)}
${sec("Dự đoán", "", `<div id="c-pred" class="ex"></div>`)}
${sec("Chạy và so sánh", "SET giữ trạng thái, OUT thì không", `
<div class="row"><button type="button" class="btn pri" id="pm2">Nhấn rồi nhả M2 (thuận)</button><button type="button" class="btn pri" id="pm8">Nhấn rồi nhả M8 (nghịch)</button>
<label class="chkl"><input type="checkbox" id="pout"> Thử viết <span class="mono">OUT Y001</span> thay cho <span class="mono">SET Y001</span></label></div>
<div class="lamps" id="plamps"></div><div id="plad"></div>
<p class="note">M9 và M10 là cờ ghi nhận lần chọn gần nhất, không phải cảm biến đo chiều quay. MAIN không đảm bảo chúng luôn ngược nhau: chẳng hạn khi PLC vừa khởi động và chưa chọn chiều nào, cả hai có thể cùng OFF.</p>`)}
${sec("Tự làm", "Ghép nhánh thuận và nhánh nghịch", `<div id="c-build" class="ex"></div><div id="c-hint"></div>`)}`,
  bind(root) {
    let y1 = 1, y0 = 0, ang = 0, lt = 0;
    const draw = () => {
      root.querySelector("#ty1").textContent = `Y001 = ${y1 ? "ON (thuận)" : "OFF (nghịch)"}`; root.querySelector("#ty1").setAttribute("aria-pressed", String(!!y1));
      root.querySelector("#ty0").textContent = y0 ? "Dừng phát xung Y000" : "Phát xung Y000"; root.querySelector("#ty0").setAttribute("aria-pressed", String(!!y0));
      root.querySelector("#w0").classList.toggle("pulse", !!y0); root.querySelector("#w1").classList.toggle("on", !!y1);
      root.querySelector("#dirx").textContent = y0 ? `Có xung: động cơ quay ${y1 ? "thuận" : "nghịch"}.` : `Không có xung: động cơ đứng yên dù Y001 đang ${y1 ? "ON" : "OFF"}.`;
    };
    const tick = (t) => { const dt = lt ? (t - lt) / 1000 : 0; lt = t; if (y0) ang += (y1 ? 1 : -1) * 90 * dt;
      disk(root.querySelector("#dmot"), Math.abs(ang) % 360, y0 ? (y1 ? "thuận ↻" : "nghịch ↺") : "đứng yên", ang >= 0 ? 1 : -1);
      if (y0) { const id = requestAnimationFrame(tick); loops.add(id); } else lt = 0; };
    root.querySelector("#ty1").onclick = () => { y1 ^= 1; ang = 0; draw(); tick(performance.now()); };
    root.querySelector("#ty0").onclick = () => { y0 ^= 1; draw(); if (y0) { lt = 0; loops.add(requestAnimationFrame(tick)); } };
    draw(); tick(0);
    predict(root.querySelector("#c-pred"), "c-pred", "Nhấn M2 rồi nhả tay. Y001 sẽ thế nào?", [
      {t: "Về OFF ngay khi nhả", fb: "Đó là cách OUT hoạt động. MAIN dùng SET. Bật ô “Thử viết OUT Y001” bên dưới để so sánh."},
      {t: "Giữ ON cho tới khi có lệnh RST Y001 (nhấn M8)", ok: 1, fb: "Đúng. SET chốt bit ở ON; chỉ RST Y001 ở rung M8 mới đưa nó về OFF."}]);
    const s = {M2: 0, M8: 0, Y001: 0, M9: 0, M10: 0};
    const pr = () => { const om = root.querySelector("#pout").checked;
      root.querySelector("#plamps").innerHTML = lamps(["M2", "M8", "Y001", "M9", "M10"], s);
      ladder(root.querySelector("#plad"), [om ? {s: 21, c: [{op: "M2"}], o: [{t: ["OUT", "Y001"]}, {t: ["SET", "M9"]}, {t: ["RST", "M10"]}]} : R21, R25], s, om ? "Bản sửa thử, không phải MAIN gốc." : ""); };
    const scan = () => { const om = root.querySelector("#pout").checked;
      if (s.M2) { s.Y001 = 1; s.M9 = 1; s.M10 = 0; } else if (om) s.Y001 = 0;
      if (s.M8) { s.Y001 = 0; s.M10 = 1; s.M9 = 0; } };
    const press = (k) => { s[k] = 1; scan(); pr(); later(() => { s[k] = 0; scan(); pr(); }, 700); };
    root.querySelector("#pm2").onclick = () => press("M2"); root.querySelector("#pm8").onclick = () => press("M8");
    root.querySelector("#pout").onchange = () => { Object.assign(s, {Y001: 0, M9: 0, M10: 0}); pr(); };
    pr();
    const OUTW = "OUT không giữ trạng thái: nhả nút là bit về OFF, PLC quên mất lựa chọn.";
    fill(root.querySelector("#c-build"), "c-build", {
      q: "Chọn điều kiện và lệnh cho từng bit. Hai rung phải khớp Step 21 và Step 25 của MAIN.",
      slots: ["Rung A · điều kiện", "A · Y001", "A · M9", "A · M10", "Rung B · điều kiện", "B · Y001", "B · M9", "B · M10"],
      pool: ["M2", "M8", "SET", "RST", "OUT"], reuse: 1, ok: ["M2", "SET", "SET", "RST", "M8", "RST", "RST", "SET"],
      why: [{M8: "Rung chiều thuận do yêu cầu M2 kích hoạt."}, {RST: "Chiều thuận cần Y001 = ON: dùng SET.", OUT: OUTW}, {RST: "M9 ghi nhận “đã chọn thuận” nên phải bật: SET.", OUT: OUTW}, {SET: "Chọn thuận thì xóa cờ nghịch M10: RST.", OUT: OUTW},
        {M2: "Rung chiều nghịch do yêu cầu M8 kích hoạt."}, {SET: "Chiều nghịch cần Y001 = OFF: dùng RST.", OUT: OUTW}, {SET: "Chọn nghịch thì xóa cờ thuận M9: RST.", OUT: OUTW}, {RST: "M10 ghi nhận “đã chọn nghịch” nên phải bật: SET.", OUT: OUTW}],
      win: "Khớp MAIN. Step 21: M2 → SET Y001, SET M9, RST M10. Step 25: M8 → RST Y001, SET M10, RST M9."});
    hints(root.querySelector("#c-hint"), "c-build", ["Rung thuận cần Y001 ở trạng thái nào? Rung nghịch thì sao?", "Hai rung đối xứng: bit nào rung thuận SET thì rung nghịch RST, và ngược lại. Không dùng OUT vì phải giữ trạng thái sau khi nhả nút.", "A: M2 · SET · SET · RST. B: M8 · RST · RST · SET."],
      "Em đang ghép hai rung chọn chiều (Step 21 và 25). Giải thích giúp em vì sao dùng SET/RST chứ không dùng OUT, và M9/M10 dùng để làm gì?");
  }
};

/* ================================================================== MODULE 3 */
const M_P02 = {
  id: "P02", title: "Điều khiển tốc độ", req: ["s-pred", "s-step", "s-b1", "s-b2", "s-b3", "s-calc", "s-bug"],
  html: () => `
<p class="lead">Test 1 yêu cầu 10 RPM. HMI ghi số 10 vào D146. Nhưng Servo Driver không hiểu “vòng mỗi phút”; nó chỉ nhận <b>xung</b>. Mỗi giây PLC phải phát bao nhiêu xung?</p>
${sec("Hiểu", "Xung, tần số và tốc độ", `
<ul class="tight"><li><b>Xung</b>: một lần tín hiệu Y000 bật lên rồi tắt xuống. Mỗi xung bảo Driver quay thêm một bước rất nhỏ.</li>
<li>Theo hệ số của chương trình mẫu, <b>5000 xung lệnh = 1 vòng</b>. Đây là hệ số lệnh, không phải độ phân giải vật lý của encoder.</li>
<li><b>RPM</b> (Revolutions Per Minute): số vòng mỗi phút. <b>Hz</b>: số xung mỗi giây. Xung càng dày (Hz càng lớn) thì động cơ quay càng nhanh.</li></ul>`)}
${sec("Bước 1 · Dự đoán", "", `<div id="s-pred" class="ex"></div>`)}
${sec("Bước 2 · Kéo RPM và quan sát", "", `
<label for="rpm" class="big">Tốc độ đặt D146 = <b class="mono" id="rpmv">10</b> RPM</label>
<input type="range" id="rpm" min="1" max="30" value="10">
<div class="calc"><div><small>D146 · đặt</small><b id="c1"></b><i>vòng/phút</i></div><div><small>× 5000 → D150</small><b id="c2"></b><i>xung/phút</i></div><div><small>÷ 60 → D128</small><b id="c3"></b><i id="c3r"></i></div><div><small>D100 → DPLSY</small><b id="c4"></b><i>xung/giây (Hz)</i></div></div>
<div class="wavebox"><svg class="wave" viewBox="0 0 600 70" preserveAspectRatio="none" aria-label="Dạng xung Y000 trong 24 ms"><path id="wv"/></svg><svg class="disk sm" id="sdisk" viewBox="0 0 180 180"></svg></div>
<div class="divbox" id="divbox"></div>`)}
${sec("Bước 3 · Các lệnh dùng trong khối tốc độ", "", `
<div class="cards3"><div><b class="mono">MUL</b> = Multiply. Nhân hai số 16 bit, kết quả 32 bit chiếm 2 word (D150 và D151).</div>
<div><b class="mono">DIV / DDIV</b> = Divide. DIV chia số 16 bit; chữ <b>D</b> đứng trước nghĩa là double-word 32 bit. 50.000 vượt giới hạn số nguyên có dấu 16 bit (32.767) nên phải dùng DDIV.</div>
<div><b class="mono">MOV / DMOV</b> = Move, tức sao chép. MOV chép 1 word, DMOV chép 2 word. D100 là double-word nên dùng DMOV.</div></div>
<div id="slad"></div>`)}
${sec("Bước 4 · Chạy từng bước: đổi D146 từ 5 lên 10", "Luồng dữ liệu khác thứ tự quét", `
<div id="s-q2" class="ex"></div>
<div class="inl" id="inl"></div><div class="regs" id="regs"></div>
<p id="evt" class="evt" aria-live="polite"></p>
<div class="row"><button type="button" class="btn" id="sPrev">← Lùi</button><button type="button" class="btn pri" id="sNext">Bước tiếp →</button><span class="note" id="sPos"></span> ${doneTag("s-step")}</div>`)}
${sec("Bước 5 · Tự ghép ba lệnh của khối tốc độ", "", `<div id="s-b1" class="ex"></div><div id="s-b2" class="ex"></div><div id="s-b3" class="ex"></div><div id="s-hint"></div>`)}
${sec("Bước 6 · Tính với tốc độ khác hai Test", "", `<div id="s-calc" class="ex"></div>`)}
${sec("Bước 7 · Tìm lỗi", "", `<div id="s-bug" class="ex"></div>`)}`,
  bind(root) {
    predict(root.querySelector("#s-pred"), "s-pred", "10 vòng/phút, mỗi vòng 5000 xung. Mỗi giây cần khoảng bao nhiêu xung?", [
      {t: "10", fb: "10 là số vòng mỗi phút, chưa phải xung và chưa đổi sang giây."},
      {t: "50.000", fb: "Gần đúng: 10 × 5000 = 50.000 là số xung mỗi phút. Một phút có 60 giây…"},
      {t: "Khoảng 833", ok: 1, fb: "Đúng: 50.000 ÷ 60 ≈ 833. Kéo thanh trượt để thấy PLC tính đúng các bước này."},
      {t: "600", fb: "600 là 10 × 60. Hãy đi theo đơn vị: vòng/phút → xung/phút → xung/giây."}]);
    const rpm = root.querySelector("#rpm"); let ang = 0, lt = 0;
    const upd = () => { const R = +rpm.value, ppm = R * 5000, hz = Math.floor(ppm / 60), rem = ppm % 60;
      root.querySelector("#rpmv").textContent = R; root.querySelector("#c1").textContent = R; root.querySelector("#c2").textContent = fmt(ppm);
      root.querySelector("#c3").textContent = fmt(hz); root.querySelector("#c3r").textContent = `dư ${rem} → D130`; root.querySelector("#c4").textContent = fmt(hz);
      const n = hz * 0.024, per = 600 / Math.max(n, .5); let d = "M0 60"; for (let x = 0; x < 600; x += per) { const h = Math.min(x + per / 2, 600); d += `L${x.toFixed(1)} 60L${x.toFixed(1)} 12L${h.toFixed(1)} 12L${h.toFixed(1)} 60`; }
      root.querySelector("#wv").setAttribute("d", d + "L600 60");
      root.querySelector("#divbox").innerHTML = `<b>Chia nguyên:</b> ${fmt(ppm)} ÷ 60 = <b>${fmt(hz)}</b> dư <b>${rem}</b>. Kiểm tra: ${fmt(hz)} × 60 + ${rem} = ${fmt(hz * 60 + rem)}. Phép chia chính xác cho ${fmt2(ppm / 60)}, nhưng PLC chỉ giữ phần nguyên; phần lẻ nằm trong số dư. Khung bên trái là 24 ms tín hiệu Y000; đĩa bên phải quay đúng ${R} vòng/phút. Với 5000 xung, thời gian phát ≈ ${fmt2(5000 / hz)} s.`; };
    rpm.oninput = upd; upd();
    const spin = (t) => { const dt = lt ? Math.min(.1, (t - lt) / 1000) : 0; lt = t; ang += (+rpm.value) * 6 * dt;
      disk(root.querySelector("#sdisk"), ang % 360, `${rpm.value} RPM`); loops.add(requestAnimationFrame(spin)); };
    loops.add(requestAnimationFrame(spin));
    ladder(root.querySelector("#slad"), [R29([{s: 30, t: ["DMOV", "D128", "D100"]}, {s: "39–149", t: ["…"], dim: 1}, ...M8K.speed])], {M8000: 1},
      "Trích rung M8000 (Step 29). Thứ tự trong MAIN: Step 30 đứng trước Step 151 và 158.");
    // Stepper
    const REG = [["D146", "RPM đặt", 16], ["D150", "D150–D151", 32], ["D128", "D128–D129 · thương", 32], ["D130", "D130–D131", 32], ["D100", "D100–D101 → DPLSY", 32]];
    const EV = [
      {t: "Trạng thái ổn định với D146 = 5. Mỗi vòng quét cho cùng kết quả. D130 lúc này mang giá trị do Step 158 ghi ở cuối vòng trước (dư 40).", ch: {D146: 5, D150: 25000, D128: 416, D130: 40, D100: 416}, hl: []},
      {t: "HMI ghi D146 = 10 giữa hai vòng quét. Chưa lệnh nào trong MAIN chạy lại.", ch: {D146: 10}, hl: ["D146"]},
      {t: "Vòng quét k · Step 30 · DMOV D128 D100: chép D128 sang D100. D128 vẫn là kết quả cũ (416).", ch: {}, hl: ["D100"], l: 30},
      {t: "Vòng quét k · Step 83 · DMUL D120 K72 D130 (khối encoder): ghi đè D130–D133 bằng một giá trị phụ thuộc số đếm encoder. Số dư cũ mất.", ch: {D130: "enc"}, hl: ["D130"], l: 83},
      {t: "Vòng quét k · Step 151 · MUL D146 K5000 D150: 10 × 5000 = 50.000.", ch: {D150: 50000}, hl: ["D150"], l: 151},
      {t: "Vòng quét k · Step 158 · DDIV D150 K60 D128: 50.000 ÷ 60 = 833 dư 20. Thương vào D128, số dư ghi lại vào D130.", ch: {D128: 833, D130: 20}, hl: ["D128", "D130"], l: 158},
      {t: "Vòng quét k+1 · Step 30: lúc này D100 mới nhận 833, chậm đúng một vòng quét so với D128.", ch: {D100: 833}, hl: ["D100"], l: 30},
      {t: "Kết luận: D100 được cập nhật ở vòng quét k+1. Việc DPLSY đang phát xung có áp dụng ngay tần số mới hay không là hành vi riêng của lệnh (xem manual FX3U). Trong thực hành, hãy đặt RPM trước khi nhấn Start. Và vì Step 83 ghi đè D130 mỗi vòng, không dùng D130 làm “số dư tốc độ”.", ch: {}, hl: [], l: 0}];
    let si = 0, ok2 = !!P.done["s-step"];
    const stAt = (i) => EV.slice(0, i + 1).reduce((a, e) => Object.assign(a, e.ch), {});
    const words = (v) => `cao ${((v >>> 16) & 0xffff).toString(16).toUpperCase().padStart(4, "0")} · thấp ${(v & 0xffff).toString(16).toUpperCase().padStart(4, "0")}`;
    const stp = () => { const st = stAt(si), e = EV[si];
      root.querySelector("#regs").innerHTML = REG.map(([k, l, b]) => { const v = st[k], enc = v === "enc";
        return `<div class="reg${e.hl.includes(k) ? " hl" : ""}"><small>${k}</small><b>${enc ? "(encoder)" : fmt(v)}</b><small>${l}</small><small class="mono">${b === 32 && !enc ? words(v) : b === 16 ? "1 word" : "phụ thuộc C251"}</small></div>`; }).join("");
      root.querySelector("#inl").innerHTML = [[30, "DMOV D128 D100"], [83, "DMUL D120 K72 D130   (khối encoder)"], [151, "MUL  D146 K5000 D150"], [158, "DDIV D150 K60 D128"]].map(([s, t]) => `<div class="${e.l === s ? "hl" : ""}">Step ${String(s).padStart(3, " ")}  ${t}</div>`).join("");
      root.querySelector("#evt").textContent = e.t; root.querySelector("#sPos").textContent = `${si + 1}/${EV.length}`;
      root.querySelector("#sPrev").disabled = si === 0; root.querySelector("#sNext").disabled = si === EV.length - 1 || (si === 1 && !ok2);
      if (si === 1 && !ok2) root.querySelector("#sPos").textContent += " · trả lời câu dự đoán ở trên để đi tiếp";
      if (si === EV.length - 1) { mark("s-step"); showDone(root, "s-step"); } };
    root.querySelector("#sPrev").onclick = () => { si = Math.max(0, si - 1); stp(); };
    root.querySelector("#sNext").onclick = () => { si = Math.min(EV.length - 1, si + 1); stp(); };
    predict(root.querySelector("#s-q2"), "s-q2", "D146 vừa đổi thành 10. Ngay sau Step 30 của vòng quét k, D100 bằng bao nhiêu?", [
      {t: "833", fb: "Chưa đúng. Step 30 chạy trước MUL (151) và DDIV (158), nên D128 vẫn giữ kết quả cũ."},
      {t: "416", ok: 1, fb: "Đúng. Luồng dữ liệu D146 → D150 → D128 → D100 khác thứ tự thực thi. Bấm “Bước tiếp” để kiểm chứng."},
      {t: "0", fb: "Chưa đúng. DMOV chỉ chép chứ không xóa; D128 đang giữ 416 từ các vòng trước."}], () => { ok2 = true; stp(); });
    stp();
    fill(root.querySelector("#s-b1"), "s-b1", {q: "Step 151: đổi RPM thành xung/phút.", slots: ["lệnh", "nguồn", "hằng số", "đích"], pool: ["MUL", "DMUL", "D146", "D100", "K5000", "K60", "D150", "D128"], ok: ["MUL", "D146", "K5000", "D150"],
      why: {DMUL: "D146 và K5000 đều là số 16 bit; MAIN dùng MUL (kết quả đã là 32 bit).", D100: "D100 là đầu vào của DPLSY, không phải RPM.", K60: "Bước này đổi vòng → xung, nên nhân với số xung mỗi vòng.", D128: "D128 là nơi chứa thương ở bước chia sau."}, win: "MUL D146 K5000 D150: kết quả 32 bit nằm ở D150–D151."});
    fill(root.querySelector("#s-b2"), "s-b2", {q: "Step 158: đổi xung/phút thành xung/giây.", slots: ["lệnh", "số bị chia", "số chia", "đích"], pool: ["DIV", "DDIV", "D146", "D150", "K60", "K360", "D128", "D100"], ok: ["DDIV", "D150", "K60", "D128"],
      why: {DIV: "DIV chỉ chia số 16 bit (tối đa 32.767), mà 10 RPM đã cho 50.000 xung/phút. Cần DDIV.", D146: "D146 là RPM, chưa nhân 5000.", K360: "360 là số độ một vòng, dùng ở khối góc.", D100: "MAIN không ghi D100 ở bước này; D100 được chép ở Step 30."}, win: "DDIV D150 K60 D128: thương (Hz) vào D128–D129, số dư vào D130–D131."});
    fill(root.querySelector("#s-b3"), "s-b3", {q: "Step 30: đưa tần số tới toán hạng của DPLSY.", slots: ["lệnh", "nguồn", "đích"], pool: ["MOV", "DMOV", "D128", "D150", "D100", "D110"], ok: ["DMOV", "D128", "D100"],
      why: {MOV: "MOV chỉ chép 1 word; D128–D129 là double-word nên dùng DMOV.", D150: "D150 là xung/phút, chưa chia 60.", D110: "D110 là tổng số xung, không phải tần số."}, win: "DMOV D128 D100: tần số (Hz) tới toán hạng thứ nhất của DPLSY."});
    hints(root.querySelector("#s-hint"), "s-b2", ["Mỗi lệnh đổi đơn vị gì sang gì? Dữ liệu vào nằm ở ô nào sau bước trước?", "RPM × 5000 = xung/phút (MUL). Xung/phút ÷ 60 = Hz, số bị chia tới 50.000 nên cần lệnh 32 bit. Cuối cùng chép 32 bit sang D100.", "MUL D146 K5000 D150 · DDIV D150 K60 D128 · DMOV D128 D100"],
      "Em đang ghép ba lệnh MUL, DDIV, DMOV của khối tốc độ. Giải thích giúp em vì sao cần DDIV và DMOV chứ không phải DIV và MOV.");
    numq(root.querySelector("#s-calc"), "s-calc", {q: "Tính các giá trị mà PLC sẽ có với 6 RPM và 7 RPM.",
      f: [{l: "6 RPM · D150", a: 30000}, {l: "6 RPM · D128 (Hz)", a: 500}, {l: "7 RPM · D150", a: 35000}, {l: "7 RPM · D128 (Hz)", a: 583, why: (v) => v === 584 ? "PLC chia nguyên, không làm tròn: 35.000 ÷ 60 = 583 dư 20." : "35.000 ÷ 60 lấy phần nguyên."}, {l: "7 RPM · số dư", a: 20}],
      win: "6 RPM: 30.000 → 500 Hz, chia hết. 7 RPM: 35.000 → 583 Hz dư 20 (không làm tròn lên 584)."});
    predict(root.querySelector("#s-bug"), "s-bug", "Bạn Nam muốn rút gọn, viết thẳng DPLSY D146 D110 Y000 với D146 = 10. Điều gì xảy ra?", [
      {t: "Động cơ quay 10 RPM như ý", fb: "Chưa đúng. DPLSY hiểu toán hạng đầu là tần số Hz (32 bit), không phải RPM."},
      {t: "Tần số sai: DPLSY đọc cả cặp D146–D147 làm Hz", ok: 1, fb: "Đúng. DPLSY đọc double-word D147:D146. Nếu D147 = 0 thì tần số chỉ là 10 Hz (≈ 0,12 RPM); nếu D147 khác 0 thì tần số là D147 × 65.536 + 10, có thể rất lớn. D147 không thuộc về tốc độ, nên phải đổi đơn vị và dùng thanh ghi 32 bit riêng."},
      {t: "PLC báo lỗi cú pháp", fb: "Chưa đúng. Cú pháp hợp lệ; lỗi nằm ở ý nghĩa và đơn vị, nên không có cảnh báo nào."}]);
  }
};

/* ================================================================== MODULE 4 */
const M_P03 = {
  id: "P03", title: "Điều khiển số vòng và góc quay", req: ["a-pred", "a-b1", "a-b2", "a-b3", "a-b4", "a-calc", "a-bug"],
  html: () => `
<p class="lead">DPLSY không hiểu “1 vòng” hay “180°”; nó chỉ nhận <b>tổng số xung</b> ở D110. Làm sao đổi số vòng và số độ ra số xung?</p>
${sec("Hiểu", "1 vòng = 360° = 5000 xung lệnh", `
<div class="ratio"><div><b>1 vòng</b><span>5000 xung</span></div><div><b>180°</b><span>2500 xung</span></div><div><b>90°</b><span>1250 xung</span></div><div><b>1°</b><span>≈ 13,9 xung</span></div></div>
<p class="note">Số xung = số vòng × 5000 = góc × 5000 ÷ 360. Hệ số 5000 là của chương trình mẫu.</p>`)}
${sec("Dự đoán", "", `<div id="a-pred" class="ex"></div>`)}
${sec("Chạy", "Đặt giá trị, nhấn chọn chế độ và xem thanh ghi", `
<div class="grid2"><div>
<label class="big">D112 (số vòng) = <b class="mono" id="v112">1</b></label><input type="range" id="r112" min="1" max="5" value="1">
<label class="big">D114 (góc) = <b class="mono" id="v114">180</b>°</label><input type="range" id="r114" min="0" max="720" step="15" value="180">
<div class="row"><button type="button" class="btn pri" id="pm4">Nhấn M4 (chế độ số vòng)</button><button type="button" class="btn pri" id="pm5">Nhấn M5 (chế độ góc)</button></div>
<div class="lamps" id="alamps"></div></div>
<svg class="disk" id="adisk" viewBox="0 0 180 180"></svg></div>
<div class="regs" id="aregs"></div>
<p class="explain" id="ax"></p>
<div id="alad"></div>
<p class="note">Bảng trên là giá trị <b>sau khi ổn định</b>. Trong một vòng quét, Step 39 (DMOV D104 D110) đứng trước Step 111 và 143, nên D110 nhận số xung mới ở vòng quét kế tiếp, giống D100 ở bài Tốc độ.</p>`)}
${sec("Hiểu", "Vì sao hai chế độ cùng ghi vào D104?", `
<p>DPLSY chỉ có một ô tổng số xung (D110). Hai chế độ chỉ khác <b>cách tính</b> số xung, nên cả hai ghi kết quả vào cùng D104, rồi Step 39 chép sang D110. Chế độ nào được nhấn sau cùng thì ghi đè. M6/M7 chỉ ghi nhận chế độ, không phải điều kiện của rung DPLSY.</p>
<p>Lưu ý: MUL D114 và DDIV ở Step 121, 128 chạy mọi vòng quét (nhánh M8000), nên D160 luôn được tính lại; chỉ khi M5 bật, Step 143 mới chép D160 vào D104.</p>
<details><summary><b>MOV hay DMOV ở Step 143?</b></summary><p>MAIN dùng <span class="mono">MOV D160 D104</span>: chỉ chép 16 bit thấp, D105 không được ghi. Trong miền bài thực hành (vài trăm độ, kết quả dưới 32.767 xung) giá trị vẫn đúng. Nếu mở rộng sang góc lớn hơn, hoặc D105 còn giá trị cũ từ chế độ số vòng, cần lưu ý. Bài học giữ nguyên MAIN, không tự sửa thành DMOV.</p></details>`)}
${sec("Tự làm", "Ghép khối số vòng và khối góc", `<div id="a-b1" class="ex"></div><div id="a-b2" class="ex"></div><div id="a-b3" class="ex"></div><div id="a-b4" class="ex"></div><div id="a-hint"></div>`)}
${sec("Tính", "", `<div id="a-calc" class="ex"></div>`)}
${sec("Tìm lỗi", "", `<div id="a-bug" class="ex"></div>`)}`,
  bind(root) {
    const s = {M8000: 1, M4: 0, M5: 0, M6: 0, M7: 0, D104: 0};
    const draw = () => {
      const d112 = +root.querySelector("#r112").value, d114 = +root.querySelector("#r114").value;
      root.querySelector("#v112").textContent = d112; root.querySelector("#v114").textContent = d114;
      const d154 = d114 * 5000, d160 = Math.floor(d154 / 360);
      const R = [["D112", d112, "vòng đặt"], ["D114", d114, "góc đặt"], ["D154", d154, "góc × 5000"], ["D160", d160, `÷ 360 · dư ${d154 % 360}`], ["D104", s.D104, "xung trung gian"], ["D110", s.D104, "→ DPLSY"]];
      root.querySelector("#aregs").innerHTML = R.map(([k, v, l]) => `<div class="reg${k === "D104" || k === "D110" ? " hl" : ""}"><small>${k}</small><b>${fmt(v)}</b><small>${l}</small></div>`).join("");
      root.querySelector("#alamps").innerHTML = lamps(["M4", "M5", "M6", "M7"], s);
      disk(root.querySelector("#adisk"), s.D104 / 5000 * 360, `${fmt2(s.D104 / 5000 * 360)}°`);
      ladder(root.querySelector("#alad"), [R29([M8K.copy[1], ...M8K.pulse])], s, "Trích rung M8000 (Step 29), khối số vòng và góc.");
      return {d112, d160};
    };
    const press = (k) => { s[k] = 1; const {d112, d160} = draw();
      if (k === "M4") { s.D104 = d112 * 5000; s.M6 = 1; s.M7 = 0; root.querySelector("#ax").textContent = `M4: MUL D112 K5000 D104 → ${fmt(s.D104)} xung; SET M6, RST M7. Sau khi nhả M4, D104 vẫn giữ giá trị vì thanh ghi chỉ đổi khi bị ghi đè.`; }
      else { s.D104 = d160; s.M7 = 1; s.M6 = 0; root.querySelector("#ax").textContent = `M5: MOV D160 D104 → ${fmt(s.D104)} xung; SET M7, RST M6.`; }
      draw(); later(() => { s[k] = 0; draw(); }, 600); };
    root.querySelector("#pm4").onclick = () => press("M4"); root.querySelector("#pm5").onclick = () => press("M5");
    root.querySelector("#r112").oninput = draw; root.querySelector("#r114").oninput = draw;
    root.querySelector("#ax").textContent = "Kéo giá trị rồi nhấn M4 hoặc M5. Đổi D112/D114 mà chưa nhấn lại thì D104 không đổi.";
    draw();
    predict(root.querySelector("#a-pred"), "a-pred", "Pha A của Test 2 cần quay 180°. D110 phải bằng bao nhiêu?", [
      {t: "180", fb: "180 là số độ. DPLSY chỉ đếm xung."}, {t: "2.500", ok: 1, fb: "Đúng: 180 × 5000 ÷ 360 = 2500. Đặt D114 = 180 rồi nhấn M5 để kiểm chứng."},
      {t: "900.000", fb: "Đây mới là bước nhân (D154). Còn phải chia cho 360."}, {t: "15.000", fb: "Bạn đã chia cho 60: đó là đổi phút ra giây ở bài Tốc độ. Ở đây chia cho 360 độ."}]);
    fill(root.querySelector("#a-b1"), "a-b1", {q: "Khối số vòng (Step 111, điều kiện M4).", slots: ["lệnh", "nguồn", "hằng số", "đích"], pool: ["MUL", "DDIV", "D112", "D114", "K5000", "K360", "D104", "D110"], ok: ["MUL", "D112", "K5000", "D104"],
      why: {DDIV: "Số vòng chỉ cần nhân với 5000.", D114: "D114 là góc; khối này dùng số vòng D112.", K360: "Không cần chia 360 khi đã có số vòng.", D110: "MAIN ghi vào D104 rồi Step 39 mới chép sang D110."}, win: "MUL D112 K5000 D104."});
    fill(root.querySelector("#a-b2"), "a-b2", {q: "Khối góc, bước nhân (Step 121).", slots: ["lệnh", "nguồn", "hằng số", "đích"], pool: ["MUL", "DMUL", "D114", "D112", "K5000", "K360", "D154", "D104"], ok: ["MUL", "D114", "K5000", "D154"],
      why: {DMUL: "D114 và K5000 là số 16 bit: MUL đủ, kết quả 32 bit.", D112: "Khối góc dùng D114.", K360: "Nhân với 5000 trước, chia 360 sau.", D104: "Kết quả nhân để ở D154, chưa phải số xung."}, win: "MUL D114 K5000 D154."});
    fill(root.querySelector("#a-b3"), "a-b3", {q: "Khối góc, bước chia (Step 128).", slots: ["lệnh", "số bị chia", "số chia", "đích"], pool: ["DIV", "DDIV", "D154", "D114", "K360", "K60", "D160", "D104"], ok: ["DDIV", "D154", "K360", "D160"],
      why: {DIV: "D154 có thể tới 900.000 (180°): cần chia 32 bit DDIV.", D114: "Phải chia kết quả đã nhân D154.", K60: "60 là giây/phút của khối tốc độ; ở đây chia cho 360 độ.", D104: "MAIN để thương ở D160 rồi mới chép sang D104 khi có M5."}, win: "DDIV D154 K360 D160."});
    fill(root.querySelector("#a-b4"), "a-b4", {q: "Khối góc, bước chép khi chọn M5 (Step 143), đúng như MAIN gốc.", slots: ["lệnh", "nguồn", "đích"], pool: ["MOV", "DMOV", "D160", "D154", "D104", "D110"], ok: ["MOV", "D160", "D104"],
      why: {DMOV: "Về kỹ thuật DMOV an toàn hơn, nhưng MAIN gốc dùng MOV. Bài học giữ nguyên chương trình MASTER.", D154: "D154 là kết quả nhân, chưa chia 360.", D110: "MAIN ghi D104; Step 39 chép sang D110."}, win: "MOV D160 D104, đúng MAIN gốc."});
    hints(root.querySelector("#a-hint"), "a-b3", ["Khối số vòng chỉ có một phép tính. Khối góc có mấy phép tính, theo thứ tự nào?", "Góc: nhân 5000 (MUL → D154), chia 360 (DDIV → D160), rồi chép sang D104 khi có M5. Số vòng: nhân 5000 thẳng vào D104.", "MUL D112 K5000 D104 · MUL D114 K5000 D154 · DDIV D154 K360 D160 · MOV D160 D104"],
      "Em đang ghép khối số vòng và khối góc. Vì sao cả hai chế độ cùng đưa kết quả về D104, và M6/M7 có vai trò gì?");
    numq(root.querySelector("#a-calc"), "a-calc", {q: "Tính giá trị PLC sẽ có.", f: [{l: "D114 = 90 · D154", a: 450000}, {l: "D114 = 90 · D160", a: 1250}, {l: "D112 = 2 · D104", a: 10000}, {l: "D114 = 45 · D160", a: 625}],
      win: "90° → 450.000 → 1250 xung; 2 vòng → 10.000 xung; 45° → 625 xung."});
    predict(root.querySelector("#a-bug"), "a-bug", "Một bạn gõ nhầm DDIV D154 K60 D160 và đặt D114 = 90°, chọn M5. Động cơ quay bao nhiêu?", [
      {t: "90°", fb: "Chưa đúng. Hằng sai thì số xung sai: 90 × 5000 ÷ 60 = 7500 xung."},
      {t: "540° (1,5 vòng)", ok: 1, fb: "Đúng: 7500 ÷ 5000 = 1,5 vòng = 540°. K60 thuộc khối tốc độ; khối góc cần K360."},
      {t: "PLC báo lỗi", fb: "Chưa đúng. Không có lỗi cú pháp, chỉ có lỗi ý nghĩa."}]);
  }
};

/* ================================================================== MODULE 5 */
const M_P04 = {
  id: "P04", title: "Điều khiển chạy và dừng", req: ["r-pred", "r-logic", "r-dplsy", "r-run"],
  html: () => `
<p class="lead">D100 (nhanh bao nhiêu) và D110 (bao nhiêu xung) đã sẵn sàng. Nút Start chỉ là một cú nhấn ngắn. Làm sao động cơ chạy đủ số xung rồi tự dừng?</p>
${sec("Hiểu", "Lệnh DPLSY D100 D110 Y000", `
<div class="cards3"><div><b class="mono">DPLSY</b> PLSY = Pulse Y output: phát chuỗi xung ra cổng Y. Chữ D: các toán hạng là 32 bit.</div><div><b class="mono">D100</b> tần số (Hz): xung dày hay thưa, tức <b>nhanh hay chậm</b>.</div><div><b class="mono">D110</b> tổng số xung: <b>quay bao xa</b>. <b class="mono">Y000</b>: cổng ra.</div></div>
<p>Tốc độ và quãng đường là hai thông số độc lập: đổi D100 không làm đổi số xung, chỉ đổi thời gian. Thời gian lý tưởng = D110 ÷ D100.</p><div id="rlad0"></div>`)}
${sec("Dự đoán", "", `<div id="r-pred" class="ex"></div>`)}
${sec("Tự làm", "Ghép điều kiện chạy và lệnh phát xung", `<div id="r-logic" class="ex"></div><div id="r-dplsy" class="ex"></div><div id="r-hint"></div>`)}
${sec("Chạy", "Mô phỏng sư phạm rung Step 0", `
<div class="row"><label class="sel">D100 <select id="rf"><option value="833">833 Hz (10 RPM)</option><option value="416">416 Hz (5 RPM)</option><option value="500">500 Hz (6 RPM)</option></select></label>
<label class="sel">D110 <select id="rn"><option value="5000">5000 xung (1 vòng)</option><option value="2500">2500 xung (180°)</option><option value="1250">1250 xung (90°)</option></select></label></div>
<div class="row"><button type="button" class="btn pri" id="rgo">Nhấn rồi nhả Start (M1)</button><button type="button" class="btn" id="rst">Dừng (M17 → SET M8029)</button><label class="chkl"><input type="checkbox" id="rnohold"> Thử bỏ tiếp điểm duy trì M11</label></div>
<div class="grid2"><div><div class="calc c2"><div><small>Xung đã phát</small><b id="rc">0</b></div><div><small>Thời gian</small><b id="rt">0,0 s</b></div><div><small>Tốc độ tương đương</small><b id="rv">—</b></div><div><small>Thời gian dự kiến</small><b id="re">—</b></div></div><div class="lamps" id="rlamps"></div></div><svg class="disk" id="rdisk" viewBox="0 0 180 180"></svg></div>
<p class="fb" id="rmsg" aria-live="polite"></p>
<div id="rlad"></div>
<div class="warn"><b>Đây là mô phỏng sư phạm, không phải hành vi PLC thật.</b> Mô phỏng tự xóa M8029 khi bạn nhấn Start lần sau để chạy lại; trên PLC, cờ M8029 hoạt động theo manual FX3U. Thông số bị khóa khi đang chạy.</div>
<div class="warn">Trên PLC thật: <b>không đặt D110 = 0</b>, vì PLSY/DPLSY có thể phát xung liên tục. Logic M17 → SET M8029 chỉ là dừng trong chương trình, <b>không phải dừng khẩn cấp đạt chuẩn an toàn</b>.</div>`)}`,
  bind(root) {
    ladder(root.querySelector("#rlad0"), [R0], {});
    predict(root.querySelector("#r-pred"), "r-pred", "Nhấn Start (M1) rồi nhả ngay. Động cơ sẽ…", [
      {t: "Dừng ngay khi nhả", fb: "Chỉ đúng nếu rung không có nhánh M11. Bật ô “Thử bỏ tiếp điểm duy trì M11” ở phần Chạy để thấy."},
      {t: "Chạy tiếp tới khi phát đủ D110 xung", ok: 1, fb: "Đúng. OUT M11 bật cùng lúc với DPLSY; tiếp điểm M11 song song với M1 giữ rung thông. Khi M8029 lên ON, tiếp điểm thường đóng mở ra và rung ngắt."},
      {t: "Chạy mãi không dừng", fb: "Chưa đúng. DPLSY có tổng số xung D110; phát đủ thì cờ M8029 ngắt rung (với D110 khác 0)."}]);
    fill(root.querySelector("#r-logic"), "r-logic", {q: "Điều kiện rung Step 0: (… HOẶC …) VÀ KHÔNG …", slots: ["nhánh trên", "nhánh song song", "nối tiếp"],
      pool: ["┤ ├ M1", "┤ ├ M11", "┤/├ M8029", "┤ ├ M8029", "┤/├ M1"],
      ok: ["┤ ├ M1", "┤ ├ M11", "┤/├ M8029"],
      accept: (v) => { const top = new Set([v[0], v[1]]); const good = top.has("┤ ├ M1") && top.has("┤ ├ M11"); return [good && v[0] !== v[1], good && v[0] !== v[1], v[2] === "┤/├ M8029"]; },
      why: {"┤ ├ M8029": "M8029 phải dùng tiếp điểm thường đóng: rung ngắt khi cờ hoàn thành bật.", "┤/├ M1": "M1 là yêu cầu chạy: thường mở, nhấn thì thông.", "┤/├ M8029": "M8029 nằm nối tiếp sau cụm M1/M11, không nằm trong nhánh song song."},
      win: "(M1 HOẶC M11) VÀ KHÔNG M8029, khớp Step 0."});
    fill(root.querySelector("#r-dplsy"), "r-dplsy", {q: "Lệnh phát xung ở Step 0.", slots: ["lệnh", "tần số", "số xung", "cổng ra"], pool: ["PLSY", "DPLSY", "D100", "D110", "D146", "D104", "Y000", "Y001"], ok: ["DPLSY", "D100", "D110", "Y000"],
      why: {PLSY: "D100 và D110 là double-word: cần bản 32 bit DPLSY.", D146: "D146 là RPM, chưa đổi ra Hz.", D104: "D104 là ô trung gian; DPLSY đọc D110.", Y001: "Y001 chọn chiều; xung ra ở Y000."}, win: "DPLSY D100 D110 Y000."});
    hints(root.querySelector("#r-hint"), "r-dplsy", ["Lệnh phát xung cần biết ba điều gì? Tốc độ, quãng đường, và cổng nào?", "Tần số ở D100, tổng số xung ở D110, xung ra Y000. Toán hạng 32 bit nên tên lệnh có chữ D.", "Điều kiện: M1, M11 song song, nối tiếp M8029 thường đóng. Lệnh: DPLSY D100 D110 Y000."],
      "Em đang ghép rung Step 0. Giải thích giúp em vai trò của M11 và M8029 trong việc chạy và tự dừng.");
    const s = {M1: 0, M11: 0, M8029: 0, M17: 0, M6: 1, M7: 0};
    let cnt = 0, el = 0, raf = 0, lt = 0;
    const nohold = () => root.querySelector("#rnohold").checked;
    const pw = () => (s.M1 || (s.M11 && !nohold())) && !s.M8029;
    const r0 = () => nohold() ? {s: 0, c: [{op: "M1"}, {op: "M8029", t: "nc"}], o: [{t: ["DPLSY", "D100", "D110", "Y000"]}, {t: ["OUT", "M11"]}]} : R0;
    const lock = (on) => ["#rf", "#rn", "#rnohold"].forEach((q) => { root.querySelector(q).disabled = on; });
    const draw = () => { ladder(root.querySelector("#rlad"), [r0(), R17, RX.r248], s, nohold() ? "Bản sửa thử (bỏ M11), không phải MAIN gốc." : ""); root.querySelector("#rlamps").innerHTML = lamps(["M1", "M11", "M8029", "M6", "M7"], s); };
    const stats = () => { const f = +root.querySelector("#rf").value, N = +root.querySelector("#rn").value;
      root.querySelector("#rv").textContent = fmt2(f * 60 / 5000) + " RPM"; root.querySelector("#re").textContent = fmt2(N / f) + " s";
      root.querySelector("#rc").textContent = fmt(Math.floor(cnt)); root.querySelector("#rt").textContent = el.toLocaleString("vi-VN", {minimumFractionDigits: 1, maximumFractionDigits: 1}) + " s";
      disk(root.querySelector("#rdisk"), cnt / 5000 * 360, `${fmt(Math.floor(cnt))} xung`); };
    const tick = (t) => { const dt = lt ? Math.min(.1, (t - lt) / 1000) : 0; lt = t;
      const f = +root.querySelector("#rf").value, N = +root.querySelector("#rn").value, b = JSON.stringify(s);
      if (pw()) { cnt = Math.min(N, cnt + f * dt); el += dt; if (cnt >= N) { s.M8029 = 1; s.M6 = 0; s.M7 = 0; root.querySelector("#rmsg").className = "fb good"; root.querySelector("#rmsg").textContent = `✓ Phát đủ ${fmt(N)} xung trong ≈ ${fmt2(el)} s. M8029 bật → rung ngắt, M11 tắt; cạnh lên M8029 ở Step 17 reset M6, M7 (phải chọn lại chế độ trước lần chạy sau).`; mark("r-run"); } }
      s.M11 = pw() ? 1 : 0; stats();
      if (JSON.stringify(s) !== b) draw();
      if (pw()) { raf = requestAnimationFrame(tick); loops.add(raf); } else { raf = 0; lt = 0; lock(false); if (cnt < N && cnt > 0 && !s.M8029) { root.querySelector("#rmsg").className = "fb bad"; root.querySelector("#rmsg").textContent = `Dừng ở ${fmt(Math.floor(cnt))}/${fmt(N)} xung: rung mất điều kiện vì không có nhánh duy trì M11.`; } } };
    root.querySelector("#rgo").onclick = () => {
      const N = +root.querySelector("#rn").value;
      if (s.M8029 || cnt >= N || (!raf && cnt > 0)) { s.M8029 = 0; cnt = 0; el = 0; s.M6 = 1; }
      root.querySelector("#rmsg").textContent = ""; s.M1 = 1; s.M11 = nohold() ? 0 : 1; lock(true); draw();
      if (!raf) { lt = 0; raf = requestAnimationFrame(tick); loops.add(raf); }
      later(() => { s.M1 = 0; draw(); }, 500);
    };
    root.querySelector("#rst").onclick = () => { s.M17 = 1; if (pw() || raf) { root.querySelector("#rmsg").className = "fb"; root.querySelector("#rmsg").textContent = "M17 → SET M8029: rung ngắt, động cơ dừng ở vị trí hiện tại."; } s.M8029 = 1; s.M11 = 0; draw(); later(() => { s.M17 = 0; draw(); }, 500); };
    root.querySelector("#rnohold").onchange = draw;
    ["#rf", "#rn"].forEach((q) => root.querySelector(q).onchange = () => { cnt = 0; el = 0; s.M8029 = 0; stats(); draw(); });
    draw(); stats();
  }
};

/* ================================================================== MODULE 6 */
const ATLAS = [
  [0, 17, "hoc", "Chạy", "Step 0–16 · Phát xung và tự duy trì (bài Chạy và dừng).", () => [R0]],
  [17, 21, "hoc", "", "Step 17–20 · Cạnh lên M8029 reset cờ chế độ M6, M7.", () => [R17]],
  [21, 29, "hoc", "Chiều", "Step 21–28 · Chọn chiều (bài Chiều quay).", () => [R21, R25]],
  [29, 61, "hoc", "Chép", "Step 29–60 · Nhánh M8000: chép D128 → D100 và D104 → D110; NOT M3 cho phép hai bộ đếm tốc độ cao C251, C253.", () => [R29(M8K.copy)]],
  [61, 111, "gt", "Encoder", "Step 61–110 · Đọc encoder: D124 số vòng nguyên, D126 số dư, D230 góc tích lũy = số đếm × 360 / 5000 (theo quy đổi của MAIN). Sinh viên chỉ cần hiểu chức năng.", () => [R29(M8K.enc)]],
  [111, 151, "hoc", "Xung", "Step 111–150 · Số vòng và góc → D104 (bài Số vòng và góc).", () => [R29(M8K.pulse)]],
  [151, 171, "hoc", "Tốc độ", "Step 151–170 · RPM → Hz (bài Tốc độ).", () => [R29(M8K.speed)]],
  [171, 197, "gt", "Mẫu", "Step 171–196 · Theo cạnh xuống M8012 (chu kỳ 100 ms), lấy mẫu C253 rồi reset. Không khẳng định D220 là RPM thực tế.", () => [RX.r171]],
  [197, 251, "gt", "Phụ trợ", "Step 197–250 · Reset bộ đếm (M12), xóa dữ liệu và dừng (M13), Y003 (chức năng vật lý chưa xác nhận), tăng/giảm RPM (M15/M16), dừng M17.", () => [RX.r197, RX.r216, RX.r228, RX.r230, RX.r239, RX.r248]],
  [251, 341, "giu", "RS485", "Step 251–340 · Mỗi giây đóng gói khung 9 byte: 'P', 'L', D146, K1M9, D124, 2 byte D126, CR, LF gửi qua RS485 tới Gateway và Unity. Giữ nguyên tuyệt đối.", () => [RX.r251, RX.r254, RX.r264, RX.r267, ...R501, {s: 340, c: [], o: [{t: ["END"]}]}]]
];
const M_P05 = {
  id: "P05", title: "Tổng hợp chương trình và GX Works2", req: ["g-synth", "g-order", "g-scan"],
  html: () => `
<p class="lead">Bạn đã hiểu bốn khối. Bài tổng hợp này ghép chúng lại, rồi xem toàn bộ MAIN 340 step trước khi mở GX Works2.</p>
${sec("Bài tổng hợp", "Quay thuận 180° ở 6 RPM", `
<div class="synth" id="g-synth"><div class="nq-grid">
<label>Chiều<select data-k="dir"><option value="">—</option><option>M2</option><option>M8</option></select></label>
<label>Chế độ<select data-k="mode"><option value="">—</option><option value="M4">M4 · số vòng</option><option value="M5">M5 · góc</option></select></label>
<label>D146<input data-k="d146" inputmode="numeric"></label><label>Giá trị đặt (D112 hoặc D114)<input data-k="val" inputmode="numeric"></label>
<label>D100 (Hz)<input data-k="d100" inputmode="numeric"></label><label>D110 (xung)<input data-k="d110" inputmode="numeric"></label>
<label>Lệnh phát xung<select data-k="ins"><option value="">—</option><option>DPLSY</option><option>PLSY</option><option>DMOV</option></select></label></div>
<div class="row"><button type="button" class="btn pri" id="gchk">Kiểm tra</button> ${doneTag("g-synth")}</div><p class="fb" id="gfb" aria-live="polite"></p>
<ol class="flowl" id="gflow" hidden><li>HMI ghi D146 = 6, nhấn M2 → Step 21: SET Y001 (thuận).</li><li>Step 151, 158: 6 × 5000 = 30.000 → ÷ 60 = 500 Hz vào D128; vòng sau Step 30 chép vào D100.</li><li>HMI ghi D114 = 180, nhấn M5 → Step 121, 128: 900.000 ÷ 360 = 2500 vào D160; Step 143 chép vào D104; vòng sau Step 39 chép vào D110.</li><li>Nhấn M1 → Step 0: DPLSY D100 D110 Y000 phát 2500 xung ở 500 Hz, ≈ 5 s; M11 giữ rung tới khi M8029 bật.</li></ol></div>`)}
${sec("Bản đồ MAIN", "Bấm từng đoạn để xem rung Ladder gốc", `
<div class="atlas" id="atlas"></div><div class="ax"><span>0</span><span>85</span><span>170</span><span>255</span><span>340</span></div>
<p class="note"><span class="tag t-hoc">Đã học kỹ</span> <span class="tag t-gt">Chỉ cần hiểu chức năng</span> <span class="tag t-giu">Giữ nguyên tuyệt đối</span></p>
<p class="explain" id="atlasd"></p><div id="atlad"></div>`)}
${sec("Luồng dữ liệu và thứ tự quét", "", `<div id="g-order" class="ex"></div><div id="g-scan" class="ex"></div>`)}
${sec("GX Works2", "Đọc và giám sát, không nhập code", `
<ol class="chk-l" id="gxl"></ol>
<p class="note">Ảnh chụp thao tác thật trên trạm đang được bổ sung. Chỉ dùng Monitor khi được cấp quyền; không Write to PLC, không Force bit, không sửa MASTER.</p>`)}`,
  bind(root) {
    const g = root.querySelector("#g-synth");
    if (P.done["g-synth"]) { const v = {dir: "M2", mode: "M5", d146: 6, val: 180, d100: 500, d110: 2500, ins: "DPLSY"}; g.querySelectorAll("[data-k]").forEach((e) => { e.value = v[e.dataset.k]; }); root.querySelector("#gflow").hidden = false; }
    root.querySelector("#gchk").onclick = () => {
      const v = {}; g.querySelectorAll("[data-k]").forEach((e) => { v[e.dataset.k] = e.value.trim().replace(/\./g, ""); });
      const int = (x) => /^\d+$/.test(x) ? +x : NaN;
      const errs = [];
      if (v.dir !== "M2") errs.push("Chiều: quay thuận dùng M2 (SET Y001).");
      if (v.mode !== "M5") errs.push("Chế độ: 180° là góc, dùng M5 với D114.");
      if (int(v.d146) !== 6) errs.push("D146 là RPM đặt: 6.");
      if (int(v.val) !== 180) errs.push(v.mode === "M4" ? "Chế độ số vòng không biểu diễn được nửa vòng (D112 là số nguyên)." : "D114 là góc đặt: 180.");
      if (int(v.d100) !== 500) errs.push(Number.isNaN(int(v.d100)) ? "D100: nhập số nguyên." : "D100 = 6 × 5000 ÷ 60.");
      if (int(v.d110) !== 2500) errs.push(Number.isNaN(int(v.d110)) ? "D110: nhập số nguyên." : "D110 = 180 × 5000 ÷ 360.");
      if (v.ins !== "DPLSY") errs.push("Lệnh phát xung của MAIN là DPLSY (32 bit).");
      last["g-synth"] = {answer: JSON.stringify(v), wrong: errs.length > 0};
      const fb = root.querySelector("#gfb"); fb.className = "fb " + (errs.length ? "bad" : "good");
      fb.textContent = errs.length ? "✗ " + errs.join(" ") : "✓ Đúng hết. Xem các khối phối hợp với nhau bên dưới.";
      root.querySelector("#gflow").hidden = errs.length > 0;
      if (!errs.length) { mark("g-synth"); showDone(root, "g-synth"); }
    };
    root.querySelector("#atlas").innerHTML = ATLAS.map((a, i) => `<button type="button" class="k-${a[2]}" style="flex:${a[1] - a[0]}" data-i="${i}" aria-label="Step ${a[0]}–${a[1] - 1}: ${a[3] || "reset cờ"}">${a[3]}</button>`).join("");
    const pick = (i) => { root.querySelectorAll("#atlas button").forEach((x) => x.classList.toggle("cur", +x.dataset.i === i)); root.querySelector("#atlasd").textContent = ATLAS[i][4]; ladder(root.querySelector("#atlad"), ATLAS[i][5](), {}, "Rung vẽ lại theo bản in MAIN (PDF trang 7–15)."); };
    root.querySelector("#atlas").onclick = (e) => { const b = e.target.closest("button"); if (b) pick(+b.dataset.i); };
    pick(0);
    fill(root.querySelector("#g-order"), "g-order", {q: "Sắp xếp luồng dữ liệu tốc độ: ô nào cần ô nào?", slots: ["1", "2", "3", "4"], pool: ["D100", "D146", "D128", "D150"], ok: ["D146", "D150", "D128", "D100"], why: {}, win: "D146 → D150 → D128 → D100."});
    predict(root.querySelector("#g-scan"), "g-scan", "Trong cùng một vòng quét, lệnh nào chạy trước?", [
      {t: "Step 151 · MUL D146 K5000 D150", fb: "Theo luồng dữ liệu thì MUL đi trước, nhưng PLC thực hiện theo số Step từ nhỏ tới lớn."},
      {t: "Step 30 · DMOV D128 D100", ok: 1, fb: "Đúng. Luồng dữ liệu (ô nào cần ô nào) khác thứ tự thực thi (Step nào đứng trước). Đó là lý do D100 trễ một vòng quét."}]);
    root.querySelector("#gxl").innerHTML = ["Nhận biết giao diện: cây dự án, vùng Ladder, thanh trạng thái kết nối.", "Mở project MASTER có sẵn do giảng viên cung cấp; không tạo mới, không sửa.", "Mở chương trình MAIN và đọc lại rung Step 0 bằng lời: (M1 HOẶC M11) VÀ KHÔNG M8029 thì phát xung.", "Khi được cấp quyền: bật chế độ Monitor để xem trạng thái tiếp điểm.", "Quan sát D146, D100, D110 và đối chiếu với số bạn tự tính; quan sát Y000, Y001 khi chạy.", "Chuẩn bị trước thực hành: ghi sẵn bảng thông số Test 1 và Test 2."].map((t) => `<li><input type="checkbox"><span>${t}</span></li>`).join("");
  }
};

/* ================================================================== MODULE 7 */
const TG = {
  "1": {g: "Test 1: quay thuận 1 vòng ở 10 RPM.", hz: 833, n: 5000, d: "M2", id: "t-1"},
  "2A": {g: "Test 2, pha A: quay thuận 180° ở 5 RPM.", hz: 416, n: 2500, d: "M2", id: "t-2a"},
  "2B": {g: "Test 2, pha B: quay nghịch 180° ở 5 RPM. Không reset encoder; chỉ làm sau khi pha A được chấp nhận.", hz: 416, n: 2500, d: "M8", id: "t-2b"}};
const M_T01 = {
  id: "T01", title: "Thực hành hai Test", req: ["t-1", "t-2a", "t-2b"],
  html: () => `
<p class="lead">Tự đặt thông số cho từng Test. Trang này chỉ kiểm tra phép tính của bạn; <b>điểm chính thức do bộ chấm Unity quyết định</b>.</p>
${sec("Lập kế hoạch thông số", "", `
<div class="seg" id="tsel"><button type="button" data-t="1" class="on">Test 1</button><button type="button" data-t="2A">Test 2 · pha A</button><button type="button" data-t="2B">Test 2 · pha B</button></div>
<p class="q" id="tgoal"></p>
<div class="nq-grid"><label>D146 (RPM đặt)<input id="tR" inputmode="numeric"></label><label>Chế độ<select id="tM"><option value="4">M4 · số vòng (D112)</option><option value="5">M5 · góc (D114)</option></select></label>
<label id="tVl">D112 (số vòng)<input id="tV" inputmode="numeric"></label><label>Chiều<select id="tD"><option value="M2">M2 · thuận</option><option value="M8">M8 · nghịch</option></select></label></div>
<div class="row"><button type="button" class="btn pri" id="tChk">Kiểm tra phép tính</button><span id="tdone"></span></div>
<div class="tscroll"><table class="res" id="tRes"></table></div>`)}
${sec("Hướng dẫn vận hành", "Các bước trên trạm", `
<ol class="opsteps"><li><b>Chuẩn bị</b>Kiểm tra trạng thái Lab ở thanh trên cùng (server cấp quyền). Mở các panel GX Works2, Unity, Camera.</li>
<li><b>Ghi mốc E0</b>Đọc số đếm encoder ban đầu trên Unity/telemetry trước khi chạy.</li>
<li><b>Đặt thông số</b>Đặt RPM, chế độ, giá trị, chiều theo bảng đã kiểm tra, qua giao diện được giảng viên chỉ định. Đối chiếu D146, D100, D110 trong GX Works2 (Monitor).</li>
<li><b>Chạy</b>Nhấn Start (M1). Quan sát Unity và Camera.</li>
<li><b>Nhận biết kết thúc</b>Sau khoảng D110 ÷ D100 giây (≈ 6 s): trạng thái chạy trên telemetry chuyển sang dừng, số đếm encoder ngừng thay đổi, Y000 ngừng phát xung.</li>
<li><b>Đọc kết quả</b>Xem điểm trên panel Unity. Với Test 2: chờ pha A được chấp nhận, chọn lại chế độ nếu M6/M7 đã bị reset, đặt chiều nghịch rồi chạy pha B; không reset encoder.</li></ol>
<p class="note">Không tự giả định quyền Force bit, chỉnh thanh ghi hay Write to PLC. Giao diện đặt thông số và chạy/dừng trên trạm đang chờ xác nhận.</p>`)}
${sec("Tự đối chiếu encoder · Test 2", "", `
<div class="nq-grid"><label>E0 · trước pha A<input id="e0" inputmode="numeric"></label><label>E1 · sau pha A<input id="e1" inputmode="numeric"></label><label>E2 · sau pha B<input id="e2" inputmode="numeric"></label></div>
<p class="explain" id="eres">Nhập ba mốc đọc từ telemetry.</p>
<p class="note">Mục tiêu dùng quy đổi của MAIN (D124 = số đếm ÷ 5000). Đây chỉ là tự kiểm tra; bộ chấm Unity dùng tiêu chí riêng (tốc độ, vị trí, chiều).</p>`)}
${sec("Khi chưa đạt", "", `
<ul class="tight"><li><b>Sai chiều</b>: kiểm tra Y001 (M2/M8) trước khi Start.</li><li><b>Sai tốc độ</b>: kiểm tra D146 và D100 (đừng nhầm RPM đặt với RPM đo).</li><li><b>Sai vị trí</b>: kiểm tra chế độ M4/M5, D112/D114 và D110; chế độ có bị reset sau lần chạy trước không.</li><li><b>Test 2 lệch mốc</b>: có reset encoder giữa hai pha, hay chạy pha B trước khi pha A được chấp nhận?</li></ul>
<div class="row"><button type="button" class="btn" id="taskai">Hỏi AI phân tích lần chạy chưa đạt</button></div>`)}`,
  bind(root) {
    let tt = "1";
    const lbl = () => { root.querySelector("#tVl").firstChild.textContent = root.querySelector("#tM").value === "4" ? "D112 (số vòng)" : "D114 (góc, độ)"; };
    const sh = () => { root.querySelector("#tgoal").textContent = TG[tt].g; root.querySelector("#tRes").innerHTML = ""; lbl();
      root.querySelector("#tdone").innerHTML = P.done[TG[tt].id] ? `<span class="ex-done">✓ Đã đạt</span>` : ""; };
    root.querySelector("#tsel").onclick = (e) => { const b = e.target.closest("button"); if (!b) return; tt = b.dataset.t; root.querySelectorAll("#tsel button").forEach((x) => x.classList.toggle("on", x === b)); sh(); };
    root.querySelector("#tM").onchange = lbl;
    root.querySelector("#tChk").onclick = () => {
      const rs = root.querySelector("#tR").value.trim(), vs = root.querySelector("#tV").value.trim(), M = root.querySelector("#tM").value, D = root.querySelector("#tD").value, g = TG[tt];
      const res = root.querySelector("#tRes");
      if (!/^\d+$/.test(rs) || !/^\d+$/.test(vs)) { res.innerHTML = `<tr><td class="bad-t">Nhập D146 và giá trị đặt là số nguyên dương.</td></tr>`; return; }
      const R = +rs, V = +vs;
      if (R < 1 || R > 60) { res.innerHTML = `<tr><td class="bad-t">D146 nằm ngoài miền bài thực hành (1–60 RPM).</td></tr>`; return; }
      if (M === "4" ? V < 1 || V > 6 : V < 1 || V > 2000) { res.innerHTML = `<tr><td class="bad-t">${M === "4" ? "D112 trong bài thực hành: 1–6 vòng." : "D114 trong bài thực hành: 1–2000°; lớn hơn có thể vượt 16 bit ở bước MOV D160 D104."}</td></tr>`; return; }
      const hz = Math.floor(R * 5000 / 60), n = M === "4" ? V * 5000 : Math.floor(V * 5000 / 360), ok = [hz === g.hz, n === g.n, D === g.d];
      const row = (a, b, c, o) => `<tr><td>${a}</td><td class="mono">${b}</td><td class="mono">${c}</td><td class="${o ? "good-t" : "bad-t"}">${o ? "✓ khớp" : "✗ chưa khớp"}</td></tr>`;
      res.innerHTML = `<tr><th>Đại lượng</th><th>Bạn đặt → PLC tính</th><th>Mục tiêu</th><th></th></tr>` + row("Tần số D100", fmt(hz) + " Hz", fmt(g.hz) + " Hz", ok[0]) + row("Số xung D110", fmt(n), fmt(g.n), ok[1]) + row("Chiều", D, g.d, ok[2]) +
        `<tr><td>Thời gian lý tưởng</td><td class="mono">${fmt2(n / hz)} s</td><td class="mono">≈ ${fmt2(g.n / g.hz)} s</td><td></td></tr>`;
      last[g.id] = {answer: `D146=${R}, M${M}, giá trị=${V}, ${D}`, wrong: !ok.every(Boolean)};
      if (ok.every(Boolean)) { mark(g.id); root.querySelector("#tdone").innerHTML = `<span class="ex-done">✓ Đã đạt</span>`; }
    };
    sh();
    const enc = () => { const v = ["#e0", "#e1", "#e2"].map((q) => root.querySelector(q).value.trim());
      const out = root.querySelector("#eres");
      if (!v.every((x) => /^-?\d+$/.test(x))) { out.textContent = "Nhập đủ ba mốc encoder là số nguyên."; return; }
      const [a, b, c] = v.map(Number), d = [b - a, c - b, c - a], tg = [2500, -2500, 0], tol = 5;
      out.innerHTML = ["ΔA = E1 − E0", "ΔB = E2 − E1", "E2 − E0"].map((n, i) => `${n} = ${fmt(d[i])} · mục tiêu ${tg[i] > 0 ? "+" : ""}${fmt(tg[i])} ±${tol} · <b class="${Math.abs(d[i] - tg[i]) <= tol ? "good-t" : "bad-t"}">${Math.abs(d[i] - tg[i]) <= tol ? "khớp" : "chưa khớp"}</b>`).join("<br>"); };
    ["#e0", "#e1", "#e2"].forEach((q) => root.querySelector(q).oninput = enc);
    root.querySelector("#taskai").onclick = () => ask("Lần chạy Test của em chưa đạt. Dựa trên thông số em đặt và dữ liệu giám sát (nếu có), hãy giúp em liệt kê nguyên nhân có thể và cách kiểm tra từng nguyên nhân.", "t-fail",
      {test: tt, encoder_marks: ["#e0", "#e1", "#e2"].map((q) => root.querySelector(q).value.trim())});
  }
};

/* ------------------------------------------------------------------ Khung giáo trình */
export const MODULES = [M_F00, M_P01, M_P02, M_P03, M_P04, M_P05, M_T01];
let rootEl;
function refreshNav() {
  if (!rootEl) return;
  rootEl.querySelectorAll(".mods button").forEach((b) => {
    const m = MODULES.find((x) => x.id === b.dataset.m); const n = m.req.filter((id) => P.done[id]).length, all = n === m.req.length;
    b.classList.toggle("done", all); b.setAttribute("aria-current", m === cur ? "page" : "false");
    b.querySelector(".st").textContent = all ? "✓ Hoàn thành" : n ? `${n}/${m.req.length} bài tập` : m === cur ? "Đang học" : "Chưa bắt đầu";
  });
  const n = cur.req.filter((id) => P.done[id]).length;
  rootEl.querySelector("#lprog").textContent = n === cur.req.length ? "✓ Đã hoàn thành bài này" : `Bài tập bắt buộc: ${n}/${cur.req.length}`;
  const total = MODULES.filter((m) => m.req.every((id) => P.done[id])).length;
  api.onChange({completed: total, total: MODULES.length});
}
function open(id, keepScroll) {
  stopLoops(); sel = "";
  cur = MODULES.find((m) => m.id === id) || MODULES[0]; P.mod = cur.id; saveP();
  const i = MODULES.indexOf(cur), art = rootEl.querySelector("#lart");
  art.innerHTML = `<h2><span class="num">${i + 1}</span>${cur.title}</h2>` + cur.html();
  cur.bind(art);
  rootEl.querySelector("#lprev").disabled = i === 0; rootEl.querySelector("#lnext").disabled = i === MODULES.length - 1;
  rootEl.querySelector("#lprev").textContent = i ? `← ${MODULES[i - 1].title}` : "← Bài trước";
  rootEl.querySelector("#lnext").textContent = i < MODULES.length - 1 ? `${MODULES[i + 1].title} →` : "Bài tiếp theo →";
  if (!keepScroll) rootEl.querySelector("#lsc").scrollTop = 0;
  refreshNav();
}

export function mountCourse(root, hooks) {
  api = Object.assign(api, hooks); rootEl = root;
  root.innerHTML = `<div class="course"><nav class="mods" aria-label="Các bài học">${MODULES.map((m, i) => `<button type="button" data-m="${m.id}"><span class="n">${i + 1}</span><span class="t">${m.title}<span class="st"></span></span></button>`).join("")}</nav>
  <div class="lmain"><div class="lsc" id="lsc"><article id="lart" class="lart"></article></div>
  <footer class="lnav"><button type="button" class="btn" id="lprev">← Bài trước</button><span id="lprog" class="lprog"></span><button type="button" class="btn pri" id="lnext">Bài tiếp theo →</button></footer></div></div>`;
  root.querySelector(".mods").onclick = (e) => { const b = e.target.closest("button"); if (b) open(b.dataset.m); };
  root.querySelector("#lprev").onclick = () => open(MODULES[MODULES.indexOf(cur) - 1].id);
  root.querySelector("#lnext").onclick = () => open(MODULES[MODULES.indexOf(cur) + 1].id);
  root.addEventListener("click", (e) => {
    const b = e.target.closest(".op"); if (!b) return; const L = b.closest("[data-lad]"); if (!L) return;
    sel = b.dataset.op; L.dataset.op = sel; L.querySelector(".gl").innerHTML = gl(sel);
    L.querySelectorAll(".op").forEach((x) => x.classList.toggle("cur", x.dataset.op === sel));
    api.onChange({selected: sel});
  });
  open(P.mod);
  return {
    context: () => ctx(null),
    current: () => ({id: cur.id, title: cur.title}),
    suggestions: () => SUG[cur.id]
  };
}
const SUG = {
  F00: ["Tiếp điểm thường đóng khác thường mở thế nào?", "Vì sao D146 là địa chỉ chứ không phải giá trị?", "Vòng quét PLC là gì?"],
  P01: ["Vì sao dùng SET/RST mà không dùng OUT cho Y001?", "M9 và M10 dùng để làm gì?", "Chọn chiều xong sao động cơ chưa quay?"],
  P02: ["Vì sao 5 RPM ra 416 Hz chứ không phải 416,67?", "Vì sao phải dùng DDIV thay cho DIV?", "Vì sao D100 cập nhật chậm một vòng quét?"],
  P03: ["Vì sao 180° cần 2500 xung?", "Vì sao hai chế độ cùng ghi vào D104?", "MOV D160 D104 có giới hạn gì?"],
  P04: ["DPLSY D100 D110 Y000 nghĩa là gì?", "M11 giữ rung chạy như thế nào?", "Vì sao không được đặt D110 = 0?"],
  P05: ["Giải thích giúp em khối RS485 làm gì", "D230 là góc gì?", "Luồng dữ liệu khác thứ tự quét thế nào?"],
  T01: ["Test 2 cần đặt những thông số nào?", "Vì sao không reset encoder giữa hai pha?", "Làm sao biết DPLSY đã phát xong?"]
};
