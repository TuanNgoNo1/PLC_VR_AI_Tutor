import math
import re
import unicodedata
from collections import Counter
from dataclasses import dataclass
from pathlib import Path

from .schemas import ChatRequest, LessonId

HEADING = re.compile(r"^## ([\w-]+)\s+—\s+(.+?)\s*$", re.MULTILINE)
STOP_WORDS = frozenset("a an la gi co cua cho den va trong o voi hay nao nay the nao mot nhung cac dung con thi sao vay nhi a oi em".split())
# Câu hỏi nối tiếp: ngắn hoặc mở đầu bằng từ nối, cần mượn từ khóa của câu trước để truy xuất.
FOLLOW_UP = re.compile(
    r"^\s*(thế|the|vậy|vay|còn|con|nó|no|cái đó|cai do|tại sao|tai sao|sao|vì sao|vi sao|thì sao|thi sao|"
    r"ý là|y la|nghĩa là|nghia la|giải thích thêm|giai thich them|ví dụ|vi du|tiếp|tiep|chi tiết|chi tiet)\b",
    re.IGNORECASE,
)
# Yêu cầu trình bày lại câu trả lời trước ("gạch đầu dòng", "dễ hiểu hơn"…): không mang nội dung mới,
# phải truy xuất theo câu hỏi có nội dung gần nhất.
META = re.compile(
    r"(trình bày|trinh bay|viết lại|viet lai|gạch đầu dòng|gach dau dong|dễ hiểu|de hieu|dễ theo dõi|de theo doi|"
    r"ngắn gọn|ngan gon|ngắn hơn|ngan hon|chi tiết hơn|chi tiet hon|tóm tắt|tom tat|giải thích lại|giai thich lai|"
    r"rõ hơn|ro hon|dạng bảng|dang bang|liệt kê|liet ke|nói lại|noi lai|đơn giản hơn|don gian hon)",
    re.IGNORECASE,
)
PRACTICE_KEYS = ("module_title", "exercise_id", "gx_step", "gx_where")
SPECIFIC = re.compile(r"^(?:[dmxyck]\d+|k\d+|h[0-9a-f]+|ddiv|div|dmov|mov|mul|dmul|dplsy|plsy|set|rst|out|com\d)$")


DEICTIC = re.compile(r"(thiết bị|cái|bộ phận|linh kiện|nó)\s*(này|đó|kia)|^\s*(nó|cái này)\b")


# Từ đệm trong câu xin trình bày lại; câu còn nhiều từ khác ngoài các từ này là câu hỏi có nội dung riêng
# (ví dụ câu "Hỏi AI" của bài tập kèm "giải thích ngắn gọn") và không được coi là yêu cầu trình bày lại.
META_FILLER = frozenset(
    "hon lai di giup minh ban viet cau tra loi tren vua roi duoc khong ko nua theo kieu dang cach ra nhe nha "
    "y o phan doan noi dung tat ca toan bo hay hoac".split()
)
# Câu nối tiếp trỏ vào lệnh hoặc ô nhớ vừa nói ("nó", "lệnh đó", "ô này").
POINTER = re.compile(r"(^|\s)(nó|no)(\s|$|\?)|(lệnh|lenh|ô nhớ|o nho|thanh ghi|bit|địa chỉ|dia chi)\s*(này|nay|đó|do|kia|trên|tren)")


def is_meta(question: str) -> bool:
    if not META.search(question) or any(SPECIFIC.match(term) for term in tokens(question)):
        return False
    rest = tokens(META.sub(" ", question.casefold()))
    return sum(term not in META_FILLER for term in rest) <= 2


def is_follow_up(question: str) -> bool:
    return bool(FOLLOW_UP.match(question)) or len(tokens(question)) <= 4


def tokens(text: str) -> list[str]:
    normalized = unicodedata.normalize("NFD", text.casefold().replace("đ", "d"))
    folded = "".join(char for char in normalized if not unicodedata.combining(char))
    return [token for token in re.findall(r"[^\W_]+", folded) if token not in STOP_WORDS]


@dataclass(frozen=True)
class Chunk:
    id: str
    title: str
    reference: str
    keywords: str
    text: str


