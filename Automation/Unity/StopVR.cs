if (UnityEditor.EditorApplication.isPlayingOrWillChangePlaymode)
    UnityEditor.EditorApplication.isPlaying = false;
UnityEngine.Debug.Log("[VR launcher] Stop requested. Wait for Edit Mode before launching again.");