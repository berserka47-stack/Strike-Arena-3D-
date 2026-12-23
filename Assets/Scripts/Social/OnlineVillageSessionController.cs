using System;
using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.UI;
using Unity.Services.Core;
using Unity.Services.Authentication;
using Unity.Services.Multiplayer;

/// <summary>
/// Real Unity Multiplayer Services room creation and join-code invitations
/// for peaceful shared village exploration. No combat or weapon systems.
/// </summary>
public sealed class OnlineVillageSessionController : MonoBehaviour
{
    private Canvas canvas;
    private GameObject panel;
    private InputField codeInput;
    private Text status;
    private Text codeLabel;
    private Text playersLabel;
    private ISession activeSession;
    private bool busy;
    private bool servicesReady;

    public void Open()
    {
        if (canvas == null) BuildUi();
        canvas.enabled = true;
        RefreshRoomInfo();
    }

    public void Close()
    {
        if (canvas != null) canvas.enabled = false;
    }

    private void BuildUi()
    {
        var root = new GameObject("OnlineVillageSessionCanvas");
        canvas = root.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = 50;
        var scaler = root.AddComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920, 1080);
        root.AddComponent<GraphicRaycaster>();

        panel = new GameObject("OnlineVillageSessionPanel");
        panel.transform.SetParent(canvas.transform, false);
        var pr = panel.AddComponent<RectTransform>();
        pr.anchorMin = Vector2.zero; pr.anchorMax = Vector2.one;
        pr.offsetMin = Vector2.zero; pr.offsetMax = Vector2.zero;
        panel.AddComponent<Image>().color = new Color(0.018f, 0.035f, 0.07f, 0.98f);

