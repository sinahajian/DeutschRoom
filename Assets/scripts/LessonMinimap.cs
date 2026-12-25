using UnityEngine;
using System.Collections.Generic;
using UnityEngine.UI;

// Flat floor-plan rendering avoids an extra camera/render texture on mobile.
public sealed class LessonMinimap : MonoBehaviour
{
    public enum TargetKind { Find, Remove, Table, PutAway }
    private PlayerInteraction player;
    private Bounds[] floors, walls;
    private Openable[] doors;
    public Rect WorldArea { get; private set; }
    private Texture2D circle, plan;
    private Collider[] doorLeaves;
    private readonly Texture2D[] arrows = new Texture2D[36];
    private const int PlanPixelsPerMetre = 32;
    private const float MinimumWallMetres = .14f;
    private static readonly Color Ink = new Color(.035f, .075f, .10f, .97f);
    private static readonly Color Mint = new Color(.3f, 1f, .8f);
    private static readonly Color Gold = new Color(1f, .77f, .25f);

    private void Start()
    {
        player = GetComponent<PlayerInteraction>();
        var floorList = new System.Collections.Generic.List<Bounds>();
        var wallList = new System.Collections.Generic.List<Bounds>();
        var mainFloor = SceneBindings.Find(SceneBindings.KitchenFloor);
        if (mainFloor != null && mainFloor.TryGetComponent(out Collider mainFloorCollider)) floorList.Add(mainFloorCollider.bounds);
        else Debug.LogWarning("Minimap: no main Floor collider; using room floors only.");
        Transform home = SceneBindings.Find(SceneBindings.HomeExpansion)?.transform;
        if (home != null)
            foreach (BoxCollider part in home.GetComponentsInChildren<BoxCollider>())
            {
                if (part.name.EndsWith(SceneBindings.FloorSuffix)) floorList.Add(part.bounds);
                else if (part.bounds.min.y < 1.2f && part.bounds.max.y > 1.2f && part.GetComponentInParent<Openable>() == null) wallList.Add(part.bounds);
            }
        foreach (BoxCollider part in FindObjectsByType<BoxCollider>())
            if (part.name.StartsWith("WindowWall_") || part.name.StartsWith("DoorWall_") || part.name.StartsWith("Wall_")) wallList.Add(part.bounds);
        if (floorList.Count == 0) { Debug.LogError("Minimap disabled: no floor colliders found."); enabled = false; return; }
        floors = floorList.ToArray(); walls = wallList.ToArray();
        doors = FindObjectsByType<Openable>();
        Bounds total = floors[0];
        foreach (Bounds floor in floors) total.Encapsulate(floor);
        WorldArea = new Rect(total.min.x - .3f, total.min.z - .3f, total.size.x + .6f, total.size.z + .6f);
        circle = Shape(false);
        var leaves = new List<Collider>();
        foreach (Openable door in doors)
        {
            if (door == null || (door.transform.parent != null && door.transform.parent.name != SceneBindings.HomeExpansion) && door.name != SceneBindings.KitchenDoor) continue;
            Collider leaf = door.GetComponentInChildren<Collider>();
            if (leaf != null) leaves.Add(leaf);
        }
        doorLeaves = leaves.ToArray();
        plan = BakePlan();
    }

