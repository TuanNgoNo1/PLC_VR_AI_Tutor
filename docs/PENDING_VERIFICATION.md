# Các mục cần nghiệm thu (cập nhật 07/12/2026)

| Mục | Trạng thái | Cần làm |
| --- | --- | --- |
| Ba panel Lab qua Tutor (GX Works2, Unity, camera, telemetry) | **Đã kiểm chứng** trên trình duyệt thật qua Caddy production | — |
| AI Gemini thật, kiểm thử thủ công | **Đã có** kết quả lần 1 và test lại ([KICH_BAN_TEST_AI.md](KICH_BAN_TEST_AI.md)) | Test lại B5 cho bản v2.3 (không bắt buộc) |
| AI Gemini thật, kiểm thử tự động | Chưa chạy cho v2.3 | Chạy `tools/eval_answers.py` trên máy chủ, lưu `docs/EVAL_AI.md` |
| Micro tiếng Việt thật | **Đã kiểm chứng** 5/5 trên bản HTTPS | — |
| GX Works2 trên trạm | Chưa có bằng chứng | Mở đúng project, Build (Error 0), Connection Test COM3, chụp ảnh |
| Chương trình đang nạp trên PLC | Chưa xác nhận | Read from PLC hoặc Verify với project, đối chiếu MAIN |
| Test 1 và Test 2 trên trạm | Chưa có bằng chứng | Chạy theo module 7, chụp bảng điểm Unity |
| M3 trên trạm | Chưa kiểm chứng | Xác nhận bật M3 có làm encoder dừng đếm không; giáo trình hiện không dùng M3 |
| HTTPS cho trang Lab | Chưa làm | Build lại Unity bỏ địa chỉ HTTP ghi cứng, rồi cấp HTTPS (hướng phát triển) |
| Xác thực theo ca/sinh viên | Chưa làm | Hiện dùng công tắc `LAB_OPEN` theo buổi (hướng phát triển) |

Thời lượng 15–20 phút là mục tiêu thiết kế, chưa đo với sinh viên thật.
