# Phản hồi và mô hình Unity Bài 2

## B2-TEL-003 — Dữ liệu cũ và trạng thái rotor ảo
Nguồn: Digital-Twin-BaiTH2, Assets/PLCController_v2.cs, SyncMotorFromTelemetry, StopVisualMotor và ApplyRotorFeedbackCorrection.
Trạng thái: verified
Từ khóa: Unity, telemetry cũ, quá hạn, stale, offline, rotor, hình đứng yên, motor thật, STOP, phản hồi
Nội dung:
Trong chế độ chỉ đọc telemetry, Unity dùng RPM phản hồi và dữ liệu encoder để đồng bộ chuyển động của mô hình. Nếu dữ liệu mất kết nối hoặc quá cũ, Unity dừng phần hiển thị chuyển động. Rotor ảo đứng yên trong tình huống này chỉ mô tả mô hình; trạng thái động cơ thật cần dữ liệu mới từ trạm. Để đọc một lượt chạy, đối chiếu thời điểm mẫu cùng running, speedRpm và encoderCount.