    // Floors and walls never move: draw them once into a texture instead of issuing
    // one immediate-mode draw call per rectangle every frame (costly on mobile drivers).
    private Texture2D BakePlan()
    {
        int width = Mathf.Clamp(Mathf.CeilToInt(WorldArea.width * PlanPixelsPerMetre), 8, 1024);
        int height = Mathf.Clamp(Mathf.CeilToInt(WorldArea.height * PlanPixelsPerMetre), 8, 1024);
        var pixels = new Color32[width * height];
        void Paint(Bounds bounds, Color32 color, float minimum)
        {
            float cx = bounds.center.x, cz = bounds.center.z;
            float hx = Mathf.Max(bounds.extents.x, minimum / 2), hz = Mathf.Max(bounds.extents.z, minimum / 2);
            int x0 = Mathf.Clamp(Mathf.FloorToInt((cx - hx - WorldArea.xMin) / WorldArea.width * width), 0, width - 1);
            int x1 = Mathf.Clamp(Mathf.CeilToInt((cx + hx - WorldArea.xMin) / WorldArea.width * width) - 1, 0, width - 1);
            int y0 = Mathf.Clamp(Mathf.FloorToInt((cz - hz - WorldArea.yMin) / WorldArea.height * height), 0, height - 1);
            int y1 = Mathf.Clamp(Mathf.CeilToInt((cz + hz - WorldArea.yMin) / WorldArea.height * height) - 1, 0, height - 1);
            for (int y = y0; y <= y1; y++) for (int x = x0; x <= x1; x++) pixels[y * width + x] = color;
        }
        for (int i = 0; i < floors.Length; i++) Paint(floors[i], i == 0 ? new Color(.12f, .33f, .34f) : new Color(.13f, .22f, .27f), 0);
        foreach (Bounds wall in walls) Paint(wall, new Color(.63f, .76f, .76f), MinimumWallMetres);
        var texture = new Texture2D(width, height, TextureFormat.RGBA32, true)
            { hideFlags = HideFlags.DontSave, filterMode = FilterMode.Trilinear, wrapMode = TextureWrapMode.Clamp };
        texture.SetPixels32(pixels);
        texture.Apply(true, true);
        return texture;
    }

    // Heading marker as a texture per 10 degrees, instead of per-pixel line drawing.
    private Texture2D Arrow(float headingDegrees)
    {
        int bucket = Mathf.RoundToInt(Mathf.Repeat(headingDegrees, 360) / 10) % 36;
        if (arrows[bucket] != null) return arrows[bucket];
        const int size = 32; const float unitsPerTexel = 16f / size;
        float h = bucket * 10 * Mathf.Deg2Rad;
        Vector2 f = new Vector2(Mathf.Sin(h), -Mathf.Cos(h)), side = new Vector2(-f.y, f.x);
        Vector2 a = f * 7, b = -f * 5 - side * 4, c = -f * 5 + side * 4;
        var texture = new Texture2D(size, size, TextureFormat.RGBA32, false) { hideFlags = HideFlags.DontSave, filterMode = FilterMode.Bilinear, wrapMode = TextureWrapMode.Clamp };
        var pixels = new Color32[size * size];
        for (int y = 0; y < size; y++) for (int x = 0; x < size; x++)
        {
            // Texture rows grow upward; UI y grows downward.
            Vector2 p = new Vector2((x + .5f) * unitsPerTexel - 8, 8 - (y + .5f) * unitsPerTexel);
            float d = Mathf.Min(Edge(p, a, b), Mathf.Min(Edge(p, b, c), Edge(p, c, a)));
            bool inside = Cross(b - a, p - a) * Cross(b - a, c - a) >= 0 && Cross(c - b, p - b) * Cross(c - b, a - b) >= 0 &&
                Cross(a - c, p - c) * Cross(a - c, b - c) >= 0;
            float alpha = inside ? Mathf.Clamp01(1.6f - d) : Mathf.Clamp01(1 - d);
            pixels[y * size + x] = new Color(1, 1, 1, alpha);
        }
        texture.SetPixels32(pixels); texture.Apply(false, true);
        return arrows[bucket] = texture;
    }
    private static float Cross(Vector2 u, Vector2 v) => u.x * v.y - u.y * v.x;
    private static float Edge(Vector2 p, Vector2 a, Vector2 b)
    {
        Vector2 ab = b - a; float t = Mathf.Clamp01(Vector2.Dot(p - a, ab) / ab.sqrMagnitude);
        return Vector2.Distance(p, a + ab * t);
    }

    public static Rect Layout(float width) => new Rect(18, 18, 120, 108);
    public static Vector2 Project(Vector3 world, Rect worldArea, Rect map)
    {
        return new Vector2(map.x + (world.x - worldArea.xMin) / worldArea.width * map.width,
            map.yMax - (world.z - worldArea.yMin) / worldArea.height * map.height);
    }
    private Rect BoundsRect(Bounds bounds, Rect map)
    {
        Vector2 topLeft = Project(new Vector3(bounds.min.x, 0, bounds.max.z), WorldArea, map);
        Vector2 bottomRight = Project(new Vector3(bounds.max.x, 0, bounds.min.z), WorldArea, map);
        return Rect.MinMaxRect(topLeft.x, topLeft.y, Mathf.Max(topLeft.x + 1, bottomRight.x), Mathf.Max(topLeft.y + 1, bottomRight.y));
    }
    // uGUI view, built once under the map layer and moved by Sync.
    private RectTransform view, doorRoot, routeRoot;
    private Image frame, background, tableMark;
    private Image[] doorMarks;
    private readonly List<Image> routeMarks = new List<Image>();
    private RawImage planImage, markerBack, markerArrow;
    private Text header, footerLabel;

