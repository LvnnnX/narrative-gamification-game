using System;

namespace APBN
{
    [Serializable]
    public class ChapterJsonData
    {
        public int chapterId;
        public string title;
        public string location;
        public string musicTrack;   // "T01"–"T10", resolved by MusicBus
        public string puzzleType;
        public string puzzleId;
        public string[] vocab;
        public string[] puzzleItems;
        public string ayahNote;
        public string[] ayahNoteLines;
        public bool puzzleGrantsLove;
        public DialogBranch dialogBranch;
        public DialogLine[] introDialog;
        public DialogLine[] prolog;
        public DialogLine[] epilog;
        public Interlude interlude;
        public PuzzleData puzzleData;
    }

    /// <summary>
    /// A branching dialog point where the player chooses one of three responses.
    /// Each path gets different correction text but all return to the main thread.
    /// Modeled after vault line 690: "bertanya ke Nenek, bantuan Ayu, coba sendiri."
    /// </summary>
    [Serializable]
    public class DialogBranch
    {
        public string branchQuestion;       // what the NPC/System asks
        public Choice[] choices;            // exactly 3 choices
    }

    [Serializable]
    public class Choice
    {
        public string label;     // button text (e.g. "Tanya Nenek")
        public string textIdn;   // correction/follow-up dialog shown after picking
    }

    /// <summary>
    /// Optional bonus interlude that plays AFTER the chapter is complete and
    /// BEFORE the complete panel — only shown when the player's Ayu affinity
    /// is at or above <see cref="minAffinity"/>. Wires the vault's bonus nodes
    /// (Agus-Ayu phases, Ayu hampir menyerah, Nenek-Ayu paon pagi, Nenek
    /// menahan sedih) into the runtime without needing extra scenes.
    /// </summary>
    [Serializable]
    public class Interlude
    {
        public string interludeId;     // stable id, e.g. "ch10_silent_terrace"
        public string title;           // optional title card label
        public int minAffinity;        // only show when Affinity.Ayu >= this
        public bool grantsLove;        // if true, Affinity.AddAyu(1) when finished
        public DialogLine[] lines;     // narrator/character dialog lines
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
        public string pickHint;      // optional context-specific hint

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

        // Multi-blank Fill  (puzzleType: "fillmulti")
        // Each blank is one row: prompt with ___, three options, one correct.
        public FillMultiBlank[] fillMultiBlanks;
        public string fillMultiHint;

        // Sentence Builder  (puzzleType: "sentence")
        // Player taps phrase tiles in order to build a sentence.
        public string[] sentenceTiles;        // tile pool (will be shuffled)
        public string[] sentenceAnswer;       // canonical correct order
        public string sentenceTranslation;    // shown after correct
        public string sentenceHint;           // shown in hint band

        // Optional Stage B for two-part sentence builders (e.g. Ch11 vault
        // patch: salam/maaf/terima kasih on stage 1, janji belajar/keluarga
        // on stage 2, with a breath-line in between).
        public string sentenceMidpointSpeaker;   // speaker for the breath line
        public string sentenceMidpointText;      // dialog shown after Stage A passes
        public string[] sentenceTilesB;
        public string[] sentenceAnswerB;
        public string sentenceTranslationB;
        public string sentenceHintB;

        // Categorize  (puzzleType: "categorize")
        // Player drags or taps each tile into one of N buckets.
        public string categorizePrompt;       // e.g. "Sortir 6 kata ke kategori yang tepat:"
        public string[] categorizeTiles;      // pool of words to sort
        public string[] categorizeBuckets;    // bucket display labels
        public int[] categorizeAnswer;        // answer[i] = bucket index for tiles[i]
        public string categorizeHint;

        // Spot the Mistake  (puzzleType: "spotmistake")
        // Player taps the wrong-placed item from N visible items, then a
        // listen-respond stage runs (apologize-correctly).
        public string spotPrompt;             // e.g. "Salah satu benda diletakkan keliru. Tap yang salah."
        public string[] spotItems;            // visible items
        public int spotMistakeIndex;          // which item is the wrong one
        public string spotHint;
        public int spotMaxAttempts;           // 0 = unlimited
        // After spot stage finishes, the same JSON's pick* fields drive the
        // follow-up listen-respond stage. Keeps puzzle data flat.

        // Optional inter-stage dialog beat (Ch9 vault: Konflik Ayu plays
        // BETWEEN spot-mistake and apology-pick). Each line shown as a
        // tap-to-advance overlay; speaker name appears in bold above text.
        public DialogLine[] interStageLines;

        // Photo Album / Collage  (puzzleType: "album")  — vault UI §14.
        // Ch8 "susun album keluarga": player drags each family photo card
        // from the tray into the album slot that matches its caption. Each
        // album slot carries the caption the player is arranging toward; the
        // photo card whose id matches albumSlotPhotoIds[i] is the correct drop.
        public string albumPrompt;            // e.g. "Susun album keluarga sesuai cerita Nenek."
        public string[] albumPhotoIds;        // tray photo ids (couple/wedding/baby/natah/mother)
        public string[] albumSlotCaptions;    // caption shown under/above each slot
        public string[] albumSlotPhotoIds;    // correct photo id for slot i (index-paired with captions)
        public string albumHint;              // shown in the hint band
        public string albumDoneText;          // feedback line when the album is complete

        // Gesture / Direction Match  (puzzleType: "gesture")  — vault UI §18.
        // Ch2 N2.4: Nenek menunjuk pelan ke satu arah; pemain memilih ikon
        // arah (§18.1) yang cocok dengan gesturnya. A gesture-cue overlay
        // (§18.2) gently points the indicated way. Teaches Balinese = word +
        // gesture, distinct from text-based fill/pick.
        public string gesturePrompt;          // instruction line
        public string[] gestureDirections;    // option dirs: left/right/up/down (or kiwa/tengen/ajeng)
        public int gestureCorrect;            // index of the correct direction
        public string[] gestureLabels;        // optional caption under each arrow icon
        public string gestureHint;            // hint band
        public string gestureCueDirection;    // optional cue overlay dir; defaults to the correct one
    }

    /// <summary>
    /// One blank in a multi-blank fill puzzle.
    /// </summary>
    [Serializable]
    public class FillMultiBlank
    {
        public string prompt;     // sentence with ___ marker
        public string[] options;  // exactly 3 options
        public int correct;       // index into options
        public string feedback;   // optional explanation when wrong
    }
}
