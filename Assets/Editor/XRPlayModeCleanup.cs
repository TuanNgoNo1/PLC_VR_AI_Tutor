using UnityEditor;
using UnityEngine.XR.Management;

[InitializeOnLoad]
public static class XRPlayModeCleanup
{
    static XRPlayModeCleanup()
    {
        EditorApplication.playModeStateChanged += OnPlayModeStateChanged;
    }

    private static void OnPlayModeStateChanged(PlayModeStateChange state)
    {
        if (state == PlayModeStateChange.ExitingPlayMode)
        {
            var settings = XRGeneralSettings.Instance;
            if (settings != null && settings.Manager != null && settings.Manager.activeLoader != null)
            {
                settings.Manager.StopSubsystems();
                settings.Manager.DeinitializeLoader();
            }
        }
    }
}