    private void BuildView(Transform parent)
    {
        view = Stretched("Minimap", parent);
        frame = UiKit.Panel("Frame", view, new Color(.2f, .39f, .42f, .95f));
        background = UiKit.Panel("Background", view, Ink);
        planImage = Picture("Plan", Color.white, plan);
        doorRoot = Stretched("Doors", view);
        doorMarks = new Image[doorLeaves.Length];
        for (int i = 0; i < doorMarks.Length; i++) doorMarks[i] = UiKit.Panel("Door", doorRoot, new Color(.4f, .6f, .61f));
        tableMark = UiKit.Panel("Table", view, new Color(.33f, .47f, .43f));
        routeRoot = Stretched("Route", view);
        markerBack = Picture("Player", Ink, circle);
        markerArrow = Picture("Heading", Mint, null);
        header = UiKit.Label("Header", view, "", 11, Color.white);
        footerLabel = UiKit.Label("Footer", view, "", 11, Color.white);
        header.verticalOverflow = footerLabel.verticalOverflow = VerticalWrapMode.Overflow;

        RectTransform Stretched(string name, Transform under) { var rect = UiKit.Rect(name, under); UiKit.Stretch(rect); return rect; }
        RawImage Picture(string name, Color color, Texture texture)
        {
            var image = UiKit.Rect(name, view).gameObject.AddComponent<RawImage>();
            image.raycastTarget = false; image.color = color; image.texture = texture;
            return image;
        }
    }

    // Draws the map into panel (UI units, top-left origin) below parent.
    public void Sync(Transform parent, Rect panel)
    {
        if (player == null || floors == null || circle == null || plan == null) return;
        if (view == null) BuildView(parent);
        UiKit.PlaceTopLeft(frame.rectTransform, new Rect(panel.x - 2, panel.y - 2, panel.width + 4, panel.height + 4));
        UiKit.PlaceTopLeft(background.rectTransform, panel);
        Rect available = new Rect(panel.x + 8, panel.y + 16, panel.width - 16, panel.height - 38);
        float scale = Mathf.Min(available.width / WorldArea.width, available.height / WorldArea.height);
        Rect map = new Rect(available.center.x - WorldArea.width * scale / 2, available.center.y - WorldArea.height * scale / 2, WorldArea.width * scale, WorldArea.height * scale);
        UiKit.PlaceTopLeft(planImage.rectTransform, map);
        for (int i = 0; i < doorMarks.Length; i++) Mark(doorMarks[i], doorLeaves[i], map);
        Mark(tableMark, player.Learning.MapTable, map);
        Vector2 at = Clamp(Project(player.transform.position, WorldArea, map), available, 7);
        bool hasTarget = player.Learning.TryGetMapTarget(out Vector3 target, out TargetKind kind);
        string footer = "";
        int segments = 0;
        if (hasTarget)
        {
            UpdateRoute(player.transform.position, target);
            segments = PlaceRoute(map);
            float distance = Vector2.Distance(new Vector2(player.transform.position.x, player.transform.position.z), new Vector2(target.x, target.z));
            int tenths = Mathf.RoundToInt(distance * 10);
            if (tenths != footerTenths || kind != footerKind || footerText == null)
            {
                footerTenths = tenths; footerKind = kind;
                footerText = (kind == TargetKind.Remove ? "Entfernen" : kind == TargetKind.Table ? "Tisch" : kind == TargetKind.PutAway ? "Ablegen" : "Ziel") + " · " + (tenths / 10f).ToString("0.0") + " m";
            }
            footer = footerText;
        }
        for (int i = 0; i < routeMarks.Count; i++) SetVisible(routeMarks[i], i < segments);
        Rect marker = new Rect(at.x - 8, at.y - 8, 16, 16);
        UiKit.PlaceTopLeft(markerBack.rectTransform, marker);
        UiKit.PlaceTopLeft(markerArrow.rectTransform, marker);
        markerArrow.texture = Arrow(player.transform.eulerAngles.y);
        header.text = panel.width > 200 ? "N · Tippen zum Schließen" : "N · Vergrößern";
        UiKit.PlaceTopLeft(header.rectTransform, new Rect(panel.x, panel.y - 1, panel.width, 17));
        footerLabel.text = footer;
        UiKit.PlaceTopLeft(footerLabel.rectTransform, new Rect(panel.x + 3, panel.yMax - 21, panel.width - 6, 20));
    }

