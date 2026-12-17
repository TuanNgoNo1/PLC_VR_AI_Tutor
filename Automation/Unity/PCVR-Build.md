# Digital-Twin PCVR (Windows + Quest 2)

Active build profile: `Assets/Settings/Build Profiles/Digital-Twin PCVR.asset`.

- Windows x64 Player, release build.
- Scenes: `StartScene` (startup), then `Sy_scene`.
- OpenXR loader and Oculus Touch Controller Profile are already configured.
- Direct3D 11, resizable 1280x720 desktop window, run in background.
- Player settings are shared project settings; this profile overrides the scene list.
- Existing `VRLaunchMode` enables VR by default in Windows builds. `XRM1Session`
  manages XR initialization; preserve its manual loader lifecycle.

## Build and use

1. Open **File > Build Profiles**, select **Digital-Twin PCVR**, then **Build**.
2. Save as `Builds/PCVR/Digital-Twin.exe`. Keep the entire build directory when copying to another PC.
3. Open Meta Horizon Link on the PC, connect Quest 2 using Link USB or Air Link,
   and enter the Link environment in the headset. Meta must be the active OpenXR runtime.
4. Launch `Digital-Twin.exe` on the PC. The PC renders the application and the headset displays VR.
5. For explicit launch modes, use `Digital-Twin.exe -vr` or `Digital-Twin.exe -desktop`.

Profile settings were checked in Edit Mode. No executable build or headset test
was performed as part of profile setup. Test headset display, tracking, both controllers,
and the transition from StartScene to Sy_scene manually after building.

## Reapply / verify

Run from the project root while Unity is in Edit Mode:

```powershell
unity command script eval --file Automation/Unity/ConfigurePCVR.cs --project-path D:/Unity/Digital-Twin --format json
unity command script eval --file Automation/Unity/VerifyPCVR.cs --project-path D:/Unity/Digital-Twin --format json
```

Verification writes `Automation/Unity/PCVR-verification.txt` on success.
Neither script enters Play Mode or modifies scene objects.
