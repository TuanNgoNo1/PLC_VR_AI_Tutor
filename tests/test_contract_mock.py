"""Hồi quy Contract v1 ở Mock: endpoint, mã lỗi và WAV. Chạy: python -m pytest -q"""
import io
import os
import wave
from pathlib import Path

os.environ.setdefault("AI_MODE", "mock")

from fastapi.testclient import TestClient  # noqa: E402

from server.main import app  # noqa: E402

ROOT = Path(__file__).resolve().parents[1]
client = TestClient(app)


def chat(question, lesson="bai1"):
    return client.post("/api/v1/chat", json={"lesson_id": lesson, "session_id": "t", "question": question})


def wav(channels=1, seconds=1, rate=16000):
    buffer = io.BytesIO()
    with wave.open(buffer, "wb") as out:
        out.setnchannels(channels)
        out.setsampwidth(2)
        out.setframerate(rate)
        out.writeframes(b"\0\0" * channels * rate * seconds)
    return buffer.getvalue()


def test_health_routes():
    for path in ("/health", "/tutor-api/health"):
        assert client.get(path).json() == {"status": "ok", "mode": "mock", "retrieval_mode": "bm25"}


def test_mock_cases():
    assert chat("Encoder là gì?").status_code == 200
    assert chat("mock:no_sources").json()["sources"] == []
    assert chat("mock:503").status_code == 503
    assert chat("mock:504").status_code == 504
    assert chat("").status_code == 422
    assert client.post("/api/v1/chat", json={"lesson_id": "bai3", "session_id": "t", "question": "x"}).status_code == 422


def test_transcribe_accepts_mono_rejects_stereo_and_long():
    ok = client.post("/api/v1/transcribe", files={"audio": ("a.wav", (ROOT / "docs" / "mock-sample.wav").read_bytes(), "audio/wav")})
    assert ok.status_code == 200 and ok.json()["text"]
    assert client.post("/api/v1/transcribe", files={"audio": ("a.wav", wav(channels=2), "audio/wav")}).status_code == 400
    assert client.post("/api/v1/transcribe", files={"audio": ("a.wav", wav(seconds=31, rate=8000), "audio/wav")}).status_code == 413
    assert client.post("/api/v1/transcribe", files={"audio": ("a.txt", b"not wav", "text/plain")}).status_code == 400


def test_web_alias_accepts_bai1_and_requires_header():
    body = {"lesson_id": "bai1", "session_id": "t", "question": "x"}
    assert client.post("/tutor-api/v1/chat", json=body, headers={"X-Tutor-Request": "1"}).status_code == 200
    body["lesson_id"] = "bai2"
    assert client.post("/tutor-api/v1/chat", json=body).status_code == 403
