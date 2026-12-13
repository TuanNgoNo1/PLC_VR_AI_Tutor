# Khó khăn gặp phải và cách xử lý — Web Bài 2 và AI Tutor

Tài liệu ghi lại các vấn đề thực tế gặp trong quá trình xây dựng, triển khai và kiểm thử Web Bài 2 (P-DTwin), theo cấu trúc: **hiện tượng → nguyên nhân → cách xử lý → kết quả và bài học**. Dùng cho mục "Khó khăn và giải pháp" của báo cáo và để trả lời hội đồng.

## 1. Xung đột HTTP và HTTPS: không có cùng lúc ba panel Lab và micro

**Hiện tượng.** Có hai bản web: bản trên Render (HTTPS) dùng được micro nhưng không hiển thị được GX Works2, Unity, Camera; bản trên máy chủ phòng lab (`http://<máy chủ>:8080/tutor/`) hiển thị đủ ba panel nhưng micro không hoạt động.

**Nguyên nhân.** Hai quy tắc bảo mật của trình duyệt:
- **Secure context:** một số API chỉ có khi trang chạy trên HTTPS hoặc `localhost`, trong đó có `navigator.mediaDevices.getUserMedia()` (micro) và `crypto.randomUUID()`. Trang HTTP không có các API này.
- **Mixed content:** trang HTTPS không được nhúng iframe hay gọi dữ liệu từ địa chỉ HTTP. Các dịch vụ Lab trên máy chủ (Guacamole, Unity WebGL, camera, telemetry RS485) đang chạy HTTP, nên trang Render (HTTPS) không nhúng được. Ngoài ra các dịch vụ này chỉ có trên máy chủ phòng lab, Render không truy cập tới.
- Thêm một ràng buộc: bản build Unity Bài 2 **ghi cứng** địa chỉ `http://<IP>:8080` để lấy telemetry, ảnh camera và gửi lệnh (`PLCController_v2.cs`, `MjpegStreamer.cs`). Nếu chuyển trang sang HTTPS mà không build lại Unity, trình duyệt chặn các lời gọi này: mô hình 3D đứng yên và bộ chấm điểm không có dữ liệu.

**Cách xử lý.**
1. Đặt Tutor **cùng origin** với các dịch vụ Lab: thêm route `/tutor`, `/tutor/*`, `/tutor-api/*` vào Caddy trên máy chủ, đặt **trước** route bắt-tất-cả của ứng dụng Spring Boot. Nhờ cùng origin, iframe, telemetry và `postMessage` điểm Unity hoạt động mà không cần nới chính sách bảo mật.
2. Phân vai hai bản: Render dùng để tự học và dùng micro; bản máy chủ dùng cho buổi thực hành trên trạm.
3. Với máy trình diễn, bật cờ trình duyệt để coi địa chỉ máy chủ là "an toàn" (mục 1.1). Một trang có đủ ba panel, AI và micro.
4. Giải pháp lâu dài: sửa Unity lấy địa chỉ theo origin của trang (`Application.absoluteURL`), build lại WebGL, rồi cấp HTTPS cho máy chủ (tên miền + chứng chỉ do Caddy tự cấp, hoặc Cloudflare Tunnel).

**Kết quả và bài học.** Bản máy chủ chạy đủ ba panel (GX Works2 qua Guacamole, Unity có telemetry mới, camera USB), AI chat hoạt động. Bài học: với hệ thống nhúng nhiều dịch vụ, phải chọn kiến trúc **cùng origin + HTTPS từ đầu**, và không ghi cứng địa chỉ máy chủ trong client.

### 1.1. Cách bật micro trên trang HTTP cho máy trình diễn

Chỉ áp dụng trên máy được cấu hình, không ảnh hưởng người dùng khác:
1. Mở `chrome://flags/#unsafely-treat-insecure-origin-as-secure` (Edge: `edge://flags/#unsafely-treat-insecure-origin-as-secure`).
2. Chọn **Enabled**, nhập `http://<máy chủ>:8080` vào ô danh sách.
3. Bấm **Relaunch**, mở lại `http://<máy chủ>:8080/tutor/`.

