# Giáo trình Tutor Bài thực hành 2

Lộ trình V3 dành cho người mới gồm một thẻ nhập môn, bốn mô-đun thực hành và phần hướng dẫn hai test. Web dùng dữ liệu bài học trong [lessons.js](../web/assets/lessons.js). Mỗi mô-đun có phần Hiểu, Xem mẫu, Tự làm và Kiểm tra. Mục tiêu thiết kế là 15–20 phút khi trạm đã được chuẩn bị.

| Phần | Người học thực hiện | Tự kiểm tra |
| --- | --- | --- |
| F00 · Nhập môn | Nhận diện PLC, driver, motor, encoder. Đọc một rung ON/OFF và tìm MAIN trong GX Works2. | Nêu được điều kiện, lệnh và vai trò của các ký hiệu X, Y, M, D, K. |
| P01 · Chiều quay | Đọc nhánh thuận, điền một lệnh ở nhánh ngược. | Phân biệt trạng thái Y001 và hai cờ chiều M9/M10. |
| P02 · Tốc độ | Xem mẫu 5 RPM và điền hai hằng số trong nhóm quy đổi. | Đối chiếu 416 Hz ở 5 RPM và 833 Hz ở 10 RPM. |
| P03 · Vòng và góc | Xem một vòng và nửa vòng, điền hằng số của nhóm góc. | Đối chiếu 5.000 xung/vòng, 1.250 xung ở 90° và 2.500 xung ở 180°. |
| P04 · Chạy/dừng | Điền hai toán hạng DPLSY, giữ rung gốc. | Phân biệt tần số và tổng xung, nhận ra điều kiện tự giữ/kết thúc. |
| T01 · Hai test | Thử Test 1 quay thuận một vòng 10 RPM. Test 2 quay thuận rồi ngược 180°, 5 RPM mỗi pha. | Dùng kết quả Unity. Giữ mốc E0 qua hai pha, chờ Unity ghi nhận pha A trước khi sang pha B. |

**Vai trò AI.** Nút Giải thích dễ hiểu hỗ trợ câu hỏi về lý do và ví dụ. Nút Giúp em kiểm tra đưa ngữ cảnh mô-đun và lệnh đang chọn sang Tutor. Với D100 bằng 0, AI giúp đọc các giá trị trung gian người học cung cấp. Cách đoán lỗi từ một ảnh GX Works2 hoặc một frame telemetry nằm ngoài chức năng.

**Tài liệu thực hành.** [Mapping Ladder sinh viên](LADDER_STUDENT_MAPPING.md) đối chiếu sáu vị trí và cách tạo bản luyện tập. [Mẫu tốc độ](bai2-mau-ladder-toc-do.md) dành cho người lần đầu đọc nhóm tính. [Câu hỏi kiểm tra](bai2-cau-hoi-kiem-tra.md) dành cho đánh giá Tutor. [Tài liệu nguồn](SOURCE_REGISTER.md) và [mục cần nghiệm thu](PENDING_VERIFICATION.md) phân biệt nội dung đã xác minh với kết quả cần chạy trên trạm.
