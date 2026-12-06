[CmdletBinding()]
param()
$ErrorActionPreference = 'Stop'
$repoRoot = Split-Path -Parent $PSScriptRoot
$logPath = Join-Path $PSScriptRoot 'tutor-update.log'
$python = Join-Path $repoRoot '.venv\Scripts\python.exe'
$branch = 'web-v31'
$port = 18011
$runtimeTaskName = 'P-DTwin Tutor Runtime'
$currentCommitForLog = 'unknown'

function Write-UpdateLog {
    param([string]$Message)
    $timestamp = (Get-Date).ToString('yyyy-MM-dd HH:mm:ss K')
    Add-Content -LiteralPath $logPath -Value "$timestamp $Message" -Encoding utf8
}

function Get-TutorProcessId {
    $line = netstat.exe -ano | Select-String "127.0.0.1:$port .*LISTENING" | Select-Object -First 1
    if (-not $line) {
        return $null
    }
    $match = [regex]::Match($line.ToString(), '\s(\d+)\s*$')
    if (-not $match.Success) {
        throw "Could not read the PID listening on port $port."
    }
    return [int]$match.Groups[1].Value
}

function Test-TutorHealth {
    try {
        $request = [System.Net.WebRequest]::Create("http://127.0.0.1:$port/health")
        $request.Proxy = $null
        $request.Timeout = 3000
        $response = $request.GetResponse()
        try {
            return [int]$response.StatusCode -eq 200
        }
        finally {
            $response.Close()
        }
    }
    catch {
        return $false
    }
}

function Start-Tutor {
    if (-not (Test-Path -LiteralPath $python -PathType Leaf)) {
        throw 'Tutor Python executable is missing from .venv.'
    }
    $runtimeTask = Get-ScheduledTask -TaskName $runtimeTaskName -ErrorAction SilentlyContinue
    if ($runtimeTask) {
        if ($runtimeTask.State -eq 'Running') {
            Stop-ScheduledTask -TaskName $runtimeTaskName
            for ($attempt = 0; $attempt -lt 20; $attempt++) {
                $runtimeTask = Get-ScheduledTask -TaskName $runtimeTaskName
                if ($runtimeTask.State -ne 'Running') {
                    break
                }
                Start-Sleep -Milliseconds 250
            }
        }
        Start-ScheduledTask -TaskName $runtimeTaskName
    }
    else {
        $process = Start-Process -FilePath $python `
            -ArgumentList '-m uvicorn server.main:app --host 127.0.0.1 --port 18011' `
            -WorkingDirectory $repoRoot `
            -WindowStyle Hidden `
            -PassThru
    }
    for ($attempt = 0; $attempt -lt 30; $attempt++) {
        if ($process -and $process.HasExited) {
            throw "Tutor exited early with code $($process.ExitCode)."
        }
        if (Test-TutorHealth) {
            return Get-TutorProcessId
        }
        Start-Sleep -Milliseconds 300
    }
    if ($process) {
        Stop-Process -Id $process.Id -Force -ErrorAction SilentlyContinue
    }
    throw 'Tutor health check timed out after start.'
}

function Restart-Tutor {
    $oldProcessId = Get-TutorProcessId
    $runtimeTask = Get-ScheduledTask -TaskName $runtimeTaskName -ErrorAction SilentlyContinue
    if ($runtimeTask -and $runtimeTask.State -eq 'Running') {
        Stop-ScheduledTask -TaskName $runtimeTaskName
    }
    elseif ($oldProcessId) {
        Stop-Process -Id $oldProcessId -Force
    }
    for ($attempt = 0; $attempt -lt 20; $attempt++) {
        if (-not (Get-TutorProcessId)) {
            break
        }
        Start-Sleep -Milliseconds 250
    }
    if (Get-TutorProcessId) {
        throw "Old Tutor process $oldProcessId did not stop."
    }
    return Start-Tutor
}

try {
    Push-Location -LiteralPath $repoRoot
    try {
        $currentBranch = (& git -c "safe.directory=$repoRoot" branch --show-current).Trim()
        $currentCommitForLog = (& git -c "safe.directory=$repoRoot" rev-parse HEAD).Trim()
        if ($currentBranch -ne $branch) {
            throw "Current checkout is '$currentBranch', expected '$branch'."
        }
        & git -c "safe.directory=$repoRoot" fetch origin $branch
        if ($LASTEXITCODE -ne 0) {
            throw 'git fetch failed.'
        }
        $oldCommit = (& git -c "safe.directory=$repoRoot" rev-parse HEAD).Trim()
        $currentCommitForLog = $oldCommit
        $remoteCommit = (& git -c "safe.directory=$repoRoot" rev-parse "origin/$branch").Trim()
        if ($oldCommit -eq $remoteCommit) {
            if (-not (Test-TutorHealth)) {
                $processId = Start-Tutor
                Write-UpdateLog "commit=$oldCommit result=no-update tutor-started pid=$processId"
            }
            else {
                Write-UpdateLog "commit=$oldCommit result=no-update tutor-healthy"
            }
            return
        }
        & git -c "safe.directory=$repoRoot" diff --quiet
        if ($LASTEXITCODE -ne 0) {
            throw 'Working tree has uncommitted changes; update skipped to avoid overwriting them.'
        }
        & git -c "safe.directory=$repoRoot" diff --cached --quiet
        if ($LASTEXITCODE -ne 0) {
            throw 'Index has staged changes; update skipped to avoid overwriting them.'
        }
        & git -c "safe.directory=$repoRoot" pull --ff-only origin $branch
        if ($LASTEXITCODE -ne 0) {
            throw 'git pull failed.'
        }
        $newCommit = (& git -c "safe.directory=$repoRoot" rev-parse HEAD).Trim()
        $currentCommitForLog = $newCommit
        & $python -m pytest -q
        if ($LASTEXITCODE -ne 0) {
            & git -c "safe.directory=$repoRoot" reset --hard $oldCommit
            $currentCommitForLog = $oldCommit
            if ($LASTEXITCODE -ne 0) {
                throw "Tests failed and rollback to $oldCommit failed."
            }
            Write-UpdateLog "from=$oldCommit to=$newCommit result=test-failed rollback=$oldCommit tutor-kept-running"
            return
        }
        try {
            $processId = Restart-Tutor
        }
        catch {
            & git -c "safe.directory=$repoRoot" reset --hard $oldCommit
            $currentCommitForLog = $oldCommit
            if ($LASTEXITCODE -ne 0) {
                throw "Tutor restart failed and rollback to $oldCommit failed."
            }
            $processId = Start-Tutor
            Write-UpdateLog "from=$oldCommit to=$newCommit result=restart-failed rollback=$oldCommit tutor-restarted pid=$processId"
            return
        }
        Write-UpdateLog "from=$oldCommit to=$newCommit result=test-passed tutor-restarted pid=$processId"
    }
    finally {
        Pop-Location
    }
}

catch {
    $message = $_.Exception.Message -replace '[\r\n]+', ' '
    Write-UpdateLog "commit=$currentCommitForLog result=error message=$message"
    exit 1
}
