using UnityEngine;
using UnityEngine.UI;

// First steps guide card (HandsOnTutorial): layout rects (shared with TryPointer hit
// testing) and the uGUI card.
public sealed partial class RoomExperience
{
    public Rect HandsOnCard => new Rect(14, 14, Mathf.Min(370, UIArea.width - 140), Mathf.Min(300,UIArea.height*.5f-30));
    public Rect HandsOnSkipRect => new Rect(UIArea.width - 118, 14, 104, 44);
    private Rect HandsOnTextViewport => new Rect(HandsOnCard.x+16,HandsOnCard.y+44,HandsOnCard.width-32,HandsOnCard.height-(HandsOn.Complete?116:76));
    public Rect HandsOnFinishRect => new Rect(HandsOnCard.x + 16, HandsOnCard.yMax - 60, HandsOnCard.width - 32, 44);

    private sealed class HandsOnUi
    {
        public RectTransform Root, Viewport, Content;
        public SurfaceBox Card;
        public Text Stage, Title, Name, Body, Skip, Finish, ActionKey;
        public Image Track, Progress, SkipBackground, FinishBackground, ActionCircle;
        public readonly Image[] Frame = new Image[4];
    }
    private HandsOnUi handsOnUi;

    private void BuildHandsOnCard()
    {
        var ui = handsOnUi = new HandsOnUi();
        ui.Root = UiKit.Rect("First steps card", layerHandsOn);
        UiKit.Stretch(ui.Root);
        ui.Card = UiSurfaceGroup("Card", ui.Root);
        ui.Stage = UiSupportText("Step", ui.Root, false);
        ui.Viewport = UiKit.Rect("Text viewport", ui.Root);
        ui.Viewport.gameObject.AddComponent<RectMask2D>();
        ui.Content = UiKit.Rect("Content", ui.Viewport);
        ui.Title = UiSupportText("Title", ui.Content, false);
        ui.Name = UiKit.Label("German name", ui.Content, "", 24, Color.white);
        ui.Name.fontStyle = FontStyle.Bold;
        ui.Name.verticalOverflow = VerticalWrapMode.Overflow;
        ui.Body = UiSupportText("Body", ui.Content, false);
        ui.Track = UiFill("Progress track", ui.Root, Color.clear);
        ui.Progress = UiFill("Progress", ui.Root, Color.clear);
        ui.SkipBackground = UiFill("Skip", ui.Root, Color.clear);
        ui.Skip = UiSupportText("Caption", ui.SkipBackground.transform, true);
        ui.FinishBackground = UiFill("Start lesson", ui.Root, Color.clear);
        ui.Finish = UiSupportText("Caption", ui.FinishBackground.transform, true);
        ui.ActionCircle = UiKit.Panel("Action circle", ui.Root, new Color(.12f, .38f, .46f, .9f));
        ui.ActionCircle.sprite = UiKit.CircleSprite;
        ui.ActionKey = UiKit.Label("Key", ui.ActionCircle.transform, "", 13, Color.white);
        UiKit.Stretch(ui.ActionKey.rectTransform);
        for (int i = 0; i < 4; i++) ui.Frame[i] = UiKit.Panel("Highlight", ui.Root, mint);
    }

