# Triển khai Tutor và chuẩn bị HTTPS

## Học thử riêng cho nhóm

Chờ chủ máy đồng ý mở đường hầm và cung cấp địa chỉ email được phép. Kiểm tra bản `cloudflared` có hỗ trợ `tunnel --allowed-mail`. Cú pháp và OTP nằm trong [Cloudflare Quick Tunnels](https://developers.cloudflare.com/tunnel/get-started/quick-tunnels/). Nếu flag không có, dừng và dùng [Tailscale Serve](https://tailscale.com/kb/1312/serve) giới hạn trong tailnet đã có quyền. Giữ account và cấu hình xác thực ngoài handoff.

Chạy origin giới hạn, ví dụ sau khi kiểm tra cổng 8010 trống:

```powershell
.\START_BAI2.bat --preview --port 8010 --no-browser
```

Sau khi có quyền, chạy `cloudflared tunnel --url http://127.0.0.1:8010 --allowed-mail <email-thanh-vien>` với cờ lặp cho danh sách. Từ trình duyệt khác, kiểm tra người được phép nhận OTP, người khác bị từ chối, `/tutor/` hoạt động và `/docs`, `/api/v1/chat`, `/rs485/telemetry`, `/cam1/` không mở qua origin thử. Không trỏ tunnel vào cổng 8000 hoặc origin toàn bộ FastAPI. Dừng cloudflared sau buổi thử.

Origin preview xuất đúng trang, asset và alias Tutor. POST yêu cầu header từ web app; quota giới hạn 12 lần/phút mỗi địa chỉ client, 48 lần/phút mỗi process. Đây là giới hạn bổ sung; xác thực người dùng nằm ở ingress.

## Caddy chính thức cùng origin P-DTwin

Sau khi chủ hệ thống duyệt, sao lưu cấu hình đang dùng, xác minh domain/TLS và chọn cổng loopback rảnh. Cài backend từ gói, đặt key riêng trên Server và chạy bằng tài khoản dịch vụ phù hợp. Dùng matcher theo ví dụ dưới đây trong site block hiện có. Đặt sau lớp xác thực đã được người vận hành xác nhận và trước route bắt tất cả của SPA. Với Tutor Mode có thể dùng origin giới hạn nêu trên. Ví dụ là mẫu tích hợp cần điều chỉnh cổng.

```caddyfile
@tutor path /tutor /tutor/* /tutor-api/*
handle @tutor {
    reverse_proxy 127.0.0.1:8010
}
```

Kiểm tra route cũ, xác thực và alias Tutor ở staging. Dùng `caddy validate` hoặc quy trình tương đương của chủ trạm trước khi reload. Rollback bằng cách bỏ matcher Tutor, nạp lại bản cấu hình đã sao lưu và dừng tiến trình Tutor. Giữ route, auth và API Bài 1 VR theo hệ thống đang có.

## Điều kiện kích hoạt Lab

- Backend host xác minh quyền ca, dùng cùng cơ chế để bảo vệ GX Works2, Unity, camera và các GET telemetry. Route `/tutor-api/v1/lab-access` hiện luôn trả `authorized: false`; thay bằng kiểm tra quyền ca thật sau khi có hợp đồng từ Server. Quyền ở origin server/reverse proxy vẫn bắt buộc cho từng tài nguyên.
- Adapter dùng `/gxworks2/`, `/unity/demo-Bai2/index.html`, `/cam1/` và GET `/rs485/telemetry`. Khi quyền hết, ngừng lấy telemetry và gỡ iframe. Cùng origin HTTPS và bản WebGL không còn URL telemetry HTTP là điều kiện nghiệm thu. Sau đăng nhập Guacamole, kiểm tra bàn phím và popup. Nếu iframe vướng, mở GX Works2 ở tab riêng qua đường dẫn đã cấp quyền.
- UI chỉ hiển thị điểm nhận từ Unity đúng origin/source/schema. Lưu điểm LMS do host P-DTwin với quyền ca và bài giao xử lý. Không nộp điểm từ Tutor.
