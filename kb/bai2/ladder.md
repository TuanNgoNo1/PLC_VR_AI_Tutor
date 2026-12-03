# Đọc Ladder và ví dụ điều khiển Bài 2

## B2-LAD-005 — PLC, driver, motor, encoder và ký hiệu Ladder
Nguồn: 2. Hướng dẫn thí nghiệm thực hành.pdf, mục 3.4–3.5 trang in 8–9; Mitsubishi JY997D16601 Rev. R, chương 4, §4.2, §4.3, §4.8 và §4.9.
Trạng thái: verified
Từ khóa: PLC, servo, driver, motor, encoder, đầu vào X, đầu ra Y, M bit nhớ, D thanh ghi, K hằng số, rung
Nội dung:
PLC chạy logic và gửi tín hiệu lệnh; driver điều khiển motor; encoder đo chuyển động phản hồi. Trong Ladder FX3U, X biểu diễn đầu vào, Y biểu diễn đầu ra, M là relay nội, D là thanh ghi dữ liệu còn K đứng trước hằng số thập phân. Một rung gắn điều kiện với lệnh. M1 là bit nội và D110 là thanh ghi, không phải số chân vật lý.

## B2-LAD-001 — Tiếp điểm và cuộn dây OUT
Nguồn: 2.-Hướng-dẫn-thí-nghiệm-thực-hành (1).pdf, Hình 29, trang in 27 (trang PDF 32); Digital-Twin-BaiTH2, Assets/Scripts/StartScreenController.cs, CreateShortcutCard.
Trạng thái: verified
Từ khóa: Ladder, rung, thường mở, thường đóng, F5, F6, F7, OUT, tiếp điểm, cuộn dây
Nội dung:
Tiếp điểm thường mở thỏa khi bit tham chiếu ON. Tiếp điểm thường đóng thỏa khi bit tham chiếu OFF. Cuộn dây OUT ghi kết quả điều kiện của rung vào bit đích. Trong ví dụ đọc sơ đồ, tiếp điểm thường mở đứng trước OUT khiến bit đích ON khi điều kiện đúng, và OFF khi điều kiện sai. F5 chèn tiếp điểm thường mở và F7 chèn cuộn dây OUT trong hướng dẫn của Bài 2.

## B2-LAD-002 — Kích, duy trì và kết thúc phát xung trong MAIN
Nguồn: MappingCodeLadder_Bai2_2026-11-18_FULL (1).pdf, trang PDF 8, MAIN step 0–20; Mitsubishi JY997D16601 Rev. R, §13.8 và §13.10.
Trạng thái: verified
Từ khóa: M1, M11, M8029, start, dừng, kết thúc, giữ, tự duy trì, DPLSY, PLC
Nội dung:
Trong MAIN, điều kiện chạy là (M1 hoặc M11) và M8029 tắt. M11 tự duy trì. Tiếp điểm thường đóng M8029 làm mất điều kiện khi cờ hoàn tất ON. Lệnh phát xung của bản in là DPLSY D100 D110 Y000, với tần số ở D100, tổng xung ở D110 và ngõ phát Y000. Toán hạng ở step 3 là vị trí luyện của P04. DPLSY khác DPLSR, lệnh có tham số tăng/giảm tốc trong ví dụ cũ. Rung điều kiện M8029 ở step 17 reset M6 và M7. Trình tự này mô tả logic offline của bản in.

## B2-LAD-003 — Tín hiệu chiều trong MAIN
Nguồn: MappingCodeLadder_Bai2_2026-11-18_FULL (1).pdf, trang PDF 8–9, MAIN step 21–28; Mitsubishi JY997D16601 Rev. R, §7.13.
Trạng thái: verified
Từ khóa: hướng, chiều quay, thuận, ngược, nghịch, M2, M8, Y001, SET, RST
Nội dung:
Nhánh M2 dùng SET Y001, SET M9 và RST M10 để chọn chiều thuận theo logic chương trình. Nhánh M8 dùng RST Y001 ở step 26, SET M10 và RST M9 để chọn chiều ngược. SET đặt và giữ bit ON; RST đưa bit về OFF. Y001 là tín hiệu chiều, động cơ chỉ quay khi đủ điều kiện và có xung điều khiển. M9/M10 là cờ hướng theo logic chương trình.

## B2-LAD-004 — Reset bộ đếm, reset dữ liệu và dừng theo logic
Nguồn: MappingCodeLadder_Bai2_2026-11-18_FULL (1).pdf, trang PDF 13–14, MAIN step 197, 216 và 248.
Trạng thái: verified
Từ khóa: M12, M13, M17, M8029, reset encoder, bộ đếm, dừng, E-stop, C251, C253
Nội dung:
M12 đưa hai bộ đếm C251 và C253 về 0 trong bản in. M13 xóa vùng D0–D499, đặt M8029 và reset M11; ảnh hưởng rộng hơn reset riêng bộ đếm. M17 đặt M8029 để yêu cầu dừng theo logic PLC. Rung M17 không chứng minh cơ cấu dừng khẩn cắt nguồn phần cứng. Reset bộ đếm chỉ đổi mốc dữ liệu, không làm trục quay về vị trí cũ.
