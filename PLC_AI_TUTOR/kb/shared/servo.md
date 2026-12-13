# PLC và hệ servo

## SH-PLC-01 — Vai trò của PLC
Nguồn: Bao_cao_de_tai.docx, §1.7 P0387–0448, T006–007 (KB-0003, CLM-000184).
Trạng thái: verified
Từ khóa: plc, bộ điều khiển lập trình, fx3u, phát lệnh, servo
Nội dung:
PLC phát tín hiệu điều khiển chuyển động đến driver. Driver cấp công suất cho motor, còn encoder cung cấp phản hồi để hệ thống theo dõi vị trí. PLC và driver đảm nhiệm hai chức năng khác nhau.
Liên quan: object_id=plc

## SH-SERVO-01 — Driver, motor và tín hiệu Pulse/Direction
Nguồn: Bao_cao_de_tai.docx, §1.7 P0387–0448, T006–007; 2. Hướng dẫn thí nghiệm thực hành.docx, P0140–0152 (KB-0003, CLM-000184/000227).
Trạng thái: verified
Từ khóa: driver, điều khiển servo, pulse, direction, xung, chiều, công suất
Nội dung:
Trong chế độ Pulse/Direction, tần số xung lệnh xác định tốc độ đặt, còn tín hiệu Direction xác định chiều đặt. Driver nhận lệnh và cấp công suất cho motor. Tốc độ đặt và tốc độ đo từ phản hồi có thể khác nhau.
Liên quan: object_id=driver

## SH-MOTOR-01 — Chức năng của motor servo
Nguồn: Bao_cao_de_tai.docx, §1.7 P0387–0448 (KB-0003, CLM-000184).
Trạng thái: verified
Từ khóa: motor, động cơ, servo, trục, truyền động, tốc độ đặt
Nội dung:
Motor servo tạo chuyển động quay ở trục. Driver điều khiển và cấp công suất cho motor. Encoder phản hồi chuyển động, nên có thể dùng tín hiệu phản hồi để kiểm tra chiều, vị trí và tốc độ thay vì suy ra từ lệnh đặt.
Liên quan: object_id=motor

## SH-ENC-01 — Encoder phản hồi vị trí và chiều
Nguồn: Bao_cao_de_tai.docx, §1.7 P0387–0448; 2. Hướng dẫn thí nghiệm thực hành.docx, P0140–0152 (KB-0003, CLM-000184/000227).
Trạng thái: verified
Từ khóa: encoder, phản hồi, đo vị trí, hai pha, pha A B, lệch pha, chiều quay, góc
Nội dung:
Encoder phản hồi vị trí của trục dưới dạng xung. Encoder tương đối có hai kênh A và B lệch pha; thứ tự hai tín hiệu giúp xác định chiều. Có thể suy ra tốc độ từ độ thay đổi số đếm trong một khoảng thời gian.
Liên quan: object_id=encoder

## SH-ENC-02 — Quy đổi vòng và góc theo số đếm
Nguồn: Bao_cao_de_tai.docx, §1.7 T007 P0426 và §1.8 P0449–0480 (KB-0003, CLM-000185/000186).
Trạng thái: verified
Từ khóa: quy đổi, 5000, count, xung, vòng, góc, độ, 180, 90, ppr, rpm
Nội dung:
Hệ quy đổi trong bài dùng 5000 xung lệnh/vòng và 5000 count phản hồi/vòng. Đây là hai đại lượng khác nhau. Góc dịch chuyển phản hồi bằng chênh lệch count × 360° / 5000; ví dụ 2500 count tương ứng 180° và 1250 count tương ứng 90°. Hệ số của bài không xác nhận PPR trên tem encoder.

## SH-PLC-02 — PLC Mitsubishi FX3U trong tủ điều khiển thực tế
Nguồn: Mitsubishi Electric, FX3U Series User’s Manual – Hardware Edition, JY997D16501, phần I/O, đấu dây, lắp đặt và bảo trì. https://dl.mitsubishielectric.com/dl/fa/document/manual/plc_fx/jy997d16501/jy997d16501y.pdf
Trạng thái: verified
Từ khóa: plc thực tế, fx3u, plc dùng làm gì, plc dùng ở đâu, ngõ vào, ngõ ra, x input, y output, cảm biến, cơ cấu chấp hành, tủ điện
Nội dung:
PLC là bộ điều khiển lập trình trong tủ điều khiển. Nó nhận tín hiệu từ nút nhấn, công tắc, cảm biến và phản hồi thiết bị qua ngõ vào, thực hiện logic chương trình, rồi phát lệnh qua ngõ ra đến driver, đèn báo, rơ-le hoặc cơ cấu chấp hành phù hợp với thiết kế hệ thống. Trong bộ thực hành này, PLC FX3U nhận lệnh vận hành từ HMI, phát Pulse/Direction cho servo driver và đọc phản hồi encoder.

