using UnityEngine.InputSystem;
using UnityEngine;
using UnityEngine.UI;

[RequireComponent(typeof(CharacterController))]
public sealed class PlayerInteraction : MonoBehaviour
{
    [SerializeField] private Transform playerCamera;
    [SerializeField, Min(0.5f)] private float interactionDistance = 2.7f;

    private readonly RaycastHit[] worldHits = new RaycastHit[32];
    private CharacterController controller;
    private PlayerControls controls;
    private RoomExperience experience;
    private HandsOnTutorial Practice => experience != null && experience.HandsOnActive ? experience.HandsOn : null;
    public uint RotationSequence { get; private set; }
    private float pickupElapsed = 1, placeElapsed, releaseElapsed = 1;
    private Vector3 pickupStart, placeStart, placeLocalPosition, placeLocalNormal, releasePosition;
    private Quaternion pickupStartRotation, placeStartRotation, placeLocalRotation;
    private Collider placementCollider;
    private Transform placementSurface;
    private bool placing;
    public bool IsPlacing => placing;
    public bool CanRotateHeld => HeldItem != null && !placing;
    public bool HandEngaged => HeldItem != null || releaseElapsed < .24f;
    public float HandBlend => HeldItem==null ? 1-ManipulationMotion.Ease(releaseElapsed/.24f) : placing ? 1 : ManipulationMotion.Ease(pickupElapsed/.16f);
    public float HandClosure => HeldItem == null ? 0 : placing ?
        1-ManipulationMotion.Ease((placeElapsed/ManipulationMotion.PlaceSeconds-.5f)*2) : ManipulationMotion.Ease((pickupElapsed-.10f)/.18f);
    public Vector3 HandPosition
    {
        get
        {
            if(HeldItem==null)return releasePosition;
            return HeldItem.transform.TransformPoint(HeldItem.LocalGripPoint);
        }
    }
    public Quaternion HandRotation => HeldItem != null ? HeldItem.transform.rotation : releaseRotation;
    private Quaternion releaseRotation=Quaternion.identity;

    // The imported palm is the visual anchor only after pickup settles. Placement
    // keeps its validated surface pose and animation path as its sole authority.
    public void AlignSettledCarryToPalm(Vector3 palm)
    {
        if(HeldItem==null || placing || pickupElapsed<ManipulationMotion.PickupSeconds)return;
        HeldItem.SetCarriedPose(HeldItem.transform.position+palm-HandPosition,HeldItem.transform.rotation);
    }
    internal void RestorePracticeRotation(uint sequence) => RotationSequence = sequence;
    internal void ClearPracticeFeedback() { identifiedName = message = ""; nameUntil = messageUntil = 0; }
    internal float PracticeCarryYaw => placementYaw;
    internal void ResumePracticeCarry(PickupItem item, float yaw, PickupItem.PracticeInteractionState state)
    {
        HeldItem = item; placementYaw = yaw;
        item.BeginCarry(); item.RestorePracticeInteractions(state);
        pickupElapsed=ManipulationMotion.PickupSeconds; releaseElapsed=1;
    }
    private KitchenInteractable focused;
    private VocabularyPart focusedPart;
    private RaycastHit focusHit;
    private bool hasHit;
    private float placementYaw;
    private string message;
    private float messageUntil;
    private readonly ObjectNameDoubleTap pointerNames = new ObjectNameDoubleTap();
    public void CancelPointerIdentification() => pointerNames.Reset();
    public void HoldFeedback(float seconds) { if (Time.unscaledTime < messageUntil) messageUntil += Mathf.Max(0, seconds); }
    public LearningProgress Learning { get; private set; }

    public GermanVoice Voice { get; private set; }
    private string identifiedName;
    private float nameUntil;
    private bool identifiedByPointer;
    public bool PointerNameVisible => identifiedByPointer && Time.unscaledTime < nameUntil;
    public string IdentifiedName => Time.unscaledTime < nameUntil ? identifiedName : "";

