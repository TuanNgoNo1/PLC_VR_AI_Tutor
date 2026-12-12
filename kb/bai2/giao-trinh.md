# Kiến thức theo giáo trình Web Bài 2 (bản 7 module)

## B2-HMI-001 — Nút HMI Bài 1 và ô nhớ MAIN
Nguồn: Digital-Twin, gateway/fxplc_gateway/gateway.py (ánh xạ nút HMI sang bit M và thanh ghi D); MappingCodeLadder_Bai2_2026-11-18_FULL (1).pdf, MAIN step 0, 21, 25, 111, 143, 151, 197, 216, 248.
Trạng thái: verified
Từ khóa: HMI, nút, Bài 1, SET tốc độ, SET số vòng, SET góc, thuận, ngược, START, STOP, RESET, D146, D112, D114, M1, M2, M4, M5, M8, M12, M13, M14, M17, ô nhớ, địa chỉ
Nội dung:
Mỗi nút HMI ở Bài 1 thực chất ghi vào một bit M hoặc thanh ghi D của MAIN: SET tốc độ ghi D146 (RPM đặt); SET số vòng ghi D112 rồi bật M4; SET góc ghi D114 rồi bật M5; Thuận là M2, Ngược là M8; START là M1; STOP là M17 (SET M8029, dừng theo logic, không phải dừng khẩn cấp an toàn); RESET dữ liệu là M12, M13; RST là M14. Bit lệnh được gateway bật khoảng 0,1 giây rồi tắt, giống nhấn rồi nhả. Ở Bài 2 không có HMI: sinh viên tự ghi đúng các ô này bằng Debug → Modify Value trong GX Works2.

## B2-INS-001 — Lệnh MUL
Nguồn: MappingCodeLadder_Bai2_2026-11-18_FULL (1).pdf, MAIN step 111, 121, 151; Mitsubishi JY997D16601 Rev. R, lệnh MUL.
Trạng thái: verified
Từ khóa: MUL, nhân, Multiply, toán hạng, nguồn, đích, D146, K5000, D150, D112, D104, D114, D154, 32 bit
Nội dung:
Tên đầy đủ: MUL = Multiply (nhân). Chức năng: nhân hai số 16 bit, kết quả 32 bit cất vào 2 thanh ghi liên tiếp (đích và đích+1). Toán hạng: nguồn 1, nguồn 2, đích. Ví dụ trong MAIN: step 151 MUL D146 K5000 D150 nghĩa là lấy RPM trong D146 nhân 5000 cất vào D150–D151 (xung/phút; 10 RPM cho 50.000, vượt 32.767 nên cần 32 bit). Step 111 MUL D112 K5000 D104 (số vòng × 5000 = số xung, nhánh M4). Step 121 MUL D114 K5000 D154 (góc × 5000). Liên quan: kết quả D150 đi tiếp vào DDIV ở step 158; D154 đi vào DDIV ở step 128.

## B2-INS-002 — Lệnh DDIV
Nguồn: MappingCodeLadder_Bai2_2026-11-18_FULL (1).pdf, MAIN step 128, 158; Mitsubishi JY997D16601 Rev. R, lệnh DIV.
Trạng thái: verified
Từ khóa: DDIV, DIV, chia, Divide, thương, số dư, D150, K60, D128, D154, K360, D160, 416, 833
Nội dung:
Tên đầy đủ: DIV = Divide (chia), chữ D đứng trước = double-word 32 bit. Chức năng: chia nguyên, thương vào 2 word đích, số dư vào 2 word kế tiếp. Toán hạng: số bị chia, số chia, đích. Ví dụ trong MAIN: step 158 DDIV D150 K60 D128: xung/phút chia 60 giây ra tần số Hz trong D128 (10 RPM: 50.000 ÷ 60 = 833; 5 RPM: 25.000 ÷ 60 = 416, phần lẻ bị bỏ vì chia nguyên). Step 128 DDIV D154 K360 D160: góc × 5000 chia 360 ra số xung theo góc (180° → 2500). Lỗi hay gặp: nhầm K60 với K360. Liên quan: D128 được DMOV sang D100 ở step 30; D160 được MOV sang D104 ở step 143.

