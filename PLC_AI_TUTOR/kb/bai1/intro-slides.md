# Bài 1 — Slide giới thiệu và hướng dẫn thực hành

## B1-SLIDE-01 — Mục tiêu bài thực hành
Nguồn: Assets/Scenes/StartScene.unity, slide 1 «Mục tiêu bài thực hành».
Trạng thái: verified
Từ khóa: giới thiệu, mục tiêu, yêu cầu, bài 1 học gì, làm gì, servo vòng kín
Nội dung:
Bài 1 thực hành đấu nối và kiểm tra hệ thống điều khiển động cơ servo vòng kín. Người học nhận biết các thành phần và hiểu vai trò của PLC, HMI, servo driver, động cơ BLDC và encoder. Người học đấu nối mạch điều khiển, mạch phản hồi và mạch động lực, rồi kiểm tra và đánh giá hoạt động sau khi hoàn thành đấu nối.

## B1-SLIDE-02 — Các thành phần chính của mô hình
Nguồn: Assets/Scenes/StartScene.unity, slide 2 «Các thành phần chính của mô hình»; Assets/Scripts/PageTwoPartsController.cs, danh sách và mô tả thiết bị; mô tả dự án của người phụ trách.
Trạng thái: verified
Từ khóa: thành phần chính, bộ mô hình gồm những gì, bộ model 3D gồm các thành phần nào, bộ động cơ gồm các thành phần nào, bộ mô hình động cơ servo, mô hình có những thiết bị nào, liệt kê bộ phận, linh kiện, danh sách thiết bị, PLC Mitsubishi FX3U, HMI Mitsubishi GOT1000, BLDC Servo, encoder, aptomat, dây cắm, bảng cắm dây
Nội dung:
Mô hình 3D mô phỏng sát bộ thực hành điều khiển động cơ servo thực tế, thể hiện các thiết bị và cách chúng phối hợp trong hệ thống. Khi hỏi về thành phần của bộ mô hình hoặc bộ thực hành động cơ, slide liệt kê bảy mục:
- PLC Mitsubishi FX3U: bộ điều khiển trung tâm, nhận lệnh từ HMI, phát xung và đọc phản hồi encoder.
- HMI Mitsubishi GOT1000: nhập tốc độ hoặc vị trí/góc, chọn chiều quay, gửi lệnh START/STOP/RESET và hiển thị trạng thái.
- Động cơ BLDC Servo: động cơ đồng bộ ba pha tạo chuyển động quay.
- Encoder: phát xung pha A/B để phản hồi vị trí, tốc độ và chiều quay.
- Aptomat: bảo vệ khi quá dòng hoặc ngắn mạch và dùng để cô lập nguồn.
- Dây cắm: nối các điểm trên mô hình. Có ba màu đỏ, vàng và đen.
- Bảng cắm dây: cung cấp các lỗ cắm để đấu nối và kiểm tra sơ đồ.

## B1-SLIDE-MOTOR — Cấu tạo riêng của động cơ BLDC Servo
Nguồn: Assets/Scripts/PageTwoPartsController.cs, mô tả «Động cơ BLDC Servo» ở slide 2.
Trạng thái: verified
Từ khóa: cấu tạo động cơ, bên trong động cơ, bản thân motor, rôto, stato, cảm biến Hall
Nội dung:
Riêng động cơ BLDC Servo là động cơ đồng bộ ba pha, kích từ bằng nam châm vĩnh cửu. Động cơ gồm rôto và stato, có tích hợp hệ thống cảm biến Hall.
Liên quan: object_id=motor

## B1-SLIDE-03 — Nguyên lý hoạt động của hệ servo vòng kín
Nguồn: Assets/Scenes/StartScene.unity, slide 3 «Nguyên lý hoạt động».
Trạng thái: verified
Từ khóa: nguyên lý hoạt động, luồng tín hiệu, servo vòng kín, ứng dụng PLC trong mô hình, PLC dùng để làm gì, HMI PLC driver động cơ encoder phản hồi
Nội dung:
Người vận hành nhập lệnh trên HMI và gửi đến PLC. PLC xử lý lệnh và phát xung tốc độ cao đến servo driver. Driver biến đổi tín hiệu thành điện áp ba pha cấp cho động cơ BLDC Servo. Encoder gắn với trục động cơ tạo xung phản hồi về PLC. Phản hồi cho biết chiều quay, tốc độ và vị trí thực tế, giúp giảm sai lệch so với giá trị đặt.

## B1-SLIDE-04 — Hướng dẫn thực hành cắm dây
Nguồn: Assets/Scenes/StartScene.unity, slide 4 «Hướng dẫn thực hành».
Trạng thái: verified
Từ khóa: hướng dẫn thực hành, hướng dẫn cắm dây, cách cắm dây, thao tác, nhấp hai lỗ cắm, bảng cắm dây, dây tự xuất hiện, minh họa
Nội dung:
Trong mô phỏng, nhấp lần lượt vào hai lỗ cắm theo hướng dẫn. Khi chọn đúng cặp, dây nối sẽ tự động xuất hiện trên bảng. Thực hiện theo các nhóm mạch điều khiển, mạch phản hồi và mạch động lực, rồi chuyển sang vận hành để kiểm tra hệ thống.