    public PickupItem HeldItem { get; private set; }
    public KitchenInteractable FocusedObject => focused;
    private GardenVocabulary outdoorTarget;
    public KitchenInteractable IdentificationTarget => outdoorTarget != null ? outdoorTarget : focusedPart != null && focusedPart.Owner != null ? focusedPart.Owner : focused;
    public bool CanIdentify => !placing && (IdentificationTarget != null || focusedPart != null) &&
        (Practice == null || Practice.AllowsIdentification(IdentificationTarget));
    public bool CanIdentifyPart => outdoorTarget == null && !placing && Practice == null && focusedPart != null && IdentificationTarget != null &&
        !string.IsNullOrEmpty(focusedPart.DisplayName) && focusedPart.DisplayName != IdentificationTarget.DisplayName;
    public bool CanUseFocused => CanInteract && !(focused is VocabularyObject);
    public bool CanInteract => !placing && focused != null &&
        (Practice == null || Practice.AllowsPickup(focused)) &&
        (!(focused is PickupItem pickup) || (HeldItem == null && !pickup.IsHeld)) &&
        (!(focused is Openable door) || !door.IsMoving);
    public bool CanPlaceHeld => !placing && HeldItem != null && hasHit &&
        PlacementSurfaceResolver.TryResolve(focusHit, playerCamera.position, interactionDistance, out var surface) &&
        (Practice == null || Practice.AllowsPlacement(surface.collider.transform));
    public string FeedbackText => Time.unscaledTime < messageUntil ? message : "";

    private void Awake()
    {
        Voice = GetComponent<GermanVoice>();
        if (Voice == null) Voice = gameObject.AddComponent<GermanVoice>();
        controller = GetComponent<CharacterController>();
        Learning = GetComponent<LearningProgress>();
        if (Learning == null) Learning = gameObject.AddComponent<LearningProgress>();
        controls = GetComponent<PlayerControls>();
        experience = GetComponent<RoomExperience>();
        if (playerCamera == null)
        {
            Camera cameraComponent = GetComponentInChildren<Camera>();
            if (cameraComponent != null)
                playerCamera = cameraComponent.transform;
        }
        if (playerCamera == null)
            enabled = false;
    }

    private void Update()
    {
        if (controls == null || !controls.GameplayActive)
        {
            focused = null; focusedPart = null; outdoorTarget = null;
            return;
        }

        // No per-frame Physics.SyncTransforms: movers that matter (doors, lids, placed and
        // scenario items) sync when they move, and the physics step syncs everything else.
        hasHit = RaycastWorld(new Ray(playerCamera.position, playerCamera.forward), interactionDistance, out focusHit);
        focusedPart = hasHit ? focusHit.collider.GetComponentInParent<VocabularyPart>() : null;
        focused = hasHit ? focusHit.collider.GetComponentInParent<KitchenInteractable>() : null;
        outdoorTarget = hasHit ? OutdoorTarget(new Ray(playerCamera.position, playerCamera.forward), focusHit) : null;
        if (!controls.UsesTouch && GameInput.GetKeyDown(Key.F) && (focused != null || focusedPart != null || outdoorTarget != null))
        {
            if (GameInput.GetKey(Key.LeftShift) || GameInput.GetKey(Key.RightShift)) IdentifyFocusedPart();
            else IdentifyFocused();
        }
        if (!controls.UsesTouch && GameInput.GetKeyDown(Key.Enter))
            Learning.StartLessons();
        if (!controls.UsesTouch && GameInput.GetKeyDown(Key.H))
            Learning.RevealReviewTarget();
        if (controls.InteractPressed)
        {
            if (CanInteract) focused.Interact(this);
            else if (!placing && Practice == null)
            {
                if (HeldItem != null && focused is PickupItem) ShowMessage("Lege zuerst den Gegenstand ab.");
                else if (focused is Openable door && door.IsMoving) ShowMessage("Warte, bis die Bewegung beendet ist.");
                else if (!hasHit)
                {
                    bool distant = RaycastWorld(new Ray(playerCamera.position, playerCamera.forward), interactionDistance * 2, out var farHit) &&
                        farHit.collider.GetComponentInParent<KitchenInteractable>() != null;
                    ShowMessage(distant ? "Komm näher an den Gegenstand heran." : "Schau auf einen Gegenstand in deiner Nähe.");
                }
            }
        }
        if (controls.RotatePressed && CanRotateHeld && (Practice == null || Practice.AllowsRotation))
        { placementYaw += 45f; RotationSequence = unchecked(RotationSequence + 1); }
        if (controls.PlacePressed && HeldItem != null && !placing)
        {
            if (!hasHit) ShowMessage("Schau auf eine Oberfläche in deiner Nähe.");
            else TryPlaceHeld(focusHit);
        }
    }

