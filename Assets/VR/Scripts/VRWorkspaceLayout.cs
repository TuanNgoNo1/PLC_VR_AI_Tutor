using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using PDTwin.Point;

/// <summary>VR-only presentation of the existing lesson controls. Never moves the board or sockets.</summary>
public sealed class VRWorkspaceLayout : MonoBehaviour
{
    static readonly Color Red = new Color32(183, 26, 39, 255);
    static readonly Color Pale = new Color32(252, 239, 240, 255);
    readonly Dictionary<RectTransform, RectState> saved = new();
    readonly Dictionary<GameObject, bool> activeStates = new();
    readonly Dictionary<Canvas, bool> canvasStates = new();
    readonly Vector3[] corners = new Vector3[4];
    GameObject root;
    RectTransform left, right, tutor, heading, navigation, guide, reset, back, overlay, drawer;
    TextMeshProUGUI hmiHelp, tutorTitle, testTitle, testToggleLabel;
    Transform model;
    Renderer[] modelMeshes;
    Renderer display;
    CircuitManager circuit;
    PointRuntimePanel points;
    Canvas hmiCanvas;
    TMP_FontAsset font;
    bool ready;
    VRAITutorMount aiTutor;
    Vector3 layoutViewer;
    bool viewerCaptured;

    // HMI + encoder may extend this fraction of the board width past the board's right edge.
    const float HmiRightSpill = 0.3f;

    struct RectState
    {
        public Transform parent;
        public int sibling;
        public Vector2 min, max, pivot, size, position;
        public Vector3 scale;
        public Quaternion rotation;
    }

    public bool Layout(Camera eye, Quaternion facing)
    {
        if (!ready && !Bind(eye)) return false;
        UpdateLeft();
        aiTutor?.SyncExpansion(points);
        bool expanded = points.DetailsExpanded;
        right.sizeDelta = new Vector2(570, expanded ? 1230 : 440);
        tutor.sizeDelta = new Vector2(570, expanded ? 64 : 520);
        aiTutor?.Fit(tutor.sizeDelta);
        tutorTitle.text = expanded ? "AI Tutor (VR)   +" : "AI Tutor (VR)   −";
        testToggleLabel.text = expanded ? "^  Thu gọn" : "v  Mở rộng";
        Box(overlay, 0, 440, 570, 790);
        Box(drawer, 0, 0, 570, 790);

        // HMI first: its right edge (encoder card beside it) decides where the right column starts.
        float hmiRight = float.NegativeInfinity;
        if (hmiCanvas != null && display != null) PlaceHmi(facing, out hmiRight, out _);

        // Keep VR controls at a physical size.  The old perspective expansion
        // made the guide panel more than two metres tall for this 0.5 m board,
        // putting its lower edge through the room floor.
        var bounds = ProjectBounds(modelMeshes, facing);
        if (!viewerCaptured) { layoutViewer = eye.transform.position; viewerCaptured = true; }
        float rightEdge = bounds.max.x;
        if (!float.IsNegativeInfinity(hmiRight)) rightEdge = Mathf.Max(rightEdge, hmiRight);

        // Place the fixed VR panels beside the table instead of directly in
        // front of it.  Their rotations use the initial standing pose only;
        // they do not track subsequent head movement.
        var desk = GameObject.Find("Desk");
        var deskMeshes = desk != null ? desk.GetComponentsInChildren<Renderer>(true) : null;
        var deskBounds = deskMeshes != null && deskMeshes.Length > 0
            ? ProjectBounds(deskMeshes, facing) : bounds;
        float panelWidth = Mathf.Clamp(bounds.size.x * 0.85f, 0.40f, 0.48f);
        float scale = panelWidth / 570f;
        float floorY = FinishedFloorY();
        float sideGap = 0.12f;
        float panelHeight = left.sizeDelta.y * scale;
        float top = Mathf.Max(bounds.max.y + 0.18f, floorY + panelHeight + 0.12f);
        float leftEdge = deskBounds.min.x;
        float rightBase = Mathf.Max(deskBounds.max.x, rightEdge);
        float panelZ = bounds.center.z + 0.08f;
        Vector3 leftTop = facing * new Vector3(leftEdge - sideGap - panelWidth / 2, top, panelZ);
        Vector3 rightTop = facing * new Vector3(rightBase + sideGap + panelWidth / 2, top, panelZ);
        Quaternion leftRotation = FaceStandingViewer(leftTop);
        Quaternion rightRotation = FaceStandingViewer(rightTop);
        PlaceWorld(left, leftTop, leftRotation, scale);
        PlaceWorld(right, rightTop, rightRotation, scale);

        float tutorHeight = tutor.sizeDelta.y * scale;
        float tutorTop = top - right.sizeDelta.y * scale - 0.05f;
        tutorTop = Mathf.Max(tutorTop, floorY + tutorHeight + 0.10f);
        Vector3 tutorPosition = facing * new Vector3(rightBase + sideGap + panelWidth / 2, tutorTop, panelZ);
        PlaceWorld(tutor, tutorPosition, rightRotation, scale);

        float headerWidth = Mathf.Clamp(bounds.size.x * 2.2f, 0.90f, 1.25f);
        float headerScale = headerWidth / 1500f;
        Vector3 headerPosition = facing * new Vector3((leftEdge + rightBase) * 0.5f,
            top + 180 * headerScale + 0.10f, panelZ);
        PlaceWorld(heading, headerPosition, FaceStandingViewer(headerPosition), headerScale);
        return true;
    }

