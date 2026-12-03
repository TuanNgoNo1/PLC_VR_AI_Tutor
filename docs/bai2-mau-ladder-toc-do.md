# Bài 2 · Mô-đun mẫu tính tốc độ

## Nội dung cho panel bài học

**Mục tiêu.** Tính số xung mỗi giây mà chương trình dùng để biểu diễn tốc độ đặt.

### Bước 1 · Dự đoán

Ta muốn động cơ quay **5 vòng mỗi phút**. Trong bài này, một vòng tương ứng **5.000 xung**. Hãy nhân 5 với 5.000 để tính số xung trong một phút, rồi chia cho 60 để đổi sang số xung trong một giây. Ghi kết quả trước khi xem phần tự kiểm tra. Số xung mỗi giây có đơn vị Hz.

### Bước 2 · Xem chương trình làm phép tính

Mở bản sao offline của `Bai2_RS485_TX.gxw` và xem `MAIN`, hoặc đọc bản in mapping mới tại trang PDF 10 và 12. Dùng [file mẫu ba lệnh](../examples/bai2/tinh_toc_do.mnemonic.txt) để tìm đúng đoạn. Mỗi địa chỉ bắt đầu bằng D trong bảng là vị trí chứa một giá trị trong PLC.

| Việc chương trình làm | Lệnh trong MAIN |
| --- | --- |
| Lấy tốc độ đặt ở `D146` nhân 5.000, lưu số xung mỗi phút ở `D150`. | `MUL D146 K5000 D150` |
| Chia số xung mỗi phút cho 60, lưu phần nguyên của kết quả ở `D128`. | `DDIV D150 K60 D128` |
| Chuyển kết quả ở `D128` sang `D100` để phần phát xung sử dụng. | `DMOV D128 D100` |

Bảng trình bày theo đường đi của dữ liệu. File mẫu giữ thứ tự xuất hiện trong bản in. Các dòng được trích từ nhiều rung và cần được đọc cùng điều kiện rung trong MAIN. File văn bản này dùng để học và dò đoạn lệnh trong GX Works2.

### Bước 3 · Tự kiểm tra

| Tốc độ đặt | Số xung trong một phút | Tần số tính được | Giá trị nguyên kỳ vọng ở `D100` sau khi giá trị cập nhật |
| --- | --- | --- | --- |
| 5 RPM | 25.000 | 416,67 Hz | 416 Hz |
| 10 RPM | 50.000 | 833,33 Hz | 833 Hz |

Giá trị trong bảng là kết quả tính theo chương trình. Có thể hoàn thành mô-đun bằng bản in và phép tính. Khi có bản mô phỏng phù hợp, đối chiếu thêm các giá trị trung gian trong chế độ offline. Chức năng đo RPM phản hồi được học ở mô-đun telemetry.

## Phần hỏi AI

Trên Web, hai nút hỗ trợ chuẩn bị câu hỏi theo mô-đun. Khi gửi, Web truyền `lesson_id=bai2`, `module_id=P02`, `step_id=P02_review` và đoạn lệnh người học đang xem trong `selected_text`.

- **Giải thích dễ hiểu.** “Em tính ra 416,67, vì sao chương trình ghi 416?” AI giải thích thương nguyên trong trường hợp số dương, kèm nguồn.
- **Giúp em kiểm tra.** “Tại sao D100 của em bằng 0?” AI hỏi giá trị người học đang thấy ở D146 và D128, rồi gợi ý kiểm tra một bước phù hợp. Giá trị trạm cần được cung cấp trước khi kết luận.

Nguồn đối chiếu nằm trong `MappingCodeLadder_Bai2_2026-11-18_FULL (1).pdf`, trang PDF 10 và 12 và mục [B2-UNIT-001](../kb/bai2/quy-doi.md) trong KB.
