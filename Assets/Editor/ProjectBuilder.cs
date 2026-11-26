using System.IO;
using TMPro;
using Unity.AI.Navigation;
using Unity.Cinemachine;
using UnityEditor;
using UnityEditor.Build.Reporting;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

/// <summary>
/// Editor automation for Coin Collector 3D. Generates every asset, prefab
/// and scene programmatically so the whole project is reproducible.
///
/// Run from the Editor menu (Coin Collector > ...) or from the CLI:
/// Unity -batchmode -projectPath . -executeMethod ProjectBuilder.BuildAll -quit
/// </summary>
public static class ProjectBuilder
{
    private const string ScenesFolder = "Assets/Scenes";
    private const string MaterialsFolder = "Assets/Materials";
    private const string PrefabsFolder = "Assets/Prefabs";

    private const string MenuScenePath = "Assets/Scenes/MenuPrincipal.unity";
    private const string Level1ScenePath = "Assets/Scenes/Level1.unity";
    private const string Level2ScenePath = "Assets/Scenes/Level2.unity";
    private const string GameOverScenePath = "Assets/Scenes/GameOver.unity";

    // ------------------------------------------------------------------ //
    //  Entry points
    // ------------------------------------------------------------------ //

    [MenuItem("Coin Collector/Build All")]
    public static void BuildAll()
    {
        EnsureFolders();
        EnsureTag(GameConstants.GroundTag);
        EnsureTMPEssentials();

        Material gold = CreateMaterial("Gold", new Color(1f, 0.78f, 0.05f));
        Material playerBlue = CreateMaterial("PlayerBlue", new Color(0.15f, 0.45f, 1f));
        Material groundGreen = CreateMaterial("GroundGreen", new Color(0.25f, 0.55f, 0.3f));
        Material enemyRed = CreateMaterial("EnemyRed", new Color(0.9f, 0.15f, 0.15f));
        Material obstacleGrey = CreateMaterial("ObstacleGrey", new Color(0.45f, 0.45f, 0.5f));

        GameObject coinPrefab = CreateCoinPrefab(gold);
        GameObject enemyPrefab = CreateEnemyPrefab(enemyRed);
        GameObject buttonPrefab = CreateButtonPrefab();

        BuildMenuScene(buttonPrefab);
        BuildLevelScene(Level1ScenePath, 10f, groundGreen, playerBlue,
            coinPrefab, enemyPrefab, buttonPrefab,
            new[]
            {
                new Vector3(5f, 0.5f, 0f), new Vector3(0f, 0.5f, 5f),
                new Vector3(-5f, 0.5f, 0f), new Vector3(0f, 0.5f, -5f),
                new Vector3(3.5f, 0.5f, 3.5f), new Vector3(-3.5f, 0.5f, 3.5f),
                new Vector3(3.5f, 0.5f, -3.5f), new Vector3(-3.5f, 0.5f, -3.5f),
            },
            new[] { new Vector3(6f, 1f, -6f) },
            new Vector3[0], obstacleGrey);

        BuildLevelScene(Level2ScenePath, 15f, groundGreen, playerBlue,
            coinPrefab, enemyPrefab, buttonPrefab,
            new[]
            {
                new Vector3(6f, 0.5f, 0f), new Vector3(0f, 0.5f, 6f),
                new Vector3(-6f, 0.5f, 0f), new Vector3(0f, 0.5f, -6f),
                new Vector3(10f, 0.5f, 0f), new Vector3(0f, 0.5f, 10f),
                new Vector3(-10f, 0.5f, 0f), new Vector3(0f, 0.5f, -10f),
                new Vector3(7f, 0.5f, 7f), new Vector3(7f, 0.5f, -7f),
                new Vector3(-7f, 0.5f, 7f), new Vector3(-7f, 0.5f, -7f),
            },
            new[] { new Vector3(8f, 1f, 8f), new Vector3(-8f, 1f, -8f) },
            new[]
            {
                new Vector3(0f, 0.75f, 5f), new Vector3(0f, 0.75f, -5f),
                new Vector3(5f, 0.75f, 0f), new Vector3(-5f, 0.75f, 0f),
            },
            obstacleGrey);

        BuildGameOverScene(buttonPrefab);
        ConfigureProject();

        AssetDatabase.SaveAssets();
        Debug.Log("COIN COLLECTOR 3D: BuildAll completed successfully.");
    }

