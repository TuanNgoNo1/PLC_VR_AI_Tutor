using UnityEngine;

public static class VRPanelClearance
{
    // Keep modal panels on the user's side of the board, without moving any model.
    public static float Distance(Camera eye, Vector3 forward, float preferred = 1.3f, float clearance = 0.15f)
    {
        float nearest = preferred + clearance;
        foreach (var root in eye.gameObject.scene.GetRootGameObjects())
        foreach (var transform in root.GetComponentsInChildren<Transform>(true))
        {
            if (transform.name != "3D_Thay_Tien_1") continue;
            foreach (var mesh in transform.GetComponentsInChildren<MeshRenderer>(true))
            {
                var b = mesh.bounds;
                float radius = Vector3.Dot(b.extents, new Vector3(Mathf.Abs(forward.x), Mathf.Abs(forward.y), Mathf.Abs(forward.z)));
                nearest = Mathf.Min(nearest, Vector3.Dot(b.center - eye.transform.position, forward) - radius);
            }
        }
        return Mathf.Clamp(nearest - clearance, 0.3f, preferred);
    }
}
