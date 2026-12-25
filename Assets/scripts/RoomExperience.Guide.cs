using System.Collections.Generic;
using UnityEngine.InputSystem;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

// How to play / controls reference: page texts, highlights and card layout.
// Tools/Localization/collect_sources.py reads the player-facing literals from this file.
public sealed partial class RoomExperience
{
    // English How to play source, localized through SupportLanguages; neither guide completes tasks.
    private readonly string[] tutorialTitles = {
        "Move", "Look and aim", "Sit, lie down and stand", "Pick up and use", "Hear an object's name",
        "Hear a part's name", "Place an object", "Rotate an object", "Your map", "Your current task",
        "Your support language", "A hint for review tasks", "Reset a practice", "Scenario instructions",
        "Confirm an action", "Read and listen to a case", "Choose an answer", "Open the quick menu",
        "Pause", "Music", "Settings and saved progress"
    };
    public int TutorialStepCount => tutorialTitles.Length;

    public void OpenTutorial()
    {
        if (TutorialOpen) return;
        tutorialAutoPending = false;
        if (!entered) Begin(); else SetMenu(false);
        settingsOpen = mapExpanded = quickMenuOpen = false;
        if (HandsOn == null) HandsOn = gameObject.AddComponent<HandsOnTutorial>();
        tutorialScroll = Vector2.zero; handsOnRenderedStep = -1; handsOnCacheValid = false;
        if (!HandsOn.Begin(player)) { OpenControlsReference(); return; }
        PlayerPrefs.SetInt(HandsOnSeenKey, 1); PlayerPrefs.Save();
        Time.timeScale = previousTimeScale > 0 ? previousTimeScale : 1;
        controls.RefreshContext();
    }

    public void OpenControlsReference()
    {
        if (TutorialOpen) return;
        tutorialAutoPending = false;
        if (!entered) Begin();
        else SetMenu(false);
        settingsOpen = mapExpanded = quickMenuOpen = false;
        tutorialPage = 0;
        tutorialOpen = true;
        // Remember the first presentation, including a skipped/interrupted tour.
        PlayerPrefs.SetInt(TutorialSeenKey, 1);
        PlayerPrefs.Save();
        Time.timeScale = 0;
        player.Voice.Stop();
        controls.RefreshContext();
    }

    public void AdvanceTutorial()
    {
        if (!tutorialOpen) return;
        if (tutorialPage + 1 == TutorialStepCount) CloseTutorial();
        else { tutorialPage++; tutorialScroll = Vector2.zero; }
    }

    public void CloseTutorial()
    {
        if (HandsOnActive)
        {
            HandsOn.Finish(); controls.RefreshContext();
            player.Learning.RepeatTask(); ShowStageTransition(); return;
        }
        if (!tutorialOpen) return;
        tutorialOpen = false;
        SetMenu(false);
        player.Learning.RepeatTask();
        ShowStageTransition();
    }

