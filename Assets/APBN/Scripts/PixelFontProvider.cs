// ----------------------------------------------------------------------------
// PixelFontProvider.cs
// Auto-loads PressStart2P.ttf and SFPro.otf from Resources/APBN/Fonts/ at
// app start, builds TMP_FontAssets on the fly, and applies them to every
// TMP_Text in each loaded scene.
//
// Default = PressStart2P (pixel SNES font).
// Any TMP_Text whose GameObject (or any ancestor) carries an UseSFProFont
// marker component gets SF Pro instead — for places where readability
// matters more than the SNES feel (e.g. inline action buttons).
// ----------------------------------------------------------------------------

using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace APBN
{
    public static class PixelFontProvider
    {
        private static TMP_FontAsset _pixelFont;
        private static TMP_FontAsset _sfProFont;
        private static bool _initialized;

        public static TMP_FontAsset Font => _pixelFont;
        public static TMP_FontAsset SFProFont => _sfProFont;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
        private static void Init()
        {
            if (_initialized) return;
            _initialized = true;

            // ---- Pixel font (default) ----
            var pixelTtf = Resources.Load<Font>("APBN/Fonts/PressStart2P");
            if (pixelTtf != null)
            {
                _pixelFont = TMP_FontAsset.CreateFontAsset(pixelTtf, 90, 9,
                    UnityEngine.TextCore.LowLevel.GlyphRenderMode.SDFAA, 1024, 1024);
                _pixelFont.name = "PressStart2P SDF (runtime)";
            }
            else
            {
                Debug.LogWarning("[APBN] PressStart2P.ttf not found at " +
                    "Assets/Resources/APBN/Fonts/PressStart2P.ttf");
            }

            // ---- SF Pro (opt-in via UseSFProFont marker) ----
            var sfTtf = Resources.Load<Font>("APBN/Fonts/SFPro");
            if (sfTtf != null)
            {
                _sfProFont = TMP_FontAsset.CreateFontAsset(sfTtf, 90, 9,
                    UnityEngine.TextCore.LowLevel.GlyphRenderMode.SDFAA, 1024, 1024);
                _sfProFont.name = "SFPro SDF (runtime)";
            }
            else
            {
                Debug.LogWarning("[APBN] SFPro.otf not found at " +
                    "Assets/Resources/APBN/Fonts/SFPro.otf — opt-in font missing.");
            }

            SceneManager.sceneLoaded += OnSceneLoaded;
            ApplyToActiveScene();
        }

        private static void OnSceneLoaded(Scene s, LoadSceneMode mode)
        {
            ApplyToActiveScene();
        }

        // ---- Pixel-font typography (per user spec) ----
        private const float PixelFontSize          = 30f;
        private const float PixelCharacterSpacing  = -10f;
        private const float PixelWordSpacing       = -40f;
        private const float PixelLineSpacing       =  60f;
        private const float PixelParagraphSpacing  =   0f;

        // ---- SF Pro typography (clean defaults) ----
        private const float SFFontSize             = 28f;
        private const float SFCharacterSpacing     =   0f;
        private const float SFWordSpacing          =   0f;
        private const float SFLineSpacing          =   0f;
        private const float SFParagraphSpacing     =   0f;

        public static void ApplyToActiveScene()
        {
            if (_pixelFont == null && _sfProFont == null) return;

#if UNITY_2023_1_OR_NEWER || UNITY_6000_0_OR_NEWER
            var all = Object.FindObjectsByType<TMP_Text>(FindObjectsInactive.Include, FindObjectsSortMode.None);
#else
            var all = Object.FindObjectsOfType<TMP_Text>(true);
#endif
            int pixelCount = 0, sfCount = 0;
            foreach (var t in all)
            {
                if (t == null) continue;

                // Resolve which font this TMP_Text should use by walking up
                // the parent chain looking for an UseSFProFont marker.
                bool wantsSF = t.GetComponentInParent<UseSFProFont>(true) != null;

                if (wantsSF && _sfProFont != null)
                {
                    t.font              = _sfProFont;
                    t.fontSize          = SFFontSize;
                    t.characterSpacing  = SFCharacterSpacing;
                    t.wordSpacing       = SFWordSpacing;
                    t.lineSpacing       = SFLineSpacing;
                    t.paragraphSpacing  = SFParagraphSpacing;
                    t.enableAutoSizing  = false;
                    sfCount++;
                }
                else if (_pixelFont != null)
                {
                    t.font              = _pixelFont;
                    t.fontSize          = PixelFontSize;
                    t.characterSpacing  = PixelCharacterSpacing;
                    t.wordSpacing       = PixelWordSpacing;
                    t.lineSpacing       = PixelLineSpacing;
                    t.paragraphSpacing  = PixelParagraphSpacing;
                    t.enableAutoSizing  = false;
                    pixelCount++;
                }
            }
            Debug.Log("[APBN] PixelFontProvider applied: " + pixelCount +
                " pixel, " + sfCount + " SFPro.");
        }
    }
}
