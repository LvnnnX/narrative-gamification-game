using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace APBN
{
    public class ChapterRuntime : MonoBehaviour
    {
        [SerializeField] private TMP_Text titleText;
        [SerializeField] private TMP_Text speakerText;
        [SerializeField] private TMP_Text bodyText;
        [SerializeField] private TMP_Text feedbackText;
        [SerializeField] private TMP_Text rewardText;
        [SerializeField] private GameObject dialogRoot;
        [SerializeField] private GameObject puzzleRoot;
        [SerializeField] private GameObject completeRoot;
        [SerializeField] private Transform characterRoot;
        [SerializeField] private Transform puzzleArea;
        [SerializeField] private Transform itemTray;
        [SerializeField] private TextAsset[] chapterJsonFiles;
        [SerializeField] private Button nextButton;
        [SerializeField] private TMP_Text nextChapterLabel;
        [SerializeField] private CanvasGroup fadeOverlay;
        [SerializeField] private Image bgImage;
        [SerializeField] private TMP_Text locationLabel;
        [SerializeField] private TMP_Text chapterProgressLabel;
        [SerializeField] private TMP_Text loveMeterLabel;
        [SerializeField] private Button figureOutButton;
        [SerializeField] private TMP_Text figureOutLabel;
        [SerializeField] private GameObject titleCard;
        [SerializeField] private TutorialOverlay tutorialOverlay;
        [SerializeField] private GameObject pauseOverlay;
        [SerializeField] private GameObject branchChoiceRoot;
        [SerializeField] private TMP_Text branchQuestionText;
        [SerializeField] private TMP_Text branchBtn1Text;
        [SerializeField] private TMP_Text branchBtn2Text;
        [SerializeField] private TMP_Text branchBtn3Text;
        [SerializeField] private float transitionDuration = 0.22f;

        private Coroutine typeRoutine;
        private string currentFullText;
        private ChapterJsonData chapter;
        private int dialogIndex;
        private int filledCount;
        private int chapterIndex;
        private bool branchCorrectionPending;
        private enum Phase { Prolog, AyahNote, Title, Branch, Dialog, Puzzle, Epilog, Complete }
        private Phase phase;

        private void Start()
        {
            ButtonFeel.AttachToAll(transform.root);
            var selected = PlayerPrefs.GetInt("apbn_selected_chapter", 0);
            chapterIndex = Mathf.Clamp(selected, 0, chapterJsonFiles.Length - 1);
            LoadChapter(chapterIndex);
        }

        private void LoadChapter(int index)
        {
            Time.timeScale = 1f; // safety: reset from pause/transition edge cases
            chapterIndex = index;
            if (chapterJsonFiles == null || chapterJsonFiles.Length == 0)
            {
                Debug.LogError("No chapter JSON assets assigned to ChapterRuntime.");
                return;
            }
            index = Mathf.Clamp(index, 0, chapterJsonFiles.Length - 1);
            if (chapterJsonFiles[index] == null)
            {
                Debug.LogError($"Missing chapter JSON asset at index {index}.");
                return;
            }
            chapter = JsonUtility.FromJson<ChapterJsonData>(chapterJsonFiles[index].text);
            if (chapter == null)
            {
                Debug.LogError($"Unable to parse chapter JSON at index {index}.");
                return;
            }
            dialogIndex = 0;
            branchCorrectionPending = false;
            filledCount = 0;
            titleText.text = $"Chapter {chapter.chapterId} — {chapter.title}";
            UpdateChapterProgressLabel();
            UpdateLoveMeterLabel();
            UpdateFigureOutLabel("Figure Out");
            if (locationLabel != null)
                locationLabel.text = LocationPalette.LocationLabel(chapter.location);
            UpdateBgForLocation(chapter.location);
            BuildCharacters();
            BuildPuzzle();
            dialogRoot.SetActive(false);
            puzzleRoot.SetActive(false);
            completeRoot.SetActive(false);
            if (chapter.prolog != null && chapter.prolog.Length > 0)
            {
                phase = Phase.Prolog;
                StartCoroutine(StartProlog());
            }
            else
            {
                StartCoroutine(ShowTitleCardThenDialog());
            }
        }

        public void NextDialog()
        {
            SfxBus.Instance?.Click();
            if (typeRoutine != null && bodyText.text != currentFullText)
            {
                StopCoroutine(typeRoutine);
                bodyText.text = currentFullText;
                return;
            }

            if (phase == Phase.Prolog)
            {
                dialogIndex++;
                if (dialogIndex >= (chapter.prolog?.Length ?? 0))
                {
                    // Show ayahNote if present before title card
                    if (!string.IsNullOrWhiteSpace(chapter.ayahNote))
                    {
                        phase = Phase.AyahNote;
                        speakerText.text = "";
                        currentFullText = chapter.ayahNote;
                        if (typeRoutine != null) StopCoroutine(typeRoutine);
                        typeRoutine = StartCoroutine(TypeText(currentFullText));
                        foreach (var view in characterRoot.GetComponentsInChildren<CharacterView>())
                            view.SetVisualState(CharacterView.State.Offscreen);
                        return;
                    }
                    StartCoroutine(ShowTitleCardThenDialog());
                    return;
                }
                ShowPrologLine();
                return;
            }

            if (phase == Phase.AyahNote)
            {
                StartCoroutine(ShowTitleCardThenDialog());
                return;
            }

            if (phase == Phase.Epilog)
            {
                dialogIndex++;
                ShowEpilogLine();
                return;
            }

            if (branchCorrectionPending)
            {
                branchCorrectionPending = false;
                dialogIndex = 0;
                ShowDialog();
                return;
            }

            dialogIndex++;
            if (dialogIndex >= chapter.introDialog.Length)
            {
                StartCoroutine(SwitchToPuzzle());
                return;
            }
            ShowDialog();
        }

        private IEnumerator StartProlog()
        {
            dialogRoot.SetActive(true);
            bodyText.text = "";
            speakerText.text = "";
            dialogIndex = 0;
            yield return new WaitForSecondsRealtime(0.6f);
            ShowPrologLine();
        }

        private void ShowPrologLine()
        {
            if (chapter.prolog == null || dialogIndex >= chapter.prolog.Length) return;
            var line = chapter.prolog[dialogIndex];
            speakerText.text = line.speaker;
            currentFullText = line.text;
            UpdateFigureOutLabel("Figure Out");
            if (typeRoutine != null) StopCoroutine(typeRoutine);
            typeRoutine = StartCoroutine(TypeText(currentFullText));
            UpdateActiveSpeaker(line.speaker, line.emotion);
        }

        private void ShowDialog()
        {
            var line = chapter.introDialog[dialogIndex];
            speakerText.text = line.speaker;
            currentFullText = line.text;
            UpdateFigureOutLabel("Figure Out");
            if (typeRoutine != null) StopCoroutine(typeRoutine);
            typeRoutine = StartCoroutine(TypeText(currentFullText));
            UpdateActiveSpeaker(line.speaker, line.emotion);
        }

        private IEnumerator TypeText(string text)
        {
            bodyText.text = "";
            if (string.IsNullOrEmpty(text)) { typeRoutine = null; yield break; }
            float speed = Mathf.Clamp(PlayerPrefs.GetFloat(MainMenuController.TextSpeedKey, 1f), 0.5f, 2f);
            var wait = new WaitForSecondsRealtime(0.012f / speed);
            for (int i = 1; i <= text.Length; i++)
            {
                bodyText.text = text.Substring(0, i);
                yield return wait;
            }
            bodyText.text = currentFullText; // force-sync in case substring was truncated
            typeRoutine = null;
        }

        private IEnumerator ShowTitleCardThenDialog()
        {
            if (titleCard != null)
            {
                titleCard.SetActive(true);
                var cg = titleCard.GetComponent<CanvasGroup>();
                if (cg != null) cg.alpha = 0f;
                // Fade in
                float t = 0f, d = 0.35f;
                while (t < d)
                {
                    t += Time.unscaledDeltaTime;
                    if (cg != null) cg.alpha = Mathf.Clamp01(t / d);
                    yield return null;
                }
                if (cg != null) cg.alpha = 1f;
                // Hold
                yield return new WaitForSecondsRealtime(1.2f);
                // Fade out
                t = 0f;
                d = 0.25f;
                while (t < d)
                {
                    t += Time.unscaledDeltaTime;
                    if (cg != null) cg.alpha = 1f - Mathf.Clamp01(t / d);
                    yield return null;
                }
                titleCard.SetActive(false);
            }
            dialogRoot.SetActive(true);
            if (chapter.dialogBranch != null && chapter.dialogBranch.choices != null && chapter.dialogBranch.choices.Length >= 3)
            {
                PresentBranch();
            }
            else
            {
                phase = Phase.Dialog;
                dialogIndex = 0;
                ShowDialog();
            }
            if (chapter.chapterId == 1) tutorialOverlay?.ShowIfNeeded();
        }

        private void PresentBranch()
        {
            phase = Phase.Branch;
            bodyText.text = "";
            speakerText.text = "";
            branchQuestionText.text = chapter.dialogBranch.branchQuestion;
            branchBtn1Text.text = chapter.dialogBranch.choices[0].label;
            branchBtn2Text.text = chapter.dialogBranch.choices[1].label;
            branchBtn3Text.text = chapter.dialogBranch.choices[2].label;
            branchChoiceRoot.SetActive(true);
            foreach (var view in characterRoot.GetComponentsInChildren<CharacterView>())
                view.SetVisualState(CharacterView.State.Offscreen);
        }

        public void OnBranchChoice(int idx)
        {
            SfxBus.Instance?.Click();
            branchChoiceRoot.SetActive(false);
            if (idx < 0 || idx >= 3 || chapter.dialogBranch == null || chapter.dialogBranch.choices == null)
            {
                phase = Phase.Dialog;
                dialogIndex = 0;
                ShowDialog();
                return;
            }
            string correction = chapter.dialogBranch.choices[idx].textIdn;
            currentFullText = correction;
            UpdateFigureOutLabel("Figure Out");
            if (typeRoutine != null) StopCoroutine(typeRoutine);
            typeRoutine = StartCoroutine(TypeText(currentFullText));
            // Keep the correction visible until the player taps Lanjut, then continue
            // to the first normal dialog line without skipping introDialog[0].
            phase = Phase.Dialog;
            dialogIndex = 0;
            branchCorrectionPending = true;
        }

        public void BranchChoice0() => OnBranchChoice(0);
        public void BranchChoice1() => OnBranchChoice(1);
        public void BranchChoice2() => OnBranchChoice(2);

        private IEnumerator SwitchToPuzzle()
        {
            yield return Fade(1f);
            dialogRoot.SetActive(false);
            puzzleRoot.SetActive(true);
            feedbackText.text = PuzzleInstruction();
            ShowMechanicTipIfNeeded();
            yield return Fade(0f);
        }

        private IEnumerator Fade(float target)
        {
            if (fadeOverlay == null) yield break;
            fadeOverlay.blocksRaycasts = true;
            var start = fadeOverlay.alpha;
            var t = 0f;
            while (t < transitionDuration)
            {
                t += Time.unscaledDeltaTime;
                fadeOverlay.alpha = Mathf.Lerp(start, target, t / transitionDuration);
                yield return null;
            }
            fadeOverlay.alpha = target;
            fadeOverlay.blocksRaycasts = target > 0.5f;
        }

        private static readonly System.Collections.Generic.Dictionary<string, Color> CharacterColors = new()
        {
            { "Nenek", new Color(0.55f, 0.35f, 0.72f) },
            { "Agus", new Color(0.28f, 0.52f, 0.9f) },
            { "Ayu", new Color(0.95f, 0.45f, 0.55f) },
            { "Paman", new Color(0.55f, 0.55f, 0.55f) },
            { "Warga", new Color(0.45f, 0.7f, 0.55f) },
            { "Pedagang", new Color(0.8f, 0.65f, 0.35f) },
            { "Ayah (VO)", new Color(0.35f, 0.35f, 0.55f) },
            { "Anak", new Color(0.7f, 0.85f, 0.7f) },
            { "Pak Made", new Color(0.6f, 0.5f, 0.4f) },
        };

        private static Color CharacterColor(string name) =>
            CharacterColors.TryGetValue(name, out var c) ? c : new Color(0.5f, 0.5f, 0.5f);

        private void BuildCharacters()
        {
            Clear(characterRoot);

            // Only show characters who actually speak in this chapter, in first-appearance order.
            // Use base names so parenthetical variants like "Agus (lirih)" share one stage portrait.
            var speakers = new System.Collections.Generic.List<string>();
            if (chapter.prolog != null)
                CollectSpeakers(chapter.prolog, speakers);
            if (chapter.introDialog != null)
                CollectSpeakers(chapter.introDialog, speakers);
            if (chapter.epilog != null)
                CollectSpeakers(chapter.epilog, speakers);
            if (speakers.Count == 0) return;

            // Visual-novel side assignment: first-appearance speaker on RIGHT (protagonist
            // convention), then alternate. If 3+ speakers, surplus shares a side and only
            // appears when actually talking (others on that side go offscreen).
            for (int i = 0; i < speakers.Count; i++)
            {
                var side = (i % 2 == 0) ? CharacterView.Side.Right : CharacterView.Side.Left;
                AddCharacter(speakers[i], side);
            }
        }

        private void CollectSpeakers(DialogLine[] lines, System.Collections.Generic.List<string> speakers)
        {
            foreach (var line in lines)
            {
                var baseName = BaseSpeakerName(line.speaker);
                if (!string.IsNullOrEmpty(baseName) && !speakers.Contains(baseName))
                    speakers.Add(baseName);
            }
        }

        private static string BaseSpeakerName(string speaker)
        {
            if (string.IsNullOrEmpty(speaker)) return speaker;
            int paren = speaker.IndexOf('(');
            return paren > 0 ? speaker.Substring(0, paren).Trim() : speaker.Trim();
        }

        /// <summary>
        /// Update all character portraits on stage based on the current speaker.
        /// Active speaker slides forward + bobs; same-side roommates hide offscreen;
        /// other side rests dimmed. Narrator hides same-side stacks to avoid overlap.
        /// </summary>
        private void UpdateActiveSpeaker(string speakerName, string emotion)
        {
            if (characterRoot == null) return;
            var views = characterRoot.GetComponentsInChildren<CharacterView>(true);
            if (views == null || views.Length == 0) return;
            var baseName = BaseSpeakerName(speakerName);
            if (string.IsNullOrEmpty(baseName))
            {
                // Narrator line — hide all characters
                for (int i = 0; i < views.Length; i++)
                    views[i].SetVisualState(CharacterView.State.Offscreen);
                return;
            }
            CharacterView.Side? activeSide = null;
            foreach (var v in views)
            {
                if (v.characterName == baseName) { activeSide = v.side; break; }
            }
            foreach (var v in views)
            {
                if (v.characterName == baseName)
                {
                    var pose = CharacterPoseSprite(v.characterName, emotion);
                    if (pose != null) v.SetPortraitSprite(pose);
                    v.SetVisualState(CharacterView.State.Active);
                }
                else if (activeSide.HasValue && v.side == activeSide.Value) v.SetVisualState(CharacterView.State.Offscreen);
                else v.SetVisualState(CharacterView.State.Offscreen);
            }
        }

        private void BuildPuzzle()
        {
            // Legacy drag-drop types get the old behavior
            switch (chapter.puzzleType)
            {
                case "fill":
                    FillPuzzle.Build(this, chapter, puzzleArea, itemTray);
                    break;
                case "pick":
                    PickPuzzle.Build(this, chapter, puzzleArea, itemTray);
                    break;
                case "pairs":
                    PairsPuzzle.Build(this, chapter, puzzleArea, itemTray);
                    break;
                case "dialog":
                    DialogPuzzle.Build(this, chapter, puzzleArea, itemTray);
                    break;
                case "scramble":
                    ScramblePuzzle.Build(this, chapter, puzzleArea, itemTray);
                    break;
                default:
                    BuildDragPuzzle();
                    break;
            }
        }

        // ---- Public API for puzzle modules ----
        public void ClearPuzzleArea() => Clear(puzzleArea);
        public void ClearTray() => Clear(itemTray);

        public void ShowFeedback(string message, Color flash)
        {
            if (feedbackText == null) return;
            if (!feedbackBaseCaptured)
            {
                feedbackBaseColor = feedbackText.color;
                feedbackBaseCaptured = true;
            }
            feedbackText.text = message;
            if (flash.r > flash.g) FeedbackPolish.Wrong(feedbackText);
            else FeedbackPolish.Correct(feedbackText);
            if (feedbackRoutine != null) StopCoroutine(feedbackRoutine);
            feedbackRoutine = StartCoroutine(FlashFeedback(flash));
        }

        public void SetInteractable(GameObject root, bool enabled)
        {
            foreach (var btn in root.GetComponentsInChildren<Button>(true))
                btn.interactable = enabled;
        }

        public IEnumerator CompleteChapterDelayed(float delay)
        {
            yield return new WaitForSecondsRealtime(delay);
            CompleteChapter();
        }

        public GameObject Panel(string n, Transform p, Color c, Vector2 pos, Vector2 size)
        {
            var go = new GameObject(n, typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
            go.transform.SetParent(p, false);
            var rt = (RectTransform)go.transform;
            rt.sizeDelta = size; rt.anchoredPosition = pos;
            go.GetComponent<Image>().color = c;
            return go;
        }

        public GameObject Box(string n, Transform p, Color c, Vector2 pos, Vector2 size, string text)
        {
            return CreateBox(n, p, c, pos, size, text);
        }

        public GameObject Button(string n, Transform p, string text, Vector2 pos, Vector2 size)
        {
            // Shadow
            var shadow = new GameObject(n + "_Shadow", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
            shadow.transform.SetParent(p, false);
            var shadowRt = (RectTransform)shadow.transform;
            shadowRt.sizeDelta = size;
            shadowRt.anchoredPosition = pos + new Vector2(0, -6);
            shadow.GetComponent<Image>().color = new Color(0.05f, 0.03f, 0.02f, 0.35f);

            var go = new GameObject(n, typeof(RectTransform), typeof(CanvasRenderer), typeof(Image), typeof(Button));
            go.transform.SetParent(p, false);
            var rt = (RectTransform)go.transform;
            rt.sizeDelta = size; rt.anchoredPosition = pos;
            go.GetComponent<Image>().color = new Color(1f, 0.78f, 0.28f);
            var label = AddLabel(go.transform, text, 28, Vector2.zero, size);
            label.fontStyle = FontStyles.Bold;
            label.color = new Color(0.16f, 0.09f, 0.03f);
            return go;
        }

        public TMP_Text Label(Transform p, string text, int s, Vector2 pos, Vector2 wh)
        {
            return AddLabel(p, text, s, pos, wh);
        }

        // ---- Legacy drag puzzle (order/choice/match) ----
        private void BuildDragPuzzle()
        {
            Clear(puzzleArea);
            Clear(itemTray);
            var items = chapter.puzzleItems;

            // Slots stay in narrative order; tray items get a shuffled layout so the
            // puzzle can't be solved by dragging tray[i] -> slot[i] top to bottom.
            var trayOrder = new int[items.Length];
            for (int i = 0; i < items.Length; i++) trayOrder[i] = i;
            Shuffle(trayOrder);

            for (int i = 0; i < items.Length; i++)
            {
                var slot = CreatePuzzleCard("Slot_" + items[i], puzzleArea, BaliPalette.SlotColor, GridPos(i, items.Length), new Vector2(320, 130), "?", true);
                slot.AddComponent<SlotGlow>();
                var drop = slot.AddComponent<RuntimeDropSlot>();
                drop.Init(this, items[i]);
                var hint = slot.AddComponent<SlotHint>();
                hint.hintText = items[i];
            }

            for (int pos = 0; pos < trayOrder.Length; pos++)
            {
                int idx = trayOrder[pos];
                var item = CreatePuzzleCard("Item_" + items[idx], itemTray, BaliPalette.ItemColor(idx), TrayPos(pos, items.Length), new Vector2(280, 96), items[idx], false);
                item.AddComponent<CanvasGroup>();
                var drag = item.AddComponent<DraggableItem>();
                drag.itemId = items[idx];
                StartCoroutine(AnimateItemIn(item, pos * 0.06f));
            }
        }

        private static void Shuffle(int[] array)
        {
            for (int i = array.Length - 1; i > 0; i--)
            {
                int j = Random.Range(0, i + 1);
                (array[i], array[j]) = (array[j], array[i]);
            }
        }

        private IEnumerator AnimateItemIn(GameObject item, float delay)
        {
            if (delay > 0f) yield return new WaitForSecondsRealtime(delay);
            var drag = item.GetComponent<DraggableItem>();
            if (drag != null) yield return drag.SpawnBounce();
        }

        public void OnCorrectDrop(string id)
        {
            filledCount++;
            SfxBus.Instance?.Correct();
            ShowFeedback(chapter.puzzleType == "choice" ? "Becik. Pilihanmu tepat." : "Becik. Cocok.", new Color(0.32f, 0.72f, 0.42f));
            if (filledCount >= chapter.puzzleItems.Length) CompleteChapter();
        }

        public void OnWrongDrop(DraggableItem item)
        {
            SfxBus.Instance?.Wrong();
            ShowFeedback("Coba lagi. Dengarkan konteks cerita dan kosakata buku ayah.", new Color(0.85f, 0.42f, 0.32f));
            StartCoroutine(item.Shake());
        }

        private Coroutine feedbackRoutine;
        private Color feedbackBaseColor;
        private bool feedbackBaseCaptured;

        private IEnumerator FlashFeedback(Color flash)
        {
            float t = 0f, d = 0.45f;
            while (t < d)
            {
                t += Time.deltaTime;
                // snap to flash color, then ease back to the label's original color
                feedbackText.color = Color.Lerp(flash, feedbackBaseColor, t / d);
                yield return null;
            }
            feedbackText.color = feedbackBaseColor;
            feedbackRoutine = null;
        }

        private void CompleteChapter()
        {
            GameProgress.MarkComplete(chapter.chapterId);
            UpdateLoveMeterLabel();
            SfxBus.Instance?.Complete();
            CheckAchievements();
            
            // Show epilog if this chapter has one
            if (chapter.epilog != null && chapter.epilog.Length > 0)
            {
                StartCoroutine(ShowEpilogThenComplete());
                return;
            }
            
            ShowCompletePanel();
        }

        private void UpdateChapterProgressLabel()
        {
            if (chapterProgressLabel == null || chapterJsonFiles == null || chapterJsonFiles.Length == 0) return;
            int storyTotal = Mathf.Max(1, chapterJsonFiles.Length - 1);
            if (chapter.chapterId <= 0)
                chapterProgressLabel.text = "Tutorial";
            else
                chapterProgressLabel.text = $"Chapter {chapter.chapterId}/{storyTotal} - {GameProgress.CompletedCount()}/{storyTotal} done";
        }


        public void FigureOut()
        {
            SfxBus.Instance?.Click();
            if (figureOutLabel == null) return;
            figureOutLabel.text = BuildFigureOutHint(currentFullText);
        }

        private void UpdateFigureOutLabel(string text)
        {
            if (figureOutLabel != null) figureOutLabel.text = text;
        }

        private string BuildFigureOutHint(string text)
        {
            if (string.IsNullOrWhiteSpace(text)) return "Dengar pelan-pelan dulu.";
            string lower = text.ToLowerInvariant();
            var hints = new System.Collections.Generic.List<string>();
            AddHint(lower, hints, "umah", "umah = rumah / tempat pulang");
            AddHint(lower, hints, "dadong", "dadong = nenek");
            AddHint(lower, hints, "aji", "aji = ayah");
            AddHint(lower, hints, "meme", "meme = ibu");
            AddHint(lower, hints, "suksma", "suksma = terima kasih");
            AddHint(lower, hints, "ampura", "ampura = maaf / permisi");
            AddHint(lower, hints, "rauh", "rauh = datang / hadir");
            AddHint(lower, hints, "titiang", "titiang = saya dengan sopan");
            AddHint(lower, hints, "melajah", "melajah = belajar");
            AddHint(lower, hints, "mulih", "mulih = pulang");
            AddHint(lower, hints, "ngajeng", "ngajeng = makan");
            AddHint(lower, hints, "yeh", "yeh = air");
            AddHint(lower, hints, "kiwa", "kiwa = kiri");
            AddHint(lower, hints, "tengen", "tengen = kanan");
            AddHint(lower, hints, "alon-alon", "alon-alon = pelan-pelan");
            if (hints.Count == 0) return "Konteks: perhatikan siapa yang bicara, benda di sekitar, dan nada kalimat.";
            return "Figure Out: " + string.Join(" | ", hints);
        }

        private void AddHint(string lower, System.Collections.Generic.List<string> hints, string token, string hint)
        {
            if (lower.Contains(token) && !hints.Contains(hint)) hints.Add(hint);
        }

        private void UpdateLoveMeterLabel()
        {
            if (loveMeterLabel == null) return;
            int v = Mathf.Clamp(Affinity.Ayu, 0, 4);
            string bloom = new string('*', v) + new string('-', 4 - v);
            loveMeterLabel.text = $"Canang Love Meter [{bloom}] {v}/4";
        }

        private string CompletionStatsLine()
        {
            int storyTotal = Mathf.Max(1, chapterJsonFiles == null ? 12 : chapterJsonFiles.Length - 1);
            int done = Mathf.Clamp(GameProgress.CompletedCount(), 0, storyTotal);
            return $"Progress: {done}/{storyTotal} chapters complete";
        }

        private void CheckAchievements()
        {
            var bus = AchievementBus.Instance;
            if (bus == null) return;

            if (chapter.chapterId == 1)
                bus.Unlock("first_step", "Achievement: Langkah Pertama", "Chapter 1 selesai.");

            if (chapter.puzzleType == "pairs")
                bus.Unlock("pair_keeper", "Achievement: Penjaga Pasangan", "Kamu menyelesaikan puzzle pasangan kata.");

            if (chapter.chapterId == GameProgress.TotalChapters)
                bus.Unlock("rahayu_story", "Achievement: Rahayu", "Cerita Agus selesai sampai akhir.");
        }

        private IEnumerator ShowEpilogThenComplete()
        {
            yield return Fade(1f);
            puzzleRoot.SetActive(false);
            dialogRoot.SetActive(true);
            bodyText.text = "";
            speakerText.text = "";
            phase = Phase.Epilog;
            dialogIndex = 0;
            yield return Fade(0f);
            yield return new WaitForSecondsRealtime(0.4f);
            ShowEpilogLine();
        }

        private void ShowEpilogLine()
        {
            if (chapter.epilog == null || dialogIndex >= chapter.epilog.Length)
            {
                StartCoroutine(TransitionToCompletePanel());
                return;
            }
            var line = chapter.epilog[dialogIndex];
            speakerText.text = line.speaker;
            currentFullText = line.text;
            UpdateFigureOutLabel("Figure Out");
            if (typeRoutine != null) StopCoroutine(typeRoutine);
            typeRoutine = StartCoroutine(TypeText(currentFullText));
            UpdateActiveSpeaker(line.speaker, line.emotion);
        }

        private IEnumerator TransitionToCompletePanel()
        {
            yield return Fade(1f);
            dialogRoot.SetActive(false);
            ShowCompletePanel();
            yield return Fade(0f);
        }

        private void ShowCompletePanel()
        {
            if (puzzleRoot != null) puzzleRoot.SetActive(true);
            if (dialogRoot != null) dialogRoot.SetActive(false);
            if (chapter.chapterId == 0)
            {
                rewardText.text = "Kamu sudah siap! Saatnya cerita Agus dimulai.";
                if (nextChapterLabel != null) nextChapterLabel.text = "Mulai Cerita";
                completeRoot.SetActive(true);
                TransitionPolish.Pulse(completeRoot);
                StartCoroutine(RevealComplete());
                return;
            }

            bool finalChapter = chapter.chapterId >= 12;
            string stats = CompletionStatsLine();
            rewardText.text = finalChapter
                ? "Semua chapter selesai. Terima kasih sudah belajar bersama Agus.\n" + stats + "\n\n" + Affinity.AyuPhase()
                : stats + "\n\n" + (chapter.vocab == null ? "-" : string.Join("\n", chapter.vocab));
            if (nextChapterLabel != null) nextChapterLabel.text = finalChapter ? "Menu" : "Next";
            completeRoot.SetActive(true);
            TransitionPolish.Pulse(completeRoot);
            StartCoroutine(RevealComplete());
        }

        private IEnumerator RevealComplete()
        {
            var cg = completeRoot.GetComponent<CanvasGroup>();
            if (cg == null) cg = completeRoot.AddComponent<CanvasGroup>();
            var rt = completeRoot.transform as RectTransform;
            cg.alpha = 0f;
            float t = 0f, d = 0.32f;
            bool timedOut = false;
            float timeout = d + 3f; // safety: never freeze longer than 3.3s
            while (t < d && t < timeout)
            {
                t += Time.deltaTime > 0f ? Time.deltaTime : 0.016f; // fallback to ~60fps if scale=0
                var v = Mathf.Clamp01(t / d);
                cg.alpha = v;
                if (rt != null)
                {
                    var s = 0.85f + 0.2f * Mathf.Sin(v * Mathf.PI * 0.5f) + 0.05f * Mathf.Sin(v * Mathf.PI);
                    rt.localScale = Vector3.one * s;
                }
                yield return null;
            }
            cg.alpha = 1f;
            if (rt != null) rt.localScale = Vector3.one;
        }

        public void BackToMenu() { Time.timeScale = 1f; SceneManager.LoadScene("MainMenu"); }
        public void RestartChapter() { Time.timeScale = 1f; StartCoroutine(TransitionToChapter(chapterIndex)); }

        public void TogglePause()
        {
            if (pauseOverlay == null) return;
            bool show = !pauseOverlay.activeSelf;
            pauseOverlay.SetActive(show);
            Time.timeScale = show ? 0f : 1f;
        }

        public void ClosePause()
        {
            if (pauseOverlay == null) return;
            pauseOverlay.SetActive(false);
            Time.timeScale = 1f;
        }

        private void UpdateBgForLocation(string location)
        {
            if (bgImage == null) return;
            var sprite = LocationPalette.BackgroundSprite(location);
            bgImage.sprite = sprite;
            bgImage.color = sprite != null ? Color.white : LocationPalette.BgColor(location);
            bgImage.preserveAspect = true;
            // Scale BG X to 1.2 for wider coverage
            var bgRt = bgImage.transform as RectTransform;
            if (bgRt != null)
            {
                var s = bgRt.localScale;
                bgRt.localScale = new Vector3(1.2f, s.y, s.z);
            }
        }
        public void NextChapter()
        {
            var next = chapter.chapterId + 1;
            if (next <= chapterJsonFiles.Length)
            {
                GameProgress.SelectChapter(next);
                StartCoroutine(TransitionToChapter(next));
            }
            else BackToMenu();
        }

        private IEnumerator TransitionToChapter(int index)
        {
            index = Mathf.Clamp(index, 0, chapterJsonFiles.Length - 1);
            yield return Fade(1f);
            // hide complete panel before rebuilding so the fade-in reveals the title card cleanly
            if (completeRoot != null) completeRoot.SetActive(false);
            LoadChapter(index);
            yield return Fade(0f);   // reveal the freshly loaded chapter (overlay was left opaque)
        }

        private void ShowMechanicTipIfNeeded()
        {
            string type = string.IsNullOrWhiteSpace(chapter.puzzleType) ? "legacy" : chapter.puzzleType;
            string key = "apbn_tip_seen_" + type;
            if (PlayerPrefs.GetInt(key, 0) == 1) return;
            PlayerPrefs.SetInt(key, 1);
            PlayerPrefs.Save();
            ShowFeedback(MechanicTip(type), new Color(0.88f, 0.54f, 0.18f));
        }

        private string MechanicTip(string type) => type switch
        {
            "fill" => "Tip: ketik kata Bali yang hilang, lalu tekan Cek Jawaban.",
            "pick" => "Tip: baca pertanyaan, lalu pilih arti yang paling tepat.",
            "pairs" => "Tip: pilih kata kiri, lalu pilih arti pasangannya di kanan.",
            "dialog" => "Tip: pilih respons Agus yang paling sopan dan sesuai konteks.",
            "scramble" => "Tip: susun huruf sampai membentuk kata Bali yang benar.",
            _ => "Tip: selesaikan puzzle sesuai instruksi di layar."
        };

        private string PuzzleInstruction() => chapter.puzzleType switch
        {
            "fill" => "Isi kata yang hilang.",
            "pick" => "Pilih jawaban yang benar.",
            "pairs" => "Cocokkan kata Bali dengan maknanya.",
            "dialog" => "Pilih respons dialog yang paling sopan.",
            "scramble" => "Susun huruf menjadi kata yang benar.",
            "order" => "Susun urutan yang paling masuk akal menurut cerita.",
            "choice" => "Pilih benda/kata yang tepat sesuai dialog.",
            "match" => "Cocokkan kata Bali dengan maknanya.",
            _ => "Seret item ke tempat yang cocok."
        };

        private Vector2 GridPos(int i, int total) => new(-300 + (i % 2) * 600, 340 - (i / 2) * 150);
        private Vector2 TrayPos(int i, int total) => new(-340 + (i % 3) * 340, 80 - (i / 3) * 115);

        private GameObject CreateBox(string name, Transform parent, Color color, Vector2 pos, Vector2 size, string label)
        {
            var go = new GameObject(name, typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
            go.transform.SetParent(parent, false);
            var rt = (RectTransform)go.transform;
            rt.sizeDelta = size; rt.anchoredPosition = pos;
            var img = go.GetComponent<Image>();
            img.color = color;
            img.raycastTarget = false;
            AddLabel(go.transform, label, 28, Vector2.zero, size);
            return go;
        }

        public GameObject CreatePuzzleCard(string name, Transform parent, Color color, Vector2 pos, Vector2 size, string label, bool slot)
        {
            var shadow = new GameObject(name + "_Shadow", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
            shadow.transform.SetParent(parent, false);
            var shadowRt = (RectTransform)shadow.transform;
            shadowRt.sizeDelta = size + new Vector2(10, 10);
            shadowRt.anchoredPosition = pos + new Vector2(0, -7);
            var shadowImg = shadow.GetComponent<Image>();
            shadowImg.color = new Color(0f, 0f, 0f, 0.22f);
            shadowImg.raycastTarget = false;

            var go = new GameObject(name, typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
            go.transform.SetParent(parent, false);
            var rt = (RectTransform)go.transform;
            rt.sizeDelta = size; rt.anchoredPosition = pos;
            var bg = go.GetComponent<Image>();
            bg.color = color;

            var accent = new GameObject("Accent", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
            accent.transform.SetParent(go.transform, false);
            var accentRt = (RectTransform)accent.transform;
            accentRt.sizeDelta = new Vector2(size.x - 24f, 8f);
            accentRt.anchoredPosition = new Vector2(0, size.y * 0.5f - 15f);
            var accentImg = accent.GetComponent<Image>();
            accentImg.color = slot ? new Color(1f, 0.92f, 0.58f, 0.85f) : new Color(1f, 1f, 1f, 0.55f);
            accentImg.raycastTarget = false;

            var text = AddLabel(go.transform, label, slot ? 34 : 26, Vector2.zero, size - new Vector2(18, 12));
            text.fontStyle = slot ? FontStyles.Bold : FontStyles.Normal;
            text.color = slot ? new Color(0.18f, 0.12f, 0.08f) : Color.black;
            text.raycastTarget = false;
            return go;
        }


        private static string CharacterPortraitSlug(string name)
        {
            if (string.IsNullOrWhiteSpace(name)) return "agus";
            var lower = name.ToLowerInvariant();
            // Order matters: more specific names first.
            if (lower.Contains("ibu agus") || lower.Contains("mama agus") || lower.Contains("ibu")) return "ibu_agus";
            if (lower.Contains("ayah")) return "ayah_agus";
            if (lower.Contains("pak made")) return "pak_made";
            if (lower.Contains("dadong") || lower.Contains("nenek")) return "nenek";
            if (lower.Contains("ayu")) return "ayu";
            if (lower.Contains("agus")) return "agus";
            if (lower.Contains("anak")) return "anak";
            if (lower.Contains("pedagang")) return "pedagang";
            if (lower.Contains("warga")) return "agus"; // neutral fallback, no dedicated art yet
            return lower.Replace(" ", "_");
        }

        private static Sprite CharacterPoseSprite(string speakerName, string emotion)
        {
            var slug = CharacterPortraitSlug(speakerName);
            var pose = PoseNameForEmotion(slug, emotion);
            var sprite = LoadSpriteResource($"APBN/CharacterPoses/{slug}/{pose}");
            if (sprite != null) return sprite;
            sprite = LoadSpriteResource($"APBN/CharacterPoses/{slug}/{DefaultPoseName(slug)}");
            if (sprite != null) return sprite;
            return LoadSpriteResource($"APBN/Characters/char_{slug}");
        }

        private static Sprite LoadSpriteResource(string path)
        {
            var sprite = Resources.Load<Sprite>(path);
            if (sprite != null) return sprite;
            var tex = Resources.Load<Texture2D>(path);
            return tex == null ? null : Sprite.Create(tex, new Rect(0, 0, tex.width, tex.height), new Vector2(0.5f, 0.5f), 100f);
        }

        private static string DefaultPoseName(string slug) => slug switch
        {
            "agus" => "berdiri",
            "ayu" => "berdiri",
            "nenek" => "senang",
            "ayah_agus" => "berdiri_bacasurat",
            "anak" => "berdiri_bacabuku",
            "pak_made" => "berdiri",
            "pedagang" => "berdiri",
            "ibu_agus" => "duduk",
            _ => "berdiri"
        };

        private static string PoseNameForEmotion(string slug, string emotion)
        {
            if (string.IsNullOrWhiteSpace(emotion) || emotion.ToLowerInvariant().Contains("narrate")) return DefaultPoseName(slug);
            var lower = emotion.ToLowerInvariant();
            return slug switch
            {
                "agus" => AgusPose(lower),
                "ayu" => AyuPose(lower),
                "nenek" => NenekPose(lower),
                "ayah_agus" => AyahPose(lower),
                "anak" => AnakPose(lower),
                "pak_made" => PakMadePose(lower),
                "pedagang" => PedagangPose(lower),
                "ibu_agus" => IbuAgusPose(lower),
                _ => DefaultPoseName(slug)
            };
        }

        private static string AgusPose(string e)
        {
            if (HasAny(e, "sad", "sedih", "remorse", "vulnerable", "fear", "concern", "nervous", "despair", "crying", "melancholy")) return "sedih";
            if (HasAny(e, "confident", "determin", "proud", "hope", "encouraging", "transformed", "semangat")) return "semangat";
            if (HasAny(e, "curious", "confused", "uncertain", "shocked", "surprised", "frustrated", "bingung")) return "bingung";
            if (HasAny(e, "teach", "focusing", "thinking", "reflective")) return "bacabuku";
            return "berdiri";
        }

        private static string AyuPose(string e)
        {
            if (HasAny(e, "gentle", "warm", "happy", "friendly", "support", "understanding", "grateful", "senyum")) return "senyum";
            if (HasAny(e, "concern", "nervous", "vulnerable", "honest", "sabar")) return "sabar";
            if (HasAny(e, "curious", "confused", "uncertain", "shocked", "surprised", "bingung")) return "bingung";
            if (HasAny(e, "teach", "idea", "dapat", "impressed", "thinking")) return "dapat_ide";
            return "berdiri";
        }

        private static string NenekPose(string e)
        {
            if (HasAny(e, "emotional", "remorse", "touched", "crying", "forgiving", "wistful", "terharu")) return "terharu";
            if (HasAny(e, "blessing", "banten", "canang")) return "bawacanang";
            if (HasAny(e, "warm", "gentle", "proud", "wise", "support", "happy", "senang")) return "senang";
            if (HasAny(e, "teach", "firm", "serious")) return "taruhkopi";
            return "senang";
        }

        private static string AyahPose(string e)
        {
            if (HasAny(e, "sad", "remorse", "vulnerable", "melancholy", "despair", "crying", "sedih")) return "berdiri_sedih";
            if (HasAny(e, "reflective", "wistful", "thinking", "touched")) return "berdiri_lihatfoto";
            if (HasAny(e, "focusing", "honest", "teach")) return "berdiri_nulisbuku";
            return "berdiri_bacasurat";
        }

        private static string AnakPose(string e)
        {
            if (HasAny(e, "focusing", "write", "menulis", "teach")) return "menulisbuku";
            if (HasAny(e, "curious", "thinking", "reflective")) return "duduk_bacabuku";
            return "berdiri_bacabuku";
        }

        private static string PakMadePose(string e)
        {
            if (HasAny(e, "teach", "wise", "serious")) return "menjelaskan";
            if (HasAny(e, "firm", "stern", "defensive", "concern")) return "memberitahu";
            if (HasAny(e, "friendly", "warm", "gentle")) return "menyapa";
            if (HasAny(e, "teas", "play", "impressed", "happy")) return "tertawa";
            return "berdiri";
        }

        private static string PedagangPose(string e)
        {
            if (HasAny(e, "friendly", "warm", "offer")) return "bawabuah";
            if (HasAny(e, "teach", "serious")) return "berdirimeja";
            return "berdiri";
        }

        private static string IbuAgusPose(string e)
        {
            if (HasAny(e, "sad", "remorse", "melancholy", "despair", "crying", "sedih")) return "sedih";
            if (HasAny(e, "blessing", "banten", "canang")) return "bawacanang";
            if (HasAny(e, "reflective", "thinking", "letter")) return "bacasurat";
            return "duduk";
        }

        /// <summary>
        /// Per-character display size override.
        /// Agus:  X=1.0, Y=2.5  (native width × 1.0, native height × 2.5)
        /// Ayu:   X=2.0, Y=1.25
        /// Nenek: X=1.5, Y=2.5
        /// All others: legacy 1.5× uniform scale.
        /// </summary>
        private static Vector2 CharacterDisplaySize(string name, Sprite sprite)
        {
            var slug = CharacterPortraitSlug(name);
            var native = sprite.rect.size;
            switch (slug)
            {
                case "agus":  return new Vector2(native.x * 1.0f,  native.y * 2.5f);
                case "ayu":   return new Vector2(native.x * 2.0f,  native.y * 1.25f);
                case "nenek": return new Vector2(native.x * 1.5f,  native.y * 2.5f);
                default:      return native * 1.5f;
            }
        }

        private static bool HasAny(string value, params string[] needles)
        {
            foreach (var needle in needles)
                if (value.Contains(needle)) return true;
            return false;
        }

        private void AddCharacter(string name, CharacterView.Side side)
        {
            var root = new GameObject("Character_" + name, typeof(RectTransform));
            root.transform.SetParent(characterRoot, false);
            var rt = (RectTransform)root.transform;
            rt.sizeDelta = new Vector2(320, 500);

            // Stage anchors (canvas frame, characterRoot is full-canvas).
            // Character PNG is displayed at 1.5x its native sprite rect, with no active-state scaling.
            // Y=-200 keeps the pose low and grounded in the VN stage.
            bool isLeft = side == CharacterView.Side.Left;
            float activeX = isLeft ? -300f : 300f;
            float restingX = isLeft ? -340f : 340f;
            float offscreenX = isLeft ? -900f : 900f;
            float y = -200f;

            var activePos = new Vector2(activeX, y);
            var restingPos = new Vector2(restingX, y);
            var offscreenPos = new Vector2(offscreenX, y);
            rt.anchoredPosition = offscreenPos;

            var sprite = CharacterPoseSprite(name, null);
            if (sprite != null)
            {
                var displaySize = CharacterDisplaySize(name, sprite);
                rt.sizeDelta = displaySize;
                var art = new GameObject("Portrait", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
                art.transform.SetParent(root.transform, false);
                var artRt = (RectTransform)art.transform;
                artRt.sizeDelta = displaySize;
                artRt.anchoredPosition = Vector2.zero;
                var img = art.GetComponent<Image>();
                img.sprite = sprite;
                img.SetNativeSize();
                artRt.sizeDelta = displaySize;
                img.preserveAspect = true;
                img.raycastTarget = false;
            }
            else
            {
                // Fallback geometric placeholder so the stage never breaks if art is missing.
                var color = CharacterColor(name);
                CreateBox("Body", root.transform, color, new Vector2(0, -110), new Vector2(320, 500), "");
                CreateBox("Head", root.transform, new Color(0.96f, 0.78f, 0.62f), new Vector2(0, 240), new Vector2(240, 240), "");
            }

            var view = root.AddComponent<CharacterView>();
            view.characterName = name;
            view.ConfigureStage(side, restingPos, activePos, offscreenPos);
        }

        private TMP_Text AddLabel(Transform parent, string text, int size, Vector2 pos, Vector2 wh)
        {
            var go = new GameObject("Label", typeof(RectTransform), typeof(CanvasRenderer), typeof(TextMeshProUGUI));
            go.transform.SetParent(parent, false);
            var rt = (RectTransform)go.transform; rt.sizeDelta = wh; rt.anchoredPosition = pos;
            var tmp = go.GetComponent<TextMeshProUGUI>(); tmp.text = text; tmp.fontSize = size; tmp.alignment = TextAlignmentOptions.Center; tmp.color = Color.black; tmp.raycastTarget = false;
            return tmp;
        }

        private void Clear(Transform t)
        {
            for (int i = t.childCount - 1; i >= 0; i--) Destroy(t.GetChild(i).gameObject);
        }
    }
}
