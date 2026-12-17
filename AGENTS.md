# Unity VR automation

When asked to open `VR_MinimalTest` and enter Play Mode through Unity CLI/MCP,
first run `Automation/Unity/FocusUnity.ps1` directly in PowerShell to restore
and foreground the Unity window and wait 400 ms. Then execute the exact C#
snippet in `Automation/Unity/PlayVRMinimalTest.cs`.
The CLI wrapper `Automation/Unity/PlayVRMinimalTest.ps1` performs both steps.
It requests GameView focus before scheduling Play via `EditorApplication.delayCall`.
Do not use the old immediate `VRMinimalTestBuilder.Open()` followed by
`EditorApplication.isPlaying = true` sequence. See `Automation/Unity/README.md`.
Do not start Play merely to validate edits to this automation.
## Unity VR & Quest 2 Workflow Rules
- **Edit Mode Only:** Chỉ được chỉnh sửa GameObject, component hoặc lưu scene khi `EditorApplication.isPlaying == false`. Tuyệt đối không thao tác trên scene khi Unity đang ở Play Mode.
- **Protect VR Rig:** Không di chuyển, tắt (`SetActive(false)`), đổi tên hoặc xóa các object và component thuộc hệ thống VR gồm `XR Origin`, `Main Camera`, và `Tracked Pose Driver`, trừ khi có yêu cầu cụ thể từ người dùng.
- **Save & Stop for Manual Testing:** Sau khi hoàn tất chỉnh sửa scene (`StartScene`, `Sy_scene`, `VR_MinimalTest`, v.v.), luôn gọi `EditorSceneManager.SaveOpenScenes()` để lưu thay đổi và dừng lại, không tự động kích hoạt Play Mode từ nền để người dùng tự nhấn nút Play nghiệm thu trực tiếp trên kính Quest 2.