    [MenuItem("Coin Collector/Bake NavMeshes")]
    public static void BakeNavMeshes()
    {
        foreach (string path in new[] { Level1ScenePath, Level2ScenePath })
        {
            Scene scene = EditorSceneManager.OpenScene(path, OpenSceneMode.Single);
            var surface = Object.FindFirstObjectByType<NavMeshSurface>();
            if (surface == null)
            {
                Debug.LogError($"ProjectBuilder: no NavMeshSurface in {path}");
                continue;
            }

            Debug.Log($"ProjectBuilder: baking NavMesh in {path} " +
                      $"(collectObjects={surface.collectObjects}, useGeometry={surface.useGeometry})");
            surface.BuildNavMesh();
            Debug.Log($"ProjectBuilder: navMeshData assigned = {surface.navMeshData != null}");

            EditorSceneManager.MarkSceneDirty(scene);
            EditorSceneManager.SaveScene(scene);
        }
    }

    [MenuItem("Coin Collector/Build macOS App")]
    public static void BuildApp()
    {
        string outputPath = Path.Combine(
            Directory.GetCurrentDirectory(), "Build", "CoinCollector3D.app");

        var options = new BuildPlayerOptions
        {
            scenes = new[]
            {
                MenuScenePath, Level1ScenePath, Level2ScenePath, GameOverScenePath,
            },
            locationPathName = outputPath,
            target = BuildTarget.StandaloneOSX,
            options = BuildOptions.None,
        };

        BuildReport report = BuildPipeline.BuildPlayer(options);
        Debug.Log($"Player build: {report.summary.result}, " +
                  $"errors: {report.summary.totalErrors}, size: {report.summary.totalSize} bytes");

        if (report.summary.result != BuildResult.Succeeded)
        {
            EditorApplication.Exit(1);
        }
    }

    // ------------------------------------------------------------------ //
    //  Project configuration
    // ------------------------------------------------------------------ //

    private static void EnsureFolders()
    {
        EnsureFolder("Assets", "Prefabs");
        EnsureFolder(PrefabsFolder, "Coins");
        EnsureFolder(PrefabsFolder, "UI");
        EnsureFolder("Assets", "Materials");
        EnsureFolder("Assets", "Models");
        EnsureFolder("Assets", "Audio");
        EnsureFolder("Assets", "UI");
    }

    private static void EnsureFolder(string parent, string name)
    {
        if (!AssetDatabase.IsValidFolder($"{parent}/{name}"))
        {
            AssetDatabase.CreateFolder(parent, name);
        }
    }

    /// <summary>
    /// TextMesh Pro needs its "Essential Resources" (TMP Settings asset and the
    /// default LiberationSans SDF font) inside the project, otherwise
    /// TMP_Settings.defaultFontAsset throws. They ship as a .unitypackage
    /// inside the com.unity.ugui package.
    /// </summary>
    private static void EnsureTMPEssentials()
    {
        const string settingsPath = "Assets/TextMesh Pro/Resources/TMP Settings.asset";
        if (AssetDatabase.LoadAssetAtPath<TMP_Settings>(settingsPath) != null)
        {
            return;
        }

        UnityEditor.PackageManager.PackageInfo packageInfo =
            UnityEditor.PackageManager.PackageInfo.FindForAssetPath("Packages/com.unity.ugui/package.json");
        if (packageInfo == null)
        {
            Debug.LogError("ProjectBuilder: com.unity.ugui package not found.");
            return;
        }

        string packageFile = Path.Combine(packageInfo.resolvedPath,
            "Package Resources", "TMP Essential Resources.unitypackage");
        Debug.Log($"ProjectBuilder: importing TMP essentials from {packageFile}");

        UnityEditor.AssetPackage.Package.Import(packageFile, false);
        AssetDatabase.Refresh();

        if (AssetDatabase.LoadAssetAtPath<TMP_Settings>(settingsPath) == null)
        {
            Debug.LogError("ProjectBuilder: TMP essentials import failed, TMP Settings still missing.");
        }
    }

