using UnityEngine;
using UnityEngine.UI;

// Task notice, feedback/caption, case reader and answer panel (uGUI). Layout rects such as
// taskNoticeRect, feedbackRect and the viewports are computed here each frame; TryPointer
// and HandleHelpTextDrag keep using them for dismissal, holding and finger scrolling.
public sealed partial class RoomExperience
{
    private sealed class NoticeUi
    {
        public RectTransform Root;
        public CanvasGroup Group;
        public SurfaceBox Box, CloseBox;
        public Image Chip, Dot, CloseFill, Divider, Track, Progress;
        public RawImage Cross;
        public Text Step, German, SupportHeading, Translation, Help;
        public ScrollUi Scroll;
    }
    private sealed class FeedbackUi
    {
        public RectTransform Root;
        public SurfaceBox Box;
        public ScrollUi Scroll;
        public Text German, Translation;
        public Image Divider;
    }
    private sealed class CaseUi
    {
        public RectTransform Root;
        public Image Panel, CloseFill;
        public Text Title, Close, Page;
        public ScrollUi Scroll;
        public readonly Image[] ButtonFills = new Image[3];
        public readonly Text[] ButtonCaptions = new Text[3];
    }
    private sealed class AnswerUi
    {
        public RectTransform Root;
        public SurfaceBox Box;
        public Text Question, Feedback;
        public readonly SurfaceBox[] ChoiceBoxes = new SurfaceBox[3];
        public readonly Text[] Choices = new Text[3];
        public readonly string[] FittedText = new string[3];
        public readonly float[] FittedWidth = new float[3];
    }
    private NoticeUi noticeUi;
    private FeedbackUi feedbackUi;
    private CaseUi caseUi;
    private AnswerUi answerUi;

    private void SyncPanels(bool hud)
    {
        SyncCaseReader(hud && CaseReaderOpen);
        SyncAnswerPanel(hud && !CaseReaderOpen && (GrammarAnswerOpen || DialogueOpen));
        SyncFeedback(hud && !mapExpanded && !ModalOpen && FeedbackVisible);
        SyncTaskNotice(hud && !TutorialOpen && !mapExpanded && !ModalOpen && TaskNoticeVisible);
    }

    private Text PanelText(string name, Transform parent, int size, Color color, TextAnchor alignment, bool bold = false)
    {
        var text = UiKit.Label(name, parent, "", size, color, alignment);
        text.fontStyle = bold ? FontStyle.Bold : FontStyle.Normal;
        return text;
    }

    // ---------- Task notice ----------
    private void BuildTaskNotice()
    {
        var ui = noticeUi = new NoticeUi();
        ui.Root = UiKit.Rect("Task notice", layerPanels); UiKit.Stretch(ui.Root);
        ui.Group = ui.Root.gameObject.AddComponent<CanvasGroup>();
        ui.Group.blocksRaycasts = false; ui.Group.interactable = false;
        ui.Box = UiSurfaceGroup("Notice", ui.Root);
        ui.Chip = UiFill("Step chip", ui.Root, Color.clear);
        ui.Dot = UiFill("Dot", ui.Root, Color.clear);
        ui.Step = PanelText("Step", ui.Root, 13, UiMuted, TextAnchor.MiddleLeft);
        ui.Step.horizontalOverflow = HorizontalWrapMode.Overflow;
        ui.CloseBox = UiSurfaceGroup("Close", ui.Root);
        ui.CloseFill = UiFill("Close fill", ui.Root, Color.clear);
        ui.Cross = UiKit.Rect("Cross", ui.Root).gameObject.AddComponent<RawImage>();
        ui.Cross.raycastTarget = false; ui.Cross.color = UiText;
        ui.Scroll = BuildScroll("Text viewport", ui.Root);
        ui.German = PanelText("German", ui.Scroll.Content, 22, UiText, TextAnchor.UpperLeft, true);
        ui.German.verticalOverflow = VerticalWrapMode.Overflow;
        ui.Divider = UiFill("Divider", ui.Scroll.Content, Color.clear);
        ui.SupportHeading = UiSupportText("Support heading", ui.Scroll.Content, false);
        ui.Translation = UiSupportText("Translation", ui.Scroll.Content, false);
        ui.Help = UiSupportText("Help", ui.Root, true);
        ui.Track = UiFill("Progress track", ui.Root, Color.clear);
        ui.Progress = UiFill("Progress", ui.Root, Color.clear);
    }

