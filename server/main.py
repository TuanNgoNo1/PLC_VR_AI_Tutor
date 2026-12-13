import json
import logging
import mimetypes
import os
import wave
from collections import defaultdict, deque
from pathlib import Path
from time import perf_counter
from typing import Annotated
from uuid import uuid4

from dotenv import load_dotenv
from fastapi import APIRouter, Body, FastAPI, File, HTTPException, Request, UploadFile
from fastapi.exceptions import RequestValidationError
from fastapi.middleware.cors import CORSMiddleware
from fastapi.responses import FileResponse, JSONResponse
from fastapi.staticfiles import StaticFiles
from starlette.concurrency import run_in_threadpool

from .gemini import Gemini

# Windows lấy MIME từ registry, có máy trả .js là text/plain khiến trình duyệt chặn module script (trang trắng).
for _ext, _type in ((".js", "text/javascript"), (".mjs", "text/javascript"), (".css", "text/css"), (".svg", "image/svg+xml")):
    mimetypes.add_type(_type, _ext)
from .bai1_rules import before_retrieval, wiring_table
from .real_tutor import answer_chat
from .retrieval import build_indexes
from .tutor_access import check_tutor_request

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

MODE = os.getenv("AI_MODE", "mock")
if MODE not in ("mock", "real"):
    raise RuntimeError("AI_MODE phải là mock hoặc real.")

RETRIEVAL_MODE = os.getenv("RETRIEVAL_MODE", "bm25")
if RETRIEVAL_MODE not in ("bm25", "vector", "hybrid"):
    raise RuntimeError("RETRIEVAL_MODE phải là bm25, vector hoặc hybrid.")
if MODE == "real" and RETRIEVAL_MODE != "bm25":
    raise RuntimeError("P2 Real hiện hỗ trợ RETRIEVAL_MODE=bm25.")

gemini = None
indexes = build_indexes(ROOT / "kb") if MODE == "real" else {}
if MODE == "real" and (key := os.getenv("GEMINI_API_KEY", "").strip()):
    gemini = Gemini(
        key,
        os.getenv("GEMINI_CHAT_MODEL", "gemini-3.8-flash"),
        os.getenv("GEMINI_AUDIO_MODEL", "gemini-3.8-flash"),
    )
logger = logging.getLogger("uvicorn.error")

CORS_ORIGINS = [
    origin.strip()
    for origin in os.getenv("CORS_ORIGINS", "").split(",")
    if origin.strip()
]
if "*" in CORS_ORIGINS:
    raise RuntimeError("CORS_ORIGINS phải liệt kê từng origin cụ thể.")

registry = json.loads((ROOT / "contract" / "scene_objects.json").read_text(encoding="utf-8"))
SCENE_OBJECT_IDS = frozenset(item["id"] for item in registry["objects"])
SCENE_OBJECT_LABELS = {item["id"]: item.get("label", "") for item in registry["objects"]}
REAL_SCENE_OBJECT_IDS = frozenset() if registry.get("mock_only") else SCENE_OBJECT_IDS

MAX_AUDIO_BYTES = 5_000_000
MULTIPART_OVERHEAD_BYTES = 64 * 1024
MAX_AUDIO_SECONDS = 30
HISTORY_TURNS = 5
MOCK_TRANSCRIPT = "Encoder có chức năng gì?"

