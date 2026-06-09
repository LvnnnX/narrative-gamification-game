using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace APBN
{
    public class MainMenuController : MonoBehaviour
    {
        [SerializeField] private string chapterSceneName = "ChapterRuntime";
        [SerializeField] private TMP_Text progressText;
        [SerializeField] private TMP_Text[] chapterLabels;
        [SerializeField] private Image[] chapterButtons;

        private void Start()
        {
            RefreshProgressText();
            RefreshChapterStatus();
        }

        public void StartGame()
        {
            SelectChapter(1);
        }

        public void SelectChapter(int chapterId)
        {
            GameProgress.SelectChapter(chapterId);
            SceneManager.LoadScene(chapterSceneName);
        }

        public void ResetProgress()
        {
            GameProgress.ResetAll();
            RefreshProgressText();
            RefreshChapterStatus();
        }

        private void RefreshProgressText()
        {
            if (progressText == null) return;
            progressText.text = $"Progress: {GameProgress.CompletedCount()}/{GameProgress.TotalChapters} chapter selesai";
        }

        private void RefreshChapterStatus()
        {
            for (int i = 0; i < 12; i++)
            {
                var complete = GameProgress.IsComplete(i + 1);
                if (chapterLabels != null && i < chapterLabels.Length && chapterLabels[i] != null)
                    chapterLabels[i].text = complete ? $"Ch {i+1:00} [v]" : $"Ch {i+1:00}";
                if (chapterButtons != null && i < chapterButtons.Length && chapterButtons[i] != null)
                    chapterButtons[i].color = complete ? new Color(0.3f, 0.65f, 0.3f) : new Color(1f, 0.78f, 0.28f);
            }
        }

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