    private string TutorialText
    {
        get
        {
            bool touch = controls.UsesTouch;
            switch (tutorialPage)
            {
                case 0: return "New here? Choose How to play in the menu. We'll show you around, one step at a time. You can leave the guide and come back later. The guide has seven short steps: look around, walk, find the spoon, hear its name, pick it up, turn it and put it back. This reference is paused; use Next, Back or Skip. Your first tasks keep the screen simple: the name-listening button appears after one completed task, the map after three, and the part-name button after five. Move, look, pick up, place and the menu remain available from the start. Rotate appears when you carry an object. Tutorials show their own controls. Keyboard shortcuts remain available. Open DeutschRoom using the house icon with the DE speech bubble; in a browser, the same icon appears on the tab. When you are online, the illustrated loading screen checks your version before preparing the home and opening the menu. A forced update blocks play: tap or click Update öffnen (or press Enter) to open the download page, install the update, then tap or click Erneut prüfen. An optional update shows Update öffnen and Später; choose Später (or press Enter when there is no download link) to keep playing. Without internet, nothing is shown and the game starts normally. Progress is kept.";
                case 1: return "Look around by dragging the right side of the screen or moving the mouse. The mark in the middle helps you point at things. You can look around next to walls normally; the camera keeps nearby walls visible automatically, with no extra touch gesture or key. Look down to see your character’s feet, hands and the outside of the body. Your view stays outside the torso automatically. Look in the bathroom mirror to see the whole character. Your character’s steps follow your movement, including moving backwards and sideways. No extra buttons are needed. Each walking or running footfall plays one short sound, including backwards and sideways. It stops while stationary, blocked, paused, sitting or lying; no extra control is needed.";
                case 2: return "To sit, swipe down and hold briefly. Let go and repeat to lie down; swipe up and hold to get up. While sitting or lying, tap the small AUFSTEHEN icon above the movement joystick to stand directly. Lying is face down with a forward view. On a keyboard, use C to sit or lie down and X to get up one posture at a time. Move away from low furniture if you cannot stand.";
                case 3: return "Look at a nearby object and tap AUFHEBEN to pick it up, or press E. The same button opens and closes doors and drawers. Room and microwave doors make a sound when they start opening. You can carry one thing at a time. Your hand holds the object automatically; cutlery is held by its handle. To turn a tap on or off, aim at its control and tap BENUTZEN or press E. Water gradually fills the sink while the tap runs and drains after you turn it off. Use BENUTZEN or E on the cistern control to flush; wait for its water and tank animation to finish before flushing again. Use the same control on the toilet lid to open or close it. Aim at the shower mixer and tap BENUTZEN or press E to toggle it. Spray falls and water collects inside the tray, then drains after switching off. Pausing freezes the spray and water level. These visuals alone do not complete tasks. You hear running water near either sink while its tap is on; it stops when the tap is closed or the game is paused. Cabinet and wardrobe doors share separate opening and closing sounds; use the interaction button or E. The shower plays a loop only while its mixer is on; use BENUTZEN or E. Closing room doors, the fridge and sliding drawers have matching effects; microwave and washer doors share their sounds. Light switches click when used, and the hood hums only while on. Pausing pauses these effects.";
                case 4: return "Near a window, double-tap or double-click a visible garden object, or aim and use ANHÖREN / F, to hear its name through the glass. Frames and sills retain their own names; walls and solid obstructions block naming. Garden objects cannot be picked up and add no tasks. Double-tap a nearby object to see its German name and hear it when sound is on. On a computer, double-click it; hold Alt to move the pointer. You can also aim at a nearby object and tap ANHÖREN or press F. A single tap does not name an object. Tap or click outside a move-closer message to dismiss it. Naming does not pick up or open the object. The garden picture in the bedroom and Ferdowsi picture in the hallway use the same naming controls; they are decorations, not extra tasks.";
                case 5: return "Want to know the name of a part, such as a handle? Look at it and tap DETAIL, or press Shift + F. The button appears when that part has its own name.";
                case 6: return "To return an item to a reachable high shelf, aim at that shelf’s edge and tap ABLEGEN or press G; the item is placed on top. To put something down, look at a nearby tabletop or shelf and tap ABLEGEN, or press G. Wait for your hand to let go before doing the next thing. ABLEGEN stays available while carrying. If an action fails, a readable message explains why; bilingual mode shows your selected translation below German without giving the answer. Long messages scroll: drag inside the panel on touch, or hold Alt and use the mouse wheel on desktop. Hold a finger on a message, or hold Alt and point at it, to keep it visible while reading.";
                case 7: return "While holding something, tap DREHEN or press R to turn it. Try turning it before you put it down.";
                case 8: return "Open the map and choose Help to highlight the current target in blue, even behind walls or cupboard doors. On a computer, hold Alt to click the map; the pointer stays free while the map is open. Help closes the map so you can follow the blue object. The guide shows its room and distance and points out a closed door when needed. Open the map again and choose Hide help to turn it off. Help resets at the next task and never completes an action or gives a question answer.";
                case 9: return "The task appears briefly in the centre. Read the large German instruction, then your translation underneath. Hold a finger on the notice to take more time; drag to read longer text. On a computer, hold Alt and point at the notice to keep it open; use the mouse wheel to scroll. Tap or click the visible X in the top-right corner, or anywhere outside the notice, to close it immediately. That press only dismisses the notice. Tap the small task card with the replay icon to show it again and repeat German; on desktop use Alt and click. Settings changes language or translation; every 50 completed tasks you can choose again. Help never gives answers or completes tasks.";
                case 10: return "Your support language helps you understand the German. When you first start, choose Persian, English, Arabic or Ukrainian. With German + translation, your language appears under each German instruction and explanation; with German only, you read the German alone. To change either choice, tap Menu, then Pause and Settings; on a keyboard, press Escape and choose Settings. Every 50 completed tasks, you are asked whether to keep both languages. Translations never give answers or complete tasks.";
                case 11: return touch ? "During reviews, Ziel zeigen reveals the target on the map. The next review hides the hint again." : "During reviews, the target is hidden at first. Ziel zeigen (H on keyboard) reveals its current position on the map. The next review hides the hint again.";
                case 12: return "Later placement and scenario tasks offer Neu anordnen. Use it to restore the practice setup and retry the same task.";
                case 13: return "Later scenarios show instructions and the current situation here. Follow their rules and requested actions. These controls are previews when the current task does not use them.";
                case 14: return touch ? "When a scenario asks for confirmation, tap its Bestätigen button after doing the requested action." : "When a scenario asks for confirmation, its button appears here. Tap it or press T. Only confirm after performing the requested action.";
                case 15: return touch ? "Open Fall lesen / hören. Read the required pages, tap Anhören to listen, Weiter or Zurück to change pages and Zur Aufgabe to return. Scroll long pages by dragging inside the text on touch, or by holding Alt and using the mouse wheel on desktop." : "Some later tasks offer Fall lesen / hören. Open the case, read each required page, use Anhören to listen, and use Weiter or Zurück to change pages. Return with Zur Aufgabe. Arrow keys also change pages. Scroll long pages by dragging inside the text on touch, or by holding Alt and using the mouse wheel on desktop.";
                case 16: return touch ? "After the required action, tap one of the three answers. You can retry a mistake; this guide does not reveal answers." : "After the required action, a question may appear with three choices. Tap or click an answer, or press 1, 2 or 3. A mistake lets you try again; this tour does not reveal answers.";
                case 17: return touch ? "Tap Menu to open Pause and Musik. Tap anywhere outside these options to close the quick menu; that tap only closes it." : "Tap or click Menu to open the quick controls for Pause and Musik. Hold Alt to use the mouse pointer. Tap or click anywhere outside these options to close the quick menu; that press only closes it.";
                case 18: return touch ? "Tap Pause to open the main menu. The world pauses; Start / Continue resumes." : "Choose Pause to open the main menu. On a keyboard, Escape also pauses. Pausing freezes movement and world animation; Start / Continue resumes.";
                case 19: return "Open Menu and tap or click Music on / Music off to toggle background music separately from the spoken German instructions. The label uses your selected support language, and your choice is saved.";
                case 20: return "Settings changes your support language, bilingual display, text/voice mode and sound tests. Translation starts enabled; every 50 completed tasks you can choose again. Wrong-object feedback also shows your selected translation below German when bilingual display is enabled; it does not reveal the correct object. Instructions appear briefly in the centre with translation below German, then fade together. Tap the small task-number card to repeat; on desktop hold Alt and click it. The hallway wall clock automatically shows the local time of your device; no setting or tap is needed. It stays in sync when you return to the game. Reading the time does not complete a task. Progress saves locally. Start / Continue resumes; restarting asks for confirmation. How to play and Controls reference replay training in your selected language. Open the main menu and tap or click Privacy policy to open the policy on sinahm.de in your browser. During play, tap Menu then Pause, or press Escape on a keyboard. Reading the web page requires internet access. Return to the app to continue; opening the policy does not change progress.";
                default: return "";
            }
        }
    }

