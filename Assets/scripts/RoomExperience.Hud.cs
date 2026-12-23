using System.Collections.Generic;
using UnityEngine.InputSystem;
using UnityEngine;
using UnityEngine.SceneManagement;

// Per-frame IMGUI drawing: main menu, gameplay HUD, panels, captions and feedback.
public sealed partial class RoomExperience
{
    private float TaskNoticeDuration => TaskNoticeTiming.Duration(player.Learning.TaskSpeech.Length+
        (SupportLanguages.Bilingual?SupportLanguages.Text(TaskSupportSource).Length:0));
    private void DrawTransition() => DrawTaskNotice();

    private void OnGUI()
    {
        if (StartupLoadingScreen.IsVisible) return;
        Styles();
        Matrix4x4 before = GUI.matrix;
        Color previousColor = GUI.color;
        Rect safe = SafeScreenArea;
        GUI.matrix = Matrix4x4.TRS(new Vector3(safe.xMin, Screen.height - safe.yMax, 0), Quaternion.identity, Vector3.one * UIScale);
        GUI.color = Color.white;
        Rect area = UIArea;
        if (languageChoiceOpen || languageCheckpointOpen)
        {
            if (languageChoiceOpen) DrawLanguageChoice(area); else DrawLanguageCheckpoint(area);
            GUI.matrix = before; GUI.color = previousColor; return;
        }
        if (HandsOnActive)
        {
            DrawHandsOn(area);
            GUI.matrix = before; GUI.color = previousColor; return;
        }
        if (MenuOpen) DrawMainMenu(area, safe);
        else DrawGameplayHud(area);
        if (!MenuOpen && ShowMapTools && (!ModalOpen || tutorialOpen))
        {
            if (mapExpanded) Fill(new Rect(0, 80, area.width, area.height - 80), new Color(.025f, .065f, .09f, .97f));
            minimap.Draw(MinimapRect);
            if (mapExpanded) DrawMapHelpControls();
        }
        DrawWorldHelpBanner();
        if(!MenuOpen && !TutorialOpen && !mapExpanded && !ModalOpen) DrawTransition();
        if (tutorialOpen)
        {
            DrawTutorialControl();
            DrawTutorial(area);
        }
        GUI.matrix = before;
        GUI.color = previousColor;
    }

    private void DrawMainMenu(Rect area, Rect safe)
    {
        Fill(new Rect(-safe.xMin / UIScale, -(Screen.height - safe.yMax) / UIScale, Screen.width / UIScale, Screen.height / UIScale), new Color(.025f, .065f, .09f, .97f));
        if (settingsOpen) DrawLanguageSettings(area);
        else
        {
            bool menuEnabled=GUI.enabled;
            GUI.enabled=menuEnabled && !resetConfirmation;
            float width = Mathf.Min(380, area.width - 36), x = (area.width - width) / 2;
            float viewportHeight = Mathf.Min(478, area.height - 16);
            float top = Mathf.Max(8, (area.height - viewportHeight) / 2);
            menuTextViewport=new Rect(0,top,area.width,viewportHeight);
            menuScroll = GUI.BeginScrollView(menuTextViewport, menuScroll,
                new Rect(0, 0, area.width - 20, 524));
            x -= 10;
            float y = 0;
            Fill(new Rect(area.width / 2 - 38, y, 56, 4), mint);
            GUI.Label(new Rect(x, y + 14, width, 54), "DeutschRoom", title);
            GUI.Label(new Rect(x, y + 68, width, 36), player.Learning.CourseName +
                (player.Voice.IntroAudioPending ? "\nText · Neue Stimme folgt" : ""), small);
            if (MenuButton(new Rect(x, y + 108, width, 44), SupportLanguages.Text("Start / Continue"), true)) Begin();

            if (MenuButton(new Rect(x, y + 160, width, 44), SupportLanguages.Text("Settings"))) settingsOpen = true;
            if (MenuButton(new Rect(x, y + 264, width, 44), SupportLanguages.Text(controls.UsesTouch?"Controls: touch":"Controls: mouse + keyboard")))
                controls.SetMode(controls.UsesTouch ? PlayerControls.ControlMode.KeyboardAndMouse : PlayerControls.ControlMode.Touch);
            if (MenuButton(new Rect(x, y + 316, width, 44), SupportLanguages.Text(music.MusicEnabled?"Music on":"Music off"))) music.Toggle();
            if (MenuButton(new Rect(x, y + 212, width, 44), SupportLanguages.Text("How to play"))) OpenTutorial();
            if (MenuButton(new Rect(x, y + 368, width, 44), SupportLanguages.Text("Controls reference"))) OpenControlsReference();
            if (MenuButton(new Rect(x, y + 420, width, 44), SupportLanguages.Text("Restart course"))) resetConfirmation=true;
            if (MenuButton(new Rect(x, y + 472, width, 44), SupportLanguages.Text("Privacy policy")))
                Application.OpenURL(PrivacyPolicyUrl);
            GUI.EndScrollView();
            GUI.enabled=menuEnabled;
            if(resetConfirmation)
            {
                Fill(new Rect(0,0,area.width,area.height),new Color(.015f,.025f,.045f,.98f));
                float w=Mathf.Min(420,area.width-36),left=(area.width-w)/2,topY=Mathf.Max(16,(area.height-248)/2);
                Fill(new Rect(left-10,topY-10,w+20,248),panel);
                GUI.Label(new Rect(left,topY,w,42),SupportLayout("Restart this course?",SupportStyle(true),w),SupportStyle(true));
                GUI.Label(new Rect(left+12,topY+52,w-24,60),SupportLayout("Your saved course progress will be cleared.",SupportStyle(),w-24),SupportStyle());
                if(MenuButton(new Rect(left,topY+124,w,44),SupportLanguages.Text("Keep my progress"),true))resetConfirmation=false;
                if(MenuButton(new Rect(left,topY+178,w,44),SupportLanguages.Text("Start over")))
                {LearningProgress.ClearSavedProgress();SupportLanguages.ResetCheckpoints();SceneManager.LoadScene(gameObject.scene.path);}
            }
        }
    }