    private void SyncHandsOnCard()
    {
        // The language screens take precedence.
        bool show = HandsOnActive && !languageChoiceOpen && !languageCheckpointOpen;
        if (!show) { if (handsOnUi != null) SetActive(handsOnUi.Root, false); return; }
        if (handsOnUi == null) BuildHandsOnCard();
        var ui = handsOnUi;
        SetActive(ui.Root, true);
        Rect area = UIArea;
        if (handsOnRenderedStep != (int)HandsOn.Step) { handsOnRenderedStep = (int)HandsOn.Step; tutorialScroll = Vector2.zero; }
        Rect card = HandsOnCard;
        ui.Card.Place(card, true);

        Rect stageRect = new Rect(card.x + 16, card.y + 10, card.width - 32, 24);
        StyleSupportText(ui.Stage, false);
        ui.Stage.text = UiSupportLayout(SupportStageNumber(Mathf.Min((int)HandsOn.Step + 1, HandsOn.StepCount)) + " / " +
            SupportStageNumber(HandsOn.StepCount), stageRect.width, false);
        PlaceUi(ui.Stage.rectTransform, stageRect);

        float textWidth = card.width - 68;
        // Text, layout and heights change only with the step, language, input mode or name.
        var language = SupportLanguages.Selected;
        if (!handsOnCacheValid || handsOnCachedStep != HandsOn.Step || handsOnCachedLanguage != language ||
            handsOnCachedTouch != controls.UsesTouch || handsOnCachedWidth != textWidth || !ReferenceEquals(handsOnCachedName, HandsOn.GermanName))
        {
            handsOnCacheValid = true; handsOnCachedStep = HandsOn.Step; handsOnCachedLanguage = language;
            handsOnCachedTouch = controls.UsesTouch; handsOnCachedWidth = textWidth; handsOnCachedName = HandsOn.GermanName;
            string heading = HandsOn.Complete ? "You're ready!" : HandsOn.Instruction.title;
            string text = HandsOn.Complete ? "Nice work! You can now explore the room and start your lesson." :
                SupportLanguages.Text(HandsOn.Instruction.englishInstruction) + "\n\n" +
                SupportLanguages.Text(controls.UsesTouch ? HandsOn.Instruction.touchHelp : HandsOn.Instruction.keyboardHelp);
            StyleSupportText(ui.Title, false); StyleSupportText(ui.Body, false);
            ui.Title.text = UiSupportLayout(heading, textWidth);
            ui.Body.text = UiSupportLayout(text, textWidth, HandsOn.Complete);
            ui.Name.text = HandsOn.GermanName ?? "";
            handsOnTitleHeight = PreferredHeight(ui.Title, textWidth);
            handsOnBodyHeight = PreferredHeight(ui.Body, textWidth);
            handsOnNameHeight = string.IsNullOrEmpty(ui.Name.text) ? 0 : PreferredHeight(ui.Name, textWidth) + 14;
        }
        // All copy shares one measured scroll area, so heading/name/body cannot overlap.
        Rect viewport = HandsOnTextViewport;
        float height = handsOnTitleHeight + 16 + handsOnBodyHeight + handsOnNameHeight;
        tutorialScroll.y = Mathf.Clamp(tutorialScroll.y + WheelScroll(viewport), 0, Mathf.Max(0, height - viewport.height));
        PlaceUi(ui.Viewport, viewport);
        PlaceUi(ui.Content, new Rect(0, -tutorialScroll.y, textWidth, height));
        PlaceUi(ui.Title.rectTransform, new Rect(0, 0, textWidth, handsOnTitleHeight));
        SetActive(ui.Name, handsOnNameHeight > 0);
        if (handsOnNameHeight > 0) PlaceUi(ui.Name.rectTransform, new Rect(0, handsOnTitleHeight + 12, textWidth, handsOnNameHeight - 14));
        PlaceUi(ui.Body.rectTransform, new Rect(0, handsOnTitleHeight + 16 + handsOnNameHeight, textWidth, handsOnBodyHeight));

        float progress = (float)(int)HandsOn.Step / HandsOn.StepCount;
        PlaceFill(ui.Track, new Rect(card.x + 16, card.yMax - 16, card.width - 32, 3), new Color(.16f, .28f, .32f));
        SetActive(ui.Progress, progress > 0);
        PlaceFill(ui.Progress, new Rect(card.x + 16, card.yMax - 16, (card.width - 32) * progress, 3), mint);
        PlaceFill(ui.SkipBackground, HandsOnSkipRect, new Color(.15f, .22f, .26f));
        StyleSupportText(ui.Skip, true);
        ui.Skip.text = UiSupportLayout("Skip", HandsOnSkipRect.width, true, 19);
        UiKit.Stretch(ui.Skip.rectTransform);

        SetActive(ui.FinishBackground, HandsOn.Complete);
        if (HandsOn.Complete)
        {
            PlaceFill(ui.FinishBackground, HandsOnFinishRect, new Color(.1f, .43f, .36f));
            StyleSupportText(ui.Finish, true);
            ui.Finish.text = UiSupportLayout("Start lesson", HandsOnFinishRect.width, true, 19);
            UiKit.Stretch(ui.Finish.rectTransform);
            ShowHandsOnAction(default, null);
            return;
        }
        Rect action = default; string key = null;
        string control = HandsOn.Step == HandsOnTutorial.PracticeStep.Name ? "Hear" : HandsOn.Step == HandsOnTutorial.PracticeStep.Pickup ? "Interact" :
            HandsOn.Step == HandsOnTutorial.PracticeStep.Rotate ? "Rotate" : HandsOn.Step == HandsOnTutorial.PracticeStep.Place ? "Place" : "";
        if (!string.IsNullOrEmpty(control))
        {
            if (controls.UsesTouch)
            {
                Rect screen = control == "Hear" ? mobile.Layout.HearButton : control == "Interact" ? mobile.Layout.InteractButton :
                    control == "Rotate" ? mobile.Layout.RotateButton : mobile.Layout.PlaceButton;
                if (screen.width > 0) { Vector2 point = ToUI(new Vector2(screen.xMin, screen.yMax)); action = new Rect(point.x, point.y, screen.width / UIScale, screen.height / UIScale); }
            }
            else
            {
                action = control == "Hear" ? HearRect : new Rect(area.width - 104, area.height - 180, 84, 76);
                key = control == "Hear" ? "ANHÖREN\nF" : control == "Interact" ? "AUFHEBEN\nE" : control == "Rotate" ? "DREHEN\nR" : "ABLEGEN\nG";
            }
        }
        ShowHandsOnAction(action, key);
    }

    // Desktop: a labelled action circle. Touch: the real mobile button. Both get a mint frame.
    private void ShowHandsOnAction(Rect action, string key)
    {
        var ui = handsOnUi;
        SetActive(ui.ActionCircle, key != null && action.width > 0);
        if (key != null && action.width > 0)
        {
            PlaceUi(ui.ActionCircle.rectTransform, action);
            ui.ActionKey.text = key;
        }
        bool frame = action.width > 0;
        for (int i = 0; i < 4; i++) SetActive(ui.Frame[i], frame);
        if (!frame) return;
        PlaceFill(ui.Frame[0], new Rect(action.x - 4, action.y - 4, action.width + 8, 3), mint);
        PlaceFill(ui.Frame[1], new Rect(action.x - 4, action.yMax + 1, action.width + 8, 3), mint);
        PlaceFill(ui.Frame[2], new Rect(action.x - 4, action.y - 4, 3, action.height + 8), mint);
        PlaceFill(ui.Frame[3], new Rect(action.xMax + 1, action.y - 4, 3, action.height + 8), mint);
    }
}
