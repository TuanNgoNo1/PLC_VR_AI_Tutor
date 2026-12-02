# Thao tác học tập trong GX Works2

## B2-GX-001 — Đọc MAIN, Build và Monitor
Nguồn: Digital-Twin-BaiTH2, Assets/Scripts/StartScreenController.cs, GetPageSpecs, các trang Gán chú thích thiết bị, Mở cửa sổ Ladder, Biên dịch và Giám sát; 2.-Hướng-dẫn-thí-nghiệm-thực-hành (1).pdf, Hình 25–30, trang in 24–27 (trang PDF 29–32).
Trạng thái: verified
Từ khóa: GX Works2, MAIN, POU, Program, F2, F3, F4, Global Device Comment, Compile, Build, Output, Monitor Mode
Nội dung:
Trong Navigation, mở POU → Program → MAIN để xem Ladder, và mở Global Device Comment để đối chiếu tên, địa chỉ và ý nghĩa thiết bị. F2 chuyển sang Write Mode khi được phép sửa bản thực hành. Compile → Build hoặc F4 biên dịch phiên bản đang mở; đọc lỗi trong cửa sổ Output. Khi có kết nối online với trạm thực hành, F3 vào Monitor Mode để quan sát tiếp điểm, cuộn dây, giá trị bit và thanh ghi. Build kiểm tra chương trình trên máy; Monitor quan sát trạng thái trạm đang kết nối.

## B2-GX-002 — Xác minh địa chỉ thanh ghi của trạm
Nguồn: 2.-Hướng-dẫn-thí-nghiệm-thực-hành (1).pdf, bảng thiết bị trang in 22 và phần d–f trang in 26–29 (trang PDF 27 và 31–34).
Trạng thái: verified
Từ khóa: D100, D104, D110, D128, D146, thanh ghi, địa chỉ, tốc độ đặt, MAIN, Device Comment, mâu thuẫn
Nội dung:
Bảng địa chỉ và ví dụ trong tài liệu gán vai trò khác nhau cho D128 và D146; các phần tính toán và phát xung cũng dùng các địa chỉ D100, D104 và D110 ở những vị trí khác nhau. Chưa đủ căn cứ để chọn địa chỉ ghi tốc độ hoặc góc của trạm từ tài liệu này. Cần mở đúng phiên bản MAIN đang áp dụng và đối chiếu Global Device Comment cùng các toán hạng đang dùng. Nếu được hỏi địa chỉ thao tác của trạm, nêu tình trạng chưa xác minh.