    private void SyncTaskNotice(bool show)
    {
        if (!show) { if (noticeUi != null) SetActive(noticeUi.Root, false); return; }
        if (noticeUi == null) BuildTaskNotice();
        var ui = noticeUi;
        SetActive(ui.Root, true);
        Rect area = UIArea;
        float width = Mathf.Min(570, area.width - 40), padding = 24, textWidth = width - padding * 2 - 18;
        ui.German.text = player.Learning.TaskSpeech;
        float germanHeight = CachedHeight(ui.German, textWidth);
        StyleSupportText(ui.Translation, false, 18); ui.Translation.color = UiText;
        string translated = SupportLanguages.Bilingual ? UiSupportLayout(TaskSupportSource, textWidth, true, 18) : "";
        ui.Translation.text = translated;
        float translationHeight = translated.Length == 0 ? 0 : CachedHeight(ui.Translation, textWidth);
        float supportHeight = translationHeight == 0 ? 0 : translationHeight + 55;
        float contentHeight = germanHeight + supportHeight;
        float height = Mathf.Min(contentHeight + 112, Mathf.Min(420, Mathf.Max(150, area.height - 160)));
        taskNoticeRect = new Rect((area.width - width) / 2, (area.height - height) / 2, width, height);
        ui.Group.alpha = NoticePointerReading ? 1 : Mathf.Min(Mathf.Clamp01(transitionElapsed / .18f), Mathf.Clamp01((TaskNoticeDuration - transitionElapsed) / .5f));
        ui.Box.Place(taskNoticeRect, true);
        Rect chip = new Rect(taskNoticeRect.x + padding, taskNoticeRect.y + 16, Mathf.Min(212, width - 100), 28);
        PlaceFill(ui.Chip, chip, new Color(.09f, .17f, .20f));
        PlaceFill(ui.Dot, new Rect(chip.x + 10, chip.y + 10, 7, 7), UiAccent);
        ui.Step.text = transitionComplete ? "Geschafft!" : "Aufgabe " + (transitionStage + 1) + " / " + player.Learning.TotalStages;
        PlaceUi(ui.Step.rectTransform, new Rect(chip.x + 25, chip.y, chip.width - 29, chip.height));
        ui.CloseBox.Place(NoticeCloseRect, PointerOver(NoticeCloseRect));
        PlaceFill(ui.CloseFill, new Rect(NoticeCloseRect.x + 2, NoticeCloseRect.y + 2, 40, 40), new Color(.14f, .20f, .25f));
        ui.Cross.texture = CloseCross;
        PlaceUi(ui.Cross.rectTransform, new Rect(NoticeCloseRect.center.x - 10, NoticeCloseRect.center.y - 10, 21, 21));

        Rect viewport = new Rect(taskNoticeRect.x + padding, taskNoticeRect.y + 58, width - padding * 2, height - 110);
        SyncScroll(ui.Scroll, viewport, textWidth, Mathf.Max(viewport.height, contentHeight), ref noticeScroll);
        PlaceUi(ui.German.rectTransform, new Rect(0, 0, textWidth, germanHeight));
        bool support = translationHeight > 0;
        SetActive(ui.Divider, support); SetActive(ui.SupportHeading, support); SetActive(ui.Translation, support);
        if (support)
        {
            PlaceFill(ui.Divider, new Rect(0, germanHeight + 20, textWidth, 1), UiBorder);
            string heading = transitionComplete ? SupportLanguages.Names[(int)SupportLanguages.Selected] :
                SupportLanguages.Text("Stage") + " " + SupportStageNumber(transitionStage + 1);
            StyleSupportText(ui.SupportHeading, false, 13); ui.SupportHeading.color = UiAccent;
            ui.SupportHeading.text = UiSupportLayout(heading, textWidth, false, 13);
            PlaceUi(ui.SupportHeading.rectTransform, new Rect(0, germanHeight + 30, textWidth, 22));
            PlaceUi(ui.Translation.rectTransform, new Rect(0, germanHeight + 55, textWidth, translationHeight));
        }
        string help = noticeHeld ? "Take your time" : controls.UsesTouch ?
            (contentHeight > viewport.height ? "Hold and scroll to read · X or outside to close" : "Hold to read · X or outside to close") :
            "Alt + scroll to read · X or outside to close";
        StyleSupportText(ui.Help, true, 12); ui.Help.color = UiMuted;
        ui.Help.text = UiSupportLayout(help, width - padding * 2, true, 12);
        PlaceUi(ui.Help.rectTransform, new Rect(taskNoticeRect.x + padding, taskNoticeRect.yMax - 43, width - padding * 2, 28));
        float progress = transitionComplete ? 1 : (float)transitionStage / Mathf.Max(1, player.Learning.TotalStages);
        PlaceFill(ui.Track, new Rect(taskNoticeRect.x + padding, taskNoticeRect.yMax - 12, width - padding * 2, 3), UiBorder);
        SetActive(ui.Progress, progress > 0);
        PlaceFill(ui.Progress, new Rect(taskNoticeRect.x + padding, taskNoticeRect.yMax - 12, (width - padding * 2) * progress, 3), UiAccent);
    }

