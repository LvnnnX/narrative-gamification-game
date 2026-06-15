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
            if (EditorApplication.isPlayingOrWillChangePlaymode)
            {
                EditorUtility.DisplayDialog("APBN Build Scene",
                    "Keluar dari Play Mode dulu sebelum menjalankan builder ini.\n\nTekan Stop ▣ di toolbar Editor, terus coba lagi.",
                    "OK");
                return;
            }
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

            // ── MusicBus ──
            var musicGo = new GameObject("MusicBus", typeof(MusicBus));
            var mb = musicGo.GetComponent<MusicBus>();
            var mbSo = new SerializedObject(mb);
            var srcA = musicGo.AddComponent<AudioSource>();
            srcA.playOnAwake = false; srcA.loop = true;
            var srcB = musicGo.AddComponent<AudioSource>();
            srcB.playOnAwake = false; srcB.loop = true;
            mbSo.FindProperty("sourceA").objectReferenceValue = srcA;
            mbSo.FindProperty("sourceB").objectReferenceValue = srcB;
            mbSo.FindProperty("T01_mainTheme").objectReferenceValue            = AssetDatabase.LoadAssetAtPath<AudioClip>("Assets/APBN/Audio/Music/T01_mainTheme.mp3");
            mbSo.FindProperty("T02_suratTerakhirAyah").objectReferenceValue    = AssetDatabase.LoadAssetAtPath<AudioClip>("Assets/APBN/Audio/Music/T02_suratTerakhirAyah.mp3");
            mbSo.FindProperty("T03_desaPagi").objectReferenceValue             = AssetDatabase.LoadAssetAtPath<AudioClip>("Assets/APBN/Audio/Music/T03_desaPagi.mp3");
            mbSo.FindProperty("T04_paonHangat").objectReferenceValue           = AssetDatabase.LoadAssetAtPath<AudioClip>("Assets/APBN/Audio/Music/T04_paonHangat.mp3");
            mbSo.FindProperty("T05_natahSore").objectReferenceValue            = AssetDatabase.LoadAssetAtPath<AudioClip>("Assets/APBN/Audio/Music/T05_natahSore.mp3");
            mbSo.FindProperty("T06_pasarDesa").objectReferenceValue            = AssetDatabase.LoadAssetAtPath<AudioClip>("Assets/APBN/Audio/Music/T06_pasarDesa.mp3");
            mbSo.FindProperty("T07_kamarAyah").objectReferenceValue            = AssetDatabase.LoadAssetAtPath<AudioClip>("Assets/APBN/Audio/Music/T07_kamarAyah.mp3");
            mbSo.FindProperty("T08_puzzleLoop").objectReferenceValue           = AssetDatabase.LoadAssetAtPath<AudioClip>("Assets/APBN/Audio/Music/T08_puzzleLoop.mp3");
            mbSo.FindProperty("T09_rekonsiliasi").objectReferenceValue         = AssetDatabase.LoadAssetAtPath<AudioClip>("Assets/APBN/Audio/Music/T09_rekonsiliasi.mp3");
            mbSo.FindProperty("T10_epilog").objectReferenceValue               = AssetDatabase.LoadAssetAtPath<AudioClip>("Assets/APBN/Audio/Music/T10_epilog.mp3");
            mbSo.FindProperty("SFX01_success").objectReferenceValue            = AssetDatabase.LoadAssetAtPath<AudioClip>("Assets/APBN/Audio/Music/SFX01_success.mp3");
            mbSo.FindProperty("SFX02_wrong").objectReferenceValue              = AssetDatabase.LoadAssetAtPath<AudioClip>("Assets/APBN/Audio/Music/SFX02_wrong.mp3");
            mbSo.ApplyModifiedProperties();

            Panel("BG", canvasGo.transform, new Color(0.48f, 0.68f, 0.48f), Vector2.zero, new Vector2(1080, 1920));
            var bg = canvasGo.transform.GetChild(canvasGo.transform.childCount - 1).GetComponent<Image>();

            var titleCard = APBNUIComponents.BuildChapterTitleCard(canvasGo.transform, Vector2.zero,
                out var title, out var titleChapterId, out var titleRahajeng);
            // Add a "Location" label inline beneath the chapter title (not in vault prompt
            // but ChapterRuntime.locationLabel needs to point at something).
            var locLabel = Label(titleCard.transform, "Location", 32, new Vector2(0, -30), new Vector2(820, 60));
            locLabel.color = new Color(0.96f, 0.92f, 0.82f);
            titleCard.SetActive(false);

            // ---- HUD top bar (sprite-backed) ----
            // Background: hud_top_bar.png from vault. Replaces the old flat
            // dark panel. Holds chapter progress label only — love meter and
            // pause button are now standalone, anchored separately.
            var hudSprite = Resources.Load<Sprite>("APBN/UI/hud_top_bar");
            var progressBadge = new GameObject("ChapterProgressBadge",
                typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
            progressBadge.transform.SetParent(canvasGo.transform, false);
            var hudRt = (RectTransform)progressBadge.transform;
            hudRt.sizeDelta = new Vector2(1024, 110);
            hudRt.anchoredPosition = new Vector2(0, 875);
            var hudImg = progressBadge.GetComponent<Image>();
            if (hudSprite != null)
            {
                hudImg.sprite = hudSprite;
                hudImg.type = Image.Type.Simple;
                hudImg.preserveAspect = false;
                hudImg.color = Color.white;
                hudImg.raycastTarget = false;
            }
            else
            {
                hudImg.color = new Color(0.08f, 0.06f, 0.04f, 0.82f);
                Debug.LogWarning("[APBN] hud_top_bar.png not found at " +
                    "Assets/Resources/APBN/UI/hud_top_bar.png");
            }
            var chapterProgress = Label(progressBadge.transform, "Chapter 0", 30, Vector2.zero, new Vector2(700, 90));
            chapterProgress.color = new Color(1f, 0.92f, 0.66f);
            chapterProgress.alignment = TextAlignmentOptions.Center;
            chapterProgress.fontStyle = FontStyles.Bold;

            // Love meter label is no longer in the HUD (lives inside the
            // standalone love container at top-right). Keep an inactive
            // placeholder so existing wiring expectations don't break.
            var loveMeter = Label(progressBadge.transform, "", 1, Vector2.zero, new Vector2(1, 1));
            loveMeter.gameObject.SetActive(false);

            // Pause button is now an independent top-right widget (not nested
            // in the HUD bar) so it stays usable even if the bar is hidden.
            // Sprite-based: pause_button.png (522x677 native, ≈3:4 portrait).
            var pauseSprite = Resources.Load<Sprite>("APBN/UI/pause_button");
            var pauseBtnGo = new GameObject("PauseButton",
                typeof(RectTransform), typeof(CanvasRenderer), typeof(Image), typeof(Button));
            pauseBtnGo.transform.SetParent(canvasGo.transform, false);
            var pauseRt = (RectTransform)pauseBtnGo.transform;
            pauseRt.sizeDelta = new Vector2(100, 70);
            pauseRt.anchoredPosition = new Vector2(480, 750);
            var pauseImg = pauseBtnGo.GetComponent<Image>();
            if (pauseSprite != null)
            {
                pauseImg.sprite = pauseSprite;
                pauseImg.preserveAspect = true;
            }
            else
            {
                pauseImg.color = new Color(1f, 0.82f, 0.34f);
                Debug.LogWarning("[APBN] pause_button.png missing at Assets/Resources/APBN/UI/pause_button.png");
            }
            // Hidden TMP shim — keeps any GetComponentInChildren<TMP_Text>() wiring lookups safe.
            var pauseShim = new GameObject("LabelShim",
                typeof(RectTransform), typeof(CanvasRenderer), typeof(TMPro.TextMeshProUGUI));
            pauseShim.transform.SetParent(pauseBtnGo.transform, false);
            pauseShim.SetActive(false);
            var pauseBtn = pauseBtnGo;

            // Love container — top-right corner, below the pause button.
            // Visibility + stage swap is driven at runtime by ChapterRuntime
            // based on Affinity.Ayu (hidden until first successful interaction).
            var loveRefs = APBNUIComponents.BuildLoveContainer(canvasGo.transform, new Vector2(420, 760), new Vector2(220, 220));

            var charRoot = new GameObject("Characters", typeof(RectTransform));
            charRoot.transform.SetParent(canvasGo.transform, false);
            ((RectTransform)charRoot.transform).sizeDelta = new Vector2(1080, 1920);
            ((RectTransform)charRoot.transform).anchoredPosition = Vector2.zero;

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
            // Chapter-complete panel — uses vocab_popup.png as background
            // (same sprite as the in-chapter Kosakata popup).
            var completePopupSprite = Resources.Load<Sprite>("APBN/UI/vocab_popup");
            var complete = new GameObject("CompleteRoot",
                typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
            complete.transform.SetParent(puzzleRoot.transform, false);
            var compRt = (RectTransform)complete.transform;
            compRt.sizeDelta = new Vector2(940, 720);
            compRt.anchoredPosition = Vector2.zero;
            var compImg = complete.GetComponent<Image>();
            if (completePopupSprite != null)
            {
                compImg.sprite = completePopupSprite;
                compImg.type = Image.Type.Simple;
                compImg.preserveAspect = false;
                compImg.color = Color.white;
            }
            else
            {
                compImg.color = new Color(0.18f, 0.40f, 0.24f, 0.97f);
                AddBaliFrame(complete.transform, Vector2.zero, new Vector2(960, 740));
                Debug.LogWarning("[APBN] vocab_popup.png missing — CompleteRoot fell back to Bali frame.");
            }

            // Title + subtitle overlay sprite's top cartouche area.
            Label(complete.transform, "CHAPTER RAMPUNG", 40, new Vector2(0, 250), new Vector2(820, 70))
                .color = new Color(1f, 0.86f, 0.38f);
            Label(complete.transform, "Rahayu", 30, new Vector2(0, 195), new Vector2(700, 50))
                .color = new Color(1f, 0.92f, 0.62f);

            // Stats line — single line just under the subtitle.
            Label(complete.transform, "Kosakata Baru", 28, new Vector2(0, 145), new Vector2(700, 36))
                .color = new Color(1f, 0.94f, 0.70f);
            var reward = Label(complete.transform, "", 22, new Vector2(0, 110), new Vector2(700, 36));
            reward.color = new Color(1f, 0.92f, 0.72f);

            // Vocab list scroll viewport (filled at runtime via VocabRowBuilder).
            var vocabViewport = Panel("VocabViewport", complete.transform,
                new Color(0f, 0f, 0f, 0f), new Vector2(0, -50), new Vector2(780, 280));
            vocabViewport.AddComponent<RectMask2D>();

            var vocabContentGo = new GameObject("VocabContent",
                typeof(RectTransform), typeof(VerticalLayoutGroup),
                typeof(ContentSizeFitter));
            vocabContentGo.transform.SetParent(vocabViewport.transform, false);
            var vcRt = (RectTransform)vocabContentGo.transform;
            vcRt.anchorMin = new Vector2(0.5f, 1f);
            vcRt.anchorMax = new Vector2(0.5f, 1f);
            vcRt.pivot     = new Vector2(0.5f, 1f);
            vcRt.sizeDelta = new Vector2(780, 0);
            vcRt.anchoredPosition = Vector2.zero;
            var vlg = vocabContentGo.GetComponent<VerticalLayoutGroup>();
            vlg.spacing = 12f;
            vlg.padding = new RectOffset(0, 0, 4, 4);
            vlg.childAlignment = TextAnchor.UpperCenter;
            vlg.childControlWidth = false;
            vlg.childControlHeight = false;
            vlg.childForceExpandWidth = false;
            vlg.childForceExpandHeight = false;
            var vFitter = vocabContentGo.GetComponent<ContentSizeFitter>();
            vFitter.verticalFit = ContentSizeFitter.FitMode.PreferredSize;

            var vScroll = vocabViewport.AddComponent<ScrollRect>();
            vScroll.viewport   = (RectTransform)vocabViewport.transform;
            vScroll.content    = vcRt;
            vScroll.horizontal = false;
            vScroll.vertical   = true;
            vScroll.movementType = ScrollRect.MovementType.Clamped;
            var restart = Button("RestartButton", complete.transform, "Ulangi", new Vector2(-310, -275), new Vector2(230, 85));
            var nextChapter = Button("NextChapterButton", complete.transform, "Next", new Vector2(0, -275), new Vector2(230, 85));
            var menu = Button("MenuButton", complete.transform, "Menu", new Vector2(310, -275), new Vector2(230, 85));
            puzzleRoot.SetActive(false);
            complete.SetActive(false);

            var fadeCg = APBNUIComponents.BuildFadeOverlay(canvasGo.transform, new Vector2(1080, 1920));
            var fade = fadeCg.gameObject;

            // Dialog box per vault spec: full-width (360px base × 3 = 1032px),
            // 80-100px tall (×3 ≈ 270-300, kasih sedikit lebih buat readability
            // Android = 320), bottom-anchored 24px margin (×3 of 8px). All
            // text fields render EMPTY — runtime fills them per spec.
            var dialogRefs = APBNUIComponents.BuildDialogBox(canvasGo.transform, new Vector2(0, -776), new Vector2(1032, 320));
            var dialog = dialogRefs.root;
            var speaker = dialogRefs.speakerText;
            var body = dialogRefs.bodyText;
            // Figure Out: pixel-art magnifying-glass icon button at top-right
            // of dialog box. Active state is toggled by ChapterRuntime via
            // figureOutButton.interactable (which our utility's SetActive
            // helper also wraps for the glow halo).
            var figureOutRefs = APBNUIComponents.BuildFigureOutButton(dialog.transform, new Vector2(450, 200), 80f);
            figureOutRefs.root.transform.localScale = new Vector3(1.5f, 1.5f, 1f);
            var figureOut = figureOutRefs.root;
            var next = Button("NextButton", dialog.transform, "Lanjut", new Vector2(390, -100), new Vector2(200, 70));
            // Use SF Pro for the inline "Lanjut" action button — readability
            // beats SNES vibes for the always-visible advance button.
            next.AddComponent<APBN.UseSFProFont>();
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
            var pauseRefs = APBNUIComponents.BuildPauseOverlay(canvasGo.transform, new Vector2(1080, 1920));
            var pauseRoot = pauseRefs.root;
            var resumeBtn = pauseRefs.resumeButton.gameObject;
            var pauseRestart = pauseRefs.restartButton.gameObject;
            var pauseMenu = pauseRefs.menuButton.gameObject;

            // ---- Translation Popup (Figure Out) ----
            var translationRefs = APBNUIComponents.BuildTranslationPopup(canvasGo.transform, new Vector2(1080, 1920));

            // ---- Branch Choice UI ----
            var branchRoot = Panel("BranchChoiceRoot", canvasGo.transform, new Color(0.10f, 0.06f, 0.03f, 0.96f), new Vector2(0, -690), new Vector2(1000, 420));
            APBNUIComponents.OrnateBorder(branchRoot.transform, Vector2.zero, new Vector2(1020, 440), thickness: 5f);
            var branchQ = Label(branchRoot.transform, "Question", 30, new Vector2(0, 90), new Vector2(900, 100));
            branchQ.alignment = TextAlignmentOptions.Top;
            branchQ.color = new Color(0.96f, 0.92f, 0.82f);
            var branchBtn1Refs = APBNUIComponents.BuildChoiceButton(branchRoot.transform, "Choice 1", new Vector2(0, -35),  new Vector2(880, 80));
            var branchBtn2Refs = APBNUIComponents.BuildChoiceButton(branchRoot.transform, "Choice 2", new Vector2(0, -130), new Vector2(880, 80));
            var branchBtn3Refs = APBNUIComponents.BuildChoiceButton(branchRoot.transform, "Choice 3", new Vector2(0, -225), new Vector2(880, 80));
            branchBtn1Refs.root.name = "BranchBtn1";
            branchBtn2Refs.root.name = "BranchBtn2";
            branchBtn3Refs.root.name = "BranchBtn3";
            var branchBtn1 = branchBtn1Refs.root;
            var branchBtn2 = branchBtn2Refs.root;
            var branchBtn3 = branchBtn3Refs.root;
            branchRoot.transform.SetAsLastSibling();
            branchRoot.SetActive(false);

            var runtimeGo = new GameObject("ChapterRuntime");
            var runtime = runtimeGo.AddComponent<ChapterRuntime>();
            var so = new SerializedObject(runtime);
            so.FindProperty("titleText").objectReferenceValue = title;
            so.FindProperty("speakerText").objectReferenceValue = speaker;
            so.FindProperty("nameBoxRoot").objectReferenceValue = dialogRefs.nameBoxRoot;
            so.FindProperty("bodyText").objectReferenceValue = body;
            so.FindProperty("feedbackText").objectReferenceValue = feedback;
            so.FindProperty("rewardText").objectReferenceValue = reward;
            so.FindProperty("completeVocabContent").objectReferenceValue = vcRt;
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
            so.FindProperty("loveContainerRoot").objectReferenceValue = loveRefs.root;
            so.FindProperty("loveStageImage").objectReferenceValue = loveRefs.stageImage;
            // Wire up stage 1..5 sprites array
            var stagesProp = so.FindProperty("loveStageSprites");
            stagesProp.arraySize = 5;
            for (int i = 0; i < 5; i++)
            {
                var sp = Resources.Load<Sprite>($"APBN/UI/love_stage_{i + 1}");
                stagesProp.GetArrayElementAtIndex(i).objectReferenceValue = sp;
            }
            // Wire up 5 horizontal pip indicators
            var pipsProp = so.FindProperty("lovePipImages");
            pipsProp.arraySize = loveRefs.pipImages != null ? loveRefs.pipImages.Length : 0;
            for (int i = 0; i < pipsProp.arraySize; i++)
            {
                pipsProp.GetArrayElementAtIndex(i).objectReferenceValue = loveRefs.pipImages[i];
            }
            so.FindProperty("lovePipOnSprite").objectReferenceValue  = Resources.Load<Sprite>("APBN/UI/love_stage_on");
            so.FindProperty("lovePipOffSprite").objectReferenceValue = Resources.Load<Sprite>("APBN/UI/love_stage_off");
            so.FindProperty("figureOutButton").objectReferenceValue = figureOut.GetComponent<Button>();
            so.FindProperty("figureOutLabel").objectReferenceValue = figureOut.GetComponentInChildren<TMP_Text>();
            so.FindProperty("translationPopupRoot").objectReferenceValue = translationRefs.root;
            so.FindProperty("translationPopupBody").objectReferenceValue = translationRefs.bodyText;
            so.FindProperty("translationPopupContent").objectReferenceValue = translationRefs.bodyContent;
            so.FindProperty("translationPopupCloseButton").objectReferenceValue = translationRefs.closeButton;
            so.FindProperty("titleCard").objectReferenceValue = titleCard;
            so.FindProperty("tutorialOverlay").objectReferenceValue = tutorial;
            so.FindProperty("pauseOverlay").objectReferenceValue = pauseRoot;
            so.FindProperty("branchChoiceRoot").objectReferenceValue = branchRoot;
            so.FindProperty("branchQuestionText").objectReferenceValue = branchQ;
            so.FindProperty("branchBtn1Text").objectReferenceValue = branchBtn1.GetComponentInChildren<TMP_Text>();
            so.FindProperty("branchBtn2Text").objectReferenceValue = branchBtn2.GetComponentInChildren<TMP_Text>();
            so.FindProperty("branchBtn3Text").objectReferenceValue = branchBtn3.GetComponentInChildren<TMP_Text>();
            var arr = so.FindProperty("chapterJsonFiles");
            arr.arraySize = 14;
            for (int i = 0; i < 14; i++) arr.GetArrayElementAtIndex(i).objectReferenceValue = AssetDatabase.LoadAssetAtPath<TextAsset>($"Assets/APBN/Data/chapter_{i:00}.json");
            so.ApplyModifiedProperties();
            UnityEventTools.AddPersistentListener(next.GetComponent<Button>().onClick, runtime.NextDialog);
            UnityEventTools.AddPersistentListener(figureOut.GetComponent<Button>().onClick, runtime.FigureOut);
            UnityEventTools.AddPersistentListener(translationRefs.closeButton.onClick, runtime.CloseTranslationPopup);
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
            // Sprite-based button using selection_bg.png. Falls back to flat
            // gold panel automatically if the sprite is missing (handled in
            // APBNUIComponents.BuildChoiceButton).
            var refs = APBNUIComponents.BuildChoiceButton(parent, text, pos, size);
            refs.root.name = name;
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
