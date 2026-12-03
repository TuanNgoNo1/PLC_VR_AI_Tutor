# PLC AI Tutor — Backend chung

Web Bài 2 V3 dùng `/tutor/`, với bài học, hỏi đáp theo mô-đun và mic. Xem [cách khởi chạy](README_START.md) và [tài liệu triển khai](DEPLOY_SERVER.md). API gốc của Unity Bài 1 tiếp tục dùng `/api/v1/`.

FastAPI dùng chung cho Unity VR Bài 1 và Web Bài 2 theo [Contract v2.1](contract/CONTRACT.md). Mặc định server chạy Mock, nên Lương (TV2) và Đạt (TV3) có thể thử tích hợp độc lập, không cần API key. Tuấn có thể bật Real trên bản local để thử BM25 và Gemini. Unity, WebGL và gateway PLC/RS-485 hiện có được giữ riêng.

## Chạy trên Windows

Mở PowerShell trong thư mục `PLC_AI_TUTOR`. Dùng Python 3.12 trở lên. Thực hiện hai lệnh đầu ở lần cài đặt, rồi chạy lệnh cuối để mở server.

```powershell
py -m venv .venv
.\.venv\Scripts\python.exe -m pip install -r server/requirements.txt
.\.venv\Scripts\python.exe -m uvicorn server.main:app --host 127.0.0.1 --port 8000
```

Giữ cửa sổ PowerShell mở khi thử API. Dừng bằng `Ctrl+C`.

