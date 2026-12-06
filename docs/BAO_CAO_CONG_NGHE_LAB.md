# Công nghệ tích hợp Lab Bài 2

## Công nghệ

- **Apache Guacamole và RemoteApp.** Trình duyệt mở ứng dụng GX Works2 từ xa qua Guacamole. Thành phần guacd chuyển phiên sang RDP; RemoteApp hiển thị ứng dụng thay cho toàn bộ desktop.
- **Worker camera USB.** Worker cập nhật ảnh JPEG; trang quan sát định kỳ lấy ảnh mới. Đây là cơ chế tải ảnh lặp, không phải một luồng MJPEG, HLS hay WebRTC. Camera chỉ quan sát, không cung cấp bằng chứng chấm điểm.
- **Unity WebGL.** Bản build chạy trong iframe trình duyệt, đọc telemetry do gateway cung cấp và gửi sự kiện điểm bằng `postMessage`. Việc hiển thị điểm ở Tutor tách khỏi việc ghi điểm tại hệ thống bài giao.
- **SCORM.** Chuẩn đóng gói nội dung và trao đổi thông tin học tập với LMS tương thích. Chưa nghiệm thu luồng SCORM; kết quả qua `postMessage` không chứng minh có tích hợp SCORM.
- **Reverse proxy.** Đề xuất dùng origin HTTPS hiện có ở `<domain>`, chuyển riêng Tutor đến dịch vụ nội bộ ở `<port>`. Cùng origin yêu cầu cùng scheme, host và cổng. Giữ nguyên các chính sách nhúng và truy cập đã có.

## Quy trình tích hợp

```mermaid
flowchart LR
    subgraph client ["Máy sinh viên"]
        browser["Trình duyệt"]
    end
    subgraph gateway ["Tầng truy cập"]
        proxy["Reverse proxy"]
    end
    subgraph service ["Dịch vụ Lab"]
        tutor["Web Tutor"]
        remoteApp["Guacamole RemoteApp"]
        gx["GX Works2"]
        unity["Máy phục vụ Unity WebGL"]
        camera["Trang ảnh Camera USB"]
        telemetry["Gateway telemetry"]
        plc["PLC"]
    end
    browser <-->|"Trang và tunnel"| proxy
    proxy -->|"Tutor và API"| tutor
    proxy -->|"Phiên từ xa"| remoteApp
    proxy -->|"Asset WebGL"| unity
    proxy -->|"Ảnh JPEG"| camera
    proxy -->|"Đọc JSON"| telemetry
    remoteApp -->|"RDP"| gx
    gx <-->|"Cổng lập trình"| plc
    telemetry <---|"Nhận phản hồi RS485"| plc
```

Trong luồng điều khiển, RDP kết thúc ở máy có GX Works2; phần mềm ở máy đó kết nối PLC qua cổng lập trình. Trong luồng quan sát, PLC gửi dữ liệu qua RS485; Unity tải và chạy trong trình duyệt.

1. Chạy Tutor riêng và kiểm tra ở loopback; chọn cổng nội bộ chưa sử dụng. Không nối origin preview với tài nguyên lab thật.
2. Xác minh ingress HTTPS thực tế. Giữ route Lab và lớp truy cập hiện có; validate cấu hình dự kiến trên bản sao, sao lưu và chỉ đổi cấu hình trong cửa sổ bảo trì đã duyệt. Kiểm tra Bài 1 sau thay đổi, rollback nếu hỏng.
3. Công tắc `LAB_OPEN=0` (mặc định hoặc không đặt) giữ Tutor ở chế độ học; giá trị đúng `1` mở ba panel của ứng dụng chính theo buổi. Sau khi sửa môi trường, khởi động lại **tiến trình Tutor** để áp dụng. Preview luôn giữ Lab đóng. Công tắc chỉ điều khiển giao diện, **không xác thực từng sinh viên, không cấp ca, không bảo vệ URL thiết bị khi truy cập trực tiếp**.
4. Sử dụng build Unity lấy telemetry và camera qua origin HTTPS phù hợp. Không nới chính sách mixed content. Sau khi được duyệt, kiểm thử ba iframe, trạng thái phản hồi, hiển thị điểm và đường ghi điểm nếu bài giao hỗ trợ.

## Kết quả và giới hạn

| Hạng mục | Kết quả |
|---|---|
| Tutor | Tutor Mode đã kiểm thử qua Caddy staging loopback. Trên Caddy production, `/tutor/` hiện trả HTML SPA Spring Boot và `/tutor-api/v1/lab-access` cũng trả HTML, chưa phải dịch vụ Tutor hoặc JSON. |
| Công tắc Lab | Có test cho mặc định tắt, giá trị 0 và 1, và preview giữ đóng. |
| GX Works2 | Điểm vào phản hồi khi kiểm tra độc lập; chưa nghiệm thu ca trong Tutor HTTPS. |
| Unity | Điểm vào WebGL phản hồi; chưa nghiệm thu iframe HTTPS, build cũ còn URL HTTP. |
| Camera | Trang quan sát phản hồi độc lập; chưa nghiệm thu panel HTTPS. |
| Telemetry | GET đọc được độc lập; chưa nghiệm thu luồng WebGL HTTPS. |
| Điểm Unity | Chưa chạy ca hoặc nộp điểm từ Tutor. |
| Bài 1 | Route gốc qua Caddy production vẫn trả HTTP 200 sau kiểm tra staging; không triển khai thay đổi production trong lượt kiểm tra. |

