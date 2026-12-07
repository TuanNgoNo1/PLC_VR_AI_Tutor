using System;
using System.Collections;
using System.Collections.Generic;
using System.Reflection;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.XR.Management;

// Explicit, hardware-free regression checks. Never initializes OpenXR or saves a scene.
public static class XRM1OfflineValidation
{
    const BindingFlags Private = BindingFlags.NonPublic | BindingFlags.Instance | BindingFlags.Static;
    static FieldInfo Field(string name) => typeof(XRM1Session).GetField(name, Private);
    static object Call(XRM1Session target, string name, params object[] args) =>
        typeof(XRM1Session).GetMethod(name, Private).Invoke(target, args);

    public static string[] Run()
    {
        if (EditorApplication.isPlayingOrWillChangePlaymode || Field("ownedManager").GetValue(null) != null)
            throw new InvalidOperationException("Run only in Edit mode with no owned XR loader.");
        var results = new List<string>();
        void Check(bool ok, string name) { if (!ok) throw new Exception("FAIL: " + name); results.Add("PASS: " + name); }
        var previous = SceneManager.GetActiveScene();
        var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Additive);
        var manager = ScriptableObject.CreateInstance<XRManagerSettings>();
        var loader = ScriptableObject.CreateInstance<XRM1OfflineLoader>();
        manager.automaticLoading = manager.automaticRunning = false;
        try
        {
            SceneManager.SetActiveScene(scene);
            var cameraObject = new GameObject("Offline desktop", typeof(Camera), typeof(AudioListener));
            var camera = cameraObject.GetComponent<Camera>();
            var listener = cameraObject.GetComponent<AudioListener>();
            camera.cullingMask = 12345; camera.backgroundColor = Color.magenta;
            camera.clearFlags = CameraClearFlags.SolidColor; camera.tag = "MainCamera";
            listener.enabled = false;
            var session = new GameObject("Offline session").AddComponent<XRM1Session>();
            Call(session, "PrepareDesktop");
            Check(camera.enabled && camera.cullingMask == 12345 && camera.backgroundColor == Color.magenta,
                "waiting for XR does not black out desktop");
            var presentation = new XRCameraPresentation();
            presentation.Select(null);
            Check(!camera.enabled && !listener.enabled, "desktop components disabled before XR starts");
            presentation.Restore();
            camera.orthographic = true;
            XRCameraPresentation.ConfigurePose(camera);
            var pose = camera.GetComponent<UnityEngine.InputSystem.XR.TrackedPoseDriver>();
            Check(!camera.orthographic && pose != null && pose.enabled &&
                pose.trackingType == UnityEngine.InputSystem.XR.TrackedPoseDriver.TrackingType.RotationAndPosition &&
                pose.positionInput.action != null && pose.rotationInput.action != null,
                "XR camera uses perspective and position/rotation input pose driver");
            camera.enabled = false; camera.tag = "Untagged"; camera.cullingMask = 0; listener.enabled = true;
            Call(session, "RollbackInitialization");
            Check(camera.enabled && camera.CompareTag("MainCamera") && camera.cullingMask == 12345 &&
                !listener.enabled,
                "failure restores camera, tag and prior audio state");

            manager.TryAddLoader(loader);
            if (manager.activeLoader == null) manager.InitializeLoaderSync();
            if (manager.activeLoader != null) manager.StartSubsystems();
            Check(manager.activeLoader == loader && loader.starts == 1, "fake loader initialized without headset");
            Call(null, "ShutdownOwnedLoader");
            Check(loader.stops == 0 && manager.activeLoader == loader, "external loader not stopped");
            Field("ownedManager").SetValue(null, manager); Field("subsystemsStarted").SetValue(null, true);
            Field("ready").SetValue(session, true);
            UnityEngine.Object.DestroyImmediate(session.gameObject);
            Check(manager.activeLoader == loader && loader.stops == 0, "scene handoff retains owned loader");
            Call(null, "OnPlayModeChanged", PlayModeStateChange.ExitingPlayMode);
            Check(manager.activeLoader == null && loader.stops == 1 && loader.deinitializes == 1,
                "exiting Play releases loader even after session object is gone");
            Call(null, "ShutdownOwnedLoader");
            Check(loader.stops == 1 && loader.deinitializes == 1, "shutdown is idempotent");
            Check(Field("ownedManager").GetValue(null) == null && !(bool)Field("subsystemsStarted").GetValue(null),
                "ownership cleared for next Play");
            if (manager.activeLoader == null) manager.InitializeLoaderSync();
            if (manager.activeLoader != null) manager.StartSubsystems();
            Field("ownedManager").SetValue(null, manager);
            Call(null, "ShutdownOwnedLoader");
            Check(loader.starts == 2 && loader.stops == 2 && loader.deinitializes == 2, "second loader lifecycle is clean");
            // Simulate XRPlayModeCleanup having already released the loader.
            Field("ownedManager").SetValue(null, manager);
            Field("subsystemsStarted").SetValue(null, true);
            Call(null, "ShutdownOwnedLoader");
            Check(loader.stops == 2 && loader.deinitializes == 2 && Field("ownedManager").GetValue(null) == null,
                "already released loader is not stopped or deinitialized again");

            UnityEngine.Object.DestroyImmediate(cameraObject);
            var failing = new GameObject("Missing camera session").AddComponent<XRM1Session>();
            // Start() must finish and signal the guidance fallback even without a scene camera.
            var start = (IEnumerator)Call(failing, "Start");
            int moves = 0; while (start.MoveNext() && moves++ < 10) { }
            Check(failing.InitializationFinished && moves < 10, "missing camera completes fallback instead of hanging");
            return results.ToArray();
        }
        finally
        {
            Call(null, "ShutdownOwnedLoader");
            if (manager != null && manager.activeLoader != null && manager.isInitializationComplete) manager.DeinitializeLoader();
            UnityEngine.Object.DestroyImmediate(manager); UnityEngine.Object.DestroyImmediate(loader);
            SceneManager.SetActiveScene(previous); EditorSceneManager.CloseScene(scene, true);
        }
    }
}

public sealed class XRM1OfflineLoader : XRLoader
{
    public int starts, stops, deinitializes;
    public override T GetLoadedSubsystem<T>() => null;
    public override bool Initialize() => true;
    public override bool Start() { starts++; return true; }
    public override bool Stop() { stops++; return true; }
    public override bool Deinitialize() { deinitializes++; return true; }
}
