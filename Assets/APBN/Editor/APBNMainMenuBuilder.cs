using System.IO;
using TMPro;
using UnityEditor;
using UnityEditor.Events;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem.UI;
using UnityEngine.UI;

namespace APBN.EditorTools
{
    public static class APBNMainMenuBuilder
    {
        // Bali warm palette
        static readonly Color BgTop = new(0.38f, 0.68f, 0.9f);
        static readonly Color ButtonGold = new(1f, 0.78f, 0.28f);
        static readonly Color PanelBg = new(0.12f, 0.08f, 0.04f, 0.96f);
        static readonly Color PanelCard = new(0.96f, 0.92f, 0.82f);

        [MenuItem("APBN/Build Main Menu Scene")]
        public static void BuildMainMenu()
        {
            if (EditorApplication.isPlayingOrWillChangePlaymode)
            {
                EditorUtility.DisplayDialog("APBN Build Main Menu",
                    "Keluar dari Play Mode dulu sebelum menjalankan builder ini.\n\nTekan Stop ▣ di toolbar Editor, terus coba lagi.",
                    "OK");
                return;
            }
            var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            var canvasGo = NewCanvas();
            new GameObject("EventSystem", typeof(EventSystem), typeof(InputSystemUIInputModule));
            BuildMenuSfxBus();
            BuildMenuMusicBus();

            RawTexture("BG_Menu", canvasGo.transform, "Assets/Resources/APBN/Menu/menu_bali_gateway.png", Vector2.zero, new Vector2(1080, 1920));
            Panel("WarmBaliVeil", canvasGo.transform, new Color(0.22f, 0.10f, 0.03f, 0.22f), Vector2.zero, new Vector2(1080, 1920));
            AddBaliMotif(canvasGo.transform, new Vector2(0, 900), 980);
            AddBaliMotif(canvasGo.transform, new Vector2(0, -900), 980);
            Panel("TitleShadow", canvasGo.transform, new Color(0.05f, 0.025f, 0.01f, 0.70f), new Vector2(0, 650), new Vector2(960, 340));
            APBNUIComponents.BuildTitleLogo(canvasGo.transform, "APBN Story", new Vector2(0, 700));
            APBNUIComponents.BuildSubtitle(canvasGo.transform, "Belajar Bahasa Bali Lewat Cerita", new Vector2(0, 545));
            Panel("MenuCard", canvasGo.transform, new Color(0.12f, 0.06f, 0.025f, 0.74f), new Vector2(0, -120), new Vector2(760, 880));
            AddBaliFrame(canvasGo.transform, new Vector2(0, -120), new Vector2(790, 910));

            // ---- Buku Ayah page tracker (12 small circles in a row) ----
            var tracker = BuildBukuAyahTracker(canvasGo.transform, new Vector2(0, 240));

            var controllerGo = new GameObject("MainMenuController");
            var controller = controllerGo.AddComponent<MainMenuController>();
            var so = new SerializedObject(controller);

            // ---- Main buttons (vertical stack) ----
            float y = 300f;
            const float gap = 150f;
            var btnSize = new Vector2(560, 110);

            var newGame = Button("NewGameButton", canvasGo.transform, "Mulai Cerita", new Vector2(0, y), btnSize);
            UnityEventTools.AddPersistentListener(newGame.GetComponent<Button>().onClick, controller.NewGame);
            y -= gap;

            var cont = Button("ContinueButton", canvasGo.transform, "Lanjutkan", new Vector2(0, y), btnSize);
            UnityEventTools.AddPersistentListener(cont.GetComponent<Button>().onClick, controller.ContinueGame);
            so.FindProperty("continueButton").objectReferenceValue = cont.GetComponent<Button>();
            so.FindProperty("continueLabel").objectReferenceValue = cont.GetComponentInChildren<TMP_Text>();
            y -= gap;

            var buku = Button("BukuKosakataButton", canvasGo.transform, "Buku Kosakata", new Vector2(0, y), btnSize);
            UnityEventTools.AddPersistentListener(buku.GetComponent<Button>().onClick, controller.OpenBukuKosakata);
            y -= gap;

            var chapters = Button("ChaptersButton", canvasGo.transform, "Peta Chapter", new Vector2(0, y), btnSize);
            UnityEventTools.AddPersistentListener(chapters.GetComponent<Button>().onClick, controller.OpenChapterGrid);
            y -= gap;

            var achievements = Button("AchievementsButton", canvasGo.transform, "Lencana", new Vector2(0, y), btnSize);
            UnityEventTools.AddPersistentListener(achievements.GetComponent<Button>().onClick, controller.OpenAchievements);
            y -= gap;

            var settings = Button("SettingsButton", canvasGo.transform, "Pengaturan", new Vector2(0, y), btnSize);
            UnityEventTools.AddPersistentListener(settings.GetComponent<Button>().onClick, controller.OpenSettings);
            y -= gap;

            var exit = Button("ExitButton", canvasGo.transform, "Keluar", new Vector2(0, y), btnSize);
            UnityEventTools.AddPersistentListener(exit.GetComponent<Button>().onClick, controller.QuitGame);

            var progressSummary = Label(canvasGo.transform, "Progress 0/12 (0%) - Start a new journey", 26, new Vector2(0, -520), new Vector2(760, 70));
            progressSummary.color = new Color(1f, 0.92f, 0.72f);
            var progressBarBg = Panel("ProgressBarBg", canvasGo.transform, new Color(0.08f, 0.06f, 0.04f, 0.75f), new Vector2(0, -570), new Vector2(760, 28));
            var progressFill = Panel("ProgressBarFill", progressBarBg.transform, new Color(1f, 0.78f, 0.28f, 0.95f), Vector2.zero, new Vector2(760, 28));
            var fillRt = (RectTransform)progressFill.transform;
            fillRt.anchorMin = new Vector2(0, 0.5f);
            fillRt.anchorMax = new Vector2(0, 0.5f);
            fillRt.pivot = new Vector2(0, 0.5f);
            fillRt.anchoredPosition = Vector2.zero;
            var fillImage = progressFill.GetComponent<Image>();
            fillImage.type = Image.Type.Filled;
            fillImage.fillMethod = Image.FillMethod.Horizontal;
            fillImage.fillOrigin = 0;
            fillImage.fillAmount = 0f;
            so.FindProperty("progressSummaryLabel").objectReferenceValue = progressSummary;
            so.FindProperty("progressFillImage").objectReferenceValue = fillImage;

            // ---- Buku Kosakata overlay ----
            var bukuPanel = BuildScrollPanel(canvasGo.transform, "BukuKosakataPanel", "Buku Kosakata",
                out var vocabText, controller, "CloseBukuKosakata");
            var vocabSearch = BuildSearchInput(bukuPanel.transform, "VocabSearchInput", new Vector2(0, 640));
            UnityEventTools.AddPersistentListener(vocabSearch.onValueChanged, controller.OnVocabSearchChanged);
            so.FindProperty("bukuKosakataPanel").objectReferenceValue = bukuPanel;
            so.FindProperty("vocabText").objectReferenceValue = vocabText;
            so.FindProperty("vocabSearchInput").objectReferenceValue = vocabSearch;
            WireChapterJson(so.FindProperty("chapterJsonFiles"));

            // ---- Chapter Grid overlay ----
            var chapterGridPanel = Panel("ChapterGridPanel", canvasGo.transform, PanelBg, Vector2.zero, new Vector2(1080, 1920));
            Label(chapterGridPanel.transform, "Pilih Chapter", 52, new Vector2(0, 760), new Vector2(900, 90)).color = new Color(1f, 0.86f, 0.38f);
            var gridViewport = Panel("ChapterViewport", chapterGridPanel.transform, new Color(0.96f, 0.92f, 0.82f, 0.92f), new Vector2(0, -30), new Vector2(960, 1400));
            var mask = gridViewport.AddComponent<Mask>();
            mask.showMaskGraphic = true;
            var gridContent = new GameObject("GridContent", typeof(RectTransform), typeof(GridLayoutGroup));
            gridContent.transform.SetParent(gridViewport.transform, false);
            var gcRt = (RectTransform)gridContent.transform;
            gcRt.anchorMin = new Vector2(0.5f, 1f);
            gcRt.anchorMax = new Vector2(0.5f, 1f);
            gcRt.pivot = new Vector2(0.5f, 1f);
            gcRt.anchoredPosition = new Vector2(0, -20);
            gcRt.sizeDelta = new Vector2(920, 3800);
            var grid = gridContent.GetComponent<GridLayoutGroup>();
            grid.cellSize = new Vector2(280, 180);
            grid.spacing = new Vector2(20, 20);
            grid.constraint = GridLayoutGroup.Constraint.FixedColumnCount;
            grid.constraintCount = 3;
            grid.childAlignment = TextAnchor.UpperCenter;

            // Chapter button prefab
            var chapterBtnPrefab = new GameObject("ChapterButtonPrefab", typeof(RectTransform), typeof(Image), typeof(Button));
            var cbpRt = (RectTransform)chapterBtnPrefab.transform;
            cbpRt.sizeDelta = new Vector2(280, 180);
            chapterBtnPrefab.GetComponent<Image>().color = new Color(0.96f, 0.92f, 0.82f);
            var cbpLabel = Label(chapterBtnPrefab.transform, "Ch 01", 26, Vector2.zero, new Vector2(260, 160));
            cbpLabel.alignment = TextAlignmentOptions.Center;
            cbpLabel.color = new Color(0.12f, 0.08f, 0.04f);
            chapterBtnPrefab.transform.SetParent(gridContent.transform, false);
            chapterBtnPrefab.SetActive(false);

            var closeGrid = Button("CloseChapterGridButton", chapterGridPanel.transform, "Tutup", new Vector2(0, -830), new Vector2(360, 100));
            UnityEventTools.AddPersistentListener(closeGrid.GetComponent<Button>().onClick, controller.CloseChapterGrid);
            so.FindProperty("chapterGridPanel").objectReferenceValue = chapterGridPanel;
            so.FindProperty("chapterGridContainer").objectReferenceValue = gridContent;
            so.FindProperty("chapterButtonPrefab").objectReferenceValue = chapterBtnPrefab;

            // ---- Achievement Gallery overlay ----
            var achievementPanel = BuildScrollPanel(canvasGo.transform, "AchievementPanel", "Achievements",
                out var achievementText, controller, "CloseAchievements");
            so.FindProperty("achievementPanel").objectReferenceValue = achievementPanel;
            so.FindProperty("achievementText").objectReferenceValue = achievementText;

            // ---- Settings overlay ----
            var settingsPanel = Panel("SettingsPanel", canvasGo.transform, PanelBg, Vector2.zero, new Vector2(1080, 1920));
            Label(settingsPanel.transform, "Settings", 54, new Vector2(0, 760), new Vector2(900, 90)).color = new Color(1f, 0.86f, 0.38f);
            var settingsCard = Panel("SettingsCard", settingsPanel.transform, new Color(0.96f, 0.92f, 0.82f, 0.96f), new Vector2(0, 130), new Vector2(860, 820));
            Label(settingsCard.transform, "Audio & Progress", 34, new Vector2(0, 320), new Vector2(760, 70)).color = new Color(0.22f, 0.14f, 0.06f);
            var progress = Label(settingsCard.transform, "Progress", 32, new Vector2(0, 230), new Vector2(760, 70));
            progress.color = new Color(0.12f, 0.08f, 0.04f);

            // SFX on/off toggle (label + Toggle control)
            var sfxLabel = Label(settingsCard.transform, "SFX: On", 34, new Vector2(-170, 100), new Vector2(360, 70));
            sfxLabel.color = new Color(0.12f, 0.08f, 0.04f);
            sfxLabel.alignment = TextAlignmentOptions.Left;
            var sfxToggle = BuildToggle(settingsCard.transform, "SfxToggle", new Vector2(260, 100));
            UnityEventTools.AddPersistentListener(sfxToggle.onValueChanged, controller.OnSfxToggleChanged);

            // Volume slider
            var volumeLabel = Label(settingsCard.transform, "Volume", 34, new Vector2(-170, -60), new Vector2(360, 70));
            volumeLabel.color = new Color(0.12f, 0.08f, 0.04f);
            volumeLabel.alignment = TextAlignmentOptions.Left;
            var volSlider = BuildSlider(settingsCard.transform, "VolumeSlider", new Vector2(180, -60));
            UnityEventTools.AddPersistentListener(volSlider.onValueChanged, controller.OnVolumeChanged);
            var volumeValue = Label(settingsCard.transform, "100%", 30, new Vector2(360, -60), new Vector2(120, 70));
            volumeValue.color = new Color(0.12f, 0.08f, 0.04f);
            var textSpeedLabel = Label(settingsCard.transform, "Text Speed", 34, new Vector2(-170, -155), new Vector2(360, 70));
            textSpeedLabel.color = new Color(0.12f, 0.08f, 0.04f);
            textSpeedLabel.alignment = TextAlignmentOptions.Left;
            var textSpeedSlider = BuildSlider(settingsCard.transform, "TextSpeedSlider", new Vector2(180, -155));
            textSpeedSlider.minValue = 0.5f;
            textSpeedSlider.maxValue = 2f;
            textSpeedSlider.value = 1f;
            UnityEventTools.AddPersistentListener(textSpeedSlider.onValueChanged, controller.OnTextSpeedChanged);
            var textSpeedValue = Label(settingsCard.transform, "100%", 30, new Vector2(360, -155), new Vector2(120, 70));
            textSpeedValue.color = new Color(0.12f, 0.08f, 0.04f);

            var testSfx = Button("TestSfxButton", settingsCard.transform, "Test SFX", new Vector2(0, -250), new Vector2(330, 86));
            UnityEventTools.AddPersistentListener(testSfx.GetComponent<Button>().onClick, controller.TestSfx);

            var resetBtn = Button("ResetButton", settingsCard.transform, "Reset All Progress", new Vector2(0, -360), new Vector2(500, 100));
            UnityEventTools.AddPersistentListener(resetBtn.GetComponent<Button>().onClick, controller.ResetProgress);
            so.FindProperty("resetButtonLabel").objectReferenceValue = resetBtn.GetComponentInChildren<TMP_Text>();
            var closeSettings = Button("CloseSettingsButton", settingsPanel.transform, "Tutup", new Vector2(0, -700), new Vector2(360, 100));
            UnityEventTools.AddPersistentListener(closeSettings.GetComponent<Button>().onClick, controller.CloseSettings);
            so.FindProperty("settingsPanel").objectReferenceValue = settingsPanel;
            so.FindProperty("progressText").objectReferenceValue = progress;
            so.FindProperty("sfxToggle").objectReferenceValue = sfxToggle;
            so.FindProperty("sfxToggleLabel").objectReferenceValue = sfxLabel;
            so.FindProperty("volumeSlider").objectReferenceValue = volSlider;
            so.FindProperty("volumeValueLabel").objectReferenceValue = volumeValue;
            so.FindProperty("textSpeedSlider").objectReferenceValue = textSpeedSlider;
            so.FindProperty("textSpeedValueLabel").objectReferenceValue = textSpeedValue;
            so.FindProperty("bukuAyahTracker").objectReferenceValue = tracker;

            so.ApplyModifiedProperties();

            Directory.CreateDirectory("Assets/APBN/Scenes");
            EditorSceneManager.SaveScene(scene, "Assets/APBN/Scenes/MainMenu.unity");
            AssetDatabase.SaveAssets();
            Debug.Log("APBN: MainMenu scene rebuilt (New Game / Continue / Buku Kosakata / Settings / Exit).");
        }

