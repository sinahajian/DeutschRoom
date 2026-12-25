using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

// Gameplay HUD (uGUI): quick menu, task card, action circles, lesson buttons and labels,
// object-name banner and audio warning. TryPointer owns every press on these rects.
public sealed partial class RoomExperience
{
    private float TaskNoticeDuration => TaskNoticeTiming.Duration(player.Learning.TaskSpeech.Length+
        (SupportLanguages.Bilingual?SupportLanguages.Text(TaskSupportSource).Length:0));

    // Rounded fill with one caption.
    private sealed class HudLabel { public Image Fill; public Text Caption; }
    private sealed class HudUi
    {
        public RectTransform Root;
        public HudLabel Menu, Pause, Music, Hear, Part, ReviewHint, Reset, Status, Confirm, Case, Warning, Name;
        public readonly List<HudLabel> Markers = new List<HudLabel>();
        public RectTransform MarkerRoot;
        public SurfaceBox Badge;
        public Image BadgeAccent, BadgeTrack, BadgeProgress;
        public Text BadgeNumber, BadgeHint;
        public RawImage Replay;
        public int BadgeStage = -1;
    }
    private HudUi hudUi;

    private HudLabel BuildHudLabel(string name, Transform parent, bool support, int size = 13, bool bold = false)
    {
        var label = new HudLabel { Fill = UiFill(name, parent, Color.clear) };
        label.Caption = support ? UiSupportText("Caption", label.Fill.transform, true) :
            PanelText("Caption", label.Fill.transform, size, Color.white, TextAnchor.MiddleCenter, bold);
        UiKit.Stretch(label.Caption.rectTransform);
        return label;
    }

    private void BuildHud()
    {
        var ui = hudUi = new HudUi { Root = UiKit.Rect("HUD", layerHud) };
        UiKit.Stretch(ui.Root);
        ui.Menu = BuildHudLabel("Menu", ui.Root, true);
        ui.Pause = BuildHudLabel("Pause", ui.Root, true);
        ui.Music = BuildHudLabel("Music", ui.Root, true);
        ui.Hear = BuildHudLabel("Hear", ui.Root, false);
        ui.Part = BuildHudLabel("Part", ui.Root, false);
        foreach (var circle in new[] { ui.Hear, ui.Part })
        { circle.Fill.sprite = UiKit.CircleSprite; circle.Fill.color = new Color(.12f, .38f, .46f, .9f); }
        ui.Badge = UiSurfaceGroup("Task card", ui.Root);
        ui.BadgeAccent = UiFill("Task accent", ui.Root, Color.clear);
        ui.BadgeNumber = PanelText("Task number", ui.Root, 16, Color.white, TextAnchor.MiddleCenter, true);
        ui.BadgeNumber.horizontalOverflow = HorizontalWrapMode.Overflow;
        ui.Replay = UiKit.Rect("Replay", ui.Root).gameObject.AddComponent<RawImage>();
        ui.Replay.raycastTarget = false;
        ui.BadgeHint = UiSupportText("Task hint", ui.Root, false);
        ui.BadgeTrack = UiFill("Task track", ui.Root, Color.clear);
        ui.BadgeProgress = UiFill("Task progress", ui.Root, Color.clear);
        ui.ReviewHint = BuildHudLabel("Show target", ui.Root, false);
        ui.Reset = BuildHudLabel("Reset practice", ui.Root, false);
        ui.Status = BuildHudLabel("Scenario status", ui.Root, false);
        ui.Status.Caption.rectTransform.offsetMin = new Vector2(8, 4);
        ui.Status.Caption.rectTransform.offsetMax = new Vector2(-8, -4);
        ui.Confirm = BuildHudLabel("Confirm", ui.Root, false);
        ui.MarkerRoot = UiKit.Rect("Zone labels", ui.Root); UiKit.Stretch(ui.MarkerRoot);
        ui.Case = BuildHudLabel("Open case", ui.Root, false);
        ui.Warning = BuildHudLabel("Audio warning", ui.Root, false);
        ui.Warning.Caption.rectTransform.offsetMin = new Vector2(12, 4);
        ui.Warning.Caption.rectTransform.offsetMax = new Vector2(-12, -4);
        ui.Name = BuildHudLabel("Object name", ui.Root, false, 24, true);
        ui.Name.Caption.verticalOverflow = VerticalWrapMode.Overflow;
    }

