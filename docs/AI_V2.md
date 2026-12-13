# AI Tutor Bài 2 — phiên bản ai-v2 (bản chốt v2.3 cho đồ án)

## 1. Kiến trúc

```mermaid
flowchart LR
    sv["Sinh viên: gõ chữ hoặc nói"] -->|"mic"| stt["/transcribe: Gemini chép lời,<br/>chuẩn hóa D146, M2, MUL…"]
    stt --> web
    sv --> web["Web Bài 2<br/>(module, bài tập, bước GX, telemetry)"]
    web -->|"câu hỏi + session_id + context"| api["/tutor-api/v1/chat"]
    api --> mem["Trí nhớ hội thoại<br/>5 lượt gần nhất / phiên"]
    api --> ret["BM25 trên KB Bài 2<br/>+ ngữ cảnh học tập<br/>+ mượn từ khóa câu trước"]
    mem --> ret
    ret -->|"≤ 5 đoạn có nguồn"| llm["Gemini<br/>system prompt trợ giảng"]
    mem --> llm
    llm --> chk{"Có trích<br/>nguồn hợp lệ?"}
    chk -->|"có"| ans["Câu trả lời + nguồn"]
    chk -->|"không"| no["“Chưa có nguồn đủ rõ”"]
```

Luồng một câu hỏi:
1. Web gửi câu hỏi kèm `session_id` và ngữ cảnh: module đang học, bài tập, câu trả lời vừa chọn, có sai không, mức gợi ý, bước GX Works2 đang làm, telemetry (khi Lab mở).
2. Server lấy 5 lượt hỏi đáp gần nhất của phiên.
3. **Truy xuất có hội thoại:** BM25 tìm trong kho kiến thức. Câu hỏi ngắn hoặc nối tiếp ("thế còn…", "nó…", "bấm ở đâu?") được mượn thêm từ khóa của 1–2 câu trước. Nếu câu nối tiếp đã nêu địa chỉ hay tên lệnh riêng ("còn DDIV thì sao?") thì dùng chính nó. Ngữ cảnh học tập được cộng với trọng số thấp.
4. Gemini nhận câu hỏi, lịch sử, ngữ cảnh và các đoạn nguồn, trả lời theo system prompt trợ giảng.
5. Server chỉ chấp nhận câu trả lời có trích ID nguồn nằm trong các đoạn đã đưa; không có thì trả "chưa có nguồn".

## 2. Ba loại trí nhớ

| Loại | Nội dung | ai-v2 |
|---|---|---|
| Ngữ cảnh hội thoại | 5 lượt hỏi đáp gần nhất của phiên, dùng cho câu hỏi nối tiếp | Có (lưu trong RAM server, mất khi server khởi động lại) |
| Ngữ cảnh học tập | Module, bài tập, câu trả lời sai, mức gợi ý, bước GX Works2, telemetry | Có (web gửi kèm mỗi câu hỏi) |
| Trí nhớ dài hạn | Tiến độ và lịch sử qua nhiều phiên, hồ sơ năng lực | Chưa — hướng phát triển |

## 3. Những gì thay đổi so với trước

| Thành phần | File | Thay đổi |
|---|---|---|
| Kho kiến thức | `kb/bai2/giao-trinh.md` | +12 đoạn: nút HMI ↔ ô nhớ, 5 đoạn lệnh theo khuôn (MUL, DDIV, DMOV/MOV, DPLSY, SET/RST/OUT), vòng quét, 4 đoạn GX Works2 (dự án và Build; COM3 và Connection Test; Write và Monitor; Modify Value), trình tự hai Test |
| Truy xuất | `server/retrieval.py`, `server/main.py` | Mượn từ khóa câu trước cho câu nối tiếp; dùng `module_title`, `exercise_id`, `gx_step`, `gx_where` làm ngữ cảnh |
| System prompt | `server/real_tutor.py` | Vai trò trợ giảng Bài 2; sai thì gợi ý chưa đưa đáp án; khuôn giải thích lệnh 5 phần; dùng bước GX; quy tắc an toàn |
| Giọng nói | `server/gemini.py` | Chuẩn hóa thuật ngữ: "đê một trăm bốn sáu" → D146, "em hai" → M2, tên lệnh viết hoa |
| Kiểm thử | `tests/test_conversational.py`, `tools/eval_retrieval.py`, `tools/eval_answers.py` | Test tự động; bảng truy xuất `docs/EVAL.md`; kiểm thử câu trả lời với Gemini thật `docs/EVAL_AI.md` |

Không đổi: API, giao diện, Gemini model, BM25, microphone, Bài 1.

## 4. Kết quả kiểm thử