    private void LateUpdate()
    {
        UpdateKeyHints();
        releaseElapsed+=Time.deltaTime;
        if (playerCamera == null) return;
        if(placing) {AdvancePlacement(Time.deltaTime);return;}
        if(HeldItem==null)return;
        pickupElapsed+=Time.deltaTime;
        Quaternion rotation = playerCamera.rotation * Quaternion.Euler(0f, placementYaw - transform.eulerAngles.y, 0f);
        Vector3 offset = playerCamera.TransformVector(new Vector3(.22f, -.32f, .43f));
        float radius = Mathf.Max(.04f, HeldItem.LocalBounds.extents.magnitude);
        if (Physics.SphereCast(playerCamera.position, radius, offset.normalized, out RaycastHit obstacle,
            offset.magnitude, Physics.DefaultRaycastLayers, QueryTriggerInteraction.Ignore) &&
            !obstacle.transform.IsChildOf(transform))
            offset = offset.normalized * Mathf.Max(.12f, obstacle.distance - .03f);
        Vector3 center = playerCamera.position + offset;
        float t=Mathf.Clamp01(pickupElapsed/ManipulationMotion.PickupSeconds), ease=ManipulationMotion.Ease(t);
        Vector3 target=center-rotation*HeldItem.LocalBounds.center;
        HeldItem.SetCarriedPose(Vector3.Lerp(pickupStart,target,ease)+Vector3.up*ManipulationMotion.Lift(t,.065f),
            Quaternion.Slerp(pickupStartRotation,rotation,ease));
    }

    public bool TryPickUp(PickupItem item)
    {
        if (Practice != null && !Practice.AllowsPickup(item)) return false;
        if (Practice == null && Learning.IsPlacementReference(item))
        {
            ShowMessage("Dieser Gegenstand bleibt als Bezugspunkt auf dem Tisch.");
            Voice.Speak("Dieser Gegenstand bleibt als Bezugspunkt auf dem Tisch.");
            return false;
        }
        if (Practice == null && !Learning.CanScenarioPickup(item))
        { ShowMessage("Diese Aktion ist in der aktuellen Aufgabe nicht verfügbar."); return false; }
        if (item == null || HeldItem != null || item.IsHeld)
        {
            ShowMessage("Lege zuerst den Gegenstand ab.");
            return false;
        }
        placementYaw = item.transform.eulerAngles.y;
        pickupStart=item.transform.position;pickupStartRotation=item.transform.rotation;pickupElapsed=0;releaseElapsed=1;
        HeldItem = item;
        item.BeginCarry();
        Learning.Found(item);
        return true;
    }

