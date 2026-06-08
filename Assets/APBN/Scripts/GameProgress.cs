using UnityEngine;

namespace APBN
{
    public static class GameProgress
    {
        private const string Chapter2CompleteKey = "apbn_chapter_2_complete";

        public static bool IsChapter2Complete => PlayerPrefs.GetInt(Chapter2CompleteKey, 0) == 1;

        public static void MarkChapter2Complete()
        {
            PlayerPrefs.SetInt(Chapter2CompleteKey, 1);
            PlayerPrefs.Save();
        }

        public static void ResetAll()
        {
            PlayerPrefs.DeleteKey(Chapter2CompleteKey);
            PlayerPrefs.Save();
        }
    }
}
