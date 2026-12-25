using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using TouchPhase = UnityEngine.TouchPhase;

// Main menu, settings (language + text/voice/sound) and restart confirmation (uGUI).
// TryPointer consumes game input while it is open.
public sealed partial class RoomExperience
{
    private sealed class MenuUi
    {
        public RectTransform Root, Main, Settings, Reset;
        public Image Backdrop, MintBar, ResetShade, ResetPanel;
        public Text Title, Course, ResetQuestion, ResetDetail;
        public ScrollUi MainScroll, SettingsScroll;
        public MenuButtonUi[] MainButtons;
        public MenuButtonUi Keep, StartOver;
        // Settings
        public Text LanguageLabel, Explanation, AudioLabel, VolumeLabel, Hint;
        public readonly SurfaceBox[] LanguageBoxes = new SurfaceBox[4];
        public readonly Text[] LanguageCaptions = new Text[4];
        public readonly CheckUi[] LanguageChecks = new CheckUi[4];
        public readonly UiClick[] LanguageClicks = { new UiClick(), new UiClick(), new UiClick(), new UiClick() };
        public readonly SurfaceBox[] SelectionBoxes = new SurfaceBox[2];
        public readonly Image[] SelectionFills = new Image[2];
        public readonly Text[] SelectionCaptions = new Text[2];
        public readonly CheckUi[] SelectionChecks = new CheckUi[2];
        public readonly UiClick[] SelectionClicks = { new UiClick(), new UiClick() };
        public MenuButtonUi[] ModeButtons;
        public MenuButtonUi TestVoice, NoSound, SoundWorks, SaveBack;
        public Image SliderTrack, SliderFill, SliderThumb;
    }
    private MenuUi menuUi;
    private int menuFocus = -1, settingsFocus = -1, resetFocus = -1;
    private bool sliderMouse;
    private int sliderFinger = int.MinValue;

    private static readonly string[] MainMenuItems =
        { "Start / Continue", "Settings", "How to play", "Controls", "Music", "Controls reference", "Restart course", "Privacy policy" };

    private void BuildMainMenu()
    {
        var ui = menuUi = new MenuUi();
        ui.Root = UiKit.Rect("Main menu", layerMenu); UiKit.Stretch(ui.Root);
        ui.Backdrop = UiFill("Backdrop", ui.Root, Color.clear);

        ui.Main = UiKit.Rect("Menu", ui.Root); UiKit.Stretch(ui.Main);
        ui.MainScroll = BuildScroll("Menu viewport", ui.Main);
        var content = ui.MainScroll.Content;
        ui.MintBar = UiFill("Accent", content, Color.clear);
        ui.Title = UiKit.Label("Title", content, "DeutschRoom", 38, Color.white);
        ui.Title.fontStyle = FontStyle.Bold;
        ui.Course = UiKit.Label("Course", content, "", 13, Color.white);
        ui.MainButtons = new MenuButtonUi[MainMenuItems.Length];
        for (int i = 0; i < MainMenuItems.Length; i++) ui.MainButtons[i] = BuildMenuButton(MainMenuItems[i], content);

        ui.Reset = UiKit.Rect("Restart confirmation", ui.Root); UiKit.Stretch(ui.Reset);
        ui.ResetShade = UiFill("Shade", ui.Reset, Color.clear);
        ui.ResetPanel = UiFill("Panel", ui.Reset, Color.clear);
        ui.ResetQuestion = UiSupportText("Question", ui.Reset, true);
        ui.ResetDetail = UiSupportText("Detail", ui.Reset, false);
        ui.Keep = BuildMenuButton("Keep my progress", ui.Reset);
        ui.StartOver = BuildMenuButton("Start over", ui.Reset);

        ui.Settings = UiKit.Rect("Settings", ui.Root); UiKit.Stretch(ui.Settings);
        ui.SettingsScroll = BuildScroll("Settings viewport", ui.Settings);
        var settings = ui.SettingsScroll.Content;
        ui.LanguageLabel = UiSupportText("Language", settings, false);
        for (int i = 0; i < 4; i++)
        {
            ui.LanguageBoxes[i] = UiSurfaceGroup(SupportLanguages.Names[i], settings);
            ui.LanguageChecks[i] = BuildCheck("Selected", settings);
            ui.LanguageCaptions[i] = UiKit.Label("Caption", settings, "", 19, Color.white);
            ui.LanguageCaptions[i].font = SupportLanguages.FontFor((SupportLanguage)i);
            ui.LanguageCaptions[i].horizontalOverflow = HorizontalWrapMode.Overflow;
        }
        for (int i = 0; i < 2; i++)
        {
            ui.SelectionBoxes[i] = UiSurfaceGroup("Translation option", settings);
            ui.SelectionFills[i] = UiFill("Selected", settings, Color.clear);
            ui.SelectionChecks[i] = BuildCheck("Selected", settings);
            ui.SelectionCaptions[i] = UiSupportText("Caption", settings, true);
        }
        ui.Explanation = UiSupportText("Explanation", settings, false);
        ui.AudioLabel = UiSupportText("Text & voice", settings, false);
        ui.ModeButtons = new MenuButtonUi[3];
        for (int i = 0; i < 3; i++) ui.ModeButtons[i] = BuildMenuButton("Mode", settings);
        ui.VolumeLabel = UiSupportText("Voice volume", settings, false);
        ui.SliderTrack = UiFill("Volume track", settings, Color.clear);
        ui.SliderFill = UiFill("Volume", settings, Color.clear);
        ui.SliderThumb = UiKit.Panel("Volume thumb", settings, Color.white);
        ui.SliderThumb.sprite = UiKit.CircleSprite;
        ui.TestVoice = BuildMenuButton("Test voice", settings);
        ui.NoSound = BuildMenuButton("I cannot hear sound", settings);
        ui.SoundWorks = BuildMenuButton("Sound works", settings);
        ui.Hint = UiKit.Label("Hint", settings, "", 13, Color.white);
        ui.SaveBack = BuildMenuButton("Save & back", settings);
    }

