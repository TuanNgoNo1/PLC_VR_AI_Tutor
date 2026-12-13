using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Text;
using PDTwin.Point;
using PDTwin.RuntimeUI;
using UnityEngine;
using UnityEngine.Networking;

namespace PDTwin.AITutor
{
    public sealed class AITutorVoiceClient : MonoBehaviour
    {
        [SerializeField] private AITutorPanelView panel;
        [SerializeField] private string baseUrl = "https://plc-ai-tutor.tailaad0eb.ts.net";
        [SerializeField] private int requestTimeoutSeconds = 45;

        private const int WavRate = 16000;
        private const int CaptureSeconds = 30;
        private const float MaxHoldSeconds = 28f;
        private AudioClip recording;
        private string device;
        private string sessionId;
        private float startedAt;
        private float nextMeterSample;
        private float[] meterSamples;
        private Coroutine operation;
        private UnityWebRequest activeRequest;
        private ChatContext context = new ChatContext();
        private ChatContext recordingContext;
        private CircuitManager circuitManager;
        private PLCController_v2 plcController;
        public Func<AITutorPracticeState> ReadPracticeState { get; set; }

        public event Action<string[]> HighlightRequested;

        [Serializable] private sealed class Transcript { public string text; }
        [Serializable] private sealed class BackendError { public string detail; }
        [Serializable] private sealed class ChatContext
        {
            public string step_id;
            public string object_id;
            public AITutorPracticeState practice_state;
        }
        [Serializable] private sealed class ChatBody
        {
            public string lesson_id = "bai1";
            public string session_id;
            public string question;
            public ChatContext context;
        }
        [Serializable] private sealed class Source { public string title; public string reference; }
        [Serializable] private sealed class SceneAction { public string type; public string[] target_ids; }
        [Serializable] private sealed class ChatReply
        {
            public string answer;
            public string mode;
            public Source[] sources;
            public SceneAction[] actions;
        }

        private void Awake()
        {
            if (panel == null) panel = GetComponentInChildren<AITutorPanelView>(true);
            BindSceneContext();
            ReadPracticeState ??= CapturePracticeState;
            sessionId = Guid.NewGuid().ToString("N");
        }

        private void OnEnable()
        {
            if (panel == null) return;
            panel.Microphone.RecordingStarted += StartRecording;
            panel.Microphone.RecordingStopped += CompleteRecording;
            panel.Microphone.RecordingCanceled += CancelRecording;
            panel.Collapsed += CancelCurrentTurn;
            panel.SampleQuestionSelected += SubmitQuestion;
            panel.ClearConversationRequested += ResetConversation;
        }

        private void OnDisable()
        {
            if (panel == null) return;
            panel.Microphone.RecordingStarted -= StartRecording;
            panel.Microphone.RecordingStopped -= CompleteRecording;
            panel.Microphone.RecordingCanceled -= CancelRecording;
            panel.Collapsed -= CancelCurrentTurn;
            panel.SampleQuestionSelected -= SubmitQuestion;
            panel.ClearConversationRequested -= ResetConversation;
            CancelCurrentTurn();
        }

        public void SetContext(string stepId, string objectId = null)
        {
            context = new ChatContext { step_id = stepId, object_id = objectId };
        }

        public void SubmitQuestion(string question)
        {
            if (panel == null || string.IsNullOrWhiteSpace(question) || operation != null || recording != null)
                return;

            string trimmed = question.Trim();
            var capturedContext = CaptureContext();
            panel.AddUserMessage(trimmed);
            AITutorConversationStore.RecordQuestion(sessionId, trimmed);
            panel.SetState(AITutorState.Searching);
            operation = StartCoroutine(SendChatQuestion(trimmed, capturedContext));
        }

        public void ResetConversation()
        {
            CancelCurrentTurn();
            if (panel != null)
            {
                panel.ClearConversation();
                panel.SetState(AITutorState.Ready);
            }
        }

        public void CancelCurrentTurn()
        {
            panel.Microphone.CancelPress();
            CancelRecording();
            if (panel.isActiveAndEnabled) panel.SetState(AITutorState.Ready);
        }

        private void Update()
        {
            if (recording == null) return;
            if (Time.unscaledTime - startedAt >= MaxHoldSeconds)
            {
                FailRecording("Đã tới giới hạn thu âm. Hãy giữ nút và hỏi ngắn hơn.");
                return;
            }
            if (Time.unscaledTime < nextMeterSample) return;
            nextMeterSample = Time.unscaledTime + .04f;
            int frames = Microphone.GetPosition(device);
            int window = meterSamples.Length / recording.channels;
            if (frames < window || !recording.GetData(meterSamples, frames - window)) return;
            float energy = 0f;
            foreach (float sample in meterSamples) energy += sample * sample;
            panel.SetRecordingLevel(Mathf.Sqrt(energy / meterSamples.Length) * 5f);
        }

