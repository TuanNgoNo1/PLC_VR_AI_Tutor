// Chụp ảnh Bài 1 cho báo cáo đồ án.
// Cách dùng: bỏ file này vào Assets/Editor/ → menu Tools → Chụp ảnh báo cáo.
// Ảnh lưu ở thư mục ReportShots cạnh thư mục Assets, tên file theo số hình trong báo cáo.
// Phím tắt: Ctrl+Shift+K = chụp ảnh đang chọn rồi tự sang ảnh tiếp theo.
// File chỉ chạy trong Editor, không vào bản build.
using System.IO;
using UnityEditor;
using UnityEngine;

public class CaptureReportShots : EditorWindow
{
    enum Src { Game, Scene }

    struct Shot
    {
        public string file, title, how; public Src src;
        public Shot(string f, string t, Src s, string h) { file = f; title = t; src = s; how = h; }
    }

    static readonly Shot[] Shots =
    {
        new Shot("Hinh_4.2_bo_tri_khong_gian", "Bố trí không gian làm việc", Src.Game,
            "Play, bỏ qua hướng dẫn tay cầm, vào bước đấu nối. Đặt camera ở giữa, lùi nhẹ để thấy mô hình, bảng hướng dẫn bên trái và HMI bên phải."),
        new Shot("Hinh_4.3_chon_dau_noi", "Chọn đầu nối bằng tia trỏ", Src.Game,
            "Bước đấu nối mạch điều khiển. Trỏ vào đầu nối Y0 tới khi sáng lên rồi chụp (nếu đang dùng XR Device Simulator: giữ chuột phải để điều khiển tay)."),
        new Shot("Hinh_4.4_phong_thi_nghiem", "Phòng thí nghiệm ảo toàn cảnh", Src.Scene,
            "Không cần Play. Trong cửa sổ Scene, xoay góc nhìn từ phía cửa phòng, thấy cả phòng, bàn và thiết bị. Tắt Gizmos (nút Gizmos trên Scene view) rồi chụp."),
        new Shot("Hinh_4.6a_chao_mung", "Làm quen tay cầm (a): hộp chào mừng", Src.Game,
            "Play lần đầu, chưa bỏ qua hướng dẫn. Chụp hộp chào mừng."),
        new Shot("Hinh_4.6b_vong_tron", "Làm quen tay cầm (b): trỏ vào vòng tròn", Src.Game,
            "Trỏ tia vào vòng tròn phát sáng."),
        new Shot("Hinh_4.6c_bam_trigger", "Làm quen tay cầm (c): bấm Trigger", Src.Game,
            "Giữ tia trên vòng tròn, chụp lúc hộp yêu cầu bấm Trigger hiện."),
        new Shot("Hinh_4.6d_doi_tay", "Làm quen tay cầm (d): đổi tay", Src.Game,
            "Chụp hộp yêu cầu thử tay còn lại."),
        new Shot("Hinh_4.7_hop_thong_tin", "Hộp thông tin thiết bị", Src.Game,
            "Bước đấu nối. Giữ tia trên servo driver hoặc PLC khoảng 1 giây tới khi hộp thông tin hiện."),
        new Shot("Hinh_4.8a_mach_dieu_khien", "Xong mạch điều khiển", Src.Game,
            "Nối đủ 6 cặp bước 1, chụp lúc hộp hoàn thành bước hiện (thấy dây màu)."),
        new Shot("Hinh_4.8b_mach_phan_hoi", "Xong mạch phản hồi", Src.Game,
            "Nối đủ 6 cặp bước 2, chụp lúc hộp hoàn thành bước hiện."),
        new Shot("Hinh_4.8c_mach_dong_luc", "Xong mạch động lực", Src.Game,
            "Nối đủ 3 cặp bước 3, chụp lúc hộp hoàn thành bước hiện."),
        new Shot("Hinh_4.9_HMI", "HMI ba vùng", Src.Game,
            "Bước 4. Quay sang HMI, chụp thẳng để đọc được chữ trên các nút."),
        new Shot("Hinh_4.10a_HMI_test1", "Test 1: HMI đã đặt", Src.Game,
            "Đặt tốc độ 10, SET; số vòng 1, SET; Thuận. Chụp HMI."),
        new Shot("Hinh_4.10b_bang_diem_test1", "Test 1: bảng điểm", Src.Game,
            "Chụp bảng điểm Test 1. Nếu Editor không nối gateway nên chưa có kết quả, chụp bảng điểm ở trạng thái chờ chấm."),
        new Shot("Hinh_4.11a_test2_phaA", "Test 2: sau pha A", Src.Game,
            "Chụp bảng điểm sau pha A (hoặc trạng thái Test 2 nếu không có dữ liệu)."),
        new Shot("Hinh_4.11b_test2_phaB", "Test 2: sau pha B", Src.Game,
            "Chụp bảng điểm sau pha B."),
        new Shot("Hinh_4.11c_xac_nhan_nop", "Hộp xác nhận nộp", Src.Game,
            "Bấm nộp bài, chụp hộp xác nhận (chưa bấm đồng ý)."),
        new Shot("Hinh_4.12_tro_giang_AI", "Bảng trợ giảng AI", Src.Game,
            "Chọn encoder, hỏi “Thiết bị này dùng để làm gì?”, chờ câu trả lời có mã nguồn rồi chụp."),
    };

