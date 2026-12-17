using UnityEngine;
using UnityEditor;
if(EditorApplication.isPlayingOrWillChangePlaymode)throw new System.Exception("Stop Play before creating material");
const string path="Assets/VR/Guidance/Resources/Guidance/GuidanceUnlit.mat";
var material=AssetDatabase.LoadAssetAtPath<Material>(path);
if(material==null){
var shader=Shader.Find("Universal Render Pipeline/Unlit");
if(shader==null)throw new System.Exception("URP Unlit shader missing in Editor");
material=new Material(shader);material.SetColor("_BaseColor",Color.white);material.enableInstancing=true;
AssetDatabase.CreateAsset(material,path);AssetDatabase.SaveAssetIfDirty(material);
}
return new {path,shader=material.shader.name,dependencies=AssetDatabase.GetDependencies(path)};