    private void SyncMainMenu()
    {
        // Precedence: language screens, then First steps, then the menu.
        bool show = MenuOpen && !languageChoiceOpen && !languageCheckpointOpen && !HandsOnActive;
        if (!show)
        {
            if (menuUi != null) SetActive(menuUi.Root, false);
            menuFocus = settingsFocus = resetFocus = -1; sliderMouse = false; sliderFinger = int.MinValue;
            return;
        }
        if (menuUi == null) BuildMainMenu();
        var ui = menuUi;
        SetActive(ui.Root, true);
        Rect area = UIArea;
        Rect safe = SafeScreenArea;
        PlaceFill(ui.Backdrop, new Rect(-safe.xMin / UIScale, -(Screen.height - safe.yMax) / UIScale, Screen.width / UIScale, Screen.height / UIScale), new Color(.025f, .065f, .09f, .97f));
        // The How to play card can sit over the menu; it owns input then.
        bool interactive = !tutorialOpen;
        SetActive(ui.Settings, settingsOpen);
        SetActive(ui.Main, !settingsOpen);
        SetActive(ui.Reset, !settingsOpen && resetConfirmation);
        if (settingsOpen) SyncSettings(ui, area, interactive);
        else SyncMenuPage(ui, area, interactive);
    }

    private void SyncMenuPage(MenuUi ui, Rect area, bool interactive)
    {
        float width = Mathf.Min(380, area.width - 36), x = (area.width - width) / 2;
        float viewportHeight = Mathf.Min(478, area.height - 16);
        float top = Mathf.Max(8, (area.height - viewportHeight) / 2);
        menuTextViewport = new Rect(0, top, area.width, viewportHeight);
        Vector2 offset = SyncScroll(ui.MainScroll, menuTextViewport, area.width - 20, 524, ref menuScroll);
        x -= 10;
        PlaceFill(ui.MintBar, new Rect(area.width / 2 - 38, 0, 56, 4), mint);
        PlaceUi(ui.Title.rectTransform, new Rect(x, 14, width, 54));
        ui.Course.text = player.Learning.CourseName + (player.Voice.IntroAudioPending ? "\nText · Neue Stimme folgt" : "");
        PlaceUi(ui.Course.rectTransform, new Rect(x, 68, width, 36));

        bool menuInput = interactive && !resetConfirmation;
        int activated = -1;
        if (menuInput) { menuFocus = KeyboardFocus(menuFocus, MainMenuItems.Length, out bool key); if (key) activated = menuFocus; }
        for (int i = 0; i < MainMenuItems.Length; i++)
        {
            string caption = i == 3 ? (controls.UsesTouch ? "Controls: touch" : "Controls: mouse + keyboard") :
                i == 4 ? (music.MusicEnabled ? "Music on" : "Music off") : MainMenuItems[i];
            if (SyncMenuButton(ui.MainButtons[i], new Rect(x, 108 + i * 52, width, 44), caption, i == 0, menuInput && menuFocus == i, true,
                offset, menuTextViewport, menuInput)) activated = i;
        }
        if (activated >= 0) ActivateMainMenu(activated);
        if (!settingsOpen && resetConfirmation) SyncResetConfirmation(ui, area, interactive);
    }

