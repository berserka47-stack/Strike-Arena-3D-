using UnityEngine;
using UnityEngine.UI;

namespace StrikeArena.Social
{
    // Local UI preview. Friend search and requests require a backend connection.
    public sealed class FriendsPanelController : MonoBehaviour
    {
        [SerializeField] private Font uiFont;
        private Canvas canvas;
        private GameObject panel;
        private Text feedback;

        private void Start()
        {
            var root = new GameObject("FriendsCanvas");
            canvas = root.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            var scaler = root.AddComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920, 1080);
            root.AddComponent<GraphicRaycaster>();
            ShowPanel();
        }

        private void ShowPanel()
        {
            panel = new GameObject("FriendsPanel");
            panel.transform.SetParent(canvas.transform, false);
            var rect = panel.AddComponent<RectTransform>();
            rect.anchorMin = Vector2.zero;
            rect.anchorMax = Vector2.one;
            rect.offsetMin = Vector2.zero;
            rect.offsetMax = Vector2.zero;
            panel.AddComponent<Image>().color = new Color(0.025f, 0.045f, 0.085f);

            AddText("FRIENDS", 54, new Vector2(0, 330), new Vector2(800, 90));
            AddText("YOUR PLAYER ID: SA-000001", 26, new Vector2(0, 230), new Vector2(900, 60));
            AddText("ONLINE FRIENDS", 30, new Vector2(-420, 100), new Vector2(500, 60));
            AddText("No friends added yet", 24, new Vector2(-420, 20), new Vector2(500, 60));
            AddText("ADD FRIEND", 30, new Vector2(420, 100), new Vector2(500, 60));
            feedback = AddText("Enter a player ID to preview the search flow.", 21, new Vector2(420, -120), new Vector2(600, 80));
            AddInput(new Vector2(420, 20));
            AddButton("SEARCH", new Vector2(420, -65), () =>
                feedback.text = "Friend search will work after account and backend setup.");
            AddButton("BACK", new Vector2(0, -330), () =>
                feedback.text = "Back navigation will be connected to the main menu.");
        }

        private Text AddText(string value, int size, Vector2 position, Vector2 dimensions)
        {
            var go = new GameObject("Text");
            go.transform.SetParent(panel.transform, false);
            var rect = go.AddComponent<RectTransform>();
            rect.sizeDelta = dimensions;
            rect.anchoredPosition = position;
            var text = go.AddComponent<Text>();
            text.font = uiFont != null ? uiFont : Resources.GetBuiltinResource<Font>("Arial.ttf");
            text.text = value;
            text.fontSize = size;
            text.alignment = TextAnchor.MiddleCenter;
            text.color = Color.white;
            return text;
        }

        private void AddInput(Vector2 position)
        {
            var go = new GameObject("PlayerIdInput");
            go.transform.SetParent(panel.transform, false);
            var rect = go.AddComponent<RectTransform>();
            rect.sizeDelta = new Vector2(520, 72);
            rect.anchoredPosition = position;
            go.AddComponent<Image>().color = new Color(0.12f, 0.16f, 0.23f);
            var input = go.AddComponent<InputField>();

            var textObject = new GameObject("Text");
            textObject.transform.SetParent(go.transform, false);
            var textRect = textObject.AddComponent<RectTransform>();
            textRect.anchorMin = Vector2.zero;
            textRect.anchorMax = Vector2.one;
            textRect.offsetMin = new Vector2(14, 6);
            textRect.offsetMax = new Vector2(-14, -6);
            var text = textObject.AddComponent<Text>();
            text.font = uiFont != null ? uiFont : Resources.GetBuiltinResource<Font>("Arial.ttf");
            text.fontSize = 24;
            text.color = Color.white;
            text.alignment = TextAnchor.MiddleCenter;
            input.textComponent = text;
            input.characterLimit = 24;
        }

        private void AddButton(string value, Vector2 position, UnityEngine.Events.UnityAction action)
        {
            var go = new GameObject("Button_" + value);
            go.transform.SetParent(panel.transform, false);
            var rect = go.AddComponent<RectTransform>();
            rect.sizeDelta = new Vector2(420, 76);
            rect.anchoredPosition = position;
            var image = go.AddComponent<Image>();
            image.color = new Color(0.04f, 0.62f, 0.82f);
            var button = go.AddComponent<Button>();
            button.targetGraphic = image;
            button.onClick.AddListener(action);

            var label = new GameObject("Label");
            label.transform.SetParent(go.transform, false);
            var labelRect = label.AddComponent<RectTransform>();
            labelRect.anchorMin = Vector2.zero;
            labelRect.anchorMax = Vector2.one;
            labelRect.offsetMin = Vector2.zero;
            labelRect.offsetMax = Vector2.zero;
            var text = label.AddComponent<Text>();
            text.font = uiFont != null ? uiFont : Resources.GetBuiltinResource<Font>("Arial.ttf");
            text.text = value;
            text.fontSize = 26;
            text.fontStyle = FontStyle.Bold;
            text.alignment = TextAnchor.MiddleCenter;
            text.color = Color.white;
        }
    }
}
