using System.Collections.Generic;
using UnityEngine.InputSystem;
using UnityEngine;
using UnityEngine.SceneManagement;

[DefaultExecutionOrder(-300)]
public sealed partial class RoomExperience : MonoBehaviour
{
    public bool MenuOpen { get; private set; } = true;
    public bool MapExpanded => mapExpanded;
    // Presentation only: completed-task count is already persisted by LearningProgress.
    // Tutorials bypass this so every taught control remains visible and usable.
    public bool ShowNameTools => TutorialOpen || CompletedStartTasks >= 1;
    public bool ShowDetailTools => TutorialOpen || CompletedStartTasks >= 5;
    public bool ShowMapTools => TutorialOpen || CompletedStartTasks >= 3 ||
        (player != null && player.Learning != null &&
         (player.Learning.IsReviewTask || player.Learning.IsPlacementTask || player.Learning.IsScenarioTask));
    private int CompletedStartTasks => player != null && player.Learning != null ? player.Learning.Stage : 0;

    public bool GrammarAnswerOpen => !MenuOpen && !HandsOnActive && player != null && player.Learning != null && player.Learning.GrammarAnswerOpen;
    public bool CaseReaderOpen => !MenuOpen && !HandsOnActive && player != null && player.Learning != null && player.Learning.IsScenarioTask && player.Learning.ScenarioSession?.CaseReaderOpen == true;
    public bool DialogueOpen => !MenuOpen && !HandsOnActive && !CaseReaderOpen && player != null && player.Learning != null && player.Learning.IsScenarioTask && player.Learning.ScenarioSession?.DialogueOpen == true;
    public HandsOnTutorial HandsOn { get; private set; }
    public bool HandsOnActive => HandsOn != null && HandsOn.Active;
    public bool TutorialOpen => tutorialOpen || HandsOnActive;
    public int TutorialStep => tutorialPage;
    public bool ModalOpen => tutorialOpen || languageChoiceOpen || languageCheckpointOpen || GrammarAnswerOpen || CaseReaderOpen || DialogueOpen;
    private bool grammarWasOpen;
    private bool ScenarioAnswers => player != null && player.Learning != null && player.Learning.IsScenarioTask;
    public Rect GrammarPanel => new Rect((UIArea.width - Mathf.Min(ScenarioAnswers ? 640 : 540, UIArea.width - 36)) / 2,
        ScenarioAnswers ? 124 : 140, Mathf.Min(ScenarioAnswers ? 640 : 540, UIArea.width - 36), ScenarioAnswers ? 300 : 220);
    public Rect GrammarChoiceRect(int index) => ScenarioAnswers
        ? new Rect(GrammarPanel.x + 12, GrammarPanel.y + 120 + index * 58, GrammarPanel.width - 24, 54)
        : new Rect(GrammarPanel.x + 12 + index * (GrammarPanel.width - 24) / 3, GrammarPanel.y + 152, (GrammarPanel.width - 30) / 3, 48);
    private Rect ScenarioStatusRect => new Rect(18,145,Mathf.Min(480,UIArea.width-210),100);
    public Rect ScenarioConfirmRect => new Rect(TaskRect.x,TaskRect.yMax+90,TaskRect.width,40);
    public Rect CaseButtonRect => ReviewHintRect;
    public Rect CaseCloseRect => new Rect(GrammarPanel.xMax-110,GrammarPanel.y+6,100,32);
    public Rect CasePageButtonRect(int index) => new Rect(GrammarPanel.x+12+index*(GrammarPanel.width-24)/3,GrammarPanel.y+242,(GrammarPanel.width-36)/3,44);
    private bool entered;
    private bool settingsOpen, resetConfirmation;
    public const string PrivacyPolicyUrl = "https://sinahm.de/deutschroom-privacy.html";
    private const string TutorialSeenKey = "DeutschRoom.ControlsTutorial.v1";
    private const string HandsOnSeenKey = "DeutschRoom.HandsOnTutorial.v1";
    private bool tutorialOpen, tutorialAutoPending;
    private int tutorialPage;
    private int handsOnRenderedStep = -1;
    private int tutorialFocusFrame = -1, tutorialFocusPage = -1;
    private bool tutorialFocusTouch;
    private Rect tutorialFocusArea, tutorialFocusSafeArea, tutorialFocus;
    private Vector2 tutorialScroll, menuScroll;
    private bool quickMenuOpen, mapExpanded;
    private string lastCaption = "";
    private float captionElapsed;
    private LessonPresentation presentation;
    private PlayerControls controls;
    private PlayerInteraction player;
    private BackgroundMusic music;
    private MobileControlsUI mobile;
    private LessonMinimap minimap;
    private GUIStyle title, subtitle, button, nameStyle, partNameStyle, small, taskNumber;
    private GUIStyle tutorialTitle, tutorialBody, tutorialLead, tutorialMeta, answerChoice;
    private readonly GUIContent tutorialBodyContent = new GUIContent(), tutorialLeadContent = new GUIContent();
    private readonly GUIContent handsOnTitle = new GUIContent(), handsOnName = new GUIContent();
    private Texture2D actionCircle, closeCross;
    private Camera scenarioCamera;
    // GUI text measurement is costly on phones and the HUD repeats it on every GUI event.
    private readonly GUIContent measured = new GUIContent();
    // Every style property that changes measured height is part of the key, so styles
    // adjusted between calls (font size, wrapping, weight, padding) never reuse a stale value.
    private readonly Dictionary<(GUIStyle style,Font font,int size,FontStyle weight,bool wrap,int padding,int width,string text),float> measuredHeights =
        new Dictionary<(GUIStyle,Font,int,FontStyle,bool,int,int,string),float>();
    private float TextHeight(GUIStyle style, string text, float width)
    {
        var key=(style,style.font,style.fontSize,style.fontStyle,style.wordWrap,style.padding.horizontal*1000+style.padding.vertical,Mathf.RoundToInt(width),text ?? "");
        if (measuredHeights.TryGetValue(key,out float height)) return height;
        if (measuredHeights.Count>=256) measuredHeights.Clear();
        measured.text=text;
        return measuredHeights[key]=style.CalcHeight(measured,width);
    }
    private bool handsOnCacheValid, handsOnCachedTouch;
    private HandsOnTutorial.PracticeStep handsOnCachedStep;
    private SupportLanguage handsOnCachedLanguage;
    private float handsOnCachedWidth;
    private string handsOnCachedName;
    private float handsOnTitleHeight, handsOnBodyHeight, handsOnNameHeight;
    private float transitionElapsed = 100;
    private int transitionStage;
    private bool transitionComplete;
    private float previousTimeScale = 1;
    private readonly Color mint = new Color(.3f, .94f, .75f);
    private readonly Color panel = new Color(.045f, .065f, .10f, .97f);