Ở máy thật, PLC thường nằm trong tủ điện của dây chuyền, băng tải, máy đóng gói, trạm lắp ráp hoặc máy có chuyển động tự động. Cách dùng phải dựa vào sơ đồ I/O, loại ngõ ra, điện áp, tải và manual đúng mã PLC. Tài liệu FX3U nêu rõ yêu cầu đấu dây, lắp đặt, tiếp địa và bảo trì cho phần cứng, nên không thể suy ra chân hay điện áp của một hệ khác chỉ từ mô phỏng.
Liên quan: object_id=plc

## SH-HMI-01 — HMI Mitsubishi GOT1000 dùng để giám sát và vận hành
Nguồn: Mitsubishi Electric, GOT1000 Series catalog, mục System Monitor Function và Servo Amplifier setup/monitoring. https://dl.mitsubishielectric.co.jp/dl/fa/document/catalog/got/l08054-gl/l08054i.pdf
Trạng thái: verified
Từ khóa: hmi thực tế, got1000, hmi dùng làm gì, màn hình cảm ứng, giám sát, vận hành, giá trị đặt, alarm, cảnh báo, start stop reset
Nội dung:
HMI là giao diện người vận hành dùng để hiển thị trạng thái, nhập giá trị đặt và gửi yêu cầu vận hành tới hệ điều khiển. GOT1000 có chức năng theo dõi thiết bị PLC và các thiết bị tự động hóa Mitsubishi, hiển thị cảnh báo, tham số và trạng thái truyền thông tùy cấu hình màn hình.

Trong bài này, HMI dùng để đặt RPM, số vòng hoặc góc, chọn chiều quay và gửi START, STOP, RST hoặc RESET DỮ LIỆU. Các nút HMI gửi yêu cầu vào logic PLC hoặc gateway, còn điều kiện cho phép chạy và phản hồi thực tế phải do PLC, driver và các mạch bảo vệ xác nhận. Khi dùng ở máy thật, chỉ nhập giá trị trong giới hạn đã được kỹ sư cấu hình cho máy và đọc cảnh báo trước khi thao tác.
Liên quan: object_id=hmi

## SH-SERVO-02 — Servo driver, motor và điều khiển vòng kín
Nguồn: OMRON, Technical Explanation for Servomotors and Servo Drives, mục Features và System Configuration. https://www.ia.omron.com/data_pdf/guide/14/servo_tg_e_1_1.pdf
Trạng thái: verified
Từ khóa: servo thực tế, servo driver, servo drive, driver dùng làm gì, motor servo, vòng kín, điều khiển vị trí, điều khiển tốc độ, ứng dụng servo
Nội dung:
Hệ servo gồm bộ điều khiển, servo driver, servo motor và cảm biến phản hồi. Servo driver nhận lệnh chuyển động từ bộ điều khiển, dùng phản hồi encoder và trạng thái motor để cấp công suất phù hợp cho motor. Điều khiển vòng kín so sánh giá trị thực với giá trị đặt để điều khiển chính xác tốc độ hoặc vị trí.

Servo phù hợp với cơ cấu cần điều khiển chuyển động chính xác và nhanh, chẳng hạn trục định vị, bàn máy, cơ cấu cấp phôi hoặc bộ truyền động của máy tự động. Trong bộ thực hành, driver là tầng công suất nằm giữa PLC và motor, vì PLC chỉ phát tín hiệu điều khiển và không cấp trực tiếp công suất ba pha cho motor. Việc chọn driver, motor, cáp motor và thông số tuning phải theo đúng bộ thiết bị tương thích.
Liên quan: object_id=driver

## SH-MOTOR-02 — Động cơ BLDC servo và vị trí trong hệ thống
Nguồn: OMRON, Technical Explanation for Servomotors and Servo Drives, mục Features; Assets/Scripts/PageTwoPartsController.cs, mô tả BLDC Servo của bộ thực hành.
Trạng thái: verified
Từ khóa: bldc, động cơ bldc, motor thực tế, motor dùng làm gì, rôto, stato, nam châm vĩnh cửu, động cơ servo, tải cơ khí
Nội dung:
Động cơ BLDC servo biến điện năng do driver cấp thành mô-men và chuyển động quay cho trục hoặc tải cơ khí. Trong bộ thực hành, motor có rôto nam châm vĩnh cửu, stato ba pha và cảm biến Hall. Driver thực hiện chuyển mạch điện tử và điều chỉnh công suất theo lệnh cùng dữ liệu phản hồi.

Motor là phần trực tiếp tạo chuyển động, còn driver là phần điều khiển công suất, PLC là phần logic và encoder là phần đo phản hồi. Khi chẩn đoán, cần tách bốn vai trò này để tìm đúng điểm kiểm tra. Không dùng RPM, công suất định mức, điện áp hay sơ đồ đấu dây của mô phỏng cho một motor thực tế nếu chưa có tem máy và manual đúng model.
Liên quan: object_id=motor

