using UnityEngine;

namespace APBN
{
    public static class PuzzleHints
    {
        public static string ForChapter(ChapterJsonData chapter)
        {
            var data = chapter?.puzzleData;
            if (data == null) return "Baca ulang dialog sebelum menjawab.";

            return chapter.puzzleType switch
            {
                "fill" => Safe(data.fillHint, "Isi kata yang hilang dari kalimat cerita."),
                "pick" => PickHint(),
                "pairs" => "Pilih satu kata Bali di kiri, lalu pilih arti Indonesianya di kanan.",
                "dialog" => "Pilih respons yang paling sopan dan sesuai konteks percakapan.",
                "scramble" => Safe(data.scrambleHint, "Susun huruf sampai menjadi kata Bali yang benar."),
                _ => "Baca instruksi puzzle baik-baik, lalu cocokkan dengan cerita."
            };
        }

        public static void Add(ChapterRuntime rt, Transform parent, ChapterJsonData chapter, Vector2 pos, Vector2 size, int fontSize = 22)
        {
            var label = rt.Label(parent, "Hint: " + ForChapter(chapter), fontSize, pos, size);
            label.color = new Color(0.32f, 0.24f, 0.12f);
        }

        private static string PickHint()
        {
            return "Eliminasi pilihan yang tidak sesuai cerita, lalu pilih makna yang paling pas.";
        }

        private static string Safe(string value, string fallback) => string.IsNullOrWhiteSpace(value) ? fallback : value;
    }
}
