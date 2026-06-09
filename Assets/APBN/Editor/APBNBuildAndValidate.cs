using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace APBN.EditorTools
{
    public static class APBNBuildAndValidate
    {
        [MenuItem("APBN/Build & Validate All")]
        public static void BuildAndValidateAll()
        {
            Debug.Log("=== APBN Build & Validate started ===");

            // 1. Chapter data (doesn't depend on open scene)
            APBNDataValidator.ValidateChapterData();

            // 2. Build main menu scene, then validate wiring
            try
            {
                Debug.Log("-- Building Main Menu scene --");
                APBNMainMenuBuilder.BuildMainMenu();
                Debug.Log("-- Validating Main Menu wiring --");
                APBNSceneWiringValidator.ValidateSceneWiring();
            }
            catch (System.Exception e)
            {
                Debug.LogError($"Main Menu build/validate failed: {e.Message}");
            }

            // 3. Build chapter scene, then validate wiring
            try
            {
                Debug.Log("-- Building Chapter scene --");
                APBNRuntimeSceneBuilder.Build();
                Debug.Log("-- Validating Chapter wiring --");
                APBNSceneWiringValidator.ValidateSceneWiring();
            }
            catch (System.Exception e)
            {
                Debug.LogError($"Chapter build/validate failed: {e.Message}");
            }

            // 4. Re-save build settings scene list
            APBNBuildSetup.ApplyAndroidBuildSettings();

            Debug.Log("=== APBN Build & Validate complete. Check Console for errors above. ===");
        }
    }
}
