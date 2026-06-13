using UnityEngine;
using UnityEngine.UI;

namespace APBN
{
    public static class BaliPalette
    {
        // Warm earthy Bali tones — pixel-art friendly
        public static readonly Color AmberGold = new(0.94f, 0.73f, 0.06f);     // #F0B90B
        public static readonly Color Terracotta = new(0.85f, 0.42f, 0.22f);    // #D96B38
        public static readonly Color DeepGreen = new(0.18f, 0.55f, 0.35f);     // #2E8C59
        public static readonly Color DarkBrown = new(0.22f, 0.15f, 0.08f);    // #382614
        public static readonly Color WarmCream = new(0.96f, 0.92f, 0.82f);     // #F5EBD1
        public static readonly Color BrickRed = new(0.65f, 0.22f, 0.12f);     // #A6381F
        public static readonly Color OceanBlue = new(0.15f, 0.45f, 0.65f);     // #2673A6
        public static readonly Color RiceGreen = new(0.62f, 0.78f, 0.38f);     // #9EC761
        public static readonly Color Stone = new(0.55f, 0.52f, 0.45f);         // #8C8573

        private static readonly Color[] ItemColors = { AmberGold, Terracotta, DeepGreen, OceanBlue, BrickRed, Stone };
        public static Color ItemColor(int i) => ItemColors[Mathf.Abs(i) % ItemColors.Length];

        public static Color SlotColor => new(0.45f, 0.62f, 0.48f, 0.65f);

        public static Color DialogBg => new(0.12f, 0.08f, 0.04f, 0.94f);
        public static Color PuzzleArea => new(0.25f, 0.18f, 0.12f, 0.92f);
        public static Color ItemTray => new(0.38f, 0.28f, 0.18f, 0.95f);
        public static Color ButtonColor => new(0.88f, 0.72f, 0.22f);
        public static Color CompleteGreen => new(0.22f, 0.52f, 0.32f, 0.96f);

        // Puzzle feedback + card tones (shared across all puzzle modules so the
        // correct/wrong flash and card backgrounds stay consistent everywhere).
        public static Color FeedbackCorrect => new(0.32f, 0.72f, 0.42f);
        public static Color FeedbackWrong => new(0.85f, 0.42f, 0.32f);
        public static Color MechanicTip => new(0.88f, 0.54f, 0.18f);
        public static Color PuzzleCardBg => new(0.94f, 0.88f, 0.68f);
    }
}
