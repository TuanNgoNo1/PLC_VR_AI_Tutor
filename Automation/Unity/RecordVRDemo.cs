// Quay demo bài thực hành VR.
// Khi Play Mode bắt đầu → tự động quay. Khi dừng Play → dừng quay và lưu file.
// Ảnh frame lưu vào thư mục VRRecordings, cần convert thành video sau.
//
// Hướng dẫn sử dụng:
// 1. Mở Unity Editor
// 2. Chạy StartVR.cmd để vào Play Mode VR
// 3. Hệ thống tự động chụp frame khi Play Mode bắt đầu
// 4. Khi dừng Play Mode, hệ thống dừng chụp và lưu danh sách frame
// 5. Chạy script convert_frames_to_video.py để tạo video từ các frame đã chụp
//
// Lưu ý: Unity Editor không hỗ trợ quay video trực tiếp, nên hệ thống sẽ:
// - Chụp frame mỗi khung hình khi Play Mode đang chạy
// - Lưu frame vào thư mục VRRecordings
// - Tạo file metadata chứa thông tin video cần thiết
// - Người dùng cần convert frame sang video bằng script Python

using System;
using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

public class RecordVRDemo : EditorWindow
{
    const string MenuItem = "Tools/Quay demo VR";

    [MenuItem(MenuItem)]
    static void Open() { GetWindow<RecordVRDemo>("Quay demo VR"); }

    void OnGUI()
    {
        EditorGUILayout.HelpBox(
            "Quay demo VR - Hướng dẫn:\n\n" +
            "1. Mở Unity Editor\n" +
            "2. Chạy StartVR.cmd để vào Play Mode VR\n" +
            "3. Hệ thống tự động chụp frame khi Play Mode bắt đầu\n" +
            "4. Khi dừng Play Mode, hệ thống dừng chụp và lưu frame\n" +
            "5. Chạy script convert_frames_to_video.py để tạo video",
            MessageType.Info);

        EditorGUILayout.Space();

        string folder = GetOutputFolder();
        EditorGUILayout.LabelField("Thư mục lưu frame:", folder);

        int frameCount = GetFrameCount(folder);
        EditorGUILayout.LabelField("Số frame đã có:", frameCount.ToString());

        EditorGUILayout.Space();

        using (new EditorGUILayout.HorizontalScope())
        {
            if (GUILayout.Button("Mở thư mục VRRecordings"))
            {
                if (Directory.Exists(folder))
                    EditorUtility.RevealInFinder(folder);
                else
                    EditorUtility.DisplayDialog("Quay demo VR", "Thư mục chưa tồn tại. Chạy StartVR.cmd để bắt đầu quay.", "OK");
            }

            if (GUILayout.Button("Convert frame thành video"))
            {
                OpenConvertScript();
            }
        }

        EditorGUILayout.Space();
        EditorGUILayout.HelpBox(
            "Trạng thái: " + (EditorApplication.isPlaying ? "ĐANG QUAY" : "ĐANG DỨT - SẴN SÀNG"),
            EditorStyles.helpBox);
    }

    string GetOutputFolder()
    {
        return Path.GetFullPath(Path.Combine(Application.dataPath, "..", "VRRecordings"));
    }

    int GetFrameCount(string folder)
    {
        if (!Directory.Exists(folder)) return 0;
        try
        {
            return Directory.GetFiles(folder, "frame_*.png", SearchOption.TopDirectoryOnly).Length;
        }
        catch
        {
            return 0;
        }
    }

    void OpenConvertScript()
    {
        string scriptPath = Path.Combine(Path.GetDirectoryName(Application.dataPath), "Automation", "Unity", "convert_frames_to_video.py");
        if (File.Exists(scriptPath))
        {
            try
            {
                System.Diagnostics.Process.Start("notepad.exe", scriptPath);
            }
            catch
            {
                EditorUtility.DisplayDialog("Quay demo VR", "Không thể mở script convert. Vui lòng mở thủ công: " + scriptPath, "OK");
            }
        }
        else
        {
            CreateConvertScript();
            EditorUtility.DisplayDialog("Quay demo VR", "Đã tạo script convert_frames_to_video.py. Vui lòng chạy script này sau khi quay xong.", "OK");
        }
    }

