using System.Linq;
using TMPro;
using UnityEngine;

namespace APBN
{
    public class PuzzleController : MonoBehaviour
    {
        [SerializeField] private DropSlot[] slots;
        [SerializeField] private GameObject completePanel;
        [SerializeField] private TMP_Text rewardText;
        [SerializeField] private TMP_Text feedbackText;

        private void Start()
        {
            if (slots == null || slots.Length == 0) slots = FindObjectsByType<DropSlot>(FindObjectsSortMode.None);
            if (completePanel != null) completePanel.SetActive(false);
        }

        public void ShowFeedback(string message)
        {
            if (feedbackText != null) feedbackText.text = message;
        }

        public void CheckComplete()
        {
            if (slots.All(s => s.IsFilled))
            {
                GameProgress.MarkChapter2Complete();
                ShowFeedback("Bagus. Semua bagian rumah sudah tepat.");
                if (rewardText != null) rewardText.text = "Kosakata: kiwa = kiri, tengen = kanan, paon = dapur";
                if (completePanel != null) completePanel.SetActive(true);
            }
        }
    }
}
