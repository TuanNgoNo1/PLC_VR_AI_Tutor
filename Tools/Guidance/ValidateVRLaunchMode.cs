using UnityEngine;
int passed=0;
void Check(bool expected,bool editor,RuntimePlatform platform,bool pref,params string[] args){if(VRLaunchMode.Resolve(editor,platform,pref,args)!=expected)throw new System.Exception("Launch policy mismatch");passed++;}
Check(true,false,RuntimePlatform.WindowsPlayer,false);
Check(true,false,RuntimePlatform.WindowsPlayer,true);
Check(false,false,RuntimePlatform.WindowsPlayer,true,"-desktop");
Check(true,false,RuntimePlatform.Android,false);
Check(false,false,RuntimePlatform.WebGLPlayer,false);
Check(false,true,RuntimePlatform.WindowsEditor,false);
Check(true,true,RuntimePlatform.WindowsEditor,true);
Check(true,true,RuntimePlatform.WindowsEditor,false,"-vr");
Check(false,true,RuntimePlatform.WindowsEditor,true,"-vr","-desktop");
return new {passed,playing=UnityEditor.EditorApplication.isPlaying,compiling=UnityEditor.EditorApplication.isCompiling};