    public bool TryPlaceHeld(RaycastHit surface)
    {
        if (placing || HeldItem == null) return false;
        if (surface.collider == null) { ShowMessage("Schau auf eine Oberfläche in deiner Nähe."); return false; }
        if (!PlacementSurfaceResolver.TryResolve(surface, playerCamera.position, interactionDistance, out var resolved))
        { ShowMessage("Wähle eine waagerechte Oberfläche zum Ablegen."); return false; }
        surface = resolved;
        if (Practice != null && !Practice.AllowsPlacement(surface.collider.transform))
        { ShowMessage("Diese Fläche ist für diese Übung nicht geeignet. Lies die Aufgabe noch einmal."); return false; }
        Quaternion rotation = HeldItem.PlacementRotation(placementYaw);
        Bounds rotated = HeldItem.BoundsAt(Vector3.zero, rotation);
        Vector3 position = surface.point - new Vector3(rotated.center.x, rotated.min.y, rotated.center.z) + Vector3.up * .01f;
        placementCollider=surface.collider;placementSurface=surface.collider.transform;
        placeLocalPosition=placementSurface.InverseTransformPoint(position);
        placeLocalRotation=Quaternion.Inverse(placementSurface.rotation)*rotation;
        placeLocalNormal=placementSurface.InverseTransformDirection(surface.normal);
        placeStart=HeldItem.transform.position;placeStartRotation=HeldItem.transform.rotation;
        placeElapsed=0;placing=true;
        return true;
    }

    private void AdvancePlacement(float deltaTime)
    {
        if(!placing)return;
        if(HeldItem==null || placementCollider==null || !placementCollider.enabled || !placementCollider.gameObject.activeInHierarchy ||
            placementSurface.TransformDirection(placeLocalNormal).y<.25f)
        {
            placing=false;placementCollider=null;placementSurface=null;
            ShowMessage("Die Ablagefläche hat sich bewegt. Versuche es noch einmal.");
            if(HeldItem!=null){pickupStart=HeldItem.transform.position;pickupStartRotation=HeldItem.transform.rotation;pickupElapsed=0;}
            return;
        }
        placeElapsed+=Mathf.Max(0,deltaTime);
        float t=Mathf.Clamp01(placeElapsed/ManipulationMotion.PlaceSeconds),ease=ManipulationMotion.Ease(t);
        Vector3 position=placementSurface.TransformPoint(placeLocalPosition);
        Quaternion rotation=placementSurface.rotation*placeLocalRotation;
        HeldItem.SetCarriedPose(Vector3.Lerp(placeStart,position,ease)+Vector3.up*ManipulationMotion.Lift(t,.04f),
            Quaternion.Slerp(placeStartRotation,rotation,ease));
        if(t<1)return;
        releasePosition=HandPosition;releaseRotation=HandRotation;releaseElapsed=0;
        PickupItem placed=HeldItem;Transform surface=placementSurface;
        placing=false;placementCollider=null;placementSurface=null;HeldItem=null;
        placed.PlaceOnSurface(position,rotation,surface);
        ShowMessage("Abgelegt.");Learning.Placed(placed);
    }

    // Naming uses the nearest visible hit, never an object's open/pickup action.
    public bool TryIdentifyAtScreen(Vector2 screenPosition)
    {
        if (placing || playerCamera == null || experience == null || experience.MenuOpen ||
            experience.ModalOpen || experience.MapExpanded || Time.timeScale <= 0)
        { pointerNames.Reset(); return false; }
        Camera camera = playerCamera.GetComponent<Camera>();
        if (camera == null) { pointerNames.Reset(); return false; }
        Physics.SyncTransforms();
        Ray ray = camera.ScreenPointToRay(screenPosition);
        if (!RaycastWorld(ray,interactionDistance,out RaycastHit hit))
        {
            pointerNames.Reset();
            if (Practice == null && RaycastWorld(ray,interactionDistance * 2,out var farHit) &&
                farHit.collider.GetComponentInParent<KitchenInteractable>() != null)
                ShowMessage("Komm näher an den Gegenstand heran.");
            return false;
        }
        var part=hit.collider.GetComponentInParent<VocabularyPart>();
        KitchenInteractable item=OutdoorTarget(ray,hit);
        if(item==null)item=part != null && part.Owner != null ? part.Owner : hit.collider.GetComponentInParent<KitchenInteractable>();
        if (item == null || Practice != null && !Practice.AllowsIdentification(item))
        { pointerNames.Reset(); return false; }
        if (!pointerNames.Tap(item, Time.unscaledTime)) return false;
        Identify(item,true);
        return true;
    }

