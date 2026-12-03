using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.Controls;
using UnityEngine.InputSystem.EnhancedTouch;
using EnhancedTouch = UnityEngine.InputSystem.EnhancedTouch.Touch;

// One backend for gameplay and IMGUI. Poll devices without allocating actions or
// touch arrays; EnhancedTouch preserves short contacts and stable contact IDs.
public static class GameInput
{
    private static bool ownsTouchSupport;
    private static int movementFrame = -1;
    private static Vector2 movement;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void Reset()
    {
        if (ownsTouchSupport) EnhancedTouchSupport.Disable();
        ownsTouchSupport = false;
        movementFrame = -1;
        movement = Vector2.zero;
    }

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    private static void Initialize()
    {
        if (ownsTouchSupport) return;
        EnhancedTouchSupport.Enable();
        ownsTouchSupport = true;
    }

    public static bool GetKey(Key key) => Keyboard.current != null && Keyboard.current[key].isPressed;
    public static bool GetKeyDown(Key key) => Keyboard.current != null && Keyboard.current[key].wasPressedThisFrame;
    private static ButtonControl MouseButton(int button)
    {
        var mouse = Mouse.current;
        if (mouse == null) return null;
        return button == 0 ? mouse.leftButton : button == 1 ? mouse.rightButton : button == 2 ? mouse.middleButton : null;
    }
    public static bool GetMouseButton(int button) => MouseButton(button)?.isPressed == true;
    public static bool GetMouseButtonDown(int button) => MouseButton(button)?.wasPressedThisFrame == true;
    public static bool GetMouseButtonUp(int button) => MouseButton(button)?.wasReleasedThisFrame == true;
    public static Vector2 mousePosition => Mouse.current?.position.ReadValue() ?? Vector2.zero;
    // Match the existing Input Manager's 0.1 mouse sensitivity. Delta is already
    // displacement for this frame; it must not be multiplied by deltaTime.
    public static Vector2 MouseDelta => (Mouse.current?.delta.ReadValue() ?? Vector2.zero) * .1f;
    public static Vector2 Movement
    {
        get
        {
            if (movementFrame == Time.frameCount) return movement;
            movementFrame = Time.frameCount;
            Vector2 target = new Vector2(
                (GetKey(Key.D) || GetKey(Key.RightArrow) ? 1 : 0) - (GetKey(Key.A) || GetKey(Key.LeftArrow) ? 1 : 0),
                (GetKey(Key.W) || GetKey(Key.UpArrow) ? 1 : 0) - (GetKey(Key.S) || GetKey(Key.DownArrow) ? 1 : 0));
            // Preserve the old axes' snap, sensitivity and gravity (3 units/s).
            movement.x = SmoothAxis(movement.x, target.x);
            movement.y = SmoothAxis(movement.y, target.y);
            return movement;
        }
    }
    private static float SmoothAxis(float value, float target)
    {
        if (!Application.isFocused || Keyboard.current == null) return 0;
        if (target * value < 0) value = 0;
        return Mathf.MoveTowards(value, target, 3f * Time.unscaledDeltaTime);
    }
    public static int touchCount => EnhancedTouchSupport.enabled ? EnhancedTouch.activeTouches.Count : 0;
    public static TouchSample GetTouch(int index) => new TouchSample(EnhancedTouch.activeTouches[index]);

    public readonly struct TouchSample
    {
        public readonly int fingerId;
        public readonly Vector2 position, deltaPosition;
        public readonly UnityEngine.TouchPhase phase;
        public TouchSample(EnhancedTouch touch)
        {
            fingerId = touch.touchId;
            position = touch.screenPosition;
            deltaPosition = touch.delta;
            switch (touch.phase)
            {
                case UnityEngine.InputSystem.TouchPhase.Began: phase = UnityEngine.TouchPhase.Began; break;
                case UnityEngine.InputSystem.TouchPhase.Moved: phase = UnityEngine.TouchPhase.Moved; break;
                case UnityEngine.InputSystem.TouchPhase.Stationary: phase = UnityEngine.TouchPhase.Stationary; break;
                case UnityEngine.InputSystem.TouchPhase.Ended: phase = UnityEngine.TouchPhase.Ended; break;
                default: phase = UnityEngine.TouchPhase.Canceled; break;
            }
        }
    }
}