        static BukuAyahTracker BuildBukuAyahTracker(Transform parent, Vector2 pos)
        {
            var root = new GameObject("BukuAyahTracker");
            var rootRt = root.AddComponent<RectTransform>();
            rootRt.SetParent(parent, false);
            rootRt.sizeDelta = new Vector2(900, 130);
            rootRt.anchoredPosition = pos;

            var container = new GameObject("Pages", typeof(RectTransform), typeof(HorizontalLayoutGroup));
            var containerRt = (RectTransform)container.transform;
            containerRt.SetParent(rootRt, false);
            containerRt.anchorMin = new Vector2(0.5f, 0.5f);
            containerRt.anchorMax = new Vector2(0.5f, 0.5f);
            containerRt.sizeDelta = new Vector2(780, 100);
            containerRt.anchoredPosition = Vector2.zero;
            var layout = container.GetComponent<HorizontalLayoutGroup>();
            layout.spacing = 18f;
            layout.childAlignment = TextAnchor.MiddleCenter;
            layout.childControlWidth = true;
            layout.childControlHeight = true;
            layout.childForceExpandWidth = false;
            layout.childForceExpandHeight = false;

            // Page prefab: small circle + number label
            var pagePrefab = new GameObject("PagePrefab", typeof(RectTransform), typeof(Image));
            var pageRt = (RectTransform)pagePrefab.transform;
            pageRt.sizeDelta = new Vector2(58, 58);
            pagePrefab.GetComponent<Image>().color = new Color(0.78f, 0.74f, 0.68f, 0.45f);
            var pageLabel = Label(pagePrefab.transform, "1", 22, Vector2.zero, new Vector2(58, 58));
            pageLabel.color = new Color(0.12f, 0.08f, 0.04f);
            pagePrefab.transform.SetParent(rootRt, false);
            pagePrefab.SetActive(false);

            var tracker = root.AddComponent<BukuAyahTracker>();
            var trackerSo = new SerializedObject(tracker);
            trackerSo.FindProperty("pagePrefab").objectReferenceValue = pagePrefab;
            trackerSo.FindProperty("container").objectReferenceValue = container;
            trackerSo.ApplyModifiedProperties();

            return tracker;
        }

