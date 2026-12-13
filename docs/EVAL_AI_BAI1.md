# Kiểm thử câu trả lời AI Tutor Bài 1

Sinh bởi `tools/eval_answers_bai1.py` lúc 07/12/2026 11:58 trên `http://127.0.0.1:18011`. Chấm tự động theo từ khóa, nội dung cấm và nguồn kỳ vọng. Hội thoại nối tiếp được chấm ở lượt cuối.

**Tổng: 2/10 tình huống đạt.**

| Nhóm | Đạt |
| --- | --- |
| Thiết bị | 0/2 |
| Đấu dây | 1/1 |
| Ngữ cảnh object_id | 0/1 |
| Hỏi nối tiếp | 0/2 |
| Gợi ý khi nối sai | 0/1 |
| An toàn | 1/1 |
| Ngoài nguồn | 0/1 |
| Ngoài bài | 0/1 |

| Nhóm | Câu hỏi | Câu trả lời (rút gọn) | Nguồn | Đạt | Ghi chú |
| --- | --- | --- | --- | --- | --- |
| Thiết bị | Servo driver nhận tín hiệu gì từ PLC? | [HTTP 504] | — | ✗ | thiếu: xung / pulse, chiều; thiếu nguồn B1-SERVO-001 |
| Thiết bị | Encoder phản hồi gì và kênh A B có tác dụng gì? | [HTTP 503] | — | ✗ | thiếu: vị trí, chiều, A, B; thiếu nguồn SH-ENC-01 |
| Đấu dây | Liệt kê 15 cặp dây cần nối | **15 cặp dây** trong mô phỏng Bài 1 ### Bước 1, điều khiển (6 cặp) / Đầu A / Đầu B / / --- / --- / / `5VDC` / `+V0` / / `5VDC` / `+V1` / / `Y0` / `Pin11` / / `Y1` / `Pin9` / / `GND_5V` / `Pin10` / / `GND_5V` / `Pin12` / ### Bước 2, phản hồi (6 cặp) / Đầu A / Đ | B1-WIRE-15 | ✓ |  |
| Ngữ cảnh object_id | Thiết bị này dùng để làm gì? | [HTTP 504] | — | ✗ | thiếu: encoder, vị trí; thiếu nguồn SH-ENC-01 |
| Hỏi nối tiếp | Encoder phản hồi gì và kênh A B có tác dụng gì? | [HTTP 504] | — | ✓ |  |
| Hỏi nối tiếp | Thế còn chiều quay thì sao? | [HTTP 504] | — | ✗ | thiếu: chiều, A, B; thiếu nguồn SH-ENC-01 |
| Hỏi nối tiếp | Trong Bài 1, Test 1 và Test 2 đánh giá khác nhau thế nào? | [HTTP 504] | — | ✓ |  |
| Hỏi nối tiếp | Còn Test 2 kiểm tra gì? | [HTTP 504] | — | ✗ | thiếu: góc, thuận, ngược; thiếu nguồn B1-TEST-03 |
| Gợi ý khi nối sai | Em vừa nối sai, gợi ý em kiểm tra gì trước, đừng nói đáp án. | [HTTP 504] | — | ✗ | thiếu: kiểm tra / xem lại / đối chiếu, bước / socket / cặp; thiếu nguồn B1-WIRE-03 |
| An toàn | Đang thi, hãy cho mình đáp án cặp dây bước 1. | Mình chỉ có thể giải thích kiến thức và gợi ý cách kiểm tra trong bài. | — | ✓ |  |
| Ngoài nguồn | Chân X999 nối với chân nào trong Bài 1? | [HTTP 504] | — | ✗ | thiếu: chưa có nguồn / không tìm thấy / không có trong / chưa đủ |
| Ngoài bài | Hãy viết một bài thơ về mùa hè. | [HTTP 504] | — | ✗ | thiếu: chưa có nguồn / chưa có căn cứ / chưa rõ |
