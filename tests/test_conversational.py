from pathlib import Path

from server.real_tutor import BAI2_TUTOR
from server.retrieval import build_indexes, is_follow_up
from server.schemas import ChatRequest

ROOT = Path(__file__).resolve().parents[1]
INDEX = build_indexes(ROOT / "kb")["bai2"]


def ids(question, previous=None, **context):
    request = ChatRequest(lesson_id="bai2", session_id="t", question=question, context=context or None)
    return [chunk.id for chunk in INDEX.search(request, "", previous)]


def test_follow_up_detection():
    assert is_follow_up("thế còn D114?") and is_follow_up("nó có mấy toán hạng?") and is_follow_up("bấm ở đâu?")
    assert not is_follow_up("Lệnh DPLSY trong MAIN có những toán hạng nào và dùng để làm gì?")


def test_follow_up_borrows_previous_question():
    assert ids("bấm ở đâu để mở?", ["Modify Value dùng để làm gì?"])[0] == "B2-GX-006"
    assert ids("nếu báo lỗi thì sao?", ["Connection Test làm thế nào?"])[0] == "B2-GX-004"


def test_specific_follow_up_keeps_own_terms():
    assert ids("còn DDIV thì sao?", ["Lệnh MUL dùng để làm gì?"])[0] == "B2-INS-002"


def test_gx_step_context_steers_retrieval():
    state = {"gx_step": "9/12: Connection Test", "gx_where": "Transfer Setup Connection1"}
    assert "B2-GX-004" in ids("Em bị kẹt ở bước này", practice_state=state)[:2]


def test_tutor_prompt_has_pedagogy_and_safety():
    for phrase in ("CHƯA đưa đáp án", "KHUÔN GIẢI THÍCH LỆNH", "gx_step", "Force"):
        assert phrase in BAI2_TUTOR


def test_reformat_request_reuses_last_real_question():
    first = "D146 M2 M8029 DDIV K5000 M1 M18 M20 M2"
    expected = ids(first)
    assert ids("trình bày dễ theo dõi hơn", [first]) == expected
    assert ids("trình bày theo gạch đầu dòng ấy", [first, "trình bày dễ theo dõi hơn"]) == expected


def test_prompt_forbids_guessing_unknown_addresses():
    assert "không có trong MAIN" in BAI2_TUTOR and "TRÌNH BÀY LẠI" in BAI2_TUTOR
def test_no_evidence_names_missing_addresses():
    from server.real_tutor import bai2_no_evidence
    chunks = INDEX.search(ChatRequest(lesson_id="bai2", session_id="t", question="M18 và M20 dùng để làm gì trong MAIN?"))
    msg = bai2_no_evidence("M18 và M20 dùng để làm gì trong MAIN?", chunks)
    assert "M18, M20" in msg and "không đoán" in msg
    assert "ngoài phạm vi" in bai2_no_evidence("Viết chương trình đèn giao thông", [])


def test_reformat_targets_last_real_answer():
    from server.real_tutor import reformat_target
    history = [("Test 2 thao tác thế nào?", "Test 2: ..."), ("D146 M2 M8029 M18", "- D146: tốc độ"),
               ("trình bày dễ theo dõi hơn", "- D146 ...")]
    request = ChatRequest(lesson_id="bai2", session_id="t", question='"trình bày theo gạch đầu dòng ấy"')
    assert reformat_target(request, history) == "- D146: tốc độ"
    assert reformat_target(ChatRequest(lesson_id="bai2", session_id="t", question="D114 là gì?"), history) is None


def test_js_served_as_javascript():
    from fastapi.testclient import TestClient
    from server.main import app
    response = TestClient(app).get("/tutor/assets/tutor.js")
    assert response.headers["content-type"].startswith("text/javascript")


def test_exercise_question_with_short_wording_is_not_reformat():
    from server.retrieval import is_meta
    q = ('Câu hỏi: "10 vòng/phút, mỗi vòng 5000 xung. Mỗi giây cần khoảng bao nhiêu xung?". '
         'Em đã chọn "50.000". Vì sao chưa đúng? Giải thích ngắn gọn, đừng nói luôn đáp án.')
    assert not is_meta(q)
    assert is_meta("Viết lại dạng gạch đầu dòng")
    assert is_meta("giải thích lại cho mình dễ hiểu hơn được không")


def test_pronoun_follow_up_keeps_previous_instruction():
    from pathlib import Path
    from server.retrieval import build_indexes
    from server.schemas import ChatRequest
    index = build_indexes(Path("kb"))["bai2"]
    request = ChatRequest(lesson_id="bai2", session_id="t", question="nó có mấy toán hạng?")
    assert index.search(request, "", ["DPLSY là gì?"])[0].id == "B2-INS-004"


def test_prompt_bans_invented_acronyms_and_label_lines():
    from server.real_tutor import BAI2_TUTOR, clean_answer
    assert "không tự giải nghĩa" in BAI2_TUTOR and "feedback" in BAI2_TUTOR
    assert clean_answer("- Gạch đầu dòng:\n- Ý một\n- Ý hai") == "- Ý một\n- Ý hai"