    public Rect TutorialHighlightRect
    {
        get
        {
            Rect area = UIArea;
            Rect safe = SafeScreenArea;
            bool touch = controls.UsesTouch;
            if (tutorialFocusFrame != Time.frameCount || tutorialFocusPage != tutorialPage ||
                tutorialFocusTouch != touch || !tutorialFocusArea.Equals(area) || !tutorialFocusSafeArea.Equals(safe))
            {
                tutorialFocusFrame = Time.frameCount; tutorialFocusPage = tutorialPage;
                tutorialFocusTouch = touch; tutorialFocusArea = area; tutorialFocusSafeArea = safe;
                tutorialFocus = ComputeTutorialHighlight(area);
            }
            return tutorialFocus;
        }
    }

    private Rect ComputeTutorialHighlight(Rect area)
    {
        if (tutorialPage == 0) return controls.UsesTouch ? TouchTutorialRect("Move") : new Rect(24, area.height - 146, 160, 100);
        if (tutorialPage <= 2) return new Rect(area.width / 2 - 44, area.height / 2 - 44, 88, 88);
        if (tutorialPage == 3) return controls.UsesTouch ? TouchTutorialRect("Interact") : new Rect(area.width - 94, area.height - 124, 76, 76);
        if (tutorialPage == 4) return controls.UsesTouch ? TouchTutorialRect("Hear") : HearRect;
        if (tutorialPage == 5) return controls.UsesTouch ? TouchTutorialRect("Part") : PartRect;
        if (tutorialPage == 6) return controls.UsesTouch ? TouchTutorialRect("Place") : new Rect(area.width - 180, area.height - 124, 76, 76);
        if (tutorialPage == 7) return controls.UsesTouch ? TouchTutorialRect("Rotate") : new Rect(area.width - 266, area.height - 124, 76, 76);
        switch (tutorialPage)
        {
            case 8: return MinimapRect;
            case 9: return TaskRect;
            case 10: return TaskRect;
            case 11: return ReviewHintRect;
            case 12: return PlacementResetRect;
            case 13: return ScenarioStatusRect;
            case 14: return ScenarioConfirmRect;
            case 15: return CaseButtonRect;
            case 16: return GrammarChoiceRect(0);
            case 18: return PauseRect;
            case 19: return MusicRect;
            default: return QuickMenuRect;
        }
    }

