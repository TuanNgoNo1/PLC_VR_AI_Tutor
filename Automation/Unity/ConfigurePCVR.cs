using System;
using System.Reflection;
using UnityEditor;
using UnityEditor.Build.Profile;
using UnityEngine;
using UnityEngine.Rendering;

if (EditorApplication.isPlayingOrWillChangePlaymode)
    throw new InvalidOperationException("PCVR configuration requires Edit Mode.");
const string path = "Assets/Settings/Build Profiles/Digital-Twin PCVR.asset";
var profile = AssetDatabase.LoadAssetAtPath<BuildProfile>(path);
if (profile == null)
{
    // Unity 6000.3 exposes profile creation through this Editor factory.
    var factory = typeof(BuildProfile).GetMethod("CreateInstance",
        BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic,
        null, new[] { typeof(BuildTarget), typeof(StandaloneBuildSubtarget) }, null);
    if (factory == null) throw new NotSupportedException("Build profile factory unavailable.");
    profile = (BuildProfile)factory.Invoke(null, new object[] { BuildTarget.StandaloneWindows64, StandaloneBuildSubtarget.Player });
    profile.name = "Digital-Twin PCVR";
    AssetDatabase.CreateAsset(profile, path);
}
profile.overrideGlobalScenes = true;
profile.scenes = new[] {
    new EditorBuildSettingsScene("Assets/Scenes/StartScene.unity", true),
    new EditorBuildSettingsScene("Assets/Scenes/Sy_scene.unity", true)
};
EditorUtility.SetDirty(profile);
BuildProfile.SetActiveBuildProfile(profile);
PlayerSettings.SetUseDefaultGraphicsAPIs(BuildTarget.StandaloneWindows64, false);
PlayerSettings.SetGraphicsAPIs(BuildTarget.StandaloneWindows64, new[] { GraphicsDeviceType.Direct3D11 });
PlayerSettings.runInBackground = true;
PlayerSettings.fullScreenMode = FullScreenMode.Windowed;
PlayerSettings.defaultScreenWidth = 1280;
PlayerSettings.defaultScreenHeight = 720;
PlayerSettings.resizableWindow = true;
EditorUserBuildSettings.development = false;
EditorUserBuildSettings.allowDebugging = false;
EditorUserBuildSettings.connectProfiler = false;
EditorUserBuildSettings.SetBuildLocation(BuildTarget.StandaloneWindows64, "Builds/PCVR/Digital-Twin.exe");
AssetDatabase.SaveAssets();
Debug.Log("PCVR_CONFIGURED=" + AssetDatabase.GetAssetPath(BuildProfile.GetActiveBuildProfile()));
