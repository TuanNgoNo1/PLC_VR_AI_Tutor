import argparse
from concurrent.futures import ThreadPoolExecutor
import json
import socket
from threading import Event
from urllib.error import HTTPError, URLError
from urllib.request import ProxyHandler, build_opener
import webbrowser

opener = build_opener(ProxyHandler({}))


def health(base: str, preview: bool) -> dict | None:
    path = "/tutor-api/health" if preview else "/health"
    try:
        with opener.open(base + path, timeout=1) as response:
            state = json.load(response)
        if state.get("status") != "ok":
            return None
        with opener.open(base + "/tutor/assets/tutor.js", timeout=1):
            pass
        if not preview:
            return state
        try:
            with opener.open(base + "/docs", timeout=1):
                return None
        except HTTPError as error:
            return state if error.code == 404 else None
    except (URLError, TimeoutError, ValueError, AttributeError):
        return None


def show(base: str, state: dict, open_browser: bool) -> None:
    url = base + "/tutor/"
    print(f"{url} ({state['mode']}/{state['retrieval_mode']})", flush=True)
    if open_browser:
        webbrowser.open(url)


def main() -> int:
    parser = argparse.ArgumentParser(description="Khoi chay Web Tutor Bai 2")
    parser.add_argument("--port", type=int, default=8000)
    parser.add_argument("--preview", action="store_true")
    parser.add_argument("--no-browser", action="store_true")
    args = parser.parse_args()
    if not 1024 <= args.port <= 65535:
        parser.error("Cong phai nam trong khoang 1024–65535.")
    base = f"http://127.0.0.1:{args.port}"
    with socket.socket() as probe:
        try:
            probe.bind(("127.0.0.1", args.port))
        except OSError:
            state = health(base, args.preview)
            if state is None:
                print(f"Cong {args.port} dang duoc su dung. Chon --port khac.")
                return 1
            show(base, state, not args.no_browser)
            return 0
    try:
        import uvicorn
        from .main import MODE, gemini
        if MODE == "real" and gemini is None:
            print("Real can GEMINI_API_KEY trong .env. Xem README_START.md.")
            return 1
    except (ImportError, RuntimeError, ValueError):
        print("Kiem tra thu vien, cau hinh va KB theo README_START.md.")
        return 1

    stopped = Event()

    def wait_for_web() -> None:
        for _ in range(25):
            state = health(base, args.preview)
            if state is not None:
                show(base, state, not args.no_browser)
                return
            if stopped.wait(.2):
                return

    with ThreadPoolExecutor(1) as worker:
        worker.submit(wait_for_web)
        try:
            uvicorn.run("server.preview:app" if args.preview else "server.main:app", host="127.0.0.1", port=args.port)
        finally:
            stopped.set()
    return 0


if __name__ == "__main__":
    raise SystemExit(main())