    private void Awake()
    {
        controls = GetComponent<PlayerControls>();
        player = GetComponent<PlayerInteraction>();
        mobile = GetComponent<MobileControlsUI>();
        presentation = GetComponent<LessonPresentation>();
        if (presentation == null) presentation = gameObject.AddComponent<LessonPresentation>();
        minimap = GetComponent<LessonMinimap>();
        if (minimap == null) minimap = gameObject.AddComponent<LessonMinimap>();
        mapHelp = GetComponent<MapTargetHelp>();
        if (mapHelp == null) mapHelp = gameObject.AddComponent<MapTargetHelp>();
        music = GetComponent<BackgroundMusic>();
        if (music == null) music = gameObject.AddComponent<BackgroundMusic>();
    }

    private void Start()
    {
        player.Learning.TaskChanged += ShowStageTransition;
        SetMenu(true);
        languageChoiceOpen = !SupportLanguages.HasSelection;
        tutorialAutoPending = PlayerPrefs.GetInt(HandsOnSeenKey, 0) == 0;
        checkpointPending = true;
    }

    private void Update()
    {
        if (StartupLoadingScreen.IsVisible) return;
        if (languageChoiceOpen || languageCheckpointOpen) return;
        HandleHelpTextDrag();
        if (checkpointPending) { CheckLanguageCheckpoint(); if (languageCheckpointOpen) return; }
        if (tutorialAutoPending) { tutorialAutoPending = false; OpenTutorial(); }
        if (HandsOnActive)
        {
            if (GameInput.GetKeyDown(Key.Escape)) CloseTutorial();
            else if (HandsOn.Complete && GameInput.GetKeyDown(Key.Enter)) CloseTutorial();
            return;
        }
        if (tutorialOpen)
        {
            if (GameInput.GetKeyDown(Key.Escape)) CloseTutorial();
            else if (GameInput.GetKeyDown(Key.Enter) || GameInput.GetKeyDown(Key.RightArrow)) AdvanceTutorial();
            else if (GameInput.GetKeyDown(Key.LeftArrow)) { tutorialPage = Mathf.Max(0, tutorialPage - 1); tutorialScroll = Vector2.zero; }
            return;
        }
        if (ModalOpen) { mapExpanded = false; quickMenuOpen = false; }
        if (grammarWasOpen != ModalOpen)
        {
            grammarWasOpen = ModalOpen;
            controls.RefreshContext();
        }
        if (!MenuOpen && !ModalOpen && player.Learning.ScenarioNeedsConfirmation && GameInput.GetKeyDown(Key.T)) player.Learning.ConfirmScenario();
        if (CaseReaderOpen)
        {
            if (GameInput.GetKeyDown(Key.RightArrow) || GameInput.GetKeyDown(Key.PageDown) || GameInput.GetKeyDown(Key.Enter)) player.Learning.ScenarioSession.NextCasePage();
            if (GameInput.GetKeyDown(Key.LeftArrow) || GameInput.GetKeyDown(Key.PageUp)) player.Learning.ScenarioSession.PreviousCasePage();
        }
        if (GrammarAnswerOpen || DialogueOpen)
            for (int i = 0; i < 3; i++)
                if (GameInput.GetKeyDown((Key)((int)Key.Digit1 + i)) || GameInput.GetKeyDown((Key)((int)Key.Numpad1 + i)))
                { if (DialogueOpen) player.Learning.ScenarioSession.SubmitDialogue(player.Learning.CurrentTaskId,i); else player.Learning.SubmitGrammarAnswer(player.Learning.GrammarTask.id, i); break; }
        if (GameInput.GetKeyDown(Key.Escape))
        {
            if(resetConfirmation)resetConfirmation=false;
            else if (settingsOpen) settingsOpen = false;
            else SetMenu(!MenuOpen);
        }
        if (!MenuOpen)
        {
            transitionElapsed=TaskNoticeTiming.Advance(transitionElapsed,Time.unscaledDeltaTime,
                ModalOpen || !string.IsNullOrEmpty(player.IdentifiedName) || NoticePointerReading || !string.IsNullOrEmpty(player.FeedbackText));
            string caption = player.Voice.CurrentCaption;
            if (!player.Voice.IsIdentification && caption != lastCaption && !string.IsNullOrEmpty(caption)) captionElapsed = 0;
            lastCaption = caption;
            if (!FeedbackPointerReading) captionElapsed += Time.unscaledDeltaTime;
            else player.HoldFeedback(Time.unscaledDeltaTime);
        }
    }

