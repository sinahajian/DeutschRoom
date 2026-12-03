using TouchPhase = UnityEngine.TouchPhase;
using UnityEngine.InputSystem;
using UnityEngine;

[DefaultExecutionOrder(-200)]
[RequireComponent(typeof(MobileControlsUI))]
public sealed class PlayerControls : MonoBehaviour
{
    public enum ControlMode { Automatic, KeyboardAndMouse, Touch }

    [SerializeField] private ControlMode controlMode;
    [SerializeField, Range(.02f, .5f)] private float touchLookSensitivity = .15f;

    private readonly TouchInputState touches = new TouchInputState();
    private MobileControlsUI overlay;
    private PlayerInteraction interaction;
    private PlayerAction queuedActions;
    private bool detectedTouch;
    private bool hasFocus = true;
    private bool suspended;
    private bool menuOpen;
    private RoomExperience experience;
    private bool mouseHeld;
    private bool desktopNameHeld;
    private Vector2 desktopNamePoint;
    private float desktopNameTravel;
    private bool practicePointerUnlocked;
    private Rect touchSafeArea;

    private int namingFinger=-1;
    private Vector2 namingPress;
    private float namingPressedAt;
    private bool EligibleNameTap(Vector2 at, TouchControlLayout layout) =>
        !layout.InteractButton.Contains(at) && !layout.PlaceButton.Contains(at) && !layout.RotateButton.Contains(at) &&
        !layout.HearButton.Contains(at) && !layout.PartButton.Contains(at) && !layout.StandUpButton.Contains(at) &&
        Vector2.Distance(at,layout.JoystickCenter)>layout.JoystickRadius*1.4f;
    public bool UsesTouch { get; private set; }
    public bool GameplayActive => !StartupLoadingScreen.IsVisible && hasFocus && !suspended && !menuOpen &&
        (experience == null || !experience.MapExpanded && !experience.ModalOpen) &&
        (UsesTouch || Cursor.lockState == CursorLockMode.Locked);
    public Vector2 Movement { get; private set; }
    public Vector2 LookDelta { get; private set; }
    public bool InteractPressed { get; private set; }
    public bool PlacePressed { get; private set; }
    public bool RotatePressed { get; private set; }
    public bool LowerPosturePressed { get; private set; }
    public bool RaisePosturePressed { get; private set; }
    public bool StandUpPressed { get; private set; }
    public Vector2 JoystickValue => touches.Movement;
    public static Rect ModeButtonRect => new Rect(16, 16, 190, 44);

    private void Awake()
    {
        interaction = GetComponent<PlayerInteraction>();
        overlay = GetComponent<MobileControlsUI>();
        overlay.Initialize(this);
        experience = GetComponent<RoomExperience>();
        if (experience == null) experience = gameObject.AddComponent<RoomExperience>();
        SetMenuOpen(true);
        ApplyMode();
    }

    public void SetMenuOpen(bool value)
    {
        menuOpen = value; ResetInput(); ApplyCursor();
        if (overlay != null) overlay.SetVisible(UsesTouch && !menuOpen && (experience == null || !experience.MapExpanded && !experience.ModalOpen));
    }

    private void Start()
    {
        ApplyCursor();
    }

    public void SetMode(ControlMode mode)
    {
        controlMode = mode;
        ApplyMode();
    }

    public void RequestAction(PlayerAction action)
    {
        queuedActions |= action;
    }

    private void ApplyMode()
    {
        bool useTouch = controlMode == ControlMode.Touch ||
            (controlMode == ControlMode.Automatic && (Application.isMobilePlatform || detectedTouch));
        bool changed = useTouch != UsesTouch;
        UsesTouch = useTouch;
        if (changed)
        {
            ResetInput();
            ApplyCursor();
        }
        if (overlay != null && overlay.IsVisible != (UsesTouch && !menuOpen && (experience == null || !experience.MapExpanded && !experience.ModalOpen)))
            overlay.SetVisible(UsesTouch && !menuOpen && (experience == null || !experience.MapExpanded && !experience.ModalOpen));
    }

    private void Update()
    {
        // Keep axis decay current while menus/startup suspend gameplay polling.
        _ = GameInput.Movement;
        touches.BeginFrame();
        Movement = LookDelta = Vector2.zero;
        InteractPressed = PlacePressed = RotatePressed = LowerPosturePressed = RaisePosturePressed = StandUpPressed = false;

        if (GameInput.touchCount > 0 && !detectedTouch)
        {
            detectedTouch = true;
            ApplyMode();
        }
        ApplyMode();
        if (!Application.isMobilePlatform && GameInput.GetKeyDown(Key.M))
            SetMode(UsesTouch ? ControlMode.KeyboardAndMouse : ControlMode.Touch);

        if (StartupLoadingScreen.IsVisible || !hasFocus || suspended || menuOpen)
        {
            ResetInput();
            return;
        }
        if (UsesTouch)
            ReadTouch();
        else
            ReadKeyboardAndMouse();

        PlayerAction actions = touches.Actions | queuedActions;
        queuedActions = PlayerAction.None;
        if (GameplayActive)
        {
            InteractPressed |= (actions & PlayerAction.Interact) != 0;
            PlacePressed |= (actions & PlayerAction.Place) != 0;
            RotatePressed |= (actions & PlayerAction.Rotate) != 0;
            LowerPosturePressed |= (actions & PlayerAction.LowerPosture) != 0;
            RaisePosturePressed |= (actions & PlayerAction.RaisePosture) != 0;
            StandUpPressed |= (actions & PlayerAction.StandUp) != 0;
        }
    }