    static float FinishedFloorY()
    {
        var room = GameObject.Find("Room");
        if (room == null) return 0f;
        var floor = room.GetComponentsInChildren<Renderer>(true)
            .FirstOrDefault(renderer => renderer.name == "bottom");
        return floor != null ? floor.bounds.max.y : 0f;
    }

    bool Bind(Camera eye)
    {
        var roots = gameObject.scene.GetRootGameObjects();
        var transforms = roots.SelectMany(g => g.GetComponentsInChildren<Transform>(true)).ToArray();
        Transform Find(string name) => transforms.FirstOrDefault(t => t.name == name);
        model = Find("3D_Thay_Tien_1");
        circuit = roots.SelectMany(g => g.GetComponentsInChildren<CircuitManager>(true)).FirstOrDefault();
        points = roots.SelectMany(g => g.GetComponentsInChildren<PointRuntimePanel>(true)).FirstOrDefault();
        navigation = Find("StepNavigationBar") as RectTransform;
        guide = Find("GuideCard") as RectTransform;
        reset = Find("ResetStepButton") as RectTransform;
        back = Find("GuideReturnButton") as RectTransform;
        var status = Find("PTITStatusBar") as RectTransform;
        var summary = Find("ScoreSummaryButton") as RectTransform;
        overlay = Find("ScoreDrawerOverlay") as RectTransform;
        drawer = Find("ScoreDrawer") as RectTransform;
        // Wait until business scripts have finished building the existing UI.
        if (model == null || circuit == null || points == null || guide == null || navigation == null ||
            reset == null || back == null || status == null || summary == null || drawer == null ||
            drawer.Find("BodyViewport/Body/TestCard") == null || guide.Find("WireGuide") == null) return false;
        modelMeshes = model.GetComponentsInChildren<MeshRenderer>(true);
        display = modelMeshes.FirstOrDefault(r => r.name == "Display");
        font = guide.GetComponentInChildren<TextMeshProUGUI>(true).font;
        root = new GameObject("VRWorkspace_Canvas", typeof(RectTransform), typeof(Canvas),
            typeof(UnityEngine.UI.GraphicRaycaster), typeof(UnityEngine.XR.Interaction.Toolkit.UI.TrackedDeviceGraphicRaycaster));
        UnityEngine.SceneManagement.SceneManager.MoveGameObjectToScene(root, gameObject.scene);
        var canvas = root.GetComponent<Canvas>();
        canvas.renderMode = RenderMode.WorldSpace;
        canvas.worldCamera = eye;
        canvas.sortingOrder = 5250;
        // Keep the side panels interactive only while they are directly visible.
        // This prevents a ray that rests on the motor from reaching WireGuide.
        root.GetComponent<UnityEngine.XR.Interaction.Toolkit.UI.TrackedDeviceGraphicRaycaster>().checkFor3DOcclusion = true;
        left = Panel("VRWiringPanel", 570, 900);
        right = Panel("VRTestPanel", 570, 440);
        tutor = Panel("VRAITutorPlaceholder", 570, 520);
        heading = Panel("VRHeading", 1500, 180);
        Header(left, "Bảng nối dây – Hướng dẫn", null);
        testTitle = Header(right, "Kiểm tra – Chấm test", () => points.SetDetailsExpanded(!points.DetailsExpanded));
        StyleTestToggle();
        tutorTitle = Header(tutor, "AI Tutor (VR)", () => points.SetDetailsExpanded(!points.DetailsExpanded));
        Header(heading, "Bài thực hành 1 – Đấu nối mạch điều khiển động cơ Servo", null);
        // AI Tutor fills the reserved panel and brings its own header/toggle.
        aiTutor = VRAITutorMount.Create(tutor, eye, circuit);
        if (aiTutor != null) tutorTitle.transform.parent.gameObject.SetActive(false);
        Move(status, heading); Box(status, 0, 62, 1500, 112);
        foreach (var text in status.GetComponentsInChildren<TextMeshProUGUI>(true))
            if (text.transform.parent.name.StartsWith("Status_"))
                text.fontSize = text.name == "Value" ? 22 : text.name == "Detail" ? 16 : 15;
        Move(navigation, left); Box(navigation, 18, 80, 534, 264);
        Hide(navigation.Find("StepConnector"));
        Move(guide, left); Box(guide, 18, 360, 534, 416);
        foreach (Transform child in guide)
            if (child.name != "Heading" && child.name != "WireGuide") Hide(child);
        var guideTitle = guide.Find("Heading").GetComponent<TextMeshProUGUI>();
        Box(guideTitle.rectTransform, 16, 10, 502, 46); guideTitle.fontSize = 25; guideTitle.color = Red;
        var wires = guide.Find("WireGuide").GetComponent<TextMeshProUGUI>();
        Box(wires.rectTransform, 16, 70, 502, 326);
        wires.fontSize = 25; wires.enableWordWrapping = true;
        hmiHelp = Text("HmiInstructions", guide, "Chọn số vòng hoặc số độ bằng − / +.\n\nNhấn SET để xác nhận thông số tương ứng.\n\nChọn chiều Thuận / Ngược, nhấn START để chạy và STOP để dừng.\n\nĐọc yêu cầu Test 1 / Test 2 ở bảng bên phải trước khi bắt đầu chấm.", 24, new Color32(42, 37, 39, 255));
        Box(hmiHelp.rectTransform, 16, 70, 502, 326);
        Move(back, left); Box(back, 20, 810, 255, 66);
        Move(reset, left); Box(reset, 295, 810, 255, 66);
        StyleAction(back); StyleAction(reset);

        Move(summary, right); Box(summary, 20, 66, 530, 54);
        foreach (var text in summary.GetComponentsInChildren<TextMeshProUGUI>(true))
            text.fontSize = text.name == "Value" ? 27 : text.name == "Caption" ? 14 : 18;
        var body = drawer.Find("BodyViewport/Body");
        var submission = body.Find("SubmissionPill") as RectTransform;
        Move(submission, right); Box(submission, 20, 126, 530, 38);
        for (int i = 0; i < 3; i++)
        {
            var row = body.Find("Overview_" + i) as RectTransform;
            Move(row, right); Box(row, 20, 172 + 84 * i, 530, 78);
            foreach (var text in row.GetComponentsInChildren<TextMeshProUGUI>(true))
                text.fontSize = text.name == "Title" ? 20 : text.name == "Score" ? 18 : 14;
            if (i > 0) row.GetComponent<Button>().interactable = true;
        }
        Hide(body.Find("ScoreCard"));
        foreach (Transform child in body) if (child.name == "SectionLabel") Hide(child);
        Hide(drawer.Find("Header"));
        Hide(overlay.Find("Scrim"));
        Move(overlay, right);
        Box(drawer.Find("BodyViewport") as RectTransform, 0, 0, 570, 700);
        var viewport = drawer.Find("BodyViewport").GetComponent<ScrollRect>();
        viewport.scrollSensitivity = 45;
        points.VrWorkspaceEnabled = true;
        points.SetDetailsExpanded(false);
        foreach (var original in roots.SelectMany(g => g.GetComponentsInChildren<Canvas>(true)))
        {
            if (original.name.Contains("HMI")) { hmiCanvas = original; original.worldCamera = eye; }
            if (original.name != "PracticalWorkspace_Canvas" && original.name != "StepNavigation_Canvas" && original.name != "GuideReturn_Canvas") continue;
            canvasStates[original] = original.enabled;
            original.enabled = false;
        }
        ready = true;
        return true;
    }

