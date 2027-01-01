#if UNITY_EDITOR
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

public static class LastZoneSceneBuilder
{
    [MenuItem("LAST-ZONE/Build Starter Arena Scene")]
    public static void BuildScene()
    {
        if (!AssetDatabase.IsValidFolder("Assets/Scenes"))
            AssetDatabase.CreateFolder("Assets", "Scenes");

        var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
        var root = new GameObject("LAST-ZONE Game");
        root.AddComponent<LastZoneBootstrap>();
        EditorSceneManager.SaveScene(scene, "Assets/Scenes/LastZoneArena.unity");
        EditorBuildSettings.scenes = new[]
        {
            new EditorBuildSettingsScene("Assets/Scenes/LastZoneArena.unity", true)
        };
        Debug.Log("LAST-ZONE starter arena scene created.");
    }
}
#endif
