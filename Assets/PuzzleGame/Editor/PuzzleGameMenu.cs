using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

// Menu: Tools > Puzzle Game > Build Level
// Click korle scene-e camera, light, GameManager shob toiri hoy ar level 1 scene-e dekha jay.
public static class PuzzleGameMenu
{
    [MenuItem("Tools/Puzzle Game/Build Level")]
    public static void BuildLevel()
    {
        // Purono thakle muche notun kore banay
        var old = GameObject.Find("GameManager");
        if (old != null) Undo.DestroyObjectImmediate(old);

        // Camera
        Camera cam = Camera.main;
        if (cam == null)
        {
            var camGo = new GameObject("Main Camera");
            camGo.tag = "MainCamera";
            cam = camGo.AddComponent<Camera>();
            camGo.AddComponent<AudioListener>();
            Undo.RegisterCreatedObjectUndo(camGo, "Build Level");
        }
        if (cam.GetComponent<CameraRig>() == null) Undo.AddComponent<CameraRig>(cam.gameObject);

        // Light
        if (GameObject.Find("Directional Light") == null)
        {
            var lightGo = new GameObject("Directional Light");
            var light = lightGo.AddComponent<Light>();
            light.type = LightType.Directional;
            light.intensity = 1.1f;
            lightGo.transform.rotation = Quaternion.Euler(50f, -30f, 0f);
            Undo.RegisterCreatedObjectUndo(lightGo, "Build Level");
        }

        // GameManager + level
        var go = new GameObject("GameManager");
        go.transform.position = Vector3.zero;
        var gm = go.AddComponent<GameManager>();
        Undo.RegisterCreatedObjectUndo(go, "Build Level");
        gm.BuildPreview();

        Selection.activeGameObject = go;
        if (SceneView.lastActiveSceneView != null) SceneView.lastActiveSceneView.FrameSelected();
        EditorSceneManager.MarkSceneDirty(EditorSceneManager.GetActiveScene());

        EditorUtility.DisplayDialog("Puzzle Game",
            "Level toiri hoyeche!\n\n1) Ctrl+S diye scene save koro\n2) Play chapo", "OK");
    }
}