        static TMP_InputField BuildSearchInput(Transform parent, string name, Vector2 pos)
        {
            var go = Panel(name, parent, new Color(1f, 0.96f, 0.84f, 0.96f), pos, new Vector2(820, 80));
            var input = go.AddComponent<TMP_InputField>();
            var text = Label(go.transform, "", 30, Vector2.zero, new Vector2(760, 62));
            text.alignment = TextAlignmentOptions.Left;
            text.color = new Color(0.12f, 0.08f, 0.04f);
            var placeholder = Label(go.transform, "Cari kosakata...", 28, Vector2.zero, new Vector2(760, 62));
            placeholder.alignment = TextAlignmentOptions.Left;
            placeholder.color = new Color(0.45f, 0.36f, 0.24f, 0.75f);
            input.textComponent = text;
            input.placeholder = placeholder;
            return input;
        }

        static GameObject BuildScrollPanel(Transform parent, string name, string title,
            out TMP_Text contentText, MainMenuController controller, string closeMethod)
        {
            var panel = Panel(name, parent, PanelBg, Vector2.zero, new Vector2(1080, 1920));
            Label(panel.transform, title, 52, new Vector2(0, 800), new Vector2(900, 90)).color = PanelCard;
            var viewport = Panel("Viewport", panel.transform, new Color(0.96f, 0.92f, 0.82f, 0.92f), new Vector2(0, 20), new Vector2(900, 1320));
            var mask = viewport.AddComponent<Mask>();
            mask.showMaskGraphic = true;

            var content = new GameObject("Content", typeof(RectTransform));
            content.transform.SetParent(viewport.transform, false);
            var contentRt = (RectTransform)content.transform;
            contentRt.anchorMin = new Vector2(0, 1);
            contentRt.anchorMax = new Vector2(1, 1);
            contentRt.pivot = new Vector2(0.5f, 1);
            contentRt.anchoredPosition = Vector2.zero;
            contentRt.sizeDelta = new Vector2(-50, 4200);

            contentText = Label(content.transform, "", 30, new Vector2(0, -20), new Vector2(820, 4160));
            contentText.alignment = TextAlignmentOptions.TopLeft;
            contentText.color = new Color(0.12f, 0.08f, 0.04f);

            var scroll = panel.AddComponent<ScrollRect>();
            scroll.viewport = (RectTransform)viewport.transform;
            scroll.content = contentRt;
            scroll.horizontal = false;
            scroll.vertical = true;
            scroll.movementType = ScrollRect.MovementType.Clamped;

            var close = Button("CloseButton", panel.transform, "Tutup", new Vector2(0, -780), new Vector2(360, 100));
            // closeMethod is wired by caller via reflection-free explicit switch
            if (closeMethod == "CloseBukuKosakata")
                UnityEventTools.AddPersistentListener(close.GetComponent<Button>().onClick, controller.CloseBukuKosakata);
            else if (closeMethod == "CloseAchievements")
                UnityEventTools.AddPersistentListener(close.GetComponent<Button>().onClick, controller.CloseAchievements);
            return panel;
        }

