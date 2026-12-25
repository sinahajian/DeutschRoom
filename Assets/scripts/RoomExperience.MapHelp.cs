using UnityEngine;
using UnityEngine.UI;

public sealed partial class RoomExperience
{
    private MapTargetHelp mapHelp;
    private bool mapHelpUnavailable;
    public Rect MapHelpButtonRect => new Rect(18, 86, Mathf.Min(220, (UIArea.width - 46) * .56f), 44);
    private Rect MapCloseButtonRect => new Rect(MapHelpButtonRect.xMax + 10, 86, Mathf.Min(170, UIArea.width - MapHelpButtonRect.xMax - 28), 44);
    private Rect MapHelpBannerRect => new Rect((UIArea.width - Mathf.Max(220, Mathf.Min(440, UIArea.width - 330))) / 2,
        UIArea.width < 700 ? LessonMinimap.Layout(UIArea.width).yMax + 12 : 94,
        Mathf.Max(220, Mathf.Min(440, UIArea.width - 330)), 100);
    private bool ShowWorldHelpBanner => mapHelp != null && mapHelp.Active && !MenuOpen && !TutorialOpen && !ModalOpen &&
        !mapExpanded && !TaskNoticeVisible && !FeedbackVisible && string.IsNullOrEmpty(player.IdentifiedName);
    private void ToggleMapHelp()
    {
        if (mapHelp.Active) { mapHelp.Clear(); mapHelpUnavailable = false; return; }
        mapHelpUnavailable = !mapHelp.Show();
        if (!mapHelpUnavailable)
        {
            mapExpanded = false;
            transitionElapsed = TaskNoticeDuration; noticeHeld = false;
            controls.RefreshContext();
        }
    }
    // Minimap / expanded map, its help controls and the world help banner (uGUI).
    private sealed class MapUi
    {
        public RectTransform Root, MapRoot, Controls, Banner;
        public Image Backdrop, BannerFill, BannerAccent;
        public SurfaceBox HelpBox, CloseBox;
        public Text Help, Close, Explanation, Location, Instruction;
        public readonly Image[] Direction = new Image[3];
    }
    private MapUi mapUi;
    private static readonly Color HelpBlue = new Color(.10f, .58f, 1);

    private void BuildMap()
    {
        var ui = mapUi = new MapUi { Root = UiKit.Rect("Map", layerMap) };
        UiKit.Stretch(ui.Root);
        ui.MapRoot = UiKit.Rect("Floor plan", ui.Root); UiKit.Stretch(ui.MapRoot);
        ui.Backdrop = UiFill("Backdrop", ui.MapRoot, Color.clear);
        ui.Controls = UiKit.Rect("Map help", ui.Root); UiKit.Stretch(ui.Controls);
        ui.HelpBox = UiSurfaceGroup("Help", ui.Controls);
        ui.Help = UiSupportText("Help caption", ui.Controls, true);
        ui.CloseBox = UiSurfaceGroup("Close map", ui.Controls);
        ui.Close = UiSupportText("Close caption", ui.Controls, true);
        ui.Explanation = UiSupportText("Explanation", ui.Controls, true);
        ui.Banner = UiKit.Rect("World help", ui.Root); UiKit.Stretch(ui.Banner);
        ui.BannerFill = UiFill("Fill", ui.Banner, Color.clear);
        ui.BannerAccent = UiFill("Accent", ui.Banner, Color.clear);
        ui.Location = UiSupportText("Location", ui.Banner, false);
        ui.Instruction = UiSupportText("Instruction", ui.Banner, false);
        for (int i = 0; i < 3; i++) ui.Direction[i] = UiKit.Panel("Direction", ui.Banner, HelpBlue);
    }

