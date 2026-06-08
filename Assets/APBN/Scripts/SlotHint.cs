using TMPro;
using UnityEngine;

namespace APBN
{
    public class SlotHint : MonoBehaviour
    {
        public string hintText;
        [SerializeField] private TMP_Text targetText;

        private void Start()
        {
            if (targetText == null) targetText = GetComponentInChildren<TMP_Text>();
            Hide();
        }

        public void Show()
        {
            if (targetText != null) targetText.text = hintText;
        }

        public void Hide()
        {
            if (targetText != null) targetText.text = "?";
        }
    }
}