    private void Mark(Image image, Collider source, Rect map)
    {
        SetVisible(image, source != null);
        if (source != null) UiKit.PlaceTopLeft(image.rectTransform, BoundsRect(source.bounds, map));
    }

    private static void SetVisible(Component part, bool visible)
    { if (part.gameObject.activeSelf != visible) part.gameObject.SetActive(visible); }

    // The grid route is cardinal: every segment is one axis-aligned rectangle.
    private int PlaceRoute(Rect map)
    {
        for (int i = 1; i < route.Count; i++)
        {
            if (routeMarks.Count < i) routeMarks.Add(UiKit.Panel("Segment", routeRoot, Gold));
            Vector2 a = Project(route[i - 1], WorldArea, map), b = Project(route[i], WorldArea, map);
            UiKit.PlaceTopLeft(routeMarks[i - 1].rectTransform, Rect.MinMaxRect(Mathf.Min(a.x, b.x) - 1, Mathf.Min(a.y, b.y) - 1,
                Mathf.Max(a.x, b.x) + 1, Mathf.Max(a.y, b.y) + 1));
        }
        return Mathf.Max(0, route.Count - 1);
    }

    // Floor-connected walking guidance; closed doors remain traversable because they can be opened.
    private const float RouteCell = .25f;
    private int footerTenths = -1;
    private TargetKind footerKind;
    private string footerText;
    private bool[] walkable;
    private int columns, rows;
    private int[] previous;
    private Queue<int> pending;
    private int cachedStart = -1, cachedGoal = -1;
    private Vector3 nearestStartPosition, nearestGoalPosition;
    private int nearestStart = -1, nearestGoal = -1;
    private bool hasNearest;
    private readonly List<Vector3> route = new List<Vector3>();

    private Vector3 CellWorld(int index) => new Vector3(WorldArea.xMin + (index % columns + .5f) * RouteCell,
        1.2f, WorldArea.yMin + (index / columns + .5f) * RouteCell);

    private void BuildRouteGrid()
    {
        columns = Mathf.CeilToInt(WorldArea.width / RouteCell);
        rows = Mathf.CeilToInt(WorldArea.height / RouteCell);
        walkable = new bool[columns * rows];
        previous = new int[walkable.Length];
        pending = new Queue<int>(walkable.Length);
        for (int i = 0; i < walkable.Length; i++)
        {
            Vector3 point = CellWorld(i);
            foreach (Bounds floor in floors)
                if (point.x >= floor.min.x && point.x <= floor.max.x && point.z >= floor.min.z && point.z <= floor.max.z)
                { walkable[i] = true; break; }
            if (!walkable[i]) continue;
            foreach (Bounds wall in walls)
            {
                Bounds clearance = wall;
                clearance.Expand(new Vector3(.3f, 0, .3f));
                if (clearance.Contains(point)) { walkable[i] = false; break; }
            }
        }
    }