    private void ActivateMainMenu(int item)
    {
        menuFocus = -1;
        switch (item)
        {
            case 0: Begin(); break;
            case 1: settingsOpen = true; settingsFocus = -1; break;
            case 2: OpenTutorial(); break;
            case 3: controls.SetMode(controls.UsesTouch ? PlayerControls.ControlMode.KeyboardAndMouse : PlayerControls.ControlMode.Touch); break;
            case 4: music.Toggle(); break;
            case 5: OpenControlsReference(); break;
            case 6: resetConfirmation = true; resetFocus = -1; break;
            case 7: Application.OpenURL(PrivacyPolicyUrl); break;
        }
    }

    private void SyncResetConfirmation(MenuUi ui, Rect area, bool interactive)
    {
        PlaceFill(ui.ResetShade, new Rect(0, 0, area.width, area.height), new Color(.015f, .025f, .045f, .98f));
        float w = Mathf.Min(420, area.width - 36), left = (area.width - w) / 2, topY = Mathf.Max(16, (area.height - 248) / 2);
        PlaceFill(ui.ResetPanel, new Rect(left - 10, topY - 10, w + 20, 248), panel);
        StyleSupportText(ui.ResetQuestion, true);
        ui.ResetQuestion.text = UiSupportLayout("Restart this course?", w, true, 19);
        PlaceUi(ui.ResetQuestion.rectTransform, new Rect(left, topY, w, 42));
        StyleSupportText(ui.ResetDetail, false);
        ui.ResetDetail.text = UiSupportLayout("Your saved course progress will be cleared.", w - 24);
        PlaceUi(ui.ResetDetail.rectTransform, new Rect(left + 12, topY + 52, w - 24, 60));
        bool activate = false;
        if (interactive) resetFocus = KeyboardFocus(resetFocus, 2, out activate);
        bool keep = SyncMenuButton(ui.Keep, new Rect(left, topY + 124, w, 44), "Keep my progress", true, resetFocus == 0, true, interactive: interactive) || activate && resetFocus == 0;
        bool over = SyncMenuButton(ui.StartOver, new Rect(left, topY + 178, w, 44), "Start over", false, resetFocus == 1, true, interactive: interactive) || activate && resetFocus == 1;
        if (keep) { resetConfirmation = false; resetFocus = -1; ui.Keep.Click.Reset(); }
        else if (over) { LearningProgress.ClearSavedProgress(); SupportLanguages.ResetCheckpoints(); SceneManager.LoadScene(gameObject.scene.path); }
    }

