using UnityEngine;
using UnityEngine.EventSystems;

public class LastZoneTouchControls : MonoBehaviour, IPointerDownHandler, IDragHandler, IPointerUpHandler
{
    public static Vector2 MoveInput { get; private set; }
    public static bool JumpPressed { get; private set; }

    [SerializeField] private bool lookArea;
    [SerializeField] private RectTransform joystickArea;
    [SerializeField] private RectTransform joystickKnob;
    private int activePointer = int.MinValue;
    private static Vector2 lookDelta;

    public static void Create(Canvas canvas)
    {
        if (!Application.isMobilePlatform || canvas == null) return;

        if (Object.FindObjectOfType<EventSystem>() == null)
        {
            var eventSystem = new GameObject("EventSystem");
            eventSystem.AddComponent<EventSystem>();
            eventSystem.AddComponent<StandaloneInputModule>();
        }

        var lookObject = new GameObject("Touch Camera Area", typeof(RectTransform), typeof(UnityEngine.UI.Image));
        lookObject.transform.SetParent(canvas.transform, false);
        var lookRect = lookObject.GetComponent<RectTransform>();
        lookRect.anchorMin = new Vector2(0.48f, 0f);
        lookRect.anchorMax = new Vector2(1f, 1f);
        lookRect.offsetMin = Vector2.zero;
        lookRect.offsetMax = Vector2.zero;
        var lookImage = lookObject.GetComponent<UnityEngine.UI.Image>();
        lookImage.color = new Color(1f, 1f, 1f, 0.001f);
        lookImage.raycastTarget = true;
        var lookControl = lookObject.AddComponent<LastZoneTouchControls>();
        lookControl.lookArea = true;

        var stickObject = new GameObject("Movement Joystick", typeof(RectTransform), typeof(UnityEngine.UI.Image));
        stickObject.transform.SetParent(canvas.transform, false);
        var stickRect = stickObject.GetComponent<RectTransform>();
        stickRect.anchorMin = new Vector2(0f, 0f);
        stickRect.anchorMax = new Vector2(0f, 0f);
        stickRect.pivot = new Vector2(0.5f, 0.5f);
        stickRect.anchoredPosition = new Vector2(150f, 145f);
        stickRect.sizeDelta = new Vector2(150f, 150f);
        stickObject.GetComponent<UnityEngine.UI.Image>().color = new Color(0.12f, 0.16f, 0.2f, 0.38f);

        var knobObject = new GameObject("Joystick Knob", typeof(RectTransform), typeof(UnityEngine.UI.Image));
        knobObject.transform.SetParent(stickObject.transform, false);
        var knobRect = knobObject.GetComponent<RectTransform>();
        knobRect.anchorMin = new Vector2(0.5f, 0.5f);
        knobRect.anchorMax = new Vector2(0.5f, 0.5f);
        knobRect.pivot = new Vector2(0.5f, 0.5f);
        knobRect.sizeDelta = new Vector2(62f, 62f);
        knobObject.GetComponent<UnityEngine.UI.Image>().color = new Color(0.8f, 0.9f, 1f, 0.72f);

        var stickControl = stickObject.AddComponent<LastZoneTouchControls>();
        stickControl.joystickArea = stickRect;
        stickControl.joystickKnob = knobRect;

        var jumpObject = new GameObject("Jump Button", typeof(RectTransform), typeof(UnityEngine.UI.Image), typeof(UnityEngine.UI.Button));
        jumpObject.transform.SetParent(canvas.transform, false);
        var jumpRect = jumpObject.GetComponent<RectTransform>();
        jumpRect.anchorMin = new Vector2(1f, 0f);
        jumpRect.anchorMax = new Vector2(1f, 0f);
        jumpRect.pivot = new Vector2(1f, 0f);
        jumpRect.anchoredPosition = new Vector2(-34f, 38f);
        jumpRect.sizeDelta = new Vector2(112f, 112f);
        jumpObject.GetComponent<UnityEngine.UI.Image>().color = new Color(0.12f, 0.48f, 0.82f, 0.82f);
        jumpObject.GetComponent<UnityEngine.UI.Button>().onClick.AddListener(() => JumpPressed = true);

        var labelObject = new GameObject("Label", typeof(RectTransform), typeof(UnityEngine.UI.Text));
        labelObject.transform.SetParent(jumpObject.transform, false);
        var label = labelObject.GetComponent<UnityEngine.UI.Text>();
        label.text = "JUMP";
        label.alignment = TextAnchor.MiddleCenter;
        label.font = Resources.GetBuiltinResource<Font>("Arial.ttf");
        label.fontSize = 22;
        label.color = Color.white;
        label.raycastTarget = false;
        var labelRect = label.rectTransform;
        labelRect.anchorMin = Vector2.zero;
        labelRect.anchorMax = Vector2.one;
        labelRect.offsetMin = Vector2.zero;
        labelRect.offsetMax = Vector2.zero;
    }

    public static bool ConsumeJump()
    {
        bool pressed = JumpPressed;
        JumpPressed = false;
        return pressed;
    }

    public static Vector2 ConsumeLookDelta()
    {
        Vector2 value = lookDelta;
        lookDelta = Vector2.zero;
        return value;
    }

    public void OnPointerDown(PointerEventData eventData)
    {
        activePointer = eventData.pointerId;
        UpdatePointer(eventData);
    }

    public void OnDrag(PointerEventData eventData)
    {
        if (eventData.pointerId != activePointer) return;
        UpdatePointer(eventData);
    }

    public void OnPointerUp(PointerEventData eventData)
    {
        if (eventData.pointerId != activePointer) return;
        activePointer = int.MinValue;
        if (lookArea)
        {
            return;
        }

        MoveInput = Vector2.zero;
        if (joystickKnob != null) joystickKnob.anchoredPosition = Vector2.zero;
    }

    private void UpdatePointer(PointerEventData eventData)
    {
        if (lookArea)
        {
            lookDelta += eventData.delta;
            return;
        }

        if (joystickArea == null || joystickKnob == null) return;
        if (!RectTransformUtility.ScreenPointToLocalPointInRectangle(
            joystickArea, eventData.position, eventData.pressEventCamera, out Vector2 localPoint))
            return;

        float radius = joystickArea.rect.width * 0.5f;
        if (radius <= 0f) return;
        Vector2 value = Vector2.ClampMagnitude(localPoint / radius, 1f);
        MoveInput = value;
        joystickKnob.anchoredPosition = value * radius * 0.62f;
    }
}
