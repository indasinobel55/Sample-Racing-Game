#if UNITY_EDITOR
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering.Universal;
using UnityEngine.UI;
using TMPro;

public static class DriveRushSetupMenu
{
    private const string MenuRoot = "DriveRush/";

    [MenuItem(MenuRoot + "Build Racing Sample Scene")]
    public static void BuildRacingSampleScene()
    {
        if (!EditorUtility.DisplayDialog(
                "Build Racing Sample",
                "This creates a new racing scene with a structured circuit, BMW vehicle placeholder, race systems, and mobile-ready graphics.\n\nContinue?",
                "Build",
                "Cancel"))
        {
            return;
        }

        var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
        CreateMaterials(out Material road, out Material grass, out Material barrier, out Material startLine, out Material carPaint);

        CreateLighting();
        CreateManagers(out CircuitTrackBuilder trackBuilder, road, grass, barrier, startLine);
        GameObject bmw = CreateBMWVehicle(carPaint);
        CreateCamera(bmw.transform);
        CreateHUD();
        CreateMobileTouchUI(bmw);

        trackBuilder.BuildTrack();

        if (trackBuilder.SpawnPoint != null)
        {
            bmw.transform.SetPositionAndRotation(
                trackBuilder.SpawnPoint.position,
                trackBuilder.SpawnPoint.rotation
            );
        }

        string scenePath = "Assets/_Project/Scenes/RacingCircuit.unity";
        EnsureFolder("Assets/_Project/Scenes");
        EditorSceneManager.SaveScene(scene, scenePath);
        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();

        EditorUtility.DisplayDialog(
            "Racing Sample Ready",
            "Scene saved to Assets/_Project/Scenes/RacingCircuit.unity\n\n" +
            "Next steps:\n" +
            "1. Import a BMW model into Assets/_Project/Models\n" +
            "2. Replace the placeholder body on the BMW_M3 object\n" +
            "3. Assign wheel meshes to BMWVehicleController\n" +
            "4. Switch platform to Android and press Play",
            "OK");
    }

    [MenuItem(MenuRoot + "Add Racing Scene To Build Settings")]
    public static void AddRacingSceneToBuildSettings()
    {
        string scenePath = "Assets/_Project/Scenes/RacingCircuit.unity";
        if (!System.IO.File.Exists(scenePath))
        {
            EditorUtility.DisplayDialog("Scene Missing", "Run 'Build Racing Sample Scene' first.", "OK");
            return;
        }

        var scenes = new System.Collections.Generic.List<EditorBuildSettingsScene>(EditorBuildSettings.scenes);
        foreach (EditorBuildSettingsScene scene in scenes)
        {
            if (scene.path == scenePath)
            {
                EditorUtility.DisplayDialog("Build Settings", "RacingCircuit is already in Build Settings.", "OK");
                return;
            }
        }

        scenes.Add(new EditorBuildSettingsScene(scenePath, true));
        EditorBuildSettings.scenes = scenes.ToArray();
        EditorUtility.DisplayDialog("Build Settings", "RacingCircuit added to Build Settings.", "OK");
    }

    [MenuItem(MenuRoot + "Configure Android Build Settings")]
    public static void ConfigureAndroidBuild()
    {
        PlayerSettings.SetScriptingBackend(BuildTargetGroup.Android, ScriptingImplementation.IL2CPP);
        PlayerSettings.Android.targetArchitectures = AndroidArchitecture.ARM64;
        PlayerSettings.SetGraphicsAPIs(BuildTarget.Android, new[] { UnityEngine.Rendering.GraphicsDeviceType.Vulkan, UnityEngine.Rendering.GraphicsDeviceType.OpenGLES3 });
        EditorUtility.DisplayDialog(
            "Android Ready",
            "Applied IL2CPP, ARM64, and Vulkan/OpenGLES3.\n\nSwitch platform via File > Build Profiles > Android.",
            "OK");
    }

    [MenuItem(MenuRoot + "Create Default Circuit Asset")]
    public static void CreateDefaultCircuitAsset()
    {
        EnsureFolder("Assets/_Project/Settings");
        string path = "Assets/_Project/Settings/CoastalCircuit.asset";

        if (AssetDatabase.LoadAssetAtPath<CircuitDefinition>(path) != null)
        {
            EditorUtility.DisplayDialog("Circuit Exists", "CoastalCircuit.asset already exists.", "OK");
            Selection.activeObject = AssetDatabase.LoadAssetAtPath<CircuitDefinition>(path);
            return;
        }

        CircuitDefinition circuit = ScriptableObject.CreateInstance<CircuitDefinition>();
        AssetDatabase.CreateAsset(circuit, path);
        AssetDatabase.SaveAssets();
        Selection.activeObject = circuit;
    }

