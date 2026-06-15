using System.Collections.Generic;
using System.IO;
using System.Text;
using UnityEditor;
using UnityEngine;

namespace APBN.EditorTools
{
    public static class APBNQaReport
    {
        [MenuItem("APBN/Write QA Report")]
        public static void WriteReport()
        {
            var sb = new StringBuilder();
            var issues = new List<string>();
            sb.AppendLine("APBN QA REPORT");
            sb.AppendLine("=============");
            sb.AppendLine("timestamp: " + System.DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"));
            CheckJson(sb, issues);
            CheckAudio(sb, issues);
            CheckResources(sb, issues);
            CheckGlyphs(sb, issues);
            CheckCoverage(sb, issues);
            CheckPlayerPrefsKeys(sb);
            WriteBuildChecklist(sb);
            sb.AppendLine();
            sb.AppendLine(issues.Count == 0 ? "RESULT: OK" : "RESULT: ISSUES");
            foreach (var issue in issues) sb.AppendLine("- " + issue);
            var path = "Assets/APBN/QA_REPORT.txt";
            File.WriteAllText(path, sb.ToString());
            AssetDatabase.ImportAsset(path);
            if (issues.Count == 0) Debug.Log("APBN QA report OK: " + path);
            else Debug.LogWarning("APBN QA report found issues: " + path);
        }

        private static void CheckJson(StringBuilder sb, List<string> issues)
        {
            sb.AppendLine();
            sb.AppendLine("JSON");
            var files = Directory.GetFiles("Assets/APBN/Data", "chapter_*.json");
            sb.AppendLine("chapter files: " + files.Length);
            foreach (var file in files)
            {
                var asset = AssetDatabase.LoadAssetAtPath<TextAsset>(file);
                if (asset == null) { issues.Add("Missing TextAsset: " + file); continue; }
                var data = JsonUtility.FromJson<ChapterJsonData>(asset.text);
                if (data == null) { issues.Add("Invalid JSON: " + file); continue; }
                if (string.IsNullOrWhiteSpace(data.title)) issues.Add("Missing title: " + file);
                if (string.IsNullOrWhiteSpace(data.puzzleType)) issues.Add("Missing puzzleType: " + file);
                sb.AppendLine(data.chapterId.ToString("00") + " - " + data.puzzleType + " - " + data.title);
            }
        }

        private static void CheckAudio(StringBuilder sb, List<string> issues)
        {
            sb.AppendLine();
            sb.AppendLine("AUDIO");
            string[] names = { "click.wav", "correct.wav", "wrong.wav", "complete.wav" };
            foreach (var name in names)
            {
                var path = "Assets/APBN/Audio/" + name;
                bool ok = File.Exists(path);
                sb.AppendLine(name + ": " + (ok ? "OK" : "MISSING"));
                if (!ok) issues.Add("Missing audio: " + path);
            }

            // Music OST validation
            sb.AppendLine();
            sb.AppendLine("MUSIC OST");
            string[] musicNames = {
                "T01_mainTheme", "T02_suratTerakhirAyah", "T03_desaPagi",
                "T04_paonHangat", "T05_natahSore", "T06_pasarDesa",
                "T07_kamarAyah", "T08_puzzleLoop", "T09_rekonsiliasi",
                "T10_epilog", "SFX01_success", "SFX02_wrong"
            };
            foreach (var name in musicNames)
            {
                var mpath = "Assets/APBN/Audio/Music/" + name + ".mp3";
                bool ok = File.Exists(mpath);
                sb.AppendLine(name + ".mp3: " + (ok ? "OK" : "MISSING"));
                if (!ok) issues.Add("Missing music: " + mpath);
            }

            // Verify chapter JSONs have valid musicTrack
            sb.AppendLine();
            sb.AppendLine("MUSIC TRACK MAP");
            var validTracks = new HashSet<string> { "T01","T02","T03","T04","T05","T06","T07","T08","T09","T10" };
            foreach (var file in Directory.GetFiles("Assets/APBN/Data", "chapter_*.json"))
            {
                var asset = AssetDatabase.LoadAssetAtPath<TextAsset>(file);
                if (asset == null) continue;
                var data = JsonUtility.FromJson<ChapterJsonData>(asset.text);
                if (data == null) continue;
                var track = data.musicTrack;
                bool ok = !string.IsNullOrEmpty(track) && validTracks.Contains(track);
                var fname = System.IO.Path.GetFileNameWithoutExtension(file);
                sb.AppendLine(fname + " (ch" + data.chapterId.ToString("00") + "): musicTrack \"" + track + "\" " + (ok ? "OK" : "INVALID/MISSING"));
                if (!ok) issues.Add("Chapter " + data.chapterId + " has invalid musicTrack: " + track);
            }
        }

        private static void CheckResources(StringBuilder sb, List<string> issues)
        {
            sb.AppendLine();
            sb.AppendLine("RESOURCES");
            var speakers = new HashSet<string>();
            foreach (var file in Directory.GetFiles("Assets/APBN/Data", "chapter_*.json"))
            {
                var asset = AssetDatabase.LoadAssetAtPath<TextAsset>(file);
                if (asset == null) continue;
                var data = JsonUtility.FromJson<ChapterJsonData>(asset.text);
                if (data == null) continue;

                var bg = "Assets/Resources/APBN/Backgrounds/bg_" + BgSlug(data.location) + ".png";
                bool bgOk = File.Exists(bg);
                sb.AppendLine("bg " + data.chapterId.ToString("00") + ": " + (bgOk ? "OK" : "MISSING") + " - " + bg);
                if (!bgOk) issues.Add("Missing background: " + bg);

                AddSpeakers(speakers, data.prolog);
                AddSpeakers(speakers, data.introDialog);
                AddSpeakers(speakers, data.epilog);
            }

            foreach (var speaker in speakers)
            {
                var path = "Assets/Resources/APBN/Characters/char_" + CharacterPortraitSlug(speaker) + ".png";
                bool ok = File.Exists(path);
                sb.AppendLine("portrait " + speaker + ": " + (ok ? "OK" : "MISSING"));
                if (!ok) issues.Add("Missing portrait: " + path);
            }
        }

        private static void AddSpeakers(HashSet<string> speakers, DialogLine[] lines)
        {
            if (lines == null) return;
            foreach (var line in lines)
                if (line != null && !string.IsNullOrWhiteSpace(line.speaker)) speakers.Add(line.speaker);
        }

        // Reuse the canonical runtime slug map; fall back to a generic slug for
        // unmapped locations so the QA report still surfaces something readable.
        // IMPORTANT: if LocationSlug returns null, fall back with _all_ commas
        // stripped (not replaced) so "natah, pagi" -> "natahpagi" matches no file,
        // correctly surfacing the unmapped location as MISSING rather than a
        // false-positive bg file check.
        private static string BgSlug(string location)
        {
            var canonical = LocationPalette.LocationSlug(location);
            if (!string.IsNullOrEmpty(canonical)) return canonical;
            if (string.IsNullOrWhiteSpace(location)) return "unknown";
            // Strip commas + spaces: "natah, pagi" -> "natahpagi" (no file match)
            return location.ToLowerInvariant()
                .Replace(",", "")
                .Replace(" ", "")
                .Replace("-", "_")
                .Replace("__", "_");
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
            return Slug(speaker);
        }

        private static string Slug(string value)
        {
            if (string.IsNullOrWhiteSpace(value)) return "unknown";
            var raw = value.Trim().ToLowerInvariant();
            var sb = new StringBuilder();
            foreach (var ch in raw)
            {
                if ((ch >= 'a' && ch <= 'z') || (ch >= '0' && ch <= '9')) sb.Append(ch);
                else if (ch == ' ' || ch == '-' || ch == '_') sb.Append('_');
            }
            return sb.ToString().Trim('_');
        }

        private static void CheckGlyphs(StringBuilder sb, List<string> issues)
        {
            sb.AppendLine();
            sb.AppendLine("GLYPHS");
            string[] unsafeGlyphs = { "\u2713", "\u21A9", "\u2605" };
            foreach (var file in Directory.GetFiles("Assets/APBN", "*.cs", SearchOption.AllDirectories))
            {
                var text = File.ReadAllText(file);
                foreach (var glyph in unsafeGlyphs)
                    if (text.Contains(glyph)) issues.Add("Unsafe glyph " + glyph + " in " + file);
            }
            sb.AppendLine("unsafe glyph scan: OK if no issue listed");
        }

        private static void CheckPlayerPrefsKeys(StringBuilder sb)
        {
            sb.AppendLine();
            sb.AppendLine("PLAYERPREFS KEYS");
            string[] fixedKeys =
            {
                "apbn_selected_chapter",
                "apbn_sfx_muted",
                "apbn_sfx_volume",
                "apbn_music_muted",
                "apbn_music_volume",
                "apbn_text_speed",
                "apbn_tutorial_seen",
                "apbn_affinity_ayu"
            };
            foreach (var key in fixedKeys) sb.AppendLine("- " + key);
            for (int i = 1; i <= 12; i++) sb.AppendLine("- apbn_chapter_" + i + "_complete");
            string[] achievements = { "first_step", "pair_keeper", "rahayu_story" };
            foreach (var id in achievements) sb.AppendLine("- apbn_achievement_" + id);
            string[] tips = { "fill", "pick", "pairs", "dialog", "scramble", "legacy" };
            foreach (var type in tips) sb.AppendLine("- apbn_tip_seen_" + type);
        }

        private static void WriteBuildChecklist(StringBuilder sb)
        {
            sb.AppendLine();
            sb.AppendLine("BUILD CHECKLIST");
            sb.AppendLine("- Run APBN > Build Main Menu Scene");
            sb.AppendLine("- Run APBN > Build Universal Chapter Scene");
            sb.AppendLine("- Run APBN > Validate Scene Wiring");
            sb.AppendLine("- Run APBN > Write QA Report");
            sb.AppendLine("- Playtest New Game, Continue, Chapters, Buku Kosakata, Settings");
            sb.AppendLine("- Playtest one chapter per mechanic: fill, pick, pairs, dialog, scramble");
            sb.AppendLine("- Accessibility: test text speed 50%, 100%, 200%");
            sb.AppendLine("- Accessibility: confirm Next skips typewriter text");
        }

        private static void CheckCoverage(StringBuilder sb, List<string> issues)
        {
            sb.AppendLine();
            sb.AppendLine("PUZZLE COVERAGE");
            var seen = new HashSet<string>();
            foreach (var file in Directory.GetFiles("Assets/APBN/Data", "chapter_*.json"))
            {
                var asset = AssetDatabase.LoadAssetAtPath<TextAsset>(file);
                if (asset == null) continue;
                var data = JsonUtility.FromJson<ChapterJsonData>(asset.text);
                if (data != null && !string.IsNullOrWhiteSpace(data.puzzleType)) seen.Add(data.puzzleType);
            }
            string[] required = { "fill", "pick", "dialog", "scramble" };
            foreach (var type in required)
            {
                bool ok = seen.Contains(type);
                sb.AppendLine(type + ": " + (ok ? "OK" : "MISSING"));
                if (!ok) issues.Add("Missing puzzle coverage: " + type);
            }

            sb.AppendLine("pairs: " + (seen.Contains("pairs") ? "OK" : "OPTIONAL - module available, not used by current story data"));
        }
    }
}
