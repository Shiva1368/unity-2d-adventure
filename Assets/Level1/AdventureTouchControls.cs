using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using TMPro;

public static class AdventureTouchInput
{
    public static float Horizontal { get; set; }
    public static bool JumpPressed { get; private set; }
    public static void PressJump() { JumpPressed = true; }
    public static bool ConsumeJump() { bool value = JumpPressed; JumpPressed = false; return value; }
    public static void Reset() { Horizontal = 0f; JumpPressed = false; }
}

public sealed class AdventureTouchButton : MonoBehaviour, IPointerDownHandler, IPointerUpHandler, IPointerExitHandler
{
    public enum ActionType { Left, Right, Jump }
    public ActionType action;
    public void OnPointerDown(PointerEventData eventData)
    {
        if (action == ActionType.Left) AdventureTouchInput.Horizontal = -1f;
        else if (action == ActionType.Right) AdventureTouchInput.Horizontal = 1f;
        else AdventureTouchInput.PressJump();
    }
    public void OnPointerUp(PointerEventData eventData) { Release(); }
    public void OnPointerExit(PointerEventData eventData) { Release(); }
    private void Release()
    {
        if (action != ActionType.Jump && Mathf.Abs(AdventureTouchInput.Horizontal) > 0.5f)
            AdventureTouchInput.Horizontal = 0f;
    }
}

public static class AdventureTouchUI
{
    public static void Create()
    {
        if (!Application.isMobilePlatform && !Input.touchSupported) return;
        if (Object.FindObjectOfType<AdventureTouchButton>() != null) return;

        if (Object.FindObjectOfType<EventSystem>() == null)
        {
            var events = new GameObject("Adventure EventSystem");
            events.AddComponent<EventSystem>();
            events.AddComponent<StandaloneInputModule>();
        }

        var canvasObject = new GameObject("Adventure Touch Controls", typeof(RectTransform), typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
        var canvas = canvasObject.GetComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        var scaler = canvasObject.GetComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920, 1080);
        scaler.matchWidthOrHeight = 0.5f;

        CreateButton(canvasObject.transform, "LEFT", AdventureTouchButton.ActionType.Left, new Vector2(0.08f, 0.14f));
        CreateButton(canvasObject.transform, "RIGHT", AdventureTouchButton.ActionType.Right, new Vector2(0.20f, 0.14f));
        CreateButton(canvasObject.transform, "JUMP", AdventureTouchButton.ActionType.Jump, new Vector2(0.90f, 0.16f));
    }

    private static void CreateButton(Transform parent, string label, AdventureTouchButton.ActionType action, Vector2 anchor)
    {
        var go = new GameObject(label + " Touch", typeof(RectTransform), typeof(Image), typeof(AdventureTouchButton));
        go.transform.SetParent(parent, false);
        var rect = go.GetComponent<RectTransform>();
        rect.anchorMin = anchor;
        rect.anchorMax = anchor;
        rect.pivot = new Vector2(0.5f, 0.5f);
        rect.sizeDelta = new Vector2(150, 150);
        var image = go.GetComponent<Image>();
        image.color = new Color(0.08f, 0.12f, 0.16f, 0.62f);
        var button = go.GetComponent<AdventureTouchButton>();
        button.action = action;

        var textObject = new GameObject("Label", typeof(RectTransform), typeof(TextMeshProUGUI));
        textObject.transform.SetParent(go.transform, false);
        var textRect = textObject.GetComponent<RectTransform>();
        textRect.anchorMin = Vector2.zero; textRect.anchorMax = Vector2.one;
        textRect.offsetMin = Vector2.zero; textRect.offsetMax = Vector2.zero;
        var text = textObject.GetComponent<TextMeshProUGUI>();
        text.text = label;
        text.alignment = TextAlignmentOptions.Center;
        text.fontSize = 34;
        text.fontStyle = FontStyles.Bold;
        text.color = Color.white;
        text.raycastTarget = false;
    }
}