    private static void SyncHudLabel(HudLabel label, bool visible, Rect rect, string text, Color fill)
    {
        SetActive(label.Fill, visible);
        if (!visible) return;
        PlaceFill(label.Fill, rect, fill);
        label.Caption.text = text;
    }

    private void SyncHudSupport(HudLabel label, bool visible, Rect rect, string source)
    {
        SetActive(label.Fill, visible);
        if (!visible) return;
        PlaceFill(label.Fill, rect, panel);
        StyleSupportText(label.Caption, true);
        label.Caption.text = UiSupportLayout(source, rect.width, true, 19);
    }

    private static void SyncHudCircle(HudLabel label, bool visible, Rect rect, string text)
    {
        SetActive(label.Fill, visible);
        if (!visible) return;
        PlaceUi(label.Fill.rectTransform, rect);
        label.Caption.text = text;
    }

    private void SyncHud(bool show)
    {
        if (!show) { if (hudUi != null) SetActive(hudUi.Root, false); return; }
        if (hudUi == null) BuildHud();
        var ui = hudUi;
        SetActive(ui.Root, true);
        Rect area = UIArea;
        var learning = player.Learning;
        SyncHudSupport(ui.Menu, true, QuickMenuRect, "Menu");
        SyncHudSupport(ui.Pause, quickMenuOpen, PauseRect, "Pause");
        SyncHudSupport(ui.Music, quickMenuOpen, MusicRect, music.MusicEnabled ? "Music on" : "Music off");
        bool circles = !controls.UsesTouch && !mapExpanded;
        SyncHudCircle(ui.Hear, circles && ShowNameTools && player.CanIdentify, HearRect, "Anhören");
        SyncHudCircle(ui.Part, circles && ShowDetailTools && player.CanIdentifyPart, PartRect, "Detail");
        SyncTaskBadge(ui);
        SyncHudLabel(ui.ReviewHint, !mapExpanded && learning.IsReviewTask && !learning.ReviewHintRequested, ReviewHintRect,
            controls.UsesTouch ? "Ziel zeigen" : "Ziel zeigen (H)", panel);
        SyncHudLabel(ui.Reset, !mapExpanded && (learning.IsPlacementTask || learning.IsScenarioTask) && !ModalOpen,
            PlacementResetRect, "Neu anordnen", panel);
        SyncScenarioHud(ui, !mapExpanded && learning.IsScenarioTask && !ModalOpen);
        SyncHudLabel(ui.Case, learning.IsScenarioTask && learning.ScenarioSession.HasCase && !CaseReaderOpen, CaseButtonRect, "Fall lesen / hören", panel);

        bool warn = presentation.ShowAudioWarning && !ModalOpen && !FeedbackVisible && !TaskNoticeVisible;
        float warningWidth = Mathf.Min(540, area.width - 36);
        SyncHudLabel(ui.Warning, warn, new Rect((area.width - warningWidth) / 2, 180, warningWidth, 58),
            warn ? presentation.WarningText + "  Einstellungen öffnen" : null, new Color(.35f, .19f, .06f, .98f));

        string identified = player.IdentifiedName;
        bool named = !mapExpanded && !ModalOpen && (presentation.ShowText || player.PointerNameVisible) && !FeedbackVisible && !string.IsNullOrEmpty(identified);
        float nameWidth = Mathf.Max(Mathf.Min(220, area.width - 36), Mathf.Min(360, area.width - (ShowMapTools ? 320 : 36)));
        float nameTop = ShowMapTools && area.width < 700 ? MinimapRect.yMax + 10 : 94;
        if (named) ui.Name.Caption.fontSize = identified.Contains("\n") ? 18 : 24;
        SyncHudLabel(ui.Name, named, new Rect((area.width - nameWidth) / 2, nameTop, nameWidth, 58), identified, panel);
    }

