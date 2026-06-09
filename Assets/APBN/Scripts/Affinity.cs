using UnityEngine;

namespace APBN
{
    public static class Affinity
    {
        private const string AyuKey = "apbn_affinity_ayu";

        public static int Ayu => PlayerPrefs.GetInt(AyuKey, 0);

        public static void AddAyu(int delta)
        {
            int next = Mathf.Clamp(Ayu + delta, 0, 4);
            PlayerPrefs.SetInt(AyuKey, next);
            PlayerPrefs.Save();
        }

        public static void Reset()
        {
            PlayerPrefs.DeleteKey(AyuKey);
            PlayerPrefs.Save();
        }

        /// <summary>
        /// Returns the current relationship phase label, matching the vault story arc:
        /// 0: Penerjemah (Ch1-3)   — Ayu helps because Nenek asked, keeps distance
        /// 1: Teman Belajar (Ch4-6) — Ayu sees Agus is serious, starts to trust
        /// 2: Saling Nyaman  (Ch7-9) — banter appears, Agus stops being defensive
        /// 3: Kepercayaan    (Ch10-12) — Ayu trusts his respect for family & tradition
        /// 4: Saling Jaga    (complete) — mutual care, restu earned
        /// </summary>
        public static string AyuPhase()
        {
            int v = Ayu;
            if (v >= 4) return "Fase 4: Saling Jaga — Restu telah diberikan.";
            if (v >= 3) return "Fase 3: Kepercayaan — Ia menghormati Nenek dan adat.";
            if (v >= 2) return "Fase 2: Saling Nyaman — Candaan muncul, jarak menipis.";
            if (v >= 1) return "Fase 1: Teman Belajar — Ayu mulai percaya pada usahanya.";
            return "Fase 0: Penerjemah — Ayu menjaga jarak, membantu karena Nenek.";
        }
    }
}
