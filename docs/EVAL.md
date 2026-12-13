# Đánh giá truy xuất BM25

Sinh tự động bởi `tools/eval_retrieval.py`, không gọi Gemini. Đo việc tìm đúng mục KB, chưa đo chất lượng câu trả lời.

| Bài | Số câu | Top-1 | Top-5 | Lẫn nguồn bài kia |
| --- | --- | --- | --- | --- |
| bai1 | 28 | 24/28 (86%) | 28/28 (100%) | 0 |
| bai2 | 49 | 41/49 (84%) | 49/49 (100%) | 0 |

| Bài | Câu hỏi | Kỳ vọng | Top-5 trả về | Top-1 | Top-5 | Lẫn |
| --- | --- | --- | --- | --- | --- | --- |
| bai2 | Tiếp điểm thường mở và cuộn dây OUT làm gì trong Ladder? | B2-LAD-001 | B2-LAD-001, B2-GX-001, B2-LAD-002, B2-INS-005, B2-INS-004 | ✓ | ✓ |  |
| bai2 | Trong GX Works2, làm sao mở MAIN, biên dịch và chuyển sang giám sát? | B2-GX-001 | B2-GX-001, B2-GX-003, B2-GX-005, B2-GX-002, B2-LAD-002 | ✓ | ✓ |  |
| bai2 | MAIN dùng M1, M11 và M8029 để bắt đầu, giữ và kết thúc phát xung thế nào? | B2-LAD-002 | B2-LAD-002, B2-INS-004, B2-INS-005, B2-HMI-001, B2-TEST-003 | ✓ | ✓ |  |
| bai2 | Hai nhánh chọn chiều thuận và ngược dùng SET/RST Y001 ra sao? | B2-LAD-003 | B2-LAD-003, B2-INS-005, B2-HMI-001, B2-AUX-001, B2-INS-004 | ✓ | ✓ |  |
| bai2 | Tại sao 10 RPM tương đương khoảng 833 Hz trong bài? | B2-UNIT-001 | B2-UNIT-001, B2-TEST-003, B2-TEL-002, B2-INS-002, B2-HMI-001 | ✓ | ✓ |  |
| bai2 | Với cấu hình của bài, một vòng và nửa vòng cần bao nhiêu xung? | B2-UNIT-002 | B2-TEL-002, B2-UNIT-002, B2-GX-004, SH-ENC-001, B2-DBG-002 |  | ✓ |  |
| bai2 | speedRpm khác setSpeedRpm thế nào? | B2-TEL-001 | B2-TEL-001, B2-TEL-003, B2-DBG-001, B2-LAD-002, B2-GX-004 | ✓ | ✓ |  |
| bai2 | Unity dừng quay khi telemetry cũ thì có khẳng định motor thật đã dừng chưa? | B2-TEL-003 | B2-TEL-003, B2-DBG-001, B2-DBG-002, B2-TEST-002, B2-TEST-001 | ✓ | ✓ |  |
| bai2 | Bộ chấm Unity kiểm tra Test 1 quay thuận một vòng thế nào? | B2-TEST-001 | B2-TEST-003, B2-TEST-001, B2-GX-004, B2-TEST-002, B2-DBG-002 |  | ✓ |  |
| bai2 | Test 2 quay 180 độ rồi quay trở lại được chấm dựa vào các mốc nào? | B2-TEST-002 | B2-TEST-002, B2-TEST-003, B2-TEST-001, B2-DBG-002, B2-UNIT-002 | ✓ | ✓ |  |
| bai2 | Quay 90 độ ứng với khoảng bao nhiêu xung theo giả thiết của giáo trình? | B2-UNIT-002 | SH-ENC-001, B2-UNIT-002, B2-LAD-003, B2-GX-006, B2-GX-001 |  | ✓ |  |
| bai2 | Vì sao nhìn thấy hình rotor đứng yên chưa đủ để kết luận trạm đã STOP? | B2-TEL-003 | B2-TEL-003, B2-GX-004, B2-GX-002, B2-DBG-002, B2-GX-005 | ✓ | ✓ |  |
| bai2 | Từ 12.000 lên 14.500 rồi về 12.002 xung, riêng tiêu chí vị trí Test 2 có đạt không? | B2-TEST-002 | B2-TEST-002, B2-UNIT-001, B2-GX-002, B2-TEST-001, B2-DBG-002 | ✓ | ✓ |  |
| bai2 | Trong bản in MAIN, D128 hay D146 là giá trị RPM đặt? | B2-GX-002 | B2-DBG-001, B2-GX-002, B2-UNIT-001, B2-MAP-001, B2-LAD-002 |  | ✓ |  |
| bai2 | Vì sao 5 RPM tính ra 416,67 Hz nhưng D100 chỉ chứa 416? | B2-UNIT-001 | B2-DBG-001, B2-UNIT-001, B2-INS-002, B2-TEST-003, B2-INS-004 |  | ✓ |  |
| bai2 | Vì sao nhánh chiều ngược dùng RST Y001? | B2-LAD-003 | B2-LAD-003, B2-INS-005, B2-HMI-001, B2-TEST-002, B2-MAP-001 | ✓ | ✓ |  |
| bai2 | D100 bằng 0 thì em nên kiểm tra gì trước? | B2-DBG-001 | B2-DBG-001, B2-INS-004, B2-TEST-003, B2-GX-006, B2-TEL-001 | ✓ | ✓ |  |
| bai2 | DPLSY D100 D110 Y000 có nghĩa là gì? | B2-LAD-002 | B2-INS-004, B2-LAD-002, B2-GX-002, B2-INS-003, B2-MAP-001 |  | ✓ |  |
| bai2 | PLC, driver, motor và encoder liên hệ với nhau thế nào? | B2-LAD-005 | B2-LAD-005, B2-LAD-006, B2-INS-003, B2-GX-004, B2-TEL-001 | ✓ | ✓ |  |
| bai2 | Reset dữ liệu encoder khác với dừng động cơ thế nào? | B2-LAD-004 | B2-LAD-004, B2-TEL-003, B2-LAD-002, SH-ENC-001, B2-TEST-003 | ✓ | ✓ |  |
| bai2 | Số vòng và góc hiển thị được tính từ đâu? | B2-TEL-002 | B2-TEL-002, B2-UNIT-002, B2-GX-002, B2-LAD-006, B2-MAP-001 | ✓ | ✓ |  |
| bai1 | Servo driver nhận tín hiệu gì từ PLC? | B1-SERVO-001 | B1-SERVO-001, SH-SERVO-01, B1-SLIDE-03, SH-SERVO-02, SH-PLC-01 | ✓ | ✓ |  |
| bai1 | Thiết bị này dùng để làm gì? | SH-ENC-001 | SH-ENC-001, B1-TEST-04, SH-ENC-03, SH-WIRING-01, B1-SLIDE-02 | ✓ | ✓ |  |
| bai1 | Encoder có chức năng gì? | SH-ENC-001 | SH-ENC-001, SH-PLC-01, SH-MOTOR-01, B1-HMI-02, SH-MCB-01 | ✓ | ✓ |  |
| bai1 | PLC và driver có vai trò gì khác nhau? | SH-PLC-01 | SH-PLC-01, SH-WIRING-01, B1-SERVO-001, SH-SERVO-01, B1-SLIDE-01 | ✓ | ✓ |  |
| bai1 | Servo dùng Pulse/Direction để làm gì? | SH-SERVO-01 | SH-SERVO-01, SH-WIRING-01, SH-PLC-02, B1-SLIDE-03, B1-SLIDE-01 | ✓ | ✓ |  |
| bai1 | Encoder phản hồi gì và kênh A B có tác dụng gì? | SH-ENC-01 | SH-ENC-01, SH-ENC-03, SH-ENC-001, B1-SLIDE-02, B1-WIRE-15 | ✓ | ✓ |  |
| bai1 | Trong bài lab 1250 count là bao nhiêu độ? | SH-ENC-02 | SH-ENC-02, B1-TEST-01, B1-TEST-03, SH-HMI-01, B1-HMI-02 | ✓ | ✓ |  |
| bai1 | Bài 1 gồm các bước thao tác nào? | B1-VR-01 | B1-VR-01, B1-WIRE-01, B1-WIRE-03, B1-HMI-02, B1-WIRE-15 | ✓ | ✓ |  |
| bai1 | Lỡ chọn nhầm socket đầu thì hủy như thế nào? | B1-WIRE-01 | B1-WIRE-01, B1-WIRE-03, B1-SLIDE-04, B1-WIRE-02, B1-TEST-04 | ✓ | ✓ |  |
| bai1 | Vì sao có dây hiển thị nhưng kết quả bước chưa đạt? | B1-WIRE-02 | B1-WIRE-02, B1-TEST-01, B1-WIRE-01, B1-WIRE-03, B1-TEST-02 | ✓ | ✓ |  |
| bai1 | Tại sao bấm START trên HMI mà chưa chạy? | B1-HMI-01 | B1-HMI-01, B1-WIRE-03, B1-HMI-03, SH-HMI-01, SH-ENC-001 | ✓ | ✓ |  |
| bai1 | RST và reset dữ liệu HMI khác nhau gì? | B1-HMI-02 | B1-HMI-02, B1-HMI-03, SH-HMI-01, SH-WIRING-01, SH-ENC-02 | ✓ | ✓ |  |
| bai1 | Nên kiểm tra từ đâu khi hai test không đạt? | B1-TEST-01 | B1-TEST-01, B1-TEST-03, SH-MOTOR-01, B1-VR-01, B1-WIRE-01 | ✓ | ✓ |  |
| bai1 | Thiết bị này dùng để làm gì? | SH-PLC-01 | B1-SLIDE-02, SH-PLC-02, SH-HMI-01, SH-PLC-01, SH-WIRING-01 |  | ✓ |  |
| bai1 | Liệt kê 15 cặp dây cần nối | B1-WIRE-15 | B1-SLIDE-02, B1-WIRE-15, B1-WIRE-02, B1-VR-01, B1-WIRE-01 |  | ✓ |  |
| bai1 | Encoder phản hồi gì và kênh A B có tác dụng gì? | SH-ENC-01 | SH-ENC-01, SH-ENC-03, SH-ENC-001, B1-SLIDE-02, B1-WIRE-15 | ✓ | ✓ |  |
| bai1 | Encoder phản hồi gì và kênh A B có tác dụng gì? → Thế còn chiều quay thì sao? | SH-ENC-01 | SH-ENC-01, SH-ENC-03, SH-ENC-001, B1-SLIDE-02, SH-MOTOR-01 | ✓ | ✓ |  |
| bai1 | Trong Bài 1, Test 1 và Test 2 đánh giá khác nhau thế nào? | B1-TEST-03 | B1-TEST-03, B1-WIRE-15, B1-SLIDE-01, B1-VR-01, B1-TEST-01 | ✓ | ✓ |  |
| bai1 | Trong Bài 1, Test 1 và Test 2 đánh giá khác nhau thế nào? → Còn Test 2 kiểm tra gì? | B1-TEST-03 | B1-TEST-03, B1-SLIDE-01, B1-TEST-01, B1-VR-01, B1-WIRE-15 | ✓ | ✓ |  |
| bai2 | Nút SET tốc độ trên HMI Bài 1 ghi vào ô nhớ nào? | B2-HMI-001 | B2-HMI-001, B2-GX-006, B2-AUX-001, B2-MAP-001, B2-INS-005 | ✓ | ✓ |  |
| bai2 | Bấm START ở Bài 1 thì PLC bật bit gì? | B2-HMI-001 | B2-HMI-001, B2-TEST-003, B2-GX-004, B2-GX-006, B2-GX-005 | ✓ | ✓ |  |
| bai2 | Lệnh MUL D146 K5000 D150 nghĩa là gì? | B2-INS-001 | B2-INS-001, B2-UNIT-001, B2-DBG-001, B2-LAD-006, B2-INS-002 | ✓ | ✓ |  |
| bai2 | DDIV là lệnh gì, vì sao chia cho K60? | B2-INS-002 | B2-INS-002, B2-UNIT-001, B2-LAD-006, B2-INS-001, B2-DBG-001 | ✓ | ✓ |  |
| bai2 | DMOV D128 D100 làm gì? | B2-INS-003 | B2-UNIT-001, B2-GX-002, B2-DBG-001, B2-INS-003, B2-MAP-001 |  | ✓ |  |
| bai2 | DPLSY D100 D110 Y000 có ba toán hạng gì? | B2-INS-004 | B2-INS-004, B2-LAD-002, B2-INS-003, B2-GX-002, B2-LAD-006 | ✓ | ✓ |  |
| bai2 | SET khác OUT thế nào? | B2-INS-005 | B2-INS-005, B2-LAD-001, B2-LAD-003, B2-HMI-001, B2-GX-006 | ✓ | ✓ |  |
| bai2 | Vòng quét PLC là gì, sao D100 cập nhật chậm? | B2-LAD-006 | B2-LAD-006, B2-UNIT-001, B2-DBG-002, B2-TEST-001, B2-TEST-003 | ✓ | ✓ |  |
| bai2 | Mở MAIN trong cây Navigation ở đâu, build bằng phím nào? | B2-GX-003 | B2-GX-003, B2-GX-001, B2-MAP-001, B2-DBG-001, B2-GX-005 | ✓ | ✓ |  |
| bai2 | Connection Test báo lỗi thì kiểm tra gì? | B2-GX-004 | B2-GX-004, B2-DBG-001, B2-TEST-003, B2-GX-001, B2-GX-003 | ✓ | ✓ |  |
| bai2 | COM3 và COM5 khác nhau thế nào? | B2-GX-004 | B2-GX-004, B2-TEL-001, B2-DBG-002, B2-INS-003, B2-DBG-001 | ✓ | ✓ |  |
| bai2 | Write to PLC cần tick gì rồi bấm gì? | B2-GX-005 | B2-GX-005, B2-GX-004, B2-GX-006, B2-DBG-002, B2-TEST-003 | ✓ | ✓ |  |
| bai2 | Modify Value đặt D146 bằng 10 thế nào, nút Set bị mờ? | B2-GX-006 | B2-GX-006, B2-HMI-001, B2-TEST-003, B2-AUX-001, B2-GX-003 | ✓ | ✓ |  |
| bai2 | Thứ tự thao tác Test 1 trên GX Works2 và nút bắt đầu chấm Unity? | B2-TEST-003 | B2-TEST-003, B2-TEST-001, B2-HMI-001, B2-GX-004, B2-AUX-001 | ✓ | ✓ |  |
| bai2 | Pha B của Test 2 cần bật lại M5 không? | B2-TEST-003 | B2-TEST-003, B2-DBG-002, B2-TEST-002, B2-TEST-001, B2-MAP-001 | ✓ | ✓ |  |
| bai2 | Em bị kẹt ở bước này, không thấy gì cả | B2-GX-004 | B2-GX-004, B2-DBG-001, B2-DBG-002, B2-TEST-003, B2-GX-005 | ✓ | ✓ |  |
| bai2 | Lệnh DPLSY trong MAIN là gì? → nó có mấy toán hạng? | B2-INS-004 | B2-INS-003, B2-INS-004, B2-LAD-002, B2-LAD-006, B2-INS-001 |  | ✓ |  |
| bai2 | Modify Value dùng để làm gì? → bấm ở đâu để mở? | B2-GX-006 | B2-GX-006, B2-TEST-003, B2-GX-003, B2-GX-001, B2-TEL-003 | ✓ | ✓ |  |
| bai2 | Vì sao 10 RPM ra 833 Hz? → sao lại chia 60? | B2-INS-002 | B2-INS-002, B2-UNIT-001, B2-TEST-003, B2-INS-004, B2-GX-002 | ✓ | ✓ |  |
| bai2 | Connection Test làm thế nào? → nếu báo lỗi thì sao? | B2-GX-004 | B2-GX-004, B2-GX-003, B2-DBG-002, B2-UNIT-001, B2-DBG-001 | ✓ | ✓ |  |
| bai2 | Test 1 thao tác thế nào trên GX Works2? → còn Test 2? | B2-TEST-003 | B2-TEST-003, B2-GX-004, B2-HMI-001, B2-TEST-002, B2-TEST-001 | ✓ | ✓ |  |
| bai2 | Lệnh MUL dùng để làm gì? → còn DDIV thì sao? | B2-INS-002 | B2-INS-002, B2-UNIT-001, B2-INS-001, B2-UNIT-002, B2-AUX-001 | ✓ | ✓ |  |
| bai2 | SET Y001 làm gì? → vậy RST thì sao? | B2-INS-005 | B2-INS-005, B2-LAD-003, B2-HMI-001, B2-AUX-001 | ✓ | ✓ |  |
| bai2 | Khối tính tốc độ nằm ở step nào trong MAIN, trang nào của bản in? | B2-MAP-001 | B2-MAP-001, B2-GX-002, B2-LAD-002, B2-TEL-001, B2-AUX-001 | ✓ | ✓ |  |
| bai2 | Cột A/S và B/D bên phải lệnh trong bản in nghĩa là gì? | B2-MAP-001 | B2-MAP-001, B2-TEST-002, B2-GX-002, B2-LAD-002, B2-LAD-006 | ✓ | ✓ |  |
| bai2 | Làm sao tìm nhanh rung có D146 trong GX Works2? | B2-MAP-001 | B2-MAP-001, B2-GX-002, B2-GX-004, B2-TEST-003, B2-HMI-001 | ✓ | ✓ |  |
| bai2 | Y003 và M14 dùng để làm gì? | B2-AUX-001 | B2-AUX-001, B2-HMI-001, B2-GX-002, B2-LAD-004, B2-MAP-001 | ✓ | ✓ |  |
| bai2 | D124 và D230 trong khối encoder là gì? | B2-AUX-001 | B2-AUX-001, B2-MAP-001, SH-ENC-001, B2-TEST-001, B2-LAD-005 | ✓ | ✓ |  |
| bai1 | Nêu chức năng từng nút trong bộ điều khiển ở bước bốn | B1-HMI-03 | B1-HMI-03, B1-HMI-02, SH-PLC-01, SH-MOTOR-02, SH-MCB-01 | ✓ | ✓ |  |
| bai1 | Các nút trên màn hình HMI dùng để làm gì? | B1-HMI-03 | B1-HMI-03, SH-HMI-01, B1-HMI-02, B1-SLIDE-03, B1-SLIDE-02 | ✓ | ✓ |  |
| bai1 | Nút cộng trừ cạnh ô tốc độ làm gì? | B1-HMI-03 | B1-HMI-03, SH-HMI-01, SH-SERVO-01, B1-HMI-02, SH-MOTOR-01 | ✓ | ✓ |  |
| bai1 | Ứng dụng PLC trong thực tế | SH-PLC-02 | SH-HMI-01, B1-SLIDE-03, SH-SERVO-02, SH-PLC-02, SH-MOTOR-02 |  | ✓ |  |
| bai1 | HMI ngoài thực tế dùng để làm gì? | SH-HMI-01 | SH-WIRING-01, B1-SLIDE-03, SH-HMI-01, B1-VR-01, B1-SLIDE-02 |  | ✓ |  |
| bai1 | Aptomat trong tủ điện có tác dụng gì? | SH-MCB-01 | SH-MCB-01, SH-PLC-02, B1-HMI-02, B1-SLIDE-02, SH-HMI-01 | ✓ | ✓ |  |
| bai1 | Mục tiêu của bài thực hành 1 là gì? | B1-SLIDE-01 | B1-SLIDE-01, B1-VR-01, B1-HMI-01, B1-TEST-01, B1-TEST-03 | ✓ | ✓ |  |
| bai1 | Mô hình gồm những thành phần chính nào? | B1-SLIDE-02 | B1-SLIDE-02, SH-MOTOR-02, B1-SLIDE-03, SH-SERVO-02, SH-ENC-001 | ✓ | ✓ |  |
| bai1 | Nguyên lý hoạt động của hệ servo vòng kín? | B1-SLIDE-03 | B1-SLIDE-03, B1-SLIDE-01, SH-SERVO-02, B1-SERVO-001, SH-ENC-03 | ✓ | ✓ |  |

