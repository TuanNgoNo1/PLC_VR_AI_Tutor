using System;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

if (EditorApplication.isPlayingOrWillChangePlaymode)
    throw new InvalidOperationException("Already playing or transitioning. Run StopVR.cmd first and wait for Edit Mode.");
if (EditorApplication.isCompiling || EditorApplication.isUpdating)
    throw new InvalidOperationException("Unity is compiling/importing. Wait and run again.");
if (Array.Exists(Environment.GetCommandLineArgs(), argument => argument == "-desktop"))
    throw new InvalidOperationException("Unity was launched with -desktop. Remove that argument and reopen the Editor.");
for (int i = 0; i < SceneManager.sceneCount; i++)
    if (SceneManager.GetSceneAt(i).isDirty)
        throw new InvalidOperationException("Unsaved scene: " + SceneManager.GetSceneAt(i).name + ". Save it in Unity before running this command.");
var gameViewType = typeof(Editor).Assembly.GetType("UnityEditor.GameView");
if (gameViewType == null) throw new InvalidOperationException("GameView type unavailable; Play was not requested.");
EditorSceneManager.OpenScene("Assets/Scenes/StartScene.unity", OpenSceneMode.Single);
PlayerPrefs.SetInt("DigitalTwin.M1.EnableVR", 1);
PlayerPrefs.Save();
EditorWindow.GetWindow(gameViewType, false, null, true).Focus();
EditorApplication.delayCall += () =>
{
    if (EditorApplication.isCompiling || EditorApplication.isUpdating || EditorApplication.isPlayingOrWillChangePlaymode)
    {
        Debug.LogWarning("[VR launcher] Editor became busy; Play canceled. Run the launcher again when ready.");
        return;
    }
    EditorApplication.isPlaying = true;
};
Debug.Log("[VR launcher] StartScene: VR enabled, GameView focused, Play scheduled. Headset image requires manual verification.");