    private static void EnsureTag(string tag)
    {
        Object[] assets = AssetDatabase.LoadAllAssetsAtPath("ProjectSettings/TagManager.asset");
        if (assets == null || assets.Length == 0)
        {
            return;
        }

        var serialized = new SerializedObject(assets[0]);
        SerializedProperty tags = serialized.FindProperty("tags");
        for (int i = 0; i < tags.arraySize; i++)
        {
            if (tags.GetArrayElementAtIndex(i).stringValue == tag)
            {
                return;
            }
        }

        tags.InsertArrayElementAtIndex(tags.arraySize);
        tags.GetArrayElementAtIndex(tags.arraySize - 1).stringValue = tag;
        serialized.ApplyModifiedPropertiesWithoutUndo();
    }

    private static void ConfigureProject()
    {
        PlayerSettings.companyName = "DAM";
        PlayerSettings.productName = "Coin Collector 3D";
        PlayerSettings.defaultScreenWidth = 1280;
        PlayerSettings.defaultScreenHeight = 720;
        PlayerSettings.resizableWindow = true;
        PlayerSettings.fullScreenMode = FullScreenMode.Windowed;

        EditorBuildSettings.scenes = new[]
        {
            new EditorBuildSettingsScene(MenuScenePath, true),
            new EditorBuildSettingsScene(Level1ScenePath, true),
            new EditorBuildSettingsScene(Level2ScenePath, true),
            new EditorBuildSettingsScene(GameOverScenePath, true),
        };
    }

    // ------------------------------------------------------------------ //
    //  Materials and prefabs
    // ------------------------------------------------------------------ //

    private static Material CreateMaterial(string name, Color color)
    {
        string path = $"{MaterialsFolder}/{name}.mat";
        Material existing = AssetDatabase.LoadAssetAtPath<Material>(path);
        if (existing != null)
        {
            return existing;
        }

        var material = new Material(Shader.Find("Universal Render Pipeline/Lit"))
        {
            name = name,
        };
        material.SetColor("_BaseColor", color);
        AssetDatabase.CreateAsset(material, path);
        return material;
    }

    private static GameObject CreateCoinPrefab(Material gold)
    {
        string path = $"{PrefabsFolder}/Coins/Coin.prefab";
        GameObject existing = AssetDatabase.LoadAssetAtPath<GameObject>(path);
        if (existing != null)
        {
            return existing;
        }

        GameObject coin = GameObject.CreatePrimitive(PrimitiveType.Sphere);
        coin.name = "Coin";
        coin.transform.localScale = new Vector3(0.5f, 0.5f, 0.5f);
        coin.GetComponent<MeshRenderer>().sharedMaterial = gold;
        coin.GetComponent<SphereCollider>().isTrigger = true;
        coin.AddComponent<Coin>();
        coin.AddComponent<Spinner>();
        coin.AddComponent<Floater>();

        GameObject prefab = PrefabUtility.SaveAsPrefabAsset(coin, path);
        Object.DestroyImmediate(coin);
        return prefab;
    }

    private static GameObject CreateEnemyPrefab(Material enemyRed)
    {
        string path = $"{PrefabsFolder}/Enemy.prefab";
        GameObject existing = AssetDatabase.LoadAssetAtPath<GameObject>(path);
        if (existing != null)
        {
            return existing;
        }

        GameObject enemy = GameObject.CreatePrimitive(PrimitiveType.Capsule);
        enemy.name = "Enemy";
        enemy.GetComponent<MeshRenderer>().sharedMaterial = enemyRed;
        enemy.GetComponent<CapsuleCollider>().isTrigger = true;

        var agent = enemy.AddComponent<NavMeshAgent>();
        agent.speed = 3.5f;
        enemy.AddComponent<EnemyChaser>();

        GameObject prefab = PrefabUtility.SaveAsPrefabAsset(enemy, path);
        Object.DestroyImmediate(enemy);
        return prefab;
    }

    private static GameObject CreateButtonPrefab()
    {
        string path = $"{PrefabsFolder}/UI/MenuButton.prefab";
        GameObject existing = AssetDatabase.LoadAssetAtPath<GameObject>(path);
        if (existing != null)
        {
            return existing;
        }

        var buttonObject = new GameObject("MenuButton", typeof(RectTransform), typeof(Image), typeof(Button));
        var rect = (RectTransform)buttonObject.transform;
        rect.sizeDelta = new Vector2(320f, 70f);

        var image = buttonObject.GetComponent<Image>();
        image.color = new Color(0.15f, 0.35f, 0.75f);

        var button = buttonObject.GetComponent<Button>();
        button.targetGraphic = image;

        TextMeshProUGUI label = CreateText(buttonObject.transform, "Label", "BUTTON", 28,
            TextAlignmentOptions.Center);
        Stretch(label.rectTransform);

        GameObject prefab = PrefabUtility.SaveAsPrefabAsset(buttonObject, path);
        Object.DestroyImmediate(buttonObject);
        return prefab;
    }