        AddText("PLAY TOGETHER", 56, new Vector2(0, 390), new Vector2(1000, 90));
        AddText("Create a private room and share its code with friends.", 24,
            new Vector2(0, 305), new Vector2(1200, 55));
        AddButton("CREATE 1V1 ROOM", new Vector2(0, 205), () => CreateRoom(2));
        AddButton("CREATE 4V4 ROOM", new Vector2(0, 105), () => CreateRoom(8));
        AddText("JOIN CODE", 22, new Vector2(0, 5), new Vector2(500, 45));
        codeInput = AddInput("Friend's room code", new Vector2(0, -55));
        AddButton("JOIN FRIEND", new Vector2(0, -155), () => JoinRoom(codeInput.text));
        codeLabel = AddText("ROOM CODE: —", 28, new Vector2(0, -250), new Vector2(900, 55));
        playersLabel = AddText("PLAYERS: —", 22, new Vector2(0, -310), new Vector2(900, 45));
        status = AddText("Online service needs the Unity project to be linked.", 18,
            new Vector2(0, -365), new Vector2(1300, 45));
        AddButton("COPY CODE", new Vector2(-260, -445), CopyCode, new Vector2(420, 68));
        AddButton("LEAVE ROOM", new Vector2(260, -445), LeaveRoom, new Vector2(420, 68));
        AddButton("BACK", new Vector2(0, -525), Close, new Vector2(420, 64));
        canvas.enabled = false;
    }

    private async Task EnsureServices()
    {
        if (!servicesReady)
        {
            await UnityServices.InitializeAsync();
            servicesReady = true;
        }
        if (!AuthenticationService.Instance.IsSignedIn)
            await AuthenticationService.Instance.SignInAnonymouslyAsync();
    }

    private async void CreateRoom(int maxPlayers)
    {
        if (busy) return;
        busy = true;
        SetStatus("Connecting to online services...");
        try
        {
            await EnsureServices();
            if (activeSession != null) await activeSession.LeaveAsync();
            var options = new SessionOptions
            {
                MaxPlayers = maxPlayers,
                IsPrivate = true,
                Name = "Village Friends",
                Type = "village-party"
            }.WithRelayNetwork();
            activeSession = await MultiplayerService.Instance.CreateSessionAsync(options);
            HookSessionEvents();
            RefreshRoomInfo();
            SetStatus("Room created. Share the code with your friends.");
        }
        catch (Exception e)
        {
            SetStatus("Could not create room: " + e.Message);
            Debug.LogException(e);
        }
        finally { busy = false; }
    }

    private async void JoinRoom(string code)
    {
        if (busy) return;
        code = (code ?? "").Trim().ToUpperInvariant();
        if (string.IsNullOrEmpty(code)) { SetStatus("Enter your friend's room code."); return; }
        busy = true;
        SetStatus("Joining friend's room...");
        try
        {
            await EnsureServices();
            if (activeSession != null) await activeSession.LeaveAsync();
            activeSession = await MultiplayerService.Instance.JoinSessionByCodeAsync(
                code, new JoinSessionOptions { Type = "village-party" });
            HookSessionEvents();
            RefreshRoomInfo();
            SetStatus("Joined the room. You are connected to its online session.");
        }
        catch (Exception e)
        {
            SetStatus("Could not join room: " + e.Message);
            Debug.LogException(e);
        }
        finally { busy = false; }
    }

    private void HookSessionEvents()
    {
        if (activeSession == null) return;
        activeSession.Changed += RefreshRoomInfo;
        activeSession.PlayerJoined += OnPlayerJoined;
        activeSession.PlayerLeaving += OnPlayerLeaving;
    }

    private void OnPlayerJoined(string playerId)
    {
        SetStatus("A friend joined the room.");
        RefreshRoomInfo();
    }

    private void OnPlayerLeaving(string playerId)
    {
        SetStatus("A player is leaving the room.");
        RefreshRoomInfo();
    }

    private async void LeaveRoom()
    {
        if (busy || activeSession == null) return;
        busy = true;
        try
        {
            await activeSession.LeaveAsync();
            activeSession = null;
            RefreshRoomInfo();
            SetStatus("You left the room.");
        }
        catch (Exception e) { SetStatus("Could not leave room: " + e.Message); }
        finally { busy = false; }
    }

    private void CopyCode()
    {
        if (activeSession == null) { SetStatus("Create or join a room first."); return; }
        GUIUtility.systemCopyBuffer = activeSession.Code;
        SetStatus("Room code copied. Send it to your friend.");
    }

    private void RefreshRoomInfo()
    {
        if (activeSession == null)
        {
            if (codeLabel != null) codeLabel.text = "ROOM CODE: —";
            if (playersLabel != null) playersLabel.text = "PLAYERS: —";
            return;
        }
        if (codeLabel != null) codeLabel.text = "ROOM CODE: " + activeSession.Code;
        if (playersLabel != null)
        {
            string names = "";
            foreach (var player in activeSession.Players)
            {
                if (names.Length > 0) names += "  |  ";
                names += player.Id.Length > 7 ? player.Id.Substring(0, 7) : player.Id;
            }
            playersLabel.text = "PLAYERS: " + activeSession.PlayerCount + " / " +
                activeSession.MaxPlayers + "   " + names;
        }
    }

    private void SetStatus(string value)
    {
        if (status != null) status.text = value;
    }

    private Text AddText(string value, int size, Vector2 pos, Vector2 dimensions)
    {
        var go = new GameObject("Text");
        go.transform.SetParent(panel.transform, false);
        var rect = go.AddComponent<RectTransform>();
        rect.sizeDelta = dimensions; rect.anchoredPosition = pos;
        var text = go.AddComponent<Text>();
        text.font = Resources.GetBuiltinResource<Font>("Arial.ttf");
        text.text = value; text.fontSize = size;
        text.alignment = TextAnchor.MiddleCenter; text.color = Color.white;
        text.horizontalOverflow = HorizontalWrapMode.Wrap;
        return text;
    }

    private InputField AddInput(string placeholder, Vector2 pos)
    {
        var go = new GameObject("RoomCodeInput");
        go.transform.SetParent(panel.transform, false);
        var rect = go.AddComponent<RectTransform>();
        rect.sizeDelta = new Vector2(560, 70); rect.anchoredPosition = pos;
        go.AddComponent<Image>().color = new Color(0.11f, 0.15f, 0.23f);
        var input = go.AddComponent<InputField>();
        var textGo = new GameObject("Text");
        textGo.transform.SetParent(go.transform, false);
        var tr = textGo.AddComponent<RectTransform>();
        tr.anchorMin = Vector2.zero; tr.anchorMax = Vector2.one;
        tr.offsetMin = new Vector2(14, 6); tr.offsetMax = new Vector2(-14, -6);
        var text = textGo.AddComponent<Text>();
        text.font = Resources.GetBuiltinResource<Font>("Arial.ttf");
        text.fontSize = 26; text.color = Color.white;
        text.alignment = TextAnchor.MiddleCenter;
        input.textComponent = text; input.characterLimit = 12;
        var hintGo = new GameObject("Placeholder");
        hintGo.transform.SetParent(go.transform, false);
        var hr = hintGo.AddComponent<RectTransform>();
        hr.anchorMin = Vector2.zero; hr.anchorMax = Vector2.one;
        hr.offsetMin = new Vector2(14, 6); hr.offsetMax = new Vector2(-14, -6);
        var hint = hintGo.AddComponent<Text>();
        hint.font = text.font; hint.fontSize = 24;
        hint.color = new Color(0.65f, 0.72f, 0.82f);
        hint.alignment = TextAnchor.MiddleCenter; hint.text = placeholder;
        input.placeholder = hint;
        return input;
    }

    private void AddButton(string value, Vector2 pos, Action action, Vector2? size = null)
    {
        var go = new GameObject("Button_" + value);
        go.transform.SetParent(panel.transform, false);
        var rect = go.AddComponent<RectTransform>();
        rect.sizeDelta = size ?? new Vector2(560, 78); rect.anchoredPosition = pos;
        var image = go.AddComponent<Image>();
        image.color = new Color(0.035f, 0.48f, 0.68f);
        var button = go.AddComponent<Button>();
        button.targetGraphic = image;
        button.onClick.AddListener(() => action());
        var labelGo = new GameObject("Label");
        labelGo.transform.SetParent(go.transform, false);
        var lr = labelGo.AddComponent<RectTransform>();
        lr.anchorMin = Vector2.zero; lr.anchorMax = Vector2.one;
        lr.offsetMin = Vector2.zero; lr.offsetMax = Vector2.zero;
        var label = labelGo.AddComponent<Text>();
        label.font = Resources.GetBuiltinResource<Font>("Arial.ttf");
        label.text = value; label.fontSize = 25;
        label.fontStyle = FontStyle.Bold;
        label.alignment = TextAnchor.MiddleCenter; label.color = Color.white;
    }

    private void OnDestroy()
    {
        if (activeSession != null)
        {
            activeSession.Changed -= RefreshRoomInfo;
            activeSession.PlayerJoined -= OnPlayerJoined;
            activeSession.PlayerLeaving -= OnPlayerLeaving;
        }
    }
}