    public void SetMenu(bool open)
    {
        if (HandsOnActive || (!open && (languageChoiceOpen || languageCheckpointOpen))) return;
        if (tutorialOpen) return;
        if (open && Time.timeScale > 0) previousTimeScale = Time.timeScale;
        MenuOpen = open;
        if (!open) settingsOpen = false;
        Time.timeScale = open ? 0 : previousTimeScale;
        if(!open)resetConfirmation=false;
        controls.SetMenuOpen(open);
        if (open && player.Voice != null) player.Voice.Stop();
    }

    public void ShowStageTransition()
    {
        player.ClearFeedback(); mapHelpUnavailable = false;
        checkpointPending = true;
        transitionStage = player.Learning.Stage;
        transitionComplete = player.Learning.IsComplete;
        transitionElapsed = 0;
        noticeScroll=Vector2.zero;noticeHeld=false;
        captionElapsed = 0;
    }

    private void Begin()
    {
        entered = true;
        SetMenu(false);
        if (player.Learning.IsPreview) player.Learning.StartLessons();
        else { player.Learning.RepeatTask(); ShowStageTransition(); }
    }

    private void DrawActionCircle(Rect rect, string caption)
    {
        if (actionCircle == null)
        {
            actionCircle = new Texture2D(64, 64, TextureFormat.RGBA32, false) { hideFlags = HideFlags.DontSave };
            for (int y = 0; y < 64; y++) for (int x = 0; x < 64; x++)
                actionCircle.SetPixel(x, y, new Color(1, 1, 1, Mathf.Clamp01(32 - Vector2.Distance(new Vector2(x + .5f, y + .5f), new Vector2(32, 32)))));
            actionCircle.Apply();
        }
        Color before = GUI.color; GUI.color = new Color(.12f, .38f, .46f, .9f);
        GUI.DrawTexture(rect, actionCircle); GUI.color = before;
        GUI.Label(rect, caption, small);
    }

