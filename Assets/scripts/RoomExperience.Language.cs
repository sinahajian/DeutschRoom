using UnityEngine;
using UnityEngine.UI;

public sealed partial class RoomExperience
{
    private bool languageChoiceOpen, languageCheckpointOpen;
    private bool checkpointPending;
    private Vector2 languageSettingsScroll;
    public bool LanguageChoiceOpen => languageChoiceOpen;
    public bool LanguageCheckpointOpen => languageCheckpointOpen;

    // Language choice and 50-task checkpoint screens (uGUI). Both fill the safe area and
    // block the game (TryPointer consumes input while they are open).
    private sealed class LanguageUi
    {
        public RectTransform Root, Choice, Checkpoint;
        public Image ChoiceBackground, CheckpointBackground;
        public Text Title, Question;
        public readonly SurfaceBox[] LanguageBoxes = new SurfaceBox[4];
        public readonly Text[] LanguageCaptions = new Text[4];
        public readonly UiClick[] LanguageClicks = { new UiClick(), new UiClick(), new UiClick(), new UiClick() };
        public SurfaceBox CheckpointBox;
        public MenuButtonUi KeepBoth, GermanOnly;
    }
    private LanguageUi languageUi;
    private int languageFocus = -1;

    private void BuildLanguageScreens()
    {
        var ui = languageUi = new LanguageUi();
        ui.Root = UiKit.Rect("Language screens", layerLanguage); UiKit.Stretch(ui.Root);
        ui.Choice = UiKit.Rect("Language choice", ui.Root); UiKit.Stretch(ui.Choice);
        ui.ChoiceBackground = UiFill("Background", ui.Choice, Color.clear);
        ui.Title = UiKit.Label("Title", ui.Choice, "DeutschRoom · Language", 24, Color.white);
        ui.Title.fontStyle = FontStyle.Bold;
        for (int i = 0; i < 4; i++)
        {
            ui.LanguageBoxes[i] = UiSurfaceGroup(SupportLanguages.Names[i], ui.Choice);
            ui.LanguageCaptions[i] = UiKit.Label("Caption", ui.Choice, "", 19, Color.white);
            ui.LanguageCaptions[i].font = SupportLanguages.FontFor((SupportLanguage)i);
            ui.LanguageCaptions[i].horizontalOverflow = HorizontalWrapMode.Overflow;
        }
        ui.Checkpoint = UiKit.Rect("Language checkpoint", ui.Root); UiKit.Stretch(ui.Checkpoint);
        ui.CheckpointBackground = UiFill("Background", ui.Checkpoint, Color.clear);
        ui.CheckpointBox = UiSurfaceGroup("Box", ui.Checkpoint);
        ui.Question = UiSupportText("Question", ui.Checkpoint, false);
        ui.KeepBoth = BuildMenuButton("Continue with both languages", ui.Checkpoint);
        ui.GermanOnly = BuildMenuButton("Continue in German only", ui.Checkpoint);
    }

    private void SyncLanguageScreens()
    {
        bool open = languageChoiceOpen || languageCheckpointOpen;
        if (!open) { if (languageUi != null) SetActive(languageUi.Root, false); languageFocus = -1; return; }
        if (languageUi == null) BuildLanguageScreens();
        var ui = languageUi;
        SetActive(ui.Root, true);
        SetActive(ui.Choice, languageChoiceOpen);
        SetActive(ui.Checkpoint, !languageChoiceOpen);
        Rect area = UIArea;
        if (languageChoiceOpen) SyncLanguageChoice(area); else SyncLanguageCheckpoint(area);
    }

    private void SyncLanguageChoice(Rect area)
    {
        var ui = languageUi;
        PlaceFill(ui.ChoiceBackground, area, panel);
        float width = Mathf.Min(480, area.width - 36), left = (area.width - width) / 2;
        float top = Mathf.Max(8, (area.height - 328) / 2);
        PlaceUi(ui.Title.rectTransform, new Rect(left, top, width, 38));
        languageFocus = KeyboardFocus(languageFocus, 4, out bool activate);
        for (int i = 0; i < 4; i++)
        {
            var language = (SupportLanguage)i;
            var rect = new Rect(left, top + 48 + i * 62, width, 52);
            ui.LanguageBoxes[i].Place(rect, PointerOver(rect) || languageFocus == i);
            if (uiMeasureStyle == null) uiMeasureStyle = new GUIStyle { wordWrap = false, richText = false };
            uiMeasureStyle.font = SupportLanguages.FontFor(language); uiMeasureStyle.fontSize = 19;
            ui.LanguageCaptions[i].text = SupportTextLayout.Wrap(SupportLanguages.Names[i], uiMeasureStyle, width - 24, i == 0 || i == 2);
            PlaceUi(ui.LanguageCaptions[i].rectTransform, rect);
            bool clicked = ui.LanguageClicks[i].Poll(this, rect) || activate && languageFocus == i;
            if (!clicked) continue;
            SupportLanguages.Select(language, player.Learning.Stage);
            languageChoiceOpen = false;
            languageFocus = -1;
            // A migrated player also sees onboarding in the newly selected language.
            tutorialAutoPending = true;
            foreach (var click in ui.LanguageClicks) click.Reset();
            return;
        }
    }

