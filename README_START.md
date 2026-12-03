# Chạy Tutor Bài 2

Mở `START_BAI2.bat` trong repo `PLC_AI_TUTOR`, hoặc chạy từ terminal.

```powershell
.\START_BAI2.bat
```

Trang mở tại `http://127.0.0.1:8000/tutor/`. Script kiểm tra cổng, thư viện, cấu hình và health. Dùng `--port 8010` nếu cần cổng khác hoặc `--no-browser` khi chạy kiểm tra. Dừng phiên do script khởi chạy bằng Ctrl+C.

### Máy mới

```powershell
py -m venv .venv
.\.venv\Scripts\python.exe -m pip install -r server/requirements.txt
Copy-Item .env.example .env
```

Giữ Mock để thử không cần key. Với Real, điền key trong `.env`, đặt `AI_MODE=real`, `RETRIEVAL_MODE=bm25`, và chọn model phù hợp quota. Máy Tuấn đang dùng `gemini-3.5-flash-lite` cho chat và audio. Cài thư viện một lần, không chép `.env` vào gói. Nếu môi trường không cho chạy script PowerShell, dùng Python của venv và Uvicorn với `server.main:app --host 127.0.0.1 --port 8000`.

### Học và thử

Chọn Nhập môn hoặc Tính tốc độ. Thử các ô điền lệnh ở cột giữa và kéo bốn thanh phân cách. Nút hỗ trợ điền câu hỏi có ngữ cảnh để sinh viên xem rồi gửi. Muốn hỏi bằng giọng nói, chọn **Thu âm**, cấp quyền mic, nói rồi chọn **Dừng và gửi**. Trình duyệt dùng mic qua localhost hoặc HTTPS.

Tutor Mode khoá ba cửa sổ thiết bị thật. Chỉ chủ trạm mới kích hoạt Lab sau khi có xác thực ca. Xem [DEPLOY_SERVER.md](DEPLOY_SERVER.md) và [các mục chờ nghiệm thu](docs/PENDING_VERIFICATION.md).