    private void DrawGameplayHud(Rect area)
    {
        Fill(QuickMenuRect, panel);
        SupportLabel(QuickMenuRect,"Menu",true);
        if (quickMenuOpen)
        {
            Fill(PauseRect, panel);
            SupportLabel(PauseRect,"Pause",true);
            Fill(MusicRect, panel);
            SupportLabel(MusicRect, music.MusicEnabled ? "Music on" : "Music off", true);
        }
        if (!controls.UsesTouch && !mapExpanded)
        {
            if (ShowNameTools && player.CanIdentify) DrawActionCircle(HearRect, "Anhören");
            if (ShowDetailTools && player.CanIdentifyPart) DrawActionCircle(PartRect, "Detail");
        }
        DrawTaskBadge();
        if (!mapExpanded && player.Learning.IsReviewTask && !player.Learning.ReviewHintRequested)
        {
            Fill(ReviewHintRect, panel);
            GUI.Label(ReviewHintRect, controls.UsesTouch ? "Ziel zeigen" : "Ziel zeigen (H)", small);
        }
        if (!mapExpanded && (player.Learning.IsPlacementTask || player.Learning.IsScenarioTask) && !ModalOpen)
        { Fill(PlacementResetRect, panel); GUI.Label(PlacementResetRect, "Neu anordnen", small); }
        if (!mapExpanded && player.Learning.IsScenarioTask && !ModalOpen) DrawScenarioOverlays();
        if (player.Learning.IsScenarioTask && player.Learning.ScenarioSession.HasCase && !CaseReaderOpen)
        { Fill(CaseButtonRect,panel);GUI.Label(CaseButtonRect,"Fall lesen / hören",small); }
        if (CaseReaderOpen) DrawCaseReader();
        else if (GrammarAnswerOpen || DialogueOpen) DrawAnswerPanel();

        if (presentation.ShowAudioWarning && !ModalOpen && !FeedbackVisible && !TaskNoticeVisible)
        {
            float width = Mathf.Min(540, area.width - 36);
            Rect warning = new Rect((area.width - width) / 2, 180, width, 58);
            Fill(warning, new Color(.35f, .19f, .06f, .98f));
            GUI.Label(new Rect(warning.x + 12, warning.y + 4, warning.width - 24, 50), presentation.WarningText + "  Einstellungen öffnen", small);
        }
        if (!mapExpanded && !ModalOpen) DrawCaption(area);
        if (!mapExpanded && !ModalOpen && (presentation.ShowText || player.PointerNameVisible) && !FeedbackVisible && !string.IsNullOrEmpty(player.IdentifiedName))
        {
            float width = Mathf.Max(Mathf.Min(220, area.width - 36), Mathf.Min(360, area.width - (ShowMapTools ? 320 : 36)));
            float top = ShowMapTools && area.width < 700 ? MinimapRect.yMax + 10 : 94;
            Rect name = new Rect((area.width - width) / 2, top, width, 58);
            Fill(name, panel);
            GUI.Label(name, player.IdentifiedName, player.IdentifiedName.Contains("\n") ? partNameStyle : nameStyle);
        }
    }

