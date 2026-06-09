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
            CheckJson(sb, issues);
            CheckAudio(sb, issues);
            CheckGlyphs(sb, issues);
            CheckCoverage(sb, issues);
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
            string[] required = { "fill", "pick", "pairs", "dialog", "scramble" };
            foreach (var type in required)
            {
                bool ok = seen.Contains(type);
                sb.AppendLine(type + ": " + (ok ? "OK" : "MISSING"));
                if (!ok) issues.Add("Missing puzzle coverage: " + type);
            }
        }
    }
}
