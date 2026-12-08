using PDTwin.AITutor;
using UnityEngine;

/// <summary>
/// Looping background music for every scene. Loads Resources/Audio/BackgroundMusic and survives
/// scene loads. Ducks while the AI Tutor microphone is recording so the music does not leak into
/// the question audio.
/// </summary>
public sealed class BackgroundMusic : MonoBehaviour
{
    const string ClipPath = "Audio/BackgroundMusic";
    const float Volume = 0.175f;
    const float DuckedVolume = 0.025f;

    static BackgroundMusic instance;
    AudioSource source;
    AITutorPanelView tutor;
    float nextTutorLookup;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    static void Create()
    {
        if (instance != null) return;
        var clip = Resources.Load<AudioClip>(ClipPath);
        if (clip == null) { Debug.LogWarning("[Music] Missing Resources/" + ClipPath); return; }
        var go = new GameObject("BackgroundMusic");
        DontDestroyOnLoad(go);
        instance = go.AddComponent<BackgroundMusic>();
        var source = instance.source = go.AddComponent<AudioSource>();
        source.clip = clip;
        source.loop = true;
        source.playOnAwake = false;
        source.spatialBlend = 0f; // 2D: same level wherever the head is
        source.volume = Volume;
        source.priority = 0;
        source.Play();
    }

    void Update()
    {
        if (tutor == null && Time.unscaledTime >= nextTutorLookup)
        {
            nextTutorLookup = Time.unscaledTime + 1f;
            tutor = FindFirstObjectByType<AITutorPanelView>();
        }
        bool recording = tutor != null && tutor.State == AITutorState.Recording;
        source.volume = Mathf.MoveTowards(source.volume, recording ? DuckedVolume : Volume, Time.unscaledDeltaTime * 2f);
    }
}
