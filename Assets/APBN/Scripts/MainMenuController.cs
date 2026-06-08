using UnityEngine;
using UnityEngine.SceneManagement;

namespace APBN
{
    public class MainMenuController : MonoBehaviour
    {
        [SerializeField] private string chapterSceneName = "Chapter02";

        public void StartGame()
        {
            SceneManager.LoadScene(chapterSceneName);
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
