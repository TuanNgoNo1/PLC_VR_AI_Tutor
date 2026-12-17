using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine.SceneManagement;
using Unity.XR.CoreUtils;
using PDTwin.Guidance;
using TMPro;
using System.Linq;
using System.Reflection;
var previous=SceneManager.GetActiveScene();
var scene=EditorSceneManager.NewScene(NewSceneSetup.EmptyScene,NewSceneMode.Additive);
try {
SceneManager.SetActiveScene(scene);
var root=new GameObject("Offline pose");
var origin=root.AddComponent<XROrigin>();
var eye=new GameObject("Eye").AddComponent<Camera>(); eye.transform.SetParent(root.transform); origin.Camera=eye;
eye.transform.localPosition=new Vector3(0.35f,1.72f,-0.42f); eye.transform.localRotation=Quaternion.Euler(12,67,3);
var method=typeof(XRM1Session).GetMethod("CalibrateOnboarding",BindingFlags.NonPublic|BindingFlags.Static);
method.Invoke(null,new object[]{origin,Vector3.forward});
if(Vector3.Distance(eye.transform.position,new Vector3(0,1.72f,0))>0.001f || Vector3.Angle(Vector3.ProjectOnPlane(eye.transform.forward,Vector3.up),Vector3.forward)>0.01f)throw new System.Exception("Pose calibration failed");
var popup=Object.Instantiate(Resources.Load<GuidancePopup>("Guidance/GuidancePopup"));
int count=0;
foreach(var content in Resources.LoadAll<GuidanceContent>("Guidance")) {
popup.Show(content,false,"Tiếp tục",null,null);
foreach(var text in popup.GetComponentsInChildren<TMP_Text>(true))text.ForceMeshUpdate(true,true);
count++;
}
return new { pose="PASS: horizontal center, tracked height and initial heading", popupContents=count, fonts=Resources.FindObjectsOfTypeAll<TMP_FontAsset>().All(f=>f.atlasTextures.All(t=>t!=null)) };
} finally {SceneManager.SetActiveScene(previous);EditorSceneManager.CloseScene(scene,true);}
