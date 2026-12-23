using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

// Opt-in presentation only. The lesson supplies the exact current physical
// target; help neither acts on devices nor submits identification/answer events.
[DefaultExecutionOrder(350)]
public sealed class MapTargetHelp : MonoBehaviour
{
    public static readonly string[] TextKeys = {
        "Help", "Hide help", "Close map",
        "Help highlights the target in blue, even behind walls and doors.",
        "There is no physical target in this step. Follow the task instruction.",
        "Follow the blue object and do what the task asks.",
        "Open the blue door first, then find the blue object.",
        "Wait for the blue door to finish moving.",
        "Walk around the wall and follow the blue object.",
        "Go to the blue marker and follow the task instruction.",
        "Kitchen", "Living room", "Bedroom", "Bathroom", "Hallway"
    };
    private PlayerInteraction player;
    private RoomExperience room;
    private LearningProgress learning;
    private Camera view;
    private Material blue, doorBlue, rim, doorRim, markerBlue;
    private readonly List<Renderer> proxies = new List<Renderer>();
    private readonly List<Renderer> originals = new List<Renderer>();
    private readonly Stack<bool> visibility = new Stack<bool>();
    private readonly List<Collider> floors = new List<Collider>();
    private readonly RaycastHit[] obstructionHits = new RaycastHit[32];
    private Transform highlighted;
    private Openable highlightedDoor;
    private GameObject marker;
    private float nextRefresh;
    private bool ready;
    public bool Active { get; private set; }
    public bool HasTarget { get; private set; }
    public Vector3 TargetPoint { get; private set; }
    public string InstructionKey { get; private set; } = "There is no physical target in this step. Follow the task instruction.";
    public string RoomKey { get; private set; } = "";
    public float Distance => view == null ? 0 : Vector3.Distance(view.transform.position, TargetPoint);
    public float DirectionAngle
    {
        get
        {
            if (view == null) return 0;
            Vector3 local = view.transform.InverseTransformDirection(TargetPoint - view.transform.position);
            return Mathf.Atan2(local.x, local.z);
        }
    }
    private void Start()
    {
        player = GetComponent<PlayerInteraction>(); room = GetComponent<RoomExperience>();
        learning = player.Learning; view = player.GetComponentInChildren<Camera>();
        learning.TaskChanged += Clear;
        RenderPipelineManager.beginCameraRendering += BeforeCamera;
        RenderPipelineManager.endCameraRendering += AfterCamera;
        var shader = Resources.Load<Shader>("Guidance/TargetOutline");
        if (shader == null) { Debug.LogError("Target help outline shader is missing."); return; }
        blue = new Material(shader) { hideFlags = HideFlags.DontSave };
        blue.SetColor("_Color", new Color(.10f, .58f, 1, .24f));
        blue.renderQueue = 4000;
        doorBlue = new Material(blue) { hideFlags = HideFlags.DontSave };
        doorBlue.SetColor("_Color", new Color(.10f, .58f, 1, .10f));
        doorBlue.SetFloat("_StencilRef", 128);
        rim = new Material(blue) { hideFlags = HideFlags.DontSave };
        rim.SetFloat("_Outline", 1); rim.SetFloat("_Cull", 1);
        rim.SetFloat("_StencilComp", 6); rim.SetFloat("_StencilPass", 0);
        rim.renderQueue = 4001;
        rim.SetColor("_Color", new Color(.10f, .58f, 1, .95f));
        doorRim = new Material(rim) { hideFlags = HideFlags.DontSave };
        doorRim.SetFloat("_StencilRef", 128);
        markerBlue = new Material(blue) { hideFlags = HideFlags.DontSave };
        markerBlue.SetFloat("_StencilRef", 0); markerBlue.SetFloat("_StencilPass", 0);
        markerBlue.SetFloat("_Cull", 0); markerBlue.SetColor("_Color", new Color(.10f, .58f, 1, .95f));
        foreach (var collider in FindObjectsByType<BoxCollider>())
            if (collider.name == SceneBindings.KitchenFloor || collider.name.EndsWith(SceneBindings.FloorSuffix)) floors.Add(collider);
        ready = true;
    }
    public bool Show()
    {
        if (!ready || room.TutorialOpen || learning.ControlsPracticeActive || learning.IsPreview || learning.IsComplete) return false;
        if (learning.IsReviewTask) learning.RevealReviewTarget();
        Active = true; nextRefresh = 0;
        Refresh();
        if (!HasTarget) { Active = false; return false; }
        return true;
    }
    public void Clear()
    {
        Active = HasTarget = false; highlighted = null; highlightedDoor = null;
        RoomKey = ""; DestroyProxies();
    }
    private bool MayDraw => Active && HasTarget && room != null && !room.MenuOpen && !room.MapExpanded && !room.ModalOpen && !room.TutorialOpen && !StartupLoadingScreen.IsVisible;
    private void LateUpdate()
    {
        if (Active && Time.unscaledTime >= nextRefresh) { Refresh(); nextRefresh = Time.unscaledTime + .15f; }
        SetVisible(MayDraw);
    }
    private void Refresh()
    {
        HasTarget = learning.TryGetHelpTarget(out var point, out var owner);
        TargetPoint = point;
        if (!HasTarget)
        {
            InstructionKey = "There is no physical target in this step. Follow the task instruction.";
            RoomKey = "";
            highlighted = null; highlightedDoor = null; DestroyProxies(); return;
        }
        if (owner != null)
        {
            var collider = owner.GetComponentInChildren<Collider>();
            if (collider != null) TargetPoint = collider.bounds.center;
        }
        RoomKey = FindRoom(TargetPoint);
        Openable obstacle = null;
        bool wall = false;
        if (view != null && owner != null)
        {
            Vector3 delta = TargetPoint - view.transform.position;
            int count = Physics.RaycastNonAlloc(view.transform.position, delta.normalized, obstructionHits, delta.magnitude,
                Physics.DefaultRaycastLayers, QueryTriggerInteraction.Ignore);
            // Fall back only if the reusable buffer may have omitted a nearer door.
            var hits = count == obstructionHits.Length
                ? Physics.RaycastAll(view.transform.position, delta.normalized, delta.magnitude,
                    Physics.DefaultRaycastLayers, QueryTriggerInteraction.Ignore)
                : obstructionHits;
            if (hits != obstructionHits) count = hits.Length;
            for (int i = 0; i < count; i++)
            {
                var hit = hits[i];
                if (hit.transform.IsChildOf(player.transform) || hit.transform.IsChildOf(owner)) continue;
                wall = true;
                // Do not suggest extra device operations inside protected scenarios.
                if (learning.IsScenarioTask) continue;
                var door = hit.collider.GetComponentInParent<Openable>();
                if (door != null && (!door.IsOpen || door.IsMoving) &&
                    (obstacle == null || Vector3.Distance(view.transform.position, door.transform.position) <
                                         Vector3.Distance(view.transform.position, obstacle.transform.position))) obstacle = door;
            }
        }
        InstructionKey = owner == null ? "Go to the blue marker and follow the task instruction." :
            obstacle != null ? (obstacle.IsMoving ? "Wait for the blue door to finish moving." : "Open the blue door first, then find the blue object.") :
            wall ? "Walk around the wall and follow the blue object." : "Follow the blue object and do what the task asks.";
        if (owner != highlighted || obstacle != highlightedDoor || proxies.Count == 0 && marker == null)
        {
            DestroyProxies(); highlighted = owner; highlightedDoor = obstacle;
            if (owner != null) AddOutline(owner, blue);
            else CreateMarker();
            if (obstacle != null && obstacle.transform != owner) AddOutline(obstacle.transform, doorBlue);
        }
        if (marker != null) marker.transform.position = TargetPoint + Vector3.up * .03f;
    }
    private string FindRoom(Vector3 point)
    {
        foreach (var floor in floors)
        {
            if (floor == null) continue;
            Bounds b = floor.bounds;
            if (point.x < b.min.x || point.x > b.max.x || point.z < b.min.z || point.z > b.max.z) continue;
            if (floor.name == SceneBindings.KitchenFloor) return "Kitchen";
            if (floor.name.Contains("LivingRoom")) return "Living room";
            if (floor.name.Contains("Bedroom")) return "Bedroom";
            if (floor.name.Contains("Bathroom")) return "Bathroom";
            if (floor.name.Contains("Hallway")) return "Hallway";
        }
        return "";
    }
    private void AddOutline(Transform owner, Material material)
    {
        foreach (var source in owner.GetComponentsInChildren<MeshRenderer>())
        {
            if (proxies.Contains(source)) continue;
            var pickup = source.GetComponentInParent<PickupItem>();
            if (pickup != null && pickup.transform != owner && !owner.IsChildOf(pickup.transform)) continue;
            var mesh = source.GetComponent<MeshFilter>();
            if (mesh == null || mesh.sharedMesh == null) continue;
            // Separate URP draws: do not rely on unsupported implicit multipass.
            for (int pass = 0; pass < 2; pass++)
            {
                var go = new GameObject("__MapHelp_Outline", typeof(MeshFilter), typeof(MeshRenderer)) { hideFlags = HideFlags.DontSave };
                go.transform.SetParent(source.transform, false);
                go.GetComponent<MeshFilter>().sharedMesh = mesh.sharedMesh;
                var proxy = go.GetComponent<MeshRenderer>();
                var materials = new Material[Mathf.Max(1, mesh.sharedMesh.subMeshCount)];
                for (int i = 0; i < materials.Length; i++) materials[i] = pass == 0 ? material : material == doorBlue ? doorRim : rim;
                proxy.sharedMaterials = materials;
                proxy.shadowCastingMode = ShadowCastingMode.Off; proxy.receiveShadows = false;
                proxy.allowOcclusionWhenDynamic = false;
                proxy.lightProbeUsage = LightProbeUsage.Off; proxy.reflectionProbeUsage = ReflectionProbeUsage.Off;
                proxy.enabled = false;
                proxies.Add(proxy); originals.Add(source);
            }
        }
    }
    private void CreateMarker()
    {
        marker = new GameObject("Map help destination", typeof(LineRenderer)) { hideFlags = HideFlags.DontSave };
        var line = marker.GetComponent<LineRenderer>();
        line.useWorldSpace = false; line.loop = true; line.positionCount = 32;
        line.widthMultiplier = .025f; line.sharedMaterial = markerBlue;
        line.shadowCastingMode = ShadowCastingMode.Off; line.receiveShadows = false;
        line.allowOcclusionWhenDynamic = false;
        for (int i = 0; i < 32; i++)
        { float angle = i * Mathf.PI * 2 / 32; line.SetPosition(i, new Vector3(Mathf.Cos(angle) * .18f, 0, Mathf.Sin(angle) * .18f)); }
        marker.SetActive(false);
    }
    private void SetVisible(bool show)
    {
        for (int i = 0; i < proxies.Count; i++)
            if (proxies[i] != null) proxies[i].enabled = show && originals[i] != null && originals[i].enabled && !originals[i].forceRenderingOff;
        if (marker != null) marker.SetActive(show);
    }
    private void BeforeCamera(ScriptableRenderContext context, Camera camera)
    {
        visibility.Push(MayDraw);
        SetVisible(MayDraw && camera == view); // Never leak x-ray overlays into mirrors.
    }
    private void AfterCamera(ScriptableRenderContext context, Camera camera)
    { if (visibility.Count > 0) SetVisible(visibility.Pop()); }
    private void DestroyProxies()
    {
        foreach (var proxy in proxies) if (proxy != null) { proxy.gameObject.SetActive(false); Destroy(proxy.gameObject); }
        proxies.Clear(); originals.Clear();
        if (marker != null) { marker.SetActive(false); Destroy(marker); marker = null; }
    }
    private void OnDestroy()
    {
        if (learning != null) learning.TaskChanged -= Clear;
        RenderPipelineManager.beginCameraRendering -= BeforeCamera;
        RenderPipelineManager.endCameraRendering -= AfterCamera;
        DestroyProxies();
        if (blue != null) Destroy(blue);
        if (doorBlue != null) Destroy(doorBlue);
        if (rim != null) Destroy(rim);
        if (doorRim != null) Destroy(doorRim);
        if (markerBlue != null) Destroy(markerBlue);
    }
}
