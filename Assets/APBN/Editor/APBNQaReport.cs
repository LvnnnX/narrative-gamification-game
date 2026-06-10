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

        private static string BgSlug(string location) => location switch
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
            _ => Slug(location)
        };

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