        private void StartRecording()
        {
            recordingContext = CaptureContext();
            if (!Application.HasUserAuthorization(UserAuthorization.Microphone))
            {
                operation = StartCoroutine(RequestPermission());
                return;
            }
            OpenMicrophone();
        }

        private IEnumerator RequestPermission()
        {
            yield return Application.RequestUserAuthorization(UserAuthorization.Microphone);
            operation = null;
            panel.Microphone.CancelPress();
            panel.ShowError(Application.HasUserAuthorization(UserAuthorization.Microphone)
                ? "Đã cấp quyền mic. Giữ nút để nói."
                : "Hãy cấp quyền microphone cho ứng dụng rồi thử lại.");
        }

        private void OpenMicrophone()
        {
            var devices = Microphone.devices;
            if (devices.Length == 0)
            {
                FailRecording("Không tìm thấy microphone. Kiểm tra thiết bị đầu vào.");
                return;
            }
            device = devices[0];
            Microphone.GetDeviceCaps(device, out int minimumRate, out int maximumRate);
            int rate = Mathf.Max(WavRate, minimumRate);
            if (maximumRate > 0) rate = Mathf.Min(rate, maximumRate);
            recording = Microphone.Start(device, false, CaptureSeconds, rate);
            if (recording == null)
            {
                FailRecording("Không mở được microphone. Kiểm tra quyền và thiết bị đầu vào.");
                return;
            }
            startedAt = Time.unscaledTime;
            nextMeterSample = startedAt;
            meterSamples = new float[Mathf.Max(1, recording.frequency / 50) * recording.channels];
            panel.SetState(AITutorState.Recording);
        }

        private void CompleteRecording()
        {
            if (recording == null)
            {
                if (operation == null) panel.ShowError("Giữ nút khi bắt đầu nói rồi thử lại.");
                return;
            }
            int frames = Microphone.GetPosition(device);
            if (frames < recording.frequency / 4)
            {
                FailRecording("Đoạn thu quá ngắn. Giữ nút và nói hết câu trước khi thả.");
                return;
            }
            var pcm = new float[frames * recording.channels];
            bool read = recording.GetData(pcm, 0);
            int channels = recording.channels;
            int rate = recording.frequency;
            ReleaseMicrophone();
            if (!read)
            {
                panel.ShowError("Không đọc được đoạn thu âm. Hãy thử lại.");
                return;
            }
            panel.SetState(AITutorState.Transcribing);
            operation = StartCoroutine(Ask(EncodeWav(pcm, channels, rate), recordingContext));
        }

        private void FailRecording(string message)
        {
            panel.Microphone.CancelPress();
            CancelRecording();
            panel.ShowError(message);
        }

        private void CancelRecording()
        {
            ReleaseMicrophone();
            if (operation != null) StopCoroutine(operation);
            operation = null;
            if (activeRequest != null)
            {
                activeRequest.Abort();
                activeRequest.Dispose();
                activeRequest = null;
            }
            if (panel.State == AITutorState.Recording) panel.SetState(AITutorState.Ready);
        }

        private void ReleaseMicrophone()
        {
            if (!string.IsNullOrEmpty(device)) Microphone.End(device);
            device = null;
            if (recording != null) Destroy(recording);
            recording = null;
        }

        private IEnumerator Ask(byte[] wav, ChatContext capturedContext)
        {
            string url = baseUrl.TrimEnd('/');
            var form = new WWWForm();
            form.AddBinaryData("audio", wav, "question.wav", "audio/wav");
            string question;
            using (var request = UnityWebRequest.Post(url + "/tutor-api/v1/transcribe", form))
            {
                request.SetRequestHeader("X-Tutor-Request", "1");
                activeRequest = request;
                request.timeout = requestTimeoutSeconds;
                yield return request.SendWebRequest();
                activeRequest = null;
                if (!Accepted(request)) yield break;
                question = Parse<Transcript>(request.downloadHandler.text)?.text;
            }
            if (string.IsNullOrWhiteSpace(question))
            {
                Error("Không nhận diện được lời nói. Giữ nút và nói lại.");
                yield break;
            }
            string trimmed = question.Trim();
            panel.AddUserMessage(trimmed);
            AITutorConversationStore.RecordQuestion(sessionId, trimmed);
            panel.SetState(AITutorState.Searching);
            yield return SendChatQuestion(trimmed, capturedContext);
        }

