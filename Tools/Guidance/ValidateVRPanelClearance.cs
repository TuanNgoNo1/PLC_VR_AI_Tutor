using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine.SceneManagement;
if(EditorApplication.isPlayingOrWillChangePlaymode)throw new System.Exception("Stop Play first");
var previous=SceneManager.GetActiveScene();
var scene=EditorSceneManager.NewScene(NewSceneSetup.EmptyScene,NewSceneMode.Additive);
try{
SceneManager.SetActiveScene(scene);
var eye=new GameObject("Eye").AddComponent<Camera>();eye.transform.position=new Vector3(0,1.6f,0);
var model=GameObject.CreatePrimitive(PrimitiveType.Cube);model.name="3D_Thay_Tien_1";model.transform.position=new Vector3(0,1.6f,1.1f);model.transform.localScale=new Vector3(1,1,0.2f);
var before=model.transform.localToWorldMatrix;
float distance=VRPanelClearance.Distance(eye,Vector3.forward);
if(Mathf.Abs(distance-0.85f)>0.001f || model.transform.localToWorldMatrix!=before)throw new System.Exception("Clearance or model invariant failed");
return new {clearance=distance,modelUnchanged=true,compiling=EditorApplication.isCompiling};
}finally{SceneManager.SetActiveScene(previous);EditorSceneManager.CloseScene(scene,true);}
