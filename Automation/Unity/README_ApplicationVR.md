# Chạy VR của ứng dụng khi Unity Editor đang mở

## Cách dùng

1. Mở dự án Digital-Twin trong Unity, chờ biên dịch/import xong. Giữ một cửa sổ Unity Editor duy nhất để lệnh focus chọn đúng cửa sổ.
2. Kết nối Quest 2 với laptop qua Quest Link hoặc Air Link và vào môi trường Link.
3. Lưu thay đổi scene bằng Ctrl+S. Nếu đang Play, chạy `StopVR.cmd` và chờ Unity trở về Edit Mode.
4. Tại thư mục gốc dự án, nhấp đúp:
   - `StartVR.cmd`: mở StartScene và chạy VR; dùng luồng hướng dẫn để sang Sy_scene.
   - `PracticeVR.cmd`: mở trực tiếp Sy_scene và chạy VR.
   - `StopVR.cmd`: dừng Play mà không đóng Unity Editor.
5. Đeo kính kiểm tra. Không cần nhấn nút Play. Có thể lặp lại bước 3–4 bất cứ khi nào cần.

Có thể tạo shortcut Windows đến các file .cmd trên Desktop (Send to > Desktop / Create shortcut). Giữ file gốc tại thư mục dự án để đường dẫn tương đối hoạt động.

## Lệnh PowerShell tương đương

Chạy từ thư mục dự án:

```powershell
powershell.exe -NoProfile -ExecutionPolicy Bypass -File .\Automation\Unity\PlayApplicationVR.ps1 -Scene StartScene
powershell.exe -NoProfile -ExecutionPolicy Bypass -File .\Automation\Unity\PlayApplicationVR.ps1 -Scene Sy_scene
powershell.exe -NoProfile -ExecutionPolicy Bypass -File .\Automation\Unity\PlayApplicationVR.ps1 -Scene Stop
```

Chọn một lệnh mỗi lần. ExecutionPolicy Bypass chỉ áp dụng tiến trình PowerShell này, không thay đổi policy hệ thống.

## Trình tự thực hiện

- PowerShell đưa Unity lên Windows foreground, phục hồi nếu bị thu nhỏ và đợi 400 ms qua FocusUnity.ps1.
- Unity CLI gửi C# tới Editor của chính dự án này.
- C# từ chối chạy nếu đang Play, đang compile/import hoặc bất kỳ scene đang mở nào chưa lưu; không tự bỏ thay đổi chưa lưu.
- Mở scene được chọn bằng OpenSceneMode.Single, không mở VR_MinimalTest.
- Bật PlayerPrefs DigitalTwin.M1.EnableVR = 1 để cả camera XR và UI VR dùng cùng chế độ. Cờ này được giữ cho lần chạy sau; muốn desktop, dùng menu Tools > Digital Twin > VR Milestone 1 > Desktop mode.
- Focus GameView rồi hẹn EditorApplication.isPlaying = true qua EditorApplication.delayCall.
- Stop chỉ yêu cầu thoát Play; chờ Editor hoàn tất cleanup/reload trước lượt tiếp theo.

## Giới hạn và xử lý lỗi

Đây vẫn là Play Mode của Unity, không phải bản build hay một runtime XR khác. Khác biệt là đường gửi lệnh và thứ tự focus/scheduling. Không bảo đảm chữa được mọi nguyên nhân đen kính. Khi tạo launcher, chỉ kiểm tra cú pháp/compile dry-run; không tự bật Play để thử.

- Nếu hiện Unsaved scene: lưu scene trong Unity, chạy lại.
- Nếu đang compile/import: đợi xong rồi chạy lại.
- Nếu Windows từ chối foreground focus: đưa Unity ra trước, sau đó thử chạy launcher lại.
- Nếu có nhiều Editor: giữ một Editor của Digital-Twin đang mở.
- Nếu Unity khởi động với -desktop: cần bỏ tham số đó và mở lại Editor một lần. Trường hợp thông thường không cần tắt Editor.
- Nếu phiên Link đã đen từ trước và không hồi phục sau Stop: launcher không bảo đảm phục hồi phiên Link; ngắt/kết nối lại Link trước lượt mới theo cách đã dùng trước đây.
- CLI cần tồn tại tại %LOCALAPPDATA%\Unity\bin\unity.exe và Unity Pipeline của dự án phải hoạt động. Cửa sổ .cmd giữ lại lỗi để đọc nếu lệnh thất bại.