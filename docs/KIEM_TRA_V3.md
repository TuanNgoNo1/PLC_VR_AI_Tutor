# Kiểm tra Tutor Bài 2 V3

- Đối chiếu PDF 180 trang và mã GXW. Minh họa dùng sáu vị trí đã đối chiếu trên MAIN, giữ mã rung và thứ tự gốc.
- Edge 1366×768 và 1920×1080 kiểm tra 5 panel, 4 splitter, lưu tiến độ/bố cục, 6 nhiệm vụ, chọn đoạn Ladder và truyền ngữ cảnh đúng mô-đun. Kiểm tra hội thoại giữ khi co giãn panel.
- Mic giả lập Edge đã tạo WAV PCM mono 16 kHz. POST transcribe vào Mock thành công và transcript được tự gửi sang chat. Kiểm tra mic thật trên V3 còn chờ nghiệm thu.
- Kiểm tra hồi quy 31 request HTTP của Contract cũ. Bài 1 tiếp tục dùng API gốc. Kiểm tra các câu mapping V3 và đường phân tách kho theo bài.
- Origin preview thử trả 404 cho Swagger, API gốc, Guacamole, Unity, camera, telemetry và trạng thái COM3. Alias chat từ chối Bài 1, từ chối POST thiếu header Tutor và trả 429 khi tới ngưỡng riêng.
- Tutor Mode mặc định trả Lab chưa cấp quyền, không mở iframe thiết bị. Nghiệm thu adapter thật phụ thuộc xác thực ca, TLS, WebGL và quyền Server.
