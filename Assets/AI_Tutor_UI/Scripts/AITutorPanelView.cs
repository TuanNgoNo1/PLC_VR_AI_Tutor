using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace PDTwin.AITutor
{
    public enum AITutorState { Ready, Recording, Transcribing, Searching, Answered, Error }
    public enum AITutorInteractionMode { Desktop, VR }

    public sealed class AITutorPanelView : MonoBehaviour
    {
        [SerializeField] private Text contextLabel, statusLabel, micTitle, micHint, controlHint, toggleLabel, modeLabel;
        [SerializeField] private Button toggle;
        [SerializeField] private GameObject body;
        [SerializeField] private ScrollRect scroll;
        [SerializeField] private AITutorMessage userMessage, assistantMessage;
        [SerializeField] private PushToTalkButton microphone;
        [SerializeField] private Image microphoneFill, microphoneBorder;
        [SerializeField] private AITutorInteractionMode interactionMode;

        internal static readonly Color Red = new Color32(230, 0, 18, 255);
        internal static readonly Color BrightRed = new Color32(255, 51, 68, 255);
        internal static readonly Color HoverRed = new Color32(201, 0, 22, 255);
        internal static readonly Color LightRed = new Color32(255, 240, 241, 255);
        internal static readonly Color Ink = new Color32(32, 33, 36, 255);
        internal static readonly Color Gray = new Color32(119, 119, 119, 255);
        internal static readonly Color Border = new Color32(229, 229, 229, 255);
        internal static readonly Color LightGray = new Color32(245, 245, 245, 255);
        private static readonly string[] DefaultSampleQuestions =
        {
            "Tại sao bấm START trên HMI mà chưa chạy?",
            "RST và RESET DỮ LIỆU khác nhau thế nào?",
            "Test 1 và Test 2 khác nhau thế nào?",
            "Encoder phản hồi gì và kênh A B có tác dụng gì?"
        };

        private const float SubtleRoundedPpuMultiplier = 3.2f;
        private const string WelcomeGreetingText = "Xin chào! Bạn muốn mình giúp gì trong bài thực hành hôm nay?";

        private Image micIcon;
        private CanvasGroup listening;
        private RectTransform[] waveform;
        private RectTransform spinner;
        private Text timer;
        private Button clearButton;
        private Text clearButtonLabel;
        private GameObject historyOverlay;
        private RectTransform historyContent;
        private GameObject welcomeRow;
        private Image headerImage;
        private Sprite roundedSprite;
        private Texture2D topRoundedTexture;
        private Sprite topRoundedSprite;
        private Texture2D bottomRoundedTexture;
        private Sprite bottomRoundedSprite;
        private Texture2D backgroundTexture;
        private Sprite backgroundSprite;
        private Texture2D dotGridTexture;
        private Sprite dotGridSprite;
        private Texture2D watermarkTexture;
        private Sprite watermarkSprite;
        private RectTransform sampleQuestionsRect;
        private readonly List<Button> sampleButtons = new List<Button>();
        private bool sampleQuestionsVisible = true;
        private bool statusVisible;
        private bool hasMessages;
        private float listeningStarted;
        private int elapsedSeconds;
        private float recordingLevel;
        private Coroutine scrollRoutine;
        private Coroutine layoutRoutine;
        private bool canExpand = true;
        private AITutorState state;

        public PushToTalkButton Microphone => microphone;
        public AITutorState State => state;
        public bool IsExpanded => body.activeSelf;
        public bool HasMessages => hasMessages;
        public event Action Collapsed;
        public event Action<string> SampleQuestionSelected;
        public event Action ClearConversationRequested;

        private void Awake()
        {
            StylePanel();
            toggle.onClick.AddListener(Toggle);
            microphone.AppearanceChanged += RefreshMicrophone;
            SetInteractionMode(interactionMode);
            SetState(AITutorState.Ready);
            if (!hasMessages)
                ShowWelcomeGreeting();
            RefreshConversationChrome();
        }

        private void OnDestroy()
        {
            toggle.onClick.RemoveListener(Toggle);
            if (clearButton != null) clearButton.onClick.RemoveListener(HandleClearClicked);
            microphone.AppearanceChanged -= RefreshMicrophone;
            if (backgroundSprite != null) Destroy(backgroundSprite);
            if (backgroundTexture != null) Destroy(backgroundTexture);
            if (dotGridSprite != null) Destroy(dotGridSprite);
            if (dotGridTexture != null) Destroy(dotGridTexture);
            if (watermarkSprite != null) Destroy(watermarkSprite);
            if (watermarkTexture != null) Destroy(watermarkTexture);
            if (topRoundedSprite != null) Destroy(topRoundedSprite);
            if (topRoundedTexture != null) Destroy(topRoundedTexture);
            if (bottomRoundedSprite != null) Destroy(bottomRoundedSprite);
            if (bottomRoundedTexture != null) Destroy(bottomRoundedTexture);
        }

        private void OnRectTransformDimensionsChange()
        {
            if (sampleQuestionsRect != null && isActiveAndEnabled && IsExpanded)
                ScheduleLayoutRefresh();
        }

        public void SetContext(string context) => contextLabel.text = context;
        public void SetRecordingLevel(float level) => recordingLevel = Mathf.Clamp01(level);
        public void SetInteractionMode(AITutorInteractionMode mode)
        {
            interactionMode = mode;
            RefreshMicrophone();
        }

        public void AddUserMessage(string message, bool animate = true) => AddMessage(userMessage, message, "", animate);
        public void AddAssistantMessage(string answer, string source, bool animate = true) => AddMessage(assistantMessage, answer, source, animate);

        public void SetState(AITutorState value)
        {
            if (value == AITutorState.Recording && state != value)
            {
                listeningStarted = Time.unscaledTime;
                elapsedSeconds = -1;
                recordingLevel = 0f;
                timer.text = "● 00:00";
                listening.alpha = 0f;
            }
            state = value == AITutorState.Answered ? AITutorState.Ready : value;
            bool showStatus = value == AITutorState.Recording
                || value == AITutorState.Transcribing
                || value == AITutorState.Searching
                || value == AITutorState.Error;
            statusLabel.text = value switch
            {
                AITutorState.Recording => "ĐANG NGHE…",
                AITutorState.Transcribing or AITutorState.Searching => "ĐANG XỬ LÝ CÂU HỎI…",
                AITutorState.Error => "Có lỗi, vui lòng thử lại.",
                _ => string.Empty
            };
            statusLabel.color = Red;
            if (statusVisible != showStatus)
            {
                statusVisible = showStatus;
                statusLabel.gameObject.SetActive(showStatus);
                UpdateLayoutOffsetsImmediate();
            }
            else if (statusLabel.gameObject.activeSelf != showStatus)
            {
                statusLabel.gameObject.SetActive(showStatus);
            }
            bool busy = value == AITutorState.Transcribing || value == AITutorState.Searching;
            microphone.SetInteractable(!busy);
            bool sampleInteractable = !busy && value != AITutorState.Recording;
            foreach (Button button in sampleButtons)
                if (button != null) button.interactable = sampleInteractable;
        }

        public void ShowError(string message)
        {
            SetState(AITutorState.Error);
            if (!string.IsNullOrWhiteSpace(message)) statusLabel.text = message;
        }

        public void ClearConversation()
        {
            welcomeRow = null;
            foreach (Transform child in scroll.content)
            {
                child.gameObject.SetActive(false);
                Destroy(child.gameObject);
            }
            hasMessages = false;
            ShowWelcomeGreeting();
            SetSampleQuestionsVisible(true);
            RefreshConversationChrome();
        }

        public void PrepareForHistoryRestore()
        {
            ClearWelcomeGreeting();
        }

        public void SetSampleQuestions(IReadOnlyList<string> questions)
        {
            if (sampleQuestionsRect == null) return;
            foreach (Transform child in sampleQuestionsRect)
                Destroy(child.gameObject);
            sampleButtons.Clear();

            IReadOnlyList<string> source = questions != null && questions.Count > 0 ? questions : DefaultSampleQuestions;
            foreach (string question in source)
            {
                if (string.IsNullOrWhiteSpace(question)) continue;
                sampleButtons.Add(CreateSampleQuestionButton(question.Trim()));
            }
            ScheduleLayoutRefresh();
        }

        public void Collapse()
        {
            if (IsExpanded) Collapsed?.Invoke();
            microphone.CancelPress();
            body.SetActive(false);
            toggleLabel.text = "+";
            UpdateHeaderRounding(false);
        }

        public void Expand()
        {
            if (!canExpand) return;
            body.SetActive(true);
            toggleLabel.text = "−";
            UpdateHeaderRounding(true);
            ScheduleLayoutRefresh();
            ScheduleScroll();
        }

        public void SetExpansionAvailable(bool available)
        {
            canExpand = available;
            toggle.interactable = available;
            if (!available) Collapse();
        }

        private void Toggle()
        {
            if (IsExpanded) Collapse();
            else Expand();
        }

        private void HandleClearClicked()
        {
            ClearConversationRequested?.Invoke();
        }

        private void ShowWelcomeGreeting()
        {
            if (welcomeRow != null || assistantMessage == null || scroll == null) return;
            var row = Instantiate(assistantMessage, scroll.content);
            row.Display(WelcomeGreetingText, string.Empty, ScheduleScrollAfterSourceChange);
            welcomeRow = row.gameObject;
            ScheduleScroll();
        }

        private void ClearWelcomeGreeting()
        {
            if (welcomeRow == null) return;
            welcomeRow.SetActive(false);
            Destroy(welcomeRow);
            welcomeRow = null;
        }

        private void AddMessage(AITutorMessage prefab, string message, string source, bool animate)
        {
            if (string.IsNullOrWhiteSpace(message)) return;
            if (!animate)
                ClearWelcomeGreeting();
            var row = Instantiate(prefab, scroll.content);
            row.Display(message, source, ScheduleScrollAfterSourceChange);
            if (animate && gameObject.activeInHierarchy)
                StartCoroutine(FadeIn(row.gameObject.AddComponent<CanvasGroup>()));
            if (!hasMessages)
            {
                hasMessages = true;
                SetSampleQuestionsVisible(false);
                RefreshConversationChrome();
            }
            ScheduleScroll();
        }

        private void ScheduleScrollAfterSourceChange()
        {
            if (scroll.verticalNormalizedPosition <= .03f) ScheduleScroll();
        }

        private void ScheduleScroll()
        {
            if (!isActiveAndEnabled || !IsExpanded) return;
            if (scrollRoutine != null) StopCoroutine(scrollRoutine);
            scrollRoutine = StartCoroutine(ScrollToLatest());
        }

        private IEnumerator ScrollToLatest()
        {
            yield return null;
            Canvas.ForceUpdateCanvases();
            scroll.StopMovement();
            scroll.verticalNormalizedPosition = 0f;
            RectTransform content = scroll.content;
            float visibleHeight = scroll.viewport.rect.height;
            if (content.childCount > 0 && content.rect.height > visibleHeight)
            {
                var newest = (RectTransform)content.GetChild(content.childCount - 1);
                if (newest.rect.height > visibleHeight)
                {
                    Bounds bounds = RectTransformUtility.CalculateRelativeRectTransformBounds(content, newest);
                    float offset = content.rect.yMax - bounds.max.y - 4f;
                    scroll.verticalNormalizedPosition = 1f - Mathf.Clamp01(offset / (content.rect.height - visibleHeight));
                }
            }
            scrollRoutine = null;
        }

        private void RefreshMicrophone()
        {
            bool processing = state == AITutorState.Transcribing || state == AITutorState.Searching;
            bool recording = state == AITutorState.Recording;
            bool vr = interactionMode == AITutorInteractionMode.VR;
            microphoneFill.color = recording ? LightRed : processing ? LightGray : microphone.IsHovered ? HoverRed : Red;
            microphoneBorder.color = recording ? BrightRed : processing ? Border : microphoneFill.color;
            micIcon.color = recording || processing ? Red : Color.white;
            micTitle.gameObject.SetActive(!recording && !processing);
            micTitle.text = vr ? "GIỮ TRIGGER ĐỂ NÓI" : "GIỮ CHUỘT ĐỂ NÓI";
            micHint.color = recording || processing ? Red : Color.white;
            micHint.gameObject.SetActive(!processing);
            micHint.text = vr ? "Thả Trigger để gửi câu hỏi" : "Thả chuột để gửi câu hỏi";
            micIcon.gameObject.SetActive(!processing);
            listening.gameObject.SetActive(recording);
            spinner.gameObject.SetActive(processing);
        }

        private void Update()
        {
            if (spinner.gameObject.activeInHierarchy)
                spinner.Rotate(0f, 0f, -280f * Time.unscaledDeltaTime);
            if (state != AITutorState.Recording || !IsExpanded) return;

            float elapsed = Time.unscaledTime - listeningStarted;
            listening.alpha = Mathf.Clamp01(elapsed / .18f);
            int seconds = Mathf.FloorToInt(elapsed);
            if (seconds != elapsedSeconds)
            {
                elapsedSeconds = seconds;
                timer.text = $"● {seconds / 60:00}:{seconds % 60:00}";
            }
            for (int index = 0; index < waveform.Length; index++)
            {
                float envelope = Mathf.Sin(Mathf.PI * (index + 1) / (waveform.Length + 1));
                float motion = .55f + .45f * Mathf.Sin(elapsed * 13f - index * 1.6f);
                waveform[index].SetSizeWithCurrentAnchors(RectTransform.Axis.Vertical, 4f + (8f + 29f * recordingLevel) * envelope * motion);
            }
        }

        private void StylePanel()
        {
            modeLabel.gameObject.SetActive(false);
            controlHint.gameObject.SetActive(false);
            var toggleImage = toggle.targetGraphic as Image;
            roundedSprite = toggleImage != null ? toggleImage.sprite : null;
            topRoundedSprite = CreateCornerRoundedSprite(true, false, out topRoundedTexture);
            bottomRoundedSprite = CreateCornerRoundedSprite(false, true, out bottomRoundedTexture);

            var header = transform.Find("Header");
            headerImage = header.GetComponent<Image>();
            headerImage.color = Red;
            UpdateHeaderRounding(IsExpanded);
            var headerTitle = header.Find("Title").GetComponent<Text>();
            headerTitle.resizeTextForBestFit = true;
            headerTitle.resizeTextMinSize = 14;
            headerTitle.resizeTextMaxSize = headerTitle.fontSize;
            Place(headerTitle.rectTransform, Vector2.zero, Vector2.one, new Vector2(50, 0), new Vector2(-60, 0));

            ApplySubtleRounding(toggleImage);
            toggleImage.color = Color.white;
            ColorBlock toggleColors = toggle.colors;
            toggleColors.highlightedColor = LightRed;
            toggleColors.pressedColor = LightRed;
            toggle.colors = toggleColors;
            toggleLabel.color = Red;

            Transform context = contextLabel.transform.parent;
            context.gameObject.SetActive(false);

            StyleBodyBackground();
            body.transform.Find("Divider").GetComponent<Image>().color = Border;

            BuildChatbotWatermark();
            BuildClearButton();
            BuildHistoryButton();
            BuildSampleQuestionsSection();
            BuildHistoryOverlay();

            var mic = (RectTransform)microphone.transform;
            Place(mic, Vector2.zero, Vector2.right, new Vector2(15, 15), new Vector2(-15, 105));
            ApplySubtleRounding(microphoneBorder);
            ApplySubtleRounding(microphoneFill);
            Place((RectTransform)scroll.transform, Vector2.zero, Vector2.one, new Vector2(15, 116), new Vector2(-15, -52));
            Place(statusLabel.rectTransform, Vector2.zero, Vector2.right, new Vector2(18, 112), new Vector2(-18, 148));
            Place((RectTransform)body.transform.Find("Divider"), Vector2.zero, Vector2.right, new Vector2(16, 109), new Vector2(-16, 110));
            statusLabel.gameObject.SetActive(false);
            statusLabel.fontStyle = FontStyle.Bold;
            statusLabel.resizeTextForBestFit = true;
            statusLabel.resizeTextMinSize = 12;
            statusLabel.resizeTextMaxSize = statusLabel.fontSize;

            micIcon = mic.Find("Icon").GetComponent<Image>();
            Place(micIcon.rectTransform, new Vector2(0f, .5f), new Vector2(0f, .5f), new Vector2(20, -17), new Vector2(54, 17));
            Place(micTitle.rectTransform, new Vector2(0f, .5f), new Vector2(1f, .5f), new Vector2(60, -2), new Vector2(-60, 32));
            Place(micHint.rectTransform, new Vector2(0f, 0f), new Vector2(1f, 0f), new Vector2(60, 8), new Vector2(-60, 30));
            micTitle.alignment = TextAnchor.MiddleCenter;
            micTitle.resizeTextForBestFit = true;
            micTitle.resizeTextMinSize = 14;
            micTitle.resizeTextMaxSize = micTitle.fontSize;
            micHint.alignment = TextAnchor.MiddleCenter;
            micHint.resizeTextForBestFit = true;
            micHint.resizeTextMinSize = 12;
            micHint.resizeTextMaxSize = micHint.fontSize;

            var recordingArea = new GameObject("Listening", typeof(RectTransform), typeof(CanvasGroup));
            recordingArea.transform.SetParent(mic, false);
            listening = recordingArea.GetComponent<CanvasGroup>();
            listening.blocksRaycasts = false;
            listening.interactable = false;
            Place((RectTransform)recordingArea.transform, new Vector2(0f, .35f), new Vector2(1f, .94f), new Vector2(64, 0), new Vector2(-14, 0));
            waveform = new RectTransform[17];
            for (int index = 0; index < waveform.Length; index++)
            {
                float x = .025f + .64f * index / (waveform.Length - 1);
                var bar = Graphic("Wave bar", recordingArea.transform, index % 3 == 0 ? BrightRed : Red);
                Place(bar, new Vector2(x, .5f), new Vector2(x + .024f, .5f), Vector2.zero, Vector2.zero);
                waveform[index] = bar;
            }
            timer = new GameObject("Recording timer", typeof(RectTransform), typeof(Text)).GetComponent<Text>();
            timer.transform.SetParent(recordingArea.transform, false);
            timer.font = statusLabel.font;
            timer.fontSize = 19;
            timer.color = Red;
            timer.fontStyle = FontStyle.Bold;
            timer.alignment = TextAnchor.MiddleCenter;
            timer.raycastTarget = false;
            timer.resizeTextForBestFit = true;
            timer.resizeTextMinSize = 11;
            timer.resizeTextMaxSize = 19;
            Place(timer.rectTransform, new Vector2(.7f, 0), Vector2.one, Vector2.zero, Vector2.zero);

            spinner = new GameObject("Processing spinner", typeof(RectTransform)).GetComponent<RectTransform>();
            spinner.SetParent(mic, false);
            Place(spinner, Vector2.one * .5f, Vector2.one * .5f, new Vector2(-16, -16), new Vector2(16, 16));
            for (int index = 0; index < 9; index++)
            {
                float angle = index * Mathf.PI * 2f / 9f;
                Vector2 point = new Vector2(Mathf.Cos(angle), Mathf.Sin(angle)) * 14f;
                Color color = Red;
                color.a = .22f + index * .095f;
                Place(Graphic("Spinner dot", spinner, color), Vector2.one * .5f, Vector2.one * .5f, point - Vector2.one * 2f, point + Vector2.one * 2f);
            }
        }

        private void UpdateHeaderRounding(bool expanded)
        {
            if (headerImage == null) return;
            Sprite target = expanded && topRoundedSprite != null ? topRoundedSprite : roundedSprite;
            if (target != null)
            {
                headerImage.sprite = target;
                headerImage.type = UnityEngine.UI.Image.Type.Sliced;
                headerImage.pixelsPerUnitMultiplier = SubtleRoundedPpuMultiplier;
            }
            else
            {
                headerImage.type = UnityEngine.UI.Image.Type.Simple;
            }
        }

        private Sprite CreateCornerRoundedSprite(bool roundTop, bool roundBottom, out Texture2D texture)
        {
            const int size = 64;
            texture = new Texture2D(size, size, TextureFormat.RGBA32, false)
            {
                wrapMode = TextureWrapMode.Clamp,
                filterMode = FilterMode.Bilinear
            };
            var pixels = new Color32[size * size];
            for (int y = 0; y < size; y++)
            {
                float cy = y - 31.5f;
                for (int x = 0; x < size; x++)
                {
                    float cx = x - 31.5f;
                    float radius = (cy >= 0f && roundTop) || (cy < 0f && roundBottom) ? 12f : 0f;
                    float dist = SdfRoundedBox(cx, cy, 30f, 30f, radius);
                    byte alpha = (byte)(255 * Mathf.Clamp01(0.5f - dist));
                    pixels[y * size + x] = new Color32(255, 255, 255, alpha);
                }
            }
            texture.SetPixels32(pixels);
            texture.Apply(false, true);
            return Sprite.Create(texture, new Rect(0, 0, size, size), new Vector2(0.5f, 0.5f), 100f, 0, SpriteMeshType.FullRect, new Vector4(15f, 15f, 15f, 15f));
        }

        private void ApplySubtleRounding(Image image)
        {
            if (image == null) return;
            if (roundedSprite != null)
            {
                image.sprite = roundedSprite;
                image.type = UnityEngine.UI.Image.Type.Sliced;
                image.pixelsPerUnitMultiplier = SubtleRoundedPpuMultiplier;
            }
            else
            {
                image.type = UnityEngine.UI.Image.Type.Simple;
            }
        }

        private void StyleBodyBackground()
        {
            var bodyImage = body.GetComponent<Image>();
            bodyImage.sprite = bottomRoundedSprite != null ? bottomRoundedSprite : roundedSprite;
            bodyImage.type = bodyImage.sprite != null ? UnityEngine.UI.Image.Type.Sliced : UnityEngine.UI.Image.Type.Simple;
            bodyImage.pixelsPerUnitMultiplier = SubtleRoundedPpuMultiplier;
            bodyImage.color = Border;

            var mask = body.GetComponent<Mask>() ?? body.AddComponent<Mask>();
            mask.showMaskGraphic = true;

            const int width = 128;
            const int height = 160;
            backgroundTexture = new Texture2D(width, height, TextureFormat.RGBA32, false)
            {
                wrapMode = TextureWrapMode.Clamp,
                filterMode = FilterMode.Bilinear
            };
            var pixels = new Color32[width * height];
            Color topColor = new Color(0.985f, 0.990f, 1.000f, 1f);
            Color midColor = new Color(0.968f, 0.976f, 0.990f, 1f);
            Color botColor = new Color(0.996f, 0.962f, 0.966f, 1f);
            Color coralGlow = new Color(0.902f, 0.080f, 0.140f, 1f);
            Color blueGlow = new Color(0.220f, 0.500f, 0.940f, 1f);

            for (int y = 0; y < height; y++)
            {
                float v = (float)y / (height - 1);
                Color baseGradient = v > 0.45f
                    ? Color.Lerp(midColor, topColor, (v - 0.45f) / 0.55f)
                    : Color.Lerp(botColor, midColor, v / 0.45f);

                for (int x = 0; x < width; x++)
                {
                    float u = (float)x / (width - 1);
                    float dCoral = Vector2.Distance(new Vector2(u, v), new Vector2(0.88f, 0.86f));
                    float gCoral = Mathf.Pow(Mathf.Clamp01(1f - dCoral / 0.62f), 2f) * 0.050f;
                    float dBlue = Vector2.Distance(new Vector2(u, v), new Vector2(0.12f, 0.24f));
                    float gBlue = Mathf.Pow(Mathf.Clamp01(1f - dBlue / 0.65f), 2f) * 0.045f;

                    Color c = Color.Lerp(baseGradient, coralGlow, gCoral);
                    c = Color.Lerp(c, blueGlow, gBlue);
                    c.a = 1f;
                    pixels[y * width + x] = c;
                }
            }
            backgroundTexture.SetPixels32(pixels);
            backgroundTexture.Apply(false, true);
            backgroundSprite = Sprite.Create(backgroundTexture, new Rect(0, 0, width, height), new Vector2(0.5f, 0.5f), 100f, 0, SpriteMeshType.FullRect);

            var bgObj = new GameObject("BodyBackground", typeof(RectTransform), typeof(Image));
            bgObj.transform.SetParent(body.transform, false);
            bgObj.transform.SetAsFirstSibling();
            var bgImage = bgObj.GetComponent<Image>();
            bgImage.sprite = backgroundSprite;
            bgImage.type = UnityEngine.UI.Image.Type.Simple;
            bgImage.color = Color.white;
            bgImage.raycastTarget = false;
            Place(bgImage.rectTransform, Vector2.zero, Vector2.one, new Vector2(1f, 1f), new Vector2(-1f, 0f));

            const int tileSize = 24;
            dotGridTexture = new Texture2D(tileSize, tileSize, TextureFormat.RGBA32, false)
            {
                wrapMode = TextureWrapMode.Repeat,
                filterMode = FilterMode.Bilinear
            };
            var dotPixels = new Color32[tileSize * tileSize];
            for (int y = 0; y < tileSize; y++)
            {
                for (int x = 0; x < tileSize; x++)
                {
                    float dist = Vector2.Distance(new Vector2(x + 0.5f, y + 0.5f), new Vector2(12f, 12f));
                    float alpha = Mathf.Clamp01(1.35f - dist) * 0.085f;
                    dotPixels[y * tileSize + x] = new Color(0.52f, 0.58f, 0.68f, alpha);
                }
            }
            dotGridTexture.SetPixels32(dotPixels);
            dotGridTexture.Apply(false, true);
            dotGridSprite = Sprite.Create(dotGridTexture, new Rect(0, 0, tileSize, tileSize), new Vector2(0.5f, 0.5f), 100f, 0, SpriteMeshType.FullRect);

            var gridObj = new GameObject("BackgroundDotGrid", typeof(RectTransform), typeof(Image));
            gridObj.transform.SetParent(body.transform, false);
            gridObj.transform.SetSiblingIndex(1);
            var gridImage = gridObj.GetComponent<Image>();
            gridImage.sprite = dotGridSprite;
            gridImage.type = UnityEngine.UI.Image.Type.Tiled;
            gridImage.color = Color.white;
            gridImage.raycastTarget = false;
            Place(gridImage.rectTransform, Vector2.zero, Vector2.one, new Vector2(2f, 112f), new Vector2(-2f, -2f));
        }

        private void BuildClearButton()
        {
            var clearObject = new GameObject("Clear", typeof(RectTransform), typeof(Image), typeof(Button), typeof(ClearButtonVisual));
            clearObject.transform.SetParent(body.transform, false);
            var clearRect = clearObject.GetComponent<RectTransform>();
            clearRect.anchorMin = clearRect.anchorMax = new Vector2(1f, 1f);
            clearRect.pivot = new Vector2(1f, 1f);
            clearRect.sizeDelta = new Vector2(184f, 32f);
            clearRect.anchoredPosition = new Vector2(-15f, -12f);

            var borderImage = clearObject.GetComponent<Image>();
            ApplySubtleRounding(borderImage);
            borderImage.color = Red;

            var shadow = clearObject.AddComponent<Shadow>();
            shadow.effectColor = new Color(0.10f, 0.14f, 0.22f, 0.10f);
            shadow.effectDistance = new Vector2(0f, -1.5f);

            var fillObj = new GameObject("Fill", typeof(RectTransform), typeof(Image));
            fillObj.transform.SetParent(clearObject.transform, false);
            var fillImage = fillObj.GetComponent<Image>();
            ApplySubtleRounding(fillImage);
            fillImage.color = Color.white;
            fillImage.raycastTarget = false;
            Place(fillImage.rectTransform, Vector2.zero, Vector2.one, new Vector2(1.5f, 1.5f), new Vector2(-1.5f, -1.5f));

            clearButton = clearObject.GetComponent<Button>();
            clearButton.targetGraphic = fillImage;
            clearButton.transition = Selectable.Transition.None;
            clearButton.onClick.AddListener(HandleClearClicked);

            clearButtonLabel = new GameObject("Label", typeof(RectTransform), typeof(Text)).GetComponent<Text>();
            clearButtonLabel.transform.SetParent(clearObject.transform, false);
            clearButtonLabel.font = statusLabel.font;
            clearButtonLabel.fontSize = 14;
            clearButtonLabel.fontStyle = FontStyle.Bold;
            clearButtonLabel.color = Red;
            clearButtonLabel.text = "Xóa cuộc trò chuyện";
            clearButtonLabel.alignment = TextAnchor.MiddleCenter;
            clearButtonLabel.raycastTarget = false;
            clearButtonLabel.resizeTextForBestFit = true;
            clearButtonLabel.resizeTextMinSize = 11;
            clearButtonLabel.resizeTextMaxSize = 14;
            Place(clearButtonLabel.rectTransform, Vector2.zero, Vector2.one, new Vector2(10f, 0f), new Vector2(-10f, 0f));

            clearObject.GetComponent<ClearButtonVisual>().Configure(borderImage, fillImage, clearButtonLabel);
        }

        private void BuildHistoryButton()
        {
            var historyObject = new GameObject("History", typeof(RectTransform), typeof(Image), typeof(Button));
            historyObject.transform.SetParent(body.transform, false);
            var historyRect = historyObject.GetComponent<RectTransform>();
            historyRect.anchorMin = historyRect.anchorMax = new Vector2(0f, 1f);
            historyRect.pivot = new Vector2(0f, 1f);
            historyRect.sizeDelta = new Vector2(184f, 32f);
            historyRect.anchoredPosition = new Vector2(15f, -12f);

            var image = historyObject.GetComponent<Image>();
            ApplySubtleRounding(image);
            image.color = Color.white;
            var outline = historyObject.AddComponent<Outline>();
            outline.effectColor = Red;
            outline.effectDistance = new Vector2(1f, -1f);

            var button = historyObject.GetComponent<Button>();
            button.targetGraphic = image;
            button.onClick.AddListener(OpenHistory);

            var label = new GameObject("Label", typeof(RectTransform), typeof(Text)).GetComponent<Text>();
            label.transform.SetParent(historyObject.transform, false);
            label.font = statusLabel.font;
            label.fontSize = 14;
            label.fontStyle = FontStyle.Bold;
            label.color = Red;
            label.text = "Lịch sử trò chuyện";
            label.alignment = TextAnchor.MiddleCenter;
            label.raycastTarget = false;
            label.resizeTextForBestFit = true;
            label.resizeTextMinSize = 11;
            label.resizeTextMaxSize = 14;
            Place(label.rectTransform, Vector2.zero, Vector2.one, new Vector2(8f, 0f), new Vector2(-8f, 0f));
        }

        private void BuildHistoryOverlay()
        {
            historyOverlay = new GameObject("HistoryOverlay", typeof(RectTransform), typeof(Image));
            historyOverlay.transform.SetParent(body.transform, false);
            historyOverlay.transform.SetAsLastSibling();
            Place((RectTransform)historyOverlay.transform, Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero);
            historyOverlay.GetComponent<Image>().color = Color.white;

            Text title = CreateHistoryText("Title", historyOverlay.transform, "Lịch sử trò chuyện", 20, FontStyle.Bold);
            title.color = Red;
            title.alignment = TextAnchor.MiddleLeft;
            Place(title.rectTransform, new Vector2(0f, 1f), new Vector2(1f, 1f), new Vector2(18f, -48f), new Vector2(-72f, -12f));

            var closeObject = new GameObject("Close", typeof(RectTransform), typeof(Image), typeof(Button));
            closeObject.transform.SetParent(historyOverlay.transform, false);
            var closeRect = closeObject.GetComponent<RectTransform>();
            closeRect.anchorMin = closeRect.anchorMax = new Vector2(1f, 1f);
            closeRect.pivot = new Vector2(1f, 1f);
            closeRect.sizeDelta = new Vector2(42f, 36f);
            closeRect.anchoredPosition = new Vector2(-12f, -10f);
            closeObject.GetComponent<Image>().color = LightRed;
            closeObject.GetComponent<Button>().onClick.AddListener(() => historyOverlay.SetActive(false));
            Text closeLabel = CreateHistoryText("Label", closeObject.transform, "×", 24, FontStyle.Bold);
            closeLabel.color = Red;
            closeLabel.alignment = TextAnchor.MiddleCenter;
            Place(closeLabel.rectTransform, Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero);

            var viewportObject = new GameObject("Viewport", typeof(RectTransform), typeof(Image), typeof(RectMask2D));
            viewportObject.transform.SetParent(historyOverlay.transform, false);
            Place((RectTransform)viewportObject.transform, Vector2.zero, Vector2.one, new Vector2(14f, 12f), new Vector2(-14f, -58f));
            viewportObject.GetComponent<Image>().color = new Color(1f, 1f, 1f, 0f);

            var contentObject = new GameObject("Content", typeof(RectTransform), typeof(VerticalLayoutGroup), typeof(ContentSizeFitter));
            contentObject.transform.SetParent(viewportObject.transform, false);
            historyContent = contentObject.GetComponent<RectTransform>();
            historyContent.anchorMin = new Vector2(0f, 1f);
            historyContent.anchorMax = new Vector2(1f, 1f);
            historyContent.pivot = new Vector2(.5f, 1f);
            historyContent.anchoredPosition = Vector2.zero;
            historyContent.sizeDelta = Vector2.zero;
            var layout = contentObject.GetComponent<VerticalLayoutGroup>();
            layout.padding = new RectOffset(3, 3, 3, 3);
            layout.spacing = 10f;
            layout.childControlWidth = true;
            layout.childControlHeight = true;
            layout.childForceExpandWidth = true;
            layout.childForceExpandHeight = false;
            contentObject.GetComponent<ContentSizeFitter>().verticalFit = ContentSizeFitter.FitMode.PreferredSize;

            var scrollObject = new GameObject("HistoryScroll", typeof(ScrollRect));
            scrollObject.transform.SetParent(historyOverlay.transform, false);
            scrollObject.transform.SetAsLastSibling();
            scrollObject.transform.SetSiblingIndex(viewportObject.transform.GetSiblingIndex() + 1);
            var scrollRect = scrollObject.GetComponent<ScrollRect>();
            scrollRect.viewport = (RectTransform)viewportObject.transform;
            scrollRect.content = historyContent;
            scrollRect.horizontal = false;
            scrollRect.vertical = true;
            scrollRect.movementType = ScrollRect.MovementType.Clamped;
            Place((RectTransform)scrollObject.transform, Vector2.zero, Vector2.one, new Vector2(14f, 12f), new Vector2(-14f, -58f));
            viewportObject.transform.SetParent(scrollObject.transform, false);
            Place((RectTransform)viewportObject.transform, Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero);

            historyOverlay.SetActive(false);
        }

        private void OpenHistory()
        {
            foreach (Transform child in historyContent)
                Destroy(child.gameObject);

            var turns = AITutorConversationStore.Load().turns;
            int first = Mathf.Max(0, turns.Count - AITutorConversationStore.MaxSavedQuestions);
            for (int index = turns.Count - 1; index >= first; index--)
            {
                var turn = turns[index];
                if (turn == null || string.IsNullOrWhiteSpace(turn.question)) continue;
                CreateHistoryCard(turn.question, turn.answer);
            }

            if (historyContent.childCount == 0)
                CreateHistoryText("Empty", historyContent, "Chưa có câu hỏi nào được lưu.", 16, FontStyle.Normal);

            historyOverlay.SetActive(true);
            Canvas.ForceUpdateCanvases();
            historyContent.anchoredPosition = Vector2.zero;
        }

        private void CreateHistoryCard(string question, string answer)
        {
            var card = new GameObject("Turn", typeof(RectTransform), typeof(Image), typeof(VerticalLayoutGroup), typeof(ContentSizeFitter));
            card.transform.SetParent(historyContent, false);
            card.GetComponent<Image>().color = LightGray;
            var layout = card.GetComponent<VerticalLayoutGroup>();
            layout.padding = new RectOffset(12, 12, 10, 10);
            layout.spacing = 6f;
            layout.childControlWidth = true;
            layout.childControlHeight = true;
            layout.childForceExpandWidth = true;
            layout.childForceExpandHeight = false;
            card.GetComponent<ContentSizeFitter>().verticalFit = ContentSizeFitter.FitMode.PreferredSize;

            CreateHistoryText("Question", card.transform, "Bạn: " + question, 16, FontStyle.Bold);
            CreateHistoryText("Answer", card.transform,
                string.IsNullOrWhiteSpace(answer) ? "AI Tutor: Chưa có câu trả lời." : "AI Tutor: " + answer,
                15, FontStyle.Normal);
        }

        private Text CreateHistoryText(string name, Transform parent, string value, int size, FontStyle style)
        {
            var label = new GameObject(name, typeof(RectTransform), typeof(Text), typeof(ContentSizeFitter)).GetComponent<Text>();
            label.transform.SetParent(parent, false);
            label.font = statusLabel.font;
            label.fontSize = size;
            label.fontStyle = style;
            label.color = Ink;
            label.text = value;
            label.alignment = TextAnchor.UpperLeft;
            label.horizontalOverflow = HorizontalWrapMode.Wrap;
            label.verticalOverflow = VerticalWrapMode.Overflow;
            label.supportRichText = false;
            label.raycastTarget = false;
            label.GetComponent<ContentSizeFitter>().verticalFit = ContentSizeFitter.FitMode.PreferredSize;
            return label;
        }

        private void BuildChatbotWatermark()
        {
            watermarkSprite = CreateChatbotMascotSprite();
            if (watermarkSprite == null) return;

            var container = new GameObject("ChatbotWatermarkArea", typeof(RectTransform)).GetComponent<RectTransform>();
            container.SetParent(body.transform, false);
            container.SetSiblingIndex(2);
            Place(container, Vector2.zero, Vector2.one, new Vector2(0f, 112f), new Vector2(0f, -52f));

            var watermark = new GameObject("ChatbotWatermark", typeof(RectTransform), typeof(Image)).GetComponent<Image>();
            watermark.transform.SetParent(container, false);
            watermark.sprite = watermarkSprite;
            watermark.preserveAspect = true;
            watermark.raycastTarget = false;
            watermark.color = new Color(1f, 1f, 1f, 0.11f);

            var rect = watermark.rectTransform;
            rect.anchorMin = rect.anchorMax = new Vector2(.5f, .5f);
            rect.pivot = new Vector2(.5f, .5f);
            rect.sizeDelta = new Vector2(232f, 232f);
            rect.anchoredPosition = new Vector2(0f, 12f);
        }

        private Sprite CreateChatbotMascotSprite()
        {
            const int size = 256;
            watermarkTexture = new Texture2D(size, size, TextureFormat.RGBA32, false)
            {
                wrapMode = TextureWrapMode.Clamp,
                filterMode = FilterMode.Bilinear
            };
            var pixels = new Color32[size * size];
            const float scale = 108f;
            float aa = 2.0f / scale;

            Color headTop = new Color(0.88f, 0.16f, 0.24f, 1f);
            Color headBot = new Color(0.32f, 0.42f, 0.68f, 1f);
            Color earColor = new Color(0.36f, 0.46f, 0.72f, 1f);
            Color visorColor = new Color(0.97f, 0.98f, 1.00f, 1f);
            Color eyeColor = new Color(0.88f, 0.14f, 0.22f, 1f);
            Color sparkleColor = new Color(0.90f, 0.20f, 0.28f, 1f);

            for (int y = 0; y < size; y++)
            {
                float py = (y - (size - 1) * 0.5f) / scale;
                for (int x = 0; x < size; x++)
                {
                    float px = (x - (size - 1) * 0.5f) / scale;

                    // Soft circular halo behind mascot
                    float dHalo = Vector2.Distance(new Vector2(px, py), new Vector2(0f, -0.02f));
                    float aHalo = Mathf.Pow(Mathf.Clamp01(1f - dHalo / 0.96f), 2.2f) * 0.28f;

                    // Side ear pods
                    float dLeftEar = SdfRoundedBox(px + 0.63f, py + 0.05f, 0.085f, 0.19f, 0.075f);
                    float dRightEar = SdfRoundedBox(px - 0.63f, py + 0.05f, 0.085f, 0.19f, 0.075f);
                    float aEars = Mathf.Max(SdfAlpha(dLeftEar, aa), SdfAlpha(dRightEar, aa));

                    // Antenna stem and orb
                    float dStem = SdfSegment(px, py, 0f, 0.36f, 0f, 0.57f, 0.038f);
                    float dOrb = Vector2.Distance(new Vector2(px, py), new Vector2(0f, 0.65f)) - 0.10f;
                    float aAntenna = Mathf.Max(SdfAlpha(dStem, aa), SdfAlpha(dOrb, aa));

                    // Rounded bot head + subtle speech-bubble tail on bottom-right
                    float dHead = SdfRoundedBox(px, py + 0.05f, 0.56f, 0.42f, 0.23f);
                    float dTail = SdfSegment(px, py, 0.28f, -0.40f, 0.47f, -0.57f, 0.075f);
                    float aHead = Mathf.Max(SdfAlpha(dHead, aa), SdfAlpha(dTail, aa));

                    // Inner visor cutout
                    float dVisor = SdfRoundedBox(px, py + 0.05f, 0.41f, 0.26f, 0.14f);
                    float aVisor = SdfAlpha(dVisor, aa);

                    // Friendly pill eyes & smile inside visor
                    float dEyeL = SdfRoundedBox(px + 0.175f, py - 0.03f, 0.056f, 0.085f, 0.052f);
                    float dEyeR = SdfRoundedBox(px - 0.175f, py - 0.03f, 0.056f, 0.085f, 0.052f);
                    float dSmileArc = Mathf.Abs(Vector2.Distance(new Vector2(px, py), new Vector2(0f, 0.00f)) - 0.19f) - 0.022f;
                    dSmileArc = Mathf.Max(dSmileArc, py + 0.10f);
                    float aFace = Mathf.Max(Mathf.Max(SdfAlpha(dEyeL, aa), SdfAlpha(dEyeR, aa)), SdfAlpha(dSmileArc, aa));

                    // Floating 4-point AI sparkles
                    float dSparkBig = SdfSparkle(px + 0.66f, py - 0.56f, 0.19f);
                    float dSparkSmall = SdfSparkle(px - 0.67f, py - 0.46f, 0.13f);
                    float aSpark = Mathf.Max(SdfAlpha(dSparkBig, aa), SdfAlpha(dSparkSmall, aa));

                    float tGrad = Mathf.Clamp01((py + 0.55f) / 1.25f);
                    Color botTint = Color.Lerp(headBot, headTop, tGrad);

                    Color result = new Color(botTint.r, botTint.g, botTint.b, aHalo);
                    result = AlphaOver(result, new Color(earColor.r, earColor.g, earColor.b, aEars));
                    result = AlphaOver(result, new Color(headTop.r, headTop.g, headTop.b, aAntenna));
                    result = AlphaOver(result, new Color(botTint.r, botTint.g, botTint.b, aHead));
                    result = AlphaOver(result, new Color(visorColor.r, visorColor.g, visorColor.b, aVisor * 0.92f));
                    result = AlphaOver(result, new Color(eyeColor.r, eyeColor.g, eyeColor.b, aFace));
                    result = AlphaOver(result, new Color(sparkleColor.r, sparkleColor.g, sparkleColor.b, aSpark));

                    pixels[y * size + x] = result;
                }
            }
            watermarkTexture.SetPixels32(pixels);
            watermarkTexture.Apply(false, true);
            return Sprite.Create(watermarkTexture, new Rect(0, 0, size, size), new Vector2(0.5f, 0.5f), 100f, 0, SpriteMeshType.FullRect);
        }

        private static float SdfAlpha(float dist, float aa) => Mathf.Clamp01(0.5f - dist / aa);

        private static float SdfRoundedBox(float x, float y, float halfW, float halfH, float radius)
        {
            Vector2 q = new Vector2(Mathf.Abs(x) - (halfW - radius), Mathf.Abs(y) - (halfH - radius));
            return new Vector2(Mathf.Max(q.x, 0f), Mathf.Max(q.y, 0f)).magnitude
                 + Mathf.Min(Mathf.Max(q.x, q.y), 0f) - radius;
        }

        private static float SdfSegment(float x, float y, float ax, float ay, float bx, float by, float radius)
        {
            Vector2 pa = new Vector2(x - ax, y - ay);
            Vector2 ba = new Vector2(bx - ax, by - ay);
            float h = Mathf.Clamp01(Vector2.Dot(pa, ba) / Vector2.Dot(ba, ba));
            return (pa - ba * h).magnitude - radius;
        }

        private static float SdfSparkle(float x, float y, float radius)
        {
            float ax = Mathf.Abs(x);
            float ay = Mathf.Abs(y);
            float armX = Mathf.Max(ax / radius, 0.0001f);
            float armY = Mathf.Max(ay / radius, 0.0001f);
            float curve = Mathf.Pow(armX, 0.55f) + Mathf.Pow(armY, 0.55f) - 1f;
            return curve * radius * 0.45f;
        }

        private static Color AlphaOver(Color dst, Color src)
        {
            float outA = src.a + dst.a * (1f - src.a);
            if (outA <= 0.0001f) return Color.clear;
            Vector3 rgb = (new Vector3(src.r, src.g, src.b) * src.a
                         + new Vector3(dst.r, dst.g, dst.b) * (dst.a * (1f - src.a))) / outA;
            return new Color(rgb.x, rgb.y, rgb.z, outA);
        }

        private void BuildSampleQuestionsSection()
        {
            var card = new GameObject("SampleQuestions", typeof(RectTransform), typeof(VerticalLayoutGroup), typeof(ContentSizeFitter));
            card.transform.SetParent(body.transform, false);
            sampleQuestionsRect = card.GetComponent<RectTransform>();
            sampleQuestionsRect.anchorMin = new Vector2(0f, 0f);
            sampleQuestionsRect.anchorMax = new Vector2(1f, 0f);
            sampleQuestionsRect.pivot = new Vector2(1f, 0f);
            sampleQuestionsRect.offsetMin = new Vector2(36f, 118f);
            sampleQuestionsRect.offsetMax = new Vector2(-15f, 118f);

            var cardLayout = card.GetComponent<VerticalLayoutGroup>();
            cardLayout.padding = new RectOffset(0, 0, 0, 0);
            cardLayout.spacing = 9f;
            cardLayout.childAlignment = TextAnchor.LowerRight;
            cardLayout.childControlWidth = true;
            cardLayout.childControlHeight = true;
            cardLayout.childForceExpandWidth = false;
            cardLayout.childForceExpandHeight = false;

            card.GetComponent<ContentSizeFitter>().verticalFit = ContentSizeFitter.FitMode.PreferredSize;

            SetSampleQuestions(DefaultSampleQuestions);
            SetSampleQuestionsVisible(!hasMessages);
        }

        private Button CreateSampleQuestionButton(string question)
        {
            var buttonObj = new GameObject("SampleQuestion", typeof(RectTransform), typeof(Image), typeof(Button), typeof(HorizontalLayoutGroup), typeof(LayoutElement));
            buttonObj.transform.SetParent(sampleQuestionsRect, false);
            buttonObj.GetComponent<LayoutElement>().flexibleWidth = 0f;

            var fill = buttonObj.GetComponent<Image>();
            ApplySubtleRounding(fill);
            fill.color = Color.white;

            var shadow = buttonObj.AddComponent<Shadow>();
            shadow.effectColor = new Color(0.08f, 0.12f, 0.22f, 0.08f);
            shadow.effectDistance = new Vector2(0f, -2f);

            var layout = buttonObj.GetComponent<HorizontalLayoutGroup>();
            layout.padding = new RectOffset(16, 14, 11, 11);
            layout.spacing = 10f;
            layout.childAlignment = TextAnchor.MiddleRight;
            layout.childControlWidth = true;
            layout.childControlHeight = true;
            layout.childForceExpandWidth = false;
            layout.childForceExpandHeight = false;

            var label = new GameObject("Text", typeof(RectTransform), typeof(Text), typeof(LayoutElement)).GetComponent<Text>();
            label.transform.SetParent(buttonObj.transform, false);
            label.font = statusLabel.font;
            label.fontSize = 17;
            label.color = Ink;
            label.text = question;
            label.alignment = TextAnchor.MiddleRight;
            label.horizontalOverflow = HorizontalWrapMode.Wrap;
            label.verticalOverflow = VerticalWrapMode.Overflow;
            label.supportRichText = false;
            label.raycastTarget = false;
            label.GetComponent<LayoutElement>().flexibleWidth = 1f;

            var chevron = new GameObject("Arrow", typeof(RectTransform), typeof(Text), typeof(LayoutElement)).GetComponent<Text>();
            chevron.transform.SetParent(buttonObj.transform, false);
            chevron.font = statusLabel.font;
            chevron.fontSize = 20;
            chevron.fontStyle = FontStyle.Bold;
            chevron.color = new Color32(230, 0, 18, 175);
            chevron.text = "›";
            chevron.alignment = TextAnchor.MiddleCenter;
            chevron.raycastTarget = false;
            chevron.GetComponent<LayoutElement>().preferredWidth = 16f;

            var button = buttonObj.GetComponent<Button>();
            button.targetGraphic = fill;
            ColorBlock colors = button.colors;
            colors.normalColor = new Color32(255, 243, 244, 248);
            colors.highlightedColor = new Color32(255, 224, 227, 255);
            colors.pressedColor = new Color32(255, 208, 212, 255);
            colors.selectedColor = new Color32(255, 243, 244, 248);
            colors.disabledColor = new Color32(245, 245, 245, 200);
            button.colors = colors;
            button.onClick.AddListener(() => OnSampleQuestionClicked(question));
            return button;
        }

        private void OnSampleQuestionClicked(string question)
        {
            if (state == AITutorState.Transcribing || state == AITutorState.Searching || state == AITutorState.Recording)
                return;
            SetSampleQuestionsVisible(false);
            SampleQuestionSelected?.Invoke(question);
        }

        private void SetSampleQuestionsVisible(bool visible)
        {
            sampleQuestionsVisible = visible;
            if (sampleQuestionsRect != null)
                sampleQuestionsRect.gameObject.SetActive(visible);
            UpdateLayoutOffsetsImmediate();
            ScheduleLayoutRefresh();
        }

        private void RefreshConversationChrome()
        {
            if (clearButton != null)
            {
                clearButton.interactable = true;
                var visual = clearButton.GetComponent<ClearButtonVisual>();
                if (visual != null) visual.SetHasMessages(hasMessages);
            }
        }

        private sealed class ClearButtonVisual : MonoBehaviour,
            IPointerEnterHandler, IPointerExitHandler, IPointerDownHandler, IPointerUpHandler
        {
            private Image border;
            private Image fill;
            private Text label;
            private bool hovered;
            private bool pressed;
            private bool hasMessages;

            public void Configure(Image borderImage, Image fillImage, Text labelText)
            {
                border = borderImage;
                fill = fillImage;
                label = labelText;
                Refresh();
            }

            public void SetHasMessages(bool active)
            {
                hasMessages = active;
                Refresh();
            }

            public void OnPointerEnter(PointerEventData eventData)
            {
                hovered = true;
                Refresh();
            }

            public void OnPointerExit(PointerEventData eventData)
            {
                hovered = false;
                pressed = false;
                Refresh();
            }

            public void OnPointerDown(PointerEventData eventData)
            {
                if (eventData.button == PointerEventData.InputButton.Left)
                {
                    pressed = true;
                    Refresh();
                }
            }

            public void OnPointerUp(PointerEventData eventData)
            {
                pressed = false;
                Refresh();
            }

            private void OnDisable()
            {
                hovered = false;
                pressed = false;
                Refresh();
            }

            private void Refresh()
            {
                if (border == null || fill == null || label == null) return;
                if (pressed)
                {
                    border.color = HoverRed;
                    fill.color = HoverRed;
                    label.color = Color.white;
                    transform.localScale = new Vector3(0.985f, 0.985f, 1f);
                }
                else if (hovered)
                {
                    border.color = Red;
                    fill.color = Red;
                    label.color = Color.white;
                    transform.localScale = new Vector3(1.02f, 1.02f, 1f);
                }
                else
                {
                    border.color = Red;
                    fill.color = Color.white;
                    label.color = hasMessages ? Red : new Color32(230, 0, 18, 220);
                    transform.localScale = Vector3.one;
                }
            }
        }

        private void ScheduleLayoutRefresh()
        {
            if (!isActiveAndEnabled || !IsExpanded || sampleQuestionsRect == null) return;
            if (layoutRoutine != null) StopCoroutine(layoutRoutine);
            layoutRoutine = StartCoroutine(RefreshLayoutNextFrame());
        }

        private IEnumerator RefreshLayoutNextFrame()
        {
            yield return null;
            UpdateLayoutOffsetsImmediate();
            layoutRoutine = null;
        }

        private void UpdateLayoutOffsetsImmediate()
        {
            if (scroll == null) return;
            float baseBottom = statusVisible ? 150f : 116f;
            float bottomOffset = baseBottom;
            if (sampleQuestionsVisible && sampleQuestionsRect != null && sampleQuestionsRect.gameObject.activeSelf)
            {
                float sampleBottom = baseBottom + 4f;
                sampleQuestionsRect.anchoredPosition = new Vector2(sampleQuestionsRect.anchoredPosition.x, sampleBottom);
                Canvas.ForceUpdateCanvases();
                LayoutRebuilder.ForceRebuildLayoutImmediate(sampleQuestionsRect);
                float sampleHeight = Mathf.Max(0f, sampleQuestionsRect.rect.height);
                if (sampleHeight > 0f)
                    bottomOffset = sampleBottom + sampleHeight + 8f;
            }
            Place((RectTransform)scroll.transform, Vector2.zero, Vector2.one, new Vector2(15f, bottomOffset), new Vector2(-15f, -52f));
        }

        private static RectTransform Graphic(string name, Transform parent, Color color)
        {
            var image = new GameObject(name, typeof(RectTransform), typeof(Image)).GetComponent<Image>();
            image.transform.SetParent(parent, false);
            image.raycastTarget = false;
            image.color = color;
            return image.rectTransform;
        }

        private static void Place(RectTransform rect, Vector2 min, Vector2 max, Vector2 offsetMin, Vector2 offsetMax)
        {
            rect.anchorMin = min;
            rect.anchorMax = max;
            rect.offsetMin = offsetMin;
            rect.offsetMax = offsetMax;
        }

        private static IEnumerator FadeIn(CanvasGroup group)
        {
            float start = Time.unscaledTime;
            while (group && Time.unscaledTime - start < .16f)
            {
                group.alpha = (Time.unscaledTime - start) / .16f;
                yield return null;
            }
            if (group) group.alpha = 1f;
        }
    }
}
