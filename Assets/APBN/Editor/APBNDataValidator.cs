using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEngine;

namespace APBN.EditorTools
{
    public static class APBNDataValidator
    {
        [MenuItem("APBN/Validate Chapter Data")]
        public static void ValidateChapterData()
        {
            var issues = new List<string>();
            var files = Directory.GetFiles("Assets/APBN/Data", "chapter_??.json");
            System.Array.Sort(files);

            if (files.Length != GameProgress.TotalChapters)
                issues.Add($"Expected {GameProgress.TotalChapters} chapter_??.json files, found {files.Length}.");

            for (int i = 0; i < files.Length; i++)
            {
                var path = files[i];
                var json = File.ReadAllText(path);
                var chapter = JsonUtility.FromJson<ChapterJsonData>(json);
                var expectedId = i + 1;

                if (chapter == null)
                {
                    issues.Add($"{path}: JSON parse returned null.");
                    continue;
                }

                if (chapter.chapterId != expectedId)
                    issues.Add($"{path}: chapterId {chapter.chapterId} != expected {expectedId}.");
                if (string.IsNullOrWhiteSpace(chapter.title)) issues.Add($"{path}: empty title.");
                if (string.IsNullOrWhiteSpace(chapter.location)) issues.Add($"{path}: empty location.");
                if (chapter.introDialog == null || chapter.introDialog.Length == 0) issues.Add($"{path}: introDialog empty.");
                if (chapter.puzzleItems == null || chapter.puzzleItems.Length < 2) issues.Add($"{path}: puzzleItems needs at least 2 items.");
                if (chapter.vocab == null || chapter.vocab.Length == 0) issues.Add($"{path}: vocab empty.");
                CheckDuplicate(path, "puzzleItems", chapter.puzzleItems, issues);
                CheckDuplicate(path, "vocab", chapter.vocab, issues);
            }

            if (issues.Count == 0)
                Debug.Log($"APBN chapter data OK. Checked {files.Length} chapters.");
            else
                Debug.LogError("APBN chapter data issues:\n" + string.Join("\n", issues));
        }

        private static void CheckDuplicate(string path, string field, string[] values, List<string> issues)
        {
            if (values == null) return;
            var seen = new HashSet<string>();
            foreach (var value in values)
            {
                var key = value == null ? string.Empty : value.Trim();
                if (key.Length == 0) issues.Add($"{path}: empty {field} value.");
                else if (!seen.Add(key)) issues.Add($"{path}: duplicate {field} value '{key}'.");
            }
        }
    }
}
