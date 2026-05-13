using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using TMPro;
using System.IO;

public static class ShootOrDieSetup
{
    const string SCENES_DIR = "Assets/Scenes";

    [MenuItem("Tools/ShootOrDie/Setup All Scenes")]
    public static void SetupAll()
    {
        if (!EditorUtility.DisplayDialog(
            "Setup ShootOrDie",
            "Cela va créer (ou écraser) les 3 scènes MainMenu, CharacterSelect, Game et configurer les Build Settings.\n\nContinuer ?",
            "Oui", "Annuler"))
        {
            return;
        }

        Directory.CreateDirectory(SCENES_DIR);

        BuildGameScene();
        BuildMainMenuScene();
        BuildCharacterSelectScene();
        ConfigureBuildSettings();

        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();

        EditorSceneManager.OpenScene($"{SCENES_DIR}/MainMenu.unity");

        EditorUtility.DisplayDialog(
            "Setup terminé",
            "Les 3 scènes ont été créées et ajoutées au Build Settings.\n\nAppuie sur Play pour tester !",
            "OK");
    }

    // ---------------------------------------------------------------
    // GAME SCENE
    // ---------------------------------------------------------------
    static void BuildGameScene()
    {
        var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);

        // Camera
        var camGO = new GameObject("Main Camera");
        camGO.tag = "MainCamera";
        var cam = camGO.AddComponent<Camera>();
        cam.orthographic = true;
        cam.orthographicSize = 5f;
        cam.backgroundColor = new Color(0.98f, 0.75f, 0.45f);
        cam.transform.position = new Vector3(0, 0, -10);
        camGO.AddComponent<AudioListener>();

        // GameManager (persistant)
        var gmGO = new GameObject("GameManager");
        gmGO.AddComponent<GameManager>();

        // Décor western
        var bgGO = new GameObject("Background");
        bgGO.AddComponent<WesternBackground>();

        // Player
        var player = new GameObject("Player");
        player.transform.position = new Vector3(-3, -0.5f, 0);
        var playerStick = player.AddComponent<StickmanRenderer>();
        playerStick.bodyColor = new Color(0.2f, 0.4f, 0.9f);
        playerStick.facingRight = true;
        var playerAnim = player.AddComponent<CharacterAnimator>();
        playerAnim.stickman = playerStick;

        // Enemy
        var enemy = new GameObject("Enemy");
        enemy.transform.position = new Vector3(3, -0.5f, 0);
        var enemyStick = enemy.AddComponent<StickmanRenderer>();
        enemyStick.bodyColor = new Color(0.9f, 0.2f, 0.2f);
        enemyStick.facingRight = false;
        var enemyAnim = enemy.AddComponent<CharacterAnimator>();
        enemyAnim.stickman = enemyStick;

        // Canvas
        var canvasGO = CreateCanvas(out var canvasTr);

