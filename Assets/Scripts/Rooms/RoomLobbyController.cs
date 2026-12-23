using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Events;
using System;

namespace StrikeArena.Rooms
{
    // UI foundation only. Online sessions are connected in the next integration step.
    public sealed class RoomLobbyController : MonoBehaviour
    {
        [SerializeField] private Font uiFont;
        [SerializeField] private int roomCapacity = 2;

        private Canvas canvas;
        private GameObject screen;
        private InputField codeInput;
        private Text statusText;
        private Text codeText;

        private void Start()
        {
            BuildCanvas();
            ShowRoomMenu();
        }

        private void BuildCanvas()
        {
            var go = new GameObject("RoomLobbyCanvas");
            canvas = go.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            var scaler = go.AddComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920, 1080);
            go.AddComponent<GraphicRaycaster>();
        }

        private void ShowRoomMenu()
        {
            ClearScreen();
            AddText("PRIVATE ROOM", 54, new Vector2(0, 300), new Vector2(900, 90));
            AddButton("CREATE ROOM", new Vector2(0, 120), CreateRoomPreview);
            codeInput = AddInput("ENTER ROOM CODE", new Vector2(0, -10));
            AddButton("JOIN ROOM", new Vector2(0, -130), JoinRoomPreview);
            statusText = AddText("Create a room or enter a friend's code.", 22, new Vector2(0, -260), new Vector2(1100, 60));
        }

        private void CreateRoomPreview()
        {
            ClearScreen();
            var previewCode = MakePreviewCode();
            AddText("ROOM CREATED (PREVIEW)", 42, new Vector2(0, 300), new Vector2(1100, 80));
            codeText = AddText(previewCode, 72, new Vector2(0, 160), new Vector2(700, 100));
            AddText("Share this sample code with your friend.", 24, new Vector2(0, 60), new Vector2(1000, 60));
            AddText("Players: 1 / " + roomCapacity, 26, new Vector2(0, -50), new Vector2(500, 60));
            AddButton("BACK", new Vector2(0, -260), ShowRoomMenu);
        }

        private void JoinRoomPreview()
        {
            var value = codeInput != null ? codeInput.text.Trim().ToUpperInvariant() : "";
            statusText.text = string.IsNullOrEmpty(value)
                ? "Enter a room code first."
                : "Online joining is not connected yet. This screen is a UI preview.";
        }

        private static string MakePreviewCode()
        {
            return Guid.NewGuid().ToString("N").Substring(0, 6).ToUpperInvariant();
        }

        private void ClearScreen()
        {
            if (screen != null) Destroy(screen);
            screen = new GameObject("RoomLobbyScreen");
            screen.transform.SetParent(canvas.transform, false);
            var rect = screen.AddComponent<RectTransform>();
            rect.anchorMin = Vector2.zero;
            rect.anchorMax = Vector2.one;
            rect.offsetMin = Vector2.zero;
            rect.offsetMax = Vector2.zero;
            var bg = screen.AddComponent<Image>();
            bg.color = new Color(0.025f, 0.045f, 0.085f, 1f);
        }

        private Text AddText(string value, int size, Vector2 position, Vector2 dimensions)
        {
            var go = new GameObject("Text");
            go.transform.SetParent(screen.transform, false);
            var rect = go.AddComponent<RectTransform>();
            rect.sizeDelta = dimensions;
            rect.anchoredPosition = position;
            var label = go.AddComponent<Text>();
            label.font = uiFont != null ? uiFont : Resources.GetBuiltinResource<Font>("Arial.ttf");
            label.text = value;
            label.fontSize = size;
            label.alignment = TextAnchor.MiddleCenter;
            label.color = Color.white;
            label.horizontalOverflow = HorizontalWrapMode.Wrap;
            return label;
        }

        private InputField AddInput(string placeholder, Vector2 position)
        {
            var root = new GameObject("RoomCodeInput");
            root.transform.SetParent(screen.transform, false);
            var rect = root.AddComponent<RectTransform>();
            rect.sizeDelta = new Vector2(520, 76);
            rect.anchoredPosition = position;
            root.AddComponent<Image>().color = new Color(0.12f, 0.16f, 0.23f, 1f);
            var input = root.AddComponent<InputField>();

            var textObject = new GameObject("Text");
            textObject.transform.SetParent(root.transform, false);
            var textRect = textObject.AddComponent<RectTransform>();
            textRect.anchorMin = Vector2.zero;
            textRect.anchorMax = Vector2.one;
            textRect.offsetMin = new Vector2(18, 8);
            textRect.offsetMax = new Vector2(-18, -8);
            var text = textObject.AddComponent<Text>();
            text.font = uiFont != null ? uiFont : Resources.GetBuiltinResource<Font>("Arial.ttf");
            text.fontSize = 26;
            text.color = Color.white;
            text.alignment = TextAnchor.MiddleCenter;
            input.textComponent = text;

            var hintObject = new GameObject("Placeholder");
            hintObject.transform.SetParent(root.transform, false);
            var hintRect = hintObject.AddComponent<RectTransform>();
            hintRect.anchorMin = Vector2.zero;
            hintRect.anchorMax = Vector2.one;
            hintRect.offsetMin = new Vector2(18, 8);
            hintRect.offsetMax = new Vector2(-18, -8);
            var hint = hintObject.AddComponent<Text>();
            hint.font = text.font;
            hint.fontSize = 24;
            hint.color = new Color(0.65f, 0.7f, 0.78f);
            hint.alignment = TextAnchor.MiddleCenter;
            hint.text = placeholder;
            input.placeholder = hint;
            input.characterLimit = 8;
            return input;
        }

        private void AddButton(string label, Vector2 position, UnityAction action)
        {
            var go = new GameObject("Button_" + label);
            go.transform.SetParent(screen.transform, false);
            var rect = go.AddComponent<RectTransform>();
            rect.sizeDelta = new Vector2(520, 82);
            rect.anchoredPosition = position;
            var image = go.AddComponent<Image>();
            image.color = new Color(0.04f, 0.62f, 0.82f, 1f);
            var button = go.AddComponent<Button>();
            button.targetGraphic = image;
            button.onClick.AddListener(action);

            var labelObject = new GameObject("Label");
            labelObject.transform.SetParent(go.transform, false);
            var labelRect = labelObject.AddComponent<RectTransform>();
            labelRect.anchorMin = Vector2.zero;
            labelRect.anchorMax = Vector2.one;
            labelRect.offsetMin = Vector2.zero;
            labelRect.offsetMax = Vector2.zero;
            var text = labelObject.AddComponent<Text>();
            text.font = uiFont != null ? uiFont : Resources.GetBuiltinResource<Font>("Arial.ttf");
            text.text = label;
            text.fontSize = 28;
            text.fontStyle = FontStyle.Bold;
            text.alignment = TextAnchor.MiddleCenter;
            text.color = Color.white;
        }
    }
}