Đây là giải pháp tạm cho môi trường trình diễn, không dùng thay HTTPS cho người dùng thật.

## 2. Trang Lab hiện khung nhưng không bấm được gì

**Hiện tượng.** Trên bản máy chủ (HTTP), giao diện hiện đúng màu và khung nhưng phần Học trống, nút AI kẹt ở "Đang kiểm tra AI", Lab báo "chờ cấp quyền". Bản Render cùng mã nguồn vẫn chạy tốt.

**Nguyên nhân.** Console trình duyệt báo `Uncaught TypeError: crypto.randomUUID is not a function` ở dòng tạo mã phiên hội thoại. `crypto.randomUUID()` chỉ có trong secure context (mục 1), nên trên HTTP script chính dừng ngay khi tải và toàn bộ phần tương tác không khởi động.

**Cách xử lý.** Dùng `randomUUID` nếu có, nếu không thì tạo mã phiên từ `crypto.getRandomValues()` (có trên cả HTTP). Kiểm thử bằng cách giả lập trình duyệt không có `randomUUID`: trang tải đủ 7 module, không lỗi.

**Bài học.** Trước đó nhóm đoán nguyên nhân là Windows trả sai kiểu MIME cho file `.js` và đã thêm bản sửa phòng ngừa; kiểm tra thực tế cho thấy MIME vẫn đúng. Bài học: **đọc Console trình duyệt trước khi đoán**, và kiểm thử ở đúng môi trường triển khai (HTTP) chứ không chỉ môi trường phát triển (HTTPS).

## 3. Trình duyệt dùng bản cũ sau khi cập nhật

**Hiện tượng.** Sau khi gộp bản giao diện mới, trình duyệt của người dùng hiển thị trang vỡ bố cục: HTML mới nhưng CSS/JS cũ.

**Nguyên nhân.** Trình duyệt giữ CSS/JS trong bộ nhớ đệm theo tên file, không biết file đã đổi.

**Cách xử lý.** Gắn số phiên bản vào đường dẫn tài nguyên (`tutor.js?v=9`, `course.css?v=9`…) và tăng số mỗi lần đổi giao diện. Khóa lưu tiến độ và bố cục trong trình duyệt cũng có phiên bản để không dùng dữ liệu cũ không tương thích.

## 4. Route của Tutor bị ứng dụng có sẵn "nuốt" mất

**Hiện tượng.** Sau khi thêm Tutor vào máy chủ, `/tutor/` và `/tutor-api/v1/lab-access` trả về trang HTML của ứng dụng Spring Boot thay vì Tutor.

**Nguyên nhân.** Caddy production có route bắt-tất-cả (SPA fallback) cho ứng dụng P-DTwin; thêm route mới **sau** route này thì không bao giờ được dùng. Thêm vào đó, Caddy chạy với `admin off` nên không nạp lại cấu hình nóng được, mà tiến trình Caddy lại chạy tay, không phải service, nên tài khoản thường không có quyền dừng và chạy lại.

**Cách xử lý.** Đặt matcher Tutor **trước** fallback; kiểm tra cấu hình bằng `caddy validate` trên bản sao; sao lưu Caddyfile gốc; khởi động lại Caddy bằng quyền quản trị vào lúc không có ca thực hành; kiểm tra lại toàn bộ route Bài 1 ngay sau đó, sẵn sàng khôi phục bản sao lưu. Sau đó cài Caddy thành Windows service (WinSW: tự chạy khi máy khởi động, tự khởi động lại khi lỗi).

**Kết quả.** Trang gốc, GX Works2, Unity, camera, telemetry và Tutor đều trả HTTP 200; Bài 1 không bị gián đoạn.

## 5. Một cổng COM, hai phần mềm

**Hiện tượng/nguy cơ.** Bài 1 dùng gateway giữ COM3 để HMI điều khiển PLC; Bài 2 cần GX Works2 kết nối PLC cũng qua COM3.

**Nguyên nhân.** Một cổng nối tiếp chỉ mở được bởi một chương trình tại một thời điểm.

