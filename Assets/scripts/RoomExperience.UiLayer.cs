using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;
using TouchPhase = UnityEngine.TouchPhase;

// uGUI host for RoomExperience. The canvas uses UI units with a top-left origin inside the
// safe area, scaled by UIScale. The layout Rects drive both drawing and TryPointer hits.
public sealed partial class RoomExperience
{
    private Canvas uiCanvas;
    private CanvasScaler uiScaler;
    private RectTransform uiRoot;
    // Fixed draw order (later siblings on top), independent of which part is built first.
    private RectTransform layerHud, layerMap, layerPanels, layerMenu, layerHandsOn, layerTutorial, layerLanguage;
    private GUIStyle uiMeasureStyle;
    // Below the mobile controls canvas (100).
    private const int UiSortingOrder = 90;

    private void EnsureUiLayer()
    {
        if (uiCanvas != null) return;
        uiCanvas = UiKit.Canvas("RoomExperience UI", null, UiSortingOrder);
        uiScaler = uiCanvas.GetComponent<CanvasScaler>();
        uiRoot = UiKit.Rect("Safe area", uiCanvas.transform);
        layerHud = Layer("HUD"); layerMap = Layer("Map");
        // Moving parts (player marker, zone labels) get their own nested canvas, so they do
        // not rebuild the static panels and menus while the player walks.
        layerHud.gameObject.AddComponent<Canvas>(); layerMap.gameObject.AddComponent<Canvas>();
        layerPanels = Layer("Panels"); layerMenu = Layer("Menu"); layerHandsOn = Layer("First steps"); layerTutorial = Layer("How to play"); layerLanguage = Layer("Language");
        RectTransform Layer(string name) { var layer = UiKit.Rect(name, uiRoot); UiKit.Stretch(layer); return layer; }
    }

    private void LateUpdate()
    {
        if (StartupLoadingScreen.IsVisible || player == null || controls == null)
        { if (uiCanvas != null && uiCanvas.enabled) uiCanvas.enabled = false; return; }
        EnsureUiLayer();
        uiCanvas.enabled = true;
        uiScaler.scaleFactor = UIScale;
        UiKit.FitSafeArea(uiRoot);
        // Language screens, First steps and the menu replace the whole HUD.
        bool hud = !languageChoiceOpen && !languageCheckpointOpen && !HandsOnActive && !MenuOpen;
        SyncHud(hud);
        SyncMap(hud);
        SyncPanels(hud);
        SyncLanguageScreens();
        SyncHandsOnCard();
        SyncMainMenu();
        SyncTutorialCard();
    }

    private static void PlaceUi(RectTransform rect, Rect ui) => UiKit.PlaceTopLeft(rect, ui);

    private static void SetActive(Component component, bool active)
    {
        if (component != null && component.gameObject.activeSelf != active) component.gameObject.SetActive(active);
    }

    private Image UiFill(string name, Transform parent, Color color)
    {
        var image = UiKit.Panel(name, parent, color);
        return image;
    }

    private static void PlaceFill(Image image, Rect ui, Color color)
    {
        PlaceUi(image.rectTransform, ui);
        UiKit.SetRounded(image, ui.width, ui.height);
        image.color = color;
    }

    // Soft shadow, 1-unit border and opaque surface.
    private sealed class SurfaceBox
    {
        public Image Shadow, Border, Surface;
        public void Place(Rect rect, bool emphasized)
        {
            PlaceFill(Shadow, new Rect(rect.x, rect.y + 5, rect.width, rect.height), new Color(0, 0, 0, .22f));
            PlaceFill(Border, rect, emphasized ? new Color(.27f, .48f, .47f) : UiBorder);
            PlaceFill(Surface, new Rect(rect.x + 1, rect.y + 1, rect.width - 2, rect.height - 2), UiSurface);
        }
    }

    private SurfaceBox UiSurfaceGroup(string name, Transform parent)
    {
        var root = UiKit.Rect(name, parent);
        UiKit.Stretch(root);
        return new SurfaceBox
        {
            Shadow = UiFill("Shadow", root, Color.clear),
            Border = UiFill("Border", root, Color.clear),
            Surface = UiFill("Surface", root, Color.clear)
        };
    }

    // Text in the selected support language (translated font, RTL alignment).
    private Text UiSupportText(string name, Transform parent, bool centered)
    {
        var text = UiKit.Label(name, parent, "", centered ? 19 : 16, Color.white,
            centered ? TextAnchor.MiddleCenter : TextAnchor.UpperLeft);
        text.horizontalOverflow = HorizontalWrapMode.Overflow;
        text.verticalOverflow = VerticalWrapMode.Overflow;
        return text;
    }

    // Pass a different size/alignment here instead of overwriting it afterwards: changing it
    // back and forth would regenerate the text every frame.
    private void StyleSupportText(Text text, bool centered, int size = 0, TextAnchor? alignment = null)
    {
        text.font = SupportLanguages.FontFor(SupportLanguages.Selected);
        text.fontSize = size > 0 ? size : centered ? 19 : 16;
        text.fontStyle = FontStyle.Normal;
        text.alignment = alignment.HasValue ? alignment.Value : centered ? TextAnchor.MiddleCenter :
            SupportLanguages.IsRightToLeft ? TextAnchor.UpperRight : TextAnchor.UpperLeft;
    }

