using UnityEngine;
using UnityEngine.EventSystems;

public class VirtualJoystick : MonoBehaviour,
    IPointerDownHandler,
    IDragHandler,
    IPointerUpHandler
{
    [Header("Joystick References")]

    [SerializeField]
    private RectTransform background;

    [SerializeField]
    private RectTransform handle;

    [Header("Joystick Settings")]

    [SerializeField]
    private float handleRange = 0.6f;

    [SerializeField]
    [Range(0f, 0.5f)]
    private float deadZone = 0.1f;

    private Vector2 inputDirection;

    private bool isHeld;
    private int activePointerId;

    public Vector2 Direction => inputDirection;

    public float Horizontal => inputDirection.x;

    public float Vertical => inputDirection.y;

    public bool IsHeld => isHeld;

    public void OnPointerDown(
        PointerEventData eventData)
    {
        if (Time.timeScale == 0f || isHeld)
            return;

        isHeld = true;
        activePointerId = eventData.pointerId;

        UpdateJoystick(eventData);
    }

    public void OnDrag(
        PointerEventData eventData)
    {
        if (!isHeld)
            return;

        if (eventData.pointerId != activePointerId)
            return;

        if (Time.timeScale == 0f)
        {
            ResetJoystick();
            return;
        }

        UpdateJoystick(eventData);
    }

    public void OnPointerUp(
        PointerEventData eventData)
    {
        if (!isHeld)
            return;

        if (eventData.pointerId != activePointerId)
            return;

        ResetJoystick();
    }

    private void UpdateJoystick(
        PointerEventData eventData)
    {
        if (background == null || handle == null)
            return;

        Vector2 localPoint;

        bool success =
            RectTransformUtility
            .ScreenPointToLocalPointInRectangle(
                background,
                eventData.position,
                eventData.pressEventCamera,
                out localPoint
            );

        if (!success)
            return;

        float radius = Mathf.Min(
            background.rect.width,
            background.rect.height
        ) * 0.5f;

        if (radius <= 0f)
            return;

        Vector2 rawInput =
            Vector2.ClampMagnitude(
                localPoint / radius, 1f
            );

        if (rawInput.magnitude < deadZone)
        {
            inputDirection = Vector2.zero;
        }
        else
        {
            inputDirection = rawInput;
        }

        handle.anchoredPosition =
            rawInput * radius * handleRange;
    }

    public void ResetJoystick()
    {
        isHeld = false;

        inputDirection = Vector2.zero;

        if (handle != null)
        {
            handle.anchoredPosition =
                Vector2.zero;
        }
    }

    private void OnDisable()
    {
        ResetJoystick();
    }

    private void OnApplicationFocus(bool hasFocus)
    {
        if (!hasFocus)
        {
            ResetJoystick();
        }
    }

    private void OnApplicationPause(bool paused)
    {
        if (paused)
        {
            ResetJoystick();
        }
    }
}
