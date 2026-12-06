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

Kiểm tra live bằng GET ngày 07/12/2026 xác nhận các route /gxworks2/, /unity/demo-Bai2/index.html, /cam1/, /rs485/telemetry, /rs485/health và /gateway_status/mode.json phản hồi HTTP 200. Caddy production chưa có matcher Tutor. Chưa xác minh HTTPS hoặc đường ghi điểm từ Unity về hệ thống bài giao.
