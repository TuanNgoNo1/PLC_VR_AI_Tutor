# HTTPS và vận hành phòng thực hành (Lab)

Tài liệu tổng hợp quá trình đưa Bài 2 từ địa chỉ IP dạng HTTP sang một link HTTPS cố định, có đủ năm panel và micro, kèm cách vận hành và câu trả lời khi hội đồng hỏi. Không ghi IP, mật khẩu, tài khoản. Nơi cần nhắc IP công khai của máy lab, tài liệu viết `<IP-lab>:8080`.

## 1. Trước và sau

| | Trước | Sau |
|---|---|---|
| Địa chỉ | `http://<IP-lab>:8080/tutor/` (IP của hệ thống phòng lab) | `https://plc-ai-tutor.<tailnet>.ts.net/tutor/` (link riêng của nhóm) |
| Giao thức | HTTP | HTTPS, chứng chỉ hợp lệ |
| Micro | Không dùng được, phải bật cờ Chrome trên máy trình diễn | Dùng được trên mọi máy |
| Panel Lab | Chỉ chạy khi vào bằng IP | Chạy cả qua IP và qua link HTTPS |
| Cập nhật code | Đăng nhập server để `git pull` | Tự cập nhật 5 phút/lần sau khi merge PR |

Đường đi của một yêu cầu:

```
Trình duyệt → Tailscale Funnel (HTTPS) → Caddy :80 → /tutor, /tutor-api → Tutor (FastAPI)
                                                     → /gxworks2 → Guacamole → GX Works2 → COM3 → PLC
                                                     → /unity → Unity WebGL Bài 2
                                                     → /cam1 → worker camera USB
                                                     → /rs485, /gateway_status → gateway (COM3, COM5)
                                                     → còn lại → ứng dụng P-DTwin có sẵn của phòng lab
```

> Nói đơn giản: Tailscale là "cửa HTTPS" mở ra Internet cho máy lab. Caddy là "lễ tân" chia từng yêu cầu tới đúng dịch vụ. Mọi thứ nằm chung một địa chỉ nên trình duyệt cho phép nhúng và dùng micro.

## 2. Vì sao có địa chỉ IP `<IP-lab>:8080`

- **Kỹ thuật:** đó là IP công khai của máy server phòng lab, cổng 8080 do Caddy nghe (gắn vào card mạng nội bộ của máy). Máy này đã có sẵn ứng dụng P-DTwin của phòng lab (đăng nhập sinh viên, lớp học, lịch thực hành) cùng các dịch vụ thiết bị: Guacamole, gateway RS485, camera, Unity WebGL. Nhóm không tạo ra IP này, chỉ gắn thêm đường dẫn `/tutor` vào Caddy để dùng chung origin.
- **Vì sao không thể bỏ hẳn máy lab:** PLC, cổng COM3/COM5 và camera USB cắm vật lý vào máy này. Không dịch vụ đám mây nào điều khiển PLC thật thay được.
- **Vì sao IP không đủ:** IP chỉ chạy HTTP. Trình duyệt chỉ cho dùng micro trên HTTPS (secure context), và trang HTTPS (bản Render) không được nhúng nội dung HTTP (mixed content). Ngoài ra IP là của hệ thống phòng lab, không phải của nhóm.
- **Hiện tại:** sinh viên của phòng lab vẫn vào bằng IP như cũ, không bị ảnh hưởng. Nhóm trình bày bằng link HTTPS riêng.

> Nói đơn giản: IP là "địa chỉ nhà" của máy phòng lab, nơi có thiết bị thật. Nhóm không đổi được nhà, nên làm thêm một "cửa HTTPS" mang tên riêng của nhóm dẫn vào đúng căn nhà đó.

## 3. Các bước đã làm