def read_kb(root: Path) -> dict[str, list[Chunk]]:
    chunks = {scope: [] for scope in ("shared", "bai1", "bai2")}
    ids = set()
    for scope, entries in chunks.items():
        for path in sorted((root / scope).rglob("*.md")):
            markdown = path.read_text(encoding="utf-8-sig")
            headings = list(HEADING.finditer(markdown))
            for i, heading in enumerate(headings):
                end = headings[i + 1].start() if i + 1 < len(headings) else len(markdown)
                metadata, separator, body = markdown[heading.end():end].partition("Nội dung:")
                fields = {}
                for line in metadata.splitlines():
                    key, sep, value = line.partition(":")
                    if sep:
                        fields[key.strip()] = value.strip()
                chunk_id, title = heading.groups()
                if chunk_id in ids:
                    raise ValueError(f"KB chứa ID trùng: {chunk_id}")
                ids.add(chunk_id)
                if fields.get("Trạng thái") != "verified":
                    continue
                text = body.split("\nLiên quan:", 1)[0].strip()
                if not separator or not fields.get("Nguồn") or not text:
                    raise ValueError(f"KB thiếu nguồn hoặc nội dung: {chunk_id}")
                entries.append(Chunk(chunk_id, title, fields["Nguồn"], fields.get("Từ khóa", ""), text))
    return chunks


class BM25:
    def __init__(self, chunks: list[Chunk]):
        self.chunks = chunks
        corpus = [tokens(f"{chunk.title} {chunk.keywords} {chunk.text}") for chunk in chunks]
        self.frequencies = [Counter(document) for document in corpus]
        lengths = [len(document) for document in corpus]
        average = (sum(lengths) / len(chunks)) if chunks else 0
        self.norm = [1.2 * (0.25 + 0.75 * length / (average or 1)) for length in lengths]
        document_frequency = Counter(term for freq in self.frequencies for term in freq)
        self.idf = {
            term: math.log1p((len(chunks) - count + 0.5) / (count + 0.5))
            for term, count in document_frequency.items()
        }

    def search(
        self, request: ChatRequest, extra_context: str = "", previous_questions: list[str] | None = None
    ) -> list[Chunk]:
        question_terms = set(tokens(request.question))
        context_terms = set()
        if context := request.context:
            state = context.practice_state or {}
            context_text = " ".join(filter(None, [
                context.step_id, context.module_id, context.object_id, context.selected_text, extra_context,
                *(str(state[key]) for key in PRACTICE_KEYS if isinstance(state.get(key), (str, int))),
            ]))
            context_terms = set(tokens(context_text)) - question_terms
        elif extra_context:
            context_terms = set(tokens(extra_context)) - question_terms
        weights = {term: 0.35 for term in sorted(context_terms)}
        # Câu hỏi chỉ trỏ vào thiết bị đang chọn ("thiết bị này", "cái này") thì nhãn thiết bị là chủ đề chính.
        if extra_context and DEICTIC.search(request.question.casefold()):
            for term in set(tokens(extra_context)) - question_terms:
                weights[term] = 3.0
        # Conversational retrieval: câu nối tiếp mượn từ khóa của 1–2 câu hỏi trước (câu gần hơn nặng hơn).
        # Câu nối tiếp đã nêu địa chỉ hoặc tên lệnh riêng ("còn DDIV thì sao?") thì tự đủ để truy xuất;
        # lịch sử vẫn được gửi cho Gemini để hiểu ý.
        own = any(SPECIFIC.match(term) for term in question_terms)
        anchors = [q for q in (previous_questions or []) if not is_meta(q)][-2:]
        if anchors and is_meta(request.question):
            # Trình bày lại: truy xuất như hỏi lại câu có nội dung gần nhất.
            question_terms = set(tokens(anchors[-1]))
        elif anchors and not own and is_follow_up(request.question):
            for weight, previous in zip((0.6, 0.3), reversed(anchors)):
                for term in tokens(previous):
                    if term not in question_terms:
                        weights[term] = max(weights.get(term, 0), weight)
            # "nó có mấy toán hạng?" sau câu về DPLSY: tên lệnh/ô nhớ của câu trước là chủ đề chính.
            if POINTER.search(request.question.casefold()):
                for term in tokens(anchors[-1]):
                    if SPECIFIC.match(term):
                        weights[term] = 3.0
        weights.update({term: 1 for term in sorted(question_terms)})

        scores = []
        for chunk, freq, norm in zip(self.chunks, self.frequencies, self.norm):
            score = sum(
                weight * self.idf[term] * freq[term] * 2.2 / (freq[term] + norm)
                for term, weight in weights.items()
                if term in freq
            )
            if score > 0:
                scores.append((score, chunk))
        scores.sort(key=lambda item: (-item[0], item[1].id))
        return [chunk for _, chunk in scores[:5]]


def build_indexes(root: Path) -> dict[LessonId, BM25]:
    kb = read_kb(root)
    return {"bai1": BM25(kb["shared"] + kb["bai1"]), "bai2": BM25(kb["shared"] + kb["bai2"])}
