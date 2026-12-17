using UnityEngine;
using UnityEditor;
using TMPro;
using System.Linq;
var font=AssetDatabase.LoadAssetAtPath<TMP_FontAsset>("Assets/TextMesh Pro/Resources/Fonts & Materials/LiberationSans SDF - Fallback.asset");
font.ClearFontAssetData();
string sample="Chào mừng đến với phòng thực hành. Hướng dẫn nối dây, kiểm tra, số vòng, số độ. Bỏ qua hướng dẫn. Quay lại. Làm lại.";
bool added=font.TryAddCharacters(sample,out string missing);
foreach(var atlas in font.atlasTextures) { if(atlas==null)throw new System.Exception("Missing atlas after rebuild"); if(!AssetDatabase.Contains(atlas))AssetDatabase.AddObjectToAsset(atlas,font); EditorUtility.SetDirty(atlas); }
EditorUtility.SetDirty(font); AssetDatabase.SaveAssetIfDirty(font);
return new { added, missing, atlases=font.atlasTextures.Select(t=>t.width).ToArray() };
