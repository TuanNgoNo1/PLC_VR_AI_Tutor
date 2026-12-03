# Dữ liệu phản hồi Bài 2

## B2-TEL-001 — Phân biệt tốc độ đặt và tốc độ phản hồi
Nguồn: SERVER_HANDOFF_BAI2.md, §7, bảng contract telemetry Server; Digital-Twin-BaiTH2, gateway/modbus_rtu_gateway/ModbusRtuGateway.cs, hàm Telemetry dùng cho gateway tham chiếu.
Trạng thái: verified
Từ khóa: telemetry, speedRpm, setSpeedRpm, pulseFrequency, RPM, tốc độ
Nội dung:
Trên gateway Server COM5 compact, speedRpm là tốc độ phản hồi ước tính từ encoder và setSpeedRpm là RPM đặt từ D146. pulseFrequency ở payload compact quy đổi từ phản hồi, không đọc trực tiếp D100; D100 là tần số lệnh. Gateway Modbus tham chiếu trong repo có đường đọc khác. Khi motor dừng, tốc độ phản hồi có thể bằng 0 dù tốc độ đặt vẫn khác 0. Cần mẫu mới của phiên để kết luận trạng thái trạm.

## B2-TEL-002 — Số vòng và góc từ phản hồi encoder
Nguồn: Digital-Twin-BaiTH2, gateway/modbus_rtu_gateway/ModbusRtuGateway.cs, hằng EncoderPulsesPerRevolution và hàm Telemetry.
Trạng thái: verified
Từ khóa: encoderCount, rotationsExact, angle, số vòng, góc rotor, 5000
Nội dung:
Theo cấu hình quy đổi trong gateway RS-485 của Bài 2, rotationsExact là encoderCount chia cho 5000. Góc hiển thị được quy về một vòng từ rotationsExact nhân 360 độ. Số vòng là vị trí tích lũy theo mốc encoder, còn góc là vị trí tương ứng trong vòng hiện tại.