    private void DrawScenarioOverlays()
    {
        if (!FeedbackVisible)
        {
            Fill(ScenarioStatusRect, panel);
            GUI.Label(new Rect(ScenarioStatusRect.x+8,ScenarioStatusRect.y+4,ScenarioStatusRect.width-16,ScenarioStatusRect.height-8),
                player.Learning.ScenarioSession.Status, small);
        }
        if (player.Learning.ScenarioNeedsConfirmation)
        { Fill(ScenarioConfirmRect, panel); GUI.Label(ScenarioConfirmRect, player.Learning.ScenarioSession.ConfirmationLabel + (controls.UsesTouch ? "" : " (T)"), small); }
        if (scenarioCamera == null) scenarioCamera = player.GetComponentInChildren<Camera>();
        var camera = scenarioCamera;
        if (camera != null && !FeedbackVisible)
            foreach (var marker in player.Learning.ScenarioSession.Labels)
            {
                Vector3 screen = camera.WorldToScreenPoint(marker.point);
                if (screen.z <= 0) continue;
                Vector2 point = ToUI(new Vector2(screen.x,screen.y));
                var labelRect = new Rect(point.x-65,point.y-14,130,28);
                if (!labelRect.Overlaps(ScenarioStatusRect)) { Fill(labelRect,panel); GUI.Label(labelRect,marker.label,small); }
            }
    }

    private void DrawCaseReader()
    {
        var session=player.Learning.ScenarioSession;
        Fill(GrammarPanel,panel);
        GUI.Label(new Rect(GrammarPanel.x+12,GrammarPanel.y+6,GrammarPanel.width-135,34),session.CaseTitle+" · "+(session.CasePageIndex+1)+" / "+session.CasePageCount,small);
        if(session.CanCloseCase){Fill(CaseCloseRect,new Color(.15f,.35f,.39f,1));GUI.Label(CaseCloseRect,"Zur Aufgabe",small);}
        if (lastCaseText != session.CurrentCasePage) { lastCaseText = session.CurrentCasePage; caseTextScroll = Vector2.zero; }
        if (caseTextStyle == null) caseTextStyle = new GUIStyle(subtitle) { fontSize = 17, alignment = TextAnchor.UpperLeft, richText = false };
        caseTextViewport = new Rect(GrammarPanel.x+14,GrammarPanel.y+44,GrammarPanel.width-28,184);
        float caseWidth = caseTextViewport.width - 20;
        float caseHeight = Mathf.Max(caseTextViewport.height, TextHeight(caseTextStyle, session.CurrentCasePage, caseWidth));
        caseTextScroll = GUI.BeginScrollView(caseTextViewport, caseTextScroll, new Rect(0,0,caseWidth,caseHeight));
        GUI.Label(new Rect(0,0,caseWidth,caseHeight),session.CurrentCasePage,caseTextStyle);
        GUI.EndScrollView();
        string[] captions={"Zurück","Anhören",session.CasePageIndex+1==session.CasePageCount?"Zur Aufgabe":"Weiter"};
        for(int i=0;i<3;i++){Fill(CasePageButtonRect(i),new Color(.15f,.35f,.39f,1));GUI.Label(CasePageButtonRect(i),captions[i],small);}
    }

    private void DrawAnswerPanel()
    {
        UiSurfaceBox(GrammarPanel);
        var grammar = player.Learning.GrammarTask;
        var dialogue = DialogueOpen ? player.Learning.ScenarioSession.CurrentStep : null;
        string question = dialogue != null ? dialogue.question : grammar.question;
        string feedback = dialogue != null ? player.Learning.ScenarioSession.DialogueFeedback : player.Learning.GrammarFeedback;
        string[] choices = dialogue != null ? dialogue.choices : grammar.choices;
        GUI.Label(new Rect(GrammarPanel.x + 12, GrammarPanel.y + 8, GrammarPanel.width - 24, ScenarioAnswers ? 62 : 90), question, subtitle);
        GUI.Label(new Rect(GrammarPanel.x + 12, GrammarPanel.y + (ScenarioAnswers ? 72 : 98), GrammarPanel.width - 24, ScenarioAnswers ? 40 : 48), feedback, small);
        for (int i = 0; i < 3; i++)
        {
            Rect choiceRect=GrammarChoiceRect(i);UiSurfaceBox(choiceRect,choiceRect.Contains(Event.current.mousePosition));
            string choice=controls.UsesTouch?choices[i]:(i+1)+" · "+choices[i];var style=answerChoice;style.fontSize=small.fontSize;
            while(style.fontSize>10&&TextHeight(style,choice,choiceRect.width)>choiceRect.height-4)style.fontSize--;
            GUI.Label(choiceRect,choice,style);
        }
    }