## B2-INS-003 — Lệnh DMOV và MOV
Nguồn: MappingCodeLadder_Bai2_2026-11-18_FULL (1).pdf, MAIN step 30, 39, 143.
Trạng thái: verified
Từ khóa: DMOV, MOV, Move, sao chép, chép, D128, D100, D104, D110, D160, 32 bit, 16 bit
Nội dung:
Tên đầy đủ: MOV = Move (sao chép), chữ D = sao chép 32 bit (2 word liền nhau). Chức năng: chép giá trị nguồn sang đích, nguồn giữ nguyên. Toán hạng: nguồn, đích. Ví dụ trong MAIN: step 30 DMOV D128 D100 đưa tần số vừa tính vào toán hạng tần số của DPLSY; step 39 DMOV D104 D110 đưa số xung mục tiêu vào toán hạng số xung của DPLSY; step 143 MOV D160 D104 (16 bit, nhánh M5) chép số xung theo góc vào D104. Liên quan: các lệnh này nằm sau tiếp điểm M8000 nên chạy ở mọi vòng quét.

## B2-INS-004 — Lệnh DPLSY
Nguồn: MappingCodeLadder_Bai2_2026-11-18_FULL (1).pdf, MAIN step 0–20; Mitsubishi JY997D16601 Rev. R, §13 lệnh PLSY.
Trạng thái: verified
Từ khóa: DPLSY, PLSY, phát xung, Pulse Y, D100, D110, Y000, M8029, tần số, số xung, cổng ra
Nội dung:
Tên đầy đủ: PLSY = Pulse Y output, chữ D = toán hạng 32 bit. Chức năng: phát một chuỗi xung có tần số và tổng số xung định trước ra một cổng Y. Toán hạng: tần số (Hz), tổng số xung, cổng ra. Ví dụ trong MAIN step 0: DPLSY D100 D110 Y000, điều kiện (M1 hoặc M11) và KHÔNG M8029, kèm OUT M11 để tự duy trì. Phát đủ số xung thì M8029 bật, tiếp điểm thường đóng M8029 ngắt rung nên động cơ dừng. Thời gian chạy lý tưởng = D110 ÷ D100 (Test 1: 5000 ÷ 833 ≈ 6 giây). D110 = 0 thì không có xung ra. Liên quan: D100 từ DMOV step 30, D110 từ DMOV step 39, Y001 chọn chiều.

## B2-INS-005 — SET, RST và OUT
Nguồn: MappingCodeLadder_Bai2_2026-11-18_FULL (1).pdf, MAIN step 0, 17, 21, 25; Mitsubishi JY997D16601 Rev. R, §7.13.
Trạng thái: verified
Từ khóa: SET, RST, OUT, cuộn dây, giữ trạng thái, Y001, M9, M10, M11, M6, M7, reset
Nội dung:
OUT: bit ON khi rung thông, tự OFF khi rung ngắt, không giữ trạng thái (ví dụ OUT M11 ở step 0). SET: bật bit và giữ ON kể cả khi điều kiện đã mất. RST: đưa bit về OFF (hoặc bộ đếm về 0) và giữ. Ví dụ trong MAIN: step 21 M2 → SET Y001, SET M9, RST M10 (chọn thuận); step 25 M8 → RST Y001, SET M10, RST M9 (chọn nghịch); step 17 cạnh lên M8029 → RST M6, RST M7 (xóa cờ chế độ sau mỗi lần chạy xong, nên phải bật lại M4 hoặc M5 trước lần chạy sau). Vì M2/M8 chỉ bật rồi tắt, MAIN phải dùng SET/RST để PLC nhớ chiều đã chọn; nếu dùng OUT thì nhả nút là mất.

## B2-LAD-006 — Cách đọc một lệnh và vòng quét
Nguồn: MappingCodeLadder_Bai2_2026-11-18_FULL (1).pdf, MAIN step 0–340 và END; Mitsubishi JY997D16601 Rev. R, chương 4.
Trạng thái: verified
Từ khóa: đọc lệnh, toán hạng, nguồn, đích, K, H, D, hằng số, vòng quét, scan, thứ tự, trễ một vòng quét, M8000, END
Nội dung:
Một lệnh gồm tên lệnh rồi các toán hạng; đích (ô nhận kết quả) luôn đứng cuối. D146 là địa chỉ ô nhớ (bên trong có thể là 5 hay 10); K5000 là chính con số 5000; H50 là hằng hệ 16. PLC chạy MAIN theo vòng quét: đọc đầu vào, thực hiện từ step 0 tới END (340), cập nhật đầu ra, rồi lặp lại liên tục. Lệnh ở step nhỏ chạy trước step lớn trong cùng vòng quét. Vì DMOV D128 D100 ở step 30 đứng trước DDIV ở step 158, khi đổi D146 thì D100 nhận giá trị mới chậm một vòng quét (vài mili giây). M8000 luôn ON khi PLC ở RUN.

