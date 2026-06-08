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
        [SerializeField] private TextAsset chapterJson;
        [SerializeField] private CharacterView[] characters;
        [SerializeField] private List<DialogLine> lines = new();

        private int index;

        private void Start()
        {
            LoadChapterJsonIfAssigned();
            if (puzzleRoot != null) puzzleRoot.SetActive(false);
            ShowLine(0);
        }

        private void LoadChapterJsonIfAssigned()
        {
            if (chapterJson == null) return;
            var data = UnityEngine.JsonUtility.FromJson<ChapterJsonData>(chapterJson.text);
            if (data?.introDialog == null) return;
            lines = new List<DialogLine>(data.introDialog);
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
            HighlightSpeaker(lines[i].speaker);
        }

        private void HighlightSpeaker(string speaker)
        {
            if (characters == null) return;
            foreach (var character in characters)
            {
                if (character == null) continue;
                character.SetActiveSpeaker(character.characterName == speaker);
            }
        }
    }
}