    private void DrawAudioSettings(Rect area)
    {
        float width = Mathf.Min(480, area.width - 36), x = (area.width - width) / 2;
        float y = Mathf.Max(12, (area.height - 400) / 2);
        SupportLabel(new Rect(x, y, width, 42), "Text & voice");
        string[] labels = { "Text only", "Voice only", "Both" };
        float optionWidth = (width - 16) / 3;
        for (int i = 0; i < 3; i++)
            if (MenuButton(new Rect(x + i * (optionWidth + 8), y + 52, optionWidth, 54), SupportLanguages.Text(labels[i]), (int)presentation.Mode == i))
            {
                presentation.SetMode((LessonPresentation.OutputMode)i);
                player.Voice.Stop();
            }
        SupportLabel(new Rect(x, y + 114, width, 28), SupportLanguages.Text("Voice")+": "+Mathf.RoundToInt(presentation.VoiceVolume*100)+"%",false,false);
        float volume = GUI.HorizontalSlider(new Rect(x + 16, y + 150, width - 32, 28), presentation.VoiceVolume, 0, 1);
        if (Mathf.Abs(volume - presentation.VoiceVolume) > .001f) presentation.SetVoiceVolume(volume);
        if (MenuButton(new Rect(x, y + 184, width, 48), SupportLanguages.Text("Test voice"))) player.Voice.PlayTest();
        if (MenuButton(new Rect(x, y + 242, (width - 10) / 2, 48), SupportLanguages.Text("I cannot hear sound"))) { presentation.ReportNoSound(true); player.Voice.Stop(); }
        if (MenuButton(new Rect(x + (width + 10) / 2, y + 242, (width - 10) / 2, 48), SupportLanguages.Text("Sound works"))) presentation.ReportNoSound(false);
        string hint = player.Voice.IntroAudioPending ? "Die neue Stimme ist noch nicht verfügbar. Diese Lektionen zeigen Text." :
            presentation.ShowAudioWarning ? presentation.WarningText : (Application.isMobilePlatform ? "Kein Ton? Prüfe Medienlautstärke und den Lautlosmodus deines Telefons." : "Kein Ton? Prüfe Ausgabegerät und Lautstärke.");
        GUI.Label(new Rect(x + 4, y + 296, width - 8, 55), hint, small);
        if (MenuButton(new Rect(x, y + 354, width, 46), SupportLanguages.Text("Save & back"), true))
        { presentation.Save(); player.Voice.Stop(); settingsOpen = false; }
    }

    private void DrawCaption(Rect area)
    {
        if (!FeedbackVisible) return;
        string text = FeedbackGerman;
        if (lastFeedbackText != text)
        { lastFeedbackText = text; feedbackScroll = Vector2.zero; }
        if (feedbackGermanStyle == null)
        {
            feedbackGermanStyle = new GUIStyle(subtitle) { fontSize = 18, alignment = TextAnchor.UpperLeft, richText = false };
            feedbackSupportStyle = new GUIStyle(SupportStyle()) { fontSize = 17, richText = false };
        }
        feedbackGermanStyle.normal.textColor = feedbackSupportStyle.normal.textColor = UiText;
        feedbackSupportStyle.font = SupportLanguages.FontFor(SupportLanguages.Selected);
        feedbackSupportStyle.alignment = SupportLanguages.IsRightToLeft ? TextAnchor.UpperRight : TextAnchor.UpperLeft;
        float width = Mathf.Min(540, area.width - (ShowMapTools ? 320 : 36));
        width = Mathf.Max(Mathf.Min(220, area.width - 36), width);
        float textWidth = width - 46;
        string source = GermanLessonSpeech.FeedbackEnglish(text);
        string translated = SupportLanguages.Bilingual && source != null ? SupportLayout(source, feedbackSupportStyle, textWidth) : "";
        float germanHeight = TextHeight(feedbackGermanStyle, text, textWidth);
        float translationHeight = translated.Length == 0 ? 0 : TextHeight(feedbackSupportStyle, translated, textWidth) + 16;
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
        UiSurfaceBox(feedbackRect);
        feedbackViewport = new Rect(feedbackRect.x + 14, feedbackRect.y + 12, width - 28, height - 24);
        feedbackScroll = GUI.BeginScrollView(feedbackViewport, feedbackScroll, new Rect(0, 0, textWidth, Mathf.Max(contentHeight, feedbackViewport.height)));
        GUI.Label(new Rect(0, 0, textWidth, germanHeight), text, feedbackGermanStyle);
        if (translationHeight > 0)
        {
            Fill(new Rect(0, germanHeight + 7, textWidth, 1), UiBorder);
            GUI.Label(new Rect(0, germanHeight + 16, textWidth, translationHeight - 16), translated, feedbackSupportStyle);
        }
        GUI.EndScrollView();
    }
}
