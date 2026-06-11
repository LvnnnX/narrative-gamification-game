using System.Collections;
using UnityEngine;
using UnityEngine.UI;

namespace APBN
{
    /// <summary>
    /// Visual-novel speaker portrait. Three visual states:
    ///   Active    — slid forward, full alpha, subtle "talking bob"
    ///   Resting   — visible on-screen at rest position, dimmed, no motion
    ///   Offscreen — fully off-screen and transparent (used when sharing a side
    ///               with the current active speaker)
    /// All animations use unscaled time so they work even when Time.timeScale=0
    /// (pause overlay, fade transitions).
    /// </summary>
    public class CharacterView : MonoBehaviour
    {
        public enum Side { Left, Right }
        public enum State { Offscreen, Resting, Active }

        public string characterName;
        public Side side = Side.Left;

        [SerializeField] private Image[] images;
        [SerializeField] private float slideDuration = 0.32f;
        [SerializeField] private float fadeDuration = 0.18f;
        [SerializeField] private float bobAmplitude = 6f;
        [SerializeField] private float bobPeriod = 0.85f;

        public Vector2 restingPos;
        public Vector2 activePos;
        public Vector2 offscreenPos;

        private RectTransform rt;
        private Image portraitImage;
        private Coroutine motion;
        private Coroutine bob;
        private State currentState = State.Offscreen;

        private const float OffscreenAlpha = 0f;
        private const float RestingAlpha = 0.5f;
        private const float ActiveAlpha = 1f;
        private const float ActiveScale = 1f;

        private void Awake()
        {
            rt = (RectTransform)transform;
            if (images == null || images.Length == 0) images = GetComponentsInChildren<Image>(true);
            portraitImage = transform.Find("Portrait")?.GetComponent<Image>();
            if (portraitImage == null && images != null && images.Length > 0) portraitImage = images[0];
            // Only force offscreen-on-init if ConfigureStage has been called.
            // (Legacy debug scenes spawn CharacterView without configured anchors and
            // expect their parent's pre-set position/alpha to remain.)
            if (offscreenPos != Vector2.zero || activePos != Vector2.zero || restingPos != Vector2.zero)
            {
                rt.anchoredPosition = offscreenPos;
                ApplyAlpha(OffscreenAlpha);
            }
            transform.localScale = Vector3.one;
        }

        public void ConfigureStage(Side side, Vector2 resting, Vector2 active, Vector2 offscreen)
        {
            this.side = side;
            this.restingPos = resting;
            this.activePos = active;
            this.offscreenPos = offscreen;
            if (rt == null) rt = (RectTransform)transform;
            rt.anchoredPosition = offscreen;
            ApplyAlpha(OffscreenAlpha);
            currentState = State.Offscreen;
        }

        /// <summary>Legacy binary helper: true → Active, false → Resting.</summary>
        public void SetActiveSpeaker(bool active)
        {
            SetVisualState(active ? State.Active : State.Resting);
        }

        public void SetPortraitSprite(Sprite sprite)
        {
            if (sprite == null) return;
            if (portraitImage == null) portraitImage = transform.Find("Portrait")?.GetComponent<Image>();
            if (portraitImage == null) return;
            portraitImage.sprite = sprite;
            portraitImage.SetNativeSize();
            portraitImage.preserveAspect = true;
            var displaySize = CharacterView.DisplaySize(characterName, sprite);
            var portraitRt = portraitImage.transform as RectTransform;
            if (portraitRt != null) portraitRt.sizeDelta = displaySize;
            if (rt == null) rt = (RectTransform)transform;
            if (rt != null) rt.sizeDelta = displaySize;
        }

        public void SetVisualState(State target)
        {
            if (target == currentState && Application.isPlaying) return;
            currentState = target;
            if (!gameObject.activeInHierarchy)
            {
                ApplyStateInstant(target);
                return;
            }
            if (motion != null) StopCoroutine(motion);
            motion = StartCoroutine(MotionRoutine(target));
            if (target == State.Active)
            {
                if (bob == null) bob = StartCoroutine(BobRoutine());
            }
            else
            {
                if (bob != null) { StopCoroutine(bob); bob = null; }
            }
        }

        private void ApplyStateInstant(State target)
        {
            if (rt == null) rt = (RectTransform)transform;
            switch (target)
            {
                case State.Active:
                    rt.anchoredPosition = activePos;
                    ApplyAlpha(ActiveAlpha);
                    transform.localScale = Vector3.one * ActiveScale;
                    break;
                case State.Resting:
                    rt.anchoredPosition = restingPos;
                    ApplyAlpha(RestingAlpha);
                    transform.localScale = Vector3.one;
                    break;
                default:
                    rt.anchoredPosition = offscreenPos;
                    ApplyAlpha(OffscreenAlpha);
                    transform.localScale = Vector3.one;
                    break;
            }
        }

