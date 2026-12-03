# Giáo trình AI Tutor · Bài thực hành 2

Dùng cùng GX Works2 và Unity Bài 2. Mỗi mô-đun tập trung vào một nhóm rung trong MAIN có sẵn, rồi kiểm tra đầu ra của nhóm đó. Học và sửa thử trên bản sao offline. Các số minh họa là giá trị tính hoặc tiêu chí từ mã nguồn. Xem [bộ câu hỏi Bài 2](bai2-cau-hoi-kiem-tra.md).

| Mô-đun | Phần Ladder cần đọc hoặc luyện | Kiểm tra trước khi chuyển phần |
| --- | --- | --- |
| 1. Đọc rung | Một tiếp điểm và một cuộn dây OUT trên project luyện tập | Giải thích đích OUT theo trạng thái tiếp điểm và Build thành công. |
| 2. Tốc độ | Nhóm tính D146 → D150 → D128 → D100 | Với dữ liệu thử 10 và 5 RPM, thương nguyên lần lượt là 833 và 416 Hz. |
| 3. Vòng và góc | Hai nhánh M4/M5 hội tụ vào D104 rồi sang D110 | Nhánh vòng cho 5.000 xung ở 1 vòng. Nhánh góc cho 2.500 xung ở 180° và 1.250 xung ở 90°. |
| 4. Chiều, phát xung và dừng | Hai nhánh chiều, rung M1/M11/M8029 và DPLSY ở trang PDF 3; nhóm reset ở trang PDF 5 | Đọc đường tín hiệu thuận/ngược, xác định điều kiện kết thúc và phân biệt reset bộ đếm, reset dữ liệu, dừng theo logic. Xác nhận trên bản offline. |
| 5. Phản hồi | Đọc nhóm encoder và phần giao tiếp có sẵn, rồi xem dữ liệu Unity | Phân biệt RPM đặt/RPM phản hồi, ghi mốc encoder và kiểm tra độ mới của mẫu. |
| 6. Hai test cuối | Dùng cùng chương trình đã Build và dữ liệu phản hồi của từng lượt | Test 1 quay thuận 1 vòng ở 10 RPM. Test 2 quay thuận 180° rồi ngược 180° ở 5 RPM, kiểm tra từng pha và mốc cuối. |

Khi luyện, tái sử dụng nhóm quy đổi tốc độ, hướng và phát xung cho cả hai bài test. Chỉ nhánh tạo số xung mục tiêu thay đổi giữa bài theo vòng và theo góc. Phần giao tiếp RS-485 và bộ chấm là phụ thuộc có sẵn để kiểm tra luồng, không cần gõ lại trong từng mô-đun.

## 1. Đọc một rung Ladder trong GX Works2

**Mục tiêu.** Đọc được điều kiện trên rung và bit kết quả.

1. Mở `POU → Program → MAIN` và `Global Device Comment`. Chọn một rung trong bản thực hành, xác định bit tham chiếu của tiếp điểm và bit đích của cuộn dây.
2. Giải thích khi nào tiếp điểm thường mở hoặc thường đóng thỏa điều kiện. Với một tiếp điểm thường mở nối trực tiếp tới OUT trong sơ đồ minh họa, bit đích theo trạng thái điều kiện.
3. Dùng `Compile → Build` (F4) để kiểm tra bản đang mở và xem `Output`. Khi trạm thực hành đã kết nối, dùng Monitor Mode (F3) để quan sát giá trị online.

**Kết quả.** Chỉ được địa chỉ của tiếp điểm và đích OUT trên rung đang xem. Tra `B2-LAD-001` và `B2-GX-001`.

## 2–3. Tính tốc độ, số vòng và góc

Nếu mới làm quen với Ladder, bắt đầu bằng [mô-đun mẫu tính tốc độ](bai2-mau-ladder-toc-do.md), có file trích lệnh và hai ca tự kiểm tra.

**Mục tiêu.** Phân biệt tần số xung với số xung mục tiêu và nhận biết các thanh ghi đặt trong bản in.

1. Trên trang PDF 4–5 của bản mapping, lần theo `D146 → D150 → D128 → D100`. Tính tay `RPM × 5000 / 60` rồi so thương nguyên 833 và 416 Hz cho hai mức 10 và 5 RPM.
2. Trên trang PDF 4, lần theo M4 từ `D112` và M5 từ `D114`. Tính kết quả của mỗi nhánh trong một ca riêng. Hai nhánh đều cập nhật `D104`, sau đó MAIN chuyển sang `D110`.

