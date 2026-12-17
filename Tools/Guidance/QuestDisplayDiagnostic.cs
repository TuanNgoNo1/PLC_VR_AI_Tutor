// Read-only Unity CLI script eval diagnostic. Does not change the active XR session.
using UnityEngine;
using UnityEngine.XR;
using UnityEngine.XR.Management;
using System.Linq;
using System.Collections.Generic;
var displays=new List<XRDisplaySubsystem>();SubsystemManager.GetSubsystems(displays);
var devices=new List<InputDevice>();InputDevices.GetDevices(devices);
return new {frame=Time.frameCount,playing=Application.isPlaying,focused=Application.isFocused,background=Application.runInBackground,
scene=UnityEngine.SceneManagement.SceneManager.GetActiveScene().name,
gpu=SystemInfo.graphicsDeviceName,api=SystemInfo.graphicsDeviceType.ToString(),loader=XRGeneralSettings.Instance?.Manager?.activeLoader?.name,
displays=displays.Select(d=>new{running=d.running,passes=d.GetRenderPassCount()}).ToArray(),
cameras=Object.FindObjectsByType<Camera>(FindObjectsInactive.Include,FindObjectsSortMode.None).Select(c=>new{name=c.name,active=c.gameObject.activeInHierarchy,enabled=c.enabled,stereo=c.stereoEnabled,target=c.stereoTargetEye.ToString(),mask=c.cullingMask,depth=c.depth,texture=c.targetTexture!=null}).ToArray(),
devices=devices.Select(d=>new{name=d.name,valid=d.isValid}).ToArray()};
