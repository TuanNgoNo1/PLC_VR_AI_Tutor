# PLC AI Tutor — P1 Backend Mock

FastAPI dùng chung cho Unity VR Bài 1 và Web Bài 2 theo [Contract v2.1](contract/CONTRACT.md). Bản P1 trả phản hồi mẫu để Lương (TV2) và Đạt (TV3) thử luồng tích hợp ngay. Mock chạy local và không cần API key. Thư mục Unity, WebGL và gateway PLC/RS-485 hiện có được giữ riêng.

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

## Thử chat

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

## Thử gửi audio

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

`server/` chứa backend, `contract/` chứa schema dùng chung và registry, `docs/` chứa file thử. Các thư mục `kb/` và `web/` được tạo sẵn theo cấu trúc repo cho các milestone tiếp theo.
