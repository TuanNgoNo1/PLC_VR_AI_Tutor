using System;
using System.Collections;
using System.Globalization;
using System.Linq;
using PDTwin.Point;
using PDTwin.RuntimeUI;
using UnityEngine;

namespace PDTwin.AITutor
{
    public sealed class AITutorMockController : MonoBehaviour
    {
        private static readonly string[] Contexts =
        {
            "Bước 1 — Đấu nối mạch điều khiển",
            "Bước 2 — Đấu nối Encoder",
            "Bước 3 — Đấu nối mạch lực",
            "Bước 4 — Vận hành"
        };

        [SerializeField] private AITutorPanelView panel;
        [SerializeField] private CircuitManager circuit;
        [SerializeField] private AITutorVoiceClient liveVoice;
        private RectTransform panelRect;
        private int step = -1;
        private int turn;
        private string mockSessionId;
        private Coroutine pending;

        private void OnEnable()
        {
            panelRect = (RectTransform)panel.transform;
            if (liveVoice != null)
            {
                liveVoice.ReadPracticeState = CapturePracticeState;
                return;
            }
            mockSessionId = Guid.NewGuid().ToString("N");
            panel.Microphone.RecordingStarted += Begin;
            panel.Microphone.RecordingStopped += End;
            panel.Microphone.RecordingCanceled += Cancel;
            panel.Collapsed += Cancel;
            panel.SampleQuestionSelected += HandleSampleQuestion;
            panel.ClearConversationRequested += HandleClearConversation;
        }

        private void OnDisable()
        {
            panel.Microphone.RecordingStarted -= Begin;
            panel.Microphone.RecordingStopped -= End;
            panel.Microphone.RecordingCanceled -= Cancel;
            panel.Collapsed -= Cancel;
            panel.SampleQuestionSelected -= HandleSampleQuestion;
            panel.ClearConversationRequested -= HandleClearConversation;
            if (pending != null) StopCoroutine(pending);
            pending = null;
            if (liveVoice == null) panel.Microphone.CancelPress();
            else liveVoice.ReadPracticeState = null;
            step = -1;
        }

        private void LateUpdate()
        {
            if (step < 0)
            {
                var canvas = GameObject.Find("StepNavigation_Canvas");
                if (canvas == null) return;
                panelRect.SetParent(canvas.transform, false);
                panelRect.SetAsLastSibling();
                panel.SetInteractionMode(AITutorInteractionMode.Desktop);
            }
            int visible = Mathf.Clamp(circuit.VisibleStepNumber - 1, 0, 3);
            if (visible == step) return;
            if (liveVoice != null) liveVoice.CancelCurrentTurn();
            else Cancel();
            step = visible;
            panel.SetContext(Contexts[step]);
            if (liveVoice != null) liveVoice.SetContext("step_" + (step + 1));
            bool operation = step == 3;
            panelRect.anchorMin = operation ? new Vector2(.671f, .062f) : new Vector2(.846f, .857f);
            panelRect.anchorMax = operation ? new Vector2(.975f, .779f) : new Vector2(.975f, .914f);
            panelRect.offsetMin = panelRect.offsetMax = Vector2.zero;
            panel.SetExpansionAvailable(operation);
            if (operation) panel.Expand();
        }

        private AITutorPracticeState CapturePracticeState()
        {
            var now = DateTimeOffset.UtcNow;
            var state = new AITutorPracticeState
            {
                sampled_at = now.ToString("o"),
                visible_step = circuit.VisibleStepNumber,
                practice_step = circuit.PracticeStepNumber,
                correct_wires = circuit.completedWires,
                total_wires = circuit.totalWires,
                selected_socket = circuit.SelectedSocketId,
                wiring_popup = circuit.IsPopupVisible,
                wires = circuit.ReadConnectedWires().Select(wire => new AITutorPracticeState.WireState
                {
                    step = wire.Step, first = wire.First, second = wire.Second, correct = wire.Correct
                }).ToArray(),
                gateway_mode = FindFirstObjectByType<GatewayModeStatusClient>()?.Mode
            };
            var scorer = FindFirstObjectByType<Bai1PointController>();
            if (scorer != null && scorer.CanReadScore)
            {
                var score = scorer.ReadScore();
                var tests = new AITutorPracticeState.TestState[2];
                for (int index = 0; index < tests.Length; index++)
                {
                    var test = scorer.ReadTest(index);
                    tests[index] = new AITutorPracticeState.TestState
                    {
                        state = test.State, attempts_remaining = test.Attempts, score = test.Score, result = test.Result
                    };
                }
                state.score = new AITutorPracticeState.ScoreState
                {
                    available = true, total = score.Total, wiring = score.Wiring, submitted = score.Submitted,
                    current_test = score.CurrentTest, notice = score.Notice, tests = tests
                };
            }
            var plc = PLCController_v2.Instance;
            if (plc != null)
            {
                var hmi = plc.ReadHmiSettings();
                state.plc = new AITutorPracticeState.PlcState
                {
                    available = true, gateway_online = plc.IsPiOnline, set_rpm = hmi.Speed, target_rotations = hmi.Rotations,
                    target_angle = hmi.Angle, mode = hmi.Mode, set_direction = hmi.Direction
                };
                var telemetry = plc.LatestTelemetry;
                if (plc.IsPiOnline && telemetry != null && telemetry.backendSynced
                    && DateTimeOffset.TryParse(telemetry.timestamp, CultureInfo.InvariantCulture,
                        DateTimeStyles.AssumeLocal, out var timestamp)
                    && (now - timestamp).TotalSeconds is >= -1 and <= 3)
                {
                    state.plc.motor = new AITutorPracticeState.MotorState
                    {
                        available = true, running = telemetry.running, rpm = telemetry.speedRpm, encoder_count = telemetry.encoderCount,
                        angle = telemetry.angle, rotations = telemetry.rotations, pulse_frequency = telemetry.pulseFrequency,
                        direction = telemetry.direction
                    };
                }
            }
            return state;
        }