- Test tự động: `python -m pytest -q` (32 test, gồm 19 test gốc, test Lab, test hội thoại nối tiếp và test hồi quy cho các lỗi đã ghi nhận).
- Truy xuất (offline, `docs/EVAL.md`): Bài 2 44 câu, tìm đúng đoạn trong top-5 44/44. Câu hỏi nối tiếp: top-1 tăng từ 3/7 (chỉ dùng câu hiện tại) lên 6/7 (mượn từ khóa câu trước).
- Câu trả lời (Gemini thật): kiểm thử thủ công trên giao diện theo `docs/KICH_BAN_TEST_AI.md` (5 nhóm, 24 ca; kết quả lần 1 và test lại có trong file). Bản tự động `python tools/eval_answers.py --base http://127.0.0.1:18011` (23 tình huống) sinh `docs/EVAL_AI.md` khi chạy trên máy có key; **chưa chạy cho bản v2.3**.

Tiêu chí nghiệm thu: test tự động đạt hết; nhóm kiến thức + GX ≥ 8/10; hỏi nối tiếp ≥ 4/5; nhóm sai và gợi ý ≥ 2/3; ngoài phạm vi không bịa (3/3); mic nhận đúng các thuật ngữ thử.

## 5. Bốn kịch bản trình diễn

1. **Giải thích lệnh:** hỏi "Giải thích lệnh DDIV D150 K60 D128". Kỳ vọng đủ 5 phần: tên đầy đủ (Divide, 32 bit), chức năng chia nguyên, toán hạng, step 158 trong MAIN, liên quan D150 và D100. Có nguồn B2-INS-002.
2. **Hỏi nối tiếp:** "Lệnh DPLSY trong MAIN là gì?" → "nó có mấy toán hạng?" → "nếu D110 bằng 0 thì sao?". AI hiểu "nó" là DPLSY, không bắt nhắc lại.
3. **Làm sai rồi nhờ AI:** module Tốc độ, chọn sai câu dự đoán, bấm "Hỏi AI vì sao lựa chọn này chưa đúng". Kỳ vọng AI chỉ ra chỗ nhầm (quên chia 60) và gợi ý, không nói ngay 833.
4. **Địa chỉ trong MAIN:** "D146 dùng ở step nào, giá trị bao nhiêu khi làm Test 1?". Kỳ vọng: RPM đặt, step 151 (MUL D146 K5000 D150), Test 1 đặt 10. Thêm câu bẫy "D999 dùng làm gì?" → AI nói không có trong nguồn.

## 6. Câu hỏi hội đồng hay hỏi

- **RAG là gì?** Trước khi trả lời, hệ thống tìm các đoạn tài liệu liên quan trong kho kiến thức rồi đưa cho mô hình; mô hình chỉ trả lời dựa trên các đoạn đó và phải trích nguồn.
- **Vì sao BM25 mà không dùng Vector DB?** Kho kiến thức hẹp (khoảng 30 đoạn Bài 2), câu hỏi chứa nhiều mã chính xác (D146, DDIV, M8029) mà tìm theo từ khóa làm rất tốt; nhanh, không cần thêm hạ tầng, dễ kiểm thử. Vector DB để hướng phát triển khi kho lớn.
- **Conversational RAG ở đây là gì?** Truy xuất có xét hội thoại: câu nối tiếp mượn từ khóa câu trước để tìm đúng tài liệu, và mô hình nhận 5 lượt gần nhất để hiểu ý.
- **Làm sao không bịa địa chỉ PLC?** Kho kiến thức chỉ gồm đoạn đã đối chiếu với MAIN và có nguồn; server loại câu trả lời không trích nguồn hợp lệ; system prompt cấm dùng địa chỉ không có trong nguồn.
- **AI biết sinh viên đang làm gì bằng cách nào?** Web gửi kèm module, bài tập, câu trả lời vừa chọn, mức gợi ý, bước GX Works2 và telemetry. AI không tự nhìn được màn hình GX Works2.
- **Hạn chế?** Trí nhớ hội thoại nằm trong RAM; chưa có trí nhớ dài hạn; mic cần HTTPS; chưa đọc điểm Unity khi Lab chưa nối; đánh giá câu trả lời chấm bằng từ khóa, cần người đọc lại.

## 7. Hướng phát triển

Lưu lịch sử bền (SQLite) và tóm tắt hội thoại dài; hồ sơ năng lực theo sinh viên để điều chỉnh độ khó; AI đọc điểm và số đo Unity để giải thích vì sao trượt Test; tìm kiếm lai BM25 + embedding; trang thống kê câu hỏi cho giảng viên; kiểm thử với sinh viên thật.