- [Health](http://127.0.0.1:8000/health) trả `{"status":"ok","mode":"mock","retrieval_mode":"bm25"}`. Trường `retrieval_mode` là cấu hình dự kiến của bản Real.
- [Swagger](http://127.0.0.1:8000/docs) cho phép gửi request từ trình duyệt. Mở endpoint, bấm **Try it out**, nhập dữ liệu rồi bấm **Execute**.
- [OpenAPI JSON](http://127.0.0.1:8000/openapi.json) mô tả schema, dùng cho công cụ tích hợp.
- [Trang chat Bài 2](http://127.0.0.1:8000/tutor) thử chat tự do, ngữ cảnh và nguồn trên cùng backend.

## Bật Real trên máy Tuấn

1. Sao chép `.env.example` thành `.env` nếu chưa có. Đặt `AI_MODE=real`, giữ `RETRIEVAL_MODE=bm25` và lưu key của Tuấn vào `GEMINI_API_KEY`. Giữ `.env` cục bộ trên máy chạy backend. Có thể tạo key theo [tài liệu Google](https://aistudio.google.com/docs/api-key).
2. Khởi động lại backend. File cấu hình mẫu chọn `gemini-3.5-flash-lite` cho chat và audio. Có thể đặt `GEMINI_CHAT_MODEL` và `GEMINI_AUDIO_MODEL` theo các model có quyền sử dụng trong project Google. Xem [tài liệu Google](https://aistudio.google.com/docs/models/gemini-3.5-flash-lite).
3. Kiểm tra `/health` hiện Real và BM25. Sau đó gửi câu thật để xác nhận key, model và quota. Ví dụ hỏi “Servo driver nhận tín hiệu gì?” với `bai1` và “speedRpm khác setSpeedRpm thế nào?” với `bai2`. Thử thêm WAV có tiếng Việt rõ ở `/api/v1/transcribe`. `/health` kiểm tra cấu hình cục bộ, còn các request thực tế kiểm tra truy cập Gemini.
4. Đặt lại `AI_MODE=mock` hoặc chạy bản P1 riêng để tiếp tục thử client bất cứ lúc nào.

BM25 đọc các mục `verified` trong kho dùng chung và kho của bài đang hỏi. Khởi động lại backend sau khi sửa KB để lập chỉ mục lại. Kho hiện chỉ phủ một số nội dung đã đối chiếu từ tài liệu bàn servo và mã gateway Bài 2. Khi thiếu nguồn, backend báo thiếu căn cứ. Định dạng KB nằm trong [Contract](contract/CONTRACT.md).

Real chỉ sinh highlight khi `contract/scene_objects.json` chứa ID cảnh đã được xác nhận. Registry đi kèm vẫn là mẫu Mock. Gemini nhận câu hỏi, ngữ cảnh, lịch sử ngắn và đoạn nguồn phù hợp khi chạy Real. Console ghi mã yêu cầu, thời gian xử lý, bài và ID đoạn được lấy.

## Thử chat Mock

Trong Swagger, chọn `POST /api/v1/chat`. Ví dụ này dùng ID minh họa trong [registry Mock](contract/scene_objects.json).

```json
{
  "lesson_id": "bai1",
  "session_id": "vr-demo-001",
  "question": "mock:highlight",
  "context": {"step_id": "step_2", "object_id": "encoder"}
}
```

| Giá trị `question` | Kết quả |
| --- | --- |
| Câu hỏi thông thường | 200, câu trả lời mẫu trung tính |
| `mock:highlight` | 200, `actions=[{"type":"highlight","target_ids":["encoder"]}]` nếu `lesson_id=bai1` và ID có trong registry. Thiếu ID hoặc ID lạ trả `actions=[]`. |
| `mock:no_sources` | 200, câu báo thiếu nguồn, `sources=[]`, `actions=[]` |
| `mock:503` | 503, `{"detail":"..."}`, kèm `Retry-After: 1` |
| `mock:504` | 504, `{"detail":"..."}` |

Chat thành công luôn trả `mode="mock"` và `sources=[]`. Bài 2 luôn trả `actions=[]`. Dùng `lesson_id="bai2"` và có thể truyền `module_id`, `step_id`, `selected_text` trong `context`. `context` là tùy chọn. Mỗi phiên dùng `session_id` riêng. Server lưu tối đa 5 lượt chat thành công theo cặp bài và phiên trong RAM, dữ liệu mất khi khởi động lại.

## Thử gửi audio Mock

Trong Swagger, mở `POST /api/v1/transcribe`, chọn file [mock-sample.wav](docs/mock-sample.wav) ở trường `audio` rồi bấm **Execute**. Hoặc dùng lệnh này trong cửa sổ PowerShell khác.

```powershell
curl.exe -F "audio=@docs/mock-sample.wav;type=audio/wav" http://127.0.0.1:8000/api/v1/transcribe
```

File mẫu là WAV PCM mono 16 kHz. Mọi file hợp lệ nhận cùng kết quả `{"text":"Encoder có chức năng gì?"}`. Giới hạn mỗi file là 30 giây và 5 MB (5.000.000 byte). HTTP 413 báo vượt giới hạn, 400/422 báo dữ liệu sai. Hai câu `mock:503` và `mock:504` trả mã lỗi ngay để kiểm tra cách client xử lý.

## Kết nối và bàn giao

- **Cùng máy** dùng base URL `http://127.0.0.1:8000`. Nếu làm việc từ xa, mỗi người chạy một bản Mock local.
- **Quest 2 qua mạng LAN** chạy lệnh Uvicorn ở trên với `--host 0.0.0.0`. Trên Quest dùng `http://<IP-LAN-của-máy-chạy-backend>:8000` và thử `/health` trước. Máy chạy backend và Quest cần cùng mạng tin cậy, truy cập được cổng 8000. Cấu hình HTTP/HTTPS của app Android phù hợp môi trường thử. API Mock dành cho local hoặc LAN tin cậy.
- **Web chạy khác origin** sao chép `.env.example` thành `.env`, đặt `CORS_ORIGINS` thành origin thực tế, ví dụ `http://localhost:5173`, rồi khởi động lại backend. Ngăn cách nhiều origin bằng dấu phẩy. Giữ `.env` ở server và loại khỏi Git/gói bàn giao.
- **Lương (TV2)** nhận base URL hoặc bản Mock chạy local, Contract và file WAV mẫu để thử Unity client. Thử tải audio, hiện transcript, gửi chat với context đã chụp lúc bắt đầu hỏi, rồi xử lý lỗi và thử lại theo Contract.
- **Đạt (TV3)** nhận cùng bản Mock và registry mẫu. Dùng `mock:highlight` để thử action handler và gửi lại bảng ID thật khi đã chốt. ID `encoder` hiện là dữ liệu thử.

`server/` chứa backend, `contract/` chứa schema dùng chung và registry, `docs/` chứa file thử, `kb/` chứa các mục nguồn và `web/` chứa trang chat tối thiểu.