    // ------------------------------------------------------------------ //
    //  Scenes
    // ------------------------------------------------------------------ //

    private static void BuildMenuScene(GameObject buttonPrefab)
    {
        Scene scene = EditorSceneManager.NewScene(NewSceneSetup.DefaultGameObjects, NewSceneMode.Single);

        Camera.main.backgroundColor = new Color(0.05f, 0.05f, 0.12f);

        new GameObject("GameManager", typeof(GameManager));
        CreateEventSystem();

        Canvas canvas = CreateCanvas("MenuCanvas");

        TextMeshProUGUI title = CreateText(canvas.transform, "Title", "COIN COLLECTOR", 80,
            TextAlignmentOptions.Center);
        AnchorTopCenter(title.rectTransform, new Vector2(0f, -150f), new Vector2(1000f, 140f));

        Button play = PlaceButton(buttonPrefab, canvas.transform, "PlayButton", "PLAY",
            new Vector2(0f, 40f));
        Button level2 = PlaceButton(buttonPrefab, canvas.transform, "Level2Button", "LEVEL 2",
            new Vector2(0f, -60f));
        Button settings = PlaceButton(buttonPrefab, canvas.transform, "SettingsButton", "SETTINGS",
            new Vector2(0f, -160f));
        Button quit = PlaceButton(buttonPrefab, canvas.transform, "QuitButton", "QUIT",
            new Vector2(0f, -260f));

        GameObject settingsPanel = CreatePanel(canvas.transform, "SettingsPanel",
            new Vector2(600f, 400f));
        TextMeshProUGUI panelTitle = CreateText(settingsPanel.transform, "Title", "SETTINGS", 40,
            TextAlignmentOptions.Center);
        AnchorTopCenter(panelTitle.rectTransform, new Vector2(0f, -40f), new Vector2(400f, 60f));

        TextMeshProUGUI volumeLabel = CreateText(settingsPanel.transform, "VolumeLabel", "Volume", 24,
            TextAlignmentOptions.Center);
        AnchorCenter(volumeLabel.rectTransform, new Vector2(0f, 60f), new Vector2(300f, 40f));

        Slider volumeSlider = CreateSlider(settingsPanel.transform, new Vector2(0f, 0f));
        settingsPanel.SetActive(false);

        var menu = canvas.gameObject.AddComponent<MainMenu>();
        SetRef(menu, "playButton", play);
        SetRef(menu, "level2Button", level2);
        SetRef(menu, "settingsButton", settings);
        SetRef(menu, "quitButton", quit);
        SetRef(menu, "settingsPanel", settingsPanel);
        SetRef(menu, "volumeSlider", volumeSlider);

        EditorSceneManager.SaveScene(scene, MenuScenePath);
    }

