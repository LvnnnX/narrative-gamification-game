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
                "pick" => Safe(data.pickHint, "Eliminasi pilihan yang tidak sesuai cerita, lalu pilih makna yang paling pas."),
                "pairs" => "Pilih satu kata Bali di kiri, lalu pilih arti Indonesianya di kanan.",
                "dialog" => "Pilih respons yang paling sopan dan sesuai konteks percakapan.",
                "scramble" => Safe(data.scrambleHint, "Susun huruf sampai menjadi kata Bali yang benar."),
                "fillmulti" => Safe(data.fillMultiHint, "Lengkapi tiap arahan Nenek satu per satu — kata benda dulu, baru arah."),
                "sentence" => Safe(data.sentenceHint, "Susun frasa menjadi kalimat sopan. Mulai dari sapaan, akhiri dengan janji."),
                "categorize" => Safe(data.categorizeHint, "Lihat tiap kata: dimakan, diminum, atau wadahnya? Tap kata, lalu tap kategori yang cocok."),
                "spotmistake" => Safe(data.spotHint, "Salah satu benda tidak pada tempatnya. Tap yang salah sebelum Ayu menegur."),
                "album" => Safe(data.albumHint, "Seret tiap foto ke bingkai yang cocok dengan urutan cerita Nenek."),
                "gesture" => Safe(data.gestureHint, "Lihat tangan Nenek dulu, baru cocokkan dengan ikon arah. Belajar dari gerak, baru kata."),
                _ => "Baca instruksi puzzle baik-baik, lalu cocokkan dengan cerita."
            };
        }

        public static void Add(ChapterRuntime rt, Transform parent, ChapterJsonData chapter, Vector2 pos, Vector2 size, int fontSize = 22)
        {
            var label = rt.Label(parent, "Hint: " + ForChapter(chapter), fontSize, pos, size);
            label.color = new Color(0.32f, 0.24f, 0.12f);
        }

        private static string Safe(string value, string fallback) => string.IsNullOrWhiteSpace(value) ? fallback : value;
    }
}
