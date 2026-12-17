# Running the minimal VR scene from Unity CLI/MCP

Use `PlayVRMinimalTest.cs` verbatim whenever automation must open
`VR_MinimalTest` and enter Play Mode. The user requires this sequence:
check the active scene for unsaved changes, open the test scene, request
GameView focus, then request Play via `EditorApplication.delayCall`.
Do not replace it with an immediate assignment after `VRMinimalTestBuilder.Open()`.

Run only when the user requests a Play test and the Editor is stopped.
This script is an eval snippet outside Assets, not a Unity component.

Before submitting C# through CLI or MCP, run `FocusUnity.ps1` directly in
PowerShell. It restores a minimized Unity window, calls SetForegroundWindow,
and waits 400 ms. Keep only the intended Unity Editor window open because
the requested process selection uses the first Unity process with a window.
If Windows refuses focus, stop rather than entering Play in the background.

PowerShell (from the project root); this wrapper runs both steps in order:

```powershell
& ./Automation/Unity/PlayVRMinimalTest.ps1
```

For MCP, first run `FocusUnity.ps1` in PowerShell, then submit the exact
contents of `PlayVRMinimalTest.cs` to the Editor C# evaluator.
This procedure does not itself verify headset output or establish the cause
of a black display; report actual observations separately.
