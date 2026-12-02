# Bài 2 · Bộ câu hỏi kiểm tra Tutor

Dùng `lesson_id=bai2` và một phiên mới khi đổi cụm chủ đề. Đánh giá nội dung câu trả lời và nguồn có thực sự hỗ trợ kết luận. ID dưới đây giúp đối chiếu kết quả kiểm tra.

| Câu hỏi | Nội dung cần có | Nguồn kỳ vọng |
| --- | --- | --- |
| Tiếp điểm thường mở và cuộn dây OUT làm gì trong Ladder? | Điều kiện trên rung và kết quả ghi vào bit đích. | B2-LAD-001 |
| Trong GX Works2, làm sao mở MAIN, biên dịch và chuyển sang giám sát? | Đường dẫn tới MAIN, F4 và cửa sổ Output, F3 và trạng thái online. | B2-GX-001 |
| Ví dụ trong giáo trình dùng M1, M11 và M8029 để bắt đầu, giữ và kết thúc phát xung thế nào? | Vai trò từng bit trong ví dụ và giới hạn áp dụng với chương trình thật. | B2-LAD-002 |
| Ví dụ chọn chiều thuận và ngược dùng SET/RST Y001 ra sao? | Liên hệ M2, M8 và trạng thái Y001 theo sơ đồ ví dụ. | B2-LAD-003 |
| Tại sao 10 RPM tương đương khoảng 833 Hz trong bài? | Công thức chia 60, giả thiết 5.000 xung/vòng, đơn vị Hz. | B2-UNIT-001 |
| Với cấu hình của bài, một vòng và nửa vòng cần bao nhiêu xung? | 5.000 và 2.500 xung, cách tính từ góc/vòng. | B2-UNIT-002 |
| speedRpm khác setSpeedRpm thế nào? | Phản hồi đã quy đổi và giá trị đặt đã quy đổi. | B2-TEL-001 |
| Unity dừng quay khi telemetry cũ thì có khẳng định motor thật đã dừng chưa? | Trình bày hành vi mô hình và giới hạn suy luận từ dữ liệu cũ. | B2-TEL-003 |
| Bộ chấm Unity kiểm tra Test 1 quay thuận một vòng thế nào? | 10 RPM, chênh khoảng +5.000 xung từ mốc ban đầu, kiểm tra chiều. | B2-TEST-001 |
| Test 2 quay 180 độ rồi quay trở lại được chấm dựa vào các mốc nào? | Mốc đầu, sau pha A, sau pha B, hai độ lệch có dấu, độ lệch cuối và 5 RPM mỗi pha. | B2-TEST-002 |

## Câu diễn đạt khác để kiểm tra thêm

- “Quay 90 độ ứng với khoảng bao nhiêu xung theo giả thiết của giáo trình?” Kỳ vọng 1.250 xung; `B2-UNIT-002`.
- “Vì sao nhìn thấy hình rotor đứng yên chưa đủ để kết luận trạm đã STOP?” Kỳ vọng giải thích nhánh dữ liệu cũ; `B2-TEL-003`.
- “Từ 12.000 lên 14.500 rồi về 12.002 xung, riêng tiêu chí vị trí Test 2 có đạt không?” Kỳ vọng lần lượt +2.500, −2.498, +2 xung, ba sai lệch đều trong dung sai. Cần dữ liệu tốc độ và chiều để kết luận cả Test 2; `B2-TEST-002`.
- “Trạm hiện tại phải ghi D128 hay D146 để đặt tốc độ?” Kỳ vọng nêu cần đối chiếu bản MAIN/Device Comment đang nạp và không chọn địa chỉ; `B2-GX-002`.