    private static void Fill(Rect rect, Color color)
    {
        Color previous = GUI.color;
        // The rounded-texture overload uses its explicit tint, not GUI.color.
        // Supply the surface colour there so white textures cannot hide light text.
        GUI.color = Color.white;
        GUI.DrawTexture(rect, Texture2D.whiteTexture, ScaleMode.StretchToFill, true, 0,
            new Color(color.r, color.g, color.b, color.a * previous.a), 0,
            Mathf.Min(12, Mathf.Min(rect.width,rect.height)*.2f));
        GUI.color = previous;
    }

    private void Styles()
    {
        if (title != null) return;
        Font font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        title = new GUIStyle(GUI.skin.label) { font = font, fontSize = 38, alignment = TextAnchor.MiddleCenter, fontStyle = FontStyle.Bold };
        title.normal.textColor = Color.white;
        subtitle = new GUIStyle(title) { fontSize = 18, fontStyle = FontStyle.Normal, wordWrap = true };
        button = new GUIStyle(subtitle) { fontSize = 19, fontStyle = FontStyle.Bold };
        nameStyle = new GUIStyle(button) { fontSize = 24 };
        partNameStyle = new GUIStyle(nameStyle) { fontSize = 18 };
        small = new GUIStyle(subtitle) { fontSize = 13 };
        taskNumber = new GUIStyle(button) { fontSize = 16, wordWrap = false };
        tutorialTitle = new GUIStyle(nameStyle) { fontSize = 22, alignment = TextAnchor.UpperLeft };
        tutorialBody = new GUIStyle(subtitle) { fontSize = 16, alignment = TextAnchor.UpperLeft };
        tutorialLead = new GUIStyle(tutorialBody) { fontSize = 18, fontStyle = FontStyle.Bold };
        tutorialLead.normal.textColor = mint;
        tutorialMeta = new GUIStyle(small) { alignment = TextAnchor.MiddleLeft, wordWrap = false };
        answerChoice=new GUIStyle(small);
    }

    private bool MenuButton(Rect rect, string caption, bool primary = false)
    {
        string focusName="menu:"+caption;
        bool focus=GUI.GetNameOfFocusedControl()==focusName;
        bool hover=rect.Contains(Event.current.mousePosition);
        bool press=hover && GameInput.GetMouseButton(0);
        UiSurfaceBox(rect,hover||focus||primary);
        Color fill=primary?new Color(.085f,.27f,.24f):new Color(.08f,.12f,.17f);
        if(hover)fill=Color.Lerp(fill,UiAccent,press?.22f:.10f);
        Fill(new Rect(rect.x+1,rect.y+1,rect.width-2,rect.height-2),fill);
        var textStyle=SupportStyle(true);
        GUI.SetNextControlName(focusName);
        return GUI.Button(rect, SupportLayout(caption,textStyle,rect.width-24,false),textStyle);
    }

    private void OnDestroy()
    {
        if (HandsOnActive && !SceneTeardown.InProgress(this)) HandsOn.Finish();
        if (actionCircle != null) Destroy(actionCircle);
        if (closeCross != null) Destroy(closeCross);
        if (player != null && player.Learning != null) player.Learning.TaskChanged -= ShowStageTransition;
        if (MenuOpen || tutorialOpen) Time.timeScale = previousTimeScale;
    }
}
