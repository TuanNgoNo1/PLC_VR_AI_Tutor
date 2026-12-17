param(
    [ValidateSet('StartScene', 'Sy_scene', 'Stop')]
    [string]$Scene = 'StartScene'
)
$ErrorActionPreference = 'Stop'
$projectRoot = Split-Path (Split-Path $PSScriptRoot -Parent) -Parent
$cli = Join-Path $env:LOCALAPPDATA 'Unity/bin/unity.exe'
if (-not (Test-Path -LiteralPath $cli)) { throw "Unity CLI not found: $cli" }
if ($Scene -ne 'Stop') {
    $editors = @(Get-Process Unity -ErrorAction SilentlyContinue | Where-Object { $_.MainWindowHandle -ne 0 })
    if ($editors.Count -ne 1) { throw 'Keep exactly one Unity Editor window open for this launcher, with the Digital-Twin project loaded.' }
    & (Join-Path $PSScriptRoot 'FocusUnity.ps1')
}
$snippet = if ($Scene -eq 'Stop') { 'StopVR.cs' } else { "PlayVR$Scene.cs" }
& $cli command script eval --file (Join-Path $PSScriptRoot $snippet) --project-path $projectRoot --format json
if ($LASTEXITCODE -ne 0) { throw "Unity CLI failed (exit $LASTEXITCODE). Read the error above; no automatic retry." }