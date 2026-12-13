using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

/// <summary>
/// Runtime-only sound, colour, and music feedback.  It never changes the
/// wiring state; CircuitManager and WireBody remain the owners of that logic.
/// </summary>
[DefaultExecutionOrder(-500)]
public sealed class MultisensoryFeedback : MonoBehaviour
{
    const float ScanInterval = 0.5f;
    static MultisensoryFeedback instance;

    AudioSource uiSource;
    AudioSource resultSource;
    AudioSource musicSource;
    AudioClip hoverClip;
    AudioClip clickClip;
    AudioClip selectClip;
    AudioClip correctClip;
    AudioClip incorrectClip;
    AudioClip stepCompletedClip;
    AudioClip musicClip;
    float nextHoverAt;
    float nextScanAt;
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    static void Register()
    {
        SceneManager.sceneLoaded -= OnSceneLoaded;
        SceneManager.sceneLoaded += OnSceneLoaded;
        SceneManager.activeSceneChanged -= OnActiveSceneChanged;
        SceneManager.activeSceneChanged += OnActiveSceneChanged;
    }

    static void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        if (!IsFeedbackScene(scene)) return;
        EnsureInstance();
    }

    static void OnActiveSceneChanged(Scene previous, Scene current)
    {
        if (instance != null) instance.RefreshForScene(current);
    }

    static bool IsFeedbackScene(Scene scene)
    {
        if (!scene.IsValid()) return false;
        foreach (GameObject root in scene.GetRootGameObjects())
            if (root.GetComponentInChildren<VRMinimalTest>(true) != null) return false;
        return true;
    }

    static void EnsureInstance()
    {
        if (instance != null) return;
        var root = new GameObject("Multisensory Feedback");
        instance = root.AddComponent<MultisensoryFeedback>();
    }

    void Awake()
    {
        if (instance != null && instance != this)
        {
            Destroy(gameObject);
            return;
        }
        instance = this;
        DontDestroyOnLoad(gameObject);
        CreateAudioSources();
    }

    void Start() => RefreshForScene(SceneManager.GetActiveScene());

    void Update()
    {
        if (Time.unscaledTime < nextScanAt) return;
        nextScanAt = Time.unscaledTime + ScanInterval;
        AttachButtonFeedback();
    }

    void CreateAudioSources()
    {
        uiSource = CreateSource("UI Feedback", 0.45f);
        resultSource = CreateSource("Connection Feedback", 0.68f);
        musicSource = CreateSource("Background Music", 0.055f);
        musicSource.loop = true;

        hoverClip = CreateTone("UiHover", 740f, 0.045f, 0.08f);
        clickClip = CreateTone("UiClick", 520f, 0.075f, 0.14f);
        selectClip = CreateTone("WireSelected", 380f, 0.08f, 0.16f);
        correctClip = CreateChord("ConnectionCorrect", new[] { 523.25f, 659.25f, 783.99f }, 0.36f, 0.20f);
        incorrectClip = CreateSequence("ConnectionIncorrect", new[] { 260f, 170f }, 0.18f, 0.28f);
        stepCompletedClip = CreateSequence("StepCompleted", new[] { 523.25f, 659.25f, 783.99f, 1046.5f }, 0.15f, 0.25f);
        musicClip = CreateAmbientLoop();
        musicSource.clip = musicClip;
    }

    AudioSource CreateSource(string sourceName, float volume)
    {
        var child = new GameObject(sourceName);
        child.transform.SetParent(transform, false);
        var source = child.AddComponent<AudioSource>();
        source.playOnAwake = false;
        source.spatialBlend = 0f;
        source.volume = volume;
        source.dopplerLevel = 0f;
        return source;
    }

    void RefreshForScene(Scene scene)
    {
        bool enabled = IsFeedbackScene(scene);
        if (!enabled)
        {
            musicSource.Stop();
            return;
        }

        ApplyMusicState();
    }

    void ApplyMusicState()
    {
        if (musicSource == null) return;
        if (IsFeedbackScene(SceneManager.GetActiveScene()))
        {
            if (!musicSource.isPlaying) musicSource.Play();
        }
        else musicSource.Stop();
    }

    void AttachButtonFeedback()
    {
        foreach (Button button in FindObjectsByType<Button>(FindObjectsInactive.Include, FindObjectsSortMode.None))
        {
            if (button.gameObject.scene != SceneManager.GetActiveScene() ||
                button.GetComponent<ButtonFeedback>() != null) continue;
            button.gameObject.AddComponent<ButtonFeedback>();
        }
    }

    public static void PlayUiHover()
    {
        if (instance == null || Time.unscaledTime < instance.nextHoverAt) return;
        instance.nextHoverAt = Time.unscaledTime + 0.06f;
        instance.uiSource.PlayOneShot(instance.hoverClip);
    }

    public static void PlayUiClick()
    {
        if (instance != null) instance.uiSource.PlayOneShot(instance.clickClip);
    }

    public static void PlayWireEndSelected()
    {
        if (instance != null) instance.resultSource.PlayOneShot(instance.selectClip);
    }

    public static void PlayConnectionResult(WireBody wire, bool correct)
    {
        if (wire == null) return;
        PlayConnectionResult(wire.plugA != null ? wire.plugA.connectedSocket : null,
            wire.plugB != null ? wire.plugB.connectedSocket : null, correct);
    }

    public static void PlayConnectionResult(SocketPoint first, SocketPoint second, bool correct)
    {
        if (instance != null)
            instance.resultSource.PlayOneShot(correct ? instance.correctClip : instance.incorrectClip);
        first?.FlashConnectionFeedback(correct);
        if (second != first) second?.FlashConnectionFeedback(correct);
    }

    public static void PlayStepCompleted()
    {
        if (instance != null) instance.resultSource.PlayOneShot(instance.stepCompletedClip);
    }

    static AudioClip CreateSequence(string clipName, float[] notes, float noteLength, float amplitude)
    {
        const int sampleRate = 44100;
        int samplesPerNote = Mathf.RoundToInt(noteLength * sampleRate);
        var samples = new float[samplesPerNote * notes.Length];
        for (int n = 0; n < notes.Length; n++)
            for (int i = 0; i < samplesPerNote; i++)
                samples[n * samplesPerNote + i] = amplitude * Mathf.Sin(Mathf.PI * i / samplesPerNote)
                    * Mathf.Sin(2f * Mathf.PI * notes[n] * i / sampleRate);
        var clip = AudioClip.Create(clipName, samples.Length, 1, sampleRate, false);
        clip.SetData(samples, 0);
        return clip;
    }

    static AudioClip CreateTone(string clipName, float frequency, float length, float amplitude)
    {
        const int sampleRate = 44100;
        int sampleCount = Mathf.CeilToInt(sampleRate * length);
        var clip = AudioClip.Create(clipName, sampleCount, 1, sampleRate, false);
        var samples = new float[sampleCount];
        for (int i = 0; i < sampleCount; i++)
        {
            float t = i / (float)sampleRate;
            float envelope = Mathf.Sin(Mathf.PI * Mathf.Clamp01(i / (float)(sampleCount - 1)));
            samples[i] = Mathf.Sin(2f * Mathf.PI * frequency * t) * envelope * amplitude;
        }
        clip.SetData(samples, 0);
        return clip;
    }

    static AudioClip CreateChord(string clipName, float[] frequencies, float length, float amplitude)
    {
        const int sampleRate = 44100;
        int sampleCount = Mathf.CeilToInt(sampleRate * length);
        var clip = AudioClip.Create(clipName, sampleCount, 1, sampleRate, false);
        var samples = new float[sampleCount];
        for (int i = 0; i < sampleCount; i++)
        {
            float t = i / (float)sampleRate;
            float envelope = Mathf.Sin(Mathf.PI * Mathf.Clamp01(i / (float)(sampleCount - 1)));
            float value = 0f;
            foreach (float frequency in frequencies) value += Mathf.Sin(2f * Mathf.PI * frequency * t);
            samples[i] = value / frequencies.Length * envelope * amplitude;
        }
        clip.SetData(samples, 0);
        return clip;
    }

    static AudioClip CreateAmbientLoop()
    {
        const int sampleRate = 22050;
        const int seconds = 12;
        int sampleCount = sampleRate * seconds;
        var clip = AudioClip.Create("BackgroundAmbient", sampleCount, 1, sampleRate, false);
        var samples = new float[sampleCount];
        float[] tones = { 110f, 164.81f, 220f };
        for (int i = 0; i < sampleCount; i++)
        {
            float t = i / (float)sampleRate;
            float drift = 0.7f + 0.3f * Mathf.Sin(2f * Mathf.PI * t / seconds);
            float value = 0f;
            foreach (float tone in tones) value += Mathf.Sin(2f * Mathf.PI * tone * t) * 0.018f;
            samples[i] = value * drift;
        }
        clip.SetData(samples, 0);
        return clip;
    }
}

public sealed class ButtonFeedback : MonoBehaviour, IPointerClickHandler
{
    public void OnPointerClick(PointerEventData eventData) => MultisensoryFeedback.PlayUiClick();
}
