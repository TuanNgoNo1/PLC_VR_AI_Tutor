# Dữ liệu phản hồi Bài 2

## B2-TEL-001 — Phân biệt tốc độ đặt và tốc độ phản hồi
Nguồn: Digital-Twin-BaiTH2, gateway/modbus_rtu_gateway/ModbusRtuGateway.cs, hàm Telemetry.
Trạng thái: verified
Từ khóa: telemetry, speedRpm, setSpeedRpm, pulseFrequency, RPM, tốc độ
Nội dung:
Gateway RS-485 của Bài 2 gửi speedRpm là tốc độ phản hồi đã quy đổi, setSpeedRpm là tốc độ đặt đã quy đổi và pulseFrequency là tần số xung. Khi motor dừng, tốc độ phản hồi có thể bằng 0 dù tốc độ đặt vẫn khác 0. Muốn mô tả trạng thái thực tế, cần có dữ liệu của phiên đang hỏi.

## B2-TEL-002 — Số vòng và góc từ phản hồi encoder
Nguồn: Digital-Twin-BaiTH2, gateway/modbus_rtu_gateway/ModbusRtuGateway.cs, hằng EncoderPulsesPerRevolution và hàm Telemetry.
Trạng thái: verified
Từ khóa: encoderCount, rotationsExact, angle, số vòng, góc rotor, 5000
Nội dung:
Theo cấu hình quy đổi trong gateway RS-485 của Bài 2, rotationsExact là encoderCount chia cho 5000. Góc hiển thị được quy về một vòng từ rotationsExact nhân 360 độ. Số vòng là vị trí tích lũy theo mốc encoder, còn góc là vị trí tương ứng trong vòng hiện tại.