        private void Begin() => panel.SetState(AITutorState.Recording);
        private void End() => pending = StartCoroutine(Simulate());
        private void Cancel()
        {
            if (pending != null) StopCoroutine(pending);
            pending = null;
            panel.SetState(AITutorState.Ready);
        }

        private void HandleSampleQuestion(string question)
        {
            if (pending != null || string.IsNullOrWhiteSpace(question)) return;
            pending = StartCoroutine(SimulateSampleQuestion(question.Trim()));
        }

        private void HandleClearConversation()
        {
            Cancel();
            panel.ClearConversation();
            panel.SetState(AITutorState.Ready);
        }

        private IEnumerator SimulateSampleQuestion(string question)
        {
            panel.AddUserMessage(question);
            AITutorConversationStore.RecordQuestion(mockSessionId, question);
            panel.SetState(AITutorState.Searching);
            yield return new WaitForSecondsRealtime(.55f);
            (string answer, string source) = ResolveMockReply(question);
            panel.AddAssistantMessage(answer, source);
            AITutorConversationStore.RecordAnswer(mockSessionId, answer, source);
            panel.SetState(AITutorState.Answered);
            pending = null;
        }

        private static (string Answer, string Source) ResolveMockReply(string question)
        {
            string lower = question.ToLowerInvariant();
            if (lower.Contains("start") || lower.Contains("hmi"))
            {
                return (
                    "Trên HMI, hãy chọn chế độ mục tiêu (số vòng hoặc góc), nhập giá trị lớn hơn 0 rồi bấm SET trước khi bấm START.",
                    "Mô phỏng · KB Bài 1 — HMI (B1-HMI-01)");
            }
            if (lower.Contains("rst") || lower.Contains("reset"))
            {
                return (
                    "RST dùng để reset lỗi (ERR_RESET), còn RESET DỮ LIỆU dùng để đặt lại bộ đếm (RESET_COUNTER). Hãy kiểm tra đúng nhãn nút trên HMI.",
                    "Mô phỏng · KB Bài 1 — HMI (B1-HMI-02)");
            }
            if (lower.Contains("test 1") || lower.Contains("test 2"))
            {
                return (
                    "Test 1 kiểm tra chế độ số vòng theo chiều quay, tốc độ và thay đổi encoder. Test 2 kiểm tra chế độ góc qua hai pha thuận/ngược rồi so vị trí cuối với mốc ban đầu.",
                    "Mô phỏng · KB Bài 1 — Test (B1-TEST-03)");
            }
            return (
                "Encoder phản hồi vị trí của trục dưới dạng xung. Hai kênh A và B lệch pha giúp xác định chiều quay, và độ thay đổi số đếm theo thời gian giúp suy ra tốc độ.",
                "Mô phỏng · KB Bài 1 — Encoder (SH-ENC-01)");
        }

        private IEnumerator Simulate()
        {
            panel.SetState(AITutorState.Transcribing);
            yield return new WaitForSecondsRealtime(.65f);
            int current = turn++ % 3;
            if (current == 2)
            {
                panel.ShowError("Mô phỏng lỗi nhận diện. Giữ chuột để thử lại.");
                pending = null;
                yield break;
            }
            bool encoder = current == 0;
            string question = encoder ? "Encoder có chức năng gì?" : "RST và RESET DỮ LIỆU khác nhau thế nào?";
            string answer = encoder
                ? "Encoder phản hồi vị trí của trục. Thứ tự tín hiệu hai kênh A và B giúp xác định chiều quay."
                : "RST dùng để reset lỗi. RESET DỮ LIỆU đặt lại bộ đếm. Hãy xem đúng nhãn và vị trí của nút trên HMI.";
            string source = encoder ? "Mô phỏng · KB Bài 1 — Encoder" : "Mô phỏng · KB Bài 1 — HMI";
            panel.AddUserMessage(question);
            AITutorConversationStore.RecordQuestion(mockSessionId, question);
            panel.SetState(AITutorState.Searching);
            yield return new WaitForSecondsRealtime(.75f);
            panel.AddAssistantMessage(answer, source);
            AITutorConversationStore.RecordAnswer(mockSessionId, answer, source);
            panel.SetState(AITutorState.Answered);
            pending = null;
        }
    }
}
