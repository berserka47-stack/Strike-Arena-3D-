using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Events;
using UnityEngine.EventSystems;

namespace StrikeArena.UI
{
    public sealed class MainMenuController : MonoBehaviour
    {
        [SerializeField] private string gameTitle = "STRIKE ARENA";
        [SerializeField] private Font uiFont;
        private Canvas canvas;
        private GameObject currentScreen;
        private string generatedRoomCode = "";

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
            var scaler = canvasObject.AddComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920, 1080);
            scaler.matchWidthOrHeight = 0.5f;
            canvasObject.AddComponent<GraphicRaycaster>();

            if (FindObjectOfType<EventSystem>() == null)
            {
                var eventSystem = new GameObject("EventSystem");
                eventSystem.AddComponent<EventSystem>();
                eventSystem.AddComponent<StandaloneInputModule>();
            }
        }

        private void ShowMainMenu()
        {
            var root = CreateScreen("MainMenu");
            AddText(root.transform, gameTitle, 68, new Vector2(0, 330), new Vector2(1000, 120));
            AddText(root.transform, "DEVELOPED BY BAYNIYAZOV", 22, new Vector2(0, 250), new Vector2(700, 50));
            AddButton(root.transform, "EXPLORE VILLAGE", new Vector2(0, 215), EnterVillageExplore);
            AddButton(root.transform, "PLAY ONLINE", new Vector2(0, 115), ShowOnline);
            AddButton(root.transform, "PROFILE & STYLE", new Vector2(0, 15), ShowProfile);
            AddButton(root.transform, "FRIENDS", new Vector2(0, -85), ShowFriends);
            AddButton(root.transform, "SETTINGS", new Vector2(0, -185), ShowSettings);
            AddText(root.transform, "ANDROID  |  MULTIPLAYER ARENA", 18, new Vector2(0, -430), new Vector2(700, 40));
        }

        public void SetMenuVisible(bool visible)
        {
            if (canvas != null) canvas.enabled = visible;
        }

        private void EnterVillageExplore()
        {
            var session = FindObjectOfType<VillageExploreSession>();
            if (session != null) session.EnterVillage();
        }

        private void ShowOnline()
        {
            var root = CreateScreen("OnlineRooms");
            AddText(root.transform, "ONLINE ROOMS", 58, new Vector2(0, 330), new Vector2(900, 100));
            AddText(root.transform, "Create a private room or enter a friend's room code.", 24, new Vector2(0, 230), new Vector2(1100, 60));
            AddButton(root.transform, "1V1 ROOM", new Vector2(0, 135), () => CreateRoomPreview(2));
            AddButton(root.transform, "4V4 TEAM ROOM", new Vector2(0, 35), () => CreateRoomPreview(8));

            AddText(root.transform, "ROOM CODE", 22, new Vector2(0, -80), new Vector2(500, 45));
            var codeInput = AddInputField(root.transform, "Enter room code", new Vector2(0, -145), new Vector2(520, 72));
            AddButton(root.transform, "JOIN ROOM", new Vector2(0, -240), () => JoinRoomPreview(codeInput.text));
            AddText(root.transform, "Online sessions will be connected after the interface milestone.", 18, new Vector2(0, -335), new Vector2(1100, 50));
            AddButton(root.transform, "BACK", new Vector2(0, -435), ShowMainMenu);
        }

        private bool localPlayerReady;
        private int activeRoomCapacity = 2;

        private void CreateRoomPreview(int maxPlayers)
        {
            activeRoomCapacity = maxPlayers;
            localPlayerReady = false;
            generatedRoomCode = Random.Range(100000, 999999).ToString();
            ShowRoomRosterPreview();
        }

        private void ShowRoomRosterPreview()
        {
            var root = CreateScreen("RoomRosterPreview");
            AddText(root.transform, "PRIVATE MATCH ROOM", 48, new Vector2(0, 330), new Vector2(1100, 80));
            AddText(root.transform, "ROOM CODE  /  " + generatedRoomCode, 30,
                new Vector2(0, 245), new Vector2(900, 60));
            AddText(root.transform, activeRoomCapacity == 2 ? "FORMAT  /  1V1" : "FORMAT  /  4V4",
                25, new Vector2(0, 185), new Vector2(700, 50));

            int slotsPerTeam = activeRoomCapacity / 2;
            float firstY = activeRoomCapacity == 2 ? 55f : 60f;
            float step = activeRoomCapacity == 2 ? 0f : 60f;

            AddText(root.transform, "TEAM BLUE", 24, new Vector2(-360, 125), new Vector2(420, 48));
            AddText(root.transform, "TEAM ORANGE", 24, new Vector2(360, 125), new Vector2(420, 48));

            for (int i = 0; i < slotsPerTeam; i++)
            {
                float y = firstY - i * step;
                string blueName = i == 0 ? (localPlayerReady ? "YOU  /  READY" : "YOU  /  NOT READY") : "OPEN PLAYER SLOT";
                AddRect(root.transform, "BlueSlot_" + i, new Vector2(-360, y), new Vector2(470, 54),
                    new Color(0.05f, 0.22f, 0.36f, 1f));
                AddText(root.transform, blueName, 19, new Vector2(-360, y), new Vector2(450, 48));

                AddRect(root.transform, "OrangeSlot_" + i, new Vector2(360, y), new Vector2(470, 54),
                    new Color(0.34f, 0.18f, 0.07f, 1f));
                AddText(root.transform, "OPEN PLAYER SLOT", 19, new Vector2(360, y), new Vector2(450, 48));
            }

            AddText(root.transform, "PLAYERS  /  1 OF " + activeRoomCapacity,
                21, new Vector2(0, activeRoomCapacity == 2 ? -45 : -205), new Vector2(700, 45));
            AddText(root.transform, localPlayerReady
                ? "You are ready. Waiting for other players."
                : "Waiting room preview — invite friends to fill the slots.",
                18, new Vector2(0, activeRoomCapacity == 2 ? -100 : -255), new Vector2(1100, 45));

            AddButton(root.transform, localPlayerReady ? "CANCEL READY" : "READY UP",
                new Vector2(0, activeRoomCapacity == 2 ? -205 : -335), ToggleLocalReady);
            AddButton(root.transform, "BACK TO ROOMS", new Vector2(0, activeRoomCapacity == 2 ? -310 : -420), ShowOnline);
            AddText(root.transform, "Local interface preview only — online rooms and invitations are not connected yet.",
                15, new Vector2(0, activeRoomCapacity == 2 ? -390 : -490), new Vector2(1200, 38));
        }

        private void ToggleLocalReady()
        {
            localPlayerReady = !localPlayerReady;
            ShowRoomRosterPreview();
        }

        private void JoinRoomPreview(string code)
        {
            var root = CreateScreen("JoinRoomPreview");
            AddText(root.transform, "JOIN ROOM", 56, new Vector2(0, 270), new Vector2(900, 90));
            string message = string.IsNullOrWhiteSpace(code)
                ? "Please enter a room code first."
                : "Code entered: " + code.Trim() + "\nOnline room joining will be connected in a later build.";
            AddText(root.transform, message, 24, new Vector2(0, 70), new Vector2(1100, 150));
            AddButton(root.transform, "BACK", new Vector2(0, -260), ShowOnline);
        }

        private void ShowFriends()
        {
            var root = CreateScreen("Friends");
            AddText(root.transform, "FRIENDS", 58, new Vector2(0, 310), new Vector2(800, 100));
            AddText(root.transform, "YOUR PLAYER ID", 22, new Vector2(0, 190), new Vector2(600, 50));
            AddText(root.transform, "SA-000001  (sample ID)", 32, new Vector2(0, 125), new Vector2(700, 60));
            AddText(root.transform, "FIND A PLAYER", 22, new Vector2(0, 20), new Vector2(600, 45));
            var playerSearch = AddInputField(root.transform, "Enter player ID", new Vector2(0, -45), new Vector2(520, 72));
            AddButton(root.transform, "SEARCH PLAYER", new Vector2(0, -140), () => ShowFriendActionPreview(playerSearch.text, "SEARCH"));
            AddButton(root.transform, "INVITATIONS", new Vector2(0, -240), () => ShowFriendActionPreview("", "INVITATIONS"));
            AddButton(root.transform, "LOBBY CHAT PREVIEW", new Vector2(0, -340), ShowChatPreview);
            AddText(root.transform, "Friends, invites and chat need an online service to work.", 16,
                new Vector2(0, -420), new Vector2(1000, 40));
            AddButton(root.transform, "BACK", new Vector2(0, -475), ShowMainMenu);
        }

        private void ShowProfile()
        {
            var root = CreateScreen("PlayerProfile");
            AddText(root.transform, "PLAYER PROFILE", 56, new Vector2(0, 320), new Vector2(900, 90));
            AddText(root.transform, "PLAYER  /  SA-000001", 27, new Vector2(0, 235), new Vector2(800, 55));
            AddText(root.transform, "CUSTOMIZE YOUR LOOK", 22, new Vector2(0, 165), new Vector2(800, 45));
            AddText(root.transform, "EQUIPPED  /  OUTFIT " + (PlayerPrefs.GetInt("SA_Cosmetic_OUTFITS", 0) + 1)
                + "   •   GLOVES " + (PlayerPrefs.GetInt("SA_Cosmetic_GLOVES", 0) + 1), 18,
                new Vector2(0, 125), new Vector2(1100, 36));
            AddButton(root.transform, "CHARACTER OUTFITS", new Vector2(0, 80),
                () => ShowCosmeticPreview("OUTFITS", "Choose a visual outfit for your character."));
            AddButton(root.transform, "GLOVES", new Vector2(0, -15),
                () => ShowCosmeticPreview("GLOVES", "Choose a color and style for your character gloves."));
            AddButton(root.transform, "PROFILE CARDS & BANNERS", new Vector2(0, -110),
                () => ShowCosmeticPreview("PROFILE CARDS & BANNERS", "Personalize your player identity."));
            AddButton(root.transform, "MENU THEMES", new Vector2(0, -205),
                () => ShowCosmeticPreview("MENU THEMES", "Choose the look of your game menus."));
            AddText(root.transform, "Cosmetic choices are previews; saving and account sync are not connected.",
                16, new Vector2(0, -330), new Vector2(1100, 45));
            AddButton(root.transform, "BACK", new Vector2(0, -435), ShowMainMenu);
        }

        private void ShowCosmeticPreview(string category, string description)
        {
            var root = CreateScreen("CosmeticPreview");
            AddText(root.transform, "STYLE COLLECTION", 52, new Vector2(0, 300), new Vector2(1000, 90));
            AddText(root.transform, category, 36, new Vector2(0, 220), new Vector2(1000, 65));
            AddText(root.transform, description, 21, new Vector2(0, 155), new Vector2(1100, 55));

            string preferenceKey = "SA_Cosmetic_" + category;
            int selected = PlayerPrefs.GetInt(preferenceKey, 0);
            AddText(root.transform, "CHOOSE A STYLE", 22, new Vector2(0, 85), new Vector2(700, 42));
            for (int i = 0; i < 3; i++)
            {
                int itemIndex = i;
                string label = (selected == i ? "EQUIPPED  " : "EQUIP  ") + "ITEM  0" + (i + 1);
                AddButton(root.transform, label, new Vector2(0, 10 - i * 95),
                    () => EquipCosmetic(preferenceKey, itemIndex, category));
            }
            AddText(root.transform, "Your selection is saved on this device.", 17,
                new Vector2(0, -285), new Vector2(1000, 42));
            AddButton(root.transform, "BACK TO PROFILE", new Vector2(0, -390), ShowProfile);
        }

        private void EquipCosmetic(string key, int itemIndex, string category)
        {
            PlayerPrefs.SetInt(key, itemIndex);
            PlayerPrefs.Save();
            ShowCosmeticPreview(category, "Choose a visual style for your player profile.");
        }

        private void ShowFriendActionPreview(string playerId, string action)
        {
            var root = CreateScreen("FriendActionPreview");
            AddText(root.transform, action == "SEARCH" ? "PLAYER SEARCH" : "FRIEND INVITATIONS",
                52, new Vector2(0, 285), new Vector2(1000, 90));
            string detail = action == "SEARCH"
                ? (string.IsNullOrWhiteSpace(playerId)
                    ? "Enter a player ID to search."
                    : "Search request prepared for: " + playerId.Trim())
                : "No pending invitations in this local preview.";
            AddText(root.transform, detail, 25, new Vector2(0, 100), new Vector2(1100, 100));
            AddText(root.transform, "Real player lookup and invite delivery require online accounts.",
                17, new Vector2(0, -25), new Vector2(1100, 50));
            AddButton(root.transform, "BACK TO FRIENDS", new Vector2(0, -230), ShowFriends);
        }

        private void ShowChatPreview()
        {
            var root = CreateScreen("LobbyChatPreview");
            AddText(root.transform, "LOBBY CHAT", 54, new Vector2(0, 300), new Vector2(900, 90));
            AddRect(root.transform, "ChatPanel", new Vector2(0, 45), new Vector2(1050, 300),
                new Color(0.07f, 0.11f, 0.17f, 1f));
            AddText(root.transform, "SYSTEM  /  Welcome to the room.", 21,
                new Vector2(0, 115), new Vector2(950, 55));
            AddText(root.transform, "SYSTEM  /  Chat preview — messages are not sent.", 18,
                new Vector2(0, 45), new Vector2(950, 55));
            AddInputField(root.transform, "Type a message (preview only)", new Vector2(0, -145),
                new Vector2(780, 65));
            AddButton(root.transform, "BACK TO FRIENDS", new Vector2(0, -270), ShowFriends);
        }

        private void ShowSettingPreview(string category, string choice)
        {
            if (category == "Graphics")
            {
                int level = choice == "Low" ? 0 : (choice == "Balanced" ? 1 : 2);
                int safeLevel = Mathf.Clamp(level, 0, Mathf.Max(0, QualitySettings.names.Length - 1));
                QualitySettings.SetQualityLevel(safeLevel, true);
                PlayerPrefs.SetInt("SA_Graphics", level);
            }
            else if (category == "Audio")
            {
                float volume = choice == "On" ? 1f : 0f;
                AudioListener.volume = volume;
                PlayerPrefs.SetInt("SA_Audio", volume > 0f ? 1 : 0);
            }
            PlayerPrefs.Save();

            var root = CreateScreen("SettingPreview");
            AddText(root.transform, "SETTING SAVED", 52, new Vector2(0, 260), new Vector2(1000, 90));
            AddText(root.transform, category + "  /  " + choice, 36,
                new Vector2(0, 130), new Vector2(1000, 70));
            AddText(root.transform, "This setting is saved on this device.", 20,
                new Vector2(0, 20), new Vector2(1100, 80));
            AddButton(root.transform, "BACK TO SETTINGS", new Vector2(0, -200), ShowSettings);
        }

        private void ShowSettings()
        {
            var root = CreateScreen("Settings");
            AddText(root.transform, "SETTINGS", 58, new Vector2(0, 330), new Vector2(800, 100));
            AddText(root.transform, "GRAPHICS  /  SAVED: " +
                new[] { "LOW", "BALANCED", "HIGH" }[Mathf.Clamp(PlayerPrefs.GetInt("SA_Graphics", 1), 0, 2)],
                20, new Vector2(0, 245), new Vector2(900, 45));
            AddButton(root.transform, "LOW GRAPHICS", new Vector2(-330, 155), () => ShowSettingPreview("Graphics", "Low"), 300f);
            AddButton(root.transform, "BALANCED", new Vector2(0, 155), () => ShowSettingPreview("Graphics", "Balanced"), 300f);
            AddButton(root.transform, "HIGH GRAPHICS", new Vector2(330, 155), () => ShowSettingPreview("Graphics", "High"), 300f);
            AddText(root.transform, "AUDIO  /  " + (PlayerPrefs.GetInt("SA_Audio", 1) == 1 ? "ON" : "OFF"),
                22, new Vector2(0, 30), new Vector2(700, 45));
            AddButton(root.transform, "SOUND ON", new Vector2(-180, -50), () => ShowSettingPreview("Audio", "On"), 340f);
            AddButton(root.transform, "SOUND OFF", new Vector2(180, -50), () => ShowSettingPreview("Audio", "Off"), 340f);
            AddText(root.transform, "CAMERA SENSITIVITY", 22, new Vector2(0, -170), new Vector2(700, 45));
            AddText(root.transform, "Current value: " + PlayerPrefs.GetFloat("SA_LookSensitivity", 1f).ToString("0.0"),
                18, new Vector2(0, -220), new Vector2(700, 38));
            AddButton(root.transform, "LOWER SENSITIVITY", new Vector2(-180, -295),
                () => ChangeSensitivity(-0.1f), 340f);
            AddButton(root.transform, "RAISE SENSITIVITY", new Vector2(180, -295),
                () => ChangeSensitivity(0.1f), 340f);
            AddButton(root.transform, "BACK", new Vector2(0, -415), ShowMainMenu);
        }

        private void ChangeSensitivity(float delta)
        {
            float value = Mathf.Clamp(PlayerPrefs.GetFloat("SA_LookSensitivity", 1f) + delta, 0.2f, 3f);
            PlayerPrefs.SetFloat("SA_LookSensitivity", value);
            PlayerPrefs.Save();
            ShowSettings();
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
            background.color = new Color(0.018f, 0.032f, 0.058f, 0.96f);

            // Subtle HUD framing keeps the interface consistent on every screen.
            AddRect(currentScreen.transform, "TopAccent", new Vector2(0, 500), new Vector2(1500, 5),
                new Color(0.05f, 0.72f, 0.90f, 0.9f));
            AddRect(currentScreen.transform, "LeftAccent", new Vector2(-925, 0), new Vector2(5, 820),
                new Color(0.05f, 0.58f, 0.76f, 0.65f));
            AddRect(currentScreen.transform, "RightAccent", new Vector2(925, 0), new Vector2(5, 820),
                new Color(0.05f, 0.58f, 0.76f, 0.65f));
            AddText(currentScreen.transform, "SA  /  MOBILE PROTOTYPE", 16,
                new Vector2(-690, 465), new Vector2(420, 35));
            AddText(currentScreen.transform, "BUILD  0.1  •  PRE-ALPHA", 16,
                new Vector2(690, 465), new Vector2(420, 35));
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

        private InputField AddInputField(Transform parent, string placeholder, Vector2 position, Vector2 dimensions)
        {
            var go = new GameObject("Input_" + placeholder);
            go.transform.SetParent(parent, false);
            var rect = go.AddComponent<RectTransform>();
            rect.sizeDelta = dimensions;
            rect.anchoredPosition = position;
            var image = go.AddComponent<Image>();
            image.color = new Color(0.10f, 0.15f, 0.22f, 1f);
            var input = go.AddComponent<InputField>();

            var textObject = new GameObject("Text");
            textObject.transform.SetParent(go.transform, false);
            var textRect = textObject.AddComponent<RectTransform>();
            textRect.anchorMin = Vector2.zero;
            textRect.anchorMax = Vector2.one;
            textRect.offsetMin = new Vector2(18, 8);
            textRect.offsetMax = new Vector2(-18, -8);
            var text = textObject.AddComponent<Text>();
            text.font = uiFont != null ? uiFont : Resources.GetBuiltinResource<Font>("Arial.ttf");
            text.fontSize = 26;
            text.color = Color.white;
            text.alignment = TextAnchor.MiddleLeft;

            var placeholderObject = new GameObject("Placeholder");
            placeholderObject.transform.SetParent(go.transform, false);
            var placeholderRect = placeholderObject.AddComponent<RectTransform>();
            placeholderRect.anchorMin = Vector2.zero;
            placeholderRect.anchorMax = Vector2.one;
            placeholderRect.offsetMin = new Vector2(18, 8);
            placeholderRect.offsetMax = new Vector2(-18, -8);
            var placeholderText = placeholderObject.AddComponent<Text>();
            placeholderText.font = text.font;
            placeholderText.fontSize = 24;
            placeholderText.fontStyle = FontStyle.Italic;
            placeholderText.color = new Color(0.65f, 0.70f, 0.76f, 1f);
            placeholderText.text = placeholder;
            placeholderText.alignment = TextAnchor.MiddleLeft;

            input.textComponent = text;
            input.placeholder = placeholderText;
            input.targetGraphic = image;
            input.characterLimit = 16;
            return input;
        }

        private void AddRect(Transform parent, string objectName, Vector2 position, Vector2 dimensions, Color color)
        {
            var go = new GameObject(objectName);
            go.transform.SetParent(parent, false);
            var rect = go.AddComponent<RectTransform>();
            rect.sizeDelta = dimensions;
            rect.anchoredPosition = position;
            var image = go.AddComponent<Image>();
            image.color = color;
            image.raycastTarget = false;
        }

        private void AddButton(Transform parent, string label, Vector2 position, UnityAction action, float width = 560f)
        {
            var go = new GameObject("Button_" + label);
            go.transform.SetParent(parent, false);
            var rect = go.AddComponent<RectTransform>();
            rect.sizeDelta = new Vector2(width, 84);
            rect.anchoredPosition = position;
            var image = go.AddComponent<Image>();
            image.color = new Color(0.035f, 0.36f, 0.49f, 1f);
            var button = go.AddComponent<Button>();
            button.targetGraphic = image;
            var tint = button.colors;
            tint.normalColor = Color.white;
            tint.highlightedColor = new Color(0.72f, 0.96f, 1f, 1f);
            tint.pressedColor = new Color(0.48f, 0.82f, 0.92f, 1f);
            tint.selectedColor = new Color(0.85f, 0.98f, 1f, 1f);
            tint.fadeDuration = 0.12f;
            button.colors = tint;
            button.onClick.AddListener(action);

            AddRect(go.transform, "AccentEdge", new Vector2(-width * 0.5f + 3f, 0), new Vector2(6, 84),
                new Color(0.16f, 0.88f, 1f, 1f));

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
            text.fontSize = 28;
            text.fontStyle = FontStyle.Bold;
            text.alignment = TextAnchor.MiddleCenter;
            text.color = Color.white;
        }
    }
}