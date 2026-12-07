using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

public static class VRMinimalTestBuilder
{
    public const string ScenePath = "Assets/Scenes/VR_MinimalTest.unity";

    [MenuItem("Tools/Digital Twin/VR Test/Open minimal test scene")]
    public static void Open()
    {
        if (EditorApplication.isPlayingOrWillChangePlaymode) return;
        if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;
        EditorSceneManager.OpenScene(ScenePath, OpenSceneMode.Single);
    }

    public static string Create()
    {
        if (EditorApplication.isPlayingOrWillChangePlaymode) throw new System.InvalidOperationException("Stop Play first.");
        if (AssetDatabase.LoadAssetAtPath<SceneAsset>(ScenePath) != null) return ScenePath;
        var previous = SceneManager.GetActiveScene();
        var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Additive);
        try
        {
            SceneManager.SetActiveScene(scene);
            var root = new GameObject("Independent VR test");
            var test = root.AddComponent<VRMinimalTest>();
            var camera = new GameObject("Main Camera", typeof(Camera), typeof(AudioListener)).GetComponent<Camera>();
            camera.tag = "MainCamera";
            camera.transform.SetParent(root.transform);
            camera.transform.localPosition = new Vector3(0f, 1.6f, 0f);
            camera.clearFlags = CameraClearFlags.SolidColor;
            camera.backgroundColor = new Color(0.16f, 0.22f, 0.3f);
            camera.nearClipPlane = 0.05f;
            camera.farClipPlane = 50f;
            camera.orthographic = false;
            XRCameraPresentation.ConfigurePose(camera);
            test.eye = camera;
            if (!AssetDatabase.IsValidFolder("Assets/VR/MinimalTest")) AssetDatabase.CreateFolder("Assets/VR", "MinimalTest");
            var shader = Shader.Find("Unlit/Color");
            if (shader == null) throw new System.InvalidOperationException("Unlit/Color shader missing.");
            GameObject Box(string name, Vector3 position, Vector3 scale, Color color)
            {
                var material = new Material(shader) { color = color };
                AssetDatabase.CreateAsset(material, "Assets/VR/MinimalTest/" + name + ".mat");
                var box = GameObject.CreatePrimitive(PrimitiveType.Cube);
                box.name = name;
                box.transform.position = position;
                box.transform.localScale = scale;
                box.GetComponent<Renderer>().sharedMaterial = material;
                return box;
            }
            test.rotatingCube = Box("Red rotating cube", new Vector3(0, 1.5f, 2.5f), Vector3.one * 0.5f, Color.red).transform;
            Box("Green left marker", new Vector3(-1.2f, 1.5f, 2.5f), Vector3.one * 0.35f, Color.green);
            Box("Blue right marker", new Vector3(1.2f, 1.5f, 2.5f), Vector3.one * 0.35f, Color.blue);
            Box("Gray floor", new Vector3(0, -0.05f, 0), new Vector3(12, 0.1f, 12), Color.gray);
            EditorSceneManager.SaveScene(scene, ScenePath);
        }
        finally
        {
            SceneManager.SetActiveScene(previous);
            EditorSceneManager.CloseScene(scene, true);
        }
        return ScenePath;
    }
}
