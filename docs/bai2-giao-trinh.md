# Giáo trình AI Tutor · Bài thực hành 2

Dùng cùng GX Works2 và Unity Bài 2. Mỗi mô-đun có một thao tác, kết quả quan sát và mục KB để hỏi tiếp. Các số minh họa dưới đây là giá trị tính hoặc tiêu chí từ mã nguồn. Bộ câu hỏi kiểm tra và nguồn kỳ vọng nằm trong [bộ câu hỏi Bài 2](bai2-cau-hoi-kiem-tra.md).

## 1. Đọc một rung Ladder trong GX Works2

**Mục tiêu.** Đọc được điều kiện trên rung và bit kết quả.

1. Mở `POU → Program → MAIN` và `Global Device Comment`. Chọn một rung trong bản thực hành, xác định bit tham chiếu của tiếp điểm và bit đích của cuộn dây.
2. Giải thích khi nào tiếp điểm thường mở hoặc thường đóng thỏa điều kiện. Với một tiếp điểm thường mở nối trực tiếp tới OUT trong sơ đồ minh họa, bit đích theo trạng thái điều kiện.
3. Dùng `Compile → Build` (F4) để kiểm tra bản đang mở và xem `Output`. Khi trạm thực hành đã kết nối, dùng Monitor Mode (F3) để quan sát giá trị online.

**Kết quả.** Chỉ được địa chỉ của tiếp điểm và đích OUT trên rung đang xem. Tra `B2-LAD-001` và `B2-GX-001`.

## 2. Lần theo tín hiệu chạy, kết thúc và chọn chiều

**Mục tiêu.** Phân biệt yêu cầu chạy, nhánh duy trì, điều kiện kết thúc và tín hiệu chiều.

1. Mở phần f–g của tài liệu thực hành, trang in 28–29. Trên ví dụ, tìm `M1` bắt đầu, nhánh `M11` duy trì và tiếp điểm thường đóng `M8029` ngắt điều kiện khi cờ hoàn tất ON.
2. Nhìn khối `DPLSR` trong tài liệu để phân vai các toán hạng. Đầu vào biểu diễn tần số, tổng xung và thời gian tăng tốc; đầu ra là tín hiệu xung. Tìm `SET Y001` và `RST Y001` trong ví dụ chọn chiều.
3. So với MAIN và chú thích thiết bị của trạm khi có. Chỉ áp dụng địa chỉ đã được đối chiếu với phiên bản đang dùng.

**Kết quả.** Giải thích được luồng từ yêu cầu đến phát xung và kết thúc, và xác định phần phải kiểm tra trên MAIN. Tra `B2-LAD-002` và `B2-LAD-003`.

## 3. Tính tốc độ, số vòng và góc trước khi quan sát

**Mục tiêu.** Phân biệt tần số xung quyết định tốc độ với số xung quyết định quãng quay.

1. Theo giả thiết của bài là 5.000 xung/vòng, tính tần số bằng `RPM × 5000 / 60`. Với 10 RPM, kết quả lý thuyết là khoảng 833,33 Hz.
2. Tính tổng xung theo `số vòng × 5000` hoặc `góc / 360 × 5000`. So sánh một vòng, 180° và 90°. Kết quả tương ứng 5.000, 2.500 và 1.250 xung.

**Kết quả.** Ghi rõ đơn vị của từng kết quả và cấu hình xung/vòng đã dùng. Tra `B2-UNIT-001` và `B2-UNIT-002`.

## 4. Đọc dữ liệu Unity cùng trạng thái trạm

**Mục tiêu.** Phân biệt tốc độ đặt, tốc độ phản hồi và vị trí.

1. Quan sát `running`, `speedRpm`, `setSpeedRpm`, `encoderCount`, `rotationsExact` và `angle` của cùng thời điểm. Ví dụ tốc độ đặt vẫn có thể hiện 5 RPM khi phản hồi về 0.
2. Ghi mốc encoder trước khi bắt đầu. Đối chiếu góc hiển thị trong một vòng với độ thay đổi encoder tích lũy.
3. Nếu Unity báo telemetry cũ hoặc offline, ghi nhận tình trạng dữ liệu. Muốn kết luận thiết bị thật đã dừng cần mẫu mới từ trạm.

**Kết quả.** Diễn giải được một mẫu telemetry và giới hạn của mẫu đó. Tra `B2-TEL-001` đến `B2-TEL-003`.

## 5. Đối chiếu hai test với tiêu chí chấm

**Mục tiêu.** Dùng chênh lệch encoder, RPM phản hồi và chiều để hiểu kết quả chấm.

1. **Test 1.** Đối chiếu lượt quay thuận 1 vòng ở 10 RPM. Ví dụ E0 là 12.000, cuối lượt là 17.000 thì chênh +5.000 xung. Còn phải kiểm tra tốc độ và chiều của cùng lượt.
2. **Test 2.** Đối chiếu pha A thuận 180° và pha B ngược 180° ở 5 RPM. Nếu E0 = 12.000, EA = 14.500, EB = 12.002 thì ba chênh lệch là +2.500, −2.498 và +2 xung. Cả ba nằm trong dung sai vị trí của mã chấm. Còn phải kiểm tra tốc độ và chiều ở cả hai pha.

**Kết quả.** Nêu được tiêu chí vị trí, tốc độ, chiều dựa trên cùng lượt. Tra `B2-TEST-001` và `B2-TEST-002`.

## Chờ đối chiếu Ladder trạm

| Nội dung | Bằng chứng cần đối chiếu |
| --- | --- |
| Địa chỉ nhập tốc độ, góc và các thanh ghi trung gian | Project GX Works2 đang dùng hoặc bản xuất MAIN và Global Device Comment. Bảng ở trang in 22 và các ví dụ ở trang in 26–29 của PDF gán vai trò khác nhau cho D128/D146 và D100/D104/D110. |
| Rung chạy/dừng, reset, chọn chiều và liên động thực tế | MAIN của trạm và chú thích thiết bị. Các mục KB hiện mô tả sơ đồ ví dụ trong giáo trình. |
| Xác nhận hành vi khi encoder thực bằng 0 và khi nộp điểm | Trace từ phiên thực hành có thời điểm, RPM, encoder, trạng thái RUN/STOP và trạng thái nộp. Code `ReadEncoder` có nhánh thay thế khi encoder bằng 0. |