    // Line wrapping for support text measured with the same font/size the Text renders,
    // through a GUIStyle used only as a font measurer (no OnGUI involved).
    private string UiSupportLayout(string source, float width, bool translate = true, int fontSize = 16)
    {
        if (uiMeasureStyle == null) uiMeasureStyle = new GUIStyle { wordWrap = false, richText = false };
        uiMeasureStyle.font = SupportLanguages.FontFor(SupportLanguages.Selected);
        uiMeasureStyle.fontSize = fontSize;
        return SupportTextLayout.Wrap(translate ? SupportLanguages.Text(source) : source, uiMeasureStyle, width, SupportLanguages.IsRightToLeft);
    }

    private static float PreferredHeight(Text text, float width)
    {
        var settings = text.GetGenerationSettings(new Vector2(width, 0));
        return text.cachedTextGeneratorForLayout.GetPreferredHeight(text.text, settings) / text.pixelsPerUnit;
    }

    // Mouse wheel scrolling for a uGUI viewport.
    private float WheelScroll(Rect viewport)
    {
        if (controls.UsesTouch || Mouse.current == null || !viewport.Contains(ToUI(GameInput.mousePosition))) return 0;
        float wheel = Mouse.current.scroll.ReadValue().y;
        if (Mathf.Abs(wheel) >= 10) wheel /= 120; // platforms reporting 120 per notch
        return -wheel * 40;
    }

    // Straight or diagonal line as one rotated image (UI units, top-left origin).
    private static void PlaceLine(Image image, Vector2 from, Vector2 to, Color color, float thickness = 2)
    {
        Vector2 delta = to - from;
        var rect = image.rectTransform;
        Vector2 corner = new Vector2(0, 1), pivot = new Vector2(0, .5f);
        Vector2 position = new Vector2(from.x, -from.y), size = new Vector2(delta.magnitude, thickness);
        Quaternion turn = Quaternion.Euler(0, 0, Mathf.Atan2(-delta.y, delta.x) * Mathf.Rad2Deg);
        if (rect.anchorMin != corner) rect.anchorMin = corner;
        if (rect.anchorMax != corner) rect.anchorMax = corner;
        if (rect.pivot != pivot) rect.pivot = pivot;
        if (rect.anchoredPosition != position) rect.anchoredPosition = position;
        if (rect.sizeDelta != size) rect.sizeDelta = size;
        if (rect.localRotation != turn) rect.localRotation = turn;
        image.sprite = null; image.type = Image.Type.Simple; image.color = color;
    }

    // Press-and-release inside a UI rect (mouse or one finger).
    private sealed class UiClick
    {
        private bool mousePressed;
        private int finger = int.MinValue;
        private Vector2 pressedAt;
        private const float DragCancel = 12; // UI units
        public bool Pressed => mousePressed || finger != int.MinValue;
        public void Reset() { mousePressed = false; finger = int.MinValue; }
        public bool Poll(RoomExperience owner, Rect ui)
        {
            bool clicked = false;
            Vector2 mouse = owner.ToUI(GameInput.mousePosition);
            if (GameInput.GetMouseButtonDown(0) && ui.Contains(mouse)) { mousePressed = true; pressedAt = mouse; }
            if (GameInput.GetMouseButtonUp(0))
            {
                clicked |= mousePressed && ui.Contains(mouse) && (mouse - pressedAt).magnitude <= DragCancel;
                mousePressed = false;
            }
            for (int i = 0; i < GameInput.touchCount; i++)
            {
                var touch = GameInput.GetTouch(i);
                Vector2 point = owner.ToUI(touch.position);
                if (touch.phase == TouchPhase.Began && finger == int.MinValue && ui.Contains(point)) { finger = touch.fingerId; pressedAt = point; }
                else if (touch.fingerId == finger && (touch.phase == TouchPhase.Ended || touch.phase == TouchPhase.Canceled))
                {
                    clicked |= touch.phase == TouchPhase.Ended && ui.Contains(point) && (point - pressedAt).magnitude <= DragCancel;
                    finger = int.MinValue;
                }
            }
            return clicked;
        }
    }

    private bool PointerOver(Rect ui) => ui.Contains(ToUI(GameInput.mousePosition));

    private static Rect Intersect(Rect a, Rect b)
    {
        float xMin = Mathf.Max(a.xMin, b.xMin), yMin = Mathf.Max(a.yMin, b.yMin);
        float xMax = Mathf.Min(a.xMax, b.xMax), yMax = Mathf.Min(a.yMax, b.yMax);
        return xMax > xMin && yMax > yMin ? Rect.MinMaxRect(xMin, yMin, xMax, yMax) : default;
    }