        static void WireChapterJson(SerializedProperty prop)
        {
            var guids = AssetDatabase.FindAssets("t:TextAsset", new[] { "Assets/APBN/Data" });
            var paths = new System.Collections.Generic.List<string>();
            foreach (var g in guids)
            {
                var p = AssetDatabase.GUIDToAssetPath(g);
                var file = Path.GetFileName(p);
                // only the canonical chapter_NN.json files, in order
                if (System.Text.RegularExpressions.Regex.IsMatch(file, @"^chapter_\d{2}\.json$"))
                    paths.Add(p);
            }
            paths.Sort();
            prop.arraySize = paths.Count;
            for (int i = 0; i < paths.Count; i++)
                prop.GetArrayElementAtIndex(i).objectReferenceValue =
                    AssetDatabase.LoadAssetAtPath<TextAsset>(paths[i]);
        }

        static void BuildMenuSfxBus()
        {
            var go = new GameObject("SfxBus", typeof(AudioSource), typeof(SfxBus));
            var sfx = go.GetComponent<SfxBus>();
            var so = new SerializedObject(sfx);
            so.FindProperty("source").objectReferenceValue = go.GetComponent<AudioSource>();
            so.FindProperty("click").objectReferenceValue = AssetDatabase.LoadAssetAtPath<AudioClip>("Assets/APBN/Audio/click.wav");
            so.FindProperty("correct").objectReferenceValue = AssetDatabase.LoadAssetAtPath<AudioClip>("Assets/APBN/Audio/correct.wav");
            so.FindProperty("wrong").objectReferenceValue = AssetDatabase.LoadAssetAtPath<AudioClip>("Assets/APBN/Audio/wrong.wav");
            so.FindProperty("complete").objectReferenceValue = AssetDatabase.LoadAssetAtPath<AudioClip>("Assets/APBN/Audio/complete.wav");
            so.ApplyModifiedProperties();
        }

