#if UNITY_EDITOR
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

[InitializeOnLoad]
public static class BootstrapSetup
{
    static BootstrapSetup()
    {
        EditorApplication.delayCall += EnsureBootstrap;
    }

    static void EnsureBootstrap()
    {
        if (EditorApplication.isPlayingOrWillChangePlaymode) return;
        if (Object.FindObjectOfType<GameBootstrap>() != null) return;
        var go = new GameObject("Bootstrap");
        go.AddComponent<GameBootstrap>();
        EditorSceneManager.MarkSceneDirty(EditorSceneManager.GetActiveScene());
    }
}
#endif