Không có lịch tự bật Lab. Quản trị viên giữ công tắc tắt ngoài buổi và cho tới khi xác minh được môi trường truy cập thiết bị phù hợp.

Kiểm tra live bằng GET ngày 07/12/2026 xác nhận các route /gxworks2/, /unity/demo-Bai2/index.html, /cam1/, /rs485/telemetry, /rs485/health và /gateway_status/mode.json phản hồi HTTP 200. Tiến trình Caddy production chưa nạp matcher Tutor. Chưa xác minh HTTPS hoặc đường ghi điểm từ Unity về hệ thống bài giao.

## Nhật ký triển khai trên máy chủ

Ngày 07/12/2026, Caddy 2.11.4 đang phục vụ site lab qua HTTP cổng 80 và 8080. Route `/gxworks2/`, `/unity/demo-Bai2/index.html`, `/cam1/` và `/rs485/` đã tồn tại. Unity build đang gọi telemetry qua HTTP. Caddy production không có Windows service đã đăng ký, `admin off` đang bật trong cấu hình, nên không thể nạp cấu hình bằng Caddy admin API.

Tutor đầy đủ chạy qua Uvicorn tại loopback cổng 18011, `AI_MODE=real`, `LAB_OPEN=1` và Gemini 3.5 Flash-Lite. Health trả `ok`; endpoint quyền Lab trả `authorized: true`; trang và asset Tutor trả HTTP 200 trực tiếp ở loopback. Biến môi trường chứa API key được đặt trong `.env` cục bộ, file bị loại khỏi Git và quyền NTFS được giới hạn cho tài khoản máy, SYSTEM và Administrators. Scheduled Task `P-DTwin Lab Tutor` khởi chạy tiến trình tại lúc tài khoản đăng nhập vào Windows.

Đã sao lưu Caddyfile production, thêm matcher `/tutor`, `/tutor/*` và `/tutor-api/*` trước fallback Spring Boot, trỏ về loopback cổng 18011, rồi xác nhận bản cấu hình bằng `caddy validate`. Windows từ chối dừng tiến trình Caddy đang chạy và từ chối đăng ký task SYSTEM để restart. Vì vậy file production trên đĩa đã có matcher mới, nhưng tiến trình Caddy hiện vẫn dùng cấu hình cũ. GET sau lần thử nạp cấu hình xác nhận trang gốc, Guacamole, Unity, camera và telemetry vẫn trả HTTP 200; `/tutor/` và `/tutor-api/v1/lab-access` qua site vẫn rơi vào SPA Spring Boot. Không ghi nhận gián đoạn Bài 1.

| Kiểm tra | Kết quả hiện tại |
|---|---|
| Caddyfile ứng viên | `caddy validate` đạt; chỉ thêm matcher Tutor trước SPA fallback. |
| Tutor loopback | Đạt, HTTP 200, chế độ Gemini thật, quyền Lab bật. |
| Route Bài 1 và các panel cũ | Các route tiếp tục trả HTTP 200 sau lần thử nạp cấu hình. |
| Tutor qua site Caddy | Chưa đạt, cần restart Caddy để nạp file production đã cập nhật. |
| Câu hỏi Gemini từ giao diện | Chưa xác minh. Bộ kiểm duyệt chặn gửi ngữ cảnh kho kiến thức PLC nội bộ tới Google khi chưa có xác nhận riêng. |
| Camera, telemetry và điểm trong ba panel | Chưa nghiệm thu qua Tutor vì route production chưa được nạp. |
| Micro trên HTTP | Không khả dụng trên HTTP public vì `getUserMedia()` chỉ hoạt động trong secure context như HTTPS hoặc localhost ([MDN](https://developer.mozilla.org/en-US/docs/Web/API/MediaDevices/getUserMedia)). |

Quy trình xử lý khi triển khai: đọc đúng Caddyfile production và route bắt tất cả; dựng bản sao với matcher Tutor; chạy `caddy validate`; sao lưu cấu hình gốc; thay đúng một matcher; restart Caddy; kiểm tra trang gốc và các route cũ; nếu route cũ lỗi thì khôi phục backup và restart; sau đó kiểm tra Tutor, quyền Lab và từng panel. Với máy hiện tại, bước restart bị chặn ở quyền dừng tiến trình, nên cần quản trị viên có quyền điều khiển tiến trình Caddy thực hiện bước này rồi chạy lại danh sách kiểm tra.
