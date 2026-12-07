using System;
using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.Rendering.Universal;
using UnityEngine.XR.Management;
using Unity.XR.CoreUtils;
public sealed class XRM1Session : MonoBehaviour
{
 GameObject rig;
 Camera desktop;
 AudioListener desktopListener;
 string desktopTag;
 static XRManagerSettings ownedManager;
 static bool subsystemsStarted;
 bool ready;
 int desktopMask;
 CameraClearFlags desktopClearFlags;
 Color desktopBackground;
 bool desktopPrepared;
 bool desktopEnabled;
 bool listenerEnabled;
 readonly XRCameraPresentation presentation = new XRCameraPresentation();
 Camera xrCamera;
 public bool InitializationFinished { get; private set; }
 UnityEngine.XR.Interaction.Toolkit.Inputs.InputActionManager inputActions;
 [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
 static void Register()
 {
  SceneManager.sceneLoaded -= Loaded;
  SceneManager.sceneLoaded += Loaded;
  Application.quitting -= ShutdownOwnedLoader;
  Application.quitting += ShutdownOwnedLoader;
 }
 #if UNITY_EDITOR
 [UnityEditor.InitializeOnLoadMethod]
 static void RegisterEditorShutdown()
 {
  UnityEditor.EditorApplication.playModeStateChanged -= OnPlayModeChanged;
  UnityEditor.EditorApplication.playModeStateChanged += OnPlayModeChanged;
 }
 static void OnPlayModeChanged(UnityEditor.PlayModeStateChange state)
 {
  if(state==UnityEditor.PlayModeStateChange.ExitingPlayMode) ShutdownOwnedLoader();
 }
 #endif
 static void ShutdownOwnedLoader()
 {
  var manager=ownedManager;
  ownedManager=null; subsystemsStarted=false;
  if(manager==null || manager.activeLoader==null || !manager.isInitializationComplete)return;
  // XR Management's DeinitializeLoader already stops its subsystems.
  manager.DeinitializeLoader();
 }
 static void Loaded(Scene scene, LoadSceneMode mode)
 {
  if(scene.name!="Sy_scene" && scene.name!="StartScene") return;
  // Desktop cameras must never submit to XR, even when desktop mode is requested.
  foreach(var root in scene.GetRootGameObjects())
   foreach(var camera in root.GetComponentsInChildren<Camera>(true))
    if(camera.GetComponentInParent<XROrigin>()==null)
     camera.GetUniversalAdditionalCameraData().allowXRRendering=false;
  if(!VRLaunchMode.Requested) return;
  if(FindFirstObjectByType<VRMinimalTest>()!=null) return;
  if(FindFirstObjectByType<XRM1Session>()!=null) return;
  var host=new GameObject("XR M1 Session"); SceneManager.MoveGameObjectToScene(host,scene);
  host.AddComponent<XRM1Session>().PrepareDesktop();
 }
 void PrepareDesktop()
 {
  foreach(var camera in FindObjectsByType<Camera>(FindObjectsSortMode.None))
   if(camera.gameObject.scene==gameObject.scene && camera.enabled && camera.targetTexture==null) { desktop=camera;break; }
  if(desktop==null)return;
  desktop.GetUniversalAdditionalCameraData().allowXRRendering=false;
  desktopMask=desktop.cullingMask;desktopClearFlags=desktop.clearFlags;desktopBackground=desktop.backgroundColor;
  desktopTag=desktop.tag;desktopEnabled=desktop.enabled;
  desktopListener=desktop.GetComponent<AudioListener>();
  listenerEnabled=desktopListener!=null && desktopListener.enabled;
  // Keep desktop visible until initialization actually begins.
  desktopPrepared=true;
 }
 void RestoreDesktopPresentation()
 {
  presentation.Restore();
  if(!desktopPrepared || desktop==null)return;
  desktop.cullingMask=desktopMask;desktop.clearFlags=desktopClearFlags;desktop.backgroundColor=desktopBackground;
  desktop.tag=desktopTag;desktop.enabled=desktopEnabled;
  if(desktopListener!=null)desktopListener.enabled=listenerEnabled;
 }
 IEnumerator Start()
 {
  // Unity does not propagate nested coroutine failures to an outer catch block.
  // Drive nested enumerators here so every failed initialization reaches rollback.
  var pending=new System.Collections.Generic.Stack<IEnumerator>();
  pending.Push(InitializeSession());
  while(pending.Count>0)
  {
   var current=pending.Peek(); bool moved=false; object next=null; Exception failure=null;
   try { moved=current.MoveNext(); if(moved)next=current.Current; }
   catch(Exception e) { failure=e; }
   if(failure!=null) { Debug.LogError("[XR M1] Initialization failed; restoring desktop. "+failure); break; }
   if(!moved) { (current as IDisposable)?.Dispose();pending.Pop();continue; }
   if(next is IEnumerator nested)pending.Push(nested);
   else yield return next;
  }
  while(pending.Count>0)(pending.Pop() as IDisposable)?.Dispose();
  if(!ready) RollbackInitialization();
  InitializationFinished=true;
 }
 void RollbackInitialization()
 {
  if(rig!=null) { rig.SetActive(false);Destroy(rig);rig=null; }
  if(inputActions!=null) { inputActions.DisableInput();inputActions=null; }
  ShutdownOwnedLoader();
  RestoreDesktopPresentation();
 }
 static Vector3 CalibrateOnboarding(XROrigin origin, Vector3 forward)
 {
  origin.MatchOriginUpCameraForward(Vector3.up, forward);
  var position=new Vector3(0f, origin.Camera.transform.position.y, 0f);
  origin.MoveCameraToWorldLocation(position);
  return position;
 }
 IEnumerator InitializeSession()
 {
  yield return null; yield return null;
  var config=Resources.Load<XRM1Config>("XRM1Config");
  var manager=XRGeneralSettings.Instance!=null?XRGeneralSettings.Instance.Manager:null;
  if(config==null || config.rigPrefab==null || manager==null) { Debug.LogWarning("[XR M1] Missing configuration; desktop retained."); yield break; }
  if(FindFirstObjectByType<XROrigin>()!=null) { Debug.LogWarning("[XR M1] Existing origin; refusing duplicate."); yield break; }
  if(!desktopPrepared) PrepareDesktop();
  if(desktop==null) { Debug.LogWarning("[XR M1] No scene camera available for XR initialization."); yield break; }
  presentation.Select(null);
  inputActions=config.rigPrefab.GetComponent<UnityEngine.XR.Interaction.Toolkit.Inputs.InputActionManager>();
  if(inputActions!=null) inputActions.EnableInput();
  if(manager.activeLoader==null) { ownedManager=manager;subsystemsStarted=false;yield return manager.InitializeLoader(); }
  if(manager.activeLoader==null) { Debug.LogWarning("[XR M1] XR unavailable; desktop retained."); yield break; }
  if(manager.activeLoader!=null && ownedManager==manager && !subsystemsStarted) { manager.StartSubsystems();subsystemsStarted=true; }
  // Give the display subsystem time to start before replacing the desktop view.
  float deadline=Time.realtimeSinceStartup+5f;
  var displays=new System.Collections.Generic.List<UnityEngine.XR.XRDisplaySubsystem>();
  bool running=false;
  while(Time.realtimeSinceStartup<deadline) {
   SubsystemManager.GetSubsystems(displays); running=displays.Exists(d=>d.running);
   if(running) break; yield return null;
  }
  if(!running) { Debug.LogWarning("[XR M1] No running XR display; desktop retained."); yield break; }
  rig=Instantiate(config.rigPrefab);
  SceneManager.MoveGameObjectToScene(rig,gameObject.scene);
  inputActions=rig.GetComponent<UnityEngine.XR.Interaction.Toolkit.Inputs.InputActionManager>();
  var origin=rig.GetComponent<XROrigin>();
  if(origin==null || origin.Camera==null || !origin.Camera.isActiveAndEnabled)
  { Debug.LogError("[XR M1] Rig has no active XR camera; desktop retained.");yield break; }
  xrCamera=origin.Camera;
  XRCameraPresentation.ConfigurePose(xrCamera);
  presentation.Select(xrCamera);
  // Handoff only after an actual replacement camera exists.
  desktop.tag="Untagged";desktop.enabled=false;
  if(desktopListener!=null)desktopListener.enabled=false;
  if(gameObject.scene.name=="Sy_scene") rig.AddComponent<VRComponentSelectionBridge>();
  else
  {
   var interactionManager=rig.GetComponent<UnityEngine.XR.Interaction.Toolkit.XRInteractionManager>();
   foreach(var ray in rig.GetComponentsInChildren<UnityEngine.XR.Interaction.Toolkit.Interactors.XRRayInteractor>(true))
   {
    ray.interactionManager=interactionManager;
    ray.enableUIInteraction=true;
    ray.blockUIOnInteractableSelection=false;
    ray.lineType=UnityEngine.XR.Interaction.Toolkit.Interactors.XRRayInteractor.LineType.StraightLine;
    ray.interactionLayers=1;
    ray.raycastTriggerInteraction=QueryTriggerInteraction.Collide;
    ray.transform.parent.gameObject.AddComponent<VRControllerTrackingGuard>().Initialize(ray);
   }
   rig.AddComponent<VRPracticeInput>().Initialize(interactionManager);
  }
  // The StartScene camera belongs to the legacy 2D canvas (x=256, y=0.05).
  // Onboarding uses a floor-based origin instead of that desktop framing.
  bool onboarding=gameObject.scene.name=="StartScene";
  rig.transform.position=onboarding ? Vector3.zero : desktop.transform.position;
  rig.transform.rotation=Quaternion.Euler(0,desktop.transform.eulerAngles.y,0);
  float poseDeadline=Time.realtimeSinceStartup+15f;
  bool headTracked=false;
  while(Time.realtimeSinceStartup<poseDeadline)
  {
   var head=UnityEngine.XR.InputDevices.GetDeviceAtXRNode(UnityEngine.XR.XRNode.Head);
   headTracked=head.TryGetFeatureValue(UnityEngine.XR.CommonUsages.isTracked,out bool tracked)&&tracked;
   if(headTracked) break;
   yield return null;
  }
  if(headTracked)
  {
   // Wait for the pose driver to consume the first tracked pose, then place the
   // eyes at the existing viewing point. Floor tracking and camera offset stay intact.
   yield return null;
   Vector3 viewingPoint;
   if(onboarding)
   {
    viewingPoint=CalibrateOnboarding(origin, desktop.transform.forward);
   }
   else
   {
    // A new scene must face the board even if the user turned during onboarding.
    origin.MatchOriginUpCameraForward(Vector3.up, desktop.transform.forward);
    viewingPoint=desktop.transform.position - desktop.transform.forward * config.viewingDistanceBack;
   }
   var model=gameObject.scene.name=="Sy_scene" ? GameObject.Find("3D_Thay_Tien_1") : null;
   if(model!=null)
   {
    var renderers=model.GetComponentsInChildren<Renderer>();
    if(renderers.Length>0)
    {
     Bounds bounds=renderers[0].bounds;
     foreach(var renderer in renderers) bounds.Encapsulate(renderer.bounds);
     viewingPoint.x=bounds.center.x;
     viewingPoint.y=bounds.center.y;
     // Stand closer so socket labels and the step-4 HMI are readable (board is ~0.5 m wide).
     Vector3 ahead=Vector3.ProjectOnPlane(desktop.transform.forward,Vector3.up).normalized;
     if(ahead.sqrMagnitude>0.5f)
     {
      float halfDepth=Mathf.Abs(ahead.x)*bounds.extents.x+Mathf.Abs(ahead.z)*bounds.extents.z;
      Vector3 closer=bounds.center-ahead*(halfDepth+config.syBoardFrontDistance);
      viewingPoint.x=closer.x;viewingPoint.z=closer.z;
     }
    }
   }
   origin.MoveCameraToWorldLocation(viewingPoint);
   var spatial=FindFirstObjectByType<PracticalWorldSpace>();
   if(spatial!=null) spatial.VrLayoutActive=true;
   rig.AddComponent<VRPracticeLayout>().Initialize(origin.Camera,viewingPoint,rig.transform.rotation);
   Debug.Log("[XR M1] Standing position calibrated from tracked head pose; root="+rig.transform.position);
  }
  else { Debug.LogWarning("[XR M1] No tracked head pose within 15 seconds; restoring desktop.");yield break; }
  foreach(var node in new[]{UnityEngine.XR.XRNode.LeftHand,UnityEngine.XR.XRNode.RightHand})
  {
   var device=UnityEngine.XR.InputDevices.GetDeviceAtXRNode(node);
   bool tracked=device.TryGetFeatureValue(UnityEngine.XR.CommonUsages.isTracked,out bool value)&&value;
   Debug.Log("[XR M1] "+node+" device="+device.name+" valid="+device.isValid+" tracked="+tracked);
  }
  ready=true;
  Debug.Log("[XR M1] "+gameObject.scene.name+" XR initialized: display running, camera active, head tracked. Headset image still requires hardware verification.");
 }
 void OnDestroy()
 {
  if(rig!=null) { rig.SetActive(false); Destroy(rig); }
  if(inputActions!=null) inputActions.DisableInput();
  if(!ready) ShutdownOwnedLoader();
  RestoreDesktopPresentation();
 }
 void LateUpdate()
 {
  if(xrCamera!=null && rig!=null) presentation.Select(xrCamera);
 }
}
