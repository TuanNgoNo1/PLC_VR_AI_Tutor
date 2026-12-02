# Đọc Ladder và ví dụ điều khiển Bài 2

## B2-LAD-001 — Tiếp điểm và cuộn dây OUT
Nguồn: 2.-Hướng-dẫn-thí-nghiệm-thực-hành (1).pdf, Hình 29, trang in 27 (trang PDF 32); Digital-Twin-BaiTH2, Assets/Scripts/StartScreenController.cs, CreateShortcutCard.
Trạng thái: verified
Từ khóa: Ladder, rung, thường mở, thường đóng, F5, F6, F7, OUT, tiếp điểm, cuộn dây
Nội dung:
Tiếp điểm thường mở thỏa khi bit tham chiếu ON. Tiếp điểm thường đóng thỏa khi bit tham chiếu OFF. Cuộn dây OUT ghi kết quả điều kiện của rung vào bit đích. Trong ví dụ đọc sơ đồ, tiếp điểm thường mở đứng trước OUT khiến bit đích ON khi điều kiện đúng, và OFF khi điều kiện sai. F5 chèn tiếp điểm thường mở và F7 chèn cuộn dây OUT trong hướng dẫn của Bài 2.

## B2-LAD-002 — Kích, duy trì và kết thúc phát xung trong ví dụ
Nguồn: 2.-Hướng-dẫn-thí-nghiệm-thực-hành (1).pdf, phần f Phát xung điều khiển vị trí, trang in 28–29 (trang PDF 33–34).
Trạng thái: verified
Từ khóa: M1, M11, M8029, start, dừng, kết thúc, giữ, tự duy trì, DPLSR, PLC
Nội dung:
Trong ví dụ giáo trình, M1 là tín hiệu khởi động, nhánh song song M11 duy trì điều kiện sau khi bỏ tín hiệu khởi động. Tiếp điểm thường đóng tham chiếu M8029 làm mất điều kiện khi cờ hoàn tất phát xung ON. Đây là cơ chế dừng khi hoàn thành của ví dụ; tài liệu này chưa xác nhận rung chạy/dừng, reset hoặc dừng khẩn của chương trình thực tế đang nạp trên trạm. DPLSR trong ví dụ dùng thông số tần số, tổng số xung, thời gian tăng tốc và ngõ phát. Địa chỉ thanh ghi đang dùng trên trạm cần đối chiếu MAIN và Global Device Comment.

## B2-LAD-003 — Tín hiệu chiều trong ví dụ giáo trình
Nguồn: 2.-Hướng-dẫn-thí-nghiệm-thực-hành (1).pdf, phần g Điều khiển chiều quay, trang in 29 (trang PDF 34).
Trạng thái: verified
Từ khóa: hướng, chiều quay, thuận, ngược, nghịch, M2, M8, Y001, SET, RST
Nội dung:
Sơ đồ ví dụ dùng M2 để kích SET Y001, đưa tín hiệu chiều lên 1 cho chiều thuận. M8 kích RST Y001, đưa tín hiệu xuống 0 cho chiều ngược. Đây là mô tả cách đọc ví dụ, chưa xác nhận ánh xạ của trạm đang chạy. Khi xem bài, phân biệt bit yêu cầu chọn chiều, ngõ phát tín hiệu chiều và chiều mà telemetry báo về.
