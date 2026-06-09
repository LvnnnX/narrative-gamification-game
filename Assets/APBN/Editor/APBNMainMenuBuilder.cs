using System.IO;
using TMPro;
using UnityEditor;
using UnityEditor.Events;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem.UI;
using UnityEngine.UI;

namespace APBN.EditorTools
{
    public static class APBNMainMenuBuilder
    {
        // Bali warm palette
        static readonly Color BgTop = new(0.38f, 0.68f, 0.9f);
        static readonly Color ButtonGold = new(1f, 0.78f, 0.28f);
        static readonly Color PanelBg = new(0.12f, 0.08f, 0.04f, 0.96f);
        static readonly Color PanelCard = new(0.96f, 0.92f, 0.82f);

        [MenuItem("APBN/Build Main Menu Scene")]
        public static void BuildMainMenu()
        {
            var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            var canvasGo = NewCanvas();
            new GameObject("EventSystem", typeof(EventSystem), typeof(InputSystemUIInputModule));

            Panel("BG_Menu", canvasGo.transform, BgTop, Vector2.zero, new Vector2(1080, 1920));
            Label(canvasGo.transform, "Adventure Paradise\nof Bali Nusantara", 60, new Vector2(0, 720), new Vector2(980, 240));
            Label(canvasGo.transform, "Belajar Bahasa & Budaya Bali", 32, new Vector2(0, 540), new Vector2(900, 70));

            var controllerGo = new GameObject("MainMenuController");
            var controller = controllerGo.AddComponent<MainMenuController>();
            var so = new SerializedObject(controller);

            // ---- Main buttons (vertical stack) ----
            float y = 300f;
            const float gap = 150f;
            var btnSize = new Vector2(560, 110);

            var newGame = Button("NewGameButton", canvasGo.transform, "New Game", new Vector2(0, y), btnSize);
            UnityEventTools.AddPersistentListener(newGame.GetComponent<Button>().onClick, controller.NewGame);
            y -= gap;

            var cont = Button("ContinueButton", canvasGo.transform, "Continue", new Vector2(0, y), btnSize);
            UnityEventTools.AddPersistentListener(cont.GetComponent<Button>().onClick, controller.ContinueGame);
            so.FindProperty("continueButton").objectReferenceValue = cont.GetComponent<Button>();
            so.FindProperty("continueLabel").objectReferenceValue = cont.GetComponentInChildren<TMP_Text>();
            y -= gap;

            var buku = Button("BukuKosakataButton", canvasGo.transform, "Buku Kosakata", new Vector2(0, y), btnSize);
            UnityEventTools.AddPersistentListener(buku.GetComponent<Button>().onClick, controller.OpenBukuKosakata);
            y -= gap;

            var settings = Button("SettingsButton", canvasGo.transform, "Settings", new Vector2(0, y), btnSize);
            UnityEventTools.AddPersistentListener(settings.GetComponent<Button>().onClick, controller.OpenSettings);
            y -= gap;

            var exit = Button("ExitButton", canvasGo.transform, "Exit", new Vector2(0, y), btnSize);
            UnityEventTools.AddPersistentListener(exit.GetComponent<Button>().onClick, controller.QuitGame);

            // ---- Buku Kosakata overlay ----
            var bukuPanel = BuildScrollPanel(canvasGo.transform, "BukuKosakataPanel", "Buku Kosakata",
                out var vocabText, controller, "CloseBukuKosakata");
            so.FindProperty("bukuKosakataPanel").objectReferenceValue = bukuPanel;
            so.FindProperty("vocabText").objectReferenceValue = vocabText;
            WireChapterJson(so.FindProperty("chapterJsonFiles"));

            // ---- Settings overlay ----
            var settingsPanel = Panel("SettingsPanel", canvasGo.transform, PanelBg, Vector2.zero, new Vector2(1080, 1920));
            Label(settingsPanel.transform, "Settings", 52, new Vector2(0, 720), new Vector2(900, 90)).color = PanelCard;
            var progress = Label(settingsPanel.transform, "Progress", 34, new Vector2(0, 540), new Vector2(900, 80));
            progress.color = PanelCard;
            var resetBtn = Button("ResetButton", settingsPanel.transform, "Reset Progress", new Vector2(0, 360), new Vector2(420, 100));
            UnityEventTools.AddPersistentListener(resetBtn.GetComponent<Button>().onClick, controller.ResetProgress);
            var closeSettings = Button("CloseSettingsButton", settingsPanel.transform, "Tutup", new Vector2(0, -700), new Vector2(360, 100));
            UnityEventTools.AddPersistentListener(closeSettings.GetComponent<Button>().onClick, controller.CloseSettings);
            so.FindProperty("settingsPanel").objectReferenceValue = settingsPanel;
            so.FindProperty("progressText").objectReferenceValue = progress;

            so.ApplyModifiedProperties();

            Directory.CreateDirectory("Assets/APBN/Scenes");
            EditorSceneManager.SaveScene(scene, "Assets/APBN/Scenes/MainMenu.unity");
            AssetDatabase.SaveAssets();
            Debug.Log("APBN: MainMenu scene rebuilt (New Game / Continue / Buku Kosakata / Settings / Exit).");
        }

