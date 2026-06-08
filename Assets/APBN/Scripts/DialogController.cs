using System.Collections.Generic;
using TMPro;
using UnityEngine;

namespace APBN
{
    public class DialogController : MonoBehaviour
    {
        [SerializeField] private TMP_Text speakerText;
        [SerializeField] private TMP_Text bodyText;
        [SerializeField] private GameObject dialogRoot;
        [SerializeField] private GameObject puzzleRoot;
        [SerializeField] private List<DialogLine> lines = new();

        private int index;

        private void Start()
        {
            if (puzzleRoot != null) puzzleRoot.SetActive(false);
            ShowLine(0);
        }

        public void Next()
        {
            index++;
            if (index >= lines.Count)
            {
                if (puzzleRoot != null) puzzleRoot.SetActive(true);
                if (dialogRoot != null) dialogRoot.SetActive(false);
                else gameObject.SetActive(false);
                return;
            }
            ShowLine(index);
        }

        private void ShowLine(int i)
        {
            if (lines.Count == 0) return;
            speakerText.text = lines[i].speaker;
            bodyText.text = lines[i].text;
        }
    }
}
