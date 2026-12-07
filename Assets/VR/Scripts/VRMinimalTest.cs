using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.XR;
using UnityEngine.XR.Management;

// Independent smoke test: no XRI, TMP, tutorial or session bootstrap.
public sealed class VRMinimalTest : MonoBehaviour
{
    public Camera eye;
    public Transform rotatingCube;
    XRManagerSettings manager;
    bool ownsLoader;
    readonly XRCameraPresentation presentation = new XRCameraPresentation();

    IEnumerator Start()
    {
        if (eye == null) { Debug.LogError("[VR Minimal] Missing camera."); yield break; }
        XRCameraPresentation.ConfigurePose(eye);
        presentation.Select(eye);
        yield return null;
        manager = XRGeneralSettings.Instance != null ? XRGeneralSettings.Instance.Manager : null;
        if (manager == null)
        {
            Debug.LogError("[VR Minimal] XR Manager settings missing.");
            yield break;
        }
        if (manager.activeLoader == null)
        {
            ownsLoader = true;
            yield return manager.InitializeLoader();
            if (manager.activeLoader == null)
            {
                Debug.LogError("[VR Minimal] No XR loader. Connect Quest Link before Play.");
                yield break;
            }
            if (manager.activeLoader != null) manager.StartSubsystems();
        }
        var inputs = new List<XRInputSubsystem>();
        SubsystemManager.GetSubsystems(inputs);
        foreach (var input in inputs) input.TrySetTrackingOriginMode(TrackingOriginModeFlags.Floor);
        Debug.Log("[VR Minimal] Loader=" + manager.activeLoader.name +
            "; GPU=" + SystemInfo.graphicsDeviceName + "; API=" + SystemInfo.graphicsDeviceType +
            ". Expect red rotating cube, green/blue markers and gray floor. Headset image needs human verification.");
    }

    void Update()
    {
        if (rotatingCube != null) rotatingCube.Rotate(0f, 30f * Time.deltaTime, 0f);
    }

    void LateUpdate() { if (eye != null) presentation.Select(eye); }

    void OnDestroy()
    {
        if (eye != null) { eye.enabled = false; var listener = eye.GetComponent<AudioListener>(); if(listener != null) listener.enabled = false; }
        presentation.Restore();
        if (ownsLoader && manager != null && manager.activeLoader != null && manager.isInitializationComplete)
            manager.DeinitializeLoader();
        ownsLoader = false;
    }
}
