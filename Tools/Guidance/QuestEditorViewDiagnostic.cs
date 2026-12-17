using UnityEngine;
using UnityEditor;
using System.Linq;
var views=Resources.FindObjectsOfTypeAll<EditorWindow>().Where(w=>w.GetType().FullName=="UnityEditor.GameView").ToArray();
return new {focusedWindow=EditorWindow.focusedWindow?.GetType().FullName,views=views.Select(v=>EditorJsonUtility.ToJson(v)).ToArray()};
