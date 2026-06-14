using UnityEngine;
using UnityEngine.UI;

namespace APBN
{
    /// <summary>
    /// Loads the direction-arrow icon set (vault UI §18.1) from
    /// Resources/APBN/UI/arrow_{left,right,up,down}_{idle,selected}.png.
    ///
    /// Used by the gesture/direction-match puzzle (§18): each choice button
    /// shows an arrow icon instead of a text label, and swaps to the brighter
    /// "selected" variant when the player picks it.
    ///
    /// Pictorial sprites (no 9-slice) — loaded FullRect with a centre pivot.
    /// Every accessor degrades gracefully: when a PNG is absent the puzzle
    /// falls back to a Unicode arrow glyph rendered as text, so the mechanic
    /// works before the final art ships.
    /// </summary>
    public static class DirectionArrowSprites
    {
        // Canonical direction keys. Order matters: it's the layout order
        // left → right → up used by the Ch2 gesture puzzle (3 options).
        public const string Left = "left";
        public const string Right = "right";
        public const string Up = "up";
        public const string Down = "down";

        private static bool _attemptedLoad;
        private static readonly System.Collections.Generic.Dictionary<string, Sprite> _idle =
            new System.Collections.Generic.Dictionary<string, Sprite>();
        private static readonly System.Collections.Generic.Dictionary<string, Sprite> _selected =
            new System.Collections.Generic.Dictionary<string, Sprite>();

        public static bool Available { get { EnsureLoaded(); return _idle.Count > 0; } }

        private static void EnsureLoaded()
        {
            if (_attemptedLoad) return;
            _attemptedLoad = true;
            foreach (var dir in new[] { Left, Right, Up, Down })
            {
                var idle = Load($"APBN/UI/arrow_{dir}_idle");
                var sel = Load($"APBN/UI/arrow_{dir}_selected");
                if (idle != null) _idle[dir] = idle;
                if (sel != null) _selected[dir] = sel ?? idle;
            }
        }

        private static Sprite Load(string resourcePath)
        {
            var tex = Resources.Load<Texture2D>(resourcePath);
            if (tex == null) return Resources.Load<Sprite>(resourcePath);
            return Sprite.Create(
                tex,
                new Rect(0, 0, tex.width, tex.height),
                new Vector2(0.5f, 0.5f),
                100f,
                0,
                SpriteMeshType.FullRect);
        }

        public static Sprite Idle(string dir)
        {
            EnsureLoaded();
            return _idle.TryGetValue(Normalize(dir), out var s) ? s : null;
        }

        public static Sprite Selected(string dir)
        {
            EnsureLoaded();
            return _selected.TryGetValue(Normalize(dir), out var s) ? s : null;
        }

        /// <summary>Unicode fallback glyph when no sprite exists.</summary>
        public static string Glyph(string dir) => Normalize(dir) switch
        {
            Left => "\u2190",   // ←
            Right => "\u2192",  // →
            Up => "\u2191",     // ↑
            Down => "\u2193",   // ↓
            _ => "?"
        };

        /// <summary>
        /// Apply the idle/selected arrow sprite to an Image. Returns true when
        /// a sprite was applied; false means the caller should fall back to the
        /// text Glyph(dir).
        /// </summary>
        public static bool Apply(Image img, string dir, bool selected)
        {
            if (img == null) return false;
            var sp = selected ? Selected(dir) : Idle(dir);
            if (sp == null) return false;
            img.sprite = sp;
            img.type = Image.Type.Simple;
            img.preserveAspect = true;
            img.color = Color.white;
            return true;
        }

        private static string Normalize(string dir)
        {
            if (string.IsNullOrWhiteSpace(dir)) return "";
            switch (dir.Trim().ToLowerInvariant())
            {
                case "left": case "kiwa": case "kiri": return Left;
                case "right": case "tengen": case "kanan": return Right;
                case "up": case "ajeng": case "depan": case "forward": return Up;
                case "down": case "back": case "belakang": case "uri": return Down;
                default: return dir.Trim().ToLowerInvariant();
            }
        }
    }
}