        // Command text (centre)
        var commandText = CreateTMPText(canvasTr, "CommandText", "SHOOT!", 200,
            new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f),
            new Vector2(1200, 300), Vector2.zero);
        commandText.color = Color.white;
        commandText.fontStyle = FontStyles.Bold;
        commandText.alignment = TextAlignmentOptions.Center;

        // Score text (haut droite)
        var scoreText = CreateTMPText(canvasTr, "ScoreText", "0", 80,
            new Vector2(1, 1), new Vector2(1, 1),
            new Vector2(300, 100), new Vector2(-160, -70));
        scoreText.color = Color.black;
        scoreText.alignment = TextAlignmentOptions.Right;

        // Game Over panel
        var panel = new GameObject("GameOverPanel");
        panel.transform.SetParent(canvasTr, false);
        var panelRt = panel.AddComponent<RectTransform>();
        panelRt.anchorMin = Vector2.zero;
        panelRt.anchorMax = Vector2.one;
        panelRt.sizeDelta = Vector2.zero;
        panelRt.anchoredPosition = Vector2.zero;
        var panelImg = panel.AddComponent<Image>();
        panelImg.color = new Color(0, 0, 0, 0.7f);

        var finalScoreText = CreateTMPText(panel.transform, "FinalScoreText", "Score : 0", 120,
            new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f),
            new Vector2(800, 150), new Vector2(0, 120));
        finalScoreText.color = Color.white;
        finalScoreText.alignment = TextAlignmentOptions.Center;

        var bestScoreText = CreateTMPText(panel.transform, "BestScoreText", "Best : 0", 80,
            new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f),
            new Vector2(800, 100), new Vector2(0, 0));
        bestScoreText.color = new Color(1, 0.9f, 0.4f);
        bestScoreText.alignment = TextAlignmentOptions.Center;

        var restartBtn = CreateButton(panel.transform, "RestartButton", "REJOUER",
            new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f),
            new Vector2(400, 100), new Vector2(-220, -150));
        var menuBtn = CreateButton(panel.transform, "MenuButton", "MENU",
            new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f),
            new Vector2(400, 100), new Vector2(220, -150));

        panel.SetActive(false);

        // UIManager
        var uiGO = new GameObject("UIManager");
        var ui = uiGO.AddComponent<UIManager>();
        ui.commandText = commandText;
        ui.scoreText = scoreText;
        ui.gameOverPanel = panel;
        ui.finalScoreText = finalScoreText;
        ui.bestScoreText = bestScoreText;
        ui.restartButton = restartBtn;
        ui.menuButton = menuBtn;

        // DuelController
        var dcGO = new GameObject("DuelController");
        var dc = dcGO.AddComponent<DuelController>();
        dc.playerAnimator = playerAnim;
        dc.enemyAnimator = enemyAnim;
        dc.ui = ui;

        // EventSystem
        CreateEventSystem();

        EditorSceneManager.SaveScene(scene, $"{SCENES_DIR}/Game.unity");
    }

    // ---------------------------------------------------------------
    // MAIN MENU SCENE
    // ---------------------------------------------------------------
    static void BuildMainMenuScene()
    {
        var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);

        var camGO = new GameObject("Main Camera");
        camGO.tag = "MainCamera";
        var cam = camGO.AddComponent<Camera>();
        cam.orthographic = true;
        cam.orthographicSize = 5f;
        cam.backgroundColor = new Color(0.15f, 0.15f, 0.2f);
        cam.transform.position = new Vector3(0, 0, -10);
        camGO.AddComponent<AudioListener>();

        var gmGO = new GameObject("GameManager");
        gmGO.AddComponent<GameManager>();

        var canvasGO = CreateCanvas(out var canvasTr);

        var title = CreateTMPText(canvasTr, "Title", "SHOOT OR DIE", 180,
            new Vector2(0.5f, 1f), new Vector2(0.5f, 1f),
            new Vector2(1600, 250), new Vector2(0, -250));
        title.color = Color.white;
        title.fontStyle = FontStyles.Bold;
        title.alignment = TextAlignmentOptions.Center;

        var playBtn = CreateButton(canvasTr, "PlayButton", "JOUER",
            new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f),
            new Vector2(500, 130), new Vector2(0, 50));

        var quitBtn = CreateButton(canvasTr, "QuitButton", "QUITTER",
            new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f),
            new Vector2(500, 130), new Vector2(0, -110));

        var bestText = CreateTMPText(canvasTr, "BestScoreText", "Best : 0", 60,
            new Vector2(0.5f, 0f), new Vector2(0.5f, 0f),
            new Vector2(600, 100), new Vector2(0, 80));
        bestText.color = new Color(1, 0.9f, 0.4f);
        bestText.alignment = TextAlignmentOptions.Center;

        var menuGO = new GameObject("MenuManager");
        var menu = menuGO.AddComponent<MenuManager>();
        menu.playButton = playBtn;
        menu.quitButton = quitBtn;
        menu.bestScoreText = bestText;

        CreateEventSystem();

        EditorSceneManager.SaveScene(scene, $"{SCENES_DIR}/MainMenu.unity");
    }

    // ---------------------------------------------------------------
    // CHARACTER SELECT SCENE
    // ---------------------------------------------------------------
    static void BuildCharacterSelectScene()
    {
        var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);

        var camGO = new GameObject("Main Camera");
        camGO.tag = "MainCamera";
        var cam = camGO.AddComponent<Camera>();
        cam.orthographic = true;
        cam.orthographicSize = 5f;
        cam.backgroundColor = new Color(0.15f, 0.15f, 0.2f);
        cam.transform.position = new Vector3(0, 0, -10);
        camGO.AddComponent<AudioListener>();

        var gmGO = new GameObject("GameManager");
        gmGO.AddComponent<GameManager>();

        var canvasGO = CreateCanvas(out var canvasTr);

        var title = CreateTMPText(canvasTr, "Title", "CHOISIS TON PERSONNAGE", 90,
            new Vector2(0.5f, 1f), new Vector2(0.5f, 1f),
            new Vector2(1600, 150), new Vector2(0, -100));
        title.color = Color.white;
        title.alignment = TextAlignmentOptions.Center;

        // Grid container
        var grid = new GameObject("Grid");
        grid.transform.SetParent(canvasTr, false);
        var gridRt = grid.AddComponent<RectTransform>();
        gridRt.anchorMin = new Vector2(0.5f, 0.5f);
        gridRt.anchorMax = new Vector2(0.5f, 0.5f);
        gridRt.sizeDelta = new Vector2(1100, 600);
        gridRt.anchoredPosition = new Vector2(0, 50);
        var glg = grid.AddComponent<GridLayoutGroup>();
        glg.cellSize = new Vector2(240, 260);
        glg.spacing = new Vector2(25, 25);
        glg.constraint = GridLayoutGroup.Constraint.FixedColumnCount;
        glg.constraintCount = 4;

        Color[] colors = new[]
        {
            new Color(0.2f, 0.4f, 0.9f),  // bleu
            new Color(0.9f, 0.2f, 0.2f),  // rouge
            new Color(0.2f, 0.8f, 0.3f),  // vert
            new Color(0.95f, 0.85f, 0.2f),// jaune
            new Color(0.6f, 0.3f, 0.8f),  // violet
            new Color(0.95f, 0.55f, 0.15f),// orange
            new Color(0.2f, 0.8f, 0.85f), // cyan
            new Color(0.95f, 0.5f, 0.7f), // rose
        };

        var charButtons = new Button[8];
        var highlights = new GameObject[8];

        for (int i = 0; i < 8; i++)
        {
            var btn = CreateButton(grid.transform, $"Char{i}Button", (i + 1).ToString(),
                new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f),
                new Vector2(240, 260), Vector2.zero);
            var img = btn.GetComponent<Image>();
            img.color = colors[i];

            // Highlight frame (child image)
            var hl = new GameObject("Highlight");
            hl.transform.SetParent(btn.transform, false);
            var hlRt = hl.AddComponent<RectTransform>();
            hlRt.anchorMin = Vector2.zero;
            hlRt.anchorMax = Vector2.one;
            hlRt.sizeDelta = new Vector2(16, 16);
            hlRt.anchoredPosition = Vector2.zero;
            var hlImg = hl.AddComponent<Image>();
            hlImg.color = new Color(1f, 0.9f, 0.2f, 0.6f);
            hl.transform.SetAsFirstSibling();
            hl.SetActive(false);

            charButtons[i] = btn;
            highlights[i] = hl;
        }

        var confirmBtn = CreateButton(canvasTr, "ConfirmButton", "CONFIRMER",
            new Vector2(0.5f, 0f), new Vector2(0.5f, 0f),
            new Vector2(400, 100), new Vector2(220, 100));
        var backBtn = CreateButton(canvasTr, "BackButton", "RETOUR",
            new Vector2(0.5f, 0f), new Vector2(0.5f, 0f),
            new Vector2(400, 100), new Vector2(-220, 100));

        var selGO = new GameObject("SelectManager");
        var sel = selGO.AddComponent<CharacterSelectManager>();
        sel.characterButtons = charButtons;
        sel.highlightFrames = highlights;
        sel.confirmButton = confirmBtn;
        sel.backButton = backBtn;

        CreateEventSystem();

        EditorSceneManager.SaveScene(scene, $"{SCENES_DIR}/CharacterSelect.unity");
    }

    // ---------------------------------------------------------------
    // BUILD SETTINGS
    // ---------------------------------------------------------------
    static void ConfigureBuildSettings()
    {
        EditorBuildSettings.scenes = new[]
        {
            new EditorBuildSettingsScene($"{SCENES_DIR}/MainMenu.unity", true),
            new EditorBuildSettingsScene($"{SCENES_DIR}/CharacterSelect.unity", true),
            new EditorBuildSettingsScene($"{SCENES_DIR}/Game.unity", true),
        };
    }

    // ---------------------------------------------------------------
    // HELPERS
    // ---------------------------------------------------------------
    static GameObject CreateCanvas(out Transform canvasTr)
    {
        var go = new GameObject("Canvas");
        var canvas = go.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = 0;
        var scaler = go.AddComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920, 1080);
        scaler.matchWidthOrHeight = 0.5f;
        go.AddComponent<GraphicRaycaster>();
        canvasTr = go.transform;
        return go;
    }

    static void CreateEventSystem()
    {
        if (Object.FindObjectOfType<EventSystem>() != null) return;
        var go = new GameObject("EventSystem");
        go.AddComponent<EventSystem>();
        go.AddComponent<StandaloneInputModule>();
    }

    static TMP_Text CreateTMPText(Transform parent, string name, string text, float size,
        Vector2 anchorMin, Vector2 anchorMax, Vector2 sizeDelta, Vector2 anchoredPos)
    {
        var go = new GameObject(name);
        go.transform.SetParent(parent, false);
        var rt = go.AddComponent<RectTransform>();
        rt.anchorMin = anchorMin;
        rt.anchorMax = anchorMax;
        rt.sizeDelta = sizeDelta;
        rt.anchoredPosition = anchoredPos;
        var tmp = go.AddComponent<TextMeshProUGUI>();
        tmp.text = text;
        tmp.fontSize = size;
        tmp.alignment = TextAlignmentOptions.Center;
        tmp.color = Color.white;
        return tmp;
    }

    static Button CreateButton(Transform parent, string name, string label,
        Vector2 anchorMin, Vector2 anchorMax, Vector2 sizeDelta, Vector2 anchoredPos)
    {
        var go = new GameObject(name);
        go.transform.SetParent(parent, false);
        var rt = go.AddComponent<RectTransform>();
        rt.anchorMin = anchorMin;
        rt.anchorMax = anchorMax;
        rt.sizeDelta = sizeDelta;
        rt.anchoredPosition = anchoredPos;
        var img = go.AddComponent<Image>();
        img.color = new Color(0.95f, 0.95f, 0.95f);
        var btn = go.AddComponent<Button>();
        btn.targetGraphic = img;

        var textGO = new GameObject("Label");
        textGO.transform.SetParent(go.transform, false);
        var textRt = textGO.AddComponent<RectTransform>();
        textRt.anchorMin = Vector2.zero;
        textRt.anchorMax = Vector2.one;
        textRt.sizeDelta = Vector2.zero;
        textRt.anchoredPosition = Vector2.zero;
        var tmp = textGO.AddComponent<TextMeshProUGUI>();
        tmp.text = label;
        tmp.fontSize = 60;
        tmp.alignment = TextAlignmentOptions.Center;
        tmp.color = Color.black;
        tmp.fontStyle = FontStyles.Bold;

        return btn;
    }
}