    private Rect TouchTutorialRect(string control)
    {
        Rect screen = mobile.TutorialScreenRect(control);
        Vector2 topLeft = ToUI(new Vector2(screen.xMin, screen.yMax));
        return new Rect(topLeft.x, topLeft.y, screen.width / UIScale, screen.height / UIScale);
    }

    private string TutorialAction
    {
        get
        {
            bool touch = controls.UsesTouch;
            switch (tutorialPage)
            {
                case 0: return touch ? "Walk: drag the joystick." : "Walk: use W A S D or arrow keys.";
                case 1: return touch ? "Look: drag empty space. Aim with the centre mark." : "Look: move the mouse. Aim with the centre mark.";
                case 2: return "Swipe down and hold briefly to sit. On a keyboard, press C.";
                case 3: return touch ? "Aim first, then tap AUFHEBEN or BENUTZEN." : "Aim first, then press E to pick up or use.";
                case 4: return touch ? "ANHÖREN names the whole object." : "F / Anhören names the whole object.";
                case 5: return touch ? "DETAIL names the part you are aiming at." : "Shift + F / Detail names the part you are aiming at.";
                case 6: return touch ? "Carry, aim at a surface, then tap ABLEGEN." : "Carry, aim at a surface, then press G.";
                case 7: return touch ? "Tap DREHEN to turn the carried object 45 degrees." : "Press R to turn the carried object 45 degrees.";
                case 8: return touch ? "Tap the map to enlarge or close it." : "Click the map to enlarge or close it.";
                case 9: return "Tap the small task-number card to repeat the temporary bilingual instruction. On desktop, hold Alt and click it.";
                case 10: return "Change your language or German + translation in Settings.";
                case 11: return touch ? "Review hint: tap Ziel zeigen to reveal the target." : "Review hint: Ziel zeigen / H reveals the target.";
                case 12: return "Neu anordnen resets the practice, not your progress.";
                case 13: return "Read the scenario status before taking action.";
                case 14: return touch ? "Do the action first. Then tap Bestätigen." : "Do the action first. Then confirm with the button / T.";
                case 15: return "Open Fall lesen / hören and read the required pages.";
                case 16: return touch ? "Do the task first. Then tap an answer." : "Do the task first. Then choose with a click or 1 / 2 / 3.";
                case 17: return touch ? "Tap Menu for the quick controls." : "Click Menu for the quick controls.";
                case 18: return touch ? "Tap Pause to open the main menu." : "Pause / Escape opens the main menu.";
                case 19: return "Musik changes background music only.";
                default: return "Replay this reference anytime from Controls reference.";
            }
        }
    }