    private static void BuildLevelScene(
        string scenePath, float halfSize,
        Material groundMaterial, Material playerMaterial,
        GameObject coinPrefab, GameObject enemyPrefab, GameObject buttonPrefab,
        Vector3[] coinPositions, Vector3[] enemyPositions, Vector3[] obstaclePositions,
        Material obstacleMaterial)
    {
        Scene scene = EditorSceneManager.NewScene(NewSceneSetup.DefaultGameObjects, NewSceneMode.Single);

        // --- Environment -------------------------------------------------
        var environment = new GameObject("Environment");

        GameObject ground = GameObject.CreatePrimitive(PrimitiveType.Plane);
        ground.name = "Ground";
        ground.tag = GameConstants.GroundTag;
        ground.transform.SetParent(environment.transform);
        ground.transform.localScale = new Vector3(halfSize / 5f, 1f, halfSize / 5f);
        ground.GetComponent<MeshRenderer>().sharedMaterial = groundMaterial;

        CreateWall(environment.transform, "WallNorth",
            new Vector3(0f, 2f, halfSize), new Vector3(halfSize * 2f + 2f, 4f, 1f));
        CreateWall(environment.transform, "WallSouth",
            new Vector3(0f, 2f, -halfSize), new Vector3(halfSize * 2f + 2f, 4f, 1f));
        CreateWall(environment.transform, "WallEast",
            new Vector3(halfSize, 2f, 0f), new Vector3(1f, 4f, halfSize * 2f + 2f));
        CreateWall(environment.transform, "WallWest",
            new Vector3(-halfSize, 2f, 0f), new Vector3(1f, 4f, halfSize * 2f + 2f));

        foreach (Vector3 position in obstaclePositions)
        {
            GameObject obstacle = GameObject.CreatePrimitive(PrimitiveType.Cube);
            obstacle.name = "Obstacle";
            obstacle.transform.SetParent(environment.transform);
            obstacle.transform.position = position;
            obstacle.transform.localScale = position.x == 0f
                ? new Vector3(6f, 1.5f, 1f)
                : new Vector3(1f, 1.5f, 6f);
            obstacle.GetComponent<MeshRenderer>().sharedMaterial = obstacleMaterial;
        }

        // --- KillZone -----------------------------------------------------
        GameObject killZone = GameObject.CreatePrimitive(PrimitiveType.Cube);
        killZone.name = "KillZone";
        killZone.transform.position = new Vector3(0f, -10f, 0f);
        killZone.transform.localScale = new Vector3(halfSize * 6f, 1f, halfSize * 6f);
        killZone.GetComponent<MeshRenderer>().enabled = false;
        killZone.GetComponent<BoxCollider>().isTrigger = true;
        killZone.AddComponent<KillZone>();

        // --- Player --------------------------------------------------------
        GameObject player = GameObject.CreatePrimitive(PrimitiveType.Sphere);
        player.name = "Player";
        player.tag = GameConstants.PlayerTag;
        player.transform.position = new Vector3(0f, 0.5f, 0f);
        player.GetComponent<MeshRenderer>().sharedMaterial = playerMaterial;
        var rb = player.AddComponent<Rigidbody>();
        rb.constraints = RigidbodyConstraints.FreezeRotationX | RigidbodyConstraints.FreezeRotationZ;
        player.AddComponent<PlayerController>();

        // World-space name label over the player's head.
        var nameCanvasObject = new GameObject("NameCanvas", typeof(Canvas));
        nameCanvasObject.transform.SetParent(player.transform, false);
        nameCanvasObject.transform.localPosition = new Vector3(0f, 1.2f, 0f);
        var nameCanvas = nameCanvasObject.GetComponent<Canvas>();
        nameCanvas.renderMode = RenderMode.WorldSpace;
        var nameRect = (RectTransform)nameCanvasObject.transform;
        nameRect.sizeDelta = new Vector2(200f, 50f);
        nameRect.localScale = new Vector3(0.01f, 0.01f, 0.01f);
        TextMeshProUGUI nameText = CreateText(nameCanvasObject.transform, "Name", "Player 1", 24,
            TextAlignmentOptions.Center);
        Stretch(nameText.rectTransform);
        nameCanvasObject.AddComponent<Billboard>();

        // --- Collectibles and enemies -------------------------------------
        foreach (Vector3 position in coinPositions)
        {
            var coin = (GameObject)PrefabUtility.InstantiatePrefab(coinPrefab);
            coin.transform.position = position;
        }

        foreach (Vector3 position in enemyPositions)
        {
            var enemy = (GameObject)PrefabUtility.InstantiatePrefab(enemyPrefab);
            enemy.transform.position = position;
        }

        // --- Systems --------------------------------------------------------
        new GameObject("GameManager", typeof(GameManager));
        CreateEventSystem();

        // --- HUD -------------------------------------------------------------
        Canvas hud = CreateCanvas("HUDCanvas");

        TextMeshProUGUI scoreText = CreateText(hud.transform, "ScoreText", "Score: 0", 28,
            TextAlignmentOptions.Left);
        AnchorTopLeft(scoreText.rectTransform, new Vector2(20f, -20f), new Vector2(400f, 40f));

        TextMeshProUGUI livesText = CreateText(hud.transform, "LivesText", "Lives: 3", 28,
            TextAlignmentOptions.Right);
        AnchorTopRight(livesText.rectTransform, new Vector2(-20f, -20f), new Vector2(400f, 40f));

        var uiManager = hud.gameObject.AddComponent<UIManager>();
        SetRef(uiManager, "scoreText", scoreText);
        SetRef(uiManager, "livesText", livesText);

        // Pause menu (hidden by default).
        GameObject pausePanel = CreatePanel(hud.transform, "PausePanel", new Vector2(500f, 400f));
        TextMeshProUGUI pauseTitle = CreateText(pausePanel.transform, "Title", "PAUSED", 48,
            TextAlignmentOptions.Center);
        AnchorCenter(pauseTitle.rectTransform, new Vector2(0f, 120f), new Vector2(400f, 70f));
        Button resume = PlaceButton(buttonPrefab, pausePanel.transform, "ResumeButton", "RESUME",
            new Vector2(0f, 20f));
        Button pauseMenuButton = PlaceButton(buttonPrefab, pausePanel.transform, "MenuButton", "MENU",
            new Vector2(0f, -80f));
        pausePanel.SetActive(false);

        var pauseMenu = hud.gameObject.AddComponent<PauseMenu>();
        SetRef(pauseMenu, "pausePanel", pausePanel);
        SetRef(pauseMenu, "resumeButton", resume);
        SetRef(pauseMenu, "menuButton", pauseMenuButton);

        // --- Cameras ---------------------------------------------------------
        Camera mainCamera = Camera.main;
        mainCamera.transform.position = new Vector3(0f, 7f, -8f);
        mainCamera.transform.rotation = Quaternion.Euler(30f, 0f, 0f);
        mainCamera.gameObject.AddComponent<CinemachineBrain>();

        var vcamObject = new GameObject("CM_PlayerFollow");
        var vcam = vcamObject.AddComponent<CinemachineCamera>();
        vcam.Follow = player.transform;
        vcam.LookAt = player.transform;

        // Body = Follow (successor of the classic Transposer).
        var follow = vcamObject.AddComponent<CinemachineFollow>();
        follow.FollowOffset = new Vector3(0f, 7f, -8f);
        follow.TrackerSettings.PositionDamping = new Vector3(0.5f, 0.5f, 0.5f);

        // Aim = Rotation Composer (successor of Composer).
        // Old convention Screen X = 0.3 / Y = 0.5 in [0..1] maps to [-0.5..0.5]: (-0.2, 0).
        var aim = vcamObject.AddComponent<CinemachineRotationComposer>();
        aim.Composition.ScreenPosition = new Vector2(-0.2f, 0f);

        var minimapObject = new GameObject("MinimapCamera");
        var minimapCamera = minimapObject.AddComponent<Camera>();
        minimapCamera.orthographic = true;
        minimapCamera.orthographicSize = 15f;
        minimapCamera.depth = 1f;
        minimapCamera.rect = new Rect(0.8f, 0f, 0.2f, 0.25f);
        minimapObject.transform.position = new Vector3(0f, 20f, 0f);
        minimapObject.transform.rotation = Quaternion.Euler(90f, 0f, 0f);
        var minimapFollow = minimapObject.AddComponent<MinimapFollow>();
        SetRef(minimapFollow, "target", player.transform);

        // --- NavMesh (must be saved once first so the asset has a folder) -----
        var surface = environment.AddComponent<NavMeshSurface>();
        surface.collectObjects = CollectObjects.Children;

        EditorSceneManager.SaveScene(scene, scenePath);
        surface.BuildNavMesh();
        EditorSceneManager.MarkSceneDirty(scene);
        EditorSceneManager.SaveScene(scene, scenePath);
    }