    private void SyncSettings(MenuUi ui, Rect area, bool interactive)
    {
        float outer = Mathf.Min(480, area.width - 36), x = (area.width - outer) / 2;
        float viewportHeight = Mathf.Max(100, area.height - 24);
        Rect viewport = new Rect(x, 12, outer, viewportHeight);
        float width = outer - 20;
        Vector2 offset = SyncScroll(ui.SettingsScroll, viewport, width, 850, ref languageSettingsScroll);

        // Keyboard order: 4 languages, 2 translation options, 3 modes, test, no sound, works, save.
        bool activate = false;
        if (interactive) settingsFocus = KeyboardFocus(settingsFocus, 13, out activate);
        bool Activated(int index) => activate && settingsFocus == index;

        Rect label = new Rect(0, 0, width, 40);
        StyleSupportText(ui.LanguageLabel, false);
        ui.LanguageLabel.text = UiSupportLayout("Your support language", width);
        PlaceUi(ui.LanguageLabel.rectTransform, label);
        if (uiMeasureStyle == null) uiMeasureStyle = new GUIStyle { wordWrap = false, richText = false };
        for (int i = 0; i < 4; i++)
        {
            var language = (SupportLanguage)i;
            bool selected = language == SupportLanguages.Selected;
            Rect rect = new Rect(0, 48 + i * 48, width, 42);
            Rect hit = Intersect(new Rect(rect.position + offset, rect.size), viewport);
            ui.LanguageBoxes[i].Place(rect, selected || settingsFocus == i);
            PlaceCheck(ui.LanguageChecks[i], new Rect(rect.x + 16, rect.center.y - 8, 18, 16), selected);
            uiMeasureStyle.font = SupportLanguages.FontFor(language); uiMeasureStyle.fontSize = 19;
            ui.LanguageCaptions[i].text = SupportTextLayout.Wrap(SupportLanguages.Names[i], uiMeasureStyle, width - 20, i == 0 || i == 2);
            PlaceUi(ui.LanguageCaptions[i].rectTransform, rect);
            bool clicked = interactive && hit.width > 0 && ui.LanguageClicks[i].Poll(this, hit);
            if (clicked || Activated(i)) SupportLanguages.Select(language, player.Learning.Stage);
        }
        float half = (width - 10) / 2;
        if (SyncSelection(ui, 0, new Rect(0, 250, half, 62), "German + translation", SupportLanguages.Bilingual, offset, viewport, interactive) || Activated(4))
            SupportLanguages.SetBilingual(true);
        if (SyncSelection(ui, 1, new Rect(half + 10, 250, half, 62), "German only", !SupportLanguages.Bilingual, offset, viewport, interactive) || Activated(5))
            SupportLanguages.SetBilingual(false);
        StyleSupportText(ui.Explanation, false);
        ui.Explanation.text = UiSupportLayout("German instructions and your selected translation appear together in the centre, then disappear. Every 50 completed tasks, choose whether to keep both languages. Change language or translation in Settings.", width);
        PlaceUi(ui.Explanation.rectTransform, new Rect(0, 318, width, 120));

        // Text, voice and sound.
        float y = 462, w = outer;
        StyleSupportText(ui.AudioLabel, false);
        ui.AudioLabel.text = UiSupportLayout("Text & voice", w);
        PlaceUi(ui.AudioLabel.rectTransform, new Rect(0, y, w, 42));
        string[] labels = { "Text only", "Voice only", "Both" };
        float optionWidth = (w - 16) / 3;
        for (int i = 0; i < 3; i++)
            if (SyncMenuButton(ui.ModeButtons[i], new Rect(i * (optionWidth + 8), y + 52, optionWidth, 54), labels[i], (int)presentation.Mode == i,
                settingsFocus == 6 + i, true, offset, viewport, interactive) || Activated(6 + i))
            {
                presentation.SetMode((LessonPresentation.OutputMode)i);
                player.Voice.Stop();
            }
        StyleSupportText(ui.VolumeLabel, false);
        ui.VolumeLabel.text = UiSupportLayout(SupportLanguages.Text("Voice") + ": " + Mathf.RoundToInt(presentation.VoiceVolume * 100) + "%", w, false);
        PlaceUi(ui.VolumeLabel.rectTransform, new Rect(0, y + 114, w, 28));
        SyncVolumeSlider(ui, new Rect(16, y + 150, w - 32, 28), offset, viewport, interactive);
        if (SyncMenuButton(ui.TestVoice, new Rect(0, y + 184, w, 48), "Test voice", false, settingsFocus == 9, true, offset, viewport, interactive) || Activated(9))
            player.Voice.PlayTest();
        if (SyncMenuButton(ui.NoSound, new Rect(0, y + 242, (w - 10) / 2, 48), "I cannot hear sound", false, settingsFocus == 10, true, offset, viewport, interactive) || Activated(10))
        { presentation.ReportNoSound(true); player.Voice.Stop(); }
        if (SyncMenuButton(ui.SoundWorks, new Rect((w + 10) / 2, y + 242, (w - 10) / 2, 48), "Sound works", false, settingsFocus == 11, true, offset, viewport, interactive) || Activated(11))
            presentation.ReportNoSound(false);
        ui.Hint.text = player.Voice.IntroAudioPending ? "Die neue Stimme ist noch nicht verfügbar. Diese Lektionen zeigen Text." :
            presentation.ShowAudioWarning ? presentation.WarningText : (Application.isMobilePlatform ? "Kein Ton? Prüfe Medienlautstärke und den Lautlosmodus deines Telefons." : "Kein Ton? Prüfe Ausgabegerät und Lautstärke.");
        PlaceUi(ui.Hint.rectTransform, new Rect(4, y + 296, w - 8, 55));
        if (SyncMenuButton(ui.SaveBack, new Rect(0, y + 354, w, 46), "Save & back", true, settingsFocus == 12, true, offset, viewport, interactive) || Activated(12))
        { presentation.Save(); player.Voice.Stop(); settingsOpen = false; settingsFocus = -1; }
    }

