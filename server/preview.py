"""Route-limited Tutor origin for a separately authenticated preview ingress."""

from fastapi.responses import JSONResponse, PlainTextResponse, RedirectResponse

from .main import app as shared_app

_GET = {
    "/tutor", "/tutor/", "/tutor-api/health", "/tutor-api/v1/lab-access",
    "/tutor/assets/tutor.css", "/tutor/assets/tutor.js", "/tutor/assets/lessons.js",
    "/tutor/assets/layout.js", "/tutor/assets/lab.js", "/tutor/assets/voice.js",
    "/tutor/assets/pcm-worklet.js", "/tutor/assets/course.js", "/tutor/assets/course.css",
    "/tutor/assets/img/ptit.png", "/tutor/assets/img/favicon.png", "/tutor/assets/img/gx/menu.png", "/tutor/assets/img/gx/main.png", "/tutor/assets/img/gx/conndest.png", "/tutor/assets/img/gx/new.png", "/tutor/assets/img/gx/build.png", "/tutor/assets/img/gx/conn.png", "/tutor/assets/img/gx/conntest.png", "/tutor/assets/img/gx/write.png", "/tutor/assets/img/gx/monitor.png", "/tutor/assets/img/gx/modify.png",
}
_POST = {"/tutor-api/v1/chat", "/tutor-api/v1/transcribe"}


async def app(scope, receive, send):
    if scope["type"] == "lifespan":
        await shared_app(scope, receive, send)
        return
    if scope["type"] == "websocket":
        await send({"type": "websocket.close", "code": 1008})
        return
    method, path = scope["method"], scope["path"]
    if method in {"GET", "HEAD"} and path == "/tutor-api/v1/lab-access":
        await JSONResponse({"authorized": False}, headers={"Cache-Control": "no-store"})(scope, receive, send)
        return
    if (method in {"GET", "HEAD"} and path in _GET) or (method == "POST" and path in _POST):
        await shared_app(scope, receive, send)
        return
    if method in {"GET", "HEAD"} and path == "/":
        await RedirectResponse("/tutor/")(scope, receive, send)
        return
    await PlainTextResponse("Not found", status_code=404)(scope, receive, send)
