# Giáo trình Tutor Bài thực hành 2 (7 module)

Đối tượng: sinh viên đã làm Bài 1 trên VR (biết hệ thống servo, HMI, encoder) nhưng chưa biết Ladder. Mục tiêu: sau khoảng 18 phút học (không tính bước GX Works2 trên trạm), sinh viên đọc hiểu được MAIN đủ để đặt đúng thông số, dự đoán kết quả và tự chạy Test 1, Test 2 trên GX Works2. Giáo trình không dạy viết Ladder từ đầu. Mã nguồn: [course.js](../web/assets/course.js). Tiến độ lưu trong trình duyệt; mỗi module chỉ hoàn thành khi làm xong các bài tập bắt buộc. Phần nâng cao nằm trong mục "Tìm hiểu thêm · không bắt buộc".

| # | Module | Kiến thức chính | Bài tập bắt buộc |
| --- | --- | --- | --- |
| 1 | Từ HMI Bài 1 đến MAIN | Mỗi nút HMI Bài 1 là một ô nhớ MAIN (D146, D112+M4, D114+M5, M2/M8, M1, M17); đọc rung: thường mở, thường đóng, VÀ, HOẶC; cách đọc một lệnh (tên, nguồn, đích; D là ô nhớ, K là hằng số); vòng quét | Ghép 5 nút HMI với địa chỉ; bật/tắt bit tìm 3 tổ hợp làm rung Step 0 thông |
| 2 | Chiều quay | OUT, SET, RST; Step 21/25 chọn chiều qua Y001; vì sao phải SET/RST | 1 câu dự đoán |
| 3 | Tốc độ | RPM → Hz, 5000 xung/vòng; MUL D146 K5000 D150, DDIV D150 K60 D128 (10 RPM → 833, 5 RPM → 416) | Dự đoán số xung/giây; ghép lệnh DDIV |
| 4 | Số vòng và góc | M4/M5 cùng ghi D104; 1 vòng = 5000 xung, 180° = 2500 xung | Dự đoán D110; tìm lỗi K60/K360 |
| 5 | Chạy và dừng | DPLSY D100 D110 Y000; M11 tự duy trì; M8029 kết thúc; D110 = 0 không phát xung | 1 câu dự đoán |
| 6 | GX Works2 từng bước | 12 bước có ảnh khoanh đỏ: Guacamole, mở dự án, MAIN, Build, COM3, Connection Destination, Serial USB, Connection Test, Write to PLC, Monitor, Modify Value | Đi hết 12 bước (mỗi bước có "ở đâu", "đúng khi", "nếu không thấy") |
| 7 | Chạy Test 1 và Test 2 | Trình tự: đặt số → chọn chiều và chế độ → bắt đầu chấm trên Unity → M1; Test 2 pha A/B, không reset encoder; bảng tự kiểm D100/D110 | Sắp đúng thứ tự thao tác Test 1 |

**Vai trò AI.** Mỗi bài tập có nút "Hỏi AI" gửi kèm module, bài tập, câu trả lời vừa chọn, mức gợi ý và bước GX Works2 đang làm. AI gợi ý khi sinh viên sai, chưa đưa đáp án ngay; giải thích lệnh theo khuôn 5 phần; không đoán địa chỉ không có trong MAIN. Chi tiết: [AI_V2.md](AI_V2.md).

**Tài liệu liên quan.** [Mapping Ladder sinh viên](LADDER_STUDENT_MAPPING.md), [Mẫu tốc độ](bai2-mau-ladder-toc-do.md), [Câu hỏi kiểm tra](bai2-cau-hoi-kiem-tra.md), [Tài liệu nguồn](SOURCE_REGISTER.md), [Mục cần nghiệm thu](PENDING_VERIFICATION.md).
