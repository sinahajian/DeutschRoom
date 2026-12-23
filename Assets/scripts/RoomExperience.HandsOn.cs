using System.Collections.Generic;
using UnityEngine.InputSystem;
using UnityEngine;
using UnityEngine.SceneManagement;

// First steps guide card (HandsOnTutorial) drawing and layout.
public sealed partial class RoomExperience
{
    public Rect HandsOnCard => new Rect(14, 14, Mathf.Min(370, UIArea.width - 140), Mathf.Min(300,UIArea.height*.5f-30));
    public Rect HandsOnSkipRect => new Rect(UIArea.width - 118, 14, 104, 44);
    private Rect HandsOnTextViewport => new Rect(HandsOnCard.x+16,HandsOnCard.y+44,HandsOnCard.width-32,HandsOnCard.height-(HandsOn.Complete?116:76));
    public Rect HandsOnFinishRect => new Rect(HandsOnCard.x + 16, HandsOnCard.yMax - 60, HandsOnCard.width - 32, 44);

    private void DrawHandsOn(Rect area)
    {
        if (handsOnRenderedStep != (int)HandsOn.Step) { handsOnRenderedStep = (int)HandsOn.Step; tutorialScroll = Vector2.zero; }
        Rect card = HandsOnCard;
        UiSurfaceBox(card,true);
        SupportLabel(new Rect(card.x+16,card.y+10,card.width-32,24),
            SupportStageNumber(Mathf.Min((int)HandsOn.Step+1,HandsOn.StepCount))+" / "+SupportStageNumber(HandsOn.StepCount),false,false);
        var localizedStyle=SupportStyle();
        float textWidth=card.width-68;
        // Text, layout and heights change only with the step, language, input mode or name.
        var language=SupportLanguages.Selected;
        if (!handsOnCacheValid || handsOnCachedStep!=HandsOn.Step || handsOnCachedLanguage!=language ||
            handsOnCachedTouch!=controls.UsesTouch || handsOnCachedWidth!=textWidth || !ReferenceEquals(handsOnCachedName,HandsOn.GermanName))
        {
            handsOnCacheValid=true; handsOnCachedStep=HandsOn.Step; handsOnCachedLanguage=language;
            handsOnCachedTouch=controls.UsesTouch; handsOnCachedWidth=textWidth; handsOnCachedName=HandsOn.GermanName;
            string heading=HandsOn.Complete?"You're ready!":HandsOn.Instruction.title;
            string text=HandsOn.Complete?"Nice work! You can now explore the room and start your lesson.":
                SupportLanguages.Text(HandsOn.Instruction.englishInstruction)+"\n\n"+SupportLanguages.Text(controls.UsesTouch?HandsOn.Instruction.touchHelp:HandsOn.Instruction.keyboardHelp);
            handsOnTitle.text=SupportLayout(heading,localizedStyle,textWidth);
            tutorialBodyContent.text=SupportLayout(text,localizedStyle,textWidth,HandsOn.Complete);
            handsOnName.text=HandsOn.GermanName;
            handsOnTitleHeight=localizedStyle.CalcHeight(handsOnTitle,textWidth);
            handsOnBodyHeight=localizedStyle.CalcHeight(tutorialBodyContent,textWidth);
            handsOnNameHeight=string.IsNullOrEmpty(handsOnName.text)?0:nameStyle.CalcHeight(handsOnName,textWidth)+14;
        }
        // All copy shares one measured scroll area, so heading/name/body cannot overlap.
        Rect viewport=HandsOnTextViewport;
        float headingHeight=handsOnTitleHeight, bodyHeight=handsOnBodyHeight, nameHeight=handsOnNameHeight;
        float height=headingHeight+16+bodyHeight+nameHeight;
        tutorialScroll=GUI.BeginScrollView(viewport,tutorialScroll,new Rect(0,0,textWidth,Mathf.Max(height,viewport.height)));
        GUI.Label(new Rect(0,0,textWidth,headingHeight),handsOnTitle,localizedStyle);
        if(nameHeight>0) GUI.Label(new Rect(0,headingHeight+12,textWidth,nameHeight-14),handsOnName,nameStyle);
        GUI.Label(new Rect(0,headingHeight+16+nameHeight,textWidth,bodyHeight),tutorialBodyContent,localizedStyle);
        GUI.EndScrollView();
        float progress=(float)(int)HandsOn.Step/HandsOn.StepCount;
        Fill(new Rect(card.x+16,card.yMax-16,card.width-32,3),new Color(.16f,.28f,.32f));
        Fill(new Rect(card.x+16,card.yMax-16,(card.width-32)*progress,3),mint);
        Fill(HandsOnSkipRect,new Color(.15f,.22f,.26f));SupportLabel(HandsOnSkipRect,"Skip",true);
        if (HandsOn.Complete)
        {Fill(HandsOnFinishRect,new Color(.1f,.43f,.36f));SupportLabel(HandsOnFinishRect,"Start lesson",true);return;}
        string key="";Rect action=default;
        string control = HandsOn.Step==HandsOnTutorial.PracticeStep.Name?"Hear":HandsOn.Step==HandsOnTutorial.PracticeStep.Pickup?"Interact":
            HandsOn.Step==HandsOnTutorial.PracticeStep.Rotate?"Rotate":HandsOn.Step==HandsOnTutorial.PracticeStep.Place?"Place":"";
        if (!string.IsNullOrEmpty(control))
        {
            if (controls.UsesTouch)
            {
                Rect screen=control=="Hear"?mobile.Layout.HearButton:control=="Interact"?mobile.Layout.InteractButton:
                    control=="Rotate"?mobile.Layout.RotateButton:mobile.Layout.PlaceButton;
                if (screen.width>0) {Vector2 point=ToUI(new Vector2(screen.xMin,screen.yMax));action=new Rect(point.x,point.y,screen.width/UIScale,screen.height/UIScale);}
            }
            else
            {
                action=control=="Hear"?HearRect:new Rect(area.width-104,area.height-180,84,76);
                key=control=="Hear"?"ANHÖREN\nF":control=="Interact"?"AUFHEBEN\nE":control=="Rotate"?"DREHEN\nR":"ABLEGEN\nG";
                DrawActionCircle(action,key);
            }
            if (action.width>0)
            {
                Fill(new Rect(action.x-4,action.y-4,action.width+8,3),mint);Fill(new Rect(action.x-4,action.yMax+1,action.width+8,3),mint);
                Fill(new Rect(action.x-4,action.y-4,3,action.height+8),mint);Fill(new Rect(action.xMax+1,action.y-4,3,action.height+8),mint);
            }
        }
    }
}
