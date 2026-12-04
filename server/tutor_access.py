import os
from collections import deque
from threading import Lock
from time import monotonic

from fastapi import HTTPException, Request

WINDOW_SECONDS = 60


# Behind a tunnel every visitor shares the tunnel's local address, so the per-client
# limit becomes a limit for the whole group. Raise both through .env for group trials.
# Read at call time: server/main.py loads .env after this module is imported.
def _limit(name: str, default: int) -> int:
    return int(os.getenv(name, str(default)))


_requests: deque[tuple[float, str]] = deque()
_lock = Lock()


def check_tutor_request(request: Request) -> None:
    # The custom header prevents cross-site HTML forms from consuming Tutor quota.
    # Identity and TLS for remote users are enforced by the approved ingress.
    if request.headers.get("X-Tutor-Request") != "1":
        raise HTTPException(403, "Yêu cầu Tutor thiếu dấu hiệu gọi từ ứng dụng.")
    client = request.client.host if request.client else "local"
    with _lock:
        now = monotonic()
        while _requests and now - _requests[0][0] >= WINDOW_SECONDS:
            _requests.popleft()
        if len(_requests) >= _limit("TUTOR_RATE_TOTAL", 48) or sum(
            owner == client for _, owner in _requests
        ) >= _limit("TUTOR_RATE_PER_CLIENT", 12):
            raise HTTPException(429, "Đã tới giới hạn gửi của Tutor. Thử lại sau một phút.", headers={"Retry-After": "60"})
        _requests.append((now, client))