    private static void CreateLighting()
    {
        GameObject sun = new GameObject("Directional Light");
        Light light = sun.AddComponent<Light>();
        light.type = LightType.Directional;
        light.intensity = 1.35f;
        light.color = new Color(1f, 0.96f, 0.88f);
        light.shadows = LightShadows.Soft;
        sun.transform.rotation = Quaternion.Euler(42f, -35f, 0f);

        RenderSettings.sun = light;
    }

    private static void CreateManagers(
        out CircuitTrackBuilder trackBuilder,
        Material road,
        Material grass,
        Material barrier,
        Material startLine)
    {
        GameObject managers = new GameObject("_RaceSystems");
        managers.AddComponent<GameManager>();
        RaceManager raceManager = managers.AddComponent<RaceManager>();

        GameObject trackRoot = new GameObject("CoastalCircuit");
        trackBuilder = trackRoot.AddComponent<CircuitTrackBuilder>();

        CircuitDefinition circuit = LoadOrCreateCircuit();
        SerializedObject trackSO = new SerializedObject(trackBuilder);
        trackSO.FindProperty("circuit").objectReferenceValue = circuit;
        trackSO.FindProperty("roadMaterial").objectReferenceValue = road;
        trackSO.FindProperty("grassMaterial").objectReferenceValue = grass;
        trackSO.FindProperty("barrierMaterial").objectReferenceValue = barrier;
        trackSO.FindProperty("startLineMaterial").objectReferenceValue = startLine;
        trackSO.FindProperty("checkpointCount").intValue = 4;
        trackSO.ApplyModifiedPropertiesWithoutUndo();

        GameObject spawn = new GameObject("SpawnPoint");
        spawn.transform.SetParent(trackRoot.transform, false);
        trackSO = new SerializedObject(trackBuilder);
        trackSO.FindProperty("spawnPoint").objectReferenceValue = spawn.transform;
        trackSO.ApplyModifiedPropertiesWithoutUndo();

        SerializedObject raceSO = new SerializedObject(raceManager);
        raceSO.FindProperty("totalLaps").intValue = 3;
        raceSO.FindProperty("spawnPoint").objectReferenceValue = spawn.transform;
        raceSO.ApplyModifiedPropertiesWithoutUndo();

        GameObject graphics = new GameObject("_GraphicsBootstrap");
        PlatformGraphicsBootstrap bootstrap = graphics.AddComponent<PlatformGraphicsBootstrap>();
        SerializedObject graphicsSO = new SerializedObject(bootstrap);
        graphicsSO.FindProperty("pcPipeline").objectReferenceValue =
            AssetDatabase.LoadAssetAtPath<UniversalRenderPipelineAsset>("Assets/Settings/PC_RPAsset.asset");
        graphicsSO.FindProperty("mobilePipeline").objectReferenceValue =
            AssetDatabase.LoadAssetAtPath<UniversalRenderPipelineAsset>("Assets/Settings/Mobile_RPAsset.asset");
        graphicsSO.FindProperty("highQualityVolume").objectReferenceValue =
            AssetDatabase.LoadAssetAtPath<UnityEngine.Rendering.VolumeProfile>("Assets/Settings/SampleSceneProfile.asset");
        graphicsSO.FindProperty("mobileVolume").objectReferenceValue =
            AssetDatabase.LoadAssetAtPath<UnityEngine.Rendering.VolumeProfile>("Assets/Settings/SampleSceneProfile.asset");
        graphicsSO.ApplyModifiedPropertiesWithoutUndo();

        GameObject volumeGO = new GameObject("Global Volume");
        UnityEngine.Rendering.Volume volume = volumeGO.AddComponent<UnityEngine.Rendering.Volume>();
        volume.isGlobal = true;
        volume.sharedProfile = AssetDatabase.LoadAssetAtPath<UnityEngine.Rendering.VolumeProfile>(
            "Assets/Settings/SampleSceneProfile.asset");
    }

