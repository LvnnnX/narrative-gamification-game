using UnityEditor;
using UnityEngine;

namespace APBN.EditorTools
{
    public static class APBNQuickQA
    {
        [MenuItem("APBN/Run QA Checks")]
        public static void RunQaChecks()
        {
            Debug.Log("APBN QA started.");
            APBNDataValidator.ValidateChapterData();
            APBNSceneWiringValidator.ValidateSceneWiring();
            Debug.Log("APBN QA finished. Check Console for errors above.");
        }
    }
}
