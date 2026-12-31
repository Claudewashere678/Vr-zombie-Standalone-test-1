using System.IO;
using UnityEditor;
using UnityEditor.Build;
using UnityEditor.SceneManagement;
using UnityEditor.XR.Management;
using UnityEditor.XR.Management.Metadata;
using UnityEditor.XR.OpenXR.Features;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using UnityEngine.XR.Management;
using UnityEngine.XR.OpenXR;
using UnityEngine.XR.OpenXR.Features.Interactions;
using UnityEngine.XR.OpenXR.Features.MetaQuestSupport;

public static class ProjectBuilder
{
    const string ScenePath = "Assets/Scenes/TestYard.unity";

    [MenuItem("Quiet County/1 Set Up Project")]
    public static void SetUp()
    {
        foreach (var dir in new[] { "Scenes", "Settings", "Materials", "XR" }) Directory.CreateDirectory("Assets/" + dir);
        AssetDatabase.Refresh();
        ConfigurePlayer();
        ConfigureXR();
        ConfigureURP();
        BuildScene();
        AssetDatabase.SaveAssets();
        EditorUserBuildSettings.SwitchActiveBuildTarget(BuildTargetGroup.Android, BuildTarget.Android);
        Debug.Log("Quiet County setup finished.");
    }

    [MenuItem("Quiet County/2 Build APK")]
    public static void BuildApk()
    {
        ConfigureSigning();
        Directory.CreateDirectory("Builds");
        var report = BuildPipeline.BuildPlayer(new[] { ScenePath }, "Builds/QuietCounty.apk", BuildTarget.Android, BuildOptions.None);
        Debug.Log($"Build {report.summary.result}: {report.summary.totalErrors} errors");
        if (Application.isBatchMode && report.summary.result != UnityEditor.Build.Reporting.BuildResult.Succeeded)
            EditorApplication.Exit(1);
    }

    // Signing values come from the cloud build's secrets; nothing is stored in the project.
    static void ConfigureSigning()
    {
        string path = System.Environment.GetEnvironmentVariable("KEYSTORE_PATH");
        string password = System.Environment.GetEnvironmentVariable("KEYSTORE_PASSWORD");
        if (int.TryParse(System.Environment.GetEnvironmentVariable("GITHUB_RUN_NUMBER"), out int run))
            PlayerSettings.Android.bundleVersionCode = run;
        if (string.IsNullOrEmpty(path) || string.IsNullOrEmpty(password)) return;
        PlayerSettings.Android.useCustomKeystore = true;
        PlayerSettings.Android.keystoreName = path;
        PlayerSettings.Android.keystorePass = password;
        PlayerSettings.Android.keyaliasName = "quietcounty";
        PlayerSettings.Android.keyaliasPass = password;
    }

    static void ConfigurePlayer()
    {
        var android = NamedBuildTarget.Android;
        PlayerSettings.productName = "Quiet County";
        PlayerSettings.SetApplicationIdentifier(android, "com.quietcounty.prototype");
        PlayerSettings.SetScriptingBackend(android, ScriptingImplementation.IL2CPP);
        PlayerSettings.Android.targetArchitectures = AndroidArchitecture.ARM64;
        PlayerSettings.Android.minSdkVersion = (AndroidSdkVersions)32;
        PlayerSettings.Android.targetSdkVersion = (AndroidSdkVersions)34;
        PlayerSettings.SetMobileMTRendering(android, true);
        UseNewInputSystem();
        PlayerSettings.SetUseDefaultGraphicsAPIs(BuildTarget.Android, false);
        PlayerSettings.SetGraphicsAPIs(BuildTarget.Android, new[] { GraphicsDeviceType.Vulkan });
        PlayerSettings.colorSpace = ColorSpace.Linear;
        EditorUserBuildSettings.androidBuildSubtarget = MobileTextureSubtarget.ASTC;
    }