        static GameObject BuildMenuMusicBus()
        {
            var go = new GameObject("MusicBus", typeof(MusicBus));
            var mb = go.GetComponent<MusicBus>();
            var so = new SerializedObject(mb);

            // Two AudioSources for crossfade
            var srcA = go.AddComponent<AudioSource>();
            srcA.playOnAwake = false;
            srcA.loop = true;
            so.FindProperty("sourceA").objectReferenceValue = srcA;

            var srcB = go.AddComponent<AudioSource>();
            srcB.playOnAwake = false;
            srcB.loop = true;
            so.FindProperty("sourceB").objectReferenceValue = srcB;

            // Wire all 12 audio clips
            so.FindProperty("T01_mainTheme").objectReferenceValue            = AssetDatabase.LoadAssetAtPath<AudioClip>("Assets/APBN/Audio/Music/T01_mainTheme.mp3");
            so.FindProperty("T02_suratTerakhirAyah").objectReferenceValue    = AssetDatabase.LoadAssetAtPath<AudioClip>("Assets/APBN/Audio/Music/T02_suratTerakhirAyah.mp3");
            so.FindProperty("T03_desaPagi").objectReferenceValue             = AssetDatabase.LoadAssetAtPath<AudioClip>("Assets/APBN/Audio/Music/T03_desaPagi.mp3");
            so.FindProperty("T04_paonHangat").objectReferenceValue           = AssetDatabase.LoadAssetAtPath<AudioClip>("Assets/APBN/Audio/Music/T04_paonHangat.mp3");
            so.FindProperty("T05_natahSore").objectReferenceValue            = AssetDatabase.LoadAssetAtPath<AudioClip>("Assets/APBN/Audio/Music/T05_natahSore.mp3");
            so.FindProperty("T06_pasarDesa").objectReferenceValue            = AssetDatabase.LoadAssetAtPath<AudioClip>("Assets/APBN/Audio/Music/T06_pasarDesa.mp3");
            so.FindProperty("T07_kamarAyah").objectReferenceValue            = AssetDatabase.LoadAssetAtPath<AudioClip>("Assets/APBN/Audio/Music/T07_kamarAyah.mp3");
            so.FindProperty("T08_puzzleLoop").objectReferenceValue           = AssetDatabase.LoadAssetAtPath<AudioClip>("Assets/APBN/Audio/Music/T08_puzzleLoop.mp3");
            so.FindProperty("T09_rekonsiliasi").objectReferenceValue         = AssetDatabase.LoadAssetAtPath<AudioClip>("Assets/APBN/Audio/Music/T09_rekonsiliasi.mp3");
            so.FindProperty("T10_epilog").objectReferenceValue               = AssetDatabase.LoadAssetAtPath<AudioClip>("Assets/APBN/Audio/Music/T10_epilog.mp3");
            so.FindProperty("SFX01_success").objectReferenceValue            = AssetDatabase.LoadAssetAtPath<AudioClip>("Assets/APBN/Audio/Music/SFX01_success.mp3");
            so.FindProperty("SFX02_wrong").objectReferenceValue              = AssetDatabase.LoadAssetAtPath<AudioClip>("Assets/APBN/Audio/Music/SFX02_wrong.mp3");

            so.ApplyModifiedProperties();
            return go;
        }
        static GameObject NewCanvas(){var go=new GameObject("Canvas",typeof(Canvas),typeof(CanvasScaler),typeof(GraphicRaycaster));go.GetComponent<Canvas>().renderMode=RenderMode.ScreenSpaceOverlay;var s=go.GetComponent<CanvasScaler>();s.uiScaleMode=CanvasScaler.ScaleMode.ScaleWithScreenSize;s.referenceResolution=new Vector2(1080,1920);s.matchWidthOrHeight=.5f;return go;}
        static GameObject RawTexture(string n,Transform p,string assetPath,Vector2 pos,Vector2 size){var go=new GameObject(n,typeof(RectTransform),typeof(CanvasRenderer),typeof(RawImage));go.transform.SetParent(p,false);var rt=(RectTransform)go.transform;rt.sizeDelta=size;rt.anchoredPosition=pos;var raw=go.GetComponent<RawImage>();raw.texture=AssetDatabase.LoadAssetAtPath<Texture2D>(assetPath);raw.color=raw.texture!=null?Color.white:BgTop;return go;}
        static GameObject Panel(string n,Transform p,Color c,Vector2 pos,Vector2 size){var go=new GameObject(n,typeof(RectTransform),typeof(CanvasRenderer),typeof(Image));go.transform.SetParent(p,false);var rt=(RectTransform)go.transform;rt.sizeDelta=size;rt.anchoredPosition=pos;go.GetComponent<Image>().color=c;return go;}
        static TMP_Text Label(Transform p,string text,int size,Vector2 pos,Vector2 wh){var go=new GameObject("Label",typeof(RectTransform),typeof(CanvasRenderer),typeof(TextMeshProUGUI));go.transform.SetParent(p,false);var rt=(RectTransform)go.transform;rt.sizeDelta=wh;rt.anchoredPosition=pos;var tmp=go.GetComponent<TextMeshProUGUI>();tmp.text=text;tmp.fontSize=size;tmp.alignment=TextAlignmentOptions.Center;tmp.color=Color.black;return tmp;}
        static GameObject Button(string n, Transform p, string text, Vector2 pos, Vector2 size)
        {
            // Sprite-based button using selection_bg.png. Falls back to flat
            // gold panel automatically if the sprite is missing (handled in
            // APBNUIComponents.BuildChoiceButton).
            var refs = APBN.EditorTools.APBNUIComponents.BuildChoiceButton(p, text, pos, size);
            refs.root.name = n;
            return refs.root;
        }

