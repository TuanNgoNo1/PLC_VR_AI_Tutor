# Quy đổi đơn vị chuyển động

## B2-UNIT-001 — Từ tốc độ RPM sang tần số xung
Nguồn: MappingCodeLadder_Bai2_8trang.pdf, trang PDF 4–5, MAIN nhánh phép tính tốc độ và DMOV D128 D100.
Trạng thái: verified
Từ khóa: RPM, Hz, tần số, tốc độ, 5000 xung mỗi vòng, 833, 417
Nội dung:
Với 5.000 xung/vòng, tần số lý thuyết bằng RPM × 5.000 / 60. Trong bản in MAIN, MUL D146 K5000 D150 rồi DDIV D150 K60 D128 lấy thương nguyên, sau đó DMOV chuyển sang D100. Như vậy 10 RPM cho khoảng 833,33 Hz lý thuyết và D100 = 833 Hz; 5 RPM cho khoảng 416,67 Hz lý thuyết và D100 = 416 Hz. Đây là giá trị tính từ chương trình; tốc độ phản hồi là dữ liệu đo riêng.

## B2-UNIT-002 — Từ vòng và góc sang tổng số xung
Nguồn: MappingCodeLadder_Bai2_8trang.pdf, trang PDF 4, MAIN nhánh M4/M5 và DMOV D104 D110; Digital-Twin-BaiTH2, Assets/Scripts/Point/Bai2PointController.cs, EvaluateTestOne và EvaluateTestTwo.
Trạng thái: verified
Từ khóa: 5000, 2500, 1250, tổng xung, số vòng, một vòng, nửa vòng, góc, 90 độ, 180 độ, 360 độ
Nội dung:
M4 lấy số vòng từ D112 nhân 5.000 vào D104. M5 chọn mục tiêu góc, đưa thương nguyên của D114 × 5.000 / 360 vào D104 qua D160. MAIN chuyển D104 sang D110, số xung mà lệnh DPLSY dùng. Một vòng là 5.000 xung; 180 độ là 2.500 xung; 90 độ là 1.250 xung. D110–D111 là cặp 32 bit. Đây là độ lớn quãng quay; dấu chênh lệch encoder trong bộ chấm còn thể hiện chiều.