    // Two-option choice: selected fill, check mark and inset caption.
    private bool SyncSelection(MenuUi ui, int index, Rect rect, string source, bool selected, Vector2 offset, Rect clip, bool interactive)
    {
        Rect hit = Intersect(new Rect(rect.position + offset, rect.size), clip);
        bool hover = interactive && hit.width > 0 && PointerOver(hit);
        ui.SelectionBoxes[index].Place(rect, selected || hover || settingsFocus == 4 + index);
        SetActive(ui.SelectionFills[index], selected);
        if (selected) PlaceFill(ui.SelectionFills[index], new Rect(rect.x + 1, rect.y + 1, rect.width - 2, rect.height - 2), new Color(.08f, .22f, .20f));
        PlaceCheck(ui.SelectionChecks[index], new Rect(rect.x + 12, rect.center.y - 6, 14, 12), selected);
        var caption = ui.SelectionCaptions[index];
        StyleSupportText(caption, true, 16);
        caption.text = UiSupportLayout(source, rect.width - 50, true, 16);
        PlaceUi(caption.rectTransform, new Rect(rect.x + 34, rect.y, rect.width - 44, rect.height));
        return interactive && hit.width > 0 && ui.SelectionClicks[index].Poll(this, hit);
    }

    // Voice volume slider: drag anywhere on the track (mouse or one finger).
    private void SyncVolumeSlider(MenuUi ui, Rect rect, Vector2 offset, Rect clip, bool interactive)
    {
        Rect hit = Intersect(new Rect(rect.position + offset, rect.size), clip);
        if (!interactive || hit.width <= 0) { sliderMouse = false; sliderFinger = int.MinValue; }
        else
        {
            Vector2 mouse = ToUI(GameInput.mousePosition);
            if (GameInput.GetMouseButtonDown(0) && hit.Contains(mouse)) sliderMouse = true;
            if (!GameInput.GetMouseButton(0)) sliderMouse = false;
            float? pointer = sliderMouse ? mouse.x : (float?)null;
            for (int i = 0; i < GameInput.touchCount; i++)
            {
                var touch = GameInput.GetTouch(i);
                Vector2 point = ToUI(touch.position);
                if (touch.phase == TouchPhase.Began && sliderFinger == int.MinValue && hit.Contains(point))
                { sliderFinger = touch.fingerId; textScrollFinger = -1; } // dragging the slider must not scroll the page
                if (touch.fingerId != sliderFinger) continue;
                if (touch.phase == TouchPhase.Ended || touch.phase == TouchPhase.Canceled) { sliderFinger = int.MinValue; continue; }
                pointer = point.x;
            }
            if (pointer.HasValue)
            {
                float value = Mathf.Clamp01((pointer.Value - offset.x - rect.x) / rect.width);
                if (Mathf.Abs(value - presentation.VoiceVolume) > .001f) presentation.SetVoiceVolume(value);
            }
        }
        float volume = presentation.VoiceVolume;
        Rect track = new Rect(rect.x, rect.center.y - 3, rect.width, 6);
        PlaceFill(ui.SliderTrack, track, UiBorder);
        SetActive(ui.SliderFill, volume > 0);
        PlaceFill(ui.SliderFill, new Rect(track.x, track.y, track.width * volume, track.height), UiAccent);
        PlaceUi(ui.SliderThumb.rectTransform, new Rect(rect.x + rect.width * volume - 11, rect.center.y - 11, 22, 22));
    }
}
