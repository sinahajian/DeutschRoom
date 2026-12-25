using UnityEngine;
using UnityEngine.UI;

// Small helpers for building uGUI from code (the project has no prefabs or EventSystem for
// UI). Buttons are polled with GameInput instead of an EventSystem, so they never take
// pointer input from the existing touch/mouse handling of the game view.
public static class UiKit
{
    private static Font font;
    public static Font DefaultFont => font != null ? font : font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");

    private static Sprite rounded, circle;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void ResetStatics() { font = null; rounded = null; circle = null; }

    // 9-sliced rounded rectangle; the radius is set per image with SetRounded.
    private const int RoundedTexels = 24;
    public static Sprite RoundedSprite
    {
        get
        {
            if (rounded != null) return rounded;
            int size = RoundedTexels * 2 + 2;
            var texture = new Texture2D(size, size, TextureFormat.RGBA32, false)
            { hideFlags = HideFlags.DontSave, filterMode = FilterMode.Bilinear, wrapMode = TextureWrapMode.Clamp };
            var pixels = new Color32[size * size];
            for (int y = 0; y < size; y++) for (int x = 0; x < size; x++)
            {
                float cx = Mathf.Clamp(x + .5f, RoundedTexels, size - RoundedTexels);
                float cy = Mathf.Clamp(y + .5f, RoundedTexels, size - RoundedTexels);
                float d = Vector2.Distance(new Vector2(x + .5f, y + .5f), new Vector2(cx, cy));
                pixels[y * size + x] = new Color32(255, 255, 255, (byte)(Mathf.Clamp01(RoundedTexels + .5f - d) * 255));
            }
            texture.SetPixels32(pixels); texture.Apply(false, true);
            return rounded = Sprite.Create(texture, new Rect(0, 0, size, size), new Vector2(.5f, .5f), 100, 0,
                SpriteMeshType.FullRect, new Vector4(RoundedTexels, RoundedTexels, RoundedTexels, RoundedTexels));
        }
    }

    // Anti-aliased filled circle (action buttons).
    public static Sprite CircleSprite
    {
        get
        {
            if (circle != null) return circle;
            const int size = 64;
            var texture = new Texture2D(size, size, TextureFormat.RGBA32, false)
            { hideFlags = HideFlags.DontSave, filterMode = FilterMode.Bilinear, wrapMode = TextureWrapMode.Clamp };
            var pixels = new Color32[size * size];
            for (int y = 0; y < size; y++) for (int x = 0; x < size; x++)
                pixels[y * size + x] = new Color32(255, 255, 255, (byte)(Mathf.Clamp01(32 - Vector2.Distance(new Vector2(x + .5f, y + .5f), new Vector2(32, 32))) * 255));
            texture.SetPixels32(pixels); texture.Apply(false, true);
            return circle = Sprite.Create(texture, new Rect(0, 0, size, size), new Vector2(.5f, .5f), 100);
        }
    }

    // Corner radius: min(12, 20% of the shorter side), in canvas units.
    public static void SetRounded(Image image, float width, float height)
    {
        float radius = Mathf.Min(12, Mathf.Min(width, height) * .2f);
        if (radius < .5f) { image.sprite = null; image.type = Image.Type.Simple; return; }
        image.sprite = RoundedSprite; image.type = Image.Type.Sliced; image.fillCenter = true;
        // This setter rebuilds the mesh even for an unchanged value, so compare first.
        float multiplier = RoundedTexels / radius;
        if (!Mathf.Approximately(image.pixelsPerUnitMultiplier, multiplier)) image.pixelsPerUnitMultiplier = multiplier;
    }

    // Place at a rect with a top-left origin (y down). Unchanged values are not written:
    // layouts are synced every frame and must not rebuild their canvas each time.
    public static void PlaceTopLeft(RectTransform rect, Rect ui)
    {
        var corner = new Vector2(0, 1);
        if (rect.anchorMin != corner) rect.anchorMin = corner;
        if (rect.anchorMax != corner) rect.anchorMax = corner;
        if (rect.pivot != corner) rect.pivot = corner;
        var position = new Vector2(ui.x, -ui.y);
        if (rect.anchoredPosition != position) rect.anchoredPosition = position;
        if (rect.sizeDelta != ui.size) rect.sizeDelta = ui.size;
    }

    public static Canvas Canvas(string name, Transform parent, int sortingOrder, Vector2? referenceResolution = null)
    {
        var root = new GameObject(name, typeof(RectTransform), typeof(Canvas), typeof(CanvasScaler));
        if (parent != null) root.transform.SetParent(parent, false);
        var canvas = root.GetComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = sortingOrder;
        var scaler = root.GetComponent<CanvasScaler>();
        if (referenceResolution.HasValue)
        {
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = referenceResolution.Value;
            scaler.matchWidthOrHeight = .5f;
        }
        else scaler.uiScaleMode = CanvasScaler.ScaleMode.ConstantPixelSize;
        return canvas;
    }

