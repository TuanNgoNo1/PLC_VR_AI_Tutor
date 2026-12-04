@echo off
rem Backend chung cho may khac trong cung Wi-Fi (Unity PC, Quest). KHONG tro tunnel vao cong nay.
setlocal
pushd "%~dp0" || exit /b 1
if not exist ".venv\Scripts\python.exe" (
  echo Chua co moi truong Python. Xem README_START.md.
  popd
  exit /b 1
)
echo.
echo Dia chi cho Unity/Quest (Base URL): http://^<IPv4 ben duoi^>:8000
ipconfig | findstr /C:"IPv4"
echo Neu Windows hoi Firewall: chi tick Private networks.
echo.
".venv\Scripts\python.exe" -m uvicorn server.main:app --host 0.0.0.0 --port 8000
set "PLC_TUTOR_EXIT=%ERRORLEVEL%"
popd
exit /b %PLC_TUTOR_EXIT%
