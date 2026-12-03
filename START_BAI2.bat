@echo off
setlocal
pushd "%~dp0" || exit /b 1
if not exist ".venv\Scripts\python.exe" (
  echo Chua co moi truong Python. Xem README_START.md.
  popd
  exit /b 1
)
".venv\Scripts\python.exe" -m server.start %*
set "PLC_TUTOR_EXIT=%ERRORLEVEL%"
popd
exit /b %PLC_TUTOR_EXIT%
