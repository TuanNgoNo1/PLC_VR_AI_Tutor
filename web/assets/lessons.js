export const lessons = [
  {
    id: "F00", title: "Nhập môn nhanh", demo: "circuit", reference: "Hướng dẫn GX Works2 · MAIN",
    understand: "PLC đọc chương trình rồi gửi lệnh cho driver. Driver làm motor chuyển động. Encoder đo chuyển động để hệ thống đối chiếu.",
    example: "Một rung là một hàng logic. Đọc từ điều kiện bên trái tới lệnh bên phải. Tiếp điểm thường mở cho phép lệnh chạy khi điều kiện bật.",
    work: "Mở bản sao offline của project. Trong Navigation, vào POU, Program, MAIN. Chọn Write Mode khi sửa bản thực hành. X, Y là đầu vào và đầu ra; M là bit nhớ; D là nơi lưu số; K đứng trước một số cố định.",
    check: "Chọn Compile / Build hoặc F4 và đọc Output. M1 là bit nội, còn D110 là thanh ghi, không phải số chân trên thiết bị.",
    rungs: ["Tiếp điểm thường mở M0 → OUT M20"],
    focus: "Một rung Ladder có điều kiện và lệnh như thế nào?",
    hint: "Em đã mở MAIN. Em nên nhìn vào đâu để đọc điều kiện của một rung Ladder?"
  },
  {
    id: "P01", title: "Chiều quay", demo: "direction", reference: "Bản in MAIN · PDF 8–9, step 21–28",
    understand: "PLC chọn hướng trước khi phát xung. Trong trạm này Y001 bật là thuận, tắt là ngược.",
    example: "Nhánh M2 dùng SET Y001, SET M9 và RST M10. SET bật và giữ giá trị; RST đưa về tắt.",
    work: "Tìm nhánh M8 ở step 25. Hoàn thiện vị trí step 26 trong ô luyện tập, rồi đối chiếu trên bản sao offline. Giữ logic M9/M10 và các điều kiện có sẵn.",
    check: "Ở nhánh ngược, Y001 tắt, M10 bật và M9 tắt. Chọn chiều chưa làm motor quay.",
    rungs: ["M2 → SET Y001 · SET M9 · RST M10", "M8 → [step 26] · SET M10 · RST M9"],
    tasks: [{id: "c1", label: "Step 26 · Lệnh chọn chiều ngược", answer: "RST Y001", hint: "Dùng lệnh đưa Y001 về OFF."}],
    focus: "Vì sao nhánh chiều ngược dùng RST Y001?",
    hint: "Em nên kiểm tra gì nếu đã chọn chiều nhưng động cơ chưa quay?"
  },
  {
    id: "P02", title: "Tính tốc độ", demo: "speed", reference: "Bản in MAIN · PDF 10 và 12",
    understand: "RPM là số vòng trong một phút. Driver nhận số xung trong một giây, gọi là Hz.",
    example: "5 RPM nhân 5.000 là 25.000 xung mỗi phút. Chia 60 được khoảng 416,67 Hz. Chương trình giữ phần nguyên là 416.",
    work: "Điền hằng số số xung mỗi vòng và số giây mỗi phút. Dò các lệnh ở step 151 và 158 trên MAIN offline. Step 30 chuyển kết quả tới D100.",
    check: "D146 là RPM đặt. D128–D129 giữ thương. D100–D101 là tần số lệnh. 5 RPM ra 416 Hz và 10 RPM ra 833 Hz.",
    rungs: ["Step 30   DMOV D128 D100", "Step 151  MUL D146 [hằng số] D150", "Step 158  DDIV D150 [hằng số] D128"],
    tasks: [
      {id: "c2", label: "Step 151 · Số xung mỗi vòng", answer: "K5000", hint: "Dùng tiền tố K trước số 5.000."},
      {id: "c3", label: "Step 158 · Số giây trong một phút", answer: "K60", hint: "Một phút có 60 giây."}
    ],
    focus: "Vì sao 5 RPM tính ra 416,67 Hz nhưng D100 chứa 416?",
    hint: "Nếu D100 bằng 0, em nên kiểm tra D146 và các giá trị trung gian theo thứ tự nào?"
  },
  {
    id: "P03", title: "Số vòng và góc", demo: "angle", reference: "Bản in MAIN · PDF 10–12",
    understand: "Tần số biểu diễn tốc độ. Tổng số xung lệnh biểu diễn quãng quay cần thực hiện.",
    example: "Một vòng có 360°. Nửa vòng là 180°, nên cần một nửa của 5.000 xung, tức 2.500 xung.",
    work: "Xem D112 trong nhánh vòng M4 và D114 trong nhánh góc M5. Hoàn thiện hằng số độ của một vòng ở step 128. Giữ MOV, DMOV và các bit chế độ M6/M7 theo MAIN.",
    check: "Một vòng cho 5.000 xung, 90° cho 1.250, 180° cho 2.500. Kết quả đích đi qua D104 rồi sang D110.",
    rungs: ["Step 39   DMOV D104 D110", "Step 111  MUL D112 K5000 D104", "Step 121  MUL D114 K5000 D154", "Step 128  DDIV D154 [hằng số] D160", "Step 143  MOV D160 D104"],
    tasks: [{id: "c4", label: "Step 128 · Số độ của một vòng", answer: "K360", hint: "Tìm số độ trong một vòng tròn và thêm tiền tố K."}],
    focus: "Vì sao 180 độ ứng với 2.500 xung lệnh?",
    hint: "Em nên đối chiếu những giá trị nào nếu nhánh góc ra sai số xung?"
  },
  {
    id: "P04", title: "Chạy và dừng", demo: "run", reference: "Bản in MAIN · PDF 8, step 0–20",
    understand: "Chọn chiều, chuẩn bị tần số và quãng quay rồi mới đến điều kiện chạy. Giá trị đặt và giá trị encoder đo là hai loại dữ liệu.",
    example: "Rung chạy dùng (M1 hoặc M11) và M8029 phải tắt. M11 duy trì điều kiện sau lần yêu cầu chạy. Cờ M8029 kết thúc điều kiện.",
    work: "Hoàn thiện hai toán hạng của DPLSY ở step 3. Giữ Y000, điều kiện rung, tự giữ, reset và dừng trong project gốc. Đây là bài điền trên Web, dùng bản sao offline khi thực hành Ladder.",
    check: "Tham số đầu là tần số, tham số sau là tổng số xung, rồi tới ngõ phát Y000. Dành nghiệm thu chuyển động thật cho phiên thực hành được cấp quyền.",
    rungs: ["Step 0   (M1 OR M11) AND NOT M8029", "Step 3   DPLSY [tần số] [tổng xung] Y000"],
    tasks: [
      {id: "c5", label: "Step 3 · Thanh ghi tần số", answer: "D100", hint: "Tìm đích cuối của nhóm tính tốc độ."},
      {id: "c6", label: "Step 3 · Thanh ghi tổng xung", answer: "D110", hint: "Tìm đích cuối của hai nhánh tính quãng quay."}
    ],
    focus: "DPLSY cần những thông tin gì, và khi nào điều kiện chạy kết thúc?",
    hint: "Em đã có tốc độ và quãng quay. Em cần đối chiếu những điều kiện nào trước khi kiểm tra rung chạy?"
  },
  {
    id: "T01", title: "Hai test tổng hợp", demo: "one", reference: "Bộ chấm Unity Bài 2",
    understand: "Giữ một chương trình, đổi giá trị đặt và quan sát phản hồi riêng cho hai bài test.",
    example: "Test 1 quay thuận một vòng ở 10 RPM. Lệnh tương ứng 833 Hz và 5.000 xung.",
    work: "Trong ca được phép, xác nhận dữ liệu mới và motor dừng trước khi lấy mốc chấm. Test 2 dùng 5 RPM, 416 Hz và 2.500 xung mỗi pha. Chờ Unity ghi nhận pha A thuận 180°, rồi chạy pha B ngược 180°. Giữ nguyên mốc encoder, không reset giữa hai pha. Kiểm tra lại chế độ vòng/góc nếu cần vì MAIN reset M6/M7 khi hoàn thành.",
    check: "Đọc kết quả trên Unity. Test 1 xem chiều, RPM phản hồi và chênh encoder. Test 2 xem từng pha và độ lệch cuối so với mốc đầu. Phần luyện online dùng ca và quy trình của trạm.",
    rungs: ["Test 1  · Thuận 1 vòng · 10 RPM", "Test 2  · Thuận 180°, rồi ngược 180° · 5 RPM mỗi pha"],
    focus: "Vì sao Test 2 về gần mốc đầu nhưng vẫn có thể chưa đạt?",
    hint: "Em cần ghi những mốc encoder nào để đọc kết quả Test 2?"
  }
];

