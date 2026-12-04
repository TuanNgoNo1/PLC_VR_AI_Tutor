import re
import unicodedata


def normalize(text: str) -> str:
    """Bỏ dấu tiếng Việt, chữ thường, gộp 'pin 9' -> 'pin9' (từ backend Bài 1 của Lương)."""
    text = unicodedata.normalize("NFD", text.casefold().replace("đ", "d"))
    text = "".join(char for char in text if unicodedata.category(char) != "Mn")
    return re.sub(r"\b(pin|x|y)\s+(\d+)\b", r"\1\2", text)