    // Prefer a roomy side on short landscape screens, keeping the spotlight unobstructed.
    public static Rect LayoutTutorialCard(Rect area, Rect focus)
    {
        Rect best = default;
        float bestScore = -1;
        Consider(new Rect(14, 14, area.width - 28, focus.yMin - 26));
        Consider(new Rect(14, focus.yMax + 12, area.width - 28, area.height - focus.yMax - 26));
        Consider(new Rect(14, 14, focus.xMin - 26, area.height - 28));
        Consider(new Rect(focus.xMax + 12, 14, area.width - focus.xMax - 26, area.height - 28));
        return best;

        void Consider(Rect space)
        {
            float width = Mathf.Min(420, space.width), height = Mathf.Min(320, space.height);
            if (width < 220 || height < 140) return;
            float score = width * height;
            if (score <= bestScore) return;
            bestScore = score;
            best = new Rect(Mathf.Clamp(focus.center.x - width / 2, space.xMin, space.xMax - width),
                Mathf.Clamp(focus.center.y - height / 2, space.yMin, space.yMax - height), width, height);
        }
    }
    private Rect TutorialCard => LayoutTutorialCard(UIArea, TutorialHighlightRect);
    private float TutorialButtonY => TutorialCard.yMax - (TutorialCard.height < 240 ? 54 : 60);
    public Rect TutorialNextRect => new Rect(TutorialCard.xMax - 16 - Mathf.Min(104, TutorialCard.width - 164), TutorialButtonY, Mathf.Min(104, TutorialCard.width - 164), 44);
    public Rect TutorialBackRect => new Rect(TutorialCard.x + 16, TutorialButtonY, 54, 44);
    public Rect TutorialSkipRect => new Rect(TutorialCard.x + 78, TutorialButtonY, 54, 44);

    // How to play / controls reference card (uGUI), above the HUD and map.
    private sealed class TutorialUi
    {
        public RectTransform Root, Viewport, Content;
        public Image ControlBackground, Link, CardShadow, CardPanel, CardStripe;
        public Text ControlCaption, Section, Page, Heading, Lead, Body;
        public readonly Image[] Shade = new Image[4], Frame = new Image[4];
        public Image[] Segments;
        public Image BackBackground, SkipBackground, NextBackground;
        public Text Back, Skip, Next;
    }
    private TutorialUi tutorialUi;
    private int tutorialCachePage = -1;
    private SupportLanguage tutorialCacheLanguage;
    private bool tutorialCacheTouch;
    private float tutorialCacheWidth, tutorialHeadingHeight, tutorialLeadHeight, tutorialBodyHeight;

