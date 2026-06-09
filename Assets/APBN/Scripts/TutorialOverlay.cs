using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace APBN
{
    public class TutorialOverlay : MonoBehaviour
    {
        [SerializeField] private GameObject root;
        [SerializeField] private TMP_Text titleText;
        [SerializeField] private TMP_Text bodyText;
        [SerializeField] private Button nextButton;

        private const string SeenKey = "apbn_tutorial_seen";
        private int step;

        private readonly string[] titles = { "Cerita", "Puzzle", "Salah Tidak Apa" };
        private readonly string[] bodies = {
            "Tekan Next untuk lanjut membaca dialog.",
            "Seret item dari tray bawah ke slot yang cocok.",
            "Kalau salah, item akan kembali. Perhatikan konteks cerita dan kosakata."
        };

        private void Awake()
        {
            if (nextButton != null) nextButton.onClick.AddListener(Next);
            if (root != null) root.SetActive(false);
        }

        public void ShowIfNeeded()
        {
            if (PlayerPrefs.GetInt(SeenKey, 0) == 1) return;
            step = 0;
            ShowStep();
        }

        public void Next()
        {
            SfxBus.Instance?.Click();
            step++;
            if (step >= titles.Length)
            {
                PlayerPrefs.SetInt(SeenKey, 1);
                PlayerPrefs.Save();
                if (root != null) root.SetActive(false);
                return;
            }
            ShowStep();
        }

        private void ShowStep()
        {
            if (root != null) root.SetActive(true);
            if (titleText != null) titleText.text = titles[step];
            if (bodyText != null) bodyText.text = bodies[step];
        }
    }
}