    private void SyncTaskBadge(HudUi ui)
    {
        var learning = player.Learning;
        bool hover = PointerOver(TaskRect);
        ui.Badge.Place(TaskRect, hover);
        PlaceFill(ui.BadgeAccent, new Rect(TaskRect.x + 1, TaskRect.y + 12, 3, TaskRect.height - 24), UiAccent);
        int stage = learning.IsComplete ? int.MaxValue : learning.Stage;
        if (ui.BadgeStage != stage)
        {
            ui.BadgeStage = stage;
            ui.BadgeNumber.text = learning.IsComplete ? "Geschafft!" : "Aufgabe " + (learning.Stage + 1);
        }
        PlaceUi(ui.BadgeNumber.rectTransform, new Rect(TaskRect.x + 12, TaskRect.y + 7, TaskRect.width - 50, 24));
        ui.Replay.texture = ReplayIcon;
        ui.Replay.color = hover ? UiAccent : UiMuted;
        PlaceUi(ui.Replay.rectTransform, new Rect(TaskRect.xMax - 36, TaskRect.y + 10, 26, 26));
        StyleSupportText(ui.BadgeHint, false, 12, SupportLanguages.IsRightToLeft ? TextAnchor.MiddleRight : TextAnchor.MiddleLeft);
        ui.BadgeHint.color = UiMuted;
        ui.BadgeHint.text = UiSupportLayout("Repeat instruction", TaskRect.width - 24, true, 12);
        PlaceUi(ui.BadgeHint.rectTransform, new Rect(TaskRect.x + 12, TaskRect.y + 29, TaskRect.width - 24, 19));
        float progress = learning.IsComplete ? 1 : (float)learning.Stage / Mathf.Max(1, learning.TotalStages);
        PlaceFill(ui.BadgeTrack, new Rect(TaskRect.x + 12, TaskRect.yMax - 6, TaskRect.width - 24, 2), UiBorder);
        SetActive(ui.BadgeProgress, progress > 0);
        PlaceFill(ui.BadgeProgress, new Rect(TaskRect.x + 12, TaskRect.yMax - 6, (TaskRect.width - 24) * progress, 2), UiAccent);
    }

    private void SyncScenarioHud(HudUi ui, bool visible)
    {
        var session = visible ? player.Learning.ScenarioSession : null;
        SyncHudLabel(ui.Status, visible && !FeedbackVisible, ScenarioStatusRect, visible ? session.Status : null, panel);
        bool confirm = visible && player.Learning.ScenarioNeedsConfirmation;
        SyncHudLabel(ui.Confirm, confirm, ScenarioConfirmRect,
            confirm ? session.ConfirmationLabel + (controls.UsesTouch ? "" : " (T)") : null, panel);
        int used = 0;
        if (visible && scenarioCamera == null) scenarioCamera = player.GetComponentInChildren<Camera>();
        if (visible && scenarioCamera != null && !FeedbackVisible)
            foreach (var marker in session.Labels)
            {
                // The camera moves in Update, so these positions match the rendered frame.
                Vector3 screen = scenarioCamera.WorldToScreenPoint(marker.point);
                if (screen.z <= 0) continue;
                Vector2 point = ToUI(new Vector2(screen.x, screen.y));
                var rect = new Rect(point.x - 65, point.y - 14, 130, 28);
                if (rect.Overlaps(ScenarioStatusRect)) continue;
                if (used == ui.Markers.Count) ui.Markers.Add(BuildHudLabel("Zone label", ui.MarkerRoot, false));
                SyncHudLabel(ui.Markers[used++], true, rect, marker.label, panel);
            }
        for (int i = used; i < ui.Markers.Count; i++) SetActive(ui.Markers[i].Fill, false);
    }
}
