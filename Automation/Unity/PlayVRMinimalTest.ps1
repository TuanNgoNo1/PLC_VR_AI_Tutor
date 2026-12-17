$ErrorActionPreference = 'Stop'
$projectRoot = Split-Path (Split-Path $PSScriptRoot -Parent) -Parent
& (Join-Path $PSScriptRoot 'FocusUnity.ps1')
& "$env:LOCALAPPDATA\Unity\bin\unity.exe" command script eval --file (Join-Path $PSScriptRoot 'PlayVRMinimalTest.cs') --project-path $projectRoot --format json
if ($LASTEXITCODE -ne 0) { throw "Unity CLI failed with exit code $LASTEXITCODE" }