        static GameObject BuildScrollPanel(Transform parent, string name, string title,
            out TMP_Text contentText, MainMenuController controller, string closeMethod)
        {
            var panel = Panel(name, parent, PanelBg, Vector2.zero, new Vector2(1080, 1920));
            Label(panel.transform, title, 52, new Vector2(0, 800), new Vector2(900, 90)).color = PanelCard;
            // simple long text block (no scroll rect to keep it dependency-free; sized generously)
            contentText = Label(panel.transform, "", 30, new Vector2(0, 40), new Vector2(900, 1300));
            contentText.alignment = TextAlignmentOptions.TopLeft;
            contentText.color = PanelCard;
            var close = Button("CloseButton", panel.transform, "Tutup", new Vector2(0, -780), new Vector2(360, 100));
            // closeMethod is wired by caller via reflection-free explicit switch
            if (closeMethod == "CloseBukuKosakata")
                UnityEventTools.AddPersistentListener(close.GetComponent<Button>().onClick, controller.CloseBukuKosakata);
            return panel;
        }

        static void WireChapterJson(SerializedProperty prop)
        {
            var guids = AssetDatabase.FindAssets("t:TextAsset", new[] { "Assets/APBN/Data" });
            var paths = new System.Collections.Generic.List<string>();
            foreach (var g in guids)
            {
                var p = AssetDatabase.GUIDToAssetPath(g);
                var file = Path.GetFileName(p);
                // only the canonical chapter_NN.json files, in order
                if (System.Text.RegularExpressions.Regex.IsMatch(file, @"^chapter_\d{2}\.json$"))
                    paths.Add(p);
            }
            paths.Sort();
            prop.arraySize = paths.Count;
            for (int i = 0; i < paths.Count; i++)
                prop.GetArrayElementAtIndex(i).objectReferenceValue =
                    AssetDatabase.LoadAssetAtPath<TextAsset>(paths[i]);
        }

        static GameObject NewCanvas(){var go=new GameObject("Canvas",typeof(Canvas),typeof(CanvasScaler),typeof(GraphicRaycaster));go.GetComponent<Canvas>().renderMode=RenderMode.ScreenSpaceOverlay;var s=go.GetComponent<CanvasScaler>();s.uiScaleMode=CanvasScaler.ScaleMode.ScaleWithScreenSize;s.referenceResolution=new Vector2(1080,1920);s.matchWidthOrHeight=.5f;return go;}
        static GameObject Panel(string n,Transform p,Color c,Vector2 pos,Vector2 size){var go=new GameObject(n,typeof(RectTransform),typeof(CanvasRenderer),typeof(Image));go.transform.SetParent(p,false);var rt=(RectTransform)go.transform;rt.sizeDelta=size;rt.anchoredPosition=pos;go.GetComponent<Image>().color=c;return go;}
        static TMP_Text Label(Transform p,string text,int size,Vector2 pos,Vector2 wh){var go=new GameObject("Label",typeof(RectTransform),typeof(CanvasRenderer),typeof(TextMeshProUGUI));go.transform.SetParent(p,false);var rt=(RectTransform)go.transform;rt.sizeDelta=wh;rt.anchoredPosition=pos;var tmp=go.GetComponent<TextMeshProUGUI>();tmp.text=text;tmp.fontSize=size;tmp.alignment=TextAlignmentOptions.Center;tmp.color=Color.black;return tmp;}
        static GameObject Button(string n,Transform p,string text,Vector2 pos,Vector2 size){var go=Panel(n,p,ButtonGold,pos,size);go.AddComponent<Button>();Label(go.transform,text,30,Vector2.zero,size);return go;}
    }
}