    // ---------- Feedback / caption ----------
    private void BuildFeedback()
    {
        var ui = feedbackUi = new FeedbackUi();
        ui.Root = UiKit.Rect("Feedback", layerPanels); UiKit.Stretch(ui.Root);
        ui.Box = UiSurfaceGroup("Box", ui.Root);
        ui.Scroll = BuildScroll("Text viewport", ui.Root);
        ui.German = PanelText("German", ui.Scroll.Content, 18, UiText, TextAnchor.UpperLeft);
        ui.German.verticalOverflow = VerticalWrapMode.Overflow;
        ui.Divider = UiFill("Divider", ui.Scroll.Content, Color.clear);
        ui.Translation = UiSupportText("Translation", ui.Scroll.Content, false);
    }

    private void SyncFeedback(bool show)
    {
        if (!show) { if (feedbackUi != null) SetActive(feedbackUi.Root, false); return; }
        if (feedbackUi == null) BuildFeedback();
        var ui = feedbackUi;
        SetActive(ui.Root, true);
        Rect area = UIArea;
        string text = FeedbackGerman;
        if (lastFeedbackText != text) { lastFeedbackText = text; feedbackScroll = Vector2.zero; }
        float width = Mathf.Min(540, area.width - (ShowMapTools ? 320 : 36));
        width = Mathf.Max(Mathf.Min(220, area.width - 36), width);
        float textWidth = width - 46;
        string source = GermanLessonSpeech.FeedbackEnglish(text);
        StyleSupportText(ui.Translation, false, 17); ui.Translation.color = UiText;
        string translated = SupportLanguages.Bilingual && source != null ? UiSupportLayout(source, textWidth, true, 17) : "";
        ui.German.text = text;
        ui.Translation.text = translated;
        float germanHeight = CachedHeight(ui.German, textWidth);
        float translationHeight = translated.Length == 0 ? 0 : CachedHeight(ui.Translation, textWidth) + 16;
        float contentHeight = germanHeight + translationHeight;
        float top = ShowMapTools && area.width < 700 ? MinimapRect.yMax + 10 : 94;
        float bottom = area.height - 24;
        if (controls.UsesTouch && mobile != null)
        {
            var layout = mobile.Layout;
            void AvoidButton(Rect rect)
            { if (rect.width > 0) bottom = Mathf.Min(bottom, ToUI(new Vector2(rect.xMin, rect.yMax)).y - 10); }
            AvoidButton(layout.InteractButton); AvoidButton(layout.PlaceButton); AvoidButton(layout.RotateButton);
            AvoidButton(layout.HearButton); AvoidButton(layout.PartButton);
            bottom = Mathf.Min(bottom, ToUI(layout.JoystickCenter + Vector2.up * layout.JoystickRadius).y - 10);
        }
        float height = Mathf.Min(contentHeight + 28, Mathf.Max(60, bottom - top));
        feedbackRect = new Rect((area.width - width) / 2, top, width, height);
        ui.Box.Place(feedbackRect, false);
        feedbackViewport = new Rect(feedbackRect.x + 14, feedbackRect.y + 12, width - 28, height - 24);
        SyncScroll(ui.Scroll, feedbackViewport, textWidth, Mathf.Max(contentHeight, feedbackViewport.height), ref feedbackScroll);
        PlaceUi(ui.German.rectTransform, new Rect(0, 0, textWidth, germanHeight));
        bool support = translationHeight > 0;
        SetActive(ui.Divider, support); SetActive(ui.Translation, support);
        if (support)
        {
            PlaceFill(ui.Divider, new Rect(0, germanHeight + 7, textWidth, 1), UiBorder);
            PlaceUi(ui.Translation.rectTransform, new Rect(0, germanHeight + 16, textWidth, translationHeight - 16));
        }
    }

