using System;
using System.Collections.Generic;
using UnityEngine;

namespace APBN
{
    [CreateAssetMenu(menuName = "APBN/Chapter Data")]
    public class ChapterData : ScriptableObject
    {
        public int chapterId;
        public string title;
        public List<DialogLine> introDialog = new();
        public List<string> vocab = new();
        public string puzzleId;
        public List<string> puzzleItems = new();
    }
}
