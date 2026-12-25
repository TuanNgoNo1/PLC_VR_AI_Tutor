"""Kiểm tra quy tắc action Bài 1, registry thật và giới hạn gửi. Chạy: python -m pytest -q"""
import json
import os
from pathlib import Path

os.environ.setdefault("AI_MODE", "mock")

from fastapi.testclient import TestClient  # noqa: E402

from server.gemini import ModelReply  # noqa: E402
from server.main import SCENE_OBJECT_IDS, app  # noqa: E402
from server.real_tutor import NO_EVIDENCE, answer_chat  # noqa: E402
from server.retrieval import Chunk, build_indexes  # noqa: E402
from server.schemas import ChatRequest, SceneAction  # noqa: E402

ROOT = Path(__file__).resolve().parents[1]
CHUNK = Chunk("B1-SERVO-001", "Servo", "Nguồn", "servo", "Nội dung")


class FakeGemini:
    chat_model = "fake"

    def __init__(self, reply: ModelReply):
        self.reply = reply

    def generate(self, *_args):
        return self.reply


def ask(lesson, object_id, reply, chunks=(CHUNK,)):
    request = ChatRequest(lesson_id=lesson, session_id="t", question="Thiết bị này làm gì?",
                          context={"object_id": object_id})
    return answer_chat(FakeGemini(reply), request, [], list(chunks), SCENE_OBJECT_IDS)


def test_registry_is_real_and_has_scene_ids():
    registry = json.loads((ROOT / "contract" / "scene_objects.json").read_text(encoding="utf-8"))
    assert registry["mock_only"] is False
    assert {"PC3", "Display", "rotor_alt", "rotor_encoder", "Switch", "Board"} <= SCENE_OBJECT_IDS


def test_grounded_answer_highlights_selected_device_even_if_model_forgets():
    reply = ModelReply(answer="Encoder đo vị trí.", source_ids=["B1-SERVO-001"], actions=[])
    result = ask("bai1", "rotor_encoder", reply)
    assert result.actions == [SceneAction(type="highlight", target_ids=["rotor_encoder"])]


def test_model_cannot_highlight_another_device():
    reply = ModelReply(answer="x", source_ids=["B1-SERVO-001"],
                       actions=[SceneAction(type="highlight", target_ids=["PC3"])])
    result = ask("bai1", "rotor_encoder", reply)
    assert result.actions == [SceneAction(type="highlight", target_ids=["rotor_encoder"])]


def test_unknown_object_and_no_source_give_no_action():
    reply = ModelReply(answer="x", source_ids=["B1-SERVO-001"], actions=[])
    assert ask("bai1", "microphone_button", reply).actions == []
    no_source = ModelReply(answer="x", source_ids=["KHONG-CO"], actions=[])
    result = ask("bai1", "rotor_encoder", no_source)
    assert result.answer == NO_EVIDENCE and result.actions == []


def test_bai2_never_has_actions():
    reply = ModelReply(answer="x", source_ids=["B1-SERVO-001"],
                       actions=[SceneAction(type="highlight", target_ids=["rotor_encoder"])])
    assert ask("bai2", "rotor_encoder", reply).actions == []


def test_device_label_steers_retrieval_for_opaque_ids():
    index = build_indexes(ROOT / "kb")["bai1"]
    request = ChatRequest(lesson_id="bai1", session_id="t", question="Thiết bị này dùng để làm gì?",
                          context={"object_id": "rotor_encoder"})
    ids = [chunk.id for chunk in index.search(request, "Encoder")]
    assert ids and ids[0] in {"SH-ENC-001", "SH-ENC-01"}


def test_mock_highlight_uses_real_ids():
    client = TestClient(app)
    body = {"lesson_id": "bai1", "session_id": "t", "question": "mock:highlight",
            "context": {"object_id": "rotor_encoder"}}
    data = client.post("/api/v1/chat", json=body).json()
    assert data["mode"] == "mock"
    assert data["actions"] == [{"type": "highlight", "target_ids": ["rotor_encoder"]}]


def test_rate_limit_reads_env(monkeypatch):
    import server.tutor_access as access
    access._requests.clear()
    monkeypatch.setenv("TUTOR_RATE_PER_CLIENT", "2")
    client = TestClient(app)
    headers = {"X-Tutor-Request": "1"}
    body = {"lesson_id": "bai2", "session_id": "t", "question": "Ladder là gì?"}
    codes = [client.post("/tutor-api/v1/chat", json=body, headers=headers).status_code for _ in range(3)]
    assert codes == [200, 200, 429]
    access._requests.clear()


def test_deictic_question_follows_selected_device():
    index = build_indexes(ROOT / "kb")["bai1"]
    request = ChatRequest(lesson_id="bai1", session_id="t", question="Thiết bị này dùng để làm gì?",
                          context={"object_id": "PC3"})
    ids = [chunk.id for chunk in index.search(request, "PLC Mitsubishi FX3U")]
    assert {"SH-PLC-01", "SH-PLC-02"} & set(ids[:4])


def test_selected_object_label_reaches_model():
    from server.real_tutor import BAI1_TUTOR, answer_chat
    from server.retrieval import Chunk
    from server.schemas import ChatRequest
    seen = {}

    class Fake:
        chat_model = "m"

        def generate(self, model, system, parts, schema):
            seen["payload"] = parts[0]["text"]
            return schema(answer="PLC Mitsubishi FX3U điều khiển hệ thống.", source_ids=["SH-PLC-01"], actions=[])

    chunk = Chunk(id="SH-PLC-01", title="PLC", reference="r", keywords="", text="PLC")
    request = ChatRequest(lesson_id="bai1", session_id="s", question="Thiết bị này dùng để làm gì?", context={"object_id": "PC3"})
    answer_chat(Fake(), request, [], [chunk], frozenset({"PC3"}), "PLC Mitsubishi FX3U")
    assert '"selected_object_label": "PLC Mitsubishi FX3U"' in seen["payload"]
    assert "selected_object_label" in BAI1_TUTOR
