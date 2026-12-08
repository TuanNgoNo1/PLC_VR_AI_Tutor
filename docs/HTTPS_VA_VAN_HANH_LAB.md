# HTTPS và vận hành Lab

## Trước và sau

Trước đây, Lab được mở qua HTTP. Trình duyệt có thể chặn micro trên trang HTTP và chặn nội dung HTTP khi Tutor chạy trên HTTPS.
Mục tiêu là dùng một địa chỉ HTTPS cho Tutor, AI, GX Works2, Unity, camera và telemetry.
Sơ đồ dự kiến: Trình duyệt → Tailscale Funnel → Caddy → Tutor / Guacamole / Unity / Camera / Gateway → PLC.
Tại ngày 08/12/2026, Funnel chưa được xác minh; Unity trên địa chỉ nội bộ trả lỗi 500 nên chưa xác nhận được trang HTTPS cuối.

## Các bước và kết quả kiểm tra

| Bước | Làm gì | Vì sao | Cách kiểm tra | Kết quả hiện tại |
|---|---|---|---|---|
| Unity Bài 2 | Thêm hàm phân giải URL theo origin của trang trong project chuẩn | Cho phép WebGL dùng cùng HTTP hoặc HTTPS origin | Mở Unity 6000.3.11f1, Refresh Assets và xem Console | Chưa mở Editor để xác nhận biên dịch. Chưa build WebGL |
| Route qua Caddy | Gửi GET qua cổng 8080 với Host giống trình duyệt | Xác định từng dịch vụ thật sự trả lời | `curl.exe` với từng route | Bảng kết quả bên dưới; Unity được Caddy chuyển tiếp tới P-DTwin và nhận lỗi 500 |
| Tự cập nhật Tutor | Đọc log, task và nhánh GitHub | Xác minh updater có được lên lịch và theo kịp `web-v31` | `Get-ScheduledTask`; đọc `ops\tutor-update.log` | Log dừng ở `913520d` lúc 04:50. `web-v31` tiến tới `1479668` lúc 14:56 cùng ngày; không có task auto update |
| Tailscale Funnel | Kiểm tra trạng thái | Cấp HTTPS cho một origin | `tailscale funnel status` | Chưa xác minh được do thiếu quyền truy cập Tailscale cục bộ |
| HTTPS bên ngoài | Mở từng route từ mạng ngoài | Xác nhận chứng chỉ, proxy, đăng nhập và websocket | Mở URL Funnel trên mạng ngoài | Chưa thực hiện vì chưa xác minh Funnel |

Kết quả GET nội bộ qua listener Caddy cổng 8080, dùng Host trùng địa chỉ trình duyệt:

| Đường dẫn | Mã | Dịch vụ trả lời |
|---|---:|---|
| `/tutor/` | 200 | Tutor web qua Uvicorn |
| `/tutor-api/health` | 200 | Tutor API qua Uvicorn, chế độ `real` |
| `/tutor-api/v1/lab-access` | 200 | Tutor API, quyền Lab đang bật |
| `/gxworks2/` | 200 | Giao diện Guacamole |
| `/unity/demo-Bai2/` | 500 | P-DTwin qua route dự phòng của Caddy; thiếu tài nguyên tĩnh `demo-Bai2` |
| `/cam1/` | 200 | Trang camera tĩnh do Caddy phục vụ; chưa xác nhận luồng hình trực tiếp |
| `/cam1/snapshot.jpg` | 200 | Ảnh JPEG do Caddy phục vụ, endpoint camera Unity đã kiểm tra |
| `/rs485/telemetry` | 503 | Backend gateway RS485 chưa phục vụ telemetry |

Caddyfile đang dùng khai báo listener `:80` và listener cổng `8080` bind vào địa chỉ mạng của máy. Cổng 8080 là cổng được kiểm tra và là cổng dự kiến cho Funnel.

Task Scheduler hiện chỉ có task runtime cũ `P-DTwin Lab Tutor` ở trạng thái Ready, lần chạy gần nhất 07/12/2026 02:16, kết quả `4294967295` và không có lần chạy tiếp theo. Không tìm thấy task `P-DTwin Tutor Auto Update`. Log updater ghi `no-update` tại `913520d` lúc 07/12/2026 04:50. Commit `1479668` được gộp vào `web-v31` lúc 14:56 cùng ngày, sau dòng log cuối. Vì task auto update không tồn tại, updater không được gọi định kỳ để fetch commit mới. Chưa sửa task.

## Khó khăn và cách xử lý

