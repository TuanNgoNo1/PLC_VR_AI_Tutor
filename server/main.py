import json
import os
import wave
from collections import defaultdict, deque
from pathlib import Path
from typing import Annotated

from dotenv import load_dotenv
from fastapi import Body, FastAPI, File, HTTPException, Request, UploadFile
from fastapi.exceptions import RequestValidationError
from fastapi.middleware.cors import CORSMiddleware
from fastapi.responses import JSONResponse

from .schemas import (
    ChatRequest,
    ChatResponse,
    ErrorResponse,
    HealthResponse,
    LessonId,
    SceneAction,
    TranscribeResponse,
)

ROOT = Path(__file__).resolve().parents[1]
load_dotenv(ROOT / ".env")

RETRIEVAL_MODE = os.getenv("RETRIEVAL_MODE", "bm25")
if RETRIEVAL_MODE not in ("bm25", "vector", "hybrid"):
    raise RuntimeError("RETRIEVAL_MODE phải là bm25, vector hoặc hybrid.")

CORS_ORIGINS = [
    origin.strip()
    for origin in os.getenv("CORS_ORIGINS", "").split(",")
    if origin.strip()
]
if "*" in CORS_ORIGINS:
    raise RuntimeError("CORS_ORIGINS phải liệt kê từng origin cụ thể.")

registry = json.loads((ROOT / "contract" / "scene_objects.json").read_text(encoding="utf-8"))
SCENE_OBJECT_IDS = frozenset(item["id"] for item in registry["objects"])

MAX_AUDIO_BYTES = 5_000_000
MULTIPART_OVERHEAD_BYTES = 64 * 1024
MAX_AUDIO_SECONDS = 30
HISTORY_TURNS = 5
MOCK_TRANSCRIPT = "Encoder có chức năng gì?"

app = FastAPI(
    title="PLC AI Tutor — P1 Mock",
    version="1.0.0",
    description="API v1 cho Bài 1 và Bài 2. Mọi câu trả lời và transcript đều là mẫu Mock.",
)
app.add_middleware(
    CORSMiddleware,
    allow_origins=CORS_ORIGINS,
    allow_methods=["GET", "POST"],
    allow_headers=["Content-Type"],
    expose_headers=["Retry-After"],
)
app.state.history = defaultdict[tuple[LessonId, str], deque[tuple[str, str]]](
    lambda: deque(maxlen=HISTORY_TURNS)
)


@app.exception_handler(RequestValidationError)
async def invalid_request(_request: Request, _exc: RequestValidationError) -> JSONResponse:
    # The default validation response echoes inputs, including rejected file or chat data.
    return JSONResponse(status_code=422, content={"detail": "Dữ liệu gửi lên không hợp lệ."})


@app.get("/health")
async def health() -> HealthResponse:
    return HealthResponse(status="ok", mode="mock", retrieval_mode=RETRIEVAL_MODE)


@app.post(
    "/api/v1/chat",
    responses={
        400: {"model": ErrorResponse},
        422: {"model": ErrorResponse},
        503: {"model": ErrorResponse},
        504: {"model": ErrorResponse},
    },
)
async def chat(
    request: ChatRequest = Body(
        openapi_examples={
            "normal": {
                "summary": "Chat mẫu Bài 2",
                "value": {
                    "lesson_id": "bai2",
                    "session_id": "swagger-demo",
                    "question": "Ladder là gì?",
                },
            },
            "highlight": {
                "summary": "Highlight mẫu Bài 1",
                "value": {
                    "lesson_id": "bai1",
                    "session_id": "swagger-demo",
                    "question": "mock:highlight",
                    "context": {"object_id": "encoder"},
                },
            },
        },
    ),
) -> ChatResponse:
    answer = "Đây là câu trả lời mẫu của PLC AI Tutor để kiểm tra kết nối."
    actions: list[SceneAction] = []

    match request.question:
        case "mock:503":
            raise HTTPException(
                status_code=503,
                detail="Mock: dịch vụ tạm thời không sẵn sàng.",
                headers={"Retry-After": "1"},
            )
        case "mock:504":
            raise HTTPException(status_code=504, detail="Mock: dịch vụ xử lý quá thời gian.")
        case "mock:no_sources":
            answer = "Mock: chưa có nguồn để trả lời câu hỏi này."
        case "mock:highlight":
            object_id = request.context.object_id if request.context else None
            if (
                request.lesson_id == "bai1"
                and object_id is not None
                and object_id in SCENE_OBJECT_IDS
            ):
                answer = "Mock: đã tạo yêu cầu làm nổi đối tượng đang chọn."
                actions = [SceneAction(type="highlight", target_ids=[object_id])]

    app.state.history[(request.lesson_id, request.session_id)].append((request.question, answer))
    return ChatResponse(answer=answer, actions=actions, mode="mock")


@app.post(
    "/api/v1/transcribe",
    max_body_size=MAX_AUDIO_BYTES + MULTIPART_OVERHEAD_BYTES,
    form_limits={"max_files": 1, "max_fields": 0},
    responses={
        400: {"model": ErrorResponse},
        413: {"model": ErrorResponse},
        422: {"model": ErrorResponse},
    },
)
def transcribe(
    audio: Annotated[UploadFile, File(description="WAV PCM mono, tối đa 30 giây và 5 MB.")],
) -> TranscribeResponse:
    if audio.size is not None and audio.size > MAX_AUDIO_BYTES:
        raise HTTPException(status_code=413, detail="File audio vượt giới hạn 5 MB.")

    invalid_wav = "Audio phải là WAV PCM mono hợp lệ và có dữ liệu."
    try:
        with wave.open(audio.file, "rb") as wav:
            # Python 3.15 also reads float WAV. Extensible WAV is already checked
            # by wave.open() to have the PCM subtype.
            if hasattr(wav, "getformat") and wav.getformat() == wave.WAVE_FORMAT_IEEE_FLOAT:
                raise HTTPException(status_code=400, detail=invalid_wav)
            sample_rate = wav.getframerate()
            frames = wav.getnframes()
            if wav.getnchannels() != 1 or sample_rate <= 0 or frames <= 0:
                raise HTTPException(status_code=400, detail=invalid_wav)
            if frames > MAX_AUDIO_SECONDS * sample_rate:
                raise HTTPException(status_code=413, detail="Audio vượt giới hạn 30 giây.")
            pcm_bytes = frames * wav.getsampwidth()
            if audio.size is not None and pcm_bytes > audio.size:
                raise HTTPException(status_code=400, detail=invalid_wav)
            if len(wav.readframes(frames)) != pcm_bytes:
                raise HTTPException(status_code=400, detail=invalid_wav)
    except (EOFError, wave.Error):
        raise HTTPException(status_code=400, detail=invalid_wav) from None

    return TranscribeResponse(text=MOCK_TRANSCRIPT)