    public void IdentifyFocused()
    {
        if (IdentificationTarget != null) Identify(IdentificationTarget);
        else if (focusedPart != null) IdentifyPart(focusedPart);
    }

    public void Identify(KitchenInteractable item) => Identify(item,false);
    private void Identify(KitchenInteractable item, bool fromPointer)
    {
        if (!fromPointer) pointerNames.Reset();
        if (placing || item == null) return;
        if (Practice != null && !Practice.AllowsIdentification(item)) return;
        identifiedName = item.DisplayName; nameUntil = Time.unscaledTime + 3.5f;
        identifiedByPointer = fromPointer;
        if (Practice != null) Practice.Named(item,fromPointer);
        if (item is GardenVocabulary || !Learning.Identified(item)) Voice.SpeakIdentification(item.DisplayName);
    }

    public void IdentifyFocusedPart()
    {
        if (CanIdentifyPart) IdentifyPart(focusedPart);
    }

    public void IdentifyPart(VocabularyPart part)
    {
        pointerNames.Reset();
        if (placing || Practice != null) return;
        if (part == null) return;
        identifiedByPointer = false;
        identifiedName = part.DisplayName;
        nameUntil = Time.unscaledTime + 3.5f;
        // The detail control names only the part; whole-object learning belongs to Anhören.
        Voice.SpeakIdentification(part.DisplayName);
    }

    public bool OverlapsPlayer(Collider[] movingParts)
    {
        if (controller == null)
            return false;
        foreach (Collider part in movingParts)
        {
            if (part.enabled && Physics.ComputePenetration(part, part.transform.position, part.transform.rotation,
                controller, controller.transform.position, controller.transform.rotation, out _, out float distance) && distance > .002f)
                return true;
        }
        return false;
    }

    public void ClearFeedback() { message = ""; messageUntil = 0; }

    public void ShowMessage(string text)
    {
        message = text;
        messageUntil = Time.unscaledTime + (text == "Abgelegt." ? 3 : 9);
    }

    private GardenVocabulary OutdoorTarget(Ray ray, RaycastHit first)
    {
        if (!GardenNaming.IsWindowPane(first.collider) || first.distance > interactionDistance) return null;
        float limit = RaycastWorld(ray, 80, out var obstruction, true) ? obstruction.distance : 80;
        return GardenNaming.TryFind(ray, limit, out var target) ? target : null;
    }

    private bool RaycastWorld(Ray ray, float distance, out RaycastHit closest, bool skipWindowPanes = false)
    {
        closest = default;
        float nearest = float.PositiveInfinity;
        int count = Physics.RaycastNonAlloc(ray, worldHits, distance, Physics.DefaultRaycastLayers, QueryTriggerInteraction.Ignore);
        // A full buffer may omit the nearest valid hit: preserve exact behavior in crowded areas.
        RaycastHit[] hits = count == worldHits.Length
            ? Physics.RaycastAll(ray, distance, Physics.DefaultRaycastLayers, QueryTriggerInteraction.Ignore) : worldHits;
        if (hits != worldHits) count = hits.Length;
        for (int i = 0; i < count; i++)
        {
            RaycastHit hit = hits[i];
            if (skipWindowPanes && GardenNaming.IsWindowPane(hit.collider)) continue;
            if (hit.collider.transform.IsChildOf(transform) ||
                (HeldItem != null && hit.collider.transform.IsChildOf(HeldItem.transform)))
                continue;
            if (hit.distance < nearest)
            {
                closest = hit;
                nearest = hit.distance;
            }
        }
        return nearest < float.PositiveInfinity;
    }