    void UpdateLeft()
    {
        int step = circuit.VisiblePracticeStepIndex;
        bool operation = step == 3;
        guide.Find("WireGuide").gameObject.SetActive(!operation);
        hmiHelp.gameObject.SetActive(operation);
        guide.Find("Heading").GetComponent<TextMeshProUGUI>().text = operation ? "Hướng dẫn vận hành HMI" : "Hướng dẫn bước " + (step + 1);
        back.gameObject.SetActive(!operation);
        reset.gameObject.SetActive(!operation);
        for (int i = 0; i < 4; i++)
        {
            var button = navigation.Find("Step_" + (i + 1) + "_Button") as RectTransform;
            if (button == null) continue;
            Box(button, 0, i * 66, 534, 58);
            Hide(navigation.Find("Step_" + (i + 1) + "_Border"));
            Hide(navigation.Find("Step_" + (i + 1) + "_Shadow"));
            var label = button.GetComponentInChildren<TextMeshProUGUI>(true);
            Box(label.rectTransform, 12, 0, 510, 58);
            label.enableWordWrapping = true; label.fontSizeMin = 20; label.fontSizeMax = 24;
            label.text = (i + 1) + ". " + new[] { "Đấu nối mạch điều khiển động cơ", "Đấu nối encoder", "Đấu nối mạch lực", "Vận hành HMI" }[i];
            bool selected = i == step;
            var uiButton = button.GetComponent<Button>();
            Color normal = selected ? Red : Color.white;
            button.GetComponent<Image>().color = normal;
            var colors = uiButton.colors; colors.normalColor = normal; colors.selectedColor = normal;
            colors.highlightedColor = selected ? Red : Pale; colors.pressedColor = Pale; uiButton.colors = colors;
            label.color = selected ? Color.white : uiButton.interactable ? new Color32(50, 40, 42, 255) : Color.gray;
        }
    }

