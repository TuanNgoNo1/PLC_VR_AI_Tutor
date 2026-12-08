using UnityEngine;
public sealed class XRM1Config : ScriptableObject
{
 public GameObject rigPrefab;
 [Min(0f)] public float viewingDistanceBack = 0.3f;
 [Tooltip("Sy_scene: chiều cao mắt người học tính từ mặt sàn hiển thị.")]
 [Min(0.5f)] public float syEyeHeight = 1.6f;
 [Tooltip("Sy_scene: khoảng cách (m) từ mắt tới mặt trước bàn nối dây.")]
 [Min(0.15f)] public float syBoardFrontDistance = 1f;
}