**Cách xử lý.** Tách vai trò: COM3 cho lập trình/giám sát (gateway nhả cổng trước khi GX Works2 kết nối), COM5 (RS485) cho dữ liệu phản hồi tới Unity. Giáo trình hướng dẫn sinh viên kiểm tra trạng thái nhả cổng trước bước Connection Test, và AI Tutor có kiến thức xử lý khi Connection Test báo lỗi.

## 6. Giáo trình quá dài cho người mới

**Hiện tượng.** Bản đầu có 7 module, 33 bài tập bắt buộc, ước tính 60–80 phút; lặp lại kiến thức Bài 1 và thiếu đúng phần sinh viên phải làm trên trạm.

**Nguyên nhân.** Thiết kế theo độ đầy đủ kỹ thuật thay vì theo người học (đã làm Bài 1 trên VR, chưa biết Ladder) và thời lượng mục tiêu (15–20 phút).

**Cách xử lý.** Đóng vai sinh viên và hội đồng để rà lại; phát hiện mỗi nút HMI Bài 1 chính là một bit/thanh ghi trong MAIN và dùng làm cầu nối. Rút còn 9 bài tập bắt buộc, chuyển phần nâng cao vào mục "Tìm hiểu thêm", thêm module "GX Works2 từng bước" (12 bước, ảnh khoanh đỏ đánh số) và "Chạy Test 1 và Test 2".

## 7. AI Tutor trả lời máy móc hoặc sai ngữ cảnh

| Hiện tượng | Nguyên nhân | Cách xử lý |
|---|---|---|
| Hỏi về GX Works2, AI trả "chưa có nguồn" | Kho kiến thức thiếu đúng phần giáo trình mới | Bổ sung 12 đoạn kiến thức có nguồn (lệnh theo khuôn 5 phần, GX Works2, hai Test) |
| Câu nối tiếp ("nó có mấy toán hạng?") tìm sai tài liệu | BM25 chỉ dùng câu hiện tại | Câu ngắn/nối tiếp mượn từ khóa 1–2 câu trước; top-1 tăng từ 3/7 lên 6/7 |
| AI gán chức năng cho M18, M20 (không có trong MAIN) | Mô hình tự suy đoán khi thiếu nguồn | Prompt cấm đoán; server trả lời từ chối nêu rõ địa chỉ không có trong MAIN |
| "Trình bày dễ theo dõi hơn" → "chưa có nguồn", hoặc viết lại nhầm chủ đề | Câu yêu cầu trình bày lại không chứa từ khóa; mô hình chọn nhầm câu trả lời cũ | Nhận diện câu trình bày lại, truy xuất theo câu có nội dung gần nhất, server chỉ định rõ câu trả lời cần viết lại |
| Danh sách có M2 hai lần, AI thay mục lặp bằng M8 | Mô hình "tránh trùng" bằng cách thêm mục | Prompt: mục lặp ghi một lần, không thêm mục người học không hỏi |

Quy trình xử lý: **test theo kịch bản → ghi lỗi → tìm nguyên nhân → sửa → thêm test hồi quy → test lại** (chi tiết và số liệu trong `KICH_BAN_TEST_AI.md`).

## 8. Tài liệu nguồn mâu thuẫn nhau

**Hiện tượng.** Hướng dẫn trong Unity, báo cáo và chương trình MAIN ghi khác nhau ở một số điểm: M3 ("giữ ON để đếm encoder" trong khi MAIN dùng tiếp điểm thường đóng), 416 hay 417 Hz, M17 là "dừng khẩn cấp" hay dừng theo logic, nhãn `D146_angleSet` trong gateway.

**Cách xử lý.** Giáo trình và kho kiến thức AI lấy **chương trình MAIN gốc** làm căn cứ duy nhất; điểm chưa kiểm chứng trên trạm (M3) không đưa vào giáo trình; các điểm còn lại chuyển cho thành viên phụ trách Unity sửa.

## 9. An toàn và bảo mật khi mở Lab ra Internet

**Vấn đề.** Hệ thống chưa có cơ chế xác thực theo từng sinh viên hoặc theo ca.