    public void CancelCarry()
    {
        placing=false;placementCollider=null;placementSurface=null;releaseElapsed=1;
        if (HeldItem != null)
            HeldItem.ReturnToPreviousPose();
        HeldItem = null;
    }

    private void OnDisable() => CancelCarry();

    // All eight key-hint combinations, built once instead of concatenated per GUI event.
    private static readonly string[] KeyPrompts = BuildKeyPrompts();
    private static string[] BuildKeyPrompts()
    {
        var prompts = new string[8];
        for (int flags = 0; flags < 8; flags++)
        {
            string prompt = "Esc · Menü";
            if ((flags & 1) != 0) prompt = "E · Benutzen    " + prompt;
            if ((flags & 2) != 0) prompt = "G · Ablegen    " + prompt;
            if ((flags & 4) != 0) prompt = "R · Drehen    " + prompt;
            prompts[flags] = prompt;
        }
        return prompts;
    }

    // Desktop key hints (uGUI). Same visibility as before: hidden on touch, during startup,
    // menus and modal panels. Pixel-sized like the former IMGUI boxes, inside the safe area.
    private Canvas hintCanvas;
    private RectTransform hintSafe;
    private Image hintBox;
    private Text hintText, crosshair;
    private int hintState = -1;

    private void UpdateKeyHints()
    {
        bool show = !StartupLoadingScreen.IsVisible && playerCamera != null &&
            !(experience != null && (experience.MenuOpen || experience.ModalOpen)) &&
            !(controls != null && controls.UsesTouch);
        if (!show)
        {
            if (hintCanvas != null && hintCanvas.enabled) hintCanvas.enabled = false;
            return;
        }
        if (hintCanvas == null) BuildKeyHints();
        hintCanvas.enabled = true;
        UiKit.FitSafeArea(hintSafe);
        bool locked = Cursor.lockState == CursorLockMode.Locked;
        int flags = (CanUseFocused ? 1 : 0) | (HeldItem != null && !placing ? 2 : 0) | (HeldItem != null && CanRotateHeld ? 4 : 0);
        int state = locked ? flags : 8;
        if (state == hintState) return;
        hintState = state;
        // The aim mark stays at the exact screen centre: the camera ray uses the full screen.
        crosshair.enabled = locked;
        if (locked)
        {
            hintText.text = KeyPrompts[flags];
            UiKit.Place(hintBox.rectTransform, new Vector2(.5f, 0), new Vector2(.5f, 0), new Vector2(0, 20), new Vector2(580, 45));
        }
        else
        {
            hintText.text = "Klicken zum Spielen | M: Touch-Steuerung\nWASD: Bewegen | Maus: Umsehen | Esc: Maus freigeben";
            UiKit.Place(hintBox.rectTransform, new Vector2(.5f, 0), new Vector2(.5f, 0), new Vector2(0, 40), new Vector2(460, 60));
        }
    }

    private void BuildKeyHints()
    {
        hintCanvas = UiKit.Canvas("Desktop key hints", null, 50);
        hintSafe = UiKit.Rect("Safe area", hintCanvas.transform);
        hintBox = UiKit.Panel("Key hints", hintSafe, new Color(.12f, .12f, .12f, .78f));
        hintText = UiKit.Label("Text", hintBox.transform, "", 17, Color.white);
        UiKit.Stretch(hintText.rectTransform);
        crosshair = UiKit.Label("Aim mark", hintCanvas.transform, "+", 18, Color.white);
        UiKit.Place(crosshair.rectTransform, new Vector2(.5f, .5f), new Vector2(.5f, .5f), Vector2.zero, new Vector2(20, 24));
    }

    private void OnDestroy()
    {
        if (hintCanvas != null) Destroy(hintCanvas.gameObject);
    }
}