    private void BuildTutorialCard()
    {
        var ui = tutorialUi = new TutorialUi();
        ui.Root = UiKit.Rect("How to play", layerTutorial); UiKit.Stretch(ui.Root);
        // The control preview sits inside the transparent hole, below the shade.
        ui.ControlBackground = UiFill("Control preview", ui.Root, Color.clear);
        ui.ControlCaption = UiKit.Label("Caption", ui.ControlBackground.transform, "", 13, Color.white);
        UiKit.Stretch(ui.ControlCaption.rectTransform);
        for (int i = 0; i < 4; i++) ui.Shade[i] = UiFill("Shade", ui.Root, Color.clear);
        for (int i = 0; i < 4; i++) ui.Frame[i] = UiFill("Focus frame", ui.Root, Color.clear);
        ui.Link = UiKit.Panel("Link", ui.Root, mint);
        ui.CardShadow = UiFill("Card shadow", ui.Root, Color.clear);
        ui.CardPanel = UiFill("Card", ui.Root, Color.clear);
        ui.CardStripe = UiFill("Accent", ui.Root, Color.clear);
        ui.Section = UiSupportText("Section", ui.Root, false);
        ui.Page = UiKit.Label("Page", ui.Root, "", 13, Color.white);
        ui.Viewport = UiKit.Rect("Text viewport", ui.Root);
        ui.Viewport.gameObject.AddComponent<RectMask2D>();
        ui.Content = UiKit.Rect("Content", ui.Viewport);
        ui.Heading = UiSupportText("Heading", ui.Content, false);
        ui.Lead = UiSupportText("Action", ui.Content, false);
        ui.Body = UiSupportText("Explanation", ui.Content, false);
        ui.Segments = new Image[TutorialStepCount];
        for (int i = 0; i < ui.Segments.Length; i++) ui.Segments[i] = UiFill("Step", ui.Root, Color.clear);
        ui.BackBackground = UiFill("Back", ui.Root, Color.clear);
        ui.Back = UiSupportText("Caption", ui.BackBackground.transform, true);
        ui.SkipBackground = UiFill("Skip", ui.Root, Color.clear);
        ui.Skip = UiSupportText("Caption", ui.SkipBackground.transform, true);
        ui.NextBackground = UiFill("Next", ui.Root, Color.clear);
        ui.Next = UiSupportText("Caption", ui.NextBackground.transform, true);
    }