    void CreateConvertScript()
    {
        string scriptPath = Path.Combine(Path.GetDirectoryName(Application.dataPath), "Automation", "Unity", "convert_frames_to_video.py");
        Directory.CreateDirectory(Path.GetDirectoryName(scriptPath));

        string scriptContent = @"#!/usr/bin/env python3
# Script convert các frame PNG thành video
# Cách dùng: python convert_frames_to_video.py [output_video.mp4]
# Nếu không có tham số, output là VRRecordings/video_demo.mp4

import os
import sys
import cv2
import glob
from pathlib import Path

def main():
    # Đấu nối đường dẫn thư mục VRRecordings
    script_dir = Path(__file__).parent.resolve()
    project_root = script_dir.parent.parent
    record_folder = project_root / 'VRRecordings'

    output_path = record_folder / 'video_demo.mp4'

    if len(sys.argv) > 1:
        output_path = Path(sys.argv[1])
        if not output_path.suffix:
            output_path = output_path.with_suffix('.mp4')

    # Tìm tất cả frame PNG
    frame_files = sorted(glob.glob(str(record_folder / 'frame_*.png')))

    if not frame_files:
        print(f'Không tìm thấy frame nào trong {record_folder}')
        return

    print(f'Tìm thấy {len(frame_files)} frame')

    # Đọc frame đầu tiên để lấy kích thước
    first_frame = cv2.imread(frame_files[0])
    height, width, layers = first_frame.shape
    size = (width, height)

    print(f'Kích thước video: {size[0]}x{size[1]}')

    # Tạo video writer (FPS 30)
    fourcc = cv2.VideoWriter_fourcc(*'mp4v')
    out = cv2.VideoWriter(str(output_path), fourcc, 30.0, size)

    for i, frame_path in enumerate(frame_files):
        frame = cv2.imread(frame_path)
        if frame is not None:
            out.write(frame)
        if (i + 1) % 100 == 0:
            print(f'Đã xử lý {i + 1}/{len(frame_files)} frame')

    out.release()
    print(f'Đã tạo video thành công: {output_path}')
    print(f'Tổng thời gian video: {len(frame_files) / 30:.2f} giây')

if __name__ == '__main__':
    try:
        main()
    except ImportError:
        print('Cần cài OpenCV: pip install opencv-python')
    except Exception as e:
        print(f'Lỗi: {e}')
";

        File.WriteAllText(scriptPath, scriptContent);
        Debug.Log("[RecordVRDemo] Đã tạo script convert: " + scriptPath);
    }
}

// Class để chụp frame trong Play Mode
// Class này chạy trong Editor context
public static class VRFrameRecorder
{
    static bool isRecording = false;
    static int frameIndex = 0;
    static string recordFolder = "";

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    static void Initialize()
    {
        // Đăng ký callback khi scene load
        EditorApplication.playModeStateChanged += OnPlayModeChanged;
    }

    static void OnPlayModeChanged(PlayModeStateChange change)
    {
        switch (change)
        {
            case PlayModeStateChange.ExitingEditMode:
                // Bắt đầu Play Mode → bắt đầu quay
                StartRecording();
                break;
            case PlayModeStateChange.EnteredPlayMode:
                // Đã vào Play Mode
                break;
            case PlayModeStateChange.ExitingPlayMode:
                // Sẽ thoát Play Mode
                StopRecording();
                break;
            case PlayModeStateChange.EnteredEditMode:
                // Đã thoát Play Mode
                break;
        }
    }

    static void StartRecording()
    {
        if (isRecording) return;

        recordFolder = Path.GetFullPath(Path.Combine(Application.dataPath, "..", "VRRecordings"));
        Directory.CreateDirectory(recordFolder);

        // Xóa frame cũ nếu có
        CleanOldFrames();

        isRecording = true;
        frameIndex = 0;

        Debug.Log("[VRFrameRecorder] Bắt đầu quay VR demo");
        Debug.Log("[VRFrameRecorder] Frame sẽ được lưu vào: " + recordFolder);
    }

    static void StopRecording()
    {
        if (!isRecording) return;

        isRecording = false;

        Debug.Log("[VRFrameRecorder] Đã dừng quay VR demo");
        Debug.Log("[VRFrameRecorder] Tổng số frame: " + frameIndex);
    }

    static void CleanOldFrames()
    {
        try
        {
            foreach (var file in Directory.GetFiles(recordFolder, "frame_*.png", SearchOption.TopDirectoryOnly))
            {
                File.Delete(file);
            }
        }
        catch (Exception e)
        {
            Debug.LogWarning("[VRFrameRecorder] Không thể xóa frame cũ: " + e.Message);
        }
    }

    // Gọi từ Editor loop để chụp frame
    public static void CaptureFrameIfRecording()
    {
        if (!isRecording || !EditorApplication.isPlaying) return;

        string filePath = Path.Combine(recordFolder, $"frame_{frameIndex:D6}.png");

        try
        {
            ScreenCapture.CaptureScreenshot(filePath, 1);
            frameIndex++;

            if (frameIndex % 100 == 0)
            {
                Debug.Log($"[VRFrameRecorder] Đã chụp {frameIndex} frame");
            }
        }
        catch (Exception e)
        {
            Debug.LogError("[VRFrameRecorder] Lỗi khi chụp frame: " + e.Message);
        }
    }
}

// Editor window hook để gọi CaptureFrameIfRecording mỗi frame trong Editor
[InitializeOnLoad]
public class VRFrameRecorderEditorLoop
{
    static VRFrameRecorderEditorLoop()
    {
        EditorApplication.update += () =>
        {
            if (EditorApplication.isPlaying && EditorApplication.isCompiling == false)
            {
                VRFrameRecorder.CaptureFrameIfRecording();
            }
        };
    }
}