    // Takes effect the next time the editor starts, so setup and build run as separate steps.
    static void UseNewInputSystem()
    {
        var settings = new SerializedObject(AssetDatabase.LoadAllAssetsAtPath("ProjectSettings/ProjectSettings.asset")[0]);
        settings.FindProperty("activeInputHandler").intValue = 1;
        settings.ApplyModifiedPropertiesWithoutUndo();
    }

    static void ConfigureXR()
    {
        const BuildTargetGroup group = BuildTargetGroup.Android;
        if (!EditorBuildSettings.TryGetConfigObject(XRGeneralSettings.k_SettingsKey, out XRGeneralSettingsPerBuildTarget all))
        {
            all = ScriptableObject.CreateInstance<XRGeneralSettingsPerBuildTarget>();
            AssetDatabase.CreateAsset(all, "Assets/XR/XRSettings.asset");
            EditorBuildSettings.AddConfigObject(XRGeneralSettings.k_SettingsKey, all, true);
        }
        if (!all.HasSettingsForBuildTarget(group)) all.CreateDefaultSettingsForBuildTarget(group);
        if (!all.HasManagerSettingsForBuildTarget(group)) all.CreateDefaultManagerSettingsForBuildTarget(group);
        XRPackageMetadataStore.AssignLoader(all.ManagerSettingsForBuildTarget(group), "UnityEngine.XR.OpenXR.OpenXRLoader", group);

        FeatureHelpers.RefreshFeatures(group);
        var openXR = OpenXRSettings.GetSettingsForBuildTargetGroup(group);
        openXR.renderMode = OpenXRSettings.RenderMode.SinglePassInstanced;
        openXR.GetFeature<MetaQuestFeature>().enabled = true;
        openXR.GetFeature<OculusTouchControllerProfile>().enabled = true;
        bool metaFound = false;
        foreach (var feature in openXR.GetFeatures())
        {
            if (feature.GetType().Name != "MetaXRFeature") continue;
            feature.enabled = metaFound = true;
            EditorUtility.SetDirty(feature);
        }
        if (!metaFound) Debug.LogWarning("Meta XR OpenXR feature not found. Enable it under Project Settings > XR Plug-in Management > OpenXR.");
        EditorUtility.SetDirty(openXR);
        EditorUtility.SetDirty(all);
    }

    static void ConfigureURP()
    {
        var renderer = ScriptableObject.CreateInstance<UniversalRendererData>();
        AssetDatabase.CreateAsset(renderer, "Assets/Settings/Renderer.asset");
        var urp = UniversalRenderPipelineAsset.Create(renderer);
        urp.msaaSampleCount = 4;
        urp.supportsHDR = false;
        urp.shadowDistance = 0;
        urp.supportsCameraDepthTexture = false;
        urp.supportsCameraOpaqueTexture = false;
        AssetDatabase.CreateAsset(urp, "Assets/Settings/URP.asset");
        GraphicsSettings.defaultRenderPipeline = urp;
        QualitySettings.renderPipeline = urp;
    }

