using UnityEngine;

/// <summary>
/// Loaded from Resources/AITutorVRConfig. Points the VR workspace at the AI Tutor prefab
/// and holds the backend address reachable from the headset.
/// </summary>
[CreateAssetMenu(menuName = "PDTwin/AI Tutor VR Config", fileName = "AITutorVRConfig")]
public sealed class AITutorVRConfig : ScriptableObject
{
    [Tooltip("Assets/AI_Tutor_UI/Prefabs/AI_Tutor_VR.prefab")]
    public GameObject tutorPrefab;

    [Tooltip("Backend Gemini mà kính truy cập được, ví dụ http://192.168.1.10:8000. Để trống thì dùng Base Url trong prefab.")]
    public string baseUrl = "";
}
