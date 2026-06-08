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
        [MenuItem("APBN/Build Main Menu Scene")]
        public static void BuildMainMenu()
        {
            var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            var canvasGo = NewCanvas();
            new GameObject("EventSystem", typeof(EventSystem), typeof(InputSystemUIInputModule));
            Panel("BG_Menu", canvasGo.transform, new Color(0.38f, 0.68f, 0.9f), Vector2.zero, new Vector2(1080, 1920));
            Label(canvasGo.transform, "Adventure Paradise\nof Bali Nusantara", 60, new Vector2(0, 760), new Vector2(980, 240));
            Label(canvasGo.transform, "MVP Release — 12 Chapter", 34, new Vector2(0, 560), new Vector2(900, 80));
            var progress = Label(canvasGo.transform, "Progress", 30, new Vector2(0, 465), new Vector2(900, 70));
            var controllerGo = new GameObject("MainMenuController");
            var controller = controllerGo.AddComponent<MainMenuController>();
            var so = new SerializedObject(controller);
            so.FindProperty("progressText").objectReferenceValue = progress;
            var labels = so.FindProperty("chapterLabels");
            var butImgs = so.FindProperty("chapterButtons");
            labels.arraySize = 12;
            butImgs.arraySize = 12;
            for (int i = 1; i <= 12; i++)
            {
                int ch = i;
                var b = Button("Chapter_" + ch, canvasGo.transform, $"Ch {ch:00}", new Vector2(-330 + ((i-1)%3)*330, 190 - ((i-1)/3)*115), new Vector2(260, 78));
                UnityEventTools.AddIntPersistentListener(b.GetComponent<Button>().onClick, controller.SelectChapter, ch);
                var lbl = b.GetComponentInChildren<TMP_Text>();
                labels.GetArrayElementAtIndex(i-1).objectReferenceValue = lbl;
                butImgs.GetArrayElementAtIndex(i-1).objectReferenceValue = b.GetComponent<Image>();
            }
            so.ApplyModifiedProperties();
            var start = Button("StartButton", canvasGo.transform, "Mulai Chapter 1", new Vector2(0, 340), new Vector2(520, 90));
            UnityEventTools.AddPersistentListener(start.GetComponent<Button>().onClick, controller.StartGame);
            var reset = Button("ResetButton", canvasGo.transform, "Reset Progress", new Vector2(-190, -360), new Vector2(330, 90));
            var quit = Button("QuitButton", canvasGo.transform, "Quit", new Vector2(190, -360), new Vector2(330, 90));
            UnityEventTools.AddPersistentListener(reset.GetComponent<Button>().onClick, controller.ResetProgress);
            UnityEventTools.AddPersistentListener(quit.GetComponent<Button>().onClick, controller.QuitGame);
            System.IO.Directory.CreateDirectory("Assets/APBN/Scenes");
            EditorSceneManager.SaveScene(scene, "Assets/APBN/Scenes/MainMenu.unity");
            AssetDatabase.SaveAssets();
        }
        static GameObject NewCanvas(){var go=new GameObject("Canvas",typeof(Canvas),typeof(CanvasScaler),typeof(GraphicRaycaster));go.GetComponent<Canvas>().renderMode=RenderMode.ScreenSpaceOverlay;var s=go.GetComponent<CanvasScaler>();s.uiScaleMode=CanvasScaler.ScaleMode.ScaleWithScreenSize;s.referenceResolution=new Vector2(1080,1920);s.matchWidthOrHeight=.5f;return go;}
        static GameObject Panel(string n,Transform p,Color c,Vector2 pos,Vector2 size){var go=new GameObject(n,typeof(RectTransform),typeof(CanvasRenderer),typeof(Image));go.transform.SetParent(p,false);var rt=(RectTransform)go.transform;rt.sizeDelta=size;rt.anchoredPosition=pos;go.GetComponent<Image>().color=c;return go;}
        static TMP_Text Label(Transform p,string text,int size,Vector2 pos,Vector2 wh){var go=new GameObject("Label",typeof(RectTransform),typeof(CanvasRenderer),typeof(TextMeshProUGUI));go.transform.SetParent(p,false);var rt=(RectTransform)go.transform;rt.sizeDelta=wh;rt.anchoredPosition=pos;var tmp=go.GetComponent<TextMeshProUGUI>();tmp.text=text;tmp.fontSize=size;tmp.alignment=TextAlignmentOptions.Center;tmp.color=Color.black;return tmp;}
        static GameObject Button(string n,Transform p,string text,Vector2 pos,Vector2 size){var go=Panel(n,p,new Color(1f,.78f,.28f),pos,size);go.AddComponent<Button>();Label(go.transform,text,28,Vector2.zero,size);return go;}
    }
}
