using System;
using System.Collections.Generic;
using UnityEngine;

// "First steps" guide: seven short practice steps with the real controls, in the
// kitchen where the game starts. Lesson callbacks/saves stay suspended while it runs.
// It moves only the spoon (and hides other loose objects on the table top for clarity),
// keeps a single highlight ring, and does no path finding or per-frame searches.
[DefaultExecutionOrder(300)]
public sealed class HandsOnTutorial : MonoBehaviour
{
    public enum PracticeStep { Look, Move, Spoon, Name, Pickup, Rotate, Place, Complete }
    public bool Active { get; private set; }
    public PracticeStep Step { get; private set; }
    public bool Complete => Step == PracticeStep.Complete;
    public PickupItem Target { get; private set; }
    public int StepCount => 7;
    public IntroLessonCatalog.ControlsPracticeStep Instruction => Complete ? null : player.Learning.ControlsPracticeSteps[(int)Step];
    public string GermanName { get; private set; } = "";

    private struct SavedPose { public Transform parent; public Vector3 localPosition, scale; public Quaternion localRotation; public bool active; }

    private PlayerInteraction player;
    private PlayerControls controls;
    private FirstPersonMovement movement;
    private Transform view;
    private FirstPersonMovement.PracticeView originalView;
    private Collider table;
    private SavedPose targetPose;
    private readonly List<GameObject> hiddenOnTable = new List<GameObject>();
    private PickupItem.PracticeInteractionState originalInteractions;
    private PickupItem originalHeld;
    private PickupItem.PracticeInteractionState originalHeldInteractions;
    private float originalCarryYaw;
    private uint carryAtStart, rotateAtStart, placeAtStart;
    private Vector3 previousPosition, previousForward, spoonSpot;
    private float walked, looked;
    private bool named;
    private GameObject marker;
    private Material material;
    private LineRenderer ring;
    private Vector3 ringCentre;

    public bool Begin(PlayerInteraction owner)
    {
        if (Active) return true;
        var steps = owner.Learning.ControlsPracticeSteps;
        if (steps == null || steps.Length != StepCount) return false;
        player = owner; movement = owner.GetComponent<FirstPersonMovement>(); controls = owner.GetComponent<PlayerControls>();
        Camera camera = owner.GetComponentInChildren<Camera>();
        view = camera != null ? camera.transform : owner.transform;
        var pickups = FindObjectsByType<PickupItem>(FindObjectsInactive.Include);
        Target = Array.Find(pickups, item => item.name == "Loeffel_Spoon");
        table = SceneBindings.Find(SceneBindings.TableTop)?.GetComponent<Collider>();
        if (Target == null || table == null || movement == null || controls == null) return false;

        originalHeld = player.HeldItem; originalCarryYaw = player.PracticeCarryYaw;
        if (originalHeld != null) originalHeldInteractions = originalHeld.CapturePracticeInteractions();
        player.CancelCarry();
        originalInteractions = Target.CapturePracticeInteractions();
        rotateAtStart = player.RotationSequence;
        originalView = movement.CapturePracticeView();
        var t = Target.transform;
        targetPose = new SavedPose { parent = t.parent, localPosition = t.localPosition, localRotation = t.localRotation,
            scale = t.localScale, active = t.gameObject.activeSelf };
        player.Learning.BeginControlsPractice();
        Active = true;
        try
        {
            movement.StartPracticeView();
            Bounds top = table.bounds;
            // Only loose objects resting on this table top are hidden, so the spoon is easy to aim at.
            foreach (var item in pickups)
            {
                if (item == Target || !item.gameObject.activeSelf) continue;
                Bounds b = item.BoundsAt(item.transform.position, item.transform.rotation);
                if (b.min.y < top.max.y + .5f && b.max.y > top.max.y - .1f &&
                    b.min.x < top.max.x && b.max.x > top.min.x && b.min.z < top.max.z && b.max.z > top.min.z)
                { item.gameObject.SetActive(false); hiddenOnTable.Add(item.gameObject); }
            }
            // Put the spoon on the table edge nearest the starting view, inside reach.
            Vector3 start = movement.transform.position;
            spoonSpot = new Vector3(Mathf.Clamp(start.x, top.min.x + .2f, top.max.x - .2f), top.max.y + .01f,
                Mathf.Clamp(start.z, top.min.z + .2f, top.max.z - .2f));
            Quaternion rotation = Target.PlacementRotation(0);
            Bounds bounds = Target.BoundsAt(Vector3.zero, rotation);
            Target.gameObject.SetActive(true); t.SetParent(null, true);
            t.SetPositionAndRotation(spoonSpot - new Vector3(bounds.center.x, bounds.min.y, bounds.center.z), rotation);
            Physics.SyncTransforms();

            BuildMarker();
            Step = PracticeStep.Look; walked = looked = 0; named = false; GermanName = "";
            previousPosition = player.transform.position; previousForward = view.forward;
            carryAtStart = Target.CarrySequence; rotateAtStart = player.RotationSequence; placeAtStart = Target.PlacementSequence;
            player.Voice.Stop();
            return true;
        }
        catch (Exception error)
        {
            Debug.LogWarning("First-steps guide could not start: " + error.Message);
            Finish(); return false;
        }
    }