    // Searches outward in square rings from the world point's own cell instead of
    // scanning the whole grid each frame while the player walks.
    private int NearestCell(Vector3 world)
    {
        int cx = Mathf.Clamp(Mathf.FloorToInt((world.x - WorldArea.xMin) / RouteCell), 0, columns - 1);
        int cy = Mathf.Clamp(Mathf.FloorToInt((world.z - WorldArea.yMin) / RouteCell), 0, rows - 1);
        int best = -1;
        float distance = float.PositiveInfinity;
        Vector3 centre = CellWorld(cy * columns + cx) - world;
        float offset = Mathf.Sqrt(centre.x * centre.x + centre.z * centre.z);
        int maxRing = Mathf.Max(columns, rows);
        for (int ring = 0; ring <= maxRing; ring++)
        {
            // Cells in this ring are at least ring cells from the centre cell: stop once
            // none of them can beat the best match (exact, same result as a full scan).
            if (best >= 0 && ring * RouteCell - offset > Mathf.Sqrt(distance)) break;
            for (int y = cy - ring; y <= cy + ring; y++)
            {
                if (y < 0 || y >= rows) continue;
                bool edgeRow = y == cy - ring || y == cy + ring;
                for (int x = cx - ring; x <= cx + ring; x += edgeRow ? 1 : 2 * ring)
                {
                    if (x >= 0 && x < columns)
                    {
                        int i = y * columns + x;
                        if (walkable[i])
                        {
                            Vector3 delta = CellWorld(i) - world;
                            float squared = delta.x * delta.x + delta.z * delta.z;
                            if (squared < distance) { distance = squared; best = i; }
                        }
                    }
                    if (ring == 0) break;
                }
            }
        }
        return best;
    }

    private void UpdateRoute(Vector3 start, Vector3 goal)
    {
        if (walkable == null) BuildRouteGrid();
        // The grid is static; exact unchanged positions have the same nearest cell.
        if (!hasNearest || !start.Equals(nearestStartPosition))
        { nearestStart = NearestCell(start); nearestStartPosition = start; }
        if (!hasNearest || !goal.Equals(nearestGoalPosition))
        { nearestGoal = NearestCell(goal); nearestGoalPosition = goal; }
        hasNearest = true;
        int first = nearestStart, last = nearestGoal;
        if (first != cachedStart || last != cachedGoal)
        {
            cachedStart = first; cachedGoal = last; route.Clear();
            if (first < 0 || last < 0) return;
            for (int i = 0; i < previous.Length; i++) previous[i] = -1;
            pending.Clear();
            previous[first] = first; pending.Enqueue(first);
            while (pending.Count > 0 && previous[last] < 0)
            {
                int at = pending.Dequeue();
                int x = at % columns, y = at / columns;
                Visit(x - 1, y, at); Visit(x + 1, y, at); Visit(x, y - 1, at); Visit(x, y + 1, at);
            }
            if (previous[last] >= 0)
            {
                // Keep only corners: the grid route is cardinal, so each run is one rectangle.
                for (int at = last; ; at = previous[at])
                {
                    Vector3 point = CellWorld(at);
                    if (route.Count >= 2)
                    {
                        Vector3 a = route[route.Count - 2], b = route[route.Count - 1];
                        bool straight = Mathf.Approximately(a.x, b.x) && Mathf.Approximately(b.x, point.x) ||
                                        Mathf.Approximately(a.z, b.z) && Mathf.Approximately(b.z, point.z);
                        if (straight) route[route.Count - 1] = point; else route.Add(point);
                    }
                    else route.Add(point);
                    if (at == first) break;
                }
            }
            void Visit(int x, int y, int from)
            {
                if (x < 0 || x >= columns || y < 0 || y >= rows) return;
                int index = y * columns + x;
                if (!walkable[index] || previous[index] >= 0) return;
                previous[index] = from; pending.Enqueue(index);
            }
        }
    }
    private static Vector2 Clamp(Vector2 point, Rect rect, float padding) => new Vector2(Mathf.Clamp(point.x, rect.xMin + padding, rect.xMax - padding), Mathf.Clamp(point.y, rect.yMin + padding, rect.yMax - padding));
    private static Texture2D Shape(bool triangle)
    {
        Texture2D texture = new Texture2D(32, 32, TextureFormat.RGBA32, false) { hideFlags = HideFlags.DontSave, filterMode = FilterMode.Bilinear };
        for (int y = 0; y < 32; y++) for (int x = 0; x < 32; x++)
        {
            bool filled = triangle ? Mathf.Abs(x - 15.5f) <= (31 - y) * .44f : Vector2.Distance(new Vector2(x, y), new Vector2(15.5f, 15.5f)) < 15;
            texture.SetPixel(x, y, new Color(1, 1, 1, filled ? 1 : 0));
        }
        texture.Apply(false, true); return texture;
    }
    private void OnDestroy()
    {
        if (circle != null) Destroy(circle);
        if (plan != null) Destroy(plan);
        foreach (var arrow in arrows) if (arrow != null) Destroy(arrow);
    }
}
