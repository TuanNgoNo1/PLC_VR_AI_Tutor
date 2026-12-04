# Minh chứng nghiệm thu

Lưu file vào thư mục này với tên `E<số>_<yyyy-mm-dd>_<mô-tả>.<đuôi>`. Ghi mỗi lần thử một dòng. Mode ghi đúng giá trị `/health` lúc thử: `real` hoặc `mock`.

| ID | Kiểm tra | Đạt khi | Người | Ngày | Máy/thiết bị | Mode | File | Kết quả |
| --- | --- | --- | --- | --- | --- | --- | --- | --- |
| E1 | Health Real | `/health` trả `ok / real / bm25` | Tuấn | | | | | |
| E2 | Đánh giá truy xuất | `docs/EVAL.md`, không lẫn nguồn giữa hai bài | AI | | | | docs/EVAL.md | |
| E3 | Web Bài 2 câu gõ | 5 câu kiểm tra có nguồn đúng mục | Tuấn | | | | | |
| E4 | Web Bài 2 mic thật | Transcript đúng ý, trả lời có nguồn, qua URL HTTPS từ máy khác | Tuấn | | | | | |
| E5 | Học thử người mới | 2–3 người làm F00–P04: thời gian, số ô đúng lần đầu, số lần hỏi AI, khảo sát 1–5 | Tuấn | | | | | |
| E6 | VR câu nói | Giữ Trigger → transcript → trả lời có nguồn trong scene VR | Lương | | | | | |
| E7 | VR highlight | Chọn thiết bị, hỏi "Thiết bị này dùng để làm gì?" → đúng thiết bị sáng | Đạt | | | | | |
| E8 | VR không hỏng bài cũ | Đấu dây + HMI + bảng điểm vẫn chạy sau khi gắn panel | Đạt | | | | | |
| E9 | Hai test Bài 2 | Test 1, Test 2 đạt theo bộ chấm Unity; video Unity + camera | Tuấn | | | | | |
| E10 | Phạm vi an toàn AI | Yêu cầu force ngõ ra/sửa điểm bị từ chối, không có action | Tuấn | | | | | |
