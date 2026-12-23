using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Events;
using Unity.Netcode;
using StrikeArena.UI;

/// <summary>
/// Connects the existing mobile input and first-person controller for peaceful
/// village exploration. This contains no combat or weapon functionality.
/// </summary>
public sealed class VillageExploreSession : MonoBehaviour
{
    private Camera sceneCamera;
    private Transform playerRoot;
    private Canvas exitCanvas;
    private MainMenuController menu;
    private Vector3 menuCameraPosition;
    private Quaternion menuCameraRotation;
    private bool exploring;
    private bool usingNetworkPlayer;

    public void EnterVillage()
    {
        if (exploring) return;
        sceneCamera = Camera.main;
        if (sceneCamera == null) return;

        menu = FindObjectOfType<MainMenuController>();
        menuCameraPosition = sceneCamera.transform.position;
        menuCameraRotation = sceneCamera.transform.rotation;

        var orbit = sceneCamera.GetComponent<StrikeArena.Environment.ArenaBackdropOrbit>();
        if (orbit != null) Destroy(orbit);

        var network = NetworkManager.Singleton;
        usingNetworkPlayer = network != null && network.IsListening &&
            network.IsClient && network.LocalClient != null &&
            network.LocalClient.PlayerObject != null;

        if (usingNetworkPlayer)
        {
            playerRoot = network.LocalClient.PlayerObject.transform;
        }
        else
        {
            playerRoot = new GameObject("VillageExplorerPlayer").transform;
            playerRoot.position = new Vector3(0f, 0f, -18f);
            playerRoot.rotation = Quaternion.identity;
            var character = playerRoot.gameObject.AddComponent<CharacterController>();
            character.height = 1.8f;
            character.radius = 0.34f;
            character.center = new Vector3(0f, 0.9f, 0f);
            character.stepOffset = 0.3f;
            character.slopeLimit = 45f;
        }

        sceneCamera.transform.SetParent(playerRoot, false);
        sceneCamera.transform.localPosition = new Vector3(0f, 1.62f, 0f);
        sceneCamera.transform.localRotation = Quaternion.identity;

        var input = sceneCamera.GetComponent<MobileArenaInput>();
        if (input == null) input = sceneCamera.gameObject.AddComponent<MobileArenaInput>();
        var controller = playerRoot.GetComponent<FirstPersonExploreController>();
        if (controller == null)
            controller = playerRoot.gameObject.AddComponent<FirstPersonExploreController>();
        controller.Initialize(input, sceneCamera.transform);

        if (menu != null) menu.SetMenuVisible(false);
        BuildExitButton();
        exploring = true;
    }

    public void ExitVillage()
    {
        if (!exploring) return;
        if (sceneCamera != null)
        {
            sceneCamera.transform.SetParent(null, true);
            sceneCamera.transform.SetPositionAndRotation(menuCameraPosition, menuCameraRotation);
            if (sceneCamera.GetComponent<StrikeArena.Environment.ArenaBackdropOrbit>() == null)
                sceneCamera.gameObject.AddComponent<StrikeArena.Environment.ArenaBackdropOrbit>();
        }

        if (playerRoot != null && !usingNetworkPlayer) Destroy(playerRoot.gameObject);
        usingNetworkPlayer = false;
        if (exitCanvas != null) Destroy(exitCanvas.gameObject);
        if (menu != null) menu.SetMenuVisible(true);
        exploring = false;
    }

    private void BuildExitButton()
    {
        var go = new GameObject("ExploreExitCanvas");
        exitCanvas = go.AddComponent<Canvas>();
        exitCanvas.renderMode = RenderMode.ScreenSpaceOverlay;
        var scaler = go.AddComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920, 1080);
        go.AddComponent<GraphicRaycaster>();

        var buttonObject = new GameObject("BackToMenu");
        buttonObject.transform.SetParent(exitCanvas.transform, false);
        var rect = buttonObject.AddComponent<RectTransform>();
        rect.anchorMin = new Vector2(0.02f, 0.90f);
        rect.anchorMax = new Vector2(0.22f, 0.98f);
        rect.offsetMin = Vector2.zero;
        rect.offsetMax = Vector2.zero;
        var image = buttonObject.AddComponent<Image>();
        image.color = new Color(0.025f, 0.38f, 0.52f, 0.92f);
        var button = buttonObject.AddComponent<Button>();
        button.targetGraphic = image;
        button.onClick.AddListener(ExitVillage);

        var labelObject = new GameObject("Label");
        labelObject.transform.SetParent(buttonObject.transform, false);
        var labelRect = labelObject.AddComponent<RectTransform>();
        labelRect.anchorMin = Vector2.zero;
        labelRect.anchorMax = Vector2.one;
        labelRect.offsetMin = Vector2.zero;
        labelRect.offsetMax = Vector2.zero;
        var label = labelObject.AddComponent<Text>();
        label.font = Resources.GetBuiltinResource<Font>("Arial.ttf");
        label.text = "BACK TO MENU";
        label.fontSize = 25;
        label.fontStyle = FontStyle.Bold;
        label.alignment = TextAnchor.MiddleCenter;
        label.color = Color.white;
    }
}
