using System.Collections.Generic;
using UnityEngine.InputSystem;
using UnityEngine;
using UnityEngine.SceneManagement;

// Touch/mouse hit testing for the IMGUI HUD, menus and guides.
public sealed partial class RoomExperience
{
    public bool TryPointer(Vector2 position)
    {
        Vector2 ui = ToUI(position);
        if (languageChoiceOpen || languageCheckpointOpen) return true;
        if (quickMenuOpen && !MenuOpen && !TutorialOpen && !ModalOpen)
        {
            // The open popover owns this press, including clicks on controls behind it.
            if (PauseRect.Contains(ui)) { quickMenuOpen = false; SetMenu(true); }
            else if (MusicRect.Contains(ui)) music.Toggle();
            else quickMenuOpen = false;
            return true;
        }
        if (!MenuOpen && !TutorialOpen && !ModalOpen && FeedbackVisible)
        {
            if (feedbackRect.Contains(ui)) return true;
            if (player.FeedbackText == "Komm näher an den Gegenstand heran.")
            {
                player.ClearFeedback(); feedbackHeld = false; textScrollFinger = -1;
                return true; // Dismiss only; do not activate the object/button behind it.
            }
        }
        if(TaskNoticeVisible)
        {
            if(!taskNoticeRect.Contains(ui) || NoticeCloseRect.Contains(ui))
            {
                transitionElapsed=TaskNoticeDuration;noticeHeld=false;textScrollFinger=-1;
            }
            // Consume dismissal so the same press cannot activate a control or object behind it.
            return true;
        }
        if (!MenuOpen && !ModalOpen && !TutorialOpen && !mapExpanded && TaskRect.Contains(ui))
        { player.Learning.RepeatTask(); ShowStageTransition(); return true; }
        if (HandsOnActive)
        {
            if (HandsOnSkipRect.Contains(ui) || HandsOn.Complete && HandsOnFinishRect.Contains(ui)) { CloseTutorial(); return true; }
            if (HandsOnCard.Contains(ui) || HandsOn.Complete) return true;
            Rect hear = controls.UsesTouch && mobile != null ? mobile.Layout.HearButton : HearRect;
            Vector2 at = controls.UsesTouch ? position : ui;
            if (ShowNameTools && player.CanIdentify && InCircle(hear, at)) { player.IdentifyFocused(); return true; }
            return false;
        }
        if (tutorialOpen)
        {
            if (TutorialNextRect.Contains(ui)) AdvanceTutorial();
            else if (TutorialBackRect.Contains(ui)) { tutorialPage = Mathf.Max(0, tutorialPage - 1); tutorialScroll = Vector2.zero; }
            else if (TutorialSkipRect.Contains(ui)) CloseTutorial();
            return true;
        }
        if (MenuOpen) return true;
        if (player.Learning.IsScenarioTask && player.Learning.ScenarioSession.HasCase && !CaseReaderOpen && CaseButtonRect.Contains(ui))
        { player.Learning.ScenarioSession.OpenCase(); return true; }
        if (CaseReaderOpen)
        {
            var session=player.Learning.ScenarioSession;
            if(QuickMenuRect.Contains(ui)){SetMenu(true);return true;}
            if(CaseCloseRect.Contains(ui)&&session.CanCloseCase){session.CloseCase();return true;}
            if(CasePageButtonRect(0).Contains(ui))session.PreviousCasePage();
            else if(CasePageButtonRect(1).Contains(ui))session.SpeakCasePage();
            else if(CasePageButtonRect(2).Contains(ui))session.NextCasePage();
            return true;
        }
        if (GrammarAnswerOpen || DialogueOpen)
        {
            if (QuickMenuRect.Contains(ui)) { SetMenu(true); return true; }
            string taskId = player.Learning.GrammarTask.id;
            for (int i = 0; i < 3; i++)
                if (GrammarChoiceRect(i).Contains(ui)) { if(DialogueOpen)player.Learning.ScenarioSession.SubmitDialogue(taskId,i); else player.Learning.SubmitGrammarAnswer(taskId, i); break; }
            return true;
        }
        if (QuickMenuRect.Contains(ui)) { mapExpanded = false; quickMenuOpen = !quickMenuOpen; return true; }
        if (!mapExpanded && player.Learning.ScenarioNeedsConfirmation && ScenarioConfirmRect.Contains(ui))
        { player.Learning.ConfirmScenario(); return true; }
        if (!mapExpanded && !FeedbackVisible && player.Learning.IsScenarioTask && ScenarioStatusRect.Contains(ui)) return true;
        if (!mapExpanded && (player.Learning.IsPlacementTask || player.Learning.IsScenarioTask) && PlacementResetRect.Contains(ui))
        { player.Learning.ResetPlacementPractice(); return true; }
        if (!mapExpanded && player.Learning.IsReviewTask && !player.Learning.ReviewHintRequested && ReviewHintRect.Contains(ui))
        { player.Learning.RevealReviewTarget(); return true; }
        if (mapExpanded && !TutorialOpen && !ModalOpen)
        {
            if (MapHelpButtonRect.Contains(ui)) { ToggleMapHelp(); return true; }
            if (MapCloseButtonRect.Contains(ui)) { mapExpanded = false; controls.RefreshContext(); return true; }
        }
        if (ShowWorldHelpBanner && MapHelpBannerRect.Contains(ui)) return true;
        if (ShowMapTools && MinimapRect.Contains(ui)) { mapExpanded = !mapExpanded; quickMenuOpen = false; controls.RefreshContext(); return true; }
        if (mapExpanded) { mapExpanded = false; controls.RefreshContext(); return true; }
        if (controls.UsesTouch && mobile != null)
        {
            TouchControlLayout buttons = mobile.Layout;
            if (ShowNameTools && player.CanIdentify && InCircle(buttons.HearButton, position)) { player.IdentifyFocused(); return true; }
            if (ShowDetailTools && player.CanIdentifyPart && InCircle(buttons.PartButton, position)) { player.IdentifyFocusedPart(); return true; }
            if (InCircle(buttons.StandUpButton, position) || InCircle(buttons.InteractButton, position) || InCircle(buttons.PlaceButton, position) || InCircle(buttons.RotateButton, position)) return false;
        }
        else
        {
            if (ShowNameTools && player.CanIdentify && InCircle(HearRect, ui)) { player.IdentifyFocused(); return true; }
            if (ShowDetailTools && player.CanIdentifyPart && InCircle(PartRect, ui)) { player.IdentifyFocusedPart(); return true; }
        }
        if (presentation.ShowAudioWarning && ui.y >= 180 && ui.y <= 238)
        { SetMenu(true); settingsOpen = true; return true; }
        if (controls.UsesTouch && mobile != null)
        {
            TouchControlLayout layout = mobile.Layout;
            if (layout.InteractButton.Contains(position) || layout.PlaceButton.Contains(position) ||
                layout.RotateButton.Contains(position) || Vector2.Distance(position, layout.JoystickCenter) <= layout.JoystickRadius * 1.4f)
                return false;
        }
        return false;
    }

    private static bool InCircle(Rect rect, Vector2 point) => rect.width > 0 &&
        Vector2.Distance(rect.center, point) <= rect.width / 2;
}
