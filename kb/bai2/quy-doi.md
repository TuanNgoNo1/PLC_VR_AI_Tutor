# Quy đổi đơn vị chuyển động

## B2-UNIT-001 — Từ tốc độ RPM sang tần số xung
Nguồn: MappingCodeLadder_Bai2_2026-11-18_FULL (1).pdf, trang PDF 10 và 12, step 30/151/158; Mitsubishi JY997D16601 Rev. R §9.3, §10.3–10.4.
Trạng thái: verified
Từ khóa: RPM, Hz, tần số, tốc độ, 5000 xung mỗi vòng, 833, 416, DDIV
Nội dung:
Với 5.000 xung/vòng, tần số lý thuyết bằng RPM × 5.000 / 60. MUL D146 K5000 D150 lấy hai toán hạng 16 bit và ghi kết quả 32 bit D150–D151. DDIV D150 K60 D128 chia 32 bit, ghi thương D128–D129 và số dư D130–D131 tại thời điểm thực hiện. DMOV D128 D100 chuyển cặp thương sang D100–D101. Sơ đồ dữ liệu nêu quan hệ giữa các giá trị; bản in đặt DMOV ở step 30 trước MUL và DDIV, giữ thứ tự quét gốc. 10 RPM cho D100 = 833 Hz; 5 RPM cho 416 Hz vì thương nguyên không làm tròn lên 417. RPM phản hồi là dữ liệu đo riêng.

## B2-UNIT-002 — Từ vòng và góc sang tổng số xung
Nguồn: MappingCodeLadder_Bai2_2026-11-18_FULL (1).pdf, trang PDF 10–12, MAIN step 39/111/121/128/143; Mitsubishi JY997D16601 Rev. R §9.3 và §10.4; Bai2PointController.cs, EvaluateTestOne và EvaluateTestTwo.
Trạng thái: verified
Từ khóa: 5000, 2500, 1250, tổng xung, số vòng, một vòng, nửa vòng, góc, 90 độ, 180 độ, 360 độ
Nội dung:
M4 lấy số vòng từ D112 nhân 5.000 vào D104. Nhóm góc lấy D114 nhân 5.000 vào D154, rồi DDIV với K360 lấy thương vào D160. Nhánh M5 dùng MOV D160 D104; giữ MOV 16 bit đúng bản in. DMOV D104 D110 chuyển cặp 32 bit sang D110–D111. Một vòng là 5.000 xung; 180 độ là 2.500 xung; 90 độ là 1.250 xung. Đây là xung lệnh theo quy đổi của bài, còn dấu chênh lệch encoder trong bộ chấm thể hiện chiều chuyển động phản hồi.