    private static GameObject CreateBMWVehicle(Material carPaint)
    {
        GameObject root = new GameObject("BMW_M3");
        root.tag = "Player";
        root.transform.position = new Vector3(0f, 1f, 0f);

        Rigidbody rb = root.AddComponent<Rigidbody>();
        rb.mass = 1450f;
        rb.interpolation = RigidbodyInterpolation.Interpolate;

        BoxCollider bodyCollider = root.AddComponent<BoxCollider>();
        bodyCollider.center = new Vector3(0f, 0.35f, 0f);
        bodyCollider.size = new Vector3(1.9f, 0.7f, 4.4f);

        GameObject body = GameObject.CreatePrimitive(PrimitiveType.Cube);
        body.name = "Body_Placeholder";
        body.transform.SetParent(root.transform, false);
        body.transform.localPosition = new Vector3(0f, 0.35f, 0f);
        body.transform.localScale = new Vector3(1.85f, 0.55f, 4.2f);
        Object.DestroyImmediate(body.GetComponent<Collider>());
        body.GetComponent<Renderer>().sharedMaterial = carPaint;

        GameObject com = new GameObject("CenterOfMass");
        com.transform.SetParent(root.transform, false);
        com.transform.localPosition = new Vector3(0f, -0.35f, 0.1f);

        Transform fl = CreateWheel(root.transform, "Wheel_FL", new Vector3(-0.85f, 0.2f, 1.35f));
        Transform fr = CreateWheel(root.transform, "Wheel_FR", new Vector3(0.85f, 0.2f, 1.35f));
        Transform rl = CreateWheel(root.transform, "Wheel_RL", new Vector3(-0.85f, 0.2f, -1.35f));
        Transform rr = CreateWheel(root.transform, "Wheel_RR", new Vector3(0.85f, 0.2f, -1.35f));

        BMWVehicleController vehicle = root.AddComponent<BMWVehicleController>();
        root.AddComponent<VehicleInputHandler>();

        SerializedObject vehicleSO = new SerializedObject(vehicle);
        vehicleSO.FindProperty("frontLeftWheel").objectReferenceValue = fl.GetComponent<WheelCollider>();
        vehicleSO.FindProperty("frontRightWheel").objectReferenceValue = fr.GetComponent<WheelCollider>();
        vehicleSO.FindProperty("rearLeftWheel").objectReferenceValue = rl.GetComponent<WheelCollider>();
        vehicleSO.FindProperty("rearRightWheel").objectReferenceValue = rr.GetComponent<WheelCollider>();
        vehicleSO.FindProperty("frontLeftVisual").objectReferenceValue = fl.Find("Visual");
        vehicleSO.FindProperty("frontRightVisual").objectReferenceValue = fr.Find("Visual");
        vehicleSO.FindProperty("rearLeftVisual").objectReferenceValue = rl.Find("Visual");
        vehicleSO.FindProperty("rearRightVisual").objectReferenceValue = rr.Find("Visual");
        vehicleSO.FindProperty("centerOfMass").objectReferenceValue = com.transform;
        vehicleSO.ApplyModifiedPropertiesWithoutUndo();

        return root;
    }

    private static Transform CreateWheel(Transform parent, string name, Vector3 localPosition)
    {
        GameObject wheelRoot = new GameObject(name);
        wheelRoot.transform.SetParent(parent, false);
        wheelRoot.transform.localPosition = localPosition;

        WheelCollider collider = wheelRoot.AddComponent<WheelCollider>();

        GameObject visual = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
        visual.name = "Visual";
        visual.transform.SetParent(wheelRoot.transform, false);
        visual.transform.localRotation = Quaternion.Euler(0f, 0f, 90f);
        visual.transform.localScale = new Vector3(0.72f, 0.18f, 0.72f);
        Object.DestroyImmediate(visual.GetComponent<Collider>());

        return wheelRoot.transform;
    }

    private static void CreateCamera(Transform target)
    {
        GameObject cameraGO = new GameObject("Main Camera");
        cameraGO.tag = "MainCamera";
        Camera cam = cameraGO.AddComponent<Camera>();
        cam.nearClipPlane = 0.2f;
        cam.farClipPlane = 800f;
        cameraGO.AddComponent<AudioListener>();

        RacingCameraController follow = cameraGO.AddComponent<RacingCameraController>();
        SerializedObject so = new SerializedObject(follow);
        so.FindProperty("target").objectReferenceValue = target;
        so.ApplyModifiedPropertiesWithoutUndo();

        cameraGO.transform.position = target.position + new Vector3(0f, 3.2f, -7.5f);
    }