    // Clipped scroll area: a masked viewport and a top-left content rect moved by scroll.y.
    private sealed class ScrollUi { public RectTransform Viewport, Content; }
    private ScrollUi BuildScroll(string name, Transform parent)
    {
        var scroll = new ScrollUi { Viewport = UiKit.Rect(name, parent) };
        scroll.Viewport.gameObject.AddComponent<RectMask2D>();
        scroll.Content = UiKit.Rect("Content", scroll.Viewport);
        return scroll;
    }
    // Clamps the scroll position to the content and returns the content→UI offset.
    private Vector2 SyncScroll(ScrollUi scroll, Rect viewport, float contentWidth, float contentHeight, ref Vector2 position)
    {
        position.y = Mathf.Clamp(position.y + WheelScroll(viewport), 0, Mathf.Max(0, contentHeight - viewport.height));
        PlaceUi(scroll.Viewport, viewport);
        PlaceUi(scroll.Content, new Rect(0, -position.y, contentWidth, contentHeight));
        return new Vector2(viewport.x, viewport.y - position.y);
    }

    // A two-stroke check mark.
    private sealed class CheckUi { public Image A, B; }
    private CheckUi BuildCheck(string name, Transform parent) =>
        new CheckUi { A = UiKit.Panel(name, parent, UiAccent), B = UiKit.Panel(name, parent, UiAccent) };
    private static void PlaceCheck(CheckUi check, Rect rect, bool visible)
    {
        SetActive(check.A, visible); SetActive(check.B, visible);
        if (!visible) return;
        PlaceLine(check.A, new Vector2(rect.x + 2, rect.center.y), new Vector2(rect.x + 7, rect.yMax - 3), UiAccent);
        PlaceLine(check.B, new Vector2(rect.x + 7, rect.yMax - 3), new Vector2(rect.xMax - 1, rect.y + 3), UiAccent);
    }

    // Menu button: surface box, tinted fill and support-language caption.
    private sealed class MenuButtonUi
    {
        public RectTransform Root;
        public SurfaceBox Box;
        public Image Fill;
        public Text Caption;
        public readonly UiClick Click = new UiClick();
    }

    private MenuButtonUi BuildMenuButton(string name, Transform parent)
    {
        var button = new MenuButtonUi { Root = UiKit.Rect(name, parent) };
        UiKit.Stretch(button.Root);
        button.Box = UiSurfaceGroup("Box", button.Root);
        button.Fill = UiFill("Fill", button.Root, Color.clear);
        button.Caption = UiSupportText("Caption", button.Root, true);
        return button;
    }

    // Draws the button at rect and returns true when it was clicked this frame.
    // rect is in the button parent's space; offset/clip map it to UI space inside a scroll area.
    private bool SyncMenuButton(MenuButtonUi button, Rect rect, string caption, bool primary, bool focused, bool translate = false,
        Vector2 offset = default, Rect? clip = null, bool interactive = true)
    {
        Rect hit = new Rect(rect.position + offset, rect.size);
        if (clip.HasValue) hit = Intersect(hit, clip.Value);
        bool hover = interactive && hit.width > 0 && PointerOver(hit);
        bool clicked = interactive && hit.width > 0 && button.Click.Poll(this, hit);
        if (!interactive) button.Click.Reset();
        bool press = hover && (button.Click.Pressed || GameInput.GetMouseButton(0));
        button.Box.Place(rect, hover || focused || primary);
        Color fill = primary ? new Color(.085f, .27f, .24f) : new Color(.08f, .12f, .17f);
        if (hover) fill = Color.Lerp(fill, UiAccent, press ? .22f : .10f);
        PlaceFill(button.Fill, new Rect(rect.x + 1, rect.y + 1, rect.width - 2, rect.height - 2), fill);
        StyleSupportText(button.Caption, true);
        button.Caption.text = UiSupportLayout(caption, rect.width - 24, translate, 19);
        PlaceUi(button.Caption.rectTransform, rect);
        return clicked;
    }

    // Keyboard focus for uGUI button lists: Tab/Down next, Shift+Tab/Up previous,
    // Enter/Space activates.
    private int KeyboardFocus(int focus, int count, out bool activate)
    {
        activate = false;
        if (count <= 0) return -1;
        bool shift = GameInput.GetKey(Key.LeftShift) || GameInput.GetKey(Key.RightShift);
        if (GameInput.GetKeyDown(Key.DownArrow) || GameInput.GetKeyDown(Key.Tab) && !shift) focus = focus < 0 ? 0 : (focus + 1) % count;
        else if (GameInput.GetKeyDown(Key.UpArrow) || GameInput.GetKeyDown(Key.Tab) && shift) focus = focus < 0 ? count - 1 : (focus + count - 1) % count;
        if (focus >= 0 && (GameInput.GetKeyDown(Key.Enter) || GameInput.GetKeyDown(Key.NumpadEnter) || GameInput.GetKeyDown(Key.Space)))
            activate = true;
        return focus;
    }

    private void DestroyUiLayer()
    {
        if (uiCanvas != null) Destroy(uiCanvas.gameObject);
    }
}
