using UnityEditor;
using UnityEditor.Build;
using UnityEngine;

namespace APBN.EditorTools
{
    public static class APBNBuildSetup
    {
        [MenuItem("APBN/Apply Android Build Settings")]
        public static void ApplyAndroidBuildSettings()
        {
            EditorUserBuildSettings.SwitchActiveBuildTarget(NamedBuildTarget.Android, BuildTarget.Android);
            PlayerSettings.companyName = "Bali Nusantara";
            PlayerSettings.productName = "Adventure Paradise of Bali Nusantara";
            PlayerSettings.SetApplicationIdentifier(NamedBuildTarget.Android, "com.balinusantara.apbn");
            PlayerSettings.defaultInterfaceOrientation = UIOrientation.Portrait;
            PlayerSettings.allowedAutorotateToPortrait = true;
            PlayerSettings.allowedAutorotateToPortraitUpsideDown = false;
            PlayerSettings.allowedAutorotateToLandscapeLeft = false;
            PlayerSettings.allowedAutorotateToLandscapeRight = false;
            PlayerSettings.Android.minSdkVersion = AndroidSdkVersions.AndroidApiLevel25;
            EditorBuildSettings.scenes = new[]
            {
                new EditorBuildSettingsScene("Assets/APBN/Scenes/MainMenu.unity", true),
                new EditorBuildSettingsScene("Assets/APBN/Scenes/ChapterRuntime.unity", true)
            };
            AssetDatabase.SaveAssets();
            Debug.Log("APBN Android build settings applied.");
        }
    }
}