    // Distance (m) the HMI sits in front of the 3D HMI screen: flush with it, just clear of the bezel.
    const float HmiForward = 0.015f;

    void PlaceHmi(Quaternion facing, out float rightEdge, out float depth)
    {
        rightEdge = float.NegativeInfinity; depth = 0f;
        var screen = hmiCanvas.transform.Find("HMI_Screen") as RectTransform;
        if (screen == null || screen.childCount == 0) return;
        // Encoder feedback card: beside the HMI on the right, bottom-aligned, instead of below it.
        var status = screen.GetComponentsInChildren<RectTransform>(true).FirstOrDefault(r => r.name == "StatusCard");
        if (status != null && status.parent is RectTransform card)
        {
            var size = status.rect.size;
            Box(status, card.rect.width + 14f, card.rect.height - size.y, size.x, size.y);
        }
        bool found = false; Bounds content = default;
        foreach (var rect in screen.GetComponentsInChildren<RectTransform>(true))
        {
            rect.GetWorldCorners(corners);
            foreach (var point in corners)
            {
                var local = hmiCanvas.transform.InverseTransformPoint(point);
                if (!found) { content = new Bounds(local, Vector3.zero); found = true; } else content.Encapsulate(local);
            }
        }
        if (!found || content.size.x < 1 || content.size.y < 1) return;
        var physical = ProjectBounds(new[] { display }, facing);
        var board = ProjectBounds(modelMeshes, facing);
        // Grow up/right from the physical screen's lower-left corner: sockets stay to the left,
        // the motor below. Height fills the board above the screen; width may spill a little
        // past the board's right edge (the right panels move out to clear it).
        float freeWidth = Mathf.Max(physical.size.x, board.max.x + board.size.x * HmiRightSpill - physical.min.x);
        float freeHeight = Mathf.Max(physical.size.y, board.max.y - physical.min.y);
        float scale = Mathf.Min(freeWidth / content.size.x, freeHeight * 1.05f / content.size.y);
        var center = new Vector3(physical.min.x + content.size.x * scale * 0.5f,
            physical.min.y + content.size.y * scale * 0.5f, physical.min.z - HmiForward);
        hmiCanvas.renderMode = RenderMode.WorldSpace;
        var t = hmiCanvas.transform;
        // Square to the initial standing view direction (fixed, no head tracking). The position
        // above is computed in that same frame, so any extra tilt would shift the panel sideways.
        t.rotation = facing;
        t.localScale = Vector3.one * scale / Mathf.Max(0.000001f, t.parent == null ? 1f : Mathf.Abs(t.parent.lossyScale.x));
        t.position = facing * (center - content.center * scale);
        rightEdge = physical.min.x + content.size.x * scale;
        depth = center.z;
    }