    int index;
    Vector2 scroll;
    static CaptureReportShots instance;

    static string Folder => Path.GetFullPath(Path.Combine(Application.dataPath, "..", "ReportShots"));

    [MenuItem("Tools/Chụp ảnh báo cáo")]
    static void Open() { instance = GetWindow<CaptureReportShots>("Ảnh báo cáo"); }

    [MenuItem("Tools/Chụp ảnh đang chọn %#k")]
    static void Hotkey()
    {
        if (instance == null) instance = GetWindow<CaptureReportShots>("Ảnh báo cáo");
        instance.CaptureCurrent(true);
    }

    void OnEnable() { instance = this; index = EditorPrefs.GetInt("ReportShotIndex", 0); }

    void OnGUI()
    {
        Directory.CreateDirectory(Folder);
        EditorGUILayout.HelpBox("1) Game view đặt độ phân giải 1920x1080 (menu Free Aspect → +).  2) Đưa cảnh tới đúng trạng thái theo hướng dẫn.  3) Bấm Chụp hoặc Ctrl+Shift+K.", MessageType.Info);
        var s = Shots[index];
        bool done = File.Exists(Path.Combine(Folder, s.file + ".png"));
        GUILayout.Label($"Ảnh {index + 1}/{Shots.Length}: {s.title}  {(done ? "✓ đã có" : "")}", EditorStyles.boldLabel);
        GUILayout.Label($"Nguồn: {(s.src == Src.Game ? "Game view (cần Play)" : "Scene view (không cần Play)")}");
        EditorGUILayout.HelpBox(s.how, MessageType.None);
        using (new EditorGUILayout.HorizontalScope())
        {
            if (GUILayout.Button("← Trước")) Move(-1);
            if (GUILayout.Button("Chụp", GUILayout.Height(30))) CaptureCurrent(true);
            if (GUILayout.Button("Sau →")) Move(1);
        }
        if (GUILayout.Button("Mở thư mục ReportShots")) EditorUtility.RevealInFinder(Folder);
        GUILayout.Space(6);
        scroll = GUILayout.BeginScrollView(scroll);
        for (int i = 0; i < Shots.Length; i++)
        {
            bool ok = File.Exists(Path.Combine(Folder, Shots[i].file + ".png"));
            if (GUILayout.Button($"{(ok ? "✓" : "  ")} {i + 1}. {Shots[i].title}", i == index ? EditorStyles.boldLabel : EditorStyles.label)) { index = i; Save(); }
        }
        GUILayout.EndScrollView();
    }

    void Move(int d) { index = Mathf.Clamp(index + d, 0, Shots.Length - 1); Save(); Repaint(); }
    void Save() => EditorPrefs.SetInt("ReportShotIndex", index);

    void CaptureCurrent(bool advance)
    {
        var s = Shots[index];
        Directory.CreateDirectory(Folder);
        string path = Path.Combine(Folder, s.file + ".png");
        if (s.src == Src.Game)
        {
            if (!EditorApplication.isPlaying) { EditorUtility.DisplayDialog("Ảnh báo cáo", "Ảnh này chụp Game view, cần bấm Play trước.", "OK"); return; }
            ScreenCapture.CaptureScreenshot(path, 1);
        }
        else
        {
            var view = SceneView.lastActiveSceneView;
            if (view == null) { EditorUtility.DisplayDialog("Ảnh báo cáo", "Mở cửa sổ Scene trước.", "OK"); return; }
            var cam = view.camera;
            var rt = new RenderTexture(1920, 1080, 24);
            var old = cam.targetTexture;
            cam.targetTexture = rt; cam.Render(); cam.targetTexture = old;
            RenderTexture.active = rt;
            var tex = new Texture2D(1920, 1080, TextureFormat.RGB24, false);
            tex.ReadPixels(new Rect(0, 0, 1920, 1080), 0, 0); tex.Apply();
            RenderTexture.active = null;
            File.WriteAllBytes(path, tex.EncodeToPNG());
            DestroyImmediate(tex); rt.Release(); DestroyImmediate(rt);
        }
        Debug.Log($"[Ảnh báo cáo] Đã lưu {path}");
        ShowNotification(new GUIContent("Đã chụp: " + s.file));
        if (advance) Move(1);
    }
}