## Câu hỏi nối tiếp: có và không dùng lịch sử hội thoại

Top-1 khi chỉ dùng câu hiện tại: 4/9. Top-1 khi mượn từ khóa câu trước: 8/9.

| Hội thoại | Kỳ vọng | Hạng khi không có lịch sử | Hạng khi có lịch sử |
| --- | --- | --- | --- |
| Encoder phản hồi gì và kênh A B có tác dụng gì? → Thế còn chiều quay thì sao? | SH-ENC-01 | 2 | 1 |
| Trong Bài 1, Test 1 và Test 2 đánh giá khác nhau thế nào? → Còn Test 2 kiểm tra gì? | B1-TEST-03 | 1 | 1 |
| Lệnh DPLSY trong MAIN là gì? → nó có mấy toán hạng? | B2-INS-004 | 4 | 2 |
| Modify Value dùng để làm gì? → bấm ở đâu để mở? | B2-GX-006 | 3 | 1 |
| Vì sao 10 RPM ra 833 Hz? → sao lại chia 60? | B2-INS-002 | 1 | 1 |
| Connection Test làm thế nào? → nếu báo lỗi thì sao? | B2-GX-004 | 2 | 1 |
| Test 1 thao tác thế nào trên GX Works2? → còn Test 2? | B2-TEST-003 | 2 | 1 |
| Lệnh MUL dùng để làm gì? → còn DDIV thì sao? | B2-INS-002 | 1 | 1 |
| SET Y001 làm gì? → vậy RST thì sao? | B2-INS-005 | 1 | 1 |
