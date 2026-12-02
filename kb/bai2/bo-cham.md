# Hai test trong bộ chấm Unity

## B2-TEST-001 — Test 1 quay thuận một vòng
Nguồn: Digital-Twin-BaiTH2, Assets/Scripts/Point/Bai2PointController.cs, TelemetryTestCollector.Accept, EvaluateTestOne và mô tả đề.
Trạng thái: verified
Từ khóa: Test 1, thuận, 10 RPM, 5000, encoder, mốc E0, dung sai, chấm
Nội dung:
Test 1 yêu cầu quay thuận một vòng ở 10 RPM. Bộ chấm khóa mốc encoder lúc bắt đầu, thu RPM phản hồi trong pha RUN và xác định encoder ổn định khi STOP. Nó so chênh lệch encoder cuối trừ mốc đầu với +5.000 xung, dung sai ±5 xung. RPM trung vị phải nằm trong ±5% của 10 RPM và ít nhất 80% mẫu chiều được xét phải là chiều thuận. Đây là tiêu chí từ mã nguồn, không phải số đo của một lượt chạy.

## B2-TEST-002 — Test 2 quay 180 độ rồi trở về
Nguồn: Digital-Twin-BaiTH2, Assets/Scripts/Point/Bai2PointController.cs, TelemetryTestCollector.Accept, EvaluateTestTwo và mô tả đề.
Trạng thái: verified
Từ khóa: Test 2, pha A, pha B, quay về, 180 độ, 5 RPM, 2500, encoder, dung sai
Nội dung:
Test 2 có hai pha ở 5 RPM: pha A thuận 180 độ và pha B ngược 180 độ. Gọi E0 là mốc ban đầu, EA là encoder khi dừng sau pha A, EB là encoder khi dừng sau pha B. Bộ chấm so EA−E0 với +2.500 xung, EB−EA với −2.500 xung, EB−E0 với 0; mỗi sai lệch tối đa 5 xung. RPM trung vị của từng pha phải nằm trong ±5% của 5 RPM, và ít nhất 80% mẫu chiều trong từng pha phải đúng chiều yêu cầu. Chỉ về gần mốc đầu chưa đủ để đạt toàn bộ test vì từng pha có tiêu chí riêng.
