using System.Collections;
using System.Text;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace APBN
{
    public class MainMenuController : MonoBehaviour
    {
        [SerializeField] private string chapterSceneName = "ChapterRuntime";

        [Header("Continue")]
        [SerializeField] private Button continueButton;
        [SerializeField] private TMP_Text continueLabel;
        [SerializeField] private TMP_Text progressSummaryLabel;
        [SerializeField] private Image progressFillImage;

        [Header("Chapter Replay")]
        [SerializeField] private GameObject chapterGridPanel;
        [SerializeField] private Transform chapterGridContainer;
        [SerializeField] private GameObject chapterButtonPrefab;

        [Header("Achievements")]
        [SerializeField] private GameObject achievementPanel;
        [SerializeField] private TMP_Text achievementText;

        [Header("Buku Kosakata")]
        [SerializeField] private GameObject bukuKosakataPanel;
        [SerializeField] private TMP_Text vocabText;
        [SerializeField] private TMP_InputField vocabSearchInput;
        [SerializeField] private TextAsset[] chapterJsonFiles;

        [Header("Settings")]
        [SerializeField] private GameObject settingsPanel;
        [SerializeField] private TMP_Text progressText;
        [SerializeField] private Toggle sfxToggle;
        [SerializeField] private TMP_Text sfxToggleLabel;
        [SerializeField] private Slider volumeSlider;
        [SerializeField] private TMP_Text volumeValueLabel;
        [SerializeField] private Slider textSpeedSlider;
        [SerializeField] private TMP_Text textSpeedValueLabel;
        [SerializeField] private TMP_Text resetButtonLabel;

        [Header("Buku Ayah Tracker")]
        [SerializeField] private BukuAyahTracker bukuAyahTracker;

        private bool resetArmed;
        private Coroutine resetFeedbackRoutine;

        private const string MuteKey = "apbn_sfx_muted";
        private const string VolumeKey = "apbn_sfx_volume";
        public const string TextSpeedKey = "apbn_text_speed";

        private void Start()
        {
            if (bukuKosakataPanel != null) bukuKosakataPanel.SetActive(false);
            if (chapterGridPanel != null) chapterGridPanel.SetActive(false);
            if (achievementPanel != null) achievementPanel.SetActive(false);
            if (settingsPanel != null) settingsPanel.SetActive(false);
            RefreshContinueState();
            RefreshProgressText();
            if (bukuAyahTracker != null) bukuAyahTracker.Refresh();
            ButtonFeel.AttachToAll(transform.root);
        }

        // ---- New Game ----
        public void NewGame()
        {
            GameProgress.SelectChapter(0);
            SceneManager.LoadScene(chapterSceneName);
        }

        // ---- Continue ----
        public void ContinueGame()
        {
            int target = ResumeChapter();
            GameProgress.SelectChapter(target);
            SceneManager.LoadScene(chapterSceneName);
        }

        private int ResumeChapter()
        {
            int selected = PlayerPrefs.GetInt("apbn_selected_chapter", 0);
            if (selected >= 1 && selected <= GameProgress.TotalChapters && !GameProgress.IsComplete(selected))
                return selected;

            for (int chapterId = 1; chapterId <= GameProgress.TotalChapters; chapterId++)
            {
                if (!GameProgress.IsComplete(chapterId)) return chapterId;
            }

            return Mathf.Clamp(selected, 1, GameProgress.TotalChapters);
        }

        private bool HasProgress()
        {
            return GameProgress.CompletedCount() > 0
                   || PlayerPrefs.GetInt("apbn_selected_chapter", 0) >= 1;
        }

        private void RefreshContinueState()
        {
            bool has = HasProgress();
            int completed = GameProgress.CompletedCount();
            int target = ResumeChapter();
            if (continueButton != null) continueButton.interactable = has;
            if (continueLabel != null)
            {
                continueLabel.text = has ? $"Continue (Ch {target:00})" : "Continue";
                var c = continueLabel.color;
                c.a = has ? 1f : 0.5f;
                continueLabel.color = c;
            }
            float percent = GameProgress.TotalChapters <= 0 ? 0f : completed / (float)GameProgress.TotalChapters;
            if (progressFillImage != null) progressFillImage.fillAmount = Mathf.Clamp01(percent);
            if (progressSummaryLabel != null)
            {
                int pct = Mathf.RoundToInt(percent * 100f);
                if (!has)
                    progressSummaryLabel.text = $"Progress 0/{GameProgress.TotalChapters} (0%) - Start a new journey";
                else if (completed >= GameProgress.TotalChapters)
                    progressSummaryLabel.text = $"Progress {GameProgress.TotalChapters}/{GameProgress.TotalChapters} (100%) - Story complete";
                else
                    progressSummaryLabel.text = $"Progress {completed}/{GameProgress.TotalChapters} ({pct}%) - Current: Chapter {target:00}";
            }
        }

        // ---- Buku Kosakata ----
        public void OpenBukuKosakata()
        {
            if (vocabSearchInput != null) vocabSearchInput.SetTextWithoutNotify(string.Empty);
            RefreshVocabSearch(string.Empty);
            if (bukuKosakataPanel != null) bukuKosakataPanel.SetActive(true);
        }

        public void OnVocabSearchChanged(string query)
        {
            RefreshVocabSearch(query);
        }

        private void RefreshVocabSearch(string query)
        {
            if (vocabText != null) vocabText.text = BuildVocabText(query);
        }

        public void CloseBukuKosakata()
        {
            if (bukuKosakataPanel != null) bukuKosakataPanel.SetActive(false);
        }

        // ---- Chapter Replay ----
        public void OpenChapterGrid()
        {
            if (chapterGridPanel == null || chapterGridContainer == null || chapterButtonPrefab == null) return;
            foreach (Transform child in chapterGridContainer)
                if (child.gameObject != chapterButtonPrefab) Destroy(child.gameObject);

            for (int i = 0; i < chapterJsonFiles.Length; i++)
            {
                var asset = chapterJsonFiles[i];
                if (asset == null) continue;
                ChapterJsonData data;
                try { data = JsonUtility.FromJson<ChapterJsonData>(asset.text); }
                catch { continue; }
                if (data == null || data.chapterId == 0) continue; // skip tutorial
                int cid = data.chapterId;
                bool done = GameProgress.IsComplete(cid);
                bool current = cid == ResumeChapter();
                bool unlocked = done || current;

                var btnGo = Instantiate(chapterButtonPrefab, chapterGridContainer);
                btnGo.SetActive(true);
                var btn = btnGo.GetComponent<Button>();
                var label = btnGo.GetComponentInChildren<TMP_Text>();
                if (label != null)
                {
                    string state = done ? "[DONE]" : (current ? "[CURRENT]" : "[LOCKED]");
                    label.text = $"Ch {cid:00} {state}\n{data.title}";
                    label.color = done ? new Color(0.32f, 0.72f, 0.42f) : (current ? new Color(0.88f, 0.54f, 0.18f) : new Color(0.12f, 0.08f, 0.04f));
                }
                if (btn != null)
                {
                    btn.interactable = unlocked;
                    int chapterId = cid;
                    btn.onClick.AddListener(() => ReplayChapter(chapterId));
                }
            }
            chapterGridPanel.SetActive(true);
        }

        public void CloseChapterGrid()
        {
            if (chapterGridPanel != null) chapterGridPanel.SetActive(false);
        }

        public void ReplayChapter(int chapterId)
        {
            GameProgress.SelectChapter(chapterId);
            SceneManager.LoadScene(chapterSceneName);
        }

        // ---- Achievements ----
        public void OpenAchievements()
        {
            if (achievementText != null) achievementText.text = BuildAchievementText();
            if (achievementPanel != null) achievementPanel.SetActive(true);
        }

        public void CloseAchievements()
        {
            if (achievementPanel != null) achievementPanel.SetActive(false);
        }

        private string BuildAchievementText()
        {
            var sb = new StringBuilder();
            int unlocked = 0;
            int total = AchievementBus.Known.GetLength(0);
            for (int i = 0; i < total; i++)
            {
                string id = AchievementBus.Known[i, 0];
                string title = AchievementBus.Known[i, 1];
                string body = AchievementBus.Known[i, 2];
                bool done = AchievementBus.IsUnlocked(id);
                if (done) unlocked++;
                sb.Append(done ? "[DONE] " : "[LOCKED] ").Append("<b>").Append(title).Append("</b>\n");
                sb.Append(body).Append("\n\n");
            }
            return $"<b>{unlocked}/{total} achievement terbuka</b>\n\n" + sb.ToString().TrimEnd();
        }

        private string BuildVocabText(string query)
        {
            if (chapterJsonFiles == null || chapterJsonFiles.Length == 0)
                return "Kosakata belum tersedia.";
            var sb = new StringBuilder();
            string q = (query ?? string.Empty).Trim().ToLowerInvariant();
            int totalWords = 0;
            int learnedWords = 0;
            int shownWords = 0;

            foreach (var asset in chapterJsonFiles)
            {
                if (asset == null) continue;
                ChapterJsonData data;
                try { data = JsonUtility.FromJson<ChapterJsonData>(asset.text); }
                catch { continue; }
                if (data == null || data.vocab == null || data.vocab.Length == 0) continue;
                if (data.chapterId == 0) continue;

                bool done = GameProgress.IsComplete(data.chapterId);
                totalWords += data.vocab.Length;
                if (done) learnedWords += data.vocab.Length;

                var chapterBlock = new StringBuilder();
                foreach (var word in data.vocab)
                {
                    if (string.IsNullOrWhiteSpace(word)) continue;
                    if (q.Length > 0 && !word.ToLowerInvariant().Contains(q)) continue;
                    chapterBlock.Append("- ").Append(word).Append('\n');
                    shownWords++;
                }
                if (chapterBlock.Length == 0) continue;

                sb.Append("<b>Chapter ").Append(data.chapterId).Append(" - ").Append(data.title);
                sb.Append(done ? " [DONE]</b>\n" : "</b>\n");
                sb.Append(chapterBlock);
                sb.Append('\n');
            }

            var filter = q.Length > 0 ? $"Filter: {query} - {shownWords} hasil\n" : string.Empty;
            var affinityLine = $"<b>{Affinity.AyuPhase()}</b>\n\n";
            var summary = $"<b>Total: {learnedWords}/{totalWords} kata dipelajari</b>\n{filter}\n";
            return affinityLine + summary + (sb.Length > 0 ? sb.ToString().TrimEnd() : "Tidak ada kosakata yang cocok.");
        }

        // ---- Settings ----
        public void OpenSettings()
        {
            resetArmed = false;
            if (resetFeedbackRoutine != null)
            {
                StopCoroutine(resetFeedbackRoutine);
                resetFeedbackRoutine = null;
            }
            UpdateResetButtonLabel();
            RefreshProgressText();
            RefreshSfxControls();
            if (settingsPanel != null) settingsPanel.SetActive(true);
        }

        private void RefreshSfxControls()
        {
            bool muted = PlayerPrefs.GetInt(MuteKey, 0) == 1;
            float vol = PlayerPrefs.GetFloat(VolumeKey, 1f);
            float textSpeed = PlayerPrefs.GetFloat(TextSpeedKey, 1f);
            // set without firing onValueChanged so we don't write back redundantly
            if (sfxToggle != null) sfxToggle.SetIsOnWithoutNotify(!muted);
            if (volumeSlider != null) volumeSlider.SetValueWithoutNotify(vol);
            if (textSpeedSlider != null) textSpeedSlider.SetValueWithoutNotify(textSpeed);
            UpdateSfxLabel(!muted);
            UpdateVolumeLabel(vol);
            UpdateTextSpeedLabel(textSpeed);
        }

        // Toggle is "SFX On" -> isOn == true means NOT muted
        public void OnSfxToggleChanged(bool sfxOn)
        {
            PlayerPrefs.SetInt(MuteKey, sfxOn ? 0 : 1);
            PlayerPrefs.Save();
            if (SfxBus.Instance != null) SfxBus.Instance.SetMuted(!sfxOn);
            UpdateSfxLabel(sfxOn);
            if (sfxOn) SfxBus.Instance?.Click();
        }

        public void OnVolumeChanged(float value)
        {
            float v = Mathf.Clamp01(value);
            PlayerPrefs.SetFloat(VolumeKey, v);
            PlayerPrefs.Save();
            if (SfxBus.Instance != null) SfxBus.Instance.SetVolume(v);
            UpdateVolumeLabel(v);
        }

        public void TestSfx()
        {
            SfxBus.Instance?.Correct();
        }

        public void OnTextSpeedChanged(float value)
        {
            float v = Mathf.Clamp(value, 0.5f, 2f);
            PlayerPrefs.SetFloat(TextSpeedKey, v);
            PlayerPrefs.Save();
            UpdateTextSpeedLabel(v);
        }

        private void UpdateTextSpeedLabel(float value)
        {
            if (textSpeedValueLabel != null) textSpeedValueLabel.text = Mathf.RoundToInt(Mathf.Clamp(value, 0.5f, 2f) * 100f) + "%";
        }

        private void UpdateVolumeLabel(float value)
        {
            if (volumeValueLabel != null) volumeValueLabel.text = Mathf.RoundToInt(Mathf.Clamp01(value) * 100f) + "%";
        }

        private void UpdateSfxLabel(bool sfxOn)
        {
            if (sfxToggleLabel != null) sfxToggleLabel.text = sfxOn ? "SFX: On" : "SFX: Off";
        }

        public void CloseSettings()
        {
            resetArmed = false;
            if (resetFeedbackRoutine != null)
            {
                StopCoroutine(resetFeedbackRoutine);
                resetFeedbackRoutine = null;
            }
            UpdateResetButtonLabel();
            RefreshProgressText();
            if (settingsPanel != null) settingsPanel.SetActive(false);
        }

        public void ResetProgress()
        {
            if (!resetArmed)
            {
                resetArmed = true;
                UpdateResetButtonLabel();
                return;
            }

            GameProgress.ResetAll();
            AchievementBus.ResetAll();
            Affinity.Reset();
            ResetMechanicTips();
            resetArmed = false;
            UpdateResetButtonLabel();
            RefreshContinueState();
            ShowResetFeedback();
        }

        private void UpdateResetButtonLabel()
        {
            if (resetButtonLabel != null)
                resetButtonLabel.text = resetArmed ? "Tap Again: Reset All" : "Reset All Progress";
        }

        private void ResetMechanicTips()
        {
            string[] types = { "fill", "pick", "pairs", "dialog", "scramble", "fillmulti", "sentence", "categorize", "spotmistake", "legacy" };
            foreach (var type in types) PlayerPrefs.DeleteKey("apbn_tip_seen_" + type);
            PlayerPrefs.Save();
        }

        private void ShowResetFeedback()
        {
            if (resetFeedbackRoutine != null) StopCoroutine(resetFeedbackRoutine);
            resetFeedbackRoutine = StartCoroutine(ResetFeedback());
        }

        private IEnumerator ResetFeedback()
        {
            if (progressText != null) progressText.text = "Progress, achievements, affinity, and tips reset.";
            yield return new WaitForSeconds(1.2f);
            RefreshProgressText();
            resetFeedbackRoutine = null;
        }

        private void RefreshProgressText()
        {
            if (progressText == null) return;
            progressText.text = $"Progress: {GameProgress.CompletedCount()}/{GameProgress.TotalChapters} chapter selesai";
        }

        // ---- Exit ----
        public void QuitGame()
        {
#if UNITY_EDITOR
            UnityEditor.EditorApplication.isPlaying = false;
#else
            Application.Quit();
#endif
        }
    }
}
