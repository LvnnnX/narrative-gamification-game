using TMPro;
using UnityEditor;
using UnityEditor.Events;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem.UI;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace APBN.EditorTools
{
    public static class APBNMainMenuBuilder
    {
        [MenuItem("APBN/Build Main Menu Scene")]
        public static void BuildMainMenu()
        {
            var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);

            var canvasGo = new GameObject("Canvas", typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
            var canvas = canvasGo.GetComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            var scaler = canvasGo.GetComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1080, 1920);
            scaler.matchWidthOrHeight = 0.5f;

            new GameObject("EventSystem", typeof(EventSystem), typeof(InputSystemUIInputModule));

            var bg = Panel("BG_Menu", canvasGo.transform, new Color(0.38f, 0.68f, 0.9f), Vector2.zero, new Vector2(1080, 1920));
            Label(bg.transform, "Adventure Paradise\nof Bali Nusantara", 62, new Vector2(0, 430), new Vector2(950, 260));
            Label(bg.transform, "Prototype Chapter 2 — Tiba di Desa", 34, new Vector2(0, 230), new Vector2(900, 90));
            Label(bg.transform, "Belajar bahasa Bali lewat cerita, tugas keluarga, dan puzzle denah rumah.", 30, new Vector2(0, 80), new Vector2(880, 160));
            var progress = Label(bg.transform, "Progress: belum ada chapter selesai", 30, new Vector2(0, -80), new Vector2(880, 80));

            var controllerGo = new GameObject("MainMenuController");
            var controller = controllerGo.AddComponent<MainMenuController>();
            var cso = new SerializedObject(controller);
            cso.FindProperty("progressText").objectReferenceValue = progress;
            cso.ApplyModifiedProperties();

            var startButton = Button("StartButton", canvasGo.transform, "Start Chapter 2", new Vector2(0, -280), new Vector2(520, 110));
            var resetButton = Button("ResetButton", canvasGo.transform, "Reset Progress", new Vector2(0, -420), new Vector2(520, 100));
            var quitButton = Button("QuitButton", canvasGo.transform, "Quit", new Vector2(0, -550), new Vector2(520, 100));
            UnityEventTools.AddPersistentListener(startButton.GetComponent<Button>().onClick, controller.StartGame);
            UnityEventTools.AddPersistentListener(resetButton.GetComponent<Button>().onClick, controller.ResetProgress);
            UnityEventTools.AddPersistentListener(quitButton.GetComponent<Button>().onClick, controller.QuitGame);

            System.IO.Directory.CreateDirectory("Assets/APBN/Scenes");
            EditorSceneManager.SaveScene(scene, "Assets/APBN/Scenes/MainMenu.unity");
            AssetDatabase.SaveAssets();
            Debug.Log("APBN MainMenu scene built: Assets/APBN/Scenes/MainMenu.unity");
        }

        static GameObject Panel(string name, Transform parent, Color color, Vector2 pos, Vector2 size)
        {
            var go = new GameObject(name, typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
            go.transform.SetParent(parent, false);
            var rt = (RectTransform)go.transform;
            rt.sizeDelta = size; rt.anchoredPosition = pos;
            go.GetComponent<Image>().color = color;
            return go;
        }

        static TMP_Text Label(Transform parent, string text, int size, Vector2 pos, Vector2 wh)
        {
            var go = new GameObject("Label", typeof(RectTransform), typeof(CanvasRenderer), typeof(TextMeshProUGUI));
            go.transform.SetParent(parent, false);
            var rt = (RectTransform)go.transform;
            rt.sizeDelta = wh; rt.anchoredPosition = pos;
            var tmp = go.GetComponent<TextMeshProUGUI>();
            tmp.text = text; tmp.fontSize = size; tmp.alignment = TextAlignmentOptions.Center; tmp.color = Color.black;
            return tmp;
        }

        static GameObject Button(string name, Transform parent, string text, Vector2 pos, Vector2 size)
        {
            var go = Panel(name, parent, new Color(1f, 0.78f, 0.28f), pos, size);
            go.AddComponent<Button>();
            Label(go.transform, text, 34, Vector2.zero, size);
            return go;
        }
    }
}
