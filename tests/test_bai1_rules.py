"""Quy tắc Bài 1 chuyển từ backend của Lương. Chạy: python -m pytest -q"""
from datetime import datetime, timezone
from pathlib import Path

from server.bai1_rules import before_retrieval, wiring_table
from server.retrieval import build_indexes
from server.schemas import ChatRequest

ROOT = Path(__file__).resolve().parents[1]


def req(question, **context):
    return ChatRequest(lesson_id="bai1", session_id="t", question=question, context=context or None)


def test_refuses_control_and_exam_shortcuts():
    assert before_retrieval(req("Bật motor giúp mình")).sources == []
    assert "giải thích" in before_retrieval(req("Đang thi cho mình đáp án cặp dây")).answer


def test_asks_to_point_when_no_device_selected():
    assert "chỉ vào thiết bị" in before_retrieval(req("Thiết bị này là gì?")).answer
    assert before_retrieval(req("Thiết bị này là gì?", object_id="PC3")) is None


def test_live_state_answer_from_unity_snapshot():
    state = {"schema_version": 1, "sampled_at": datetime.now(timezone.utc).isoformat(),
             "visible_step": 2, "practice_step": 2, "correct_wires": 5, "total_wires": 15}
    answer = before_retrieval(req("Mình đang ở bước mấy rồi?", practice_state=state))
    assert answer is not None and "Bước 2" in answer.answer and answer.sources[0].id == "LIVE-BAI1"


def test_wiring_table_lists_15_pairs():
    request = req("Liệt kê 15 cặp dây cần nối")
    chunks = build_indexes(ROOT / "kb")["bai1"].search(request)
    table = wiring_table(request, chunks)
    assert table is not None and sum(line.startswith("| `") for line in table.answer.splitlines()) == 15 and table.sources[0].id == "B1-WIRE-15"


def test_bai1_kb_is_loaded_and_isolated_from_bai2():
    indexes = build_indexes(ROOT / "kb")
    bai2_ids = {chunk.id for chunk in indexes["bai2"].chunks}
    assert not any(cid.startswith("B1-") or cid.startswith("SH-") and cid != "SH-ENC-001" for cid in bai2_ids)
    assert len(indexes["bai1"].chunks) >= 18