## B2-GX-003 — Mở dự án, MAIN và Build
Nguồn: Digital-Twin-BaiTH2, Assets/Scripts/StartScreenController.cs (trang Tạo dự án mới, Ladder Editor, Compile & Build); Báo cáo đồ án Chương 3, Bài 2 bước 1–3.
Trạng thái: verified
Từ khóa: Guacamole, đăng nhập, Project, Open, New, FXCPU, FX3U, Simple Project, Navigation, MAIN, Program, POU, Build, F4, Compile, Output, Error, lỗi biên dịch
Nội dung:
Đăng nhập Apache Guacamole bằng tài khoản được cấp để mở GX Works2 trên máy từ xa. Mở dự án được cấp bằng Project → Open; nếu phải tạo mới: Project → New, Series FXCPU, Type FX3U/FX3UC, Project Type Simple Project, Language Ladder, OK. Ở cột Navigation bấm nút Project, mở Program → MAIN (dự án dùng nhãn là POU → Program → MAIN), nhấp đúp để mở tab MAIN. Biên dịch bằng Compile → Build hoặc F4, đọc dòng cuối cửa sổ Output: hợp lệ khi Error 0. Có lỗi thì nhấp đúp dòng lỗi để tới rung sai; với dự án được cấp sẵn thì báo giảng viên, không tự sửa. Chỉ nạp khi không còn lỗi.

## B2-GX-004 — COM3, Connection Destination và Connection Test
Nguồn: Digital-Twin-BaiTH2, Assets/Scripts/StartScreenController.cs (trang 6.1 Xác định cổng COM, 6.2 Cấu hình, ảnh 04_connection_setup); Báo cáo đồ án Chương 3, Bài 2 bước 4 và bảng vai trò COM3/COM5.
Trạng thái: verified
Từ khóa: COM3, COM5, cổng COM, Device Manager, Ports, Connection Destination, Connection1, Serial USB, RS-232C, 115.2Kbps, Transfer Setup, Connection Test, kết nối, lỗi kết nối
Nội dung:
COM3 nối GX Works2 với PLC để lập trình và giám sát; COM5 đưa dữ liệu RS485 từ PLC về cho Unity. Không dùng COM5 thay COM3, và COM3 không được hai chương trình giữ cùng lúc: phải chờ gateway Bài 1 nhả COM3 xong. Kiểm tra cổng: Device Manager → Ports (COM & LPT), tìm dòng (COM3). Cấu hình: ở đáy cột Navigation bấm Connection Destination, nhấp đúp Connection1; trong Transfer Setup Connection1 nhấp đúp Serial USB, chọn RS-232C, COM Port = COM 3, Transmission Speed = 115.2Kbps (hoặc theo trạm), OK; rồi bấm Connection Test. Thất bại thì kiểm tra cổng COM, tốc độ, driver cáp, loại CPU, và phần mềm khác đang giữ cổng; thử lại tối đa 2 lần rồi báo giảng viên.

## B2-GX-005 — Write to PLC và Monitor
Nguồn: Digital-Twin-BaiTH2, Assets/Scripts/StartScreenController.cs (trang Write to PLC, Monitor Mode, ảnh 05_write_to_plc, 06_monitor_mode); Báo cáo đồ án Chương 3, Bài 2 bước 4–5.
Trạng thái: verified
Từ khóa: Write to PLC, Online, nạp, Execute, RUN, STOP, Monitor, F3, Start Monitoring, giám sát, tô sáng
Nội dung:
Chỉ nạp khi đề yêu cầu: Online → Write to PLC, chọn Write, tick Program → MAIN (thêm Parameter, Device Comment nếu được yêu cầu), Execute, chọn Yes khi được hỏi dừng PLC hoặc ghi đè, chờ xong, Close, chuyển PLC sang RUN. Không ngắt kết nối hay đóng GX Works2 khi đang ghi. Sau mỗi lần sửa chương trình phải Build rồi nạp lại. Monitor: nhấn F3 hoặc nút Start Monitoring; tiếp điểm, cuộn dây đang ON được tô sáng, dưới thanh ghi D hiện giá trị hiện tại. Không thấy màu hay số tức là chưa kết nối thành công.