app = FastAPI(
    title="PLC AI Tutor",
    version="1.0.0",
    description="API v1 cho Bài 1 và Bài 2. Kiểm tra /health để biết chế độ hiện tại.",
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


app.mount("/tutor/assets", StaticFiles(directory=ROOT / "web" / "assets"), name="tutor-assets")
tutor_api = APIRouter(prefix="/tutor-api", include_in_schema=False)


@app.get("/tutor", include_in_schema=False)
@app.get("/tutor/", include_in_schema=False)
async def web_tutor() -> FileResponse:
    return FileResponse(ROOT / "web" / "index.html")


@app.get("/health", responses={503: {"model": ErrorResponse}})
async def health() -> HealthResponse:
    if MODE == "real":
        require_gemini()
    return HealthResponse(status="ok", mode=MODE, retrieval_mode=RETRIEVAL_MODE)


def require_gemini() -> Gemini:
    if gemini is None:
        raise HTTPException(503, "Backend Real chưa được cấu hình Gemini API key.")
    return gemini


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
                    "context": {"object_id": "rotor_encoder"},
                },
            },
        },
    ),
) -> ChatResponse:
    session = (request.lesson_id, request.session_id)
    if MODE == "real":
        client = require_gemini()
        if request.lesson_id == "bai1" and (early := before_retrieval(request)) is not None:
            return early
        request_id, start = uuid4().hex, perf_counter()
        # Scene IDs such as "PC3" carry no meaning for BM25; add the device label as context.
        label = ""
        if request.lesson_id == "bai1" and request.context and request.context.object_id:
            label = SCENE_OBJECT_LABELS.get(request.context.object_id, "")
        previous = [question for question, _ in app.state.history.get(session, [])]
        chunks = indexes[request.lesson_id].search(request, label, previous)
        if request.lesson_id == "bai1" and (table := wiring_table(request, chunks)) is not None:
            return table
        try:
            result = await run_in_threadpool(
                answer_chat, client, request, list(app.state.history.get(session, [])),
                chunks, REAL_SCENE_OBJECT_IDS, label,
            )
        finally:
            logger.info(
                "request_id=%s lesson=%s mode=real retrieval=bm25 chunks=%s latency_ms=%.0f",
                request_id, request.lesson_id, ",".join(chunk.id for chunk in chunks),
                (perf_counter() - start) * 1000,
            )
        app.state.history[session].append((request.question, result.answer))
        return result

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

    app.state.history[session].append((request.question, answer))
    return ChatResponse(answer=answer, actions=actions, mode="mock")


@app.post(
    "/api/v1/transcribe",
    max_body_size=MAX_AUDIO_BYTES + MULTIPART_OVERHEAD_BYTES,
    form_limits={"max_files": 1, "max_fields": 0},
    responses={
        400: {"model": ErrorResponse},
        413: {"model": ErrorResponse},
        422: {"model": ErrorResponse},
        503: {"model": ErrorResponse},
        504: {"model": ErrorResponse},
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

    if MODE == "mock":
        return TranscribeResponse(text=MOCK_TRANSCRIPT)

    client = require_gemini()
    audio.file.seek(0)
    request_id, start = uuid4().hex, perf_counter()
    try:
        return TranscribeResponse(text=client.transcribe(audio.file.read()))
    finally:
        logger.info(
            "request_id=%s mode=real endpoint=transcribe latency_ms=%.0f",
            request_id, (perf_counter() - start) * 1000,
        )


@tutor_api.get("/health")
async def tutor_health() -> HealthResponse:
    return await health()


@tutor_api.get("/v1/lab-access")
async def lab_access() -> JSONResponse:
    # Phòng thực hành luôn mở trên máy chủ lab; chỉ khóa khi đặt LAB_OPEN=0.
    # Bản công khai (server/preview.py) vẫn luôn khóa.
    return JSONResponse(
        {"authorized": os.getenv("LAB_OPEN", "1").strip() != "0"},
        headers={"Cache-Control": "no-store"},
    )


@tutor_api.post("/v1/chat", max_body_size=16_384)
async def tutor_chat(request: Request, payload: ChatRequest) -> ChatResponse:
    if payload.lesson_id not in ("bai1", "bai2"):
        raise HTTPException(403, "Bài học này không được Tutor hỗ trợ.")
    check_tutor_request(request)
    return await chat(payload)


@tutor_api.post(
    "/v1/transcribe",
    max_body_size=MAX_AUDIO_BYTES + MULTIPART_OVERHEAD_BYTES,
    form_limits={"max_files": 1, "max_fields": 0},
)
def tutor_transcribe(
    request: Request, audio: Annotated[UploadFile, File()],
) -> TranscribeResponse:
    check_tutor_request(request)
    return transcribe(audio)


app.include_router(tutor_api)
