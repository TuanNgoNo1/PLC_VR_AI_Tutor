using System;
using PDTwin.AITutor;
using PDTwin.Point;
using UnityEngine;

/// <summary>
/// Puts the AI_Tutor_VR prefab inside the reserved "VRAITutorPlaceholder" panel of the VR workspace.
/// The tutor stays a nested World Space canvas with its own TrackedDeviceGraphicRaycaster.
/// </summary>
sealed class VRAITutorMount
{
    static readonly string[] StepNames =
        { "Đấu nối mạch điều khiển động cơ", "Đấu nối encoder", "Đấu nối mạch lực", "Vận hành HMI" };

    [Serializable] sealed class UrlOverride { public string baseUrl; }

    readonly RectTransform root;
    readonly AITutorPanelView panel;
    readonly AITutorVoiceClient client;
    readonly CircuitManager circuit;
    readonly float nativeWidth;
    bool lastExpanded;
    int lastStep = -1;

    VRAITutorMount(RectTransform root, AITutorPanelView panel, AITutorVoiceClient client, CircuitManager circuit)
    {
        this.root = root; this.panel = panel; this.client = client; this.circuit = circuit;
        nativeWidth = Mathf.Max(1f, root.sizeDelta.x);
        lastExpanded = panel.IsExpanded;
    }

    /// <summary>Returns null when the config or prefab is missing, so the placeholder stays as before.</summary>
    public static VRAITutorMount Create(RectTransform host, Camera eye, CircuitManager circuit)
    {
        var config = Resources.Load<AITutorVRConfig>("AITutorVRConfig");
        if (config == null || config.tutorPrefab == null)
        {
            Debug.LogWarning("[AI Tutor] Thiếu Resources/AITutorVRConfig hoặc chưa gán prefab; giữ placeholder.");
            return null;
        }
        var instance = UnityEngine.Object.Instantiate(config.tutorPrefab, host, false);
        instance.name = "AI_Tutor_VR";
        var panel = instance.GetComponentInChildren<AITutorPanelView>(true);
        var client = instance.GetComponentInChildren<AITutorVoiceClient>(true);
        if (panel == null || client == null)
        {
            Debug.LogWarning("[AI Tutor] Prefab không có AITutorPanelView/AITutorVoiceClient; giữ placeholder.");
            UnityEngine.Object.Destroy(instance);
            return null;
        }
        if (!string.IsNullOrWhiteSpace(config.baseUrl))
            JsonUtility.FromJsonOverwrite(JsonUtility.ToJson(new UrlOverride { baseUrl = config.baseUrl.Trim() }), client);

        var canvas = instance.GetComponent<Canvas>();
        if (canvas != null) canvas.worldCamera = eye;
        var raycaster = instance.GetComponent<UnityEngine.XR.Interaction.Toolkit.UI.TrackedDeviceGraphicRaycaster>();
        if (raycaster != null) raycaster.checkFor3DOcclusion = false;
        panel.SetInteractionMode(AITutorInteractionMode.VR);
#if UNITY_ANDROID && !UNITY_EDITOR
        if (!UnityEngine.Android.Permission.HasUserAuthorizedPermission(UnityEngine.Android.Permission.Microphone))
            UnityEngine.Android.Permission.RequestUserPermission(UnityEngine.Android.Permission.Microphone);
#endif

        var rect = (RectTransform)instance.transform;
        var mount = new VRAITutorMount(rect, panel, client, circuit);
        rect.anchorMin = rect.anchorMax = new Vector2(0, 1);
        rect.pivot = new Vector2(0, 1);
        rect.localRotation = Quaternion.identity;
        rect.anchoredPosition3D = Vector3.zero;
        client.ReadPracticeState = mount.ReadPracticeState;
        return mount;
    }

    /// <summary>
    /// Keeps the tutor and the test panel mutually exclusive, like the placeholder header did.
    /// The tutor's own +/− toggle drives the test panel; otherwise the test panel drives the tutor.
    /// </summary>
    public void SyncExpansion(PointRuntimePanel points)
    {
        if (panel.IsExpanded != lastExpanded)
        {
            lastExpanded = panel.IsExpanded;
            points.SetDetailsExpanded(!lastExpanded);
        }
        else if (panel.IsExpanded == points.DetailsExpanded)
        {
            if (points.DetailsExpanded) panel.Collapse(); else panel.Expand();
            lastExpanded = panel.IsExpanded;
        }
    }

    /// <summary>Fits the tutor into the host panel (host units → prefab units) and updates the lesson step.</summary>
    public void Fit(Vector2 hostSize)
    {
        float scale = hostSize.x / nativeWidth;
        root.localScale = new Vector3(scale, scale, 1f);
        root.sizeDelta = new Vector2(nativeWidth, hostSize.y / scale);
        root.anchoredPosition3D = Vector3.zero;

        int step = circuit != null ? Mathf.Clamp(circuit.VisiblePracticeStepIndex, 0, 3) : 0;
        if (step == lastStep) return;
        lastStep = step;
        client.SetContext("step_" + (step + 1));
        panel.SetContext("Bước " + (step + 1) + " – " + StepNames[step]);
    }

    AITutorPracticeState ReadPracticeState()
    {
        if (circuit == null) return null;
        return new AITutorPracticeState
        {
            sampled_at = DateTime.UtcNow.ToString("o"),
            visible_step = Mathf.Clamp(circuit.VisiblePracticeStepIndex + 1, 1, 4),
            practice_step = Mathf.Clamp(circuit.currentStepIndex + 1, 1, 4),
            correct_wires = Mathf.Clamp(circuit.completedWires, 0, 100),
            total_wires = Mathf.Clamp(circuit.totalWires, 0, 100),
            wires = Array.Empty<AITutorPracticeState.WireState>()
        };
    }
}
