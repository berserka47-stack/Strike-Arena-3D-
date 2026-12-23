using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Events;

namespace StrikeArena.UI
{
    public sealed class MainMenuController : MonoBehaviour
    {
        [SerializeField] private string gameTitle = "STRIKE ARENA";
        [SerializeField] private Font uiFont;
        private Canvas canvas;
        private GameObject currentScreen;

        private void Awake()
        {
            BuildCanvas();
            ShowMainMenu();
        }

        private void BuildCanvas()
        {
            var canvasObject = new GameObject("StrikeArenaCanvas");
            canvas = canvasObject.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvasObject.AddComponent<CanvasScaler>().uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            canvasObject.GetComponent<CanvasScaler>().referenceResolution = new Vector2(1920, 1080);
            canvasObject.GetComponent<CanvasScaler>().matchWidthOrHeight = 0.5f;
            canvasObject.AddComponent<GraphicRaycaster>();

            if (FindObjectOfType<UnityEngine.EventSystems.EventSystem>() == null)
            {
                var eventSystem = new GameObject("EventSystem");
                eventSystem.AddComponent<UnityEngine.EventSystems.EventSystem>();
                eventSystem.AddComponent<UnityEngine.EventSystems.StandaloneInputModule>();
            }
        }

        private void ShowMainMenu()
        {
            var root = CreateScreen("MainMenu");
            AddText(root.transform, gameTitle, 64, new Vector2(0, 330), new Vector2(900, 110));
            AddText(root.transform, "DEVELOPED BY BAYNIYAZOV", 22, new Vector2(0, 255), new Vector2(700, 50));
            AddButton(root.transform, "PLAY ONLINE", new Vector2(0, 90), () => ShowMessage("ONLINE ROOMS", "Private room and join-code lobby are the next milestone."));
            AddButton(root.transform, "FRIENDS", new Vector2(0, -25), () => ShowMessage("FRIENDS", "Player search, friend requests and invitations."));
            AddButton(root.transform, "SETTINGS", new Vector2(0, -140), () => ShowSettings());
            AddText(root.transform, "ANDROID • MULTIPLAYER ARENA", 18, new Vector2(0, -430), new Vector2(700, 40));
        }

        private void ShowSettings()
        {
            var root = CreateScreen("Settings");
            AddText(root.transform, "SETTINGS", 56, new Vector2(0, 300), new Vector2(700, 90));
            AddText(root.transform, "Graphics and audio options will be connected here.", 24, new Vector2(0, 100), new Vector2(1000, 70));
            AddButton(root.transform, "BACK", new Vector2(0, -280), ShowMainMenu);
        }

        private void ShowMessage(string heading, string message)
        {
            var root = CreateScreen(heading);
            AddText(root.transform, heading, 54, new Vector2(0, 280), new Vector2(900, 90));
            AddText(root.transform, message, 24, new Vector2(0, 80), new Vector2(1100, 120));
            AddButton(root.transform, "BACK", new Vector2(0, -280), ShowMainMenu);
        }

        private GameObject CreateScreen(string screenName)
        {
            if (currentScreen != null) Destroy(currentScreen);
            currentScreen = new GameObject(screenName);
            currentScreen.transform.SetParent(canvas.transform, false);
            var rect = currentScreen.AddComponent<RectTransform>();
            rect.anchorMin = Vector2.zero;
            rect.anchorMax = Vector2.one;
            rect.offsetMin = Vector2.zero;
            rect.offsetMax = Vector2.zero;
            var background = currentScreen.AddComponent<Image>();
            background.color = new Color(0.025f, 0.045f, 0.085f, 1f);
            return currentScreen;
        }

        private void AddText(Transform parent, string value, int size, Vector2 position, Vector2 dimensions)
        {
            var go = new GameObject("Text_" + value);
            go.transform.SetParent(parent, false);
            var rect = go.AddComponent<RectTransform>();
            rect.sizeDelta = dimensions;
            rect.anchoredPosition = position;
            var text = go.AddComponent<Text>();
            text.text = value;
            text.font = uiFont != null ? uiFont : Resources.GetBuiltinResource<Font>("Arial.ttf");
            text.fontSize = size;
            text.alignment = TextAnchor.MiddleCenter;
            text.color = Color.white;
            text.horizontalOverflow = HorizontalWrapMode.Wrap;
            text.verticalOverflow = VerticalWrapMode.Overflow;
        }

        private void AddButton(Transform parent, string label, Vector2 position, UnityAction action)
        {
            var go = new GameObject("Button_" + label);
            go.transform.SetParent(parent, false);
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
            text.text = label;
            text.font = uiFont != null ? uiFont : Resources.GetBuiltinResource<Font>("Arial.ttf");
            text.fontSize = 30;
            text.fontStyle = FontStyle.Bold;
            text.alignment = TextAnchor.MiddleCenter;
            text.color = Color.white;
        }
    }
}
