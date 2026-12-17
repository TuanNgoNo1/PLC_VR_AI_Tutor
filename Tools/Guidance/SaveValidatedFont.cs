using UnityEngine;
using UnityEditor;
using TMPro;
using System.Linq;
var font=AssetDatabase.LoadAssetAtPath<TMP_FontAsset>("Assets/TextMesh Pro/Resources/Fonts & Materials/LiberationSans SDF - Fallback.asset");
foreach(var atlas in font.atlasTextures){if(atlas==null)throw new System.Exception("Null atlas");if(!AssetDatabase.Contains(atlas))AssetDatabase.AddObjectToAsset(atlas,font);EditorUtility.SetDirty(atlas);}
EditorUtility.SetDirty(font);AssetDatabase.SaveAssetIfDirty(font);
return new { playing=EditorApplication.isPlaying, compiling=EditorApplication.isCompiling, dirty=UnityEngine.SceneManagement.SceneManager.GetActiveScene().isDirty, atlases=font.atlasTextures.Length, inputReady=UnityEngine.InputSystem.InputSystem.settings!=null };
