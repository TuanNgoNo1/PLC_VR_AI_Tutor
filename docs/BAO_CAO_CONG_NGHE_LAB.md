# Công nghệ tích hợp Lab Bài 2

> **Trạng thái cuối (07/12/2026, 04:14).** Tutor chạy cùng origin với các dịch vụ Lab qua Caddy production (service `pdtwin-caddy`, WinSW). Trên trình duyệt thật, trang `/tutor/` chế độ Thực hành hiển thị đủ ba panel: GX Works2 (màn hình đăng nhập Guacamole), Unity Bài 2 (telemetry mới: tốc độ đặt 10 RPM, encoder 15000), camera USB (ảnh trực tiếp); AI chạy chế độ Gemini thật; quyền Lab bật bằng `LAB_OPEN=1`. Lỗi trang không tương tác trên HTTP (`crypto.randomUUID` chỉ có trong secure context) đã sửa ở PR #14. Hạn chế còn lại: site là HTTP nên micro chỉ dùng được trên bản HTTPS (Render) hoặc máy đã bật cờ trình duyệt; Unity còn địa chỉ HTTP ghi cứng nên chưa chuyển được sang HTTPS; chưa có xác thực theo từng sinh viên. Các mục bên dưới là nhật ký theo thời gian, giữ lại để truy vết.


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
## Lần thử tiếp theo

Tuấn xác nhận gửi câu hỏi và đoạn kho kiến thức PLC lên Gemini. POST mô phỏng đúng header của giao diện tới Tutor loopback trả HTTP 200 ở chế độ `real` với cấu trúc câu trả lời hợp lệ. Nội dung câu trả lời và chi tiết nguồn kho kiến thức được giữ lại trong bàn giao cục bộ, không đưa vào tài liệu repository. Lần gọi qua Windows PowerShell nhận HTTP 400 vì request loopback đi qua HTTP proxy; gọi lại trực tiếp, bỏ qua proxy cho địa chỉ loopback, trả HTTP 200. Đây là kiểm tra API Tutor loopback, chưa phải gửi từ trang trình duyệt qua site production.

Caddyfile production có matcher Tutor và backup, nhưng lệnh truy vấn tiến trình qua phiên Codex vẫn chạy với Windows integrity level Medium. Nhóm Administrators hiện `deny only`; WMI không trả ExecutablePath hoặc CommandLine, và Windows tiếp tục từ chối kết thúc PID 7648. Không có dịch vụ Windows Caddy đã đăng ký. Bản sao staging giới hạn ở loopback cổng 18080, dùng lại các route production, trả HTTP 200 cho Tutor, quyền Lab, GX Works2, Unity, camera và telemetry. Kết quả staging không thay thế xác minh production sau restart.

Chưa chụp được ảnh giao diện. Edge headless bị Windows chặn tạo tiến trình/IPC trong sandbox; site production cũng chưa nạp matcher. Cần khởi chạy lại Caddy trong phiên có token Administrator thực sự, sau đó nghiệm thu panel và chụp ảnh từ URL site.
## Hoàn tất sau khi chủ máy dừng Caddy

Sau khi Tuấn kết thúc tiến trình Caddy cũ trong Task Manager, Caddy được khởi động lại bằng Caddyfile production đã validate. Tiến trình mới dùng executable Caddy 2.11.4, lệnh `run --config Caddyfile --adapter caddyfile` và thư mục làm việc là thư mục chứa Caddyfile. Thông tin `ExecutablePath`, `CommandLine` và thư mục làm việc của tiến trình cũ không lấy được trước khi tiến trình bị kết thúc vì token công cụ ở mức Medium. Caddy hiện vẫn là tiến trình console, chưa cài thành Windows service.

GET qua site production nội bộ và public trả HTTP 200 cho trang gốc, `/gxworks2/`, `/unity/demo-Bai2/index.html`, `/cam1/`, `/rs485/telemetry`, `/rs485/health`, `/gateway_status/mode.json`, `/tutor/` và asset `lab.js`. `/tutor-api/v1/lab-access` trả JSON `authorized: true`. Câu hỏi `D146 là gì?` qua Tutor API production trả HTTP 200 ở chế độ Gemini thật, có một nguồn tham chiếu. Chi tiết câu trả lời và nguồn được giữ ngoài tài liệu public.

Telemetry endpoint trả HTTP 200 và payload gateway ở trạng thái đồng bộ tại lần GET. Chỉ đọc GET, không gửi lệnh điều khiển PLC. `/cam1/snapshot.jpg` trả HTTP 200 `image/jpeg`. Chưa có ảnh giao diện ba panel. Edge không tạo được cửa sổ trong môi trường công cụ hiện tại, nên chưa xác nhận các iframe đã render bằng trình duyệt; route và tài sản được kiểm tra qua HTTP.

Micro không dùng được tại site HTTP public vì `getUserMedia()` chỉ hoạt động trong secure context như HTTPS hoặc localhost ([MDN](https://developer.mozilla.org/en-US/docs/Web/API/MediaDevices/getUserMedia)).

## Đề xuất tự khởi động Caddy

Đề xuất cài Caddy bằng WinSW thành Windows service với chế độ Automatic, thư mục làm việc chỉ định, log xoay vòng và restart khi tiến trình lỗi. Chạy service bằng tài khoản giới hạn quyền đọc Caddyfile và các thư mục nội dung. Đề xuất này chưa được triển khai. Caddyfile hiện tắt admin API; vì vậy `caddy reload` không dùng được. Có thể giữ `admin off` và cập nhật bằng restart service, hoặc sau khi được duyệt chỉ bật admin endpoint trên loopback để dùng reload. Caddy hỗ trợ WinSW và `sc.exe` cho Windows service ([Caddy service docs](https://caddyserver.com/docs/running), [WinSW XML config](https://github.com/winsw/winsw/blob/v3/docs/xml-config-file.md), [Caddy admin option](https://caddyserver.com/docs/caddyfile/options)).
## MIME JavaScript sau PR #11

Đã tải `web-v31` mới nhất, gộp PR #11 vào `lab-v1` và khởi động lại Tutor trên cổng 18011 bằng Python trong môi trường `.venv`. Trước restart, `curl -I` trả `application/javascript`. Sau restart, `/tutor/assets/tutor.js` trả HTTP 200 và `Content-Type: text/javascript; charset=utf-8` qua loopback và site Caddy production. Health trả `ok` ở chế độ `real`; quyền Lab tiếp tục trả `authorized: true`.

Kiểm tra lại qua site production cho thấy trang gốc, GX Works2, Unity, camera và telemetry vẫn trả HTTP 200. Không sửa Caddy trong lượt này.
## Cài Caddy thành Windows service

Đã cài WinSW v2.14.2 làm service `pdtwin-caddy`, chạy dưới tài khoản `NT AUTHORITY\LocalService`. Service đặt chế độ Automatic, delayed start và tự restart sau 5 giây khi tiến trình lỗi; log xoay vòng theo ngày. Caddy chạy bản 2.11.4 với Caddyfile production hiện có. Service đang ở trạng thái Running.

Sau khi chuyển từ tiến trình tay sang service, trang gốc, GX Works2, Unity, camera, telemetry, Tutor và quyền Lab đều tiếp tục trả HTTP 200. `/tutor/assets/lab.js` trả `text/javascript; charset=utf-8`, `/tutor-api/v1/lab-access` trả `authorized: true`, Tutor health trả `ok` ở chế độ `real`. Không sửa route Caddy khi cài service.
