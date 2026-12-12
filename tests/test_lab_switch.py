import pytest
from fastapi.testclient import TestClient

from server.main import app
from server.preview import app as preview_app


@pytest.mark.parametrize(("flag", "expected"), [(None, False), ("0", False), ("1", True), ("true", False)])
def test_lab_access_switch(monkeypatch, flag, expected):
    if flag is None:
        monkeypatch.delenv("LAB_OPEN", raising=False)
    else:
        monkeypatch.setenv("LAB_OPEN", flag)
    response = TestClient(app).get("/tutor-api/v1/lab-access")
    assert response.status_code == 200
    assert response.json() == {"authorized": expected}
    assert response.headers["cache-control"] == "no-store"


def test_preview_keeps_lab_closed_with_switch_on(monkeypatch):
    monkeypatch.setenv("LAB_OPEN", "1")
    client = TestClient(preview_app)
    response = client.get("/tutor-api/v1/lab-access")
    assert response.json() == {"authorized": False}
    assert response.headers["cache-control"] == "no-store"
    for path in ("/gxworks2/", "/unity/demo-Bai2/index.html", "/cam1/", "/rs485/telemetry"):
        assert client.get(path).status_code == 404
