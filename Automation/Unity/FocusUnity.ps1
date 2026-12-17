if (-not ('Win32' -as [type])) {
    Add-Type -TypeDefinition 'using System; using System.Runtime.InteropServices; public class Win32 { [DllImport("user32.dll")] public static extern bool SetForegroundWindow(IntPtr hWnd); [DllImport("user32.dll")] public static extern bool ShowWindow(IntPtr hWnd, int nCmdShow); [DllImport("user32.dll")] public static extern bool IsIconic(IntPtr hWnd); }'
}
$p = Get-Process Unity -ErrorAction SilentlyContinue | Where-Object {$_.MainWindowHandle -ne 0} | Select-Object -First 1
if (-not $p) { throw 'No Unity Editor window found.' }
if ([Win32]::IsIconic($p.MainWindowHandle)) { [void][Win32]::ShowWindow($p.MainWindowHandle, 9) }
$focused = [Win32]::SetForegroundWindow($p.MainWindowHandle)
Start-Sleep -Milliseconds 400
if (-not $focused) { throw 'Windows did not grant Unity foreground focus. Play was not requested.' }