        private IEnumerator SendChatQuestion(string question, ChatContext capturedContext)
        {
            string url = baseUrl.TrimEnd('/');
            var requestContext = new ChatContext
            {
                step_id = capturedContext.step_id,
                object_id = capturedContext.object_id,
                practice_state = ReadPracticeState?.Invoke()
            };
            var body = new ChatBody { session_id = sessionId, question = question, context = requestContext };
            string payload = JsonUtility.ToJson(body);
            using (var request = new UnityWebRequest(url + "/tutor-api/v1/chat", UnityWebRequest.kHttpVerbPOST))
            {
                request.uploadHandler = new UploadHandlerRaw(Encoding.UTF8.GetBytes(payload));
                request.downloadHandler = new DownloadHandlerBuffer();
                request.SetRequestHeader("Content-Type", "application/json");
                request.SetRequestHeader("X-Tutor-Request", "1");
                request.timeout = requestTimeoutSeconds;
                activeRequest = request;
                yield return request.SendWebRequest();
                activeRequest = null;
                if (!Accepted(request)) yield break;
                ChatReply reply = Parse<ChatReply>(request.downloadHandler.text);
                if (reply == null || string.IsNullOrWhiteSpace(reply.answer))
                {
                    Error("Backend không trả nội dung. Hãy thử lại.");
                    yield break;
                }
                if (reply.mode != "real")
                {
                    Error("Backend đang ở chế độ mô phỏng. Hãy bật chế độ Gemini.");
                    yield break;
                }
                var references = new StringBuilder();
                foreach (var source in reply.sources ?? Array.Empty<Source>())
                {
                    if (references.Length > 0) references.AppendLine();
                    references.Append(source.title);
                    if (!string.IsNullOrWhiteSpace(source.reference))
                        references.AppendLine().Append(source.reference);
                }
                string sourceText = references.ToString();
                panel.AddAssistantMessage(reply.answer, sourceText);
                AITutorConversationStore.RecordAnswer(sessionId, reply.answer, sourceText);
                panel.SetState(AITutorState.Answered);
                foreach (var action in reply.actions ?? Array.Empty<SceneAction>())
                    if (action.type == "highlight" && action.target_ids != null) HighlightRequested?.Invoke(action.target_ids);
            }
            operation = null;
        }

        private ChatContext CaptureContext()
        {
            BindSceneContext();
            int visibleStep = circuitManager != null ? circuitManager.VisibleStepNumber : 1;
            string stepId = string.IsNullOrWhiteSpace(context.step_id)
                ? $"step_{visibleStep}"
                : context.step_id;
            string objectId = context.object_id;
            if (string.IsNullOrWhiteSpace(objectId))
                objectId = visibleStep == 4 ? "Display" : "Board";

            return new ChatContext { step_id = stepId, object_id = objectId };
        }

        private void BindSceneContext()
        {
            if (circuitManager == null)
                circuitManager = CircuitManager.Instance != null
                    ? CircuitManager.Instance
                    : FindFirstObjectByType<CircuitManager>(FindObjectsInactive.Include);
            if (plcController == null)
                plcController = PLCController_v2.Instance != null
                    ? PLCController_v2.Instance
                    : FindFirstObjectByType<PLCController_v2>(FindObjectsInactive.Include);
        }

        private AITutorPracticeState CapturePracticeState()
        {
            BindSceneContext();
            if (circuitManager == null)
                return null;

            var wires = new List<AITutorPracticeState.WireState>();
            foreach (var wire in circuitManager.ReadConnectedWires())
            {
                wires.Add(new AITutorPracticeState.WireState
                {
                    step = wire.Step,
                    first = wire.First,
                    second = wire.Second,
                    correct = wire.Correct
                });
            }

            var state = new AITutorPracticeState
            {
                sampled_at = DateTimeOffset.UtcNow.ToString("o", CultureInfo.InvariantCulture),
                visible_step = circuitManager.VisibleStepNumber,
                practice_step = circuitManager.PracticeStepNumber,
                correct_wires = Mathf.Clamp(circuitManager.completedWires, 0, 100),
                connected_wires = wires.Count,
                total_wires = Mathf.Clamp(circuitManager.totalWires, 0, 100),
                selected_socket = circuitManager.SelectedSocketId,
                wiring_popup = circuitManager.IsPopupVisible,
                wires = wires.ToArray(),
                gateway_mode = FindFirstObjectByType<GatewayModeStatusClient>()?.Mode
            };

            CaptureScoreState(state);

            if (plcController != null)
                state.plc = CapturePlcState(plcController);

            return state;
        }