    private void ReadKeyboardAndMouse()
    {
        bool practicePointer = GameInput.GetKey(Key.LeftAlt) || GameInput.GetKey(Key.RightAlt);
        if (practicePointer)
        { Cursor.lockState = CursorLockMode.None; Cursor.visible = true; }
        else if (practicePointerUnlocked) ApplyCursor();
        practicePointerUnlocked = practicePointer;
        if (GameInput.GetKeyDown(Key.Escape))
        {
            desktopNameHeld = false; interaction.CancelPointerIdentification();
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
        }
        else if (GameInput.GetMouseButtonDown(0))
        {
            Vector2 pointer = Cursor.lockState == CursorLockMode.Locked ? new Vector2(Screen.width / 2f, Screen.height / 2f) : (Vector2)GameInput.mousePosition;
            if (experience.TryPointer(pointer))
            { desktopNameHeld = false; interaction.CancelPointerIdentification(); return; }
            desktopNameHeld = true; desktopNamePoint = pointer;
            namingPress = GameInput.mousePosition; namingPressedAt = Time.unscaledTime;
            desktopNameTravel = 0;
            if (!practicePointer)
            { Cursor.lockState = CursorLockMode.Locked; Cursor.visible = false; }
        }
        if (desktopNameHeld)
        {
            desktopNameTravel = Cursor.lockState == CursorLockMode.Locked
                ? desktopNameTravel + GameInput.MouseDelta.magnitude * 10f
                : Mathf.Max(desktopNameTravel, Vector2.Distance((Vector2)GameInput.mousePosition, namingPress));
            if (GameInput.GetMouseButtonUp(0))
            {
                if (ObjectNameTapRules.Accepts(Time.unscaledTime - namingPressedAt, desktopNameTravel, true))
                    interaction.TryIdentifyAtScreen(desktopNamePoint);
                else interaction.CancelPointerIdentification();
                desktopNameHeld = false;
            }
        }
        if (!GameplayActive)
            return;
        Movement = Vector2.ClampMagnitude(GameInput.Movement, 1f);
        LookDelta = GameInput.MouseDelta;
        InteractPressed = GameInput.GetKeyDown(Key.E);
        PlacePressed = GameInput.GetKeyDown(Key.G);
        RotatePressed = GameInput.GetKeyDown(Key.R);
        LowerPosturePressed = GameInput.GetKeyDown(Key.C);
        RaisePosturePressed = GameInput.GetKeyDown(Key.X);
    }