    // ---------- Case reader ----------
    private void BuildCaseReader()
    {
        var ui = caseUi = new CaseUi();
        ui.Root = UiKit.Rect("Case reader", layerPanels); UiKit.Stretch(ui.Root);
        ui.Panel = UiFill("Panel", ui.Root, Color.clear);
        ui.Title = PanelText("Title", ui.Root, 13, Color.white, TextAnchor.MiddleCenter);
        ui.CloseFill = UiFill("Back to task", ui.Root, Color.clear);
        ui.Close = PanelText("Caption", ui.CloseFill.transform, 13, Color.white, TextAnchor.MiddleCenter);
        UiKit.Stretch(ui.Close.rectTransform);
        ui.Scroll = BuildScroll("Case text", ui.Root);
        ui.Page = PanelText("Page", ui.Scroll.Content, 17, Color.white, TextAnchor.UpperLeft);
        ui.Page.verticalOverflow = VerticalWrapMode.Overflow;
        for (int i = 0; i < 3; i++)
        {
            ui.ButtonFills[i] = UiFill("Page button", ui.Root, Color.clear);
            ui.ButtonCaptions[i] = PanelText("Caption", ui.ButtonFills[i].transform, 13, Color.white, TextAnchor.MiddleCenter);
            UiKit.Stretch(ui.ButtonCaptions[i].rectTransform);
        }
    }

    private void SyncCaseReader(bool show)
    {
        if (!show) { if (caseUi != null) SetActive(caseUi.Root, false); return; }
        if (caseUi == null) BuildCaseReader();
        var ui = caseUi;
        SetActive(ui.Root, true);
        var session = player.Learning.ScenarioSession;
        Color button = new Color(.15f, .35f, .39f, 1);
        PlaceFill(ui.Panel, GrammarPanel, panel);
        ui.Title.text = session.CaseTitle + " · " + (session.CasePageIndex + 1) + " / " + session.CasePageCount;
        PlaceUi(ui.Title.rectTransform, new Rect(GrammarPanel.x + 12, GrammarPanel.y + 6, GrammarPanel.width - 135, 34));
        SetActive(ui.CloseFill, session.CanCloseCase);
        if (session.CanCloseCase) { PlaceFill(ui.CloseFill, CaseCloseRect, button); ui.Close.text = "Zur Aufgabe"; }
        if (lastCaseText != session.CurrentCasePage) { lastCaseText = session.CurrentCasePage; caseTextScroll = Vector2.zero; }
        caseTextViewport = new Rect(GrammarPanel.x + 14, GrammarPanel.y + 44, GrammarPanel.width - 28, 184);
        float caseWidth = caseTextViewport.width - 20;
        ui.Page.text = session.CurrentCasePage;
        float caseHeight = Mathf.Max(caseTextViewport.height, CachedHeight(ui.Page, caseWidth));
        SyncScroll(ui.Scroll, caseTextViewport, caseWidth, caseHeight, ref caseTextScroll);
        PlaceUi(ui.Page.rectTransform, new Rect(0, 0, caseWidth, caseHeight));
        string[] captions = { "Zurück", "Anhören", session.CasePageIndex + 1 == session.CasePageCount ? "Zur Aufgabe" : "Weiter" };
        for (int i = 0; i < 3; i++)
        {
            PlaceFill(ui.ButtonFills[i], CasePageButtonRect(i), button);
            ui.ButtonCaptions[i].text = captions[i];
        }
    }

