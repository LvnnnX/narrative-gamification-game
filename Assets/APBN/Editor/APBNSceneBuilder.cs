using System.Collections.Generic;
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
    public static class APBNSceneBuilder
    {
        [MenuItem("APBN/Build Chapter 02 Prototype Scene")]
        public static void BuildScene()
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

            var bg = Panel("BG_FrontHouse", canvasGo.transform, new Color(0.55f, 0.82f, 0.62f), new Vector2(0, 0), new Vector2(1080, 1920));
            Label(bg.transform, "Placeholder BG: Rumah Nenek Bali", 44, new Vector2(0, 720), new Vector2(900, 120));
            Panel("HouseWall", bg.transform, new Color(0.86f, 0.62f, 0.38f), new Vector2(0, 260), new Vector2(840, 500));
            Panel("HouseRoof", bg.transform, new Color(0.55f, 0.25f, 0.15f), new Vector2(0, 560), new Vector2(940, 130));
            Panel("Door", bg.transform, new Color(0.32f, 0.18f, 0.09f), new Vector2(0, 80), new Vector2(170, 290));
            Panel("PlantLeft", bg.transform, new Color(0.2f, 0.55f, 0.25f), new Vector2(-420, 40), new Vector2(140, 190));
            Panel("PlantRight", bg.transform, new Color(0.2f, 0.55f, 0.25f), new Vector2(420, 40), new Vector2(140, 190));
            var nenekView = AddCharacter(bg.transform, "Nenek", new Vector2(-320, -220), new Color(0.55f, 0.35f, 0.72f), "Nenek").GetComponent<CharacterView>();
            var agusView = AddCharacter(bg.transform, "Agus", new Vector2(0, -250), new Color(0.28f, 0.52f, 0.9f), "Agus").GetComponent<CharacterView>();
            var ayuView = AddCharacter(bg.transform, "Ayu", new Vector2(320, -230), new Color(0.95f, 0.45f, 0.55f), "Ayu").GetComponent<CharacterView>();

            var flowGo = new GameObject("SceneFlowController");
            var flow = flowGo.AddComponent<SceneFlowController>();

            var puzzleRoot = Panel("PuzzleRoot", canvasGo.transform, new Color(0.95f, 0.9f, 0.75f), Vector2.zero, new Vector2(1080, 1920));
            var puzzle = puzzleRoot.AddComponent<PuzzleController>();
            puzzleRoot.SetActive(false);

            var feedback = Label(puzzleRoot.transform, "Susun denah rumah Nenek. Cocokkan item ke bagian pekarangan yang benar.", 32, new Vector2(0, 780), new Vector2(980, 90));
            var map = Panel("BaliHouseMap", puzzleRoot.transform, new Color(0.78f, 0.64f, 0.42f), new Vector2(0, 170), new Vector2(900, 1050));
            Label(map.transform, "Denah Rumah Nenek", 36, new Vector2(0, 470), new Vector2(700, 80));
            AddLine(map.transform, "Path_Vertical", new Vector2(0, -420), new Vector2(0, 390), new Color(0.95f, 0.86f, 0.62f), 18f);
            AddLine(map.transform, "Path_Horizontal", new Vector2(-360, 0), new Vector2(360, 0), new Color(0.95f, 0.86f, 0.62f), 18f);
            Panel("GardenDecor_Left", map.transform, new Color(0.26f, 0.62f, 0.32f), new Vector2(-350, -390), new Vector2(110, 110));
            Panel("GardenDecor_Right", map.transform, new Color(0.26f, 0.62f, 0.32f), new Vector2(350, -390), new Vector2(110, 110));

            string[] ids = { "merajan", "bale", "kamar", "paon", "natah", "lawang" };
            string[] hints = { "Tempat suci keluarga", "Bale tempat duduk", "Kamar ayah", "Paon / dapur", "Natah / halaman", "Lawang / pintu" };
            Vector2[] slotPos = { new Vector2(-300, 300), new Vector2(300, 300), new Vector2(-300, 40), new Vector2(300, 40), new Vector2(0, -170), new Vector2(0, -390) };
            Color[] slotColors = { new Color(0.85f,0.78f,1f), new Color(0.9f,0.75f,0.45f), new Color(0.7f,0.86f,1f), new Color(1f,0.75f,0.55f), new Color(0.7f,0.95f,0.65f), new Color(0.65f,0.45f,0.28f) };
            var slots = new List<DropSlot>();
            for (int i = 0; i < ids.Length; i++)
            {
                var s = Panel("Slot_" + ids[i], map.transform, slotColors[i], slotPos[i], new Vector2(280, 140));
                var slotLabel = Label(s.transform, "?", 28, Vector2.zero, new Vector2(260, 100));
                var hint = s.AddComponent<SlotHint>();
                hint.hintText = hints[i];
                var slot = s.AddComponent<DropSlot>();
                slot.expectedId = ids[i];
                slots.Add(slot);
            }

            for (int i = 0; i < ids.Length; i++)
            {
                var it = Panel("Item_" + ids[i], puzzleRoot.transform, new Color(1f, 0.86f, 0.35f), new Vector2(-390 + (i % 3) * 390, -650 - (i / 3) * 130), new Vector2(260, 90));
                Label(it.transform, ids[i], 32, Vector2.zero, new Vector2(240, 70));
                it.AddComponent<CanvasGroup>();
                var drag = it.AddComponent<DraggableItem>();
                drag.itemId = ids[i];
            }

            var complete = Panel("CompletePanel", puzzleRoot.transform, new Color(0.2f, 0.5f, 0.25f, 0.95f), Vector2.zero, new Vector2(900, 480));
            var reward = Label(complete.transform, "Kosakata: kiwa = kiri, tengen = kanan, paon = dapur", 42, new Vector2(0, 90), new Vector2(820, 190));
            var restartButton = Button("RestartButton", complete.transform, "Restart", new Vector2(-180, -130), new Vector2(260, 90));
            var endButton = Button("EndButton", complete.transform, "Main Menu", new Vector2(180, -130), new Vector2(260, 90));
            UnityEventTools.AddPersistentListener(restartButton.GetComponent<Button>().onClick, flow.RestartScene);
            UnityEventTools.AddPersistentListener(endButton.GetComponent<Button>().onClick, flow.GoToMainMenu);
            complete.SetActive(false);
            SerializedObject so = new SerializedObject(puzzle);
            so.FindProperty("slots").arraySize = slots.Count;
            for (int i = 0; i < slots.Count; i++) so.FindProperty("slots").GetArrayElementAtIndex(i).objectReferenceValue = slots[i];
            so.FindProperty("completePanel").objectReferenceValue = complete;
            so.FindProperty("rewardText").objectReferenceValue = reward;
            so.FindProperty("feedbackText").objectReferenceValue = feedback;
            so.ApplyModifiedProperties();

            var dialogPanel = Panel("DialogPanel", canvasGo.transform, new Color(0.08f, 0.06f, 0.04f, 0.9f), new Vector2(0, -690), new Vector2(1000, 420));
            var speaker = Label(dialogPanel.transform, "Nenek", 36, new Vector2(-350, 140), new Vector2(260, 70));
            var body = Label(dialogPanel.transform, "Om swastyastu, Gus...", 34, new Vector2(0, 20), new Vector2(880, 180));
            var buttonGo = Button("NextButton", dialogPanel.transform, "Next", new Vector2(350, -140), new Vector2(220, 80));

            var dcGo = new GameObject("DialogController");
            var dc = dcGo.AddComponent<DialogController>();
            SerializedObject dso = new SerializedObject(dc);
            dso.FindProperty("speakerText").objectReferenceValue = speaker;
            dso.FindProperty("bodyText").objectReferenceValue = body;
            dso.FindProperty("dialogRoot").objectReferenceValue = dialogPanel;
            dso.FindProperty("puzzleRoot").objectReferenceValue = puzzleRoot;
            var chapterJson = AssetDatabase.LoadAssetAtPath<TextAsset>("Assets/APBN/Data/chapter_02_tiba_di_desa.json");
            dso.FindProperty("chapterJson").objectReferenceValue = chapterJson;
            var chars = dso.FindProperty("characters");
            chars.arraySize = 3;
            chars.GetArrayElementAtIndex(0).objectReferenceValue = nenekView;
            chars.GetArrayElementAtIndex(1).objectReferenceValue = agusView;
            chars.GetArrayElementAtIndex(2).objectReferenceValue = ayuView;
            var lines = dso.FindProperty("lines");
            string[,] data = {
                {"Nenek","Om swastyastu, Gus. Rauh sampun. Niki umah ragane.","warm"},
                {"Agus","Om swastyastu, Nek. Maaf... Agus cuma paham salamnya.","awkward"},
                {"Nenek","Tidak apa-apa. Pelan-pelan. Ini rumahmu juga.","gentle"},
                {"Nenek","Kopermu taruh di kamar sebelah kiwa.","neutral"},
                {"Agus","Kiwa itu kanan?","confused"},
                {"Ayu","Kiwa itu kiri, Gus. Tengen itu kanan.","helpful"}
            };
            lines.arraySize = data.GetLength(0);
            for (int i = 0; i < data.GetLength(0); i++)
            {
                var e = lines.GetArrayElementAtIndex(i);
                e.FindPropertyRelative("speaker").stringValue = data[i,0];
                e.FindPropertyRelative("text").stringValue = data[i,1];
                e.FindPropertyRelative("emotion").stringValue = data[i,2];
            }
            dso.ApplyModifiedProperties();
            UnityEventTools.AddPersistentListener(buttonGo.GetComponent<Button>().onClick, dc.Next);
            EditorUtility.SetDirty(buttonGo);

            System.IO.Directory.CreateDirectory("Assets/APBN/Scenes");
            EditorSceneManager.SaveScene(scene, "Assets/APBN/Scenes/Chapter02.unity");
            AssetDatabase.SaveAssets();
            Debug.Log("APBN Chapter02 scene built: Assets/APBN/Scenes/Chapter02.unity");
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
            var go = Panel(name, parent, new Color(0.9f, 0.75f, 0.25f), pos, size);
            go.AddComponent<Button>();
            Label(go.transform, text, 32, Vector2.zero, size);
            return go;
        }

        static GameObject AddLine(Transform parent, string name, Vector2 start, Vector2 end, Color color, float thickness)
        {
            var go = new GameObject(name, typeof(RectTransform), typeof(CanvasRenderer), typeof(UILine));
            go.transform.SetParent(parent, false);
            var rt = (RectTransform)go.transform;
            rt.sizeDelta = Vector2.zero;
            rt.anchoredPosition = Vector2.zero;
            var line = go.GetComponent<UILine>();
            line.start = start;
            line.end = end;
            line.thickness = thickness;
            line.color = color;
            return go;
        }

        static GameObject AddCharacter(Transform parent, string name, Vector2 pos, Color color, string label)
        {
            var root = new GameObject("Character_" + name, typeof(RectTransform));
            root.transform.SetParent(parent, false);
            var rt = (RectTransform)root.transform;
            rt.sizeDelta = new Vector2(180, 360);
            rt.anchoredPosition = pos;
            Panel("Body", root.transform, color, new Vector2(0, -50), new Vector2(150, 230));
            Panel("Head", root.transform, new Color(0.96f, 0.78f, 0.62f), new Vector2(0, 110), new Vector2(110, 110));
            Panel("Hair", root.transform, new Color(0.12f, 0.08f, 0.05f), new Vector2(0, 165), new Vector2(120, 45));
            Label(root.transform, label, 26, new Vector2(0, -205), new Vector2(180, 50));
            var view = root.AddComponent<CharacterView>();
            view.characterName = name;
            return root;
        }
    }
}
