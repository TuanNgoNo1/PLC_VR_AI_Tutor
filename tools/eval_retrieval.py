"""Đánh giá truy xuất BM25 offline (không gọi Gemini) và ghi docs/EVAL.md.

Chạy từ thư mục repo: python tools/eval_retrieval.py
Câu hỏi lấy từ docs/eval_questions.jsonl: {"lesson_id", "question", "expected", "object_id"?, "module_id"?,
"practice_state"?, "previous"? (các câu hỏi trước trong hội thoại, để đo câu hỏi nối tiếp), "group"?}
"""
import json
import sys
from pathlib import Path

ROOT = Path(__file__).resolve().parents[1]
sys.path.insert(0, str(ROOT))

from server.retrieval import build_indexes, read_kb  # noqa: E402
from server.schemas import ChatRequest  # noqa: E402

registry = json.loads((ROOT / "contract" / "scene_objects.json").read_text(encoding="utf-8"))
labels = {item["id"]: item.get("label", "") for item in registry["objects"]}
kb = read_kb(ROOT / "kb")
owner = {chunk.id: scope for scope, chunks in kb.items() for chunk in chunks}
indexes = build_indexes(ROOT / "kb")

rows, summary, follow = [], {}, []
for line in (ROOT / "docs" / "eval_questions.jsonl").read_text(encoding="utf-8").splitlines():
    if not line.strip():
        continue
    case = json.loads(line)
    lesson = case["lesson_id"]
    context = {key: case[key] for key in ("object_id", "module_id", "step_id", "practice_state") if case.get(key)}
    request = ChatRequest(lesson_id=lesson, session_id="eval", question=case["question"], context=context or None)
    extra = labels.get(case.get("object_id", ""), "") if lesson == "bai1" else ""
    got = [chunk.id for chunk in indexes[lesson].search(request, extra, case.get("previous"))]
    if case.get("previous"):
        plain = [chunk.id for chunk in indexes[lesson].search(
            ChatRequest(lesson_id=lesson, session_id="eval", question=case["question"]), extra)]
        rank = lambda ids: ids.index(case["expected"]) + 1 if case["expected"] in ids else "—"  # noqa: E731
        follow.append((" → ".join(case["previous"] + [case["question"]]), case["expected"], str(rank(plain)), str(rank(got))))
    other = "bai2" if lesson == "bai1" else "bai1"
    leak = [cid for cid in got if owner.get(cid) == other]
    top1 = bool(got) and got[0] == case["expected"]
    top5 = case["expected"] in got
    stat = summary.setdefault(lesson, [0, 0, 0, 0])
    stat[0] += 1; stat[1] += top1; stat[2] += top5; stat[3] += bool(leak)
    question = (" → ".join(case.get("previous", [])) + " → " if case.get("previous") else "") + case["question"]
    rows.append((lesson, question, case["expected"], ", ".join(got) or "—",
                 "✓" if top1 else "", "✓" if top5 else "✗", ", ".join(leak)))

out = ["# Đánh giá truy xuất BM25", "",
       "Sinh tự động bởi `tools/eval_retrieval.py`, không gọi Gemini. Đo việc tìm đúng mục KB, chưa đo chất lượng câu trả lời.", "",
       "| Bài | Số câu | Top-1 | Top-5 | Lẫn nguồn bài kia |", "| --- | --- | --- | --- | --- |"]
for lesson, (n, t1, t5, leak) in sorted(summary.items()):
    out.append(f"| {lesson} | {n} | {t1}/{n} ({t1 / n:.0%}) | {t5}/{n} ({t5 / n:.0%}) | {leak} |")
out += ["", "| Bài | Câu hỏi | Kỳ vọng | Top-5 trả về | Top-1 | Top-5 | Lẫn |", "| --- | --- | --- | --- | --- | --- | --- |"]
out += ["| " + " | ".join(row) + " |" for row in rows]
if follow:
    top1 = lambda col: sum(row[col] == "1" for row in follow)  # noqa: E731
    out += ["", "## Câu hỏi nối tiếp: có và không dùng lịch sử hội thoại", "",
            f"Top-1 khi chỉ dùng câu hiện tại: {top1(2)}/{len(follow)}. Top-1 khi mượn từ khóa câu trước: {top1(3)}/{len(follow)}.", "",
            "| Hội thoại | Kỳ vọng | Hạng khi không có lịch sử | Hạng khi có lịch sử |", "| --- | --- | --- | --- |"]
    out += ["| " + " | ".join(row) + " |" for row in follow]
(ROOT / "docs" / "EVAL.md").write_text("\n".join(out) + "\n", encoding="utf-8")
print("\n".join(out[:4 + len(summary) + 2]))