    private static void BuildGameOverScene(GameObject buttonPrefab)
    {
        Scene scene = EditorSceneManager.NewScene(NewSceneSetup.DefaultGameObjects, NewSceneMode.Single);

        Camera.main.backgroundColor = new Color(0.1f, 0.02f, 0.02f);

        new GameObject("GameManager", typeof(GameManager));
        CreateEventSystem();

        Canvas canvas = CreateCanvas("GameOverCanvas");

        TextMeshProUGUI title = CreateText(canvas.transform, "Title", "GAME OVER", 80,
            TextAlignmentOptions.Center);
        AnchorTopCenter(title.rectTransform, new Vector2(0f, -150f), new Vector2(900f, 140f));

        TextMeshProUGUI score = CreateText(canvas.transform, "ScoreText", "Score: 0", 36,
            TextAlignmentOptions.Center);
        AnchorCenter(score.rectTransform, new Vector2(0f, 40f), new Vector2(600f, 60f));

        TextMeshProUGUI best = CreateText(canvas.transform, "BestText", "Best: 0", 36,
            TextAlignmentOptions.Center);
        AnchorCenter(best.rectTransform, new Vector2(0f, -40f), new Vector2(600f, 60f));

        TextMeshProUGUI newRecord = CreateText(canvas.transform, "NewRecordText", "NEW RECORD!", 44,
            TextAlignmentOptions.Center);
        newRecord.color = new Color(1f, 0.8f, 0.1f);
        AnchorCenter(newRecord.rectTransform, new Vector2(0f, -120f), new Vector2(600f, 70f));
        newRecord.gameObject.SetActive(false);

        Button retry = PlaceButton(buttonPrefab, canvas.transform, "RetryButton", "RETRY",
            new Vector2(0f, -220f));
        Button menu = PlaceButton(buttonPrefab, canvas.transform, "MenuButton", "MENU",
            new Vector2(0f, -320f));

        var screen = canvas.gameObject.AddComponent<GameOverScreen>();
        SetRef(screen, "titleText", title);
        SetRef(screen, "scoreText", score);
        SetRef(screen, "bestScoreText", best);
        SetRef(screen, "newRecordText", newRecord.gameObject);
        SetRef(screen, "retryButton", retry);
        SetRef(screen, "menuButton", menu);

        EditorSceneManager.SaveScene(scene, GameOverScenePath);
    }