| # | Làm gì | Vì sao | Kiểm tra | Kết quả |
|---|---|---|---|---|
| 1 | Unity Bài 2: thêm `LabUrl.cs`, sửa `PLCController_v2.cs`, `MjpegStreamer.cs`, `MjpegStreamer3D.cs` (PR #1 repo Unity) | Địa chỉ `http://<IP-lab>:8080` bị ghi cứng và biên dịch vào file `.wasm`; trên HTTPS trình duyệt chặn | Unity Editor 0 lỗi | Unity tự lấy địa chỉ theo trang đang mở (`Application.absoluteURL`) |
| 2 | Build lại WebGL, thay thư mục `demo-Bai2` (giữ `demo-Bai2_backup`) | `.wasm` không sửa trực tiếp được | Mở panel Unity qua link HTTPS | Unity tải được trên HTTPS |
| 3 | Cài Tailscale, đặt tên máy `plc-ai-tutor`, bật MagicDNS, HTTPS Certificates | Link HTTPS miễn phí, cố định, không cần tên miền hay mở cổng router | `tailscale funnel status` | Có link `*.ts.net` |
| 4 | `tailscale funnel --bg 80` | Funnel chỉ chuyển tới `127.0.0.1`; ở `127.0.0.1:8080` là ứng dụng P-DTwin, còn Caddy nghe `:80` trên mọi địa chỉ | `curl http://127.0.0.1/tutor/` = 200 | Link HTTPS ra đúng trang PLC AI Tutor |
| 5 | Pull `web-v31`, chạy `ops/Register-TutorTasks.ps1` (PowerShell admin) | Task tự cập nhật cũ không tồn tại nên server đứng ở bản cũ | `Get-ScheduledTask *Tutor*`, `/tutor-api/health` | `Tutor Runtime` Running, `Auto Update` Ready, health `ok`, `mode: real` |

Caddyfile **không bị sửa**.

## 4. Khó khăn và cách xử lý

| Hiện tượng | Nguyên nhân | Xử lý | Nói đơn giản |
|---|---|---|---|
| Bản Render (HTTPS) không hiện ba panel Lab | Mixed content: trang HTTPS không được nhúng nội dung HTTP | Đưa cả hệ thống lên một link HTTPS qua Funnel | Trình duyệt không cho trộn "an toàn" với "không an toàn" |
| Micro không dùng được qua IP | `getUserMedia` chỉ có trong secure context (HTTPS) | Dùng link HTTPS | Trình duyệt chỉ cho bật micro trên trang có khóa |
| Unity không có dữ liệu khi chạy HTTPS | Địa chỉ HTTP ghi cứng trong code, đã biên dịch vào `.wasm` | Sửa code dùng địa chỉ tương đối theo trang, build lại một lần | Địa chỉ bị "in chết" vào bản build, phải in lại |
| Link HTTPS mở `/tutor/` vẫn ra trang đăng nhập P-DTwin | Funnel trỏ `127.0.0.1:8080`, mà cổng này là của ứng dụng P-DTwin; Caddy chỉ nghe 8080 ở địa chỉ mạng nội bộ | Trỏ Funnel sang cổng 80 (Caddy nghe mọi địa chỉ) | Gõ nhầm cửa sang phòng bên cạnh, đổi sang đúng cửa |
| Thêm `127.0.0.1` vào `bind` làm Caddy dừng | Cổng `127.0.0.1:8080` đã bị ứng dụng P-DTwin giữ, Caddy không giành được | Khôi phục Caddyfile sao lưu, khởi động lại Caddy, đổi sang cách trỏ cổng 80 | Hai người cùng ngồi một ghế; phải tìm ghế khác chứ không giành |
| Server không cập nhật code mới | Không có task tự cập nhật (chỉ còn task cũ lỗi) | Chạy `Register-TutorTasks.ps1` bằng quyền admin | Quên hẹn giờ nên không ai đi lấy hàng mới |
| `Register-TutorTasks.ps1` báo Access is denied | PowerShell không chạy quyền Administrator | Mở lại bằng Run as administrator | Thiếu chìa khóa quản trị |
| Panel Unity "Chưa có dữ liệu mới", thanh trạng thái báo MẤT DỮ LIỆU, PLC OFFLINE | Gateway chạy bình thường nhưng chưa nhận khung RS485 nào từ PLC (`Waiting for first HAA55 telemetry frame`) | Kiểm tra PLC RUN, đúng chương trình MAIN, COM5 còn nhận (mục 6) | Đường truyền thông suốt, nhưng PLC chưa "nói" gì |
| Làm khi đang có sinh viên | Khởi động lại Caddy ngắt phiên Guacamole | Chỉ khởi động lại khi hết ca, luôn sao lưu trước và kiểm tra IP trước link mới | Sửa nhà khi không có khách |

## 5. Câu hỏi hội đồng có thể hỏi

1. **Vì sao không dùng IP của server?** IP là của hệ thống phòng lab, chỉ có HTTP nên không dùng được micro và bị chặn khi nhúng vào trang HTTPS. Nhóm dùng link HTTPS riêng, vẫn trỏ về đúng máy có thiết bị.
2. **Vì sao không đặt tất cả lên Render?** PLC, COM3/COM5 và camera cắm vật lý vào máy lab. Render chỉ chạy được phần web và AI.
3. **Vì sao phải build lại Unity?** Địa chỉ HTTP bị biên dịch vào file `.wasm`. Sau khi sửa, Unity lấy địa chỉ theo trang đang mở nên không cần build lại khi đổi địa chỉ.
4. **Tailscale Funnel là gì, vì sao chọn?** Dịch vụ tạo đường hầm HTTPS từ Internet vào máy, tự cấp chứng chỉ, tên cố định, miễn phí, không cần mở cổng router. Ngrok miễn phí đổi link mỗi lần chạy; Cloudflare Tunnel cần tên miền riêng.
5. **Nếu Tailscale ngừng thì sao?** Sinh viên vẫn dùng được qua IP như cũ. Có thể chuyển sang Cloudflare Tunnel với tên miền riêng mà không phải build lại Unity.
6. **Link công khai có an toàn không?** Guacamole có đăng nhập riêng, phòng Lab có công tắc `LAB_OPEN`, ứng dụng P-DTwin vốn đã công khai qua IP. Ngoài buổi thực hành có thể tắt Funnel bằng `tailscale funnel reset`.
7. **Tự cập nhật có làm hỏng hệ thống không?** Task chỉ khởi động lại Tutor khi `pytest` đạt; không đạt thì giữ bản cũ.
8. **Có ảnh hưởng sinh viên đang dùng không?** Caddyfile giữ nguyên, sinh viên vẫn vào bằng IP; chỉ thêm một lối vào HTTPS.
9. **Vì sao Unity báo mất dữ liệu?** Đó là trạng thái thiết bị: PLC chưa gửi dữ liệu RS485. Phần mềm báo đúng thay vì hiện số giả.
10. **Hạn chế còn lại?** Băng thông Funnel có giới hạn; chưa có tên miền riêng; chưa xác thực theo từng sinh viên.

## 6. Lệnh tra nhanh (PowerShell admin)

```powershell
# Trạng thái HTTPS
tailscale funnel status          # phải là https://plc-ai-tutor.<tailnet>.ts.net -> 127.0.0.1:80
tailscale funnel --bg 80         # bật lại
tailscale funnel reset           # tắt

# Trạng thái hệ thống
curl.exe -s http://127.0.0.1/tutor-api/health
curl.exe -s -w "`n%{http_code}`n" http://127.0.0.1/rs485/telemetry   # 200 = có dữ liệu PLC
curl.exe -s http://127.0.0.1/gateway_status/mode.json
Get-ScheduledTask -TaskName "*Tutor*" | Select TaskName, State
Get-Service pdtwin-caddy

# Khôi phục Unity
#   xóa thư mục demo-Bai2 mới, đổi demo-Bai2_backup về demo-Bai2

# Không thêm 127.0.0.1 vào bind của khối :8080 (trùng cổng với ứng dụng P-DTwin, Caddy sẽ dừng)
```

Trước buổi bảo vệ: `funnel status` có link, `health` = `ok`, `telemetry` = 200 (PLC đang RUN).