        private IEnumerator MotionRoutine(State target)
        {
            if (rt == null) rt = (RectTransform)transform;
            Vector2 startPos = rt.anchoredPosition;
            float startAlpha = CurrentAlpha();
            float startScale = transform.localScale.x;

            Vector2 endPos;
            float endAlpha, endScale;
            switch (target)
            {
                case State.Active:
                    endPos = activePos; endAlpha = ActiveAlpha; endScale = ActiveScale; break;
                case State.Resting:
                    endPos = restingPos; endAlpha = RestingAlpha; endScale = 1f; break;
                default:
                    endPos = offscreenPos; endAlpha = OffscreenAlpha; endScale = 1f; break;
            }

            float duration = (target == State.Active || target == State.Offscreen) ? slideDuration : fadeDuration;

            float t = 0f;
            while (t < duration)
            {
                t += Time.unscaledDeltaTime;
                float k = Mathf.Clamp01(t / duration);
                float eased = EaseOutCubic(k);
                rt.anchoredPosition = Vector2.Lerp(startPos, endPos, eased);
                ApplyAlpha(Mathf.Lerp(startAlpha, endAlpha, eased));
                transform.localScale = Vector3.one * Mathf.Lerp(startScale, endScale, eased);
                yield return null;
            }
            rt.anchoredPosition = endPos;
            ApplyAlpha(endAlpha);
            transform.localScale = Vector3.one * endScale;
            motion = null;
        }

        private IEnumerator BobRoutine()
        {
            float phase = 0f;
            float two_pi_over_period = (Mathf.PI * 2f) / bobPeriod;
            while (currentState == State.Active)
            {
                phase += Time.unscaledDeltaTime;
                if (rt == null) yield break;
                if (motion == null)
                {
                    float yOffset = Mathf.Sin(phase * two_pi_over_period) * bobAmplitude;
                    rt.anchoredPosition = new Vector2(activePos.x, activePos.y + yOffset);
                }
                yield return null;
            }
            bob = null;
        }

        private void ApplyAlpha(float alpha)
        {
            if (images == null) return;
            foreach (var image in images)
            {
                if (image == null) continue;
                var c = image.color;
                c.a = alpha;
                image.color = c;
            }
        }

        private float CurrentAlpha()
        {
            if (images == null || images.Length == 0) return 1f;
            foreach (var image in images)
            {
                if (image != null) return image.color.a;
            }
            return 1f;
        }

        private static float EaseOutCubic(float t) => 1f - Mathf.Pow(1f - t, 3f);

        /// <summary>
        /// Single source of truth for per-character display size.
        /// Called by both CharacterView.SetPortraitSprite and ChapterRuntime.AddCharacter.
        /// Target: 540px wide (half of 1080px canvas X), 640px tall (one third of 1920px canvas Y).
        /// scaleX and scaleY are calculated per pose to fill the target exactly.
        /// </summary>
        public static Vector2 DisplaySize(string name, Sprite sprite)
        {
            var native = sprite.rect.size;
            var lower = (name ?? "").ToLowerInvariant();
            float scaleX, scaleY;

            if (lower.Contains("agus") && !lower.Contains("ayah") && !lower.Contains("ibu"))
            {
                var poseName = sprite.name.ToLowerInvariant();
                if      (poseName.Contains("bacabuku"))  { scaleX = 2.559f; scaleY = 1.649f; }
                else if (poseName.Contains("belakang"))  { scaleX = 3.103f; scaleY = 1.693f; }
                else if (poseName.Contains("berjalan"))  { scaleX = 2.647f; scaleY = 1.689f; }
                else if (poseName.Contains("bingung"))   { scaleX = 2.559f; scaleY = 1.698f; }
                else if (poseName.Contains("sedih"))     { scaleX = 2.784f; scaleY = 1.702f; }
                else if (poseName.Contains("semangat"))  { scaleX = 2.827f; scaleY = 1.702f; }
                else                                     { scaleX = 3.068f; scaleY = 1.680f; } // berdiri
            }
            else if (lower.Contains("ayu"))
            {
                var poseName = sprite.name.ToLowerInvariant();
                if      (poseName.Contains("belakang"))  { scaleX = 3.017f; scaleY = 1.671f; }
                else if (poseName.Contains("berjalan"))  { scaleX = 2.634f; scaleY = 1.707f; }
                else if (poseName.Contains("bingung"))   { scaleX = 3.195f; scaleY = 1.654f; }
                else if (poseName.Contains("dapat_ide") || poseName.Contains("dapat ide")) { scaleX = 2.259f; scaleY = 1.584f; }
                else if (poseName.Contains("sabar"))     { scaleX = 3.253f; scaleY = 1.604f; }
                else if (poseName.Contains("senyum"))    { scaleX = 3.176f; scaleY = 1.604f; }
                else                                     { scaleX = 3.121f; scaleY = 1.654f; } // berdiri
            }
            else if (lower.Contains("nenek") || lower.Contains("dadong"))
            {
                var poseName = sprite.name.ToLowerInvariant();
                if      (poseName.Contains("bawacanang")) { scaleX = 2.298f; scaleY = 1.637f; }
                else if (poseName.Contains("belakang"))   { scaleX = 3.068f; scaleY = 1.693f; }
                else if (poseName.Contains("berjalan"))   { scaleX = 2.609f; scaleY = 1.702f; }
                else if (poseName.Contains("taruhkopi"))  { scaleX = 2.143f; scaleY = 1.778f; }
                else if (poseName.Contains("terharu"))    { scaleX = 3.354f; scaleY = 1.680f; }
                else                                      { scaleX = 3.068f; scaleY = 1.649f; } // senang
            }
            else
            {
                return native * 1.5f;
            }

            return new Vector2(native.x * scaleX, native.y * scaleY);
        }
    }
}
