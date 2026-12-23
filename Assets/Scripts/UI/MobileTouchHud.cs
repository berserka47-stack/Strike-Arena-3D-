using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Visual guide for the existing touch zones in MobileArenaInput.
/// Decorative only: every graphic ignores raycasts so touches still reach input.
/// </summary>
public sealed class MobileTouchHud : MonoBehaviour
{
    [SerializeField] private bool showControls = true;
    private Canvas canvas;

    private void Awake()
    {
        if (!showControls) return;

        var root = new GameObject("MobileTouchHUD");
        canvas = root.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = 20;

        var scaler = root.AddComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920f, 1080f);
        scaler.matchWidthOrHeight = 0.5f;
        root.AddComponent<GraphicRaycaster>();

        AddRing(root.transform, "MovementZone", new Vector2(0.16f, 0.19f),
            new Vector2(210f, 210f), new Color(0.12f, 0.72f, 0.88f, 0.18f),
            new Color(0.22f, 0.86f, 1f, 0.75f));
        AddRing(root.transform, "MovementKnobHint", new Vector2(0.16f, 0.19f),
            new Vector2(82f, 82f), new Color(0.22f, 0.86f, 1f, 0.22f),
            new Color(0.35f, 0.9f, 1f, 0.7f));

        AddAction(root.transform, "JUMP", new Vector2(0.79f, 0.14f));
        AddAction(root.transform, "USE", new Vector2(0.93f, 0.14f));
        AddLabel(root.transform, "MOVE", new Vector2(0.16f, 0.045f), new Vector2(180f, 34f));
        AddLabel(root.transform, "DRAG TO LOOK", new Vector2(0.72f, 0.48f), new Vector2(300f, 38f));
    }

    private void AddRing(Transform parent, string objectName, Vector2 anchor,
        Vector2 size, Color fill, Color outline)
    {
        var go = new GameObject(objectName);
        go.transform.SetParent(parent, false);
        var rect = go.AddComponent<RectTransform>();
        rect.anchorMin = anchor;
        rect.anchorMax = anchor;
        rect.sizeDelta = size;
        rect.anchoredPosition = Vector2.zero;
        var image = go.AddComponent<Image>();
        image.sprite = Resources.GetBuiltinResource<Sprite>("UI/Skin/Knob.psd");
        image.type = Image.Type.Sliced;
        image.color = fill;
        image.raycastTarget = false;
        var outlineEffect = go.AddComponent<Outline>();
        outlineEffect.effectColor = outline;
        outlineEffect.effectDistance = new Vector2(2f, 2f);
        outlineEffect.useGraphicAlpha = true;
    }

    private void AddAction(Transform parent, string label, Vector2 anchor)
    {
        var go = new GameObject("TouchHint_" + label);
        go.transform.SetParent(parent, false);
        var rect = go.AddComponent<RectTransform>();
        rect.anchorMin = anchor;
        rect.anchorMax = anchor;
        rect.sizeDelta = new Vector2(112f, 112f);
        rect.anchoredPosition = Vector2.zero;
        var image = go.AddComponent<Image>();
        image.color = new Color(0.04f, 0.42f, 0.58f, 0.34f);
        image.raycastTarget = false;
        var outline = go.AddComponent<Outline>();
        outline.effectColor = new Color(0.2f, 0.82f, 1f, 0.85f);
        outline.effectDistance = new Vector2(2f, 2f);

        var labelObject = new GameObject("Label");
        labelObject.transform.SetParent(go.transform, false);
        var labelRect = labelObject.AddComponent<RectTransform>();
        labelRect.anchorMin = Vector2.zero;
        labelRect.anchorMax = Vector2.one;
        labelRect.offsetMin = Vector2.zero;
        labelRect.offsetMax = Vector2.zero;
        var text = labelObject.AddComponent<Text>();
        text.text = label;
        text.font = Resources.GetBuiltinResource<Font>("Arial.ttf");
        text.fontSize = 20;
        text.fontStyle = FontStyle.Bold;
        text.alignment = TextAnchor.MiddleCenter;
        text.color = Color.white;
        text.raycastTarget = false;
    }

    private void AddLabel(Transform parent, string value, Vector2 anchor, Vector2 size)
    {
        var go = new GameObject("TouchHint_" + value.Replace(" ", ""));
        go.transform.SetParent(parent, false);
        var rect = go.AddComponent<RectTransform>();
        rect.anchorMin = anchor;
        rect.anchorMax = anchor;
        rect.sizeDelta = size;
        rect.anchoredPosition = Vector2.zero;
        var text = go.AddComponent<Text>();
        text.text = value;
        text.font = Resources.GetBuiltinResource<Font>("Arial.ttf");
        text.fontSize = 18;
        text.alignment = TextAnchor.MiddleCenter;
        text.color = new Color(0.75f, 0.92f, 1f, 0.72f);
        text.raycastTarget = false;
    }
}
