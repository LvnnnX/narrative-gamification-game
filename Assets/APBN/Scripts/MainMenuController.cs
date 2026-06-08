using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace APBN
{
    public class MainMenuController : MonoBehaviour
    {
        [SerializeField] private string chapterSceneName = "ChapterRuntime";
        [SerializeField] private TMP_Text progressText;

        private void Start() => RefreshProgressText();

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
        }

        private void RefreshProgressText()
        {
            if (progressText == null) return;
            progressText.text = $"Progress: {GameProgress.CompletedCount()}/{GameProgress.TotalChapters} chapter selesai";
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