## B2-GX-006 — Modify Value
Nguồn: Digital-Twin-BaiTH2, Assets/Scripts/StartScreenController.cs (trang Debug → Modify Value và bảng bit lệnh); ảnh chụp cửa sổ Modify Value trên máy trạm ngày 07/12/2026.
Trạng thái: verified
Từ khóa: Modify Value, Debug, Force, dừng động cơ, M17, M8029, đổi giá trị, ghi giá trị, Device/Label, Data Type, Word Signed, DEC, Value, Set, bit, ON, OFF, Execution Result, Close, nút Set mờ
Nội dung:
Trong Monitor, nhấp chuột phải vào ô nhớ → Debug → Modify Value (hoặc menu Debug → Modify Value). Thanh ghi D: gõ địa chỉ vào Device/Label (ví dụ D146), Data Type Word[Signed], chọn DEC, nhập Value, bấm Set. Bit M: gõ địa chỉ (ví dụ M2), bấm ON, thấy bit sáng trên Monitor rồi bấm OFF ngay (giống nhấn rồi nhả nút HMI). Bảng Execution Result lưu các lần đã ghi. Lưu ý: kiểm tra đúng địa chỉ trước khi ghi; không bật đồng thời lệnh đối nghịch (M2 và M8); đưa bit lệnh về OFF; không sửa tham số khi đang phát xung; không tự ý Force bit hệ thống M8xxx (M8029 do PLC tự bật khi phát đủ xung). Muốn dừng động cơ theo chương trình thì bật rồi tắt M17 (dừng theo logic, SET M8029); dừng khẩn cấp dùng nút dừng khẩn cấp của trạm theo quy trình phòng thí nghiệm.

## B2-TEST-003 — Thao tác Test 1 và Test 2 trên GX Works2 và Unity
Nguồn: Báo cáo đồ án Chương 3, Bài 2 bước 6–10; Digital-Twin-BaiTH2, Assets/Scripts/Point/PointRuntimePanel.cs (nút BẮT ĐẦU CHẤM TEST 1, XEM LẠI VÀ NỘP), Bai2PointController.cs.
Trạng thái: verified
Từ khóa: Test 1, Test 2, trình tự, thứ tự, bắt đầu chấm, BẮT ĐẦU CHẤM, pha A, pha B, chấm lại, nộp, D146 = 10, D112 = 1, D114 = 180, D100 = 833, D110 = 5000, 2500, 416
Nội dung:
Test 1 (thuận 1 vòng, 10 RPM): khi động cơ dừng và Unity có dữ liệu mới, Modify Value D146 = 10, D112 = 1; M2 ON rồi OFF; M4 ON rồi OFF; kiểm tra trên Monitor D100 = 833, D110 = 5000; sang Unity bấm BẮT ĐẦU CHẤM TEST 1 (chỉ bấm được khi động cơ không chạy); về GX Works2 bật M1 rồi tắt; chờ khoảng 6 giây tới khi dừng và Unity ghi nhận. Test 2 (180° thuận rồi 180° nghịch, 5 RPM): D146 = 5, D114 = 180; pha A: M2, M5 ON/OFF, kiểm D100 = 416, D110 = 2500, bắt đầu chấm trên Unity rồi M1 ON/OFF; chờ Unity ghi nhận pha A, không reset encoder; pha B: M8 ON/OFF, bật lại M5 (cờ chế độ bị xóa sau lần chạy trước), rồi M1 ON/OFF. Chưa đạt và còn lượt thì bấm CHẤM LẠI; xong cả hai Test thì XEM LẠI VÀ NỘP. Thứ tự đúng: đặt số → chọn chiều và chế độ → bắt đầu chấm → START (M1).