    private void SyncMap(bool hud)
    {
        if (!hud) { if (mapUi != null) SetActive(mapUi.Root, false); return; }
        if (mapUi == null) BuildMap();
        var ui = mapUi;
        SetActive(ui.Root, true);
        Rect area = UIArea;
        bool map = ShowMapTools && (!ModalOpen || tutorialOpen);
        SetActive(ui.MapRoot, map);
        if (map)
        {
            SetActive(ui.Backdrop, mapExpanded);
            if (mapExpanded) PlaceFill(ui.Backdrop, new Rect(0, 80, area.width, area.height - 80), new Color(.025f, .065f, .09f, .97f));
            minimap.Sync(ui.MapRoot, MinimapRect);
        }
        bool help = map && mapExpanded && mapHelp != null && !TutorialOpen && !ModalOpen;
        SetActive(ui.Controls, help);
        if (help)
        {
            // Gameplay pointer routing owns these controls, once per fresh press.
            ui.HelpBox.Place(MapHelpButtonRect, mapHelp.Active);
            SyncMapCaption(ui.Help, MapHelpButtonRect, mapHelp.Active ? "Hide help" : "Help");
            ui.CloseBox.Place(MapCloseButtonRect, false);
            SyncMapCaption(ui.Close, MapCloseButtonRect, "Close map");
            Rect explanation = new Rect(18, area.height - 70, area.width - 36, 58);
            StyleSupportText(ui.Explanation, true);
            ui.Explanation.text = UiSupportLayout(mapHelpUnavailable ?
                "There is no physical target in this step. Follow the task instruction." :
                "Help highlights the target in blue, even behind walls and doors.", explanation.width, true, 19);
            PlaceUi(ui.Explanation.rectTransform, explanation);
        }
        SyncWorldHelpBanner(ui, ShowWorldHelpBanner);
    }

    private void SyncMapCaption(Text text, Rect rect, string key)
    {
        StyleSupportText(text, true, 16);
        text.text = UiSupportLayout(key, rect.width - 16, true, 16);
        PlaceUi(text.rectTransform, rect);
    }

    private void SyncWorldHelpBanner(MapUi ui, bool visible)
    {
        SetActive(ui.Banner, visible);
        if (!visible) return;
        Rect rect = MapHelpBannerRect;
        PlaceFill(ui.BannerFill, rect, panel);
        PlaceFill(ui.BannerAccent, new Rect(rect.x, rect.y, 3, rect.height), HelpBlue);
        string location = string.IsNullOrEmpty(mapHelp.RoomKey) ? "" : SupportLanguages.Text(mapHelp.RoomKey) + " · ";
        Rect top = new Rect(rect.x + 14, rect.y + 4, rect.width - 58, 30), body = new Rect(rect.x + 14, rect.y + 35, rect.width - 28, 62);
        StyleSupportText(ui.Location, false);
        ui.Location.text = UiSupportLayout(mapHelp.HasTarget ? location + mapHelp.Distance.ToString("0.0") + " m" : SupportLanguages.Text("Help"), top.width, false);
        PlaceUi(ui.Location.rectTransform, top);
        StyleSupportText(ui.Instruction, false);
        ui.Instruction.text = UiSupportLayout(mapHelp.InstructionKey, body.width);
        PlaceUi(ui.Instruction.rectTransform, body);
        for (int i = 0; i < 3; i++) SetActive(ui.Direction[i], mapHelp.HasTarget);
        if (!mapHelp.HasTarget) return;
        Vector2 centre = new Vector2(rect.xMax - 24, rect.y + 18);
        Vector2 direction = new Vector2(Mathf.Sin(mapHelp.DirectionAngle), -Mathf.Cos(mapHelp.DirectionAngle));
        Vector2 side = new Vector2(-direction.y, direction.x);
        PlaceLine(ui.Direction[0], centre - direction * 7, centre + direction * 7, HelpBlue);
        PlaceLine(ui.Direction[1], centre + direction * 7, centre + direction * 2 + side * 4, HelpBlue);
        PlaceLine(ui.Direction[2], centre + direction * 7, centre + direction * 2 - side * 4, HelpBlue);
    }
}