**Kết quả.** Đọc được tần số Hz và tổng xung trong hai nhóm tính. Tra `B2-UNIT-001`, `B2-UNIT-002` và `B2-GX-002`.

## 4. Lần theo tín hiệu chọn chiều, phát xung và kết thúc

**Mục tiêu.** Phân biệt yêu cầu chạy, nhánh duy trì, điều kiện kết thúc và tín hiệu chiều.

1. Trên trang PDF 3 của bản mapping, tìm `M1` bắt đầu, nhánh `M11` duy trì và tiếp điểm thường đóng `M8029` ngắt điều kiện khi cờ hoàn tất ON.
2. Đọc `DPLSY D100 D110 Y000` và hai nhánh `SET Y001` / `RST Y001`. Kiểm tra hướng bằng trạng thái ngõ chiều và các cờ M9/M10 trên bản offline.
3. Trên trang PDF 5, phân biệt tác động của M12, M13 và M17. M17 là yêu cầu dừng theo logic PLC, còn dừng khẩn vật lý cần xác nhận riêng trên trạm.

**Kết quả.** Giải thích được luồng từ yêu cầu đến phát xung và kết thúc. Tra `B2-LAD-002` đến `B2-LAD-004`.

## 5. Đọc dữ liệu Unity cùng trạng thái trạm

**Mục tiêu.** Phân biệt tốc độ đặt, tốc độ phản hồi và vị trí.

1. Quan sát `running`, `speedRpm`, `setSpeedRpm`, `encoderCount`, `rotationsExact` và `angle` của cùng thời điểm. Ví dụ tốc độ đặt vẫn có thể hiện 5 RPM khi phản hồi về 0.
2. Ghi mốc encoder trước khi bắt đầu. Đối chiếu góc hiển thị trong một vòng với độ thay đổi encoder tích lũy.
3. Nếu Unity báo telemetry cũ hoặc offline, ghi nhận tình trạng dữ liệu. Muốn kết luận thiết bị thật đã dừng cần mẫu mới từ trạm.

**Kết quả.** Diễn giải được một mẫu telemetry và giới hạn của mẫu đó. Tra `B2-TEL-001` đến `B2-TEL-003`.

## 6. Đối chiếu hai test với tiêu chí chấm

**Mục tiêu.** Dùng chênh lệch encoder, RPM phản hồi và chiều để hiểu kết quả chấm.

1. **Test 1.** Đối chiếu lượt quay thuận 1 vòng ở 10 RPM. Ví dụ E0 là 12.000, cuối lượt là 17.000 thì chênh +5.000 xung. Còn phải kiểm tra tốc độ và chiều của cùng lượt.
2. **Test 2.** Đối chiếu pha A thuận 180° và pha B ngược 180° ở 5 RPM. Nếu E0 = 12.000, EA = 14.500, EB = 12.002 thì ba chênh lệch là +2.500, −2.498 và +2 xung. Cả ba nằm trong dung sai vị trí của mã chấm. Còn phải kiểm tra tốc độ và chiều ở cả hai pha.

**Kết quả.** Nêu được tiêu chí vị trí, tốc độ, chiều dựa trên cùng lượt. Tra `B2-TEST-001` và `B2-TEST-002`.

## Nguồn và nghiệm thu trên trạm

| Nội dung | Bằng chứng cần đối chiếu |
| --- | --- |
| Mapping dùng trong bài | `MappingCodeLadder_Bai2_8trang.pdf`, trang PDF 3–6. Văn bản trích từ bốn trang MAIN khớp với bản PDF dài trong ZIP KB. |
| Xác nhận project khi thực hành | `Bai2_RS485_TX.gxw` gửi riêng là bản dùng để mở trong GX Works2. Tệp GXW cùng tên trong ZIP khác mã băm, nên cần xem MAIN của bản gửi riêng và xác nhận phiên bản đang nạp trước khi nghiệm thu trên trạm. |
| Xác nhận hành vi khi encoder thực bằng 0 và khi nộp điểm | Trace từ phiên thực hành có thời điểm, RPM, encoder, trạng thái RUN/STOP và trạng thái nộp. Code `ReadEncoder` có nhánh thay thế khi encoder bằng 0. |
