if (UnityEngine.SceneManagement.SceneManager.GetActiveScene().isDirty)
    throw new System.InvalidOperationException();

VRMinimalTestBuilder.Open();

var gameViewType = typeof(UnityEditor.Editor).Assembly.GetType("UnityEditor.GameView");
if (gameViewType != null)
{
    UnityEditor.EditorWindow.GetWindow(gameViewType, false, null, true);
}

UnityEditor.EditorApplication.delayCall += () =>
{
    UnityEditor.EditorApplication.isPlaying = true;
};