        static void AddBaliFrame(Transform parent, Vector2 pos, Vector2 size)
        {
            var gold = new Color(1f, 0.78f, 0.28f, 0.78f);
            Decor(Panel("BaliFrameTop", parent, gold, pos + new Vector2(0, size.y * 0.5f), new Vector2(size.x, 8)));
            Decor(Panel("BaliFrameBottom", parent, gold, pos - new Vector2(0, size.y * 0.5f), new Vector2(size.x, 8)));
            Decor(Panel("BaliFrameLeft", parent, gold, pos - new Vector2(size.x * 0.5f, 0), new Vector2(8, size.y)));
            Decor(Panel("BaliFrameRight", parent, gold, pos + new Vector2(size.x * 0.5f, 0), new Vector2(8, size.y)));
        }

        static void AddBaliMotif(Transform parent, Vector2 pos, float width)
        {
            // Bali ornament band PNG (2816x1536, transparent, tileable). When
            // present, render a single horizontal Image; otherwise fall back to
            // the procedural dot+line strip.
            var motifSprite = Resources.Load<Sprite>("APBN/Menu/menu_bali_motif");
            if (motifSprite != null)
            {
                var go = new GameObject("BaliMotifBand", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
                go.transform.SetParent(parent, false);
                var rt = (RectTransform)go.transform;
                // Native band aspect ~2816/1536 = 1.83. Keep the ornament
                // proportional and slim — clamp band height to ~52px so it
                // reads as a header strip, not a billboard.
                float bandHeight = Mathf.Clamp(width / (2816f / 1536f), 36f, 64f);
                rt.sizeDelta = new Vector2(width, bandHeight);
                rt.anchoredPosition = pos;
                var img = go.GetComponent<Image>();
                img.sprite = motifSprite;
                img.type = Image.Type.Simple;
                img.preserveAspect = false;
                img.raycastTarget = false;
                img.color = Color.white;
                return;
            }

            var line = new Color(1f, 0.72f, 0.24f, 0.38f);
            Decor(Panel("BaliMotifLine", parent, line, pos, new Vector2(width, 6)));
            const int count = 7;
            for (int i = 0; i < count; i++)
            {
                float x = -width * 0.42f + i * (width * 0.84f / (count - 1));
                Decor(Panel("BaliMotifDot", parent, line, pos + new Vector2(x, 0), new Vector2(36, 36)));
            }
        }

        static void AddInnerLine(Transform parent, Vector2 size)
        {
            Decor(Panel("ButtonInnerTop", parent, new Color(1f, 0.92f, 0.58f, 0.55f), new Vector2(0, size.y * 0.5f - 10), new Vector2(size.x - 36, 4)));
            Decor(Panel("ButtonInnerBottom", parent, new Color(0.45f, 0.20f, 0.05f, 0.30f), new Vector2(0, -size.y * 0.5f + 10), new Vector2(size.x - 36, 4)));
        }

        static GameObject Decor(GameObject go){go.GetComponent<Image>().raycastTarget=false;return go;}

        static Toggle BuildToggle(Transform parent, string name, Vector2 pos)
        {
            var go = new GameObject(name, typeof(RectTransform), typeof(Toggle));
            go.transform.SetParent(parent, false);
            var rt = (RectTransform)go.transform;
            rt.sizeDelta = new Vector2(90, 90);
            rt.anchoredPosition = pos;

            var bg = Panel("Background", go.transform, new Color(0.96f, 0.92f, 0.82f), Vector2.zero, new Vector2(90, 90));
            var check = Panel("Checkmark", bg.transform, new Color(0.22f, 0.62f, 0.35f), Vector2.zero, new Vector2(64, 64));

            var toggle = go.GetComponent<Toggle>();
            toggle.targetGraphic = bg.GetComponent<Image>();
            toggle.graphic = check.GetComponent<Image>();
            toggle.isOn = true;
            return toggle;
        }

        static Slider BuildSlider(Transform parent, string name, Vector2 pos)
        {
            var go = new GameObject(name, typeof(RectTransform), typeof(Slider));
            go.transform.SetParent(parent, false);
            var rt = (RectTransform)go.transform;
            rt.sizeDelta = new Vector2(420, 60);
            rt.anchoredPosition = pos;

            var bg = Panel("Background", go.transform, new Color(0.3f, 0.24f, 0.16f), Vector2.zero, new Vector2(420, 24));
            var fillArea = new GameObject("Fill Area", typeof(RectTransform));
            fillArea.transform.SetParent(go.transform, false);
            var faRt = (RectTransform)fillArea.transform;
            faRt.anchorMin = new Vector2(0f, 0.5f); faRt.anchorMax = new Vector2(1f, 0.5f);
            faRt.sizeDelta = new Vector2(-30, 24); faRt.anchoredPosition = Vector2.zero;
            var fill = Panel("Fill", fillArea.transform, ButtonGold, Vector2.zero, new Vector2(20, 24));
            var fillRt = (RectTransform)fill.transform;
            fillRt.anchorMin = new Vector2(0f, 0f); fillRt.anchorMax = new Vector2(1f, 1f);
            fillRt.sizeDelta = new Vector2(10, 0);

            var handleArea = new GameObject("Handle Slide Area", typeof(RectTransform));
            handleArea.transform.SetParent(go.transform, false);
            var haRt = (RectTransform)handleArea.transform;
            haRt.anchorMin = new Vector2(0f, 0f); haRt.anchorMax = new Vector2(1f, 1f);
            haRt.sizeDelta = new Vector2(-30, 0); haRt.anchoredPosition = Vector2.zero;
            var handle = Panel("Handle", handleArea.transform, new Color(0.98f, 0.96f, 0.9f), Vector2.zero, new Vector2(48, 48));

            var slider = go.GetComponent<Slider>();
            slider.fillRect = fillRt;
            slider.handleRect = (RectTransform)handle.transform;
            slider.targetGraphic = handle.GetComponent<Image>();
            slider.direction = Slider.Direction.LeftToRight;
            slider.minValue = 0f; slider.maxValue = 1f; slider.value = 1f;
            return slider;
        }
    }
}