    static void BuildScene()
    {
        var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
        RenderSettings.fog = true;
        RenderSettings.fogMode = FogMode.Linear;
        RenderSettings.fogColor = new Color(0.36f, 0.4f, 0.4f);
        RenderSettings.fogStartDistance = 8;
        RenderSettings.fogEndDistance = 35;
        RenderSettings.ambientMode = AmbientMode.Flat;
        RenderSettings.ambientLight = new Color(0.3f, 0.32f, 0.35f);
        var sun = new GameObject("Sun").AddComponent<Light>();
        sun.type = LightType.Directional;
        sun.intensity = 0.9f;
        sun.transform.rotation = Quaternion.Euler(40, -30, 0);

        // Original textures; the number is how many metres one tile covers.
        var grass = Surface("grass", 3f);
        var asphalt = Surface("asphalt", 4f);
        var concrete = Surface("concrete", 2f);
        var dirt = Surface("dirt", 3f);
        var siding = Surface("siding", 2f);
        var brick = Surface("brick", 2f);
        var shingles = Surface("shingles", 2f);
        var floor = Surface("floorboards", 2f);
        var wood = Surface("crate_wood", 0.8f);

        // Test yard for movement: graybox shapes wearing real surfaces. Not finished buildings.
        Box("Ground", new Vector3(0, -0.1f, 0), new Vector3(40, 0.2f, 40), grass);
        Box("Road", new Vector3(0, 0.005f, -6), new Vector3(40, 0.01f, 6), asphalt);
        Box("Sidewalk", new Vector3(0, 0.01f, -2.2f), new Vector3(40, 0.02f, 1.6f), concrete);
        Box("Dirt path", new Vector3(-9, 0.005f, 8), new Vector3(2, 0.01f, 18), dirt);
        Box("House floor", new Vector3(0, 0.01f, 7), new Vector3(6, 0.02f, 4), floor);
        Box("Back wall", new Vector3(0, 1.4f, 9), new Vector3(6, 2.8f, 0.2f), siding);
        Box("Left wall", new Vector3(-3, 1.4f, 7), new Vector3(0.2f, 2.8f, 4), siding);
        Box("Right wall", new Vector3(3, 1.4f, 7), new Vector3(0.2f, 2.8f, 4), siding);
        Box("Front left", new Vector3(-1.85f, 1.4f, 5), new Vector3(2.5f, 2.8f, 0.2f), siding);
        Box("Front right", new Vector3(1.85f, 1.4f, 5), new Vector3(2.5f, 2.8f, 0.2f), siding);
        Box("Brick wall", new Vector3(8, 1.2f, 5), new Vector3(0.3f, 2.4f, 8), brick);
        Box("Shingle sample", new Vector3(6, 0.5f, 1), new Vector3(2, 1f, 0.2f), shingles);
        Box("Table", new Vector3(1.5f, 0.4f, 8), new Vector3(1.4f, 0.8f, 0.8f), wood);
        for (int i = 0; i < 4; i++) Box("Crate", new Vector3(-7 + i * 1.6f, 0.4f, 1 + i), Vector3.one * 0.8f, wood);

        CreateRig();
        EditorSceneManager.SaveScene(scene, ScenePath);
        EditorBuildSettings.scenes = new[] { new EditorBuildSettingsScene(ScenePath, true) };
    }

    static void CreateRig()
    {
        var root = new GameObject("XR Rig") { layer = 2 }; // Ignore Raycast
        var body = root.AddComponent<CharacterController>();
        body.radius = 0.25f;
        body.height = 1.7f;
        body.skinWidth = 0.03f;
        body.center = new Vector3(0, 0.88f, 0);
        var offset = Child("Camera Offset", root.transform);
        var head = Child("Head", offset);
        head.tag = "MainCamera";
        var cam = head.gameObject.AddComponent<Camera>();
        cam.nearClipPlane = 0.05f;
        cam.farClipPlane = 60;
        cam.clearFlags = CameraClearFlags.SolidColor;
        cam.backgroundColor = RenderSettings.fogColor;
        head.gameObject.AddComponent<AudioListener>();
        var left = Child("Left Hand", offset);
        var right = Child("Right Hand", offset);
        var leftAim = Child("Left Aim", offset);
        var aim = Child("Right Aim", offset);
        var skin = Mat("Hand", new Color(0.55f, 0.4f, 0.32f));
        foreach (var hand in new[] { left, right })
        {
            var visual = Box("Graybox hand", Vector3.zero, new Vector3(0.07f, 0.04f, 0.12f), skin, hand);
            Object.DestroyImmediate(visual.GetComponent<Collider>());
        }
        var line = root.AddComponent<LineRenderer>();
        line.sharedMaterial = Mat("Arc", Color.green, "Universal Render Pipeline/Unlit");
        line.widthMultiplier = 0.015f;

        var rig = root.AddComponent<VRRig>();
        rig.head = head; rig.leftHand = left; rig.rightHand = right; rig.leftAim = leftAim; rig.rightAim = aim;

        var shell = GameObject.CreatePrimitive(PrimitiveType.Sphere);
        shell.name = "Vignette";
        shell.layer = 2;
        Object.DestroyImmediate(shell.GetComponent<Collider>());
        shell.transform.SetParent(head, false);
        shell.transform.localScale = Vector3.one * 4f;
        var shellRenderer = shell.GetComponent<MeshRenderer>();
        shellRenderer.sharedMaterial = Mat("Vignette", Color.black, "QuietCounty/Vignette");
        shellRenderer.shadowCastingMode = ShadowCastingMode.Off;
        var vignette = root.AddComponent<ComfortVignette>();
        vignette.shell = shellRenderer;
        var menu = root.AddComponent<VRMenu>();
        menu.head = head;
        root.AddComponent<MetaQuestPerformance>();
        var walk = root.AddComponent<VRLocomotion>();
        walk.offset = offset; walk.head = head; walk.leftAim = leftAim; walk.rightAim = aim; walk.arc = line;
        walk.vignette = vignette; walk.menu = menu;
    }