    private void SyncLanguageCheckpoint(Rect area)
    {
        var ui = languageUi;
        PlaceFill(ui.CheckpointBackground, area, panel);
        float width = Mathf.Min(540, area.width - 36), left = (area.width - width) / 2;
        float top = Mathf.Max(12, (area.height - 280) / 2);
        ui.CheckpointBox.Place(new Rect(left - 12, top - 16, width + 24, 272), true);
        Rect question = new Rect(left, top, width, 100);
        StyleSupportText(ui.Question, false);
        ui.Question.text = UiSupportLayout("Keep showing German and your language for the next 50 tasks?", question.width);
        PlaceUi(ui.Question.rectTransform, question);
        languageFocus = KeyboardFocus(languageFocus, 2, out bool activate);
        bool both = SyncMenuButton(ui.KeepBoth, new Rect(left, top + 112, width, 58), "Continue with both languages", true, languageFocus == 0, true) || activate && languageFocus == 0;
        bool german = SyncMenuButton(ui.GermanOnly, new Rect(left, top + 184, width, 58), "Continue in German only", false, languageFocus == 1, true) || activate && languageFocus == 1;
        if (both || german)
        {
            languageFocus = -1;
            ui.KeepBoth.Click.Reset(); ui.GermanOnly.Click.Reset();
            ResolveLanguageCheckpoint(both);
        }
    }
    private void CheckLanguageCheckpoint()
    {
        if (SupportLanguages.AcknowledgedCheckpoint > SupportLanguageRules.Checkpoint(player.Learning.Stage))
            SupportLanguages.ResetCheckpoints();
        if (!SupportLanguages.HasSelection || TutorialOpen || languageChoiceOpen || languageCheckpointOpen) return;
        if (SupportLanguageRules.ShouldAsk(player.Learning.Stage,player.Learning.TotalStages,SupportLanguages.AcknowledgedCheckpoint))
        {
            languageCheckpointOpen=true;
            SetMenu(true);
        }
        checkpointPending=false;
    }
    private void ResolveLanguageCheckpoint(bool keepBoth)
    {
        SupportLanguages.Acknowledge(player.Learning.Stage,keepBoth);
        languageCheckpointOpen=false;
        SetMenu(false);
        player.Learning.RepeatTask();
    }
    private string SupportStageNumber(int number)
    {
        string text=number.ToString();
        if(!SupportLanguages.IsRightToLeft)return text;
        char zero=SupportLanguages.Selected==SupportLanguage.Persian?'\u06f0':'\u0660';
        char[] digits=text.ToCharArray();
        for(int i=0;i<digits.Length;i++)if(digits[i]>='0' && digits[i]<='9')digits[i]=(char)(zero+digits[i]-'0');
        return new string(digits);
    }
    private int textScrollFinger = -1;
    private int textScrollTarget;
    private Rect referenceTextViewport, menuTextViewport, caseTextViewport;
    private Vector2 caseTextScroll;
    private string lastCaseText;
    private void HandleHelpTextDrag()
    {
        noticeHeld=false; feedbackHeld=false;
        if(GameInput.touchCount==0)textScrollFinger=-1;
        if (languageChoiceOpen || languageCheckpointOpen || mapExpanded) { textScrollFinger=-1; return; }
        Rect viewport=default;
        int target=0;
        if(CaseReaderOpen){viewport=caseTextViewport;target=6;}
        else if(FeedbackVisible){viewport=feedbackViewport;target=5;}
        else if(TaskNoticeVisible){viewport=taskNoticeRect;target=1;}
        else if (HandsOnActive)
        {
            Rect card=HandsOnCard;
            viewport=HandsOnTextViewport;target=2;
        }
        else if (tutorialOpen) {viewport=referenceTextViewport;target=2;}
        else if (MenuOpen && settingsOpen)
        {
            float width=Mathf.Min(480,UIArea.width-36);
            viewport=new Rect((UIArea.width-width)/2,12,width,UIArea.height-24);target=3;
        }
        else if(MenuOpen && !resetConfirmation){viewport=menuTextViewport;target=4;}
        if (target==0) {textScrollFinger=-1;return;}
        for (int i=0;i<GameInput.touchCount;i++)
        {
            GameInput.TouchSample touch = GameInput.GetTouch(i);
            if (touch.phase==TouchPhase.Began && textScrollFinger<0 && viewport.Contains(ToUI(touch.position)))
            {textScrollFinger=touch.fingerId;textScrollTarget=target;}
            if (touch.fingerId!=textScrollFinger) continue;
            if(target==5)feedbackHeld=touch.phase!=TouchPhase.Ended && touch.phase!=TouchPhase.Canceled;
            if(target==1)noticeHeld=touch.phase!=TouchPhase.Ended && touch.phase!=TouchPhase.Canceled;
            if (touch.phase==TouchPhase.Moved && textScrollTarget==target)
            {
                float delta=touch.deltaPosition.y/UIScale;
                if(target==1)noticeScroll.y=Mathf.Max(0,noticeScroll.y+delta);
                else if(target==2)tutorialScroll.y=Mathf.Max(0,tutorialScroll.y+delta);
                else if(target==3)languageSettingsScroll.y=Mathf.Max(0,languageSettingsScroll.y+delta);
                else if(target==5)feedbackScroll.y=Mathf.Max(0,feedbackScroll.y+delta);
                else if(target==6)caseTextScroll.y=Mathf.Max(0,caseTextScroll.y+delta);
                else menuScroll.y=Mathf.Max(0,menuScroll.y+delta);
            }
            if (touch.phase==TouchPhase.Ended || touch.phase==TouchPhase.Canceled) textScrollFinger=-1;
        }
    }
    private string TaskSupportSource => player.Learning.IsComplete ?
        "Well done! You have completed the course. You can keep practising freely." : player.Learning.TaskEnglish;
}