| Hiện tượng | Nguyên nhân | Xử lý | Nói đơn giản |
|---|---|---|---|
| Micro không hoạt động trên trang HTTP | Trình duyệt chỉ cấp microphone cho secure context | Dùng HTTPS và cấp quyền micro trong trình duyệt | Micro cần trang được trình duyệt tin cậy |
| Trang HTTPS chặn Unity hoặc camera HTTP | Mixed content | Đưa các route qua cùng origin HTTPS | Trình duyệt không cho trang bảo mật gọi dịch vụ không bảo mật |
| Unity chưa có telemetry và camera trên HTTPS | Bản WebGL cũ chứa địa chỉ HTTP trong mã đã build | Build lại WebGL sau khi duyệt thay đổi URL trong Unity | Sửa mã nguồn chưa đổi được bản `.wasm` đang phục vụ |
| Caddy có thể trả lỗi khi nhận tên host mới | Site có thể được cấu hình theo IP hoặc host cụ thể | Kiểm tra Caddyfile và chạy validate trước khi lên lịch reload | Caddy cần nhận đúng tên miền Funnel |
| Camera có thể giật khi mở Internet | Funnel chia sẻ băng thông kết nối của máy chủ | Theo dõi độ trễ và tải trước khi đổi FPS hoặc độ phân giải | Hình ảnh cần nhiều dữ liệu hơn trang chữ |
| Thay build khi đang có sinh viên | Unity hoặc phiên Guacamole có thể bị gián đoạn | Sao lưu bản hiện tại và thay thư mục khi hết ca | Cập nhật giữa buổi có thể làm mất phiên |
| Route `/unity/demo-Bai2/` trả JSON 500 | Phản hồi ghi `No static resource demo-Bai2` | Kiểm tra route Caddy và thư mục build đang phục vụ | Máy chủ không tìm thấy trang build Unity |
| Route `/rs485/telemetry` trả 503 | Backend gateway RS485 chưa phục vụ endpoint | Kiểm tra dịch vụ gateway theo lịch vận hành | Caddy đã chuyển tiếp nhưng chưa có phản hồi telemetry thành công |
| Không xem được trạng thái Funnel | Tailscale từ chối truy cập local API ở phiên hiện tại | Chạy kiểm tra trong phiên quản trị máy chủ | Cần quyền quản trị trên máy chạy Tailscale |

## Câu hỏi có thể gặp khi bảo vệ

| Câu hỏi | Trả lời |
|---|---|
| Vì sao cần HTTPS? | HTTPS tạo secure context cho micro và cho phép trình duyệt tải các dịch vụ cùng origin mà không bị chặn vì mixed content. |
| Funnel làm gì? | Funnel công khai một dịch vụ cục bộ qua HTTPS và chuyển yêu cầu tới máy chủ Lab. |
| Vì sao giữ Caddy? | Caddy tiếp tục định tuyến các đường dẫn Tutor, Guacamole, Unity, camera và gateway phía sau một điểm vào. |
| Vì sao phải build lại Unity? | Mã WebGL hiện có thể chứa URL cũ, nên cần build mới sau khi đổi cách tạo URL. |
| Thay đổi Unity đã được kiểm tra chưa? | Chưa mở Editor để xác nhận biên dịch. Chưa build WebGL hoặc kiểm tra telemetry, camera trên HTTPS. |
| Funnel đã hoạt động chưa? | Chưa xác minh được trạng thái Funnel, nên chưa có URL HTTPS để kiểm tra từ mạng ngoài. |
| Các route hoạt động thế nào? | Tutor API và Guacamole trả 200, trang camera tĩnh trả 200, gateway RS485 trả 503. Unity đi qua route dự phòng của Caddy tới P-DTwin và trả 500 vì thiếu tài nguyên build. |
| Có thể cập nhật khi sinh viên đang học không? | Không nên thay thư mục Unity đang phục vụ trong ca. Cần sao lưu và chờ hết ca để hạn chế gián đoạn. |
| Làm sao hạn chế mở Lab ngoài giờ? | Để `LAB_OPEN` tắt ngoài buổi thực hành và giữ đăng nhập Guacamole theo cấu hình hiện tại. |

## Lệnh tra nhanh

```powershell
# Xem trạng thái Funnel
tailscale funnel status

# Mở cổng HTTP của Caddy qua Funnel chạy nền
tailscale funnel --bg 8080

# Xóa cấu hình Funnel trên máy này
tailscale funnel reset

# Khôi phục bản build Unity đã sao lưu
Copy-Item -Path '<thư mục sao lưu>\*' -Destination '<thư mục đang phục vụ>' -Recurse -Force

# Xem log tự cập nhật Tutor
Get-Content .\ops\tutor-update.log -Tail 30

# Xem trạng thái các Scheduled Task Tutor
Get-ScheduledTask -TaskName 'P-DTwin Tutor Runtime','P-DTwin Tutor Auto Update'
```

Chưa có URL HTTPS để chia sẻ. Trước khi công bố, cần xác minh Funnel và Caddy trên máy chủ, khắc phục route Unity 500, build lại WebGL, thay thư mục sau giờ thực hành và kiểm tra lại toàn bộ route từ mạng ngoài.
