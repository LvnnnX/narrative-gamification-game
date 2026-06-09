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
        public DialogLine[] introDialog;
        public DialogLine[] prolog;
        public DialogLine[] epilog;
    }
}
