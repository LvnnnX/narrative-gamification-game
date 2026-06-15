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

            if (files.Length < 13)
                issues.Add($"Expected at least 13 chapter files, found {files.Length}.");

            var seenIds = new HashSet<int>();

            foreach (var path in files)
            {
                var json = File.ReadAllText(path);
                var chapter = JsonUtility.FromJson<ChapterJsonData>(json);
                if (chapter == null) { issues.Add($"{path}: JSON parse returned null."); continue; }

                var cid = chapter.chapterId;

                if (cid < 0 || cid > 13) issues.Add($"{path}: chapterId {cid} out of range 0-13.");
                if (!seenIds.Add(cid)) issues.Add($"{path}: duplicate chapterId {cid}.");
                if (string.IsNullOrWhiteSpace(chapter.title)) issues.Add($"{path}: empty title.");
                if (string.IsNullOrWhiteSpace(chapter.location)) issues.Add($"{path}: empty location.");
                if (string.IsNullOrWhiteSpace(chapter.musicTrack))
                    issues.Add($"{path}: empty or missing musicTrack field.");
                else if (!IsValidMusicTrack(chapter.musicTrack))
                    issues.Add($"{path}: musicTrack '{chapter.musicTrack}' not in valid set (T01–T10).");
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
                case "fillmulti":
                    if (pd.fillMultiBlanks == null || pd.fillMultiBlanks.Length < 2)
                        issues.Add($"{path}: puzzleData.fillMultiBlanks needs >= 2 rows.");
                    else
                    {
                        for (int i = 0; i < pd.fillMultiBlanks.Length; i++)
                        {
                            var b = pd.fillMultiBlanks[i];
                            if (b == null) { issues.Add($"{path}: fillMultiBlanks[{i}] null."); continue; }
                            if (string.IsNullOrWhiteSpace(b.prompt))
                                issues.Add($"{path}: fillMultiBlanks[{i}].prompt empty.");
                            if (b.options == null || b.options.Length < 2)
                                issues.Add($"{path}: fillMultiBlanks[{i}].options needs >= 2.");
                            else if (b.correct < 0 || b.correct >= b.options.Length)
                                issues.Add($"{path}: fillMultiBlanks[{i}].correct out of range.");
                        }
                    }
                    break;
                case "sentence":
                    if (pd.sentenceTiles == null || pd.sentenceTiles.Length < 2)
                        issues.Add($"{path}: puzzleData.sentenceTiles needs >= 2.");
                    if (pd.sentenceAnswer == null || pd.sentenceAnswer.Length < 2)
                        issues.Add($"{path}: puzzleData.sentenceAnswer needs >= 2.");
                    if (pd.sentenceTiles != null && pd.sentenceAnswer != null)
                    {
                        // every answer phrase must exist somewhere in the tile pool
                        var pool = new HashSet<string>();
                        foreach (var t in pd.sentenceTiles)
                            if (!string.IsNullOrWhiteSpace(t)) pool.Add(t.Trim());
                        foreach (var a in pd.sentenceAnswer)
                        {
                            if (string.IsNullOrWhiteSpace(a))
                                issues.Add($"{path}: sentenceAnswer contains empty phrase.");
                            else if (!pool.Contains(a.Trim()))
                                issues.Add($"{path}: sentenceAnswer phrase '{a}' missing from sentenceTiles.");
                        }
                    }
                    // Optional Stage B: if any of its fields are populated, all must be valid.
                    bool hasB = (pd.sentenceTilesB != null && pd.sentenceTilesB.Length > 0)
                              || (pd.sentenceAnswerB != null && pd.sentenceAnswerB.Length > 0);
                    if (hasB)
                    {
                        if (pd.sentenceTilesB == null || pd.sentenceTilesB.Length < 2)
                            issues.Add($"{path}: puzzleData.sentenceTilesB needs >= 2.");
                        if (pd.sentenceAnswerB == null || pd.sentenceAnswerB.Length < 2)
                            issues.Add($"{path}: puzzleData.sentenceAnswerB needs >= 2.");
                        if (pd.sentenceTilesB != null && pd.sentenceAnswerB != null)
                        {
                            var poolB = new HashSet<string>();
                            foreach (var t in pd.sentenceTilesB)
                                if (!string.IsNullOrWhiteSpace(t)) poolB.Add(t.Trim());
                            foreach (var a in pd.sentenceAnswerB)
                            {
                                if (string.IsNullOrWhiteSpace(a))
                                    issues.Add($"{path}: sentenceAnswerB contains empty phrase.");
                                else if (!poolB.Contains(a.Trim()))
                                    issues.Add($"{path}: sentenceAnswerB phrase '{a}' missing from sentenceTilesB.");
                            }
                        }
                    }
                    break;
                case "categorize":
                    if (pd.categorizeTiles == null || pd.categorizeTiles.Length < 2)
                        issues.Add($"{path}: puzzleData.categorizeTiles needs >= 2.");
                    if (pd.categorizeBuckets == null || pd.categorizeBuckets.Length < 2)
                        issues.Add($"{path}: puzzleData.categorizeBuckets needs >= 2.");
                    if (pd.categorizeAnswer == null || pd.categorizeAnswer.Length != (pd.categorizeTiles?.Length ?? 0))
                        issues.Add($"{path}: categorizeAnswer length must match categorizeTiles length.");
                    if (pd.categorizeAnswer != null && pd.categorizeBuckets != null)
                    {
                        for (int i = 0; i < pd.categorizeAnswer.Length; i++)
                        {
                            int b = pd.categorizeAnswer[i];
                            if (b < 0 || b >= pd.categorizeBuckets.Length)
                                issues.Add($"{path}: categorizeAnswer[{i}]={b} out of bucket range.");
                        }
                    }
                    break;
                case "spotmistake":
                    if (pd.spotItems == null || pd.spotItems.Length < 2)
                        issues.Add($"{path}: puzzleData.spotItems needs >= 2.");
                    if (pd.spotItems != null && (pd.spotMistakeIndex < 0 || pd.spotMistakeIndex >= pd.spotItems.Length))
                        issues.Add($"{path}: spotMistakeIndex out of range.");
                    // Stage 2 reuses pick* fields
                    if (string.IsNullOrWhiteSpace(pd.pickQuestion))
                        issues.Add($"{path}: spotmistake stage 2 needs pickQuestion.");
                    if (pd.pickOptions == null || pd.pickOptions.Length < 2)
                        issues.Add($"{path}: spotmistake stage 2 needs pickOptions >= 2.");
                    if (pd.pickOptions != null && (pd.pickCorrect < 0 || pd.pickCorrect >= pd.pickOptions.Length))
                        issues.Add($"{path}: spotmistake pickCorrect out of range.");
                    break;
                case "album":
                    if (pd.albumPhotoIds == null || pd.albumPhotoIds.Length < 2)
                        issues.Add($"{path}: puzzleData.albumPhotoIds needs >= 2.");
                    if (pd.albumSlotCaptions == null || pd.albumSlotCaptions.Length < 2)
                        issues.Add($"{path}: puzzleData.albumSlotCaptions needs >= 2.");
                    if (pd.albumSlotPhotoIds == null || pd.albumSlotPhotoIds.Length < 2)
                        issues.Add($"{path}: puzzleData.albumSlotPhotoIds needs >= 2.");
                    if (pd.albumSlotCaptions != null && pd.albumSlotPhotoIds != null &&
                        pd.albumSlotCaptions.Length != pd.albumSlotPhotoIds.Length)
                        issues.Add($"{path}: albumSlotCaptions/albumSlotPhotoIds length mismatch.");
                    if (pd.albumPhotoIds != null && pd.albumSlotPhotoIds != null)
                    {
                        // every slot's expected photo must exist in the tray pool
                        var pool = new HashSet<string>();
                        foreach (var p in pd.albumPhotoIds)
                            if (!string.IsNullOrWhiteSpace(p)) pool.Add(p.Trim());
                        foreach (var s in pd.albumSlotPhotoIds)
                        {
                            if (string.IsNullOrWhiteSpace(s))
                                issues.Add($"{path}: albumSlotPhotoIds contains empty id.");
                            else if (!pool.Contains(s.Trim()))
                                issues.Add($"{path}: albumSlotPhotoIds '{s}' missing from albumPhotoIds.");
                        }
                    }
                    break;
                case "gesture":
                    if (pd.gestureDirections == null || pd.gestureDirections.Length < 2)
                        issues.Add($"{path}: puzzleData.gestureDirections needs >= 2.");
                    if (pd.gestureDirections != null &&
                        (pd.gestureCorrect < 0 || pd.gestureCorrect >= pd.gestureDirections.Length))
                        issues.Add($"{path}: gesture gestureCorrect out of range.");
                    if (pd.gestureLabels != null && pd.gestureDirections != null &&
                        pd.gestureLabels.Length > 0 && pd.gestureLabels.Length != pd.gestureDirections.Length)
                        issues.Add($"{path}: gestureLabels length must match gestureDirections (or be empty).");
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
            var slug = LocationPalette.LocationSlug(location);

            if (string.IsNullOrEmpty(slug))
            {
                issues.Add($"{path}: no background mapping for location '{location}'.");
                return;
            }

            var assetPath = $"Assets/Resources/APBN/Backgrounds/bg_{slug}.png";
            if (!File.Exists(assetPath))
                issues.Add($"{path}: missing background {assetPath}.");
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

        private static string CharacterPortraitSlug(string speaker) => CharacterAssets.PortraitSlug(speaker);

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

        private static readonly HashSet<string> _validMusicTracks = new() { "T01", "T02", "T03", "T04", "T05", "T06", "T07", "T08", "T09", "T10" };
        private static bool IsValidMusicTrack(string track) => _validMusicTracks.Contains(track);
    }
}
