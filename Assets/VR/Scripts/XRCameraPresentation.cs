using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.XR;
using UnityEngine.Rendering.Universal;

// Component-based camera ownership; works with URP without stereoTargetEye.
public sealed class XRCameraPresentation
{
    readonly Dictionary<Camera, bool> cameras = new();
    readonly Dictionary<AudioListener, bool> listeners = new();

    public void Select(Camera eye)
    {
        foreach (var camera in Object.FindObjectsByType<Camera>(FindObjectsInactive.Include, FindObjectsSortMode.None))
        {
            if (camera == eye) continue;
            camera.GetUniversalAdditionalCameraData().allowXRRendering = false;
            if (!camera.enabled || !camera.gameObject.activeInHierarchy) continue;
            if (!cameras.ContainsKey(camera)) cameras.Add(camera, camera.enabled);
            camera.enabled = false;
        }
        var eyeListener = eye != null ? eye.GetComponent<AudioListener>() : null;
        foreach (var listener in Object.FindObjectsByType<AudioListener>(FindObjectsSortMode.None))
        {
            if (listener == eyeListener || !listener.enabled) continue;
            if (!listeners.ContainsKey(listener)) listeners.Add(listener, listener.enabled);
            listener.enabled = false;
        }
        if (eye != null)
        {
            var data = eye.GetUniversalAdditionalCameraData();
            data.allowXRRendering = true;
            data.renderType = CameraRenderType.Base;
            eye.orthographic = false;
            eye.enabled = true;
        }
        if (eyeListener != null) eyeListener.enabled = true;
    }

    public void Restore()
    {
        foreach (var item in cameras) if (item.Key != null) item.Key.enabled = item.Value;
        foreach (var item in listeners) if (item.Key != null) item.Key.enabled = item.Value;
        cameras.Clear(); listeners.Clear();
    }

    public static void ConfigurePose(Camera eye)
    {
        eye.orthographic = false;
        var data = eye.GetUniversalAdditionalCameraData();
        data.allowXRRendering = true;
        data.renderType = CameraRenderType.Base;
        if (eye.GetComponent<AudioListener>() == null) eye.gameObject.AddComponent<AudioListener>();
        var pose = eye.GetComponent<TrackedPoseDriver>();
        if (pose == null) pose = eye.gameObject.AddComponent<TrackedPoseDriver>();
        pose.trackingType = TrackedPoseDriver.TrackingType.RotationAndPosition;
        pose.updateType = TrackedPoseDriver.UpdateType.UpdateAndBeforeRender;
        if (pose.positionInput.action == null)
            pose.positionInput = new InputActionProperty(new InputAction("Head Position", InputActionType.Value, "<XRHMD>/centerEyePosition"));
        if (pose.rotationInput.action == null)
            pose.rotationInput = new InputActionProperty(new InputAction("Head Rotation", InputActionType.Value, "<XRHMD>/centerEyeRotation"));
        if (pose.trackingStateInput.action == null)
            pose.trackingStateInput = new InputActionProperty(new InputAction("Head Tracking", InputActionType.Value, "<XRHMD>/trackingState"));
        pose.enabled = true;
    }
}