    public static RectTransform Rect(string name, Transform parent)
    {
        var rect = new GameObject(name, typeof(RectTransform)).GetComponent<RectTransform>();
        rect.SetParent(parent, false);
        return rect;
    }

    public static void Stretch(RectTransform rect)
    {
        rect.anchorMin = Vector2.zero; rect.anchorMax = Vector2.one;
        rect.offsetMin = rect.offsetMax = Vector2.zero;
    }

    public static void Place(RectTransform rect, Vector2 anchor, Vector2 pivot, Vector2 position, Vector2 size)
    {
        rect.anchorMin = rect.anchorMax = anchor; rect.pivot = pivot;
        rect.anchoredPosition = position; rect.sizeDelta = size;
    }

    // Fit a rect to Screen.safeArea inside a full-screen canvas.
    public static void FitSafeArea(RectTransform rect)
    {
        Vector2 size = new Vector2(Mathf.Max(1, Screen.width), Mathf.Max(1, Screen.height));
        Rect safe = Screen.safeArea;
        if (safe.width <= 0 || safe.height <= 0) safe = new Rect(Vector2.zero, size);
        Vector2 min = new Vector2(safe.xMin / size.x, safe.yMin / size.y), max = new Vector2(safe.xMax / size.x, safe.yMax / size.y);
        if (rect.anchorMin != min) rect.anchorMin = min;
        if (rect.anchorMax != max) rect.anchorMax = max;
        if (rect.offsetMin != Vector2.zero) rect.offsetMin = Vector2.zero;
        if (rect.offsetMax != Vector2.zero) rect.offsetMax = Vector2.zero;
    }

    public static Image Panel(string name, Transform parent, Color color)
    {
        var image = Rect(name, parent).gameObject.AddComponent<Image>();
        image.color = color; image.raycastTarget = false;
        return image;
    }

    public static Text Label(string name, Transform parent, string text, int size, Color color, TextAnchor alignment = TextAnchor.MiddleCenter)
    {
        var label = Rect(name, parent).gameObject.AddComponent<Text>();
        label.font = DefaultFont; label.fontSize = size; label.color = color; label.text = text;
        label.alignment = alignment; label.raycastTarget = false; label.supportRichText = false;
        label.horizontalOverflow = HorizontalWrapMode.Wrap; label.verticalOverflow = VerticalWrapMode.Truncate;
        return label;
    }

    public static UiButton Button(string name, Transform parent, string caption, int size, Color normal, Color hover, Color text)
    {
        var background = Panel(name, parent, normal);
        var label = Label("Caption", background.transform, caption, size, text);
        Stretch(label.rectTransform);
        return new UiButton(background, label, normal, hover);
    }
}

// A uGUI button polled once per frame: a click is a press and release inside it (mouse or
// one finger).
public sealed class UiButton
{
    public readonly Image Background;
    public readonly Text Caption;
    public RectTransform Rect => Background.rectTransform;
    private readonly Color normal, hover;
    private bool mousePressed;
    private int finger = int.MinValue;

    public UiButton(Image background, Text caption, Color normal, Color hover)
    { Background = background; Caption = caption; this.normal = normal; this.hover = hover; }

    public bool Visible
    {
        get => Background.gameObject.activeSelf;
        set { if (Background.gameObject.activeSelf != value) Background.gameObject.SetActive(value); if (!value) Reset(); }
    }

    public void Reset() { mousePressed = false; finger = int.MinValue; }

    private bool Contains(Vector2 screen) => RectTransformUtility.RectangleContainsScreenPoint(Rect, screen, null);

    public bool Poll()
    {
        if (!Background.gameObject.activeInHierarchy) { Reset(); return false; }
        bool clicked = false;
        Vector2 mouse = GameInput.mousePosition;
        if (GameInput.GetMouseButtonDown(0) && Contains(mouse)) mousePressed = true;
        if (GameInput.GetMouseButtonUp(0)) { clicked |= mousePressed && Contains(mouse); mousePressed = false; }
        for (int i = 0; i < GameInput.touchCount; i++)
        {
            var touch = GameInput.GetTouch(i);
            if (touch.phase == TouchPhase.Began && finger == int.MinValue && Contains(touch.position)) finger = touch.fingerId;
            else if (touch.fingerId == finger && (touch.phase == TouchPhase.Ended || touch.phase == TouchPhase.Canceled))
            {
                clicked |= touch.phase == TouchPhase.Ended && Contains(touch.position);
                finger = int.MinValue;
            }
        }
        Background.color = mousePressed || finger != int.MinValue || Contains(mouse) ? hover : normal;
        return clicked;
    }
}