    private static void CreateHUD()
    {
        GameObject canvasGO = new GameObject("Canvas");
        Canvas canvas = canvasGO.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvasGO.AddComponent<CanvasScaler>().uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        canvasGO.AddComponent<GraphicRaycaster>();

        HUDController hud = canvasGO.AddComponent<HUDController>();
        SerializedObject hudSO = new SerializedObject(hud);

        hudSO.FindProperty("speedText").objectReferenceValue = CreateHudText(canvasGO.transform, "SpeedText", new Vector2(20f, -20f), TextAnchor.UpperLeft, 42);
        hudSO.FindProperty("lapText").objectReferenceValue = CreateHudText(canvasGO.transform, "LapText", new Vector2(-20f, -20f), TextAnchor.UpperRight, 34);
        hudSO.FindProperty("lapTimeText").objectReferenceValue = CreateHudText(canvasGO.transform, "LapTimeText", new Vector2(-20f, -70f), TextAnchor.UpperRight, 28);
        hudSO.FindProperty("bestLapText").objectReferenceValue = CreateHudText(canvasGO.transform, "BestLapText", new Vector2(-20f, -110f), TextAnchor.UpperRight, 24);
        hudSO.FindProperty("statusText").objectReferenceValue = CreateHudText(canvasGO.transform, "StatusText", new Vector2(0f, -180f), TextAnchor.UpperCenter, 30);
        hudSO.ApplyModifiedPropertiesWithoutUndo();

        GameObject eventSystem = new GameObject("EventSystem");
        eventSystem.AddComponent<UnityEngine.EventSystems.EventSystem>();
        eventSystem.AddComponent<UnityEngine.InputSystem.UI.InputSystemUIInputModule>();
    }

    private static TextMeshProUGUI CreateHudText(
        Transform parent,
        string name,
        Vector2 anchoredPosition,
        TextAnchor anchor,
        float fontSize)
    {
        GameObject textGO = new GameObject(name);
        textGO.transform.SetParent(parent, false);
        TextMeshProUGUI text = textGO.AddComponent<TextMeshProUGUI>();
        text.text = name;
        text.fontSize = fontSize;
        text.color = Color.white;
        text.alignment = anchor == TextAnchor.UpperLeft ? TextAlignmentOptions.TopLeft :
            anchor == TextAnchor.UpperRight ? TextAlignmentOptions.TopRight :
            TextAlignmentOptions.Top;

        RectTransform rect = text.GetComponent<RectTransform>();
        rect.anchorMin = anchor == TextAnchor.UpperCenter ? new Vector2(0.5f, 1f) :
            anchor == TextAnchor.UpperRight ? new Vector2(1f, 1f) : new Vector2(0f, 1f);
        rect.anchorMax = rect.anchorMin;
        rect.pivot = rect.anchorMin;
        rect.anchoredPosition = anchoredPosition;
        rect.sizeDelta = new Vector2(420f, 60f);
        return text;
    }

    private static void CreateMobileTouchUI(GameObject bmw)
    {
        Canvas canvas = Object.FindFirstObjectByType<Canvas>();
        if (canvas == null) return;

        VehicleInputHandler input = bmw.GetComponent<VehicleInputHandler>();

        CreateTouchButton(canvas.transform, "AccelerateButton", new Vector2(-140f, 120f), "GAS", () => input.OnAccelerate(true), () => input.OnAccelerate(false));
        CreateTouchButton(canvas.transform, "BrakeButton", new Vector2(-280f, 120f), "BRAKE", () => input.OnBrake(true), () => input.OnBrake(false));
        CreateTouchButton(canvas.transform, "SteerLeftButton", new Vector2(140f, 120f), "<", () => input.OnSteerLeft(true), () => input.OnSteerLeft(false));
        CreateTouchButton(canvas.transform, "SteerRightButton", new Vector2(280f, 120f), ">", () => input.OnSteerRight(true), () => input.OnSteerRight(false));
    }