    private void ReadTouch()
    {
        overlay.RefreshLayout();
        TouchControlLayout layout = overlay.Layout;
        if (touchSafeArea != layout.SafeArea)
        {
            touches.Reset();
            interaction.CancelPointerIdentification();
            namingFinger=-1;
            mouseHeld = false;
            touchSafeArea = layout.SafeArea;
        }
        bool canInteract = interaction != null && interaction.CanInteract;
        bool isHolding = interaction != null && interaction.HeldItem != null;
        for (int i = 0; i < GameInput.touchCount; i++)
        {
            GameInput.TouchSample touch = GameInput.GetTouch(i);
            switch (touch.phase)
            {
                case TouchPhase.Began:
                    if (experience.TryPointer(touch.position)) { interaction.CancelPointerIdentification(); break; }
                    if (namingFinger<0 && EligibleNameTap(touch.position,layout))
                    { namingFinger=touch.fingerId;namingPress=touch.position;namingPressedAt=Time.unscaledTime; }
                    else interaction.CancelPointerIdentification();
                    overlay.ShowPress(touch.position);
                    touches.Press(touch.fingerId, touch.position, layout, canInteract, isHolding);
                    break;
                case TouchPhase.Moved:
                    if (touch.fingerId==namingFinger && Vector2.Distance(touch.position,namingPress)>18)
                    { namingFinger=-1; interaction.CancelPointerIdentification(); }
                    touches.Drag(touch.fingerId, touch.position);
                    break;
                case TouchPhase.Ended:
                case TouchPhase.Canceled:
                    if (touch.fingerId==namingFinger)
                    {
                        if(ObjectNameTapRules.Accepts(Time.unscaledTime-namingPressedAt,Vector2.Distance(touch.position,namingPress),touch.phase==TouchPhase.Ended))
                            interaction.TryIdentifyAtScreen(touch.position);
                        else interaction.CancelPointerIdentification();
                        namingFinger=-1;
                    }
                    touches.Release(touch.fingerId);
                    break;
            }
        }
        // Mouse preview in the editor/desktop build. Real touch never feeds this path.
        if (!Application.isMobilePlatform && !detectedTouch)
        {
            Vector2 position = GameInput.mousePosition;
            if (GameInput.GetMouseButtonDown(0))
            {
                if (experience.TryPointer(position)) { interaction.CancelPointerIdentification(); return; }
                mouseHeld = true;
                namingFinger=EligibleNameTap(position,layout)?-100:-1;namingPress=position;namingPressedAt=Time.unscaledTime;
                if (namingFinger < 0 && namingFinger != -100) interaction.CancelPointerIdentification();
                overlay.ShowPress(position);
                touches.Press(-100, position, layout, canInteract, isHolding);
            }
            else if (mouseHeld && GameInput.GetMouseButton(0))
            {
                if(namingFinger==-100 && Vector2.Distance(position,namingPress)>18)
                { namingFinger=-1; interaction.CancelPointerIdentification(); }
                touches.Drag(-100, position);
            }
            if (GameInput.GetMouseButtonUp(0))
            {
                if(namingFinger==-100 && ObjectNameTapRules.Accepts(Time.unscaledTime-namingPressedAt,Vector2.Distance(position,namingPress),true)) interaction.TryIdentifyAtScreen(position);
                else if (namingFinger == -100) interaction.CancelPointerIdentification();
                namingFinger=-1;
                touches.Release(-100);
                mouseHeld = false;
            }
        }
        touches.SamplePosture(Time.unscaledTime, 72f * Mathf.Max(.6f, Mathf.Min(Screen.width, Screen.height) / 720f));
        Movement = touches.Movement;
        // Touch delta is displacement, so it must not be multiplied by deltaTime.
        LookDelta = touches.LookDelta * (touchLookSensitivity * 720f / Mathf.Max(1, Mathf.Min(Screen.width, Screen.height)));
    }

    public void RefreshContext()
    {
        ResetInput(); ApplyCursor();
        if (overlay != null) overlay.SetVisible(UsesTouch && !menuOpen && (experience == null || !experience.MapExpanded && !experience.ModalOpen));
    }

    private void ApplyCursor()
    {
        bool modal = experience != null && (experience.ModalOpen || experience.MapExpanded);
        Cursor.lockState = UsesTouch || menuOpen || modal ? CursorLockMode.None : CursorLockMode.Locked;
        Cursor.visible = true;
        if (!UsesTouch && !menuOpen && !modal)
            Cursor.visible = false;
    }

    public void ResetInput()
    {
        touches.Reset();
        namingFinger=-1; desktopNameHeld = false;
        if (interaction != null) interaction.CancelPointerIdentification();
        queuedActions = PlayerAction.None;
        Movement = LookDelta = Vector2.zero;
        InteractPressed = PlacePressed = RotatePressed = LowerPosturePressed = RaisePosturePressed = StandUpPressed = false;
        mouseHeld = false;
    }

    private void OnApplicationFocus(bool value)
    {
        hasFocus = value;
        ResetInput();
        if (!value && !UsesTouch)
        {
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
        }
    }

    private void OnApplicationPause(bool value)
    {
        suspended = value;
        ResetInput();
    }

    private void OnDisable()
    {
        ResetInput();
        if (overlay != null)
            overlay.SetVisible(false);
    }

    private void OnEnable()
    {
        if (overlay != null)
            overlay.SetVisible(UsesTouch && !menuOpen && (experience == null || !experience.MapExpanded && !experience.ModalOpen));
    }
}

// Each half of a double-tap must be a short release, not a look gesture or hold.
public static class ObjectNameTapRules
{
    public static bool Accepts(float elapsed,float travel,bool released) => released && elapsed>=0 && elapsed<.5f && travel>=0 && travel<=18;
}


// Pair by resolved action owner, not a collider or screen coordinate. Parts of
// the same object count together, but a different object starts a new pair.
public sealed class ObjectNameDoubleTap
{
    private object target;
    private float tappedAt;
    public bool Tap(object owner, float now)
    {
        if (owner == null || float.IsNaN(now) || float.IsInfinity(now)) { Reset(); return false; }
        float elapsed = now - tappedAt;
        if (ReferenceEquals(target, owner) && elapsed >= 0 && elapsed <= .45f)
        { Reset(); return true; }
        target = owner; tappedAt = now;
        return false;
    }
    public void Reset() { target = null; tappedAt = 0; }
}