// Terms come from F00. Registers and examples come from the lesson above and
// the verified operations in docs/LADDER_STUDENT_MAPPING.md.
export const terms = {
  X: "Đầu vào của PLC",
  Y: "Đầu ra của PLC",
  M: "Bit nhớ bên trong PLC",
  D: "Thanh ghi dùng để lưu số",
  K: "Tiền tố của hằng số thập phân"
};

export const registerGroups = {
  F00: [
    ...Object.entries(terms),
    ["M0 / M20", "Điều kiện / bit nhận kết quả trong rung minh họa"],
    ["M1 / D110", "Ví dụ bit nội / thanh ghi"]
  ],
  P01: [
    ["M2 / M8", "Yêu cầu chọn thuận / ngược"],
    ["Y001", "Tín hiệu chọn chiều. ON thuận, OFF ngược."],
    ["M9 / M10", "Cờ trạng thái chiều thuận / ngược"]
  ],
  P02: [
    ["D146", "Tốc độ đặt, tính bằng RPM"],
    ["D150–D151", "Kết quả nhân, xung mỗi phút"],
    ["D128–D129", "Thương nguyên, xung mỗi giây"],
    ["D100–D101", "Tần số lệnh sau khi chuyển bằng DMOV"],
    ["K5000 / K60", "Xung mỗi vòng / giây mỗi phút"]
  ],
  P03: [
    ["D112 / M4", "Số vòng đặt / nhánh theo vòng"],
    ["D114 / M5", "Góc đặt / nhánh theo góc"],
    ["D154 / D160", "Giá trị trước chia / thương sau chia"],
    ["D104 / D110", "Tổng xung mục tiêu trước / sau khi chuyển"],
    ["M6 / M7", "Bit chế độ giữ theo MAIN"],
    ["K360", "Số độ trong một vòng"]
  ],
  P04: [
    ["M1 / M11", "Yêu cầu chạy / điều kiện duy trì"],
    ["M8029", "Cờ hoàn tất, ngắt điều kiện chạy"],
    ["D100 / D110", "Tần số lệnh / tổng số xung"],
    ["Y000 / Y001", "Đầu ra phát xung / tín hiệu chọn chiều"]
  ],
  T01: [
    ["D100", "Tần số lệnh của pha đang làm"],
    ["D110", "Số xung lệnh của pha đang làm"],
    ["Y001", "Tín hiệu chiều. Xem phản hồi từng pha trong Unity."]
  ]
};

// Presets are the numerical examples in P02, P03 and T01, not live PLC values.
export const motionExamples = {
  pulsesPerTurn: 5000, secondsPerMinute: 60, degreesPerTurn: 360,
  rpm: [5, 10], turns: [1], angles: [90, 180],
  test2Angle: 180, encoderTolerance: 5
};

export const editorNotes = {
  F00: ["Đọc điều kiện và kết quả"],
  P01: ["Nhánh chiều thuận", "Nhánh chiều ngược"],
  P02: ["Đưa tần số lệnh tới D100", "Tính số xung mỗi phút", "Đổi sang số xung mỗi giây"],
  P03: ["Đưa số xung lệnh tới D110", "Tính theo số vòng", "Chuẩn bị giá trị theo góc", "Đổi góc thành số xung", "Chọn kết quả của nhánh góc"],
  P04: ["Điều kiện chạy và tự giữ", "Lệnh phát xung"],
  T01: ["Mục tiêu Test 1", "Mục tiêu Test 2"]
};