    public bool AllowsPickup(KitchenInteractable item) => Active && Step == PracticeStep.Pickup && item == Target;
    public bool AllowsIdentification(KitchenInteractable item) => Active && item != null && item == Target && Step == PracticeStep.Name;
    public bool AllowsRotation => Active && Step == PracticeStep.Rotate;
    public bool AllowsPlacement(Transform surface) => Active && Step == PracticeStep.Place && surface == table.transform;
    public void Named(KitchenInteractable item, bool fromPointer = false)
    {
        if (!AllowsIdentification(item)) return;
        named = true;
        GermanName = item.DisplayName;
    }

    private void Update()
    {
        if (!Active || Complete) return;
        if (!controls.GameplayActive || Time.timeScale <= 0)
        { previousPosition = player.transform.position; previousForward = view.forward; return; }
        // Loss of focus and application suspension must not satisfy movement by themselves.
        Vector3 position = player.transform.position, forward = view.forward;
        walked += Horizontal(previousPosition, position);
        looked += Vector3.Angle(previousForward, forward);
        previousPosition = position; previousForward = forward;
        if (HandsOnTutorialRules.Ready((int)Step, looked, walked, player.FocusedObject == Target, named,
            player.HeldItem == Target && Target.CarrySequence != carryAtStart,
            player.RotationSequence != rotateAtStart,
            player.HeldItem == null && Target.PlacementSequence != placeAtStart && Target.LastPlacementSurface == table.transform))
        {
            Step++;
            controls.ResetInput();
        }
        bool showRing = !Complete && Step >= PracticeStep.Spoon && (player.HeldItem == null || Step == PracticeStep.Place);
        if (ring.enabled != showRing) ring.enabled = showRing;
        if (!showRing) return;
        Vector3 centre = Step == PracticeStep.Place ? spoonSpot + Vector3.up * .006f : Target.transform.position + Vector3.up * .02f;
        if (!centre.Equals(ringCentre)) { ringCentre = centre; marker.transform.position = centre; }
        float pulse = 1 + .12f * Mathf.Sin(Time.unscaledTime * 4f);
        marker.transform.localScale = new Vector3(pulse, 1, pulse);
    }

    private static float Horizontal(Vector3 a, Vector3 b) => Vector2.Distance(new Vector2(a.x, a.z), new Vector2(b.x, b.z));

    private void BuildMarker()
    {
        marker = new GameObject("First steps highlight") { hideFlags = HideFlags.DontSave };
        material = LessonMarkerMaterial.Instance();
        material.SetColor("_BaseColor", new Color(.25f, 1, .65f));
        ring = marker.AddComponent<LineRenderer>();
        ring.sharedMaterial = material; ring.useWorldSpace = false; ring.loop = true;
        ring.startWidth = ring.endWidth = .016f; ring.alignment = LineAlignment.View; ring.numCornerVertices = 2;
        ring.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off; ring.receiveShadows = false;
        ring.positionCount = 32;
        for (int i = 0; i < 32; i++)
        {
            float angle = i * Mathf.PI * 2 / 32;
            ring.SetPosition(i, new Vector3(Mathf.Cos(angle), 0, Mathf.Sin(angle)) * .15f);
        }
        ring.enabled = false; ringCentre = new Vector3(float.NaN, 0, 0);
    }

    public void Finish()
    {
        if (!Active) return;
        // Restore while callbacks/saving are still suspended, including a mid-carry Skip.
        if (player != null) { player.CancelCarry(); player.Voice.Stop(); }
        if (Target != null)
        {
            var t = Target.transform;
            t.SetParent(targetPose.parent, false);
            t.localPosition = targetPose.localPosition; t.localRotation = targetPose.localRotation; t.localScale = targetPose.scale;
            Target.gameObject.SetActive(targetPose.active);
            Target.RestorePracticeInteractions(originalInteractions);
        }
        foreach (var hidden in hiddenOnTable) if (hidden != null) hidden.SetActive(true);
        hiddenOnTable.Clear();
        if (player != null) player.RestorePracticeRotation(rotateAtStart);
        if (movement != null) movement.RestorePracticeView(originalView);
        if (player != null && originalHeld != null) player.ResumePracticeCarry(originalHeld, originalCarryYaw, originalHeldInteractions);
        originalHeld = null;
        if (marker != null) Destroy(marker);
        if (material != null) Destroy(material);
        marker = null; material = null; ring = null;
        Physics.SyncTransforms();
        if (player != null) { player.ClearPracticeFeedback(); if (player.Learning != null) player.Learning.EndControlsPractice(); }
        Active = false;
    }
    private void OnDestroy()
    {
        if (!SceneTeardown.InProgress(this)) { Finish(); return; }
        // Scene is going away: release only what this guide owns.
        if (material != null) Destroy(material);
        material = null; marker = null; ring = null; Active = false;
    }
}

public static class HandsOnTutorialRules
{
    public const float LookDegrees = 45f, WalkMetres = .65f;
    public static bool Ready(int step, float looked, float walked, bool aimed, bool named, bool picked, bool rotated, bool placed)
    {
        switch (step)
        {
            case 0: return looked >= LookDegrees;
            case 1: return walked >= WalkMetres;
            case 2: return aimed;
            case 3: return named;
            case 4: return picked;
            case 5: return rotated;
            case 6: return placed;
            default: return false;
        }
    }
}
