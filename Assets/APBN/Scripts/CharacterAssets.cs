using UnityEngine;

namespace APBN
{
    /// <summary>
    /// Canonical character/portrait asset name resolution. Shared by the runtime
    /// (ChapterRuntime) and the editor data validator so speaker->slug mapping has
    /// one source of truth. Order matters: more specific names are matched first.
    /// </summary>
    public static class CharacterAssets
    {
        public static string PortraitSlug(string speaker)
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
            if (lower.Contains("warga")) return "agus"; // neutral fallback, no dedicated art yet
            return lower.Replace(" ", "_");
        }
    }
}