    static Transform Child(string name, Transform parent)
    {
        var t = new GameObject(name) { layer = 2 }.transform;
        t.SetParent(parent, false);
        return t;
    }

    static Material Mat(string name, Color color, string shader = "Universal Render Pipeline/Simple Lit")
    {
        var material = new Material(Shader.Find(shader));
        if (material.HasProperty("_BaseColor")) material.color = color;
        AssetDatabase.CreateAsset(material, $"Assets/Materials/{name}.mat");
        return material;
    }

    static readonly System.Collections.Generic.Dictionary<Material, float> tileSizes =
        new System.Collections.Generic.Dictionary<Material, float>();

    static Material Surface(string name, float metresPerTile)
    {
        string path = $"Assets/Art/Textures/{name}.png";
        var importer = (TextureImporter)AssetImporter.GetAtPath(path);
        importer.wrapMode = TextureWrapMode.Repeat;
        importer.mipmapEnabled = true;
        importer.filterMode = FilterMode.Trilinear;
        importer.anisoLevel = 4;
        importer.SetPlatformTextureSettings(new TextureImporterPlatformSettings
        {
            name = "Android", overridden = true, maxTextureSize = 512, format = TextureImporterFormat.ASTC_6x6
        });
        importer.SaveAndReimport();
        var material = Mat(name, Color.white);
        material.SetTexture("_BaseMap", AssetDatabase.LoadAssetAtPath<Texture2D>(path));
        tileSizes[material] = metresPerTile;
        return material;
    }

    // Cube mesh whose UVs are in metres, so textures keep their real size on any box.
    static Mesh TiledCube(Mesh source, Vector3 size, float metresPerTile, string name)
    {
        var mesh = Object.Instantiate(source);
        var vertices = mesh.vertices;
        var normals = mesh.normals;
        var uv = new Vector2[vertices.Length];
        for (int i = 0; i < vertices.Length; i++)
        {
            Vector3 p = Vector3.Scale(vertices[i], size), n = normals[i];
            Vector2 metres = Mathf.Abs(n.y) > 0.5f ? new Vector2(p.x, p.z)
                : Mathf.Abs(n.x) > 0.5f ? new Vector2(p.z, p.y) : new Vector2(p.x, p.y);
            uv[i] = metres / metresPerTile;
        }
        mesh.uv = uv;
        Directory.CreateDirectory("Assets/Meshes");
        AssetDatabase.Refresh();
        AssetDatabase.CreateAsset(mesh, AssetDatabase.GenerateUniqueAssetPath($"Assets/Meshes/{name}.asset"));
        return mesh;
    }

    static GameObject Box(string name, Vector3 position, Vector3 size, Material material, Transform parent = null)
    {
        var box = GameObject.CreatePrimitive(PrimitiveType.Cube);
        box.name = name;
        box.transform.SetParent(parent, false);
        box.transform.localPosition = position;
        box.transform.localScale = size;
        box.GetComponent<Renderer>().sharedMaterial = material;
        if (tileSizes.TryGetValue(material, out float metres))
        {
            var filter = box.GetComponent<MeshFilter>();
            filter.sharedMesh = TiledCube(filter.sharedMesh, size, metres, name);
        }
        box.isStatic = parent == null;
        return box;
    }
}
