# Thao tác học tập trong GX Works2

## B2-GX-001 — Đọc MAIN, Build và Monitor
Nguồn: Digital-Twin-BaiTH2, Assets/Scripts/StartScreenController.cs, GetPageSpecs, các trang Gán chú thích thiết bị, Mở cửa sổ Ladder, Biên dịch và Giám sát; 2.-Hướng-dẫn-thí-nghiệm-thực-hành (1).pdf, Hình 25–30, trang in 24–27 (trang PDF 29–32).
Trạng thái: verified
Từ khóa: GX Works2, MAIN, POU, Program, F2, F3, F4, Global Device Comment, Compile, Build, Output, Monitor Mode
Nội dung:
Trong Navigation, mở POU → Program → MAIN để xem Ladder, và mở Global Device Comment để đối chiếu tên, địa chỉ và ý nghĩa thiết bị. F2 chuyển sang Write Mode khi được phép sửa bản thực hành. Compile → Build hoặc F4 biên dịch phiên bản đang mở; đọc lỗi trong cửa sổ Output. Khi có kết nối online với trạm thực hành, F3 vào Monitor Mode để quan sát tiếp điểm, cuộn dây, giá trị bit và thanh ghi. Build kiểm tra chương trình trên máy; Monitor quan sát trạng thái trạm đang kết nối.

## B2-GX-002 — Địa chỉ đặt và địa chỉ trung gian trong bản in MAIN
Nguồn: MappingCodeLadder_Bai2_2026-11-18_FULL (1).pdf, trang PDF 8–12, MAIN step 3, 30, 39, 111, 121, 128, 143, 151 và 158.
Trạng thái: verified
Từ khóa: D100, D104, D110, D128, D146, thanh ghi, địa chỉ, tốc độ đặt, MAIN, Device Comment, mâu thuẫn
Nội dung:
Trong bản in MAIN này, D146 là RPM đặt. Ladder tính D146 × 5.000 và chia 60, lấy thương nguyên vào D128 rồi chuyển sang D100. D112 là số vòng đặt, D114 là góc đặt theo độ; M4 chọn nhánh vòng, M5 chọn nhánh góc. D104 nhận tổng số xung mục tiêu từ nhánh được chọn, rồi Ladder chuyển sang D110. Lệnh DPLSY dùng D100 làm tần số, D110 làm số xung và Y000 làm ngõ phát. Các vai trò này đã đối chiếu trên bản in MAIN. Để kết luận về một trạm đang chạy, cần xác nhận đúng phiên bản project đã nạp và quan sát online.
