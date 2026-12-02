# Quy đổi đơn vị chuyển động

## B2-UNIT-001 — Từ tốc độ RPM sang tần số xung
Nguồn: 2.-Hướng-dẫn-thí-nghiệm-thực-hành (1).pdf, phần e Tính toán và quy đổi đơn vị, trang in 27–28 (trang PDF 32–33).
Trạng thái: verified
Từ khóa: RPM, Hz, tần số, tốc độ, 5000 xung mỗi vòng, 833, 417
Nội dung:
Trong ví dụ với 5.000 xung mỗi vòng, tần số tính bằng tốc độ vòng/phút nhân 5.000 rồi chia 60 để đổi sang xung/giây (Hz). Kết quả lý thuyết của 10 RPM là khoảng 833,33 Hz, của 5 RPM khoảng 416,67 Hz. Giá trị quan sát trong thanh ghi có thể khác do biểu diễn số và cấu hình. Tài liệu quy đổi này không xác định thanh ghi ghi tốc độ cho trạm.

## B2-UNIT-002 — Từ vòng và góc sang tổng số xung
Nguồn: 2.-Hướng-dẫn-thí-nghiệm-thực-hành (1).pdf, phần e Tính toán và quy đổi đơn vị, trang in 27–28 (trang PDF 32–33); Digital-Twin-BaiTH2, Assets/Scripts/Point/Bai2PointController.cs, EvaluateTestOne và EvaluateTestTwo.
Trạng thái: verified
Từ khóa: 5000, 2500, 1250, tổng xung, số vòng, một vòng, nửa vòng, góc, 90 độ, 180 độ, 360 độ
Nội dung:
Theo giả thiết 5.000 xung/vòng của bài, tổng số xung cho một quãng quay bằng số vòng nhân 5.000. Nếu dùng góc, lấy góc theo độ chia 360 rồi nhân 5.000. Một vòng và nửa vòng tương ứng 5.000 và 2.500 xung; 90 độ là 1.250 xung. Công thức này tính độ lớn quãng quay. Khi bộ chấm so sánh chênh lệch encoder, dấu còn thể hiện chiều.
