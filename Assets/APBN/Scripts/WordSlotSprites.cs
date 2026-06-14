using UnityEngine;
using UnityEngine.UI;

namespace APBN
{
    /// <summary>
    /// Loads and caches the four word-slot states from
    /// Resources/APBN/UI/wordslot_{blank,faded,revealed,sparkle}.png. Used
    /// as the visual base under an answer that progresses from empty →
    /// partial → fully-correct → brief celebration.
    ///
    /// State semantics in APBN:
    ///   Blank    — answer area empty, nothing typed/placed yet
    ///   Faded    — partial / in-progress (some letters typed, or some
    ///              tiles placed but answer still incomplete)
    ///   Revealed — answer is fully correct, locked in
    ///   Sparkle  — brief celebration overlay shown for ~1.2s right after
    ///              Revealed transitions in. Caller is expected to swap
    ///              Sparkle → Revealed on a coroutine timer.
    ///
    /// 9-slice border tuned for the vault PNG (decoration sparkles concentrated
    /// in upper corners, baseline strip ~24 px). Adjust if redrawn.
    /// </summary>
    public static class WordSlotSprites
    {
        // Sparkles cluster near upper corners; baseline strip is shorter.
        // Vector4 = (left, bottom, right, top).
        private static readonly Vector4 SlotBorder = new Vector4(40f, 24f, 40f, 56f);

        private static Sprite _blank;
        private static Sprite _faded;
        private static Sprite _revealed;
        private static Sprite _sparkle;
        private static bool _attemptedLoad;

        public static Sprite Blank     { get { EnsureLoaded(); return _blank; } }
        public static Sprite Faded     { get { EnsureLoaded(); return _faded; } }
        public static Sprite Revealed  { get { EnsureLoaded(); return _revealed; } }
        public static Sprite Sparkle   { get { EnsureLoaded(); return _sparkle; } }
        public static bool   Available { get { EnsureLoaded(); return _blank != null; } }

        private static void EnsureLoaded()
        {
            if (_attemptedLoad) return;
            _attemptedLoad = true;
            _blank    = LoadSliced("APBN/UI/wordslot_blank");
            _faded    = LoadSliced("APBN/UI/wordslot_faded");
            _revealed = LoadSliced("APBN/UI/wordslot_revealed");
            _sparkle  = LoadSliced("APBN/UI/wordslot_sparkle");
        }

        private static Sprite LoadSliced(string resourcePath)
        {
            var tex = Resources.Load<Texture2D>(resourcePath);
            if (tex == null) return Resources.Load<Sprite>(resourcePath);
            return Sprite.Create(
                tex,
                new Rect(0, 0, tex.width, tex.height),
                new Vector2(0.5f, 0.5f),
                100f,
                0,
                SpriteMeshType.FullRect,
                SlotBorder);
        }

        public enum State { Blank, Faded, Revealed, Sparkle }

        public static bool Apply(Image img, State state)
        {
            if (img == null) return false;
            EnsureLoaded();
            Sprite sp = state switch
            {
                State.Faded    => _faded,
                State.Revealed => _revealed,
                State.Sparkle  => _sparkle,
                _              => _blank,
            };
            if (sp == null) return false;
            img.sprite = sp;
            img.type = Image.Type.Sliced;
            img.color = Color.white;
            img.preserveAspect = false;
            return true;
        }

        /// <summary>
        /// Briefly play the sparkle frame, then revert to revealed. Use as
        /// a one-shot celebration after the answer is confirmed correct.
        /// </summary>
        public static System.Collections.IEnumerator PlaySparkle(Image img, float seconds = 1.2f)
        {
            if (!Available || img == null) yield break;
            Apply(img, State.Sparkle);
            yield return new WaitForSecondsRealtime(seconds);
            Apply(img, State.Revealed);
        }
    }
}
