using System;

namespace APBN
{
    [Serializable]
    public class ChapterJsonData
    {
        public int chapterId;
        public string title;
        public string location;
        public string puzzleType;
        public string puzzleId;
        public string[] vocab;
        public string[] puzzleItems;
        public string ayahNote;
        public DialogLine[] introDialog;
        public DialogLine[] prolog;
        public DialogLine[] epilog;
        public PuzzleData puzzleData;
    }

    /// <summary>
    /// Union type for puzzle-specific data. Only the fields matching
    /// puzzleType are populated. The runtime dispatches on puzzleType.
    /// </summary>
    [Serializable]
    public class PuzzleData
    {
        // Fill-in-the-Blank  (puzzleType: "fill")
        public string fillText;      // sentence with ___ placeholder
        public string fillAnswer;    // correct answer
        public string fillHint;      // optional hint

        // Multiple Choice  (puzzleType: "pick")
        public string pickQuestion;
        public string[] pickOptions; // 3-4 choices
        public int pickCorrect;      // index of correct answer

        // Word Match  (puzzleType: "pairs")
        public string[] matchLeft;   // Bali words
        public string[] matchRight;  // Indonesian meanings
        // index-paired: left[i] matches right[i]

        // Dialogue Choice  (puzzleType: "dialog")
        public string dialogueLine;       // NPC says this
        public string[] dialogueOptions;  // 3 response choices
        public int dialogueCorrect;       // which is correct
        public string[] dialogueFeedback; // feedback per choice

        // Word Scramble  (puzzleType: "scramble")
        public string scrambleAnswer; // word to unscramble
        public string scrambleHint;   // meaning hint
    }
}
