using UnityEngine;
using UnityEditor;
var source=Resources.Load<Material>("Guidance/GuidanceUnlit");
if(source==null || source.shader==null || !source.HasProperty("_BaseColor"))throw new System.Exception("Guidance material invalid");
var clone=new Material(source);
try{clone.SetColor("_BaseColor",Color.green);return new {load=true,clone=clone.shader==source.shader,color=clone.GetColor("_BaseColor")==Color.green,compiling=EditorApplication.isCompiling,playing=EditorApplication.isPlaying};}
finally{Object.DestroyImmediate(clone);}
