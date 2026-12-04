# Đánh giá truy xuất BM25

Sinh tự động bởi `tools/eval_retrieval.py`, không gọi Gemini. Đo việc tìm đúng mục KB, chưa đo chất lượng câu trả lời.

| Bài | Số câu | Top-1 | Top-5 | Lẫn nguồn bài kia |
| --- | --- | --- | --- | --- |
| bai1 | 3 | 3/3 (100%) | 3/3 (100%) | 0 |
| bai2 | 21 | 17/21 (81%) | 21/21 (100%) | 0 |

| Bài | Câu hỏi | Kỳ vọng | Top-5 trả về | Top-1 | Top-5 | Lẫn |
| --- | --- | --- | --- | --- | --- | --- |
| bai2 | Tiếp điểm thường mở và cuộn dây OUT làm gì trong Ladder? | B2-LAD-001 | B2-LAD-001, B2-GX-001, B2-LAD-002, B2-GX-002, B2-UNIT-001 | ✓ | ✓ |  |
| bai2 | Trong GX Works2, làm sao mở MAIN, biên dịch và chuyển sang giám sát? | B2-GX-001 | B2-GX-001, B2-GX-002, B2-LAD-002, B2-LAD-001, B2-UNIT-001 | ✓ | ✓ |  |
| bai2 | MAIN dùng M1, M11 và M8029 để bắt đầu, giữ và kết thúc phát xung thế nào? | B2-LAD-002 | B2-LAD-002, B2-LAD-004, B2-GX-001, B2-GX-002, B2-TEST-001 | ✓ | ✓ |  |
| bai2 | Hai nhánh chọn chiều thuận và ngược dùng SET/RST Y001 ra sao? | B2-LAD-003 | B2-LAD-003, B2-GX-002, B2-TEST-002, B2-LAD-005, B2-TEST-001 | ✓ | ✓ |  |
| bai2 | Tại sao 10 RPM tương đương khoảng 833 Hz trong bài? | B2-UNIT-001 | B2-UNIT-001, B2-TEL-002, B2-TEST-001, SH-ENC-001, B2-TEL-001 | ✓ | ✓ |  |
| bai2 | Với cấu hình của bài, một vòng và nửa vòng cần bao nhiêu xung? | B2-UNIT-002 | B2-TEL-002, B2-UNIT-002, SH-ENC-001, B2-DBG-002, B2-TEL-003 |  | ✓ |  |
| bai2 | speedRpm khác setSpeedRpm thế nào? | B2-TEL-001 | B2-TEL-001, B2-TEL-003, B2-DBG-001, B2-LAD-002 | ✓ | ✓ |  |
| bai2 | Unity dừng quay khi telemetry cũ thì có khẳng định motor thật đã dừng chưa? | B2-TEL-003 | B2-TEL-003, B2-DBG-001, B2-DBG-002, B2-TEST-002, B2-TEST-001 | ✓ | ✓ |  |
| bai2 | Bộ chấm Unity kiểm tra Test 1 quay thuận một vòng thế nào? | B2-TEST-001 | B2-TEST-001, B2-TEST-002, B2-DBG-002, B2-DBG-001, B2-UNIT-002 | ✓ | ✓ |  |
| bai2 | Test 2 quay 180 độ rồi quay trở lại được chấm dựa vào các mốc nào? | B2-TEST-002 | B2-TEST-002, B2-TEST-001, B2-UNIT-002, B2-DBG-002, SH-ENC-001 | ✓ | ✓ |  |
| bai2 | Quay 90 độ ứng với khoảng bao nhiêu xung theo giả thiết của giáo trình? | B2-UNIT-002 | SH-ENC-001, B2-LAD-003, B2-UNIT-002, B2-GX-001, B2-DBG-002 |  | ✓ |  |
| bai2 | Vì sao nhìn thấy hình rotor đứng yên chưa đủ để kết luận trạm đã STOP? | B2-TEL-003 | B2-TEL-003, B2-DBG-002, B2-DBG-001, B2-GX-002, B2-TEL-001 | ✓ | ✓ |  |
| bai2 | Từ 12.000 lên 14.500 rồi về 12.002 xung, riêng tiêu chí vị trí Test 2 có đạt không? | B2-TEST-002 | B2-TEST-002, B2-DBG-002, B2-UNIT-001, B2-TEST-001, B2-GX-002 | ✓ | ✓ |  |
| bai2 | Trong bản in MAIN, D128 hay D146 là giá trị RPM đặt? | B2-GX-002 | B2-DBG-001, B2-GX-002, B2-UNIT-001, B2-LAD-002, B2-GX-001 |  | ✓ |  |
| bai2 | Vì sao 5 RPM tính ra 416,67 Hz nhưng D100 chỉ chứa 416? | B2-UNIT-001 | B2-DBG-001, B2-UNIT-001, B2-TEST-002, B2-GX-002, B2-TEL-001 |  | ✓ |  |
| bai2 | Vì sao nhánh chiều ngược dùng RST Y001? | B2-LAD-003 | B2-LAD-003, B2-TEST-002, B2-GX-002, B2-UNIT-002, SH-ENC-001 | ✓ | ✓ |  |
| bai2 | D100 bằng 0 thì em nên kiểm tra gì trước? | B2-DBG-001 | B2-DBG-001, B2-TEL-001, B2-UNIT-001, B2-GX-001, B2-TEL-002 | ✓ | ✓ |  |
| bai2 | DPLSY D100 D110 Y000 có nghĩa là gì? | B2-LAD-002 | B2-LAD-002, B2-GX-002, B2-GX-001, B2-DBG-001, B2-UNIT-002 | ✓ | ✓ |  |
| bai2 | PLC, driver, motor và encoder liên hệ với nhau thế nào? | B2-LAD-005 | B2-LAD-005, B2-TEL-001, B2-TEL-003, B2-UNIT-001, B2-LAD-004 | ✓ | ✓ |  |
| bai2 | Reset dữ liệu encoder khác với dừng động cơ thế nào? | B2-LAD-004 | B2-LAD-004, B2-LAD-002, B2-TEL-003, SH-ENC-001, B2-TEL-001 | ✓ | ✓ |  |
| bai2 | Số vòng và góc hiển thị được tính từ đâu? | B2-TEL-002 | B2-TEL-002, B2-UNIT-002, B2-GX-002, B2-TEL-003, B2-TEST-001 | ✓ | ✓ |  |
| bai1 | Servo driver nhận tín hiệu gì từ PLC? | B1-SERVO-001 | B1-SERVO-001, SH-ENC-001 | ✓ | ✓ |  |
| bai1 | Thiết bị này dùng để làm gì? | SH-ENC-001 | SH-ENC-001, B1-SERVO-001 | ✓ | ✓ |  |
| bai1 | Encoder có chức năng gì? | SH-ENC-001 | SH-ENC-001, B1-SERVO-001 | ✓ | ✓ |  |
