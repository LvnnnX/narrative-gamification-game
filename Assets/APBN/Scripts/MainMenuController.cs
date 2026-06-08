using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace APBN
{
    public class MainMenuController : MonoBehaviour
    {
        [SerializeField] private string chapterSceneName = "Chapter02";
        [SerializeField] private TMP_Text progressText;

        private void Start()
        {
            RefreshProgressText();
        }

        public void StartGame()
        {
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
            progressText.text = GameProgress.IsChapter2Complete
                ? "Progress: Chapter 2 complete"
                : "Progress: belum ada chapter selesai";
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
