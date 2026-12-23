using UnityEngine;

/// <summary>
/// Safe movement/look input for the arena challenge prototype.
/// Left half: virtual movement joystick. Right half: camera-look swipe.
/// Two lower-right touch zones: jump and interact.
/// No combat or weapon input is included.
/// </summary>
public class MobileArenaInput : MonoBehaviour
{
    [Header("Touch tuning")]
    [Range(0.05f, 0.5f)] public float joystickRadius = 0.18f;
    public float lookSensitivity = 0.12f;
    public float maxLookDelta = 18f;

    [Header("Desktop preview")]
    public bool enableDesktopFallback = true;

    public Vector2 Move { get; private set; }
    public Vector2 Look { get; private set; }
    public bool JumpPressed { get; private set; }
    public bool InteractPressed { get; private set; }

    private int moveFinger = -1;
    private int lookFinger = -1;
    private Vector2 moveOrigin;

    private void Update()
    {
        Move = Vector2.zero;
        Look = Vector2.zero;
        JumpPressed = false;
        InteractPressed = false;

        ReadTouches();

        if (enableDesktopFallback)
            ReadDesktopFallback();
    }

    private void ReadTouches()
    {
        float w = Screen.width;
        float h = Screen.height;

        for (int i = 0; i < Input.touchCount; i++)
        {
            Touch t = Input.GetTouch(i);

            if (t.phase == TouchPhase.Began)
            {
                if (t.position.x < w * 0.48f && moveFinger == -1)
                {
                    moveFinger = t.fingerId;
                    moveOrigin = t.position;
                }
                else if (t.position.x >= w * 0.48f && lookFinger == -1)
                {
                    // Reserve the lower-right corner for two simple action zones.
                    if (t.position.y < h * 0.30f && t.position.x > w * 0.72f)
                    {
                        if (t.position.x > w * 0.86f) InteractPressed = true;
                        else JumpPressed = true;
                    }
                    else
                    {
                        lookFinger = t.fingerId;
                    }
                }
            }

            if (t.fingerId == moveFinger)
            {
                Vector2 delta = (t.position - moveOrigin) / Mathf.Max(1f, h * joystickRadius);
                Move = Vector2.ClampMagnitude(delta, 1f);
                if (t.phase == TouchPhase.Ended || t.phase == TouchPhase.Canceled)
                    moveFinger = -1;
            }
            else if (t.fingerId == lookFinger)
            {
                if (t.phase == TouchPhase.Moved)
                {
                    Vector2 delta = t.deltaPosition * lookSensitivity;
                    Look = Vector2.ClampMagnitude(delta, maxLookDelta);
                }
                if (t.phase == TouchPhase.Ended || t.phase == TouchPhase.Canceled)
                    lookFinger = -1;
            }
        }
    }

    private void ReadDesktopFallback()
    {
        Vector2 keyboard = new Vector2(
            (Input.GetKey(KeyCode.D) ? 1f : 0f) - (Input.GetKey(KeyCode.A) ? 1f : 0f),
            (Input.GetKey(KeyCode.W) ? 1f : 0f) - (Input.GetKey(KeyCode.S) ? 1f : 0f));
        if (keyboard.sqrMagnitude > 0f) Move = Vector2.ClampMagnitude(Move + keyboard, 1f);

        if (Input.GetMouseButton(0))
            Look += new Vector2(Input.GetAxis("Mouse X"), Input.GetAxis("Mouse Y")) * 2f;

        if (Input.GetKeyDown(KeyCode.Space)) JumpPressed = true;
        if (Input.GetKeyDown(KeyCode.E)) InteractPressed = true;
    }
}
