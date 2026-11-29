using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

// Menu: Tools > Career Fair > Create Everything
// Creates the render pipeline, the materials and the Main scene, and adds the scene to the build list.
// It is safe to run it again: everything is rebuilt.
public static class CareerFairSetup
{
    private const string SettingsFolder = "Assets/Settings";
    private const string MaterialsFolder = "Assets/Resources/Materials";
    private const string ScenePath = "Assets/Scenes/Main.unity";

    [MenuItem("Tools/Career Fair/Create Everything")]
    public static void CreateEverything()
    {
        EnsureFolder("Assets", "Settings");
        EnsureFolder("Assets", "Resources");
        EnsureFolder("Assets/Resources", "Materials");
        EnsureFolder("Assets", "Scenes");

        CreatePipeline();
        CreateMaterial("Lit", "Universal Render Pipeline/Lit");
        CreateMaterial("TerrainLit", "Universal Render Pipeline/Terrain/Lit");
        CreateMaterial("Unlit", "Universal Render Pipeline/Unlit");
        AssetDatabase.SaveAssets();

        CreateScene();

        PlayerSettings.companyName = "SagiAdi";
        PlayerSettings.productName = "Career Fair 3D";
        AssetDatabase.SaveAssets();
        Debug.Log("Career Fair 3D is ready. The Main scene is open: press Play.");
    }

    private static void CreatePipeline()
    {
        var rendererData = ScriptableObject.CreateInstance<UniversalRendererData>();
        AssetDatabase.CreateAsset(rendererData, SettingsFolder + "/UniversalRenderer.asset");

        UniversalRenderPipelineAsset pipeline = UniversalRenderPipelineAsset.Create(rendererData);
        AssetDatabase.CreateAsset(pipeline, SettingsFolder + "/UniversalRP.asset");

        GraphicsSettings.defaultRenderPipeline = pipeline;
        int originalLevel = QualitySettings.GetQualityLevel();
        for (int level = 0; level < QualitySettings.names.Length; level++)
        {
            QualitySettings.SetQualityLevel(level, false);
            QualitySettings.renderPipeline = pipeline;
        }

        QualitySettings.SetQualityLevel(originalLevel, false);
    }

    private static void CreateMaterial(string name, string shaderName)
    {
        Shader shader = Shader.Find(shaderName);
        if (shader == null)
        {
            throw new System.InvalidOperationException("Shader not found: " + shaderName);
        }

        string path = MaterialsFolder + "/" + name + ".mat";
        AssetDatabase.DeleteAsset(path);
        AssetDatabase.CreateAsset(new Material(shader), path);
    }

    private static void CreateScene()
    {
        var scene = EditorSceneManager.NewScene(NewSceneSetup.DefaultGameObjects, NewSceneMode.Single);

        Camera camera = Camera.main;
        camera.clearFlags = CameraClearFlags.Skybox;
        camera.transform.position = new Vector3(0f, 10f, -10f);
        camera.farClipPlane = 400f;

        new GameObject("Game").AddComponent<GameBootstrap>();

        EditorSceneManager.SaveScene(scene, ScenePath);
        EditorBuildSettings.scenes = new[] { new EditorBuildSettingsScene(ScenePath, true) };
    }

    private static void EnsureFolder(string parent, string name)
    {
        if (!AssetDatabase.IsValidFolder(parent + "/" + name))
        {
            AssetDatabase.CreateFolder(parent, name);
        }
    }
}
