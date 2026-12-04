import math
import re
import unicodedata
from collections import Counter
from dataclasses import dataclass
from pathlib import Path

from .schemas import ChatRequest, LessonId

HEADING = re.compile(r"^## ([\w-]+)\s+—\s+(.+?)\s*$", re.MULTILINE)
STOP_WORDS = frozenset("a an la gi co cua cho den va trong o voi hay nao nay the nao mot nhung cac dung".split())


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

    def search(self, request: ChatRequest, extra_context: str = "") -> list[Chunk]:
        question_terms = set(tokens(request.question))
        context_terms = set()
        if context := request.context:
            context_text = " ".join(filter(None, [
                context.step_id, context.module_id, context.object_id, context.selected_text, extra_context
            ]))
            context_terms = set(tokens(context_text)) - question_terms
        elif extra_context:
            context_terms = set(tokens(extra_context)) - question_terms
        weights = {term: 0.35 for term in sorted(context_terms)}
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