    private void SyncTutorialCard()
    {
        // Language screens and First steps take precedence.
        bool show = tutorialOpen && !languageChoiceOpen && !languageCheckpointOpen && !HandsOnActive;
        if (!show) { if (tutorialUi != null) SetActive(tutorialUi.Root, false); return; }
        if (tutorialUi == null) BuildTutorialCard();
        var ui = tutorialUi;
        SetActive(ui.Root, true);
        Rect area = UIArea;
        SyncTutorialControl(ui);

        Rect focus = TutorialHighlightRect;
        focus = Rect.MinMaxRect(Mathf.Max(0, focus.xMin - 6), Mathf.Max(0, focus.yMin - 6), Mathf.Min(area.width, focus.xMax + 6), Mathf.Min(area.height, focus.yMax + 6));
        // Four panels leave a real transparent hole over the control being explained.
        Color shade = new Color(.005f, .015f, .025f, .83f);
        Rect safe = SafeScreenArea;
        float left = -safe.xMin / UIScale, top = -(Screen.height - safe.yMax) / UIScale;
        float right = left + Screen.width / UIScale, bottom = top + Screen.height / UIScale;
        PlaceFill(ui.Shade[0], Rect.MinMaxRect(left, top, right, focus.yMin), shade);
        PlaceFill(ui.Shade[1], Rect.MinMaxRect(left, focus.yMax, right, bottom), shade);
        PlaceFill(ui.Shade[2], Rect.MinMaxRect(left, focus.yMin, focus.xMin, focus.yMax), shade);
        PlaceFill(ui.Shade[3], Rect.MinMaxRect(focus.xMax, focus.yMin, right, focus.yMax), shade);
        PlaceFill(ui.Frame[0], new Rect(focus.xMin, focus.yMin, focus.width, 2), mint);
        PlaceFill(ui.Frame[1], new Rect(focus.xMin, focus.yMax - 2, focus.width, 2), mint);
        PlaceFill(ui.Frame[2], new Rect(focus.xMin, focus.yMin, 2, focus.height), mint);
        PlaceFill(ui.Frame[3], new Rect(focus.xMax - 2, focus.yMin, 2, focus.height), mint);
        Rect card = TutorialCard;
        bool compact = card.height < 240;
        TutorialLink(focus, card, out Vector2 from, out Vector2 to);
        PlaceLine(ui.Link, from, to, mint);
        PlaceFill(ui.CardShadow, new Rect(card.x + 4, card.y + 6, card.width, card.height), new Color(0, 0, 0, .28f));
        PlaceFill(ui.CardPanel, card, panel);
        PlaceFill(ui.CardStripe, new Rect(card.x, card.y, 4, card.height), mint);
        string section = tutorialPage < 8 ? "BASICS" : tutorialPage < 13 ? "LESSON TOOLS" : tutorialPage < 17 ? "LATER TASKS" : "MENU & SOUND";
        Rect sectionRect = new Rect(card.x + 16, card.y + (compact ? 6 : 10), card.width - 106, 22);
        StyleSupportText(ui.Section, false);
        ui.Section.text = UiSupportLayout(section, sectionRect.width);
        PlaceUi(ui.Section.rectTransform, sectionRect);
        ui.Page.text = (tutorialPage + 1) + " / " + TutorialStepCount;
        PlaceUi(ui.Page.rectTransform, new Rect(card.xMax - 88, card.y + (compact ? 6 : 10), 72, 18));

        // Keep title, action and explanation in one scroll area on short screens too.
        Rect viewport = new Rect(card.x + 16, card.y + 42, card.width - 32, Mathf.Max(24, TutorialButtonY - card.y - 60));
        referenceTextViewport = viewport;
        float textWidth = viewport.width - 20;
        var language = SupportLanguages.Selected;
        if (tutorialCachePage != tutorialPage || tutorialCacheLanguage != language || tutorialCacheTouch != controls.UsesTouch || tutorialCacheWidth != textWidth)
        {
            tutorialCachePage = tutorialPage; tutorialCacheLanguage = language; tutorialCacheTouch = controls.UsesTouch; tutorialCacheWidth = textWidth;
            StyleSupportText(ui.Heading, false); StyleSupportText(ui.Lead, false); StyleSupportText(ui.Body, false);
            ui.Heading.text = UiSupportLayout(tutorialTitles[tutorialPage], textWidth);
            ui.Lead.text = UiSupportLayout(TutorialAction, textWidth);
            ui.Body.text = UiSupportLayout(TutorialText, textWidth);
            tutorialHeadingHeight = PreferredHeight(ui.Heading, textWidth);
            tutorialLeadHeight = PreferredHeight(ui.Lead, textWidth);
            tutorialBodyHeight = PreferredHeight(ui.Body, textWidth);
        }
        float height = tutorialHeadingHeight + 12 + tutorialLeadHeight + 12 + tutorialBodyHeight;
        tutorialScroll.y = Mathf.Clamp(tutorialScroll.y + WheelScroll(viewport), 0, Mathf.Max(0, height - viewport.height));
        PlaceUi(ui.Viewport, viewport);
        PlaceUi(ui.Content, new Rect(0, -tutorialScroll.y, textWidth, height));
        PlaceUi(ui.Heading.rectTransform, new Rect(0, 0, textWidth, tutorialHeadingHeight));
        PlaceUi(ui.Lead.rectTransform, new Rect(0, tutorialHeadingHeight + 12, textWidth, tutorialLeadHeight));
        PlaceUi(ui.Body.rectTransform, new Rect(0, tutorialHeadingHeight + 12 + tutorialLeadHeight + 12, textWidth, tutorialBodyHeight));

        float segment = (card.width - 32) / TutorialStepCount;
        for (int i = 0; i < ui.Segments.Length; i++)
            PlaceFill(ui.Segments[i], new Rect(card.x + 16 + i * segment, card.yMax - (compact ? 60 : 74), segment - 2, 3), i <= tutorialPage ? mint : new Color(.16f, .28f, .32f));
        Color quiet = new Color(.08f, .17f, .21f);
        PlaceFill(ui.BackBackground, TutorialBackRect, quiet);
        SyncTutorialButton(ui.Back, TutorialBackRect, "Back");
        ui.Back.color = tutorialPage == 0 ? new Color(1, 1, 1, .35f) : Color.white;
        PlaceFill(ui.SkipBackground, TutorialSkipRect, quiet);
        SyncTutorialButton(ui.Skip, TutorialSkipRect, "Skip");
        PlaceFill(ui.NextBackground, TutorialNextRect, new Color(.1f, .43f, .36f));
        SyncTutorialButton(ui.Next, TutorialNextRect, tutorialPage + 1 == TutorialStepCount ? "Finish" : "Next");
    }