        private static void CaptureScoreState(AITutorPracticeState state)
        {
            Bai1PointController scorer = FindFirstObjectByType<Bai1PointController>();
            if (scorer == null || !scorer.CanReadScore)
                return;

            var score = scorer.ReadScore();
            var tests = new AITutorPracticeState.TestState[2];
            for (int index = 0; index < tests.Length; index++)
            {
                var test = scorer.ReadTest(index);
                tests[index] = new AITutorPracticeState.TestState
                {
                    state = test.State,
                    attempts_remaining = test.Attempts,
                    score = test.Score,
                    result = test.Result
                };
            }

            state.score = new AITutorPracticeState.ScoreState
            {
                available = true,
                total = score.Total,
                wiring = score.Wiring,
                submitted = score.Submitted,
                current_test = score.CurrentTest,
                notice = score.Notice,
                tests = tests
            };
        }

        private static AITutorPracticeState.PlcState CapturePlcState(PLCController_v2 controller)
        {
            var settings = controller.ReadHmiSettings();
            var telemetry = controller.LatestTelemetry;
            bool freshTelemetry = IsTelemetryFresh(telemetry);
            return new AITutorPracticeState.PlcState
            {
                available = true,
                gateway_online = controller.IsPiOnline,
                set_rpm = settings.Speed,
                target_rotations = settings.Rotations,
                target_angle = settings.Angle,
                mode = settings.Mode,
                set_direction = settings.Direction,
                motor = new AITutorPracticeState.MotorState
                {
                    available = freshTelemetry && controller.IsPiOnline,
                    running = telemetry != null && telemetry.running,
                    rpm = telemetry != null ? telemetry.speedRpm : 0f,
                    encoder_count = telemetry != null ? telemetry.encoderCount : 0,
                    angle = telemetry != null ? telemetry.angle : 0f,
                    rotations = telemetry != null ? telemetry.rotations : 0f,
                    pulse_frequency = telemetry != null ? telemetry.pulseFrequency : 0f,
                    direction = telemetry != null ? telemetry.direction : null
                }
            };
        }

        private static bool IsTelemetryFresh(PLCController_v2.MotorTelemetry telemetry)
        {
            if (telemetry == null || !telemetry.backendSynced || string.IsNullOrWhiteSpace(telemetry.timestamp))
                return false;
            if (!DateTimeOffset.TryParse(telemetry.timestamp, CultureInfo.InvariantCulture,
                    DateTimeStyles.AssumeUniversal, out DateTimeOffset sampledAt))
                return false;

            double ageSeconds = (DateTimeOffset.UtcNow - sampledAt).TotalSeconds;
            return ageSeconds >= -3 && ageSeconds <= 3;
        }

        private bool Accepted(UnityWebRequest request)
        {
            if (request.result == UnityWebRequest.Result.Success) return true;
            string detail = Parse<BackendError>(request.downloadHandler?.text)?.detail;
            if (string.IsNullOrWhiteSpace(detail)) detail = "Không kết nối được backend. Hãy thử lại.";
            Error(detail);
            return false;
        }

        private void Error(string message)
        {
            operation = null;
            panel.ShowError(message);
        }

        private static T Parse<T>(string json) where T : class
        {
            if (string.IsNullOrWhiteSpace(json)) return null;
            try { return JsonUtility.FromJson<T>(json); }
            catch (ArgumentException) { return null; }
        }

        private static byte[] EncodeWav(float[] pcm, int channels, int sourceRate)
        {
            int sourceFrames = pcm.Length / channels;
            int frames = Mathf.FloorToInt((float)sourceFrames * WavRate / sourceRate);
            using var stream = new MemoryStream(44 + frames * 2);
            using var writer = new BinaryWriter(stream, Encoding.ASCII);
            writer.Write(Encoding.ASCII.GetBytes("RIFF"));
            writer.Write(36 + frames * 2);
            writer.Write(Encoding.ASCII.GetBytes("WAVEfmt "));
            writer.Write(16);
            writer.Write((short)1);
            writer.Write((short)1);
            writer.Write(WavRate);
            writer.Write(WavRate * 2);
            writer.Write((short)2);
            writer.Write((short)16);
            writer.Write(Encoding.ASCII.GetBytes("data"));
            writer.Write(frames * 2);
            for (int index = 0; index < frames; index++)
            {
                float position = (float)index * sourceRate / WavRate;
                int left = Mathf.FloorToInt(position);
                int right = Mathf.Min(left + 1, sourceFrames - 1);
                float sample = 0;
                for (int channel = 0; channel < channels; channel++)
                    sample += Mathf.Lerp(pcm[left * channels + channel], pcm[right * channels + channel], position - left);
                writer.Write((short)Mathf.RoundToInt(Mathf.Clamp(sample / channels, -1, 1) * short.MaxValue));
            }
            return stream.ToArray();
        }
    }
}
