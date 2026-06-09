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
                else CheckDialogAssets(path, chapter.introDialog, issues);
                if (chapter.puzzleItems == null || chapter.puzzleItems.Length < 2) issues.Add($"{path}: puzzleItems needs at least 2 items.");
                if (chapter.vocab == null || chapter.vocab.Length == 0) issues.Add($"{path}: vocab empty.");
                CheckLocationBackground(path, chapter.location, issues);
                CheckDuplicate(path, "puzzleItems", chapter.puzzleItems, issues);
                CheckDuplicate(path, "vocab", chapter.vocab, issues);
                if (chapter.prolog != null) CheckDialogAssets(path, chapter.prolog, issues);
                if (chapter.epilog != null) CheckDialogAssets(path, chapter.epilog, issues);
            }

            if (issues.Count == 0)
                Debug.Log($"APBN chapter data OK. Checked {files.Length} chapters.");
            else
                Debug.LogError("APBN chapter data issues:\n" + string.Join("\n", issues));
        }

        private static void CheckLocationBackground(string path, string location, List<string> issues)
        {
            var slug = location switch
            {
                "rumah lama Agus" => "rumah_lama_agus",
                "depan rumah Nenek" => "depan_rumah_nenek",
                "kamar lama ayah" => "kamar_lama_ayah",
                "paon/dapur" => "paon_dapur",
                "natah rumah" => "natah_rumah",
                "pasar desa" => "pasar_desa",
                "bale banjar" => "bale_banjar",
                "natah sore hari" => "natah_sore_hari",
                "area banten" => "area_banten",
                "rumah tetangga" => "rumah_tetangga",
                "teras rumah" => "teras_rumah",
                "rumah Nenek + epilog" => "rumah_nenek_epilog",
                _ => string.Empty
            };

            if (string.IsNullOrEmpty(slug))
            {
                issues.Add($"{path}: no background mapping for location '{location}'.");
                return;
            }

            var assetPath = $"Assets/Resources/APBN/Backgrounds/bg_{slug}.png";
            if (!File.Exists(assetPath)) issues.Add($"{path}: missing background {assetPath}.");
        }

        private static void CheckDialogAssets(string path, DialogLine[] lines, List<string> issues)
        {
            foreach (var line in lines)
            {
                if (line == null || string.IsNullOrWhiteSpace(line.speaker)) continue;
                var assetPath = $"Assets/Resources/APBN/Characters/char_{line.speaker.ToLowerInvariant()}.png";
                if (!File.Exists(assetPath)) issues.Add($"{path}: missing portrait {assetPath}.");
            }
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