    // ------------------------------------------------------------------ //
    //  UI helpers
    // ------------------------------------------------------------------ //

    private static Canvas CreateCanvas(string name)
    {
        var canvasObject = new GameObject(name, typeof(Canvas), typeof(CanvasScaler),
            typeof(GraphicRaycaster));
        var canvas = canvasObject.GetComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;

        var scaler = canvasObject.GetComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920f, 1080f);
        return canvas;
    }

    private static void CreateEventSystem()
    {
        if (Object.FindFirstObjectByType<EventSystem>() != null)
        {
            return;
        }
        new GameObject("EventSystem", typeof(EventSystem), typeof(StandaloneInputModule));
    }

    private static TextMeshProUGUI CreateText(Transform parent, string name, string content,
        int fontSize, TextAlignmentOptions alignment)
    {
        var textObject = new GameObject(name, typeof(RectTransform));
        textObject.transform.SetParent(parent, false);

        var text = textObject.AddComponent<TextMeshProUGUI>();
        text.text = content;
        text.fontSize = fontSize;
        text.alignment = alignment;
        text.color = Color.white;
        if (TMP_Settings.defaultFontAsset != null)
        {
            text.font = TMP_Settings.defaultFontAsset;
        }
        return text;
    }

    private static Button PlaceButton(GameObject buttonPrefab, Transform parent, string name,
        string label, Vector2 anchoredPosition)
    {
        var buttonObject = (GameObject)PrefabUtility.InstantiatePrefab(buttonPrefab);
        buttonObject.name = name;
        buttonObject.transform.SetParent(parent, false);

        var rect = (RectTransform)buttonObject.transform;
        AnchorCenter(rect, anchoredPosition, rect.sizeDelta);

        buttonObject.GetComponentInChildren<TextMeshProUGUI>().text = label;
        return buttonObject.GetComponent<Button>();
    }

    private static GameObject CreatePanel(Transform parent, string name, Vector2 size)
    {
        var panel = new GameObject(name, typeof(RectTransform), typeof(Image));
        panel.transform.SetParent(parent, false);
        AnchorCenter((RectTransform)panel.transform, Vector2.zero, size);
        panel.GetComponent<Image>().color = new Color(0f, 0f, 0f, 0.85f);
        return panel;
    }

    private static Slider CreateSlider(Transform parent, Vector2 anchoredPosition)
    {
        var sliderObject = new GameObject("VolumeSlider", typeof(RectTransform), typeof(Slider));
        sliderObject.transform.SetParent(parent, false);
        AnchorCenter((RectTransform)sliderObject.transform, anchoredPosition, new Vector2(400f, 30f));

        Image background = CreateStretchedImage(sliderObject.transform, "Background",
            new Color(0.12f, 0.12f, 0.12f));

        var fillArea = new GameObject("Fill Area", typeof(RectTransform));
        fillArea.transform.SetParent(sliderObject.transform, false);
        Stretch((RectTransform)fillArea.transform);

        Image fill = CreateStretchedImage(fillArea.transform, "Fill",
            new Color(0.2f, 0.6f, 1f));

        var handleArea = new GameObject("Handle Slide Area", typeof(RectTransform));
        handleArea.transform.SetParent(sliderObject.transform, false);
        Stretch((RectTransform)handleArea.transform);

        var handle = new GameObject("Handle", typeof(RectTransform), typeof(Image));
        handle.transform.SetParent(handleArea.transform, false);
        var handleRect = (RectTransform)handle.transform;
        handleRect.anchorMin = new Vector2(0f, 0f);
        handleRect.anchorMax = new Vector2(0f, 1f);
        handleRect.pivot = new Vector2(0.5f, 0.5f);
        handleRect.sizeDelta = new Vector2(20f, 0f);
        var handleImage = handle.GetComponent<Image>();
        handleImage.color = Color.white;

        var slider = sliderObject.GetComponent<Slider>();
        slider.fillRect = fill.rectTransform;
        slider.handleRect = handleRect;
        slider.targetGraphic = handleImage;
        slider.direction = Slider.Direction.LeftToRight;
        slider.minValue = 0f;
        slider.maxValue = 1f;
        slider.value = 1f;
        return slider;
    }

    private static Image CreateStretchedImage(Transform parent, string name, Color color)
    {
        var imageObject = new GameObject(name, typeof(RectTransform), typeof(Image));
        imageObject.transform.SetParent(parent, false);
        Stretch((RectTransform)imageObject.transform);
        var image = imageObject.GetComponent<Image>();
        image.color = color;
        return image;
    }

    // ------------------------------------------------------------------ //
    //  Layout helpers
    // ------------------------------------------------------------------ //

    private static void Stretch(RectTransform rect)
    {
        rect.anchorMin = Vector2.zero;
        rect.anchorMax = Vector2.one;
        rect.offsetMin = Vector2.zero;
        rect.offsetMax = Vector2.zero;
    }

    private static void AnchorTopLeft(RectTransform rect, Vector2 position, Vector2 size)
    {
        rect.anchorMin = rect.anchorMax = new Vector2(0f, 1f);
        rect.pivot = new Vector2(0f, 1f);
        rect.anchoredPosition = position;
        rect.sizeDelta = size;
    }

    private static void AnchorTopRight(RectTransform rect, Vector2 position, Vector2 size)
    {
        rect.anchorMin = rect.anchorMax = new Vector2(1f, 1f);
        rect.pivot = new Vector2(1f, 1f);
        rect.anchoredPosition = position;
        rect.sizeDelta = size;
    }

    private static void AnchorTopCenter(RectTransform rect, Vector2 position, Vector2 size)
    {
        rect.anchorMin = rect.anchorMax = new Vector2(0.5f, 1f);
        rect.pivot = new Vector2(0.5f, 1f);
        rect.anchoredPosition = position;
        rect.sizeDelta = size;
    }

    private static void AnchorCenter(RectTransform rect, Vector2 position, Vector2 size)
    {
        rect.anchorMin = rect.anchorMax = new Vector2(0.5f, 0.5f);
        rect.pivot = new Vector2(0.5f, 0.5f);
        rect.anchoredPosition = position;
        rect.sizeDelta = size;
    }

    private static void CreateWall(Transform parent, string name, Vector3 position, Vector3 scale)
    {
        GameObject wall = GameObject.CreatePrimitive(PrimitiveType.Cube);
        wall.name = name;
        wall.transform.SetParent(parent);
        wall.transform.position = position;
        wall.transform.localScale = scale;
        wall.GetComponent<MeshRenderer>().enabled = false;
        wall.GetComponent<BoxCollider>().isTrigger = true;
    }

    private static void SetRef(Object component, string fieldName, Object value)
    {
        var serialized = new SerializedObject(component);
        SerializedProperty property = serialized.FindProperty(fieldName);
        if (property == null)
        {
            Debug.LogError($"ProjectBuilder: field '{fieldName}' not found on {component.GetType().Name}");
            return;
        }
        property.objectReferenceValue = value;
        serialized.ApplyModifiedPropertiesWithoutUndo();
    }
}
