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

        public static string AyuPhase()
        {
            int v = Ayu;
            if (v >= 4) return "Ayu percaya penuh padamu.";
            if (v >= 3) return "Ayu semakin dekat.";
            if (v >= 2) return "Ayu mulai memahami Agus.";
            if (v >= 1) return "Ayu mulai percaya.";
            return "Ayu masih menjaga jarak.";
        }
    }
}
