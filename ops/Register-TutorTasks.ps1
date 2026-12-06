[CmdletBinding()]
param()

$ErrorActionPreference = 'Stop'
$repoRoot = Split-Path -Parent $PSScriptRoot
$updateScript = Join-Path $PSScriptRoot 'Update-Tutor.ps1'
$python = Join-Path $repoRoot '.venv\Scripts\python.exe'
$account = "$env:USERDOMAIN\$env:USERNAME"

function New-TaskXml {
    param(
        [string]$Name,
        [string]$StartBoundary,
        [string]$UserId,
        [string]$ActionCommand,
        [string]$Arguments,
        [string]$WorkingDirectory,
        [string]$BootDelay,
        [switch]$RepeatEveryFiveMinutes
    )

    $userXml = [System.Security.SecurityElement]::Escape($UserId)
    $commandXml = [System.Security.SecurityElement]::Escape($ActionCommand)
    $argumentsXml = [System.Security.SecurityElement]::Escape($Arguments)
    $workingXml = [System.Security.SecurityElement]::Escape($WorkingDirectory)
    $description = [System.Security.SecurityElement]::Escape($Name)

    $triggers = "<BootTrigger><Enabled>true</Enabled><Delay>$BootDelay</Delay></BootTrigger>"
    if ($RepeatEveryFiveMinutes) {
        $triggers += "<CalendarTrigger><StartBoundary>$StartBoundary</StartBoundary><Enabled>true</Enabled><ScheduleByDay><DaysInterval>1</DaysInterval></ScheduleByDay><Repetition><Interval>PT5M</Interval><Duration>P1D</Duration><StopAtDurationEnd>false</StopAtDurationEnd></Repetition></CalendarTrigger>"
    }

    $executionLimit = if ($RepeatEveryFiveMinutes) { 'PT30M' } else { 'PT0S' }
    $xml = @"
<Task version="1.4" xmlns="http://schemas.microsoft.com/windows/2004/02/mit/task">
  <RegistrationInfo><Description>$description</Description></RegistrationInfo>
  <Triggers>$triggers</Triggers>
  <Principals><Principal id="User"><UserId>$userXml</UserId><LogonType>Password</LogonType><RunLevel>LeastPrivilege</RunLevel></Principal></Principals>
  <Settings>
    <MultipleInstancesPolicy>IgnoreNew</MultipleInstancesPolicy>
    <DisallowStartIfOnBatteries>false</DisallowStartIfOnBatteries>
    <StopIfGoingOnBatteries>false</StopIfGoingOnBatteries>
    <StartWhenAvailable>true</StartWhenAvailable>
    <AllowHardTerminate>true</AllowHardTerminate>
    <ExecutionTimeLimit>$executionLimit</ExecutionTimeLimit>
    <Enabled>true</Enabled>
  </Settings>
  <Actions Context="User"><Exec><Command>$commandXml</Command><Arguments>$argumentsXml</Arguments><WorkingDirectory>$workingXml</WorkingDirectory></Exec></Actions>
</Task>
"@
    return ([xml]$xml).OuterXml
}

if (-not (Test-Path -LiteralPath $updateScript -PathType Leaf)) {
    throw 'Update-Tutor.ps1 is missing.'
}
if (-not (Test-Path -LiteralPath $python -PathType Leaf)) {
    throw 'Tutor Python executable is missing from .venv.'
}

$credential = Get-Credential -UserName $account -Message 'Windows stores this password securely for the two Tutor tasks. The password is not written to files or logs.'
if (-not $credential) {
    throw 'Task setup cancelled because credentials were not provided.'
}
$password = $credential.GetNetworkCredential().Password
$startBoundary = (Get-Date).Date.ToString('yyyy-MM-ddTHH:mm:ss')
$updateArguments = "-NoProfile -NonInteractive -ExecutionPolicy Bypass -File `"$updateScript`""
$powershell = Join-Path $env:SystemRoot 'System32\WindowsPowerShell\v1.0\powershell.exe'
$runtimeXml = New-TaskXml -Name 'P-DTwin Tutor Runtime' -StartBoundary $startBoundary -UserId $credential.UserName -ActionCommand $python -Arguments '-m uvicorn server.main:app --host 127.0.0.1 --port 18011' -WorkingDirectory $repoRoot -BootDelay 'PT30S'
$updaterXml = New-TaskXml -Name 'P-DTwin Tutor Auto Update' -StartBoundary $startBoundary -UserId $credential.UserName -ActionCommand $powershell -Arguments $updateArguments -WorkingDirectory $repoRoot -BootDelay 'PT2M' -RepeatEveryFiveMinutes

try {
    Register-ScheduledTask -TaskName 'P-DTwin Tutor Runtime' -Xml $runtimeXml -User $credential.UserName -Password $password -Force | Out-Null
    Register-ScheduledTask -TaskName 'P-DTwin Tutor Auto Update' -Xml $updaterXml -User $credential.UserName -Password $password -Force | Out-Null
}
finally {
    Remove-Variable password, credential -ErrorAction SilentlyContinue
}

$legacyTask = Get-ScheduledTask -TaskName 'P-DTwin Lab Tutor' -ErrorAction SilentlyContinue
if ($legacyTask) {
    Unregister-ScheduledTask -TaskName 'P-DTwin Lab Tutor' -Confirm:$false
}

$listener = netstat.exe -ano | Select-String '127.0.0.1:18011 .*LISTENING' | Select-Object -First 1
if ($listener) {
    $match = [regex]::Match($listener.ToString(), '\s(\d+)\s*$')
    if (-not $match.Success) {
        throw 'Could not identify the current Tutor process.'
    }
    Stop-Process -Id ([int]$match.Groups[1].Value) -Force
    for ($attempt = 0; $attempt -lt 20; $attempt++) {
        if (-not (netstat.exe -ano | Select-String '127.0.0.1:18011 .*LISTENING')) {
            break
        }
        Start-Sleep -Milliseconds 250
    }
}

Start-ScheduledTask -TaskName 'P-DTwin Tutor Runtime'
$ready = $false
for ($attempt = 0; $attempt -lt 30; $attempt++) {
    try {
        $health = Invoke-RestMethod -Uri 'http://127.0.0.1:18011/health' -TimeoutSec 2
        $ready = $health.status -eq 'ok'
        if ($ready) { break }
    }
    catch {
        Start-Sleep -Milliseconds 300
    }
}
if (-not $ready) {
    throw 'Tutor runtime task did not reach healthy state.'
}

$logPath = Join-Path $PSScriptRoot 'tutor-update.log'
$previousLogLine = if (Test-Path -LiteralPath $logPath) {
    Get-Content -LiteralPath $logPath -Tail 1
}
else {
    ''
}
Start-ScheduledTask -TaskName 'P-DTwin Tutor Auto Update'
for ($attempt = 0; $attempt -lt 30; $attempt++) {
    Start-Sleep -Seconds 1
    if (Test-Path -LiteralPath $logPath) {
        $lastLine = Get-Content -LiteralPath $logPath -Tail 1
        if ($lastLine -ne $previousLogLine -and $lastLine -match 'result=') { break }
    }
}

Get-ScheduledTask -TaskName 'P-DTwin Tutor Runtime', 'P-DTwin Tutor Auto Update' |
    Select-Object TaskName, State
if (Test-Path -LiteralPath $logPath) {
    Get-Content -LiteralPath $logPath -Tail 1
}