## SH-ENC-03 — Encoder gia tăng đo tốc độ, vị trí và chiều quay
Nguồn: OMRON, Overview of Rotary Encoders và Explanation of Terms. https://www.ia.omron.com/support/guide/34/introduction.html ; https://www.ia.omron.com/support/guide/34/explanation_of_terms.html
Trạng thái: verified
Từ khóa: encoder thực tế, encoder dùng làm gì, encoder gia tăng, incremental encoder, a b, quadrature, xung, vị trí, tốc độ, chiều quay, ppr
Nội dung:
Encoder gia tăng phát chuỗi xung theo chuyển dịch quay của trục. PLC hoặc driver đếm xung để suy ra vị trí tương đối và tốc độ. Hai kênh A/B lệch pha giúp xác định chiều quay dựa trên thứ tự tín hiệu. Giá trị số xung trên vòng phải lấy từ datasheet encoder và cách bộ điều khiển đang đếm xung.

Encoder thường gắn với trục motor hoặc cơ cấu chuyển động trong hệ cần giám sát vị trí và tốc độ. Nó không tự điều khiển motor. Phản hồi encoder được PLC hoặc driver dùng cùng lệnh đặt để kiểm tra sai lệch và hỗ trợ điều khiển vòng kín. Sau khi mất nguồn, encoder gia tăng có thể cần quy trình về gốc để thiết lập lại mốc vị trí tùy kiến trúc máy.
Liên quan: object_id=encoder

## SH-MCB-01 — Aptomat bảo vệ nguồn của hệ thực hành
Nguồn: Schneider Electric, MCB guide, mục chức năng bảo vệ quá dòng. https://eshop.se.com/in/blog/post/mcb-miniature-circuit-breakers-guide.html ; Mitsubishi Electric, FX3U Series User’s Manual – Hardware Edition, sơ đồ đấu dây nguồn ngoài có breaker, fuse và emergency stop. https://dl.mitsubishielectric.com/dl/fa/document/manual/plc_fx/jy997d16501/jy997d16501y.pdf
Trạng thái: verified
Từ khóa: aptomat, mcb, circuit breaker, bảo vệ quá dòng, ngắn mạch, ngắt nguồn, tủ điện, nguồn plc
Nội dung:
Aptomat dạng MCB là thiết bị bảo vệ mạch điện trước quá dòng và được dùng để đóng cắt, cô lập nguồn theo thiết kế tủ điện. Trong hệ điều khiển thực tế, nó nằm ở phần phân phối nguồn, tách với chức năng logic của PLC và chức năng điều khiển công suất của driver.

Trong bộ thực hành, aptomat giúp người học nhận biết vị trí bảo vệ nguồn. Việc chọn đặc tính, dòng định mức, khả năng cắt và sơ đồ phối hợp bảo vệ phụ thuộc vào nguồn cấp, dây dẫn, tải và thiết kế tủ điện. Không coi START hoặc STOP trên HMI là thiết bị cô lập nguồn hay thay thế mạch dừng khẩn.

## SH-WIRING-01 — Phân biệt mạch điều khiển, phản hồi và động lực
Nguồn: Mitsubishi Electric, FX3U Series User’s Manual – Hardware Edition, yêu cầu I/O, đấu dây ngoài và tiếp địa. https://dl.mitsubishielectric.com/dl/fa/document/manual/plc_fx/jy997d16501/jy997d16501y.pdf ; OMRON, Technical Explanation for Servomotors and Servo Drives, sơ đồ cấu hình hệ servo. https://www.ia.omron.com/data_pdf/guide/14/servo_tg_e_1_1.pdf
Trạng thái: verified
Từ khóa: mạch điều khiển, mạch phản hồi, mạch động lực, đấu dây thực tế, dây tín hiệu, dây motor, tiếp địa, shield, pulse direction
Nội dung:
Mạch điều khiển truyền lệnh từ HMI hoặc PLC đến driver. Mạch phản hồi truyền dữ liệu encoder hoặc trạng thái về driver và PLC. Mạch động lực đưa năng lượng từ nguồn và driver đến motor. Ba nhóm có vai trò khác nhau, vì vậy không thể thay thế dây tín hiệu bằng dây động lực hoặc suy ra sơ đồ máy thật từ màu dây trong mô phỏng.

Trong bài, các bước đấu dây tách ba nhóm này để người học hiểu đường đi của lệnh, phản hồi và công suất. Khi làm với thiết bị thật, dùng sơ đồ điện, mã terminal, loại cáp, yêu cầu tiếp địa và quy trình cô lập năng lượng của đúng hệ thống. Manual FX3U cũng yêu cầu cắt nguồn ngoài trước khi vệ sinh hoặc siết lại terminal.