    private static void CreateTouchButton(
        Transform parent,
        string name,
        Vector2 anchoredPosition,
        string label,
        UnityEngine.Events.UnityAction onDown,
        UnityEngine.Events.UnityAction onUp)
    {
        GameObject buttonGO = new GameObject(name);
        buttonGO.transform.SetParent(parent, false);
        Image image = buttonGO.AddComponent<Image>();
        image.color = new Color(1f, 1f, 1f, 0.18f);

        Button button = buttonGO.AddComponent<Button>();
        var trigger = buttonGO.AddComponent<UnityEngine.EventSystems.EventTrigger>();

        AddTrigger(trigger, UnityEngine.EventSystems.EventTriggerType.PointerDown, onDown);
        AddTrigger(trigger, UnityEngine.EventSystems.EventTriggerType.PointerUp, onUp);

        RectTransform rect = buttonGO.GetComponent<RectTransform>();
        rect.anchorMin = new Vector2(0.5f, 0f);
        rect.anchorMax = new Vector2(0.5f, 0f);
        rect.pivot = new Vector2(0.5f, 0f);
        rect.anchoredPosition = anchoredPosition;
        rect.sizeDelta = new Vector2(120f, 120f);

        GameObject labelGO = new GameObject("Label");
        labelGO.transform.SetParent(buttonGO.transform, false);
        TextMeshProUGUI text = labelGO.AddComponent<TextMeshProUGUI>();
        text.text = label;
        text.alignment = TextAlignmentOptions.Center;
        text.fontSize = 28;
        text.color = Color.white;
        RectTransform labelRect = labelGO.GetComponent<RectTransform>();
        labelRect.anchorMin = Vector2.zero;
        labelRect.anchorMax = Vector2.one;
        labelRect.offsetMin = Vector2.zero;
        labelRect.offsetMax = Vector2.zero;
    }

    private static void AddTrigger(
        UnityEngine.EventSystems.EventTrigger trigger,
        UnityEngine.EventSystems.EventTriggerType type,
        UnityEngine.Events.UnityAction action)
    {
        var entry = new UnityEngine.EventSystems.EventTrigger.Entry { eventID = type };
        entry.callback.AddListener(_ => action());
        trigger.triggers.Add(entry);
    }

    private static CircuitDefinition LoadOrCreateCircuit()
    {
        string path = "Assets/_Project/Settings/CoastalCircuit.asset";
        CircuitDefinition circuit = AssetDatabase.LoadAssetAtPath<CircuitDefinition>(path);
        if (circuit != null) return circuit;

        EnsureFolder("Assets/_Project/Settings");
        circuit = ScriptableObject.CreateInstance<CircuitDefinition>();
        AssetDatabase.CreateAsset(circuit, path);
        return circuit;
    }

    private static void CreateMaterials(
        out Material road,
        out Material grass,
        out Material barrier,
        out Material startLine,
        out Material carPaint)
    {
        EnsureFolder("Assets/_Project/Materials");
        Shader urpLit = Shader.Find("Universal Render Pipeline/Lit");

        road = CreateMaterial("Assets/_Project/Materials/M_Road_Asphalt.mat", urpLit, new Color(0.12f, 0.12f, 0.13f), 0.75f);
        grass = CreateMaterial("Assets/_Project/Materials/M_Grass.mat", urpLit, new Color(0.18f, 0.42f, 0.16f), 0.05f);
        barrier = CreateMaterial("Assets/_Project/Materials/M_Barrier.mat", urpLit, new Color(0.85f, 0.12f, 0.1f), 0.55f);
        startLine = CreateMaterial("Assets/_Project/Materials/M_StartLine.mat", urpLit, Color.white, 0.35f);
        carPaint = CreateMaterial("Assets/_Project/Materials/M_BMW_AlpineWhite.mat", urpLit, new Color(0.92f, 0.93f, 0.95f), 0.85f);
    }

    private static Material CreateMaterial(string path, Shader shader, Color color, float smoothness)
    {
        Material existing = AssetDatabase.LoadAssetAtPath<Material>(path);
        if (existing != null) return existing;

        Material material = new Material(shader);
        material.color = color;
        material.SetFloat("_Smoothness", smoothness);
        AssetDatabase.CreateAsset(material, path);
        return material;
    }

    private static void EnsureFolder(string path)
    {
        if (AssetDatabase.IsValidFolder(path)) return;

        string parent = System.IO.Path.GetDirectoryName(path)?.Replace("\\", "/");
        string folderName = System.IO.Path.GetFileName(path);
        if (!string.IsNullOrEmpty(parent) && !AssetDatabase.IsValidFolder(parent))
        {
            EnsureFolder(parent);
        }

        AssetDatabase.CreateFolder(parent, folderName);
    }
}
#endif
