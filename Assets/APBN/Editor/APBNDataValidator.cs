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
            var files = Directory.GetFiles("Assets/APBN/Data", "chapter_*.json");
            System.Array.Sort(files);

            if (files.Length < 12)
                issues.Add($"Expected at least 12 chapter files, found {files.Length}.");

            var seenIds = new HashSet<int>();

            foreach (var path in files)
            {
                var json = File.ReadAllText(path);
                var chapter = JsonUtility.FromJson<ChapterJsonData>(json);
                if (chapter == null) { issues.Add($"{path}: JSON parse returned null."); continue; }

                var cid = chapter.chapterId;

                if (cid < 0 || cid > 12) issues.Add($"{path}: chapterId {cid} out of range 0-12.");
                if (!seenIds.Add(cid)) issues.Add($"{path}: duplicate chapterId {cid}.");
                if (string.IsNullOrWhiteSpace(chapter.title)) issues.Add($"{path}: empty title.");
                if (string.IsNullOrWhiteSpace(chapter.location)) issues.Add($"{path}: empty location.");
                if (chapter.introDialog == null || chapter.introDialog.Length == 0) issues.Add($"{path}: introDialog empty.");
                else CheckDialogAssets(path, chapter.introDialog, issues);
                if (chapter.vocab == null || chapter.vocab.Length == 0) issues.Add($"{path}: vocab empty.");

                CheckLocationBackground(path, chapter.location, issues);
                CheckDuplicate(path, "vocab", chapter.vocab, issues);
                if (chapter.prolog != null) CheckDialogAssets(path, chapter.prolog, issues);
                if (chapter.epilog != null) CheckDialogAssets(path, chapter.epilog, issues);
                ValidatePuzzleData(path, chapter, issues);
            }

            if (issues.Count == 0)
                Debug.Log($"APBN chapter data OK. Checked {files.Length} chapters.");
            else
                Debug.LogError("APBN chapter data issues:\n" + string.Join("\n", issues));
        }

        private static void ValidatePuzzleData(string path, ChapterJsonData chapter, List<string> issues)
        {
            var pt = chapter.puzzleType;
            var pd = chapter.puzzleData;

            switch (pt)
            {
                case "fill":
                    if (string.IsNullOrWhiteSpace(pd.fillText)) issues.Add($"{path}: puzzleData.fillText empty.");
                    if (string.IsNullOrWhiteSpace(pd.fillAnswer)) issues.Add($"{path}: puzzleData.fillAnswer empty.");
                    break;
                case "pick":
                    if (string.IsNullOrWhiteSpace(pd.pickQuestion)) issues.Add($"{path}: puzzleData.pickQuestion empty.");
                    if (pd.pickOptions == null || pd.pickOptions.Length < 3) issues.Add($"{path}: puzzleData.pickOptions needs >= 3.");
                    if (pd.pickCorrect < 0 || pd.pickCorrect >= (pd.pickOptions?.Length ?? 0)) issues.Add($"{path}: pickCorrect out of range.");
                    break;
                case "pairs":
                    if (pd.matchLeft == null || pd.matchLeft.Length < 2) issues.Add($"{path}: puzzleData.matchLeft needs >= 2.");
                    if (pd.matchRight == null || pd.matchRight.Length < 2) issues.Add($"{path}: puzzleData.matchRight needs >= 2.");
                    if (pd.matchLeft?.Length != pd.matchRight?.Length) issues.Add($"{path}: matchLeft/matchRight length mismatch.");
                    break;
                case "dialog":
                    if (string.IsNullOrWhiteSpace(pd.dialogueLine)) issues.Add($"{path}: puzzleData.dialogueLine empty.");
                    if (pd.dialogueOptions == null || pd.dialogueOptions.Length < 2) issues.Add($"{path}: puzzleData.dialogueOptions needs >= 2.");
                    if (pd.dialogueCorrect < 0 || pd.dialogueCorrect >= (pd.dialogueOptions?.Length ?? 0)) issues.Add($"{path}: dialogueCorrect out of range.");
                    break;
                case "scramble":
                    if (string.IsNullOrWhiteSpace(pd.scrambleAnswer)) issues.Add($"{path}: puzzleData.scrambleAnswer empty.");
                    if (pd.scrambleAnswer?.Length < 2) issues.Add($"{path}: scrambleAnswer too short.");
                    break;
                case "order":
                case "choice":
                case "match":
                    // Legacy drag-drop types
                    if (chapter.puzzleItems == null || chapter.puzzleItems.Length < 2)
                        issues.Add($"{path}: legacy puzzleItems needs >= 2.");
                    break;
                default:
                    issues.Add($"{path}: unknown puzzleType '{pt}'.");
                    break;
            }
        }

        private static void CheckLocationBackground(string path, string location, List<string> issues)
        {
            var slug = BackgroundSlug(location);

            if (string.IsNullOrEmpty(slug))
            {
                issues.Add($"{path}: no background mapping for location '{location}'.");
                return;
            }

            var assetPath = $"Assets/Resources/APBN/Backgrounds/bg_{slug}.png";
            if (!File.Exists(assetPath))
                issues.Add($"{path}: missing background {assetPath}.");
        }

        private static string BackgroundSlug(string location)
        {
            return location switch
            {
                "rumah lama Agus" => "rumah_lama_agus",
                "rumah lama Agus, hujan" => "rumah_lama_agus",
                "rumah kota lama Agus" => "rumah_lama_agus",
                "depan rumah Nenek" => "depan_rumah_nenek",
                "kamar lama ayah" => "kamar_ayah_nostalgia",
                "kamar ayah, sore" => "kamar_ayah_nostalgia",
                "kamar ayah, malam" => "kamar_ayah_malam",
                "kamar ayah, malam, hujan" => "kamar_ayah_malam",
                "paon/dapur" => "paon_dapur",
                "paon (dapur)" => "paon_dapur",
                "dapur" => "paon_dapur",
                "natah rumah" => "natah_pagi",
                "halaman rumah" => "natah_pagi",
                "natah" => "natah_pagi",
                "natah pagi" => "natah_pagi",
                "natah, rumah Nenek" => "natah_pagi",
                "pasar desa" => "pasar_desa",
                "bale banjar" => "bale_banjar",
                "banjar" => "bale_banjar",
                "natah sore hari" => "natah_sore_hari",
                "natah, sore" => "natah_sore_hari",
                "natah malam" => "natah_sore_hari",
                "sungai" => "natah_sore_hari",
                "area banten" => "merajan",
                "pura desa" => "merajan",
                "merajan" => "merajan",
                "rumah tetangga" => "rumah_tetangga",
                "jalan desa" => "jalan_desa",
                "jalan menuju rumah tetangga" => "jalan_desa",
                "teras rumah" => "teras_rumah",
                "teras rumah Nenek" => "teras_rumah",
                "teras malam" => "teras_rumah",
                "teras malam → natah pagi" => "teras_rumah",
                "rumah Nenek + epilog" => "rumah_nenek_epilog",
                _ => string.Empty
            };
        }

        private static void CheckDialogAssets(string path, DialogLine[] lines, List<string> issues)
        {
            foreach (var line in lines)
            {
                if (line == null || string.IsNullOrWhiteSpace(line.speaker)) continue;
                var assetPath = $"Assets/Resources/APBN/Characters/char_{CharacterPortraitSlug(line.speaker)}.png";
                if (!File.Exists(assetPath))
                    issues.Add($"{path}: missing portrait {assetPath}.");
            }
        }

        private static string CharacterPortraitSlug(string speaker)
        {
            if (string.IsNullOrWhiteSpace(speaker)) return "agus";
            var lower = speaker.ToLowerInvariant();
            if (lower.Contains("ibu agus") || lower.Contains("mama agus") || lower.Contains("ibu")) return "ibu_agus";
            if (lower.Contains("ayah")) return "ayah_agus";
            if (lower.Contains("pak made")) return "pak_made";
            if (lower.Contains("dadong") || lower.Contains("nenek")) return "nenek";
            if (lower.Contains("ayu")) return "ayu";
            if (lower.Contains("agus")) return "agus";
            if (lower.Contains("anak")) return "anak";
            if (lower.Contains("pedagang")) return "pedagang";
            if (lower.Contains("warga")) return "agus";
            return lower.Replace(" ", "_");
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