    static Bounds ProjectBounds(IEnumerable<Renderer> renderers, Quaternion rotation)
    {
        bool found = false; Bounds result = default; var inverse = Quaternion.Inverse(rotation);
        foreach (var renderer in renderers)
        {
            var b = renderer.bounds;
            for (int i = 0; i < 8; i++)
            {
                var point = inverse * (b.center + Vector3.Scale(b.extents, new Vector3((i & 1) == 0 ? -1 : 1, (i & 2) == 0 ? -1 : 1, (i & 4) == 0 ? -1 : 1)));
                if (!found) { result = new Bounds(point, Vector3.zero); found = true; } else result.Encapsulate(point);
            }
        }
        return result;
    }

    RectTransform Panel(string name, float width, float height)
    {
        var go = new GameObject(name, typeof(RectTransform), typeof(UnityEngine.UI.Image), typeof(UnityEngine.UI.Outline));
        go.transform.SetParent(root.transform, false);
        var rect = (RectTransform)go.transform; rect.pivot = new Vector2(0.5f, 1f); rect.sizeDelta = new Vector2(width, height);
        go.GetComponent<Image>().color = new Color32(255, 252, 252, 255); go.GetComponent<Image>().raycastTarget = false;
        var outline = go.GetComponent<Outline>(); outline.effectColor = Red; outline.effectDistance = new Vector2(2, -2);
        return rect;
    }

