using TMPro;
using UnityEditor;
using UnityEditor.Events;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem.UI;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace APBN.EditorTools
{
    public static class APBNRuntimeSceneBuilder
    {
        [MenuItem("APBN/Build Universal Chapter Scene")]
        public static void Build()
        {
            var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            var canvasGo = NewCanvas();
            new GameObject("EventSystem", typeof(EventSystem), typeof(InputSystemUIInputModule));
            var sfxGo = new GameObject("SfxBus", typeof(AudioSource), typeof(SfxBus));
            var sfx = sfxGo.GetComponent<SfxBus>();
            var sfxSo = new SerializedObject(sfx);
            sfxSo.FindProperty("source").objectReferenceValue = sfxGo.GetComponent<AudioSource>();
            sfxSo.FindProperty("click").objectReferenceValue = AssetDatabase.LoadAssetAtPath<AudioClip>("Assets/APBN/Audio/click.wav");
            sfxSo.FindProperty("correct").objectReferenceValue = AssetDatabase.LoadAssetAtPath<AudioClip>("Assets/APBN/Audio/correct.wav");
            sfxSo.FindProperty("wrong").objectReferenceValue = AssetDatabase.LoadAssetAtPath<AudioClip>("Assets/APBN/Audio/wrong.wav");
            sfxSo.FindProperty("complete").objectReferenceValue = AssetDatabase.LoadAssetAtPath<AudioClip>("Assets/APBN/Audio/complete.wav");
            sfxSo.ApplyModifiedProperties();

            Panel("BG", canvasGo.transform, new Color(0.48f, 0.68f, 0.48f), Vector2.zero, new Vector2(1080, 1920));
            var bg = canvasGo.transform.GetChild(canvasGo.transform.childCount - 1).GetComponent<Image>();

            var titleCard = Panel("TitleCard", canvasGo.transform, new Color(0.05f, 0.04f, 0.02f, 0.94f), Vector2.zero, new Vector2(1080, 1920));
            titleCard.AddComponent<CanvasGroup>();
            Panel("TitleFrame", titleCard.transform, new Color(0.96f, 0.92f, 0.82f, 0.12f), Vector2.zero, new Vector2(900, 520));
            AddBaliFrame(titleCard.transform, Vector2.zero, new Vector2(930, 550));
            Label(titleCard.transform, "Adventure Paradise of Bali Nusantara", 30, new Vector2(0, 250), new Vector2(900, 60)).color = new Color(1f, 0.82f, 0.34f);
            var title = Label(titleCard.transform, "Chapter", 54, new Vector2(0, 90), new Vector2(900, 150));
            title.color = new Color(1f, 0.92f, 0.72f);
            var locLabel = Label(titleCard.transform, "Location", 34, new Vector2(0, -80), new Vector2(900, 80));
            locLabel.color = new Color(0.96f, 0.92f, 0.82f);
            Label(titleCard.transform, "Rahajeng Rawuh", 34, new Vector2(0, -210), new Vector2(700, 70)).color = new Color(1f, 0.86f, 0.38f);
            titleCard.SetActive(false);

            var progressBadge = Panel("ChapterProgressBadge", canvasGo.transform, new Color(0.08f, 0.06f, 0.04f, 0.82f), new Vector2(0, 875), new Vector2(760, 70));
            var chapterProgress = Label(progressBadge.transform, "Chapter 0/12", 28, Vector2.zero, new Vector2(560, 58));
            chapterProgress.color = new Color(1f, 0.88f, 0.58f);
            chapterProgress.alignment = TextAlignmentOptions.Left;

            var loveMeter = Label(progressBadge.transform, "Canang Love Meter [----] 0/4", 22, new Vector2(70, -2), new Vector2(430, 48));
            loveMeter.color = new Color(1f, 0.72f, 0.76f);
            loveMeter.alignment = TextAlignmentOptions.Center;
            var pauseBtn = Button("PauseButton", progressBadge.transform, "II", new Vector2(345, 0), new Vector2(70, 58));
            pauseBtn.GetComponentInChildren<TMP_Text>().fontSize = 36;

            var charRoot = new GameObject("Characters", typeof(RectTransform));
            charRoot.transform.SetParent(canvasGo.transform, false);
            ((RectTransform)charRoot.transform).sizeDelta = new Vector2(1080, 600);
            ((RectTransform)charRoot.transform).anchoredPosition = new Vector2(0, 250);

            var puzzleRoot = Panel("PuzzleRoot", canvasGo.transform, new Color(0.86f, 0.72f, 0.48f), new Vector2(0, 0), new Vector2(1080, 1920));
            AddBaliMotif(puzzleRoot.transform, new Vector2(0, 910), 980);
            AddBaliMotif(puzzleRoot.transform, new Vector2(0, -910), 980);
            Panel("PuzzleFeedbackShadow", puzzleRoot.transform, new Color(0.05f, 0.03f, 0.01f, 0.35f), new Vector2(0, 782), new Vector2(980, 126));
            var feedbackCard = Panel("PuzzleFeedbackCard", puzzleRoot.transform, new Color(0.98f, 0.93f, 0.78f, 0.96f), new Vector2(0, 792), new Vector2(980, 126));
            var feedback = Label(feedbackCard.transform, "Puzzle", 30, Vector2.zero, new Vector2(910, 96));
            feedback.color = new Color(0.16f, 0.10f, 0.04f);
            var puzzleArea = Panel("PuzzleArea", puzzleRoot.transform, new Color(0.68f, 0.48f, 0.28f, 0.92f), new Vector2(0, 250), new Vector2(940, 860));
            AddBaliFrame(puzzleRoot.transform, new Vector2(0, 250), new Vector2(960, 880));
            var areaLabel = Label(puzzleArea.transform, "Susun Urutan", 30, new Vector2(0, 380), new Vector2(860, 58));
            areaLabel.color = new Color(0.12f, 0.08f, 0.04f);
            areaLabel.raycastTarget = false;
            var tray = Panel("ItemTray", puzzleRoot.transform, new Color(0.35f, 0.28f, 0.22f), new Vector2(0, -600), new Vector2(980, 360));
            var trayLabel = Label(tray.transform, "Pilihan Jawaban", 28, new Vector2(0, 145), new Vector2(860, 50));
            trayLabel.color = new Color(1f, 0.88f, 0.58f);
            trayLabel.raycastTarget = false;
            var complete = Panel("CompleteRoot", puzzleRoot.transform, new Color(0.18f, 0.40f, 0.24f, 0.97f), Vector2.zero, new Vector2(940, 720));
            AddBaliFrame(complete.transform, Vector2.zero, new Vector2(960, 740));
            Label(complete.transform, "CHAPTER RAMPUNG", 44, new Vector2(0, 270), new Vector2(880, 80)).color = new Color(1f, 0.86f, 0.38f);
            Label(complete.transform, "Rahayu", 38, new Vector2(0, 200), new Vector2(760, 70)).color = new Color(1f, 0.92f, 0.62f);
            var rewardCard = Panel("RewardCard", complete.transform, new Color(0.96f, 0.92f, 0.82f, 0.96f), new Vector2(0, 30), new Vector2(820, 330));
            Label(rewardCard.transform, "Kosakata Baru", 30, new Vector2(0, 125), new Vector2(760, 55)).color = new Color(0.22f, 0.14f, 0.06f);
            var reward = Label(rewardCard.transform, "Kosakata", 24, new Vector2(0, -25), new Vector2(760, 245));
            reward.color = new Color(0.12f, 0.08f, 0.04f);
            var restart = Button("RestartButton", complete.transform, "Ulangi", new Vector2(-310, -275), new Vector2(230, 85));
            var nextChapter = Button("NextChapterButton", complete.transform, "Next", new Vector2(0, -275), new Vector2(230, 85));
            var menu = Button("MenuButton", complete.transform, "Menu", new Vector2(310, -275), new Vector2(230, 85));
            puzzleRoot.SetActive(false);
            complete.SetActive(false);

            var fade = Panel("FadeOverlay", canvasGo.transform, Color.black, Vector2.zero, new Vector2(1080, 1920));
            fade.AddComponent<CanvasGroup>().alpha = 0f;
            fade.GetComponent<CanvasGroup>().blocksRaycasts = false;
            fade.transform.SetAsLastSibling();

            var dialogShadow = Panel("DialogShadow", canvasGo.transform, new Color(0.03f, 0.02f, 0.01f, 0.45f), new Vector2(0, -705), new Vector2(1020, 430));
            dialogShadow.GetComponent<Image>().raycastTarget = false;
            var dialog = Panel("DialogRoot", canvasGo.transform, new Color(0.10f, 0.055f, 0.025f, 0.95f), new Vector2(0, -690), new Vector2(1000, 420));
            AddBaliFrame(canvasGo.transform, new Vector2(0, -690), new Vector2(1020, 440));
            var speakerBadge = Panel("SpeakerBadge", dialog.transform, new Color(1f, 0.78f, 0.28f, 0.96f), new Vector2(-345, 145), new Vector2(300, 72));
            var speaker = Label(speakerBadge.transform, "Speaker", 34, Vector2.zero, new Vector2(280, 64));
            speaker.color = new Color(0.16f, 0.09f, 0.03f);
            var textCard = Panel("StoryTextCard", dialog.transform, new Color(0.96f, 0.92f, 0.82f, 0.96f), new Vector2(0, 10), new Vector2(900, 205));
            var body = Label(textCard.transform, "Text", 32, Vector2.zero, new Vector2(840, 170));
            body.color = new Color(0.12f, 0.08f, 0.04f);
            body.alignment = TextAlignmentOptions.MidlineLeft;
            var skipHint = Label(dialog.transform, "Tap Next to skip typing", 22, new Vector2(-320, -145), new Vector2(310, 60));
            skipHint.color = new Color(0.96f, 0.82f, 0.50f, 0.78f);
            skipHint.alignment = TextAlignmentOptions.Left;
            var figureOut = Button("FigureOutButton", dialog.transform, "Figure Out", new Vector2(60, -145), new Vector2(260, 86));
            var next = Button("NextButton", dialog.transform, "Lanjut", new Vector2(350, -145), new Vector2(230, 86));
            fade.transform.SetAsLastSibling();

            var tutorialRoot = Panel("TutorialOverlay", canvasGo.transform, new Color(0.04f, 0.03f, 0.02f, 0.82f), Vector2.zero, new Vector2(1080, 1920));
            var tutorialCard = Panel("TutorialCard", tutorialRoot.transform, new Color(0.96f, 0.92f, 0.82f, 0.98f), Vector2.zero, new Vector2(860, 520));
            AddBaliFrame(tutorialCard.transform, Vector2.zero, new Vector2(880, 540));
            var tutorialTitle = Label(tutorialCard.transform, "Pituduh", 46, new Vector2(0, 150), new Vector2(780, 80));
            var tutorialBody = Label(tutorialCard.transform, "Tutorial text", 32, new Vector2(0, 30), new Vector2(760, 170));
            var tutorialNext = Button("TutorialNextButton", tutorialCard.transform, "Mengerti", new Vector2(0, -155), new Vector2(340, 90));
            var tutorial = tutorialRoot.AddComponent<TutorialOverlay>();
            var tutorialSo = new SerializedObject(tutorial);
            tutorialSo.FindProperty("root").objectReferenceValue = tutorialRoot;
            tutorialSo.FindProperty("titleText").objectReferenceValue = tutorialTitle;
            tutorialSo.FindProperty("bodyText").objectReferenceValue = tutorialBody;
            tutorialSo.FindProperty("nextButton").objectReferenceValue = tutorialNext.GetComponent<Button>();
            tutorialSo.ApplyModifiedProperties();
            tutorialRoot.transform.SetAsLastSibling();
            tutorialRoot.SetActive(false);

            var achievementRoot = Panel("AchievementPopup", canvasGo.transform, new Color(0.08f, 0.06f, 0.04f, 0.96f), new Vector2(0, 720), new Vector2(860, 190));
            Label(achievementRoot.transform, "Achievement", 34, new Vector2(0, 45), new Vector2(800, 60)).color = new Color(1f, 0.86f, 0.38f);
            var achBody = Label(achievementRoot.transform, "Unlocked", 26, new Vector2(0, -35), new Vector2(800, 70));
            achBody.color = new Color(0.96f, 0.92f, 0.82f);
            var ach = achievementRoot.AddComponent<AchievementBus>();
            var achSo = new SerializedObject(ach);
            achSo.FindProperty("popupRoot").objectReferenceValue = achievementRoot;
            achSo.FindProperty("titleText").objectReferenceValue = achievementRoot.transform.GetChild(0).GetComponent<TMP_Text>();
            achSo.FindProperty("bodyText").objectReferenceValue = achBody;
            achSo.ApplyModifiedProperties();
            achievementRoot.transform.SetAsLastSibling();
            achievementRoot.SetActive(false);

            // ---- Pause Overlay ----
            var pauseRoot = Panel("PauseOverlay", canvasGo.transform, new Color(0.06f, 0.04f, 0.02f, 0.96f), Vector2.zero, new Vector2(1080, 1920));
            AddBaliFrame(pauseRoot.transform, Vector2.zero, new Vector2(980, 740));
            var pauseCard = Panel("PauseCard", pauseRoot.transform, new Color(0.14f, 0.08f, 0.04f, 0.95f), Vector2.zero, new Vector2(860, 620));
            AddBaliFrame(pauseCard.transform, Vector2.zero, new Vector2(880, 640));
            Label(pauseCard.transform, "Jeda", 56, new Vector2(0, 200), new Vector2(780, 90)).color = new Color(1f, 0.86f, 0.38f);
            AddBaliMotif(pauseCard.transform, new Vector2(0, 120), 720);
            var resumeBtn = Button("PauseResumeButton", pauseCard.transform, "Lanjutkan", new Vector2(0, 30), new Vector2(460, 110));
            var pauseRestart = Button("PauseRestartButton", pauseCard.transform, "Ulangi Chapter", new Vector2(0, -120), new Vector2(460, 110));
            var pauseMenu = Button("PauseMenuButton", pauseCard.transform, "Menu Utama", new Vector2(0, -270), new Vector2(460, 110));
            pauseRoot.transform.SetAsLastSibling();
            pauseRoot.SetActive(false);

            // ---- Branch Choice UI ----
            var branchRoot = Panel("BranchChoiceRoot", canvasGo.transform, new Color(0.10f, 0.06f, 0.03f, 0.96f), new Vector2(0, -690), new Vector2(1000, 420));
            AddBaliFrame(canvasGo.transform, new Vector2(0, -690), new Vector2(1020, 440));
            var branchQ = Label(branchRoot.transform, "Question", 30, new Vector2(0, 90), new Vector2(900, 100));
            branchQ.alignment = TextAlignmentOptions.Top;
            branchQ.color = new Color(0.96f, 0.92f, 0.82f);
            var branchBtn1 = Button("BranchBtn1", branchRoot.transform, "Choice 1", new Vector2(0, -35), new Vector2(800, 75));
            var branchBtn2 = Button("BranchBtn2", branchRoot.transform, "Choice 2", new Vector2(0, -130), new Vector2(800, 75));
            var branchBtn3 = Button("BranchBtn3", branchRoot.transform, "Choice 3", new Vector2(0, -225), new Vector2(800, 75));
            branchRoot.transform.SetAsLastSibling();
            branchRoot.SetActive(false);

            var runtimeGo = new GameObject("ChapterRuntime");
            var runtime = runtimeGo.AddComponent<ChapterRuntime>();
            var so = new SerializedObject(runtime);
            so.FindProperty("titleText").objectReferenceValue = title;
            so.FindProperty("speakerText").objectReferenceValue = speaker;
            so.FindProperty("bodyText").objectReferenceValue = body;
            so.FindProperty("feedbackText").objectReferenceValue = feedback;
            so.FindProperty("rewardText").objectReferenceValue = reward;
            so.FindProperty("dialogRoot").objectReferenceValue = dialog;
            so.FindProperty("puzzleRoot").objectReferenceValue = puzzleRoot;
            so.FindProperty("completeRoot").objectReferenceValue = complete;
            so.FindProperty("characterRoot").objectReferenceValue = charRoot.transform;
            so.FindProperty("puzzleArea").objectReferenceValue = puzzleArea.transform;
            so.FindProperty("itemTray").objectReferenceValue = tray.transform;
            so.FindProperty("nextButton").objectReferenceValue = next.GetComponent<Button>();
            so.FindProperty("nextChapterLabel").objectReferenceValue = nextChapter.GetComponentInChildren<TMP_Text>();
            so.FindProperty("fadeOverlay").objectReferenceValue = fade.GetComponent<CanvasGroup>();
            so.FindProperty("bgImage").objectReferenceValue = bg;
            so.FindProperty("locationLabel").objectReferenceValue = locLabel;
            so.FindProperty("chapterProgressLabel").objectReferenceValue = chapterProgress;
            so.FindProperty("loveMeterLabel").objectReferenceValue = loveMeter;
            so.FindProperty("figureOutButton").objectReferenceValue = figureOut.GetComponent<Button>();
            so.FindProperty("figureOutLabel").objectReferenceValue = figureOut.GetComponentInChildren<TMP_Text>();
            so.FindProperty("titleCard").objectReferenceValue = titleCard;
            so.FindProperty("tutorialOverlay").objectReferenceValue = tutorial;
            so.FindProperty("pauseOverlay").objectReferenceValue = pauseRoot;
            so.FindProperty("branchChoiceRoot").objectReferenceValue = branchRoot;
            so.FindProperty("branchQuestionText").objectReferenceValue = branchQ;
            so.FindProperty("branchBtn1Text").objectReferenceValue = branchBtn1.GetComponentInChildren<TMP_Text>();
            so.FindProperty("branchBtn2Text").objectReferenceValue = branchBtn2.GetComponentInChildren<TMP_Text>();
            so.FindProperty("branchBtn3Text").objectReferenceValue = branchBtn3.GetComponentInChildren<TMP_Text>();
            var arr = so.FindProperty("chapterJsonFiles");
            arr.arraySize = 13;
            for (int i = 0; i < 13; i++) arr.GetArrayElementAtIndex(i).objectReferenceValue = AssetDatabase.LoadAssetAtPath<TextAsset>($"Assets/APBN/Data/chapter_{i:00}.json");
            so.ApplyModifiedProperties();
            UnityEventTools.AddPersistentListener(next.GetComponent<Button>().onClick, runtime.NextDialog);
            UnityEventTools.AddPersistentListener(figureOut.GetComponent<Button>().onClick, runtime.FigureOut);
            UnityEventTools.AddPersistentListener(restart.GetComponent<Button>().onClick, runtime.RestartChapter);
            UnityEventTools.AddPersistentListener(nextChapter.GetComponent<Button>().onClick, runtime.NextChapter);
            UnityEventTools.AddPersistentListener(menu.GetComponent<Button>().onClick, runtime.BackToMenu);

            UnityEventTools.AddPersistentListener(pauseBtn.GetComponent<Button>().onClick, runtime.TogglePause);
            UnityEventTools.AddPersistentListener(resumeBtn.GetComponent<Button>().onClick, runtime.ClosePause);
            UnityEventTools.AddPersistentListener(pauseRestart.GetComponent<Button>().onClick, runtime.RestartChapter);
            UnityEventTools.AddPersistentListener(pauseMenu.GetComponent<Button>().onClick, runtime.BackToMenu);

            UnityEventTools.AddPersistentListener(branchBtn1.GetComponent<Button>().onClick, runtime.BranchChoice0);
            UnityEventTools.AddPersistentListener(branchBtn2.GetComponent<Button>().onClick, runtime.BranchChoice1);
            UnityEventTools.AddPersistentListener(branchBtn3.GetComponent<Button>().onClick, runtime.BranchChoice2);

            System.IO.Directory.CreateDirectory("Assets/APBN/Scenes");
            EditorSceneManager.SaveScene(scene, "Assets/APBN/Scenes/ChapterRuntime.unity");
            AssetDatabase.SaveAssets();
            Debug.Log("Built Assets/APBN/Scenes/ChapterRuntime.unity");
        }

        static GameObject NewCanvas()
        {
            var go = new GameObject("Canvas", typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
            go.GetComponent<Canvas>().renderMode = RenderMode.ScreenSpaceOverlay;
            var scaler = go.GetComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1080, 1920);
            scaler.matchWidthOrHeight = 0.5f;
            return go;
        }
        static GameObject Panel(string name, Transform parent, Color color, Vector2 pos, Vector2 size)
        {
            var go = new GameObject(name, typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
            go.transform.SetParent(parent, false);
            var rt = (RectTransform)go.transform; rt.sizeDelta = size; rt.anchoredPosition = pos;
            go.GetComponent<Image>().color = color; return go;
        }
        static TMP_Text Label(Transform parent, string text, int size, Vector2 pos, Vector2 wh)
        {
            var go = new GameObject("Label", typeof(RectTransform), typeof(CanvasRenderer), typeof(TextMeshProUGUI));
            go.transform.SetParent(parent, false);
            var rt = (RectTransform)go.transform; rt.sizeDelta = wh; rt.anchoredPosition = pos;
            var tmp = go.GetComponent<TextMeshProUGUI>(); tmp.text = text; tmp.fontSize = size; tmp.alignment = TextAlignmentOptions.Center; tmp.color = Color.black; return tmp;
        }
        static GameObject Button(string name, Transform parent, string text, Vector2 pos, Vector2 size)
        {
            var go = Panel(name, parent, new Color(1f, 0.78f, 0.28f), pos, size);
            AddInnerLine(go.transform, size);
            go.AddComponent<Button>();
            var label = Label(go.transform, text, 32, Vector2.zero, size);
            label.fontStyle = FontStyles.Bold;
            label.color = new Color(0.16f, 0.09f, 0.03f);
            return go;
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
            var line = new Color(1f, 0.72f, 0.24f, 0.34f);
            Decor(Panel("BaliMotifLine", parent, line, pos, new Vector2(width, 6)));
            const int count = 7;
            for (int i = 0; i < count; i++)
            {
                float x = -width * 0.42f + i * (width * 0.84f / (count - 1));
                Decor(Panel("BaliMotifDot", parent, line, pos + new Vector2(x, 0), new Vector2(34, 34)));
            }
        }

        static void AddInnerLine(Transform parent, Vector2 size)
        {
            Decor(Panel("ButtonInnerTop", parent, new Color(1f, 0.92f, 0.58f, 0.55f), new Vector2(0, size.y * 0.5f - 10), new Vector2(size.x - 28, 4)));
            Decor(Panel("ButtonInnerBottom", parent, new Color(0.45f, 0.20f, 0.05f, 0.30f), new Vector2(0, -size.y * 0.5f + 10), new Vector2(size.x - 28, 4)));
        }

        static GameObject Decor(GameObject go){go.GetComponent<Image>().raycastTarget=false;return go;}
    }
}
