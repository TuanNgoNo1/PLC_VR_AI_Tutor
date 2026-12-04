"""Đánh giá truy xuất BM25 offline (không gọi Gemini) và ghi docs/EVAL.md.

Chạy từ thư mục repo: python tools/eval_retrieval.py
Câu hỏi lấy từ docs/eval_questions.jsonl: {"lesson_id", "question", "expected", "object_id"?, "module_id"?}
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

rows, summary = [], {}
for line in (ROOT / "docs" / "eval_questions.jsonl").read_text(encoding="utf-8").splitlines():
    if not line.strip():
        continue
    case = json.loads(line)
    lesson = case["lesson_id"]
    context = {key: case[key] for key in ("object_id", "module_id", "step_id") if case.get(key)}
    request = ChatRequest(lesson_id=lesson, session_id="eval", question=case["question"], context=context or None)
    extra = labels.get(case.get("object_id", ""), "") if lesson == "bai1" else ""
    got = [chunk.id for chunk in indexes[lesson].search(request, extra)]
    other = "bai2" if lesson == "bai1" else "bai1"
    leak = [cid for cid in got if owner.get(cid) == other]
    top1 = bool(got) and got[0] == case["expected"]
    top5 = case["expected"] in got
    stat = summary.setdefault(lesson, [0, 0, 0, 0])
    stat[0] += 1; stat[1] += top1; stat[2] += top5; stat[3] += bool(leak)
    rows.append((lesson, case["question"], case["expected"], ", ".join(got) or "—",
                 "✓" if top1 else "", "✓" if top5 else "✗", ", ".join(leak)))

out = ["# Đánh giá truy xuất BM25", "",
       "Sinh tự động bởi `tools/eval_retrieval.py`, không gọi Gemini. Đo việc tìm đúng mục KB, chưa đo chất lượng câu trả lời.", "",
       "| Bài | Số câu | Top-1 | Top-5 | Lẫn nguồn bài kia |", "| --- | --- | --- | --- | --- |"]
for lesson, (n, t1, t5, leak) in sorted(summary.items()):
    out.append(f"| {lesson} | {n} | {t1}/{n} ({t1 / n:.0%}) | {t5}/{n} ({t5 / n:.0%}) | {leak} |")
out += ["", "| Bài | Câu hỏi | Kỳ vọng | Top-5 trả về | Top-1 | Top-5 | Lẫn |", "| --- | --- | --- | --- | --- | --- | --- |"]
out += ["| " + " | ".join(row) + " |" for row in rows]
(ROOT / "docs" / "EVAL.md").write_text("\n".join(out) + "\n", encoding="utf-8")
print("\n".join(out[:4 + len(summary) + 2]))
