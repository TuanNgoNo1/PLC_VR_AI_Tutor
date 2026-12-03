# Sáu vị trí thực hành Bài 2

Project nền là bản GXW có SHA-256 `EA2631BA80378CDD9CB9F1E5A0329D26F48F16FAE9BD5E280898E2A76C50DC59`. Mapping dưới đây đã đối chiếu bản in MAIN 180 trang.

| Module | Step | Ô thực hành | Lệnh hoàn chỉnh trong MAIN | Trang PDF |
| --- | --- | --- | --- | --- |
| P01 | 26 | Lệnh về chiều ngược | `RST Y001` | 9 |
| P02 | 151 | Hằng xung/vòng | `MUL D146 K5000 D150` | 12 |
| P02 | 158 | Hằng giây/phút | `DDIV D150 K60 D128` | 12 |
| P03 | 128 | Hằng độ/vòng | `DDIV D154 K360 D160` | 11 |
| P04 | 3 | Tần số | `DPLSY D100 D110 Y000` | 8 |
| P04 | 3 | Tổng xung | Cùng lệnh DPLSY | 8 |

**MASTER** giữ nguyên bản Server đã khớp hash. **STUDENT** dùng Save As trong GX Works2 với tên riêng, giữ MAIN, tham số và thứ tự rung. Dùng chú thích cho sáu vị trí trên hoặc giao bài qua Web. Build offline, kiểm tra Output, rồi bàn giao bản đã Build cho người phụ trách trạm. Ô trống trên Web chỉ dùng để luyện. Các nhóm step 29–110, 171–250 và 251–340 vẫn cần cho trung chuyển, encoder, reset và RS‑485. Giữ logic tự giữ, dừng và hai test hiện có.
