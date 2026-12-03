param(
    [ValidateRange(1024, 65535)][int]$Port = 8000,
    [switch]$Preview,
    [switch]$NoBrowser
)

$ErrorActionPreference = 'Stop'
$repo = $PSScriptRoot
$python = Join-Path $repo '.venv/Scripts/python.exe'
if (-not (Test-Path -LiteralPath $python -PathType Leaf)) {
    throw 'Chua co .venv. Xem README_START.md de cai dat mot lan.'
}

$base = "http://127.0.0.1:$Port"
$health = if ($Preview) { "$base/tutor-api/health" } else { "$base/health" }
$tutor = "$base/tutor/"
$app = if ($Preview) { 'server.preview:app' } else { 'server.main:app' }
$listener = [Net.Sockets.TcpListener]::new([Net.IPAddress]::Loopback, $Port)
try { $listener.Start() }
catch [Net.Sockets.SocketException] {
    try {
        $response = Invoke-RestMethod -Uri $health -TimeoutSec 2
        if ($response.status -ne 'ok') { throw 'Health unavailable' }
        if ($Preview) {
            $docs = & curl.exe --noproxy '*' --max-time 2 -s -o NUL -w '%{http_code}' "$base/docs"
            if ($docs -ne '404') { throw 'The port contains the unrestricted backend.' }
        }
    } catch { throw "Cong $Port dang ban. Chon cong khac, vi du -Port 8010." }
    Write-Host "$tutor ($($response.mode)/$($response.retrieval_mode))"
    if (-not $NoBrowser) { Start-Process $tutor }
    return
} finally { $listener.Stop() }

Push-Location -LiteralPath $repo
$process = $null
$ready = $false
try {
    & $python -c "import fastapi, uvicorn, multipart, dotenv"
    if ($LASTEXITCODE -ne 0) { throw 'Thieu thu vien. Xem README_START.md.' }
    & $python -c "from server.main import MODE, gemini; raise SystemExit(MODE == 'real' and gemini is None)"
    if ($LASTEXITCODE -ne 0) { throw 'Cau hinh backend chua hop le. Kiem tra .env va KB.' }
    $process = Start-Process -FilePath $python -ArgumentList "-m uvicorn $app --host 127.0.0.1 --port $Port" -WorkingDirectory $repo -WindowStyle Hidden -PassThru
    for ($attempt = 0; $attempt -lt 20; $attempt++) {
        if ($process.HasExited) { break }
        try {
            $response = Invoke-RestMethod -Uri $health -TimeoutSec 1
            if ($response.status -eq 'ok') { $ready = $true; break }
        } catch { Start-Sleep -Milliseconds 250 }
    }
    if (-not $ready) { throw "Backend chua san sang tai $health." }
    Write-Host "$tutor ($($response.mode)/$($response.retrieval_mode))"
    Write-Host 'Giu cua so nay mo. Ctrl+C de dung.'
    if (-not $NoBrowser) { Start-Process $tutor }
    Wait-Process -Id $process.Id
} finally {
    if ($process -and -not $process.HasExited) { Stop-Process -Id $process.Id -ErrorAction SilentlyContinue }
    Pop-Location
}
