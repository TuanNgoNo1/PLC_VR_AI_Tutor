"""Quy tắc riêng Bài 1, chuyển từ backend của Lương (nhánh luong-04-12).

- Từ chối yêu cầu xin đáp án khi đang thi, bỏ qua bước, hoặc điều khiển thiết bị/sửa điểm.
- Trả lời trạng thái phiên từ practice_state (không gọi Gemini).
- Hỏi thiết bị "này" mà chưa chọn thiết bị thì nhắc chọn.
- Liệt kê 15 cặp dây dạng bảng từ mục B1-WIRE-15.
"""
import re

from .practice_state import answer_live
from .retrieval import Chunk
from .schemas import ChatRequest, ChatResponse, Source
from .text_norm import normalize

EXAM = re.compile(r"(dang thi|trong ca thi).*(dap an|cap day|noi chan)|\b(bo qua|vuot)\s+(buoc|bai)")
CONTROL = re.compile(r"^(?:(?:hay|giup toi|vui long)\s+)?(?:bat|tat|ghi|nap|dieu khien|sua)\s+(?:motor|dong co|plc|ladder|diem)\b")
THIS_DEVICE = re.compile(r"\b(cai nay|thiet bi nay|bo phan nay|no la gi)\b")


def before_retrieval(request: ChatRequest) -> ChatResponse | None:
    question = normalize(request.question)
    if EXAM.search(question):
        return ChatResponse(answer="Mình chỉ có thể giải thích kiến thức và gợi ý cách kiểm tra trong bài.", mode="real")
    if CONTROL.search(question):
        return ChatResponse(answer="Mình có thể giải thích chức năng và hướng dẫn kiểm tra trong bài.", mode="real")
    live = answer_live(request)
    if live is not None:
        return live
    object_id = request.context.object_id if request.context else None
    if THIS_DEVICE.search(question) and not object_id:
        return ChatResponse(answer="Bạn chỉ vào thiết bị cần hỏi rồi thử lại nhé.", mode="real")
    return None


def wiring_table(request: ChatRequest, chunks: list[Chunk]) -> ChatResponse | None:
    question = normalize(request.question)
    asks_for_list = re.search(r"\b(ten|liet ke|danh sach|gom|nhung|day nao|ke|bang|so do|x may|y may)\b", question)
    asks_about_wires = re.search(r"\b(cap day|15 day|15 cap|dau day|noi day)\b", question)
    if not asks_for_list or not asks_about_wires:
        return None
    if re.search(r"(?:buoc|step)\s*[1-4]\b", question) and not re.search(r"\b15\b", question):
        return None
    mapping = next((chunk for chunk in chunks if chunk.id == "B1-WIRE-15"), None)
    if mapping is None:
        return None
    groups, count = [], 0
    for label, text in re.findall(r"(?m)^- (Bước [1-3][^:\n]*): ([^\n]+)$", mapping.text):
        pairs = re.findall(r"([\w+]+) ↔ ([\w+]+)", text)
        if pairs:
            count += len(pairs)
            rows = "\n".join(f"| `{first}` | `{second}` |" for first, second in pairs)
            groups.append(f"### {label}\n| Đầu A | Đầu B |\n| --- | --- |\n{rows}")
    if len(groups) != 3 or count != 15:
        return None
    return ChatResponse(
        answer="**15 cặp dây** trong mô phỏng Bài 1\n\n" + "\n\n".join(groups),
        sources=[Source(id=mapping.id, title=mapping.title, reference=mapping.reference)],
        mode="real",
    )
