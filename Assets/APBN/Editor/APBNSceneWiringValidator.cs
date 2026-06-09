using System.Collections.Generic;
using UnityEditor;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

namespace APBN.EditorTools
{
    public static class APBNSceneWiringValidator
    {
        [MenuItem("APBN/Validate Scene Wiring")]
        public static void ValidateSceneWiring()
        {
            var issues = new List<string>();
            var menu = Object.FindFirstObjectByType<MainMenuController>(FindObjectsInactive.Include);
            var runtime = Object.FindFirstObjectByType<ChapterRuntime>(FindObjectsInactive.Include);

            if (menu == null && runtime == null)
                issues.Add("No MainMenuController or ChapterRuntime found in open scene.");
            if (menu != null) CheckMainMenu(menu, issues);
            if (runtime != null) CheckRuntime(runtime, issues);

            if (issues.Count == 0)
                Debug.Log("APBN scene wiring OK.");
            else
                Debug.LogError("APBN scene wiring issues:\n" + string.Join("\n", issues));
        }

        private static void CheckMainMenu(MainMenuController menu, List<string> issues)
        {
            CheckRefs(menu, issues,
                "continueButton", "continueLabel", "progressSummaryLabel", "progressFillImage",
                "chapterGridPanel", "chapterGridContainer", "chapterButtonPrefab",
                "achievementPanel", "achievementText",
                "bukuKosakataPanel", "vocabText", "vocabSearchInput", "chapterJsonFiles",
                "settingsPanel", "progressText", "sfxToggle", "sfxToggleLabel", "volumeSlider", "volumeValueLabel", "textSpeedSlider", "textSpeedValueLabel", "resetButtonLabel",
                "bukuAyahTracker");
            Require<GameObject>("BukuKosakataPanel", issues);
            Require<GameObject>("ChapterGridPanel", issues);
            Require<GameObject>("AchievementPanel", issues);
            Require<GameObject>("SettingsPanel", issues);
        }

        private static void CheckRuntime(ChapterRuntime runtime, List<string> issues)
        {
            CheckRefs(runtime, issues, "speakerText", "bodyText", "feedbackText", "rewardText", "dialogRoot", "puzzleRoot", "completeRoot", "characterRoot", "puzzleArea", "itemTray", "chapterJsonFiles", "nextButton", "nextChapterLabel", "fadeOverlay", "bgImage", "locationLabel", "chapterProgressLabel", "loveMeterLabel", "figureOutButton", "figureOutLabel", "titleText", "titleCard", "tutorialOverlay");
            Require<GameObject>("DialogRoot", issues);
            Require<GameObject>("PuzzleRoot", issues);
            Require<GameObject>("CompleteRoot", issues);
            Require<Image>("BG", issues);
            Require<CanvasGroup>("FadeOverlay", issues);
            Require<SfxBus>("SfxBus", issues);
        }

        private static void CheckRefs(Object target, List<string> issues, params string[] propertyNames)
        {
            var so = new SerializedObject(target);
            foreach (var propertyName in propertyNames)
            {
                var prop = so.FindProperty(propertyName);
                if (prop == null)
                {
                    issues.Add($"{target.name}: missing serialized property '{propertyName}'.");
                    continue;
                }

                if (prop.isArray && prop.propertyType != SerializedPropertyType.String)
                {
                    if (prop.arraySize == 0) issues.Add($"{target.name}: '{propertyName}' array is empty.");
                    for (int i = 0; i < prop.arraySize; i++)
                    {
                        if (prop.GetArrayElementAtIndex(i).objectReferenceValue == null)
                            issues.Add($"{target.name}: '{propertyName}'[{i}] is null.");
                    }
                }
                else if (prop.propertyType == SerializedPropertyType.ObjectReference && prop.objectReferenceValue == null)
                {
                    issues.Add($"{target.name}: '{propertyName}' is null.");
                }
            }
        }

        private static GameObject FindSceneGameObject(string name)
        {
            foreach (var t in Object.FindObjectsByType<Transform>(FindObjectsInactive.Include, FindObjectsSortMode.None))
            {
                if (t.name == name) return t.gameObject;
            }
            return null;
        }

        private static void Require<T>(string name, List<string> issues) where T : Object
        {
            var go = FindSceneGameObject(name);
            if (go == null)
            {
                issues.Add($"Missing GameObject '{name}'.");
                return;
            }

            if (typeof(T) == typeof(GameObject)) return;
            if (go.GetComponent(typeof(T)) == null) issues.Add($"'{name}' missing component {typeof(T).Name}.");
        }
    }
}
