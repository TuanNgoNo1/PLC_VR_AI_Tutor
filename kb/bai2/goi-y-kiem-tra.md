# Gợi ý tìm lỗi Bài 2

## B2-DBG-001 — Kiểm tra D100 bằng 0 hoặc khác dự đoán
Nguồn: MappingCodeLadder_Bai2_2026-11-18_FULL (1).pdf, trang PDF 10 và 12, step 30/151/158.
Trạng thái: verified
Từ khóa: D100 bằng 0, D146, D150, D128, lỗi, kiểm tra, DMOV, 416
Nội dung:
Hỏi người học đang thấy giá trị nào ở D146, D150–D151, D128–D129 và D100–D101. Lần theo D146 (RPM đặt), D150 (xung/phút), D128 (thương nguyên), sau cùng D100 (tần số lệnh sau DMOV). Kiểm tra rung và các cặp thanh ghi trong đúng bản MAIN đang học. Khi chưa có giá trị, đưa một bước đối chiếu thay vì khẳng định lỗi cụ thể. 416 Hz là kết quả đúng của 5 RPM với phép chia nguyên theo MAIN.

## B2-DBG-002 — Mẫu COM5 và tiến độ chấm Unity
Nguồn: SERVER_HANDOFF_BAI2.md, §7 và §9; Digital-Twin-BaiTH2, Assets/Scripts/Point/Bai2PointController.cs, TelemetryTestCollector.
Trạng thái: verified
Từ khóa: COM5, telemetry, stale, backendSynced, RUN, STOP, mẫu, 2 giây, Test 2, E0
Nội dung:
Health HTTP 200 chỉ chứng minh gateway phản hồi. Dữ liệu dùng để quan sát cần HTTP thành công, backendSynced đúng và timestamp mới. COM5 compact gửi cờ chiều từ PLC; cờ này không phải phép đo độc lập về chiều. Bộ chấm bỏ 2 giây sau khi thấy RUN rồi cần ít nhất 4 mẫu RUN; lấy STOP sau ít nhất 3 mẫu ổn định, độ trải encoder tối đa 5 xung. Duy trì mốc E0 qua cả hai pha của Test 2 và chờ Unity ghi nhận pha A trước pha B. Giá trị telemetry không tự tạo kết quả PASS/FAIL hoặc xác nhận lưu điểm. Mất dữ liệu mới cần báo không đủ dữ liệu.
