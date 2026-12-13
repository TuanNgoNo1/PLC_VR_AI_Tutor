import json
from pathlib import Path

from server.gemini import ModelReply
from server.real_tutor import BAI1_TUTOR, BAI2_TUTOR, answer_chat
from server.retrieval import Chunk, build_indexes
from server.schemas import ChatRequest

ROOT = Path(__file__).resolve().parents[1]
CHUNK = Chunk("B1-SERVO-001", "Servo driver", "Nguồn kiểm thử", "servo", "Driver nhận tín hiệu.")


class RecordingGemini:
    chat_model = "test-model"

    def __init__(self):
        self.system = ""
        self.payload = {}

    def generate(self, _model, system, parts, _schema):
        self.system = system
        self.payload = json.loads(parts[0]["text"])
        return ModelReply(answer="Driver nhận tín hiệu.", source_ids=[CHUNK.id], actions=[])


def test_bai1_prompt_receives_vr_context_and_selected_object():
    client = RecordingGemini()
    request = ChatRequest(
        lesson_id="bai1",
        session_id="test",
        question="Thiết bị này làm gì?",
        context={"object_id": "rotor_encoder", "step_id": "wiring-2", "selected_text": "Encoder"},
    )

    answer_chat(client, request, [("Encoder là gì?", "Thiết bị phản hồi vị trí.")], [CHUNK],
                frozenset({"rotor_encoder"}))

    assert BAI1_TUTOR in client.system
    assert BAI2_TUTOR not in client.system
    assert client.payload["context"]["object_id"] == "rotor_encoder"
    assert client.payload["context"]["step_id"] == "wiring-2"
    assert client.payload["allowed_object_ids"] == ["rotor_encoder"]
    assert client.payload["history"] == [{"question": "Encoder là gì?", "answer": "Thiết bị phản hồi vị trí."}]


def test_bai2_prompt_remains_lesson_specific():
    client = RecordingGemini()
    request = ChatRequest(lesson_id="bai2", session_id="test", question="Ladder là gì?")

    answer_chat(client, request, [], [CHUNK], frozenset())

    assert BAI2_TUTOR in client.system
    assert BAI1_TUTOR not in client.system


def test_bai1_follow_up_retrieves_from_previous_question():
    index = build_indexes(ROOT / "kb")["bai1"]
    request = ChatRequest(lesson_id="bai1", session_id="test", question="Thế còn chiều quay thì sao?")

    chunks = index.search(request, previous_questions=["Encoder phản hồi gì và kênh A B có tác dụng gì?"])

    assert chunks
    assert chunks[0].id == "SH-ENC-01"


def test_bai1_prompt_lists_and_hides_code_names():
    assert "mỗi ý một dòng" in BAI1_TUTOR
    assert "ERR_RESET" in BAI1_TUTOR and "nhãn" in BAI1_TUTOR