    // ---------- Answer panel (grammar questions and scenario dialogue) ----------
    private void BuildAnswerPanel()
    {
        var ui = answerUi = new AnswerUi();
        ui.Root = UiKit.Rect("Answer panel", layerPanels); UiKit.Stretch(ui.Root);
        ui.Box = UiSurfaceGroup("Box", ui.Root);
        ui.Question = PanelText("Question", ui.Root, 18, Color.white, TextAnchor.MiddleCenter);
        ui.Feedback = PanelText("Feedback", ui.Root, 13, Color.white, TextAnchor.MiddleCenter);
        for (int i = 0; i < 3; i++)
        {
            ui.ChoiceBoxes[i] = UiSurfaceGroup("Choice", ui.Root);
            ui.Choices[i] = PanelText("Choice", ui.Root, 13, Color.white, TextAnchor.MiddleCenter);
        }
    }

    private void SyncAnswerPanel(bool show)
    {
        if (!show) { if (answerUi != null) SetActive(answerUi.Root, false); return; }
        if (answerUi == null) BuildAnswerPanel();
        var ui = answerUi;
        SetActive(ui.Root, true);
        var grammar = player.Learning.GrammarTask;
        var dialogue = DialogueOpen ? player.Learning.ScenarioSession.CurrentStep : null;
        ui.Box.Place(GrammarPanel, false);
        ui.Question.text = dialogue != null ? dialogue.question : grammar.question;
        ui.Feedback.text = dialogue != null ? player.Learning.ScenarioSession.DialogueFeedback : player.Learning.GrammarFeedback;
        string[] choices = dialogue != null ? dialogue.choices : grammar.choices;
        PlaceUi(ui.Question.rectTransform, new Rect(GrammarPanel.x + 12, GrammarPanel.y + 8, GrammarPanel.width - 24, ScenarioAnswers ? 62 : 90));
        PlaceUi(ui.Feedback.rectTransform, new Rect(GrammarPanel.x + 12, GrammarPanel.y + (ScenarioAnswers ? 72 : 98), GrammarPanel.width - 24, ScenarioAnswers ? 40 : 48));
        for (int i = 0; i < 3; i++)
        {
            Rect choiceRect = GrammarChoiceRect(i);
            ui.ChoiceBoxes[i].Place(choiceRect, PointerOver(choiceRect));
            string choice = controls.UsesTouch ? choices[i] : (i + 1) + " · " + choices[i];
            var text = ui.Choices[i];
            // Shrink long answers from 13 down to 10 until they fit, as before.
            if (ui.FittedText[i] != choice || ui.FittedWidth[i] != choiceRect.width)
            {
                ui.FittedText[i] = choice; ui.FittedWidth[i] = choiceRect.width;
                text.text = choice;
                text.fontSize = 13;
                while (text.fontSize > 10 && PreferredHeight(text, choiceRect.width) > choiceRect.height - 4) text.fontSize--;
            }
            PlaceUi(text.rectTransform, choiceRect);
        }
    }

    // Preferred height, recomputed only when the text, width or font size changes.
    private readonly System.Collections.Generic.Dictionary<Text, (string text, float width, int size, Font font, float height)> panelHeights =
        new System.Collections.Generic.Dictionary<Text, (string, float, int, Font, float)>();
    private float CachedHeight(Text text, float width)
    {
        if (panelHeights.TryGetValue(text, out var cached) && cached.text == text.text && cached.width == width &&
            cached.size == text.fontSize && cached.font == text.font) return cached.height;
        float height = PreferredHeight(text, width);
        panelHeights[text] = (text.text, width, text.fontSize, text.font, height);
        return height;
    }
}
