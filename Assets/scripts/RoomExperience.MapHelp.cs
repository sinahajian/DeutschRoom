using UnityEngine;

public sealed partial class RoomExperience
{
    private MapTargetHelp mapHelp;
    private bool mapHelpUnavailable;
    public Rect MapHelpButtonRect => new Rect(18, 86, Mathf.Min(220, (UIArea.width - 46) * .56f), 44);
    private Rect MapCloseButtonRect => new Rect(MapHelpButtonRect.xMax + 10, 86, Mathf.Min(170, UIArea.width - MapHelpButtonRect.xMax - 28), 44);
    private GUIStyle mapHelpButtonStyle;
    private Rect MapHelpBannerRect => new Rect((UIArea.width - Mathf.Max(220, Mathf.Min(440, UIArea.width - 330))) / 2,
        UIArea.width < 700 ? LessonMinimap.Layout(UIArea.width).yMax + 12 : 94,
        Mathf.Max(220, Mathf.Min(440, UIArea.width - 330)), 100);
    private bool ShowWorldHelpBanner => mapHelp != null && mapHelp.Active && !MenuOpen && !TutorialOpen && !ModalOpen &&
        !mapExpanded && !TaskNoticeVisible && !FeedbackVisible && string.IsNullOrEmpty(player.IdentifiedName);
    private void DrawMapHelpControls()
    {
        if (mapHelp == null || TutorialOpen || ModalOpen) return;
        // Gameplay pointer routing owns these controls, once per fresh press.
        UiSurfaceBox(MapHelpButtonRect, mapHelp.Active);
        DrawMapHelpButtonLabel(MapHelpButtonRect, mapHelp.Active ? "Hide help" : "Help");
        UiSurfaceBox(MapCloseButtonRect);
        DrawMapHelpButtonLabel(MapCloseButtonRect, "Close map");
        Rect explanation = new Rect(18, UIArea.height - 70, UIArea.width - 36, 58);
        SupportLabel(explanation, mapHelpUnavailable ?
            "There is no physical target in this step. Follow the task instruction." :
            "Help highlights the target in blue, even behind walls and doors.", true);
    }
    private void DrawMapHelpButtonLabel(Rect rect, string key)
    {
        if (mapHelpButtonStyle == null) mapHelpButtonStyle = new GUIStyle(SupportStyle(true)) { fontSize = 16 };
        mapHelpButtonStyle.font = SupportLanguages.FontFor(SupportLanguages.Selected);
        GUI.Label(rect, SupportLayout(key, mapHelpButtonStyle, rect.width - 16), mapHelpButtonStyle);
    }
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
    private void DrawWorldHelpBanner()
    {
        if (!ShowWorldHelpBanner) return;
        Rect rect = MapHelpBannerRect;
        Fill(rect, panel);
        Fill(new Rect(rect.x, rect.y, 3, rect.height), new Color(.10f, .58f, 1));
        string location = string.IsNullOrEmpty(mapHelp.RoomKey) ? "" : SupportLanguages.Text(mapHelp.RoomKey) + " · ";
        SupportLabel(new Rect(rect.x + 14, rect.y + 4, rect.width - 58, 30),
            mapHelp.HasTarget ? location + mapHelp.Distance.ToString("0.0") + " m" : SupportLanguages.Text("Help"), false, false);
        SupportLabel(new Rect(rect.x + 14, rect.y + 35, rect.width - 28, 62), mapHelp.InstructionKey);
        if (mapHelp.HasTarget)
        {
            Vector2 centre = new Vector2(rect.xMax - 24, rect.y + 18);
            Vector2 direction = new Vector2(Mathf.Sin(mapHelp.DirectionAngle), -Mathf.Cos(mapHelp.DirectionAngle));
            Vector2 side = new Vector2(-direction.y, direction.x);
            UiLine(centre - direction * 7, centre + direction * 7, new Color(.10f, .58f, 1), 2);
            UiLine(centre + direction * 7, centre + direction * 2 + side * 4, new Color(.10f, .58f, 1), 2);
            UiLine(centre + direction * 7, centre + direction * 2 - side * 4, new Color(.10f, .58f, 1), 2);
        }
    }
}