**Cách xử lý trong phạm vi đồ án.** Công tắc `LAB_OPEN` (mặc định tắt) để giảng viên bật Lab theo buổi; bản preview luôn đóng Lab; API key chỉ nằm trong `.env` cục bộ được Git bỏ qua; báo cáo kỹ thuật công khai đã che IP, đường dẫn và tài khoản; mọi thay đổi máy chủ đều có sao lưu và cách khôi phục. Xác thực theo ca và HTTPS là hướng phát triển.

## 10. Phối hợp nhiều máy và nhiều người

**Vấn đề.** Máy chủ phòng lab không đẩy được mã lên GitHub; mỗi lần cập nhật phải nhắn người trên máy chủ kéo mã và khởi động lại.

**Cách xử lý.** Máy chủ xuất bản vá (`git format-patch`), đã rà thông tin nhạy cảm, để đẩy lên từ máy khác; mọi thay đổi đi qua Pull Request để trưởng nhóm duyệt; đề xuất tác vụ tự cập nhật mỗi 5 phút (kéo mã, chạy test, chỉ khởi động lại khi test đạt).

## 11. Tích hợp AI Bài 1 vào backend chung

| Hiện tượng | Nguyên nhân | Cách xử lý | Kết quả đã kiểm tra |
| --- | --- | --- | --- |
| Bản trợ giảng riêng của Unity và backend chung có route chat khác nhau; wrapper chung trước đó trả 403 cho `lesson_id=bai1` | Backend riêng trong `PLC_AI_TUTOR` dùng `/api/v1/chat`; backend chung dùng `/tutor-api/v1/chat`, nhưng wrapper chỉ cho qua Bài 2 dù handler nội bộ có xử lý Bài 1 | Giữ route và schema của backend chung. Cho wrapper nhận các lesson đã có trong schema và giữ kiểm tra header. Chuyển kiến thức, quy tắc và context Bài 1 sang handler chung | Route Bài 1 trả được trong test contract. Toàn bộ 35 test đạt |
| Scene gửi ID như `rotor_encoder`, trong khi ID đó không mô tả loại thiết bị cho BM25 | Mã object được tối ưu cho Unity, không phải từ khóa kiến thức | Tra nhãn từ registry scene để bổ sung vào truy xuất. Chỉ server quyết định highlight với ID hợp lệ và thiết bị đang chọn | Test xác nhận context object được gửi tới prompt và Bài 2 không nhận action của Bài 1 |
| Snapshot có thể cũ hoặc thiếu trường khi người học hỏi điểm, bước, dây hay PLC hiện tại | Dữ liệu trạng thái được Unity gửi theo từng phiên và có thể mất kết nối | Kiểm tra schema, timestamp và tuổi snapshot trước khi trả lời trạng thái. Khi không hợp lệ, nói rõ chưa có trạng thái mới | Quy tắc `current_data` giới hạn snapshot hợp lệ. Test trạng thái Bài 1 đạt |
| Người học yêu cầu toàn bộ dây hoặc hỏi chân thiết bị thật từ mapping scene | Bảng dây của Unity mô tả đầu nối trong mô phỏng, không đại diện mọi model phần cứng | Chỉ dựng bảng khi đoạn `B1-WIRE-15` có đủ ba bước và 15 cặp. Prompt nhắc giới hạn mô phỏng và yêu cầu đối chiếu manual cho thiết bị thật | Bảng trả đúng 15 cặp có nguồn. Eval sau tích hợp đạt top-5 19/19 và không lẫn KB hai bài |

Lịch sử câu hỏi nối tiếp được dùng cho cả hai bài trong phạm vi session hiện có. Sau tích hợp, Bài 1 đạt 19/19 top-5; Bài 2 giữ 44/44 top-5 như trước thay đổi. Bộ Gemini thật được chạy với key nhưng nhận HTTP 503/504 ở 8/10 tình huống, nên cần chạy lại trước khi kết luận chất lượng câu trả lời. `docs/BAI1_AI.md` có thêm chi tiết kiến trúc và giới hạn đánh giá.