    private void SyncTutorialButton(Text caption, Rect rect, string source)
    {
        StyleSupportText(caption, true);
        caption.text = UiSupportLayout(source, rect.width, true, 19);
        UiKit.Stretch(caption.rectTransform);
    }

    private static void TutorialLink(Rect focus, Rect card, out Vector2 from, out Vector2 to)
    {
        if (card.yMin >= focus.yMax)
        { from = new Vector2(focus.center.x, focus.yMax); to = new Vector2(Mathf.Clamp(from.x,card.x+12,card.xMax-12),card.y); }
        else if (card.yMax <= focus.yMin)
        { from = new Vector2(focus.center.x, focus.yMin); to = new Vector2(Mathf.Clamp(from.x,card.x+12,card.xMax-12),card.yMax); }
        else if (card.xMin >= focus.xMax)
        { from = new Vector2(focus.xMax, focus.center.y); to = new Vector2(card.x,Mathf.Clamp(from.y,card.y+12,card.yMax-12)); }
        else
        { from = new Vector2(focus.xMin, focus.center.y); to = new Vector2(card.xMax,Mathf.Clamp(from.y,card.y+12,card.yMax-12)); }
    }

    // A preview of the control being explained, shown inside the highlight hole.
    private void SyncTutorialControl(TutorialUi ui)
    {
        Rect rect = TutorialHighlightRect;
        bool touch = controls.UsesTouch;
        string caption;
        switch (tutorialPage)
        {
            case 0: caption = touch ? "BEWEGEN" : "W A S D"; break;
            case 1: caption = "+"; break;
            case 2: caption = touch ? "Swipe + hold" : "C / X"; break;
            case 3: caption = touch ? "AUFHEBEN" : "AUFHEBEN\nE"; break;
            case 4: caption = touch ? "ANHÖREN" : "ANHÖREN\nF"; break;
            case 5: caption = touch ? "DETAIL" : "DETAIL\nShift + F"; break;
            case 6: caption = touch ? "ABLEGEN" : "ABLEGEN\nG"; break;
            case 7: caption = touch ? "DREHEN" : "DREHEN\nR"; break;
            case 11: caption = "Ziel zeigen"; break;
            case 12: caption = "Neu anordnen"; break;
            case 13: caption = "Scenario status\nRead the instruction, then do the action."; break;
            case 14: caption = "Bestätigen"; break;
            case 15: caption = "Fall lesen / hören"; break;
            case 16: caption = touch ? "Tap an answer here after the required action." : "Answer choices appear here after the required action.\n1     2     3"; break;
            case 18: caption = "Pause"; break;
            case 19: caption = "Musik"; break;
            default: SetActive(ui.ControlBackground, false); return;
        }
        SetActive(ui.ControlBackground, true);
        ui.ControlCaption.text = caption;
        bool circle = tutorialPage >= 3 && tutorialPage <= 7 || tutorialPage == 0 && touch;
        if (circle)
        {
            PlaceUi(ui.ControlBackground.rectTransform, rect);
            ui.ControlBackground.sprite = UiKit.CircleSprite; ui.ControlBackground.type = Image.Type.Simple;
            ui.ControlBackground.color = new Color(.12f, .38f, .46f, .9f);
        }
        else PlaceFill(ui.ControlBackground, rect, panel);
    }
}
