using UnityEngine;

namespace APBN
{
    public static class GameProgress
    {
        public const int TotalChapters = 12;

        public static bool IsComplete(int chapterId) => PlayerPrefs.GetInt(Key(chapterId), 0) == 1;

        public static void MarkComplete(int chapterId)
        {
            PlayerPrefs.SetInt(Key(chapterId), 1);
            PlayerPrefs.Save();
        }

        public static int CompletedCount()
        {
            var count = 0;
            for (int i = 1; i <= TotalChapters; i++) if (IsComplete(i)) count++;
            return count;
        }

        public static void SelectChapter(int chapterId)
        {
            PlayerPrefs.SetInt("apbn_selected_chapter", chapterId);
            PlayerPrefs.Save();
        }

        public static void ResetAll()
        {
            for (int i = 1; i <= TotalChapters; i++) PlayerPrefs.DeleteKey(Key(i));
            PlayerPrefs.DeleteKey("apbn_selected_chapter");
            PlayerPrefs.DeleteKey("apbn_tutorial_seen");
            PlayerPrefs.Save();
        }

        private static string Key(int chapterId) => $"apbn_chapter_{chapterId}_complete";
    }
}
