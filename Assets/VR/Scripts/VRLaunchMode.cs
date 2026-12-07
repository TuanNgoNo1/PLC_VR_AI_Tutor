using System;
using UnityEngine;

/// <summary>Shared launch policy for the XR session and onboarding UI.</summary>
public static class VRLaunchMode
{
    public static bool Requested => Resolve(Application.isEditor, Application.platform,
        PlayerPrefs.GetInt("DigitalTwin.M1.EnableVR", 0) == 1, Environment.GetCommandLineArgs());

    public static bool Resolve(bool editor, RuntimePlatform platform, bool editorPreference, string[] arguments)
    {
        if (Array.Exists(arguments, a => a == "-desktop")) return false;
        if (Array.Exists(arguments, a => a == "-vr")) return true;
        if (editor) return editorPreference;
        return platform == RuntimePlatform.WindowsPlayer || platform == RuntimePlatform.Android;
    }
}