    TextMeshProUGUI Header(RectTransform parent, string title, UnityEngine.Events.UnityAction clicked)
    {
        var go = new GameObject("Header", typeof(RectTransform), typeof(UnityEngine.UI.Image)); go.transform.SetParent(parent, false);
        Box((RectTransform)go.transform, 0, 0, parent.sizeDelta.x, 60);
        go.GetComponent<Image>().color = Red; go.GetComponent<Image>().raycastTarget = clicked != null;
        if (clicked != null) go.AddComponent<UnityEngine.UI.Button>().onClick.AddListener(clicked);
        var label = Text("Title", go.transform, title, 27, Color.white);
        Box(label.rectTransform, 20, 0, parent.sizeDelta.x - 40, 60); label.alignment = TextAlignmentOptions.MidlineLeft;
        return label;
    }
    void StyleTestToggle()
    {
        var header = testTitle.transform.parent;
        Box(testTitle.rectTransform, 20, 0, 330, 60);
        testTitle.fontSize = 25;
        testTitle.enableWordWrapping = false;
        testTitle.enableAutoSizing = true;
        testTitle.fontSizeMin = 22;
        testTitle.fontSizeMax = 25;
        var cue = new GameObject("ExpandCollapseCue", typeof(RectTransform), typeof(UnityEngine.UI.Image), typeof(UnityEngine.UI.Outline));
        cue.transform.SetParent(header, false);
        Box((RectTransform)cue.transform, 370, 8, 180, 44);
        var background = cue.GetComponent<UnityEngine.UI.Image>();
        background.color = Color.white;
        background.raycastTarget = false;
        var border = cue.GetComponent<UnityEngine.UI.Outline>();
        border.effectColor = new Color32(110, 14, 24, 255);
        border.effectDistance = new Vector2(1, -1);
        testToggleLabel = Text("ActionLabel", cue.transform, "v  Mở rộng", 24, Red);
        Box(testToggleLabel.rectTransform, 4, 0, 172, 44);
        testToggleLabel.alignment = TextAlignmentOptions.Center;
        testToggleLabel.enableWordWrapping = false;
        var button = header.GetComponent<UnityEngine.UI.Button>();
        button.targetGraphic = background;
        button.transition = UnityEngine.UI.Selectable.Transition.ColorTint;
        var colors = button.colors;
        colors.normalColor = Color.white;
        colors.highlightedColor = new Color32(255, 229, 171, 255);
        colors.selectedColor = Color.white;
        colors.pressedColor = new Color32(244, 193, 99, 255);
        colors.fadeDuration = 0.08f;
        button.colors = colors;
    }
    TextMeshProUGUI Text(string name, Transform parent, string value, float size, Color color)
    {
        var go = new GameObject(name, typeof(RectTransform), typeof(TextMeshProUGUI)); go.transform.SetParent(parent, false);
        var text = go.GetComponent<TextMeshProUGUI>(); text.font = font; text.text = value; text.fontSize = size; text.color = color;
        text.raycastTarget = false; text.enableWordWrapping = true; return text;
    }
    void StyleAction(RectTransform rect)
    {
        rect.GetComponent<Image>().color = Red;
        var label = rect.GetComponentInChildren<TextMeshProUGUI>(true);
        label.color = Color.white; label.fontSize = 25; label.enableAutoSizing = true;
        label.fontSizeMin = 22; label.fontSizeMax = 25;
    }
    void Save(RectTransform rect)
    {
        if (rect == null || saved.ContainsKey(rect) || rect.IsChildOf(root.transform) && rect.name.StartsWith("VR")) return;
        saved[rect] = new RectState { parent = rect.parent, sibling = rect.GetSiblingIndex(), min = rect.anchorMin, max = rect.anchorMax,
            pivot = rect.pivot, size = rect.sizeDelta, position = rect.anchoredPosition, scale = rect.localScale, rotation = rect.localRotation };
    }
    void Move(RectTransform rect, Transform parent) { Save(rect); rect.SetParent(parent, false); }
    void Box(RectTransform rect, float x, float y, float width, float height)
    {
        if (rect == null) return;
        Save(rect); rect.anchorMin = rect.anchorMax = new Vector2(0, 1); rect.pivot = new Vector2(0, 1);
        rect.anchoredPosition = new Vector2(x, -y); rect.sizeDelta = new Vector2(width, height); rect.localScale = Vector3.one; rect.localRotation = Quaternion.identity;
    }
    void Hide(Transform item)
    {
        if (item == null) return;
        if (!activeStates.ContainsKey(item.gameObject)) activeStates[item.gameObject] = item.gameObject.activeSelf;
        item.gameObject.SetActive(false);
    }
    Quaternion FaceStandingViewer(Vector3 panelPosition)
    {
        // A uGUI canvas is readable when its +Z points AWAY from the viewer (the viewer looks
        // along +Z). Pointing +Z at the viewer shows the back face: mirrored text.
        Vector3 fromViewer = panelPosition - layoutViewer;
        Vector3 direction = Vector3.ProjectOnPlane(fromViewer, Vector3.up);
        if (direction.sqrMagnitude < 0.0001f) return Quaternion.identity;
        float vertical = Mathf.Sign(fromViewer.y) * Mathf.Tan(5f * Mathf.Deg2Rad);
        return Quaternion.LookRotation(direction.normalized + Vector3.up * vertical, Vector3.up);
    }
    static void PlaceWorld(RectTransform rect, Vector3 topCenter, Quaternion rotation, float scale)
    { rect.rotation = rotation; rect.localScale = Vector3.one * scale; rect.position = topCenter; }
    void OnDestroy()
    {
        if (points != null) points.VrWorkspaceEnabled = false;
        foreach (var entry in saved)
        {
            var rect = entry.Key; var s = entry.Value;
            if (rect == null || s.parent == null) continue;
            rect.SetParent(s.parent, false); rect.SetSiblingIndex(s.sibling); rect.anchorMin = s.min; rect.anchorMax = s.max;
            rect.pivot = s.pivot; rect.sizeDelta = s.size; rect.anchoredPosition = s.position; rect.localScale = s.scale; rect.localRotation = s.rotation;
        }
        foreach (var entry in activeStates) if (entry.Key != null) entry.Key.SetActive(entry.Value);
        foreach (var entry in canvasStates) if (entry.Key != null) entry.Key.enabled = entry.Value;
        if (root != null) { if (Application.isPlaying) Destroy(root); else DestroyImmediate(root); }
    }
}
