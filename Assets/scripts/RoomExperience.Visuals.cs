using UnityEngine.InputSystem;
using UnityEngine;

public sealed partial class RoomExperience
{
    // Shared visual tokens: opaque surfaces keep text contrast independent of the room.
    private static readonly Color UiSurface = new Color(.055f,.078f,.11f,1);
    private static readonly Color UiBorder = new Color(.22f,.29f,.36f,1);
    private static readonly Color UiMuted = new Color(.72f,.79f,.85f,1);
    private static readonly Color UiText = new Color(.96f,.98f,1,1);
    private static readonly Color UiAccent = new Color(.43f,.94f,.78f,1);
    private Rect taskNoticeRect;
    private Vector2 noticeScroll;
    private bool noticeHeld;
    private bool TaskNoticeVisible => !MenuOpen && !TutorialOpen && !ModalOpen && !mapExpanded &&
        !FeedbackVisible && !player.Learning.IsPreview && transitionElapsed<TaskNoticeDuration && string.IsNullOrEmpty(player.IdentifiedName);
    // White anti-aliased X, tinted when drawn.
    private Texture2D CloseCross
    {
        get
        {
            if(closeCross!=null)return closeCross;
            const int size=42;
            closeCross=new Texture2D(size,size,TextureFormat.RGBA32,false){hideFlags=HideFlags.DontSave,filterMode=FilterMode.Bilinear,wrapMode=TextureWrapMode.Clamp};
            var pixels=new Color32[size*size];
            float half=size/2f,reach=half-3,thickness=2.6f;
            for(int y=0;y<size;y++)for(int x=0;x<size;x++)
            {
                float px=x+.5f-half,py=y+.5f-half;
                float d=Mathf.Min(Mathf.Abs(px-py),Mathf.Abs(px+py))/1.41421356f;
                float inside=Mathf.Max(Mathf.Abs(px),Mathf.Abs(py))<=reach?1:0;
                float alpha=Mathf.Clamp01(thickness-d)*inside;
                pixels[y*size+x]=new Color32(255,255,255,(byte)(alpha*255));
            }
            closeCross.SetPixels32(pixels);closeCross.Apply(false,true);
            return closeCross;
        }
    }
    private Rect NoticeCloseRect => new Rect(taskNoticeRect.xMax-54,taskNoticeRect.y+10,44,44);

    private Rect feedbackRect, feedbackViewport;
    private Vector2 feedbackScroll;
    private string lastFeedbackText;
    private bool feedbackHeld;
    private string FeedbackGerman => !string.IsNullOrEmpty(player.FeedbackText) ? player.FeedbackText : player.Voice.CurrentCaption;
    private bool FeedbackVisible => !MenuOpen && !TutorialOpen && !ModalOpen && !mapExpanded &&
        (!string.IsNullOrEmpty(player.FeedbackText) ||
         (presentation.ShowText && !player.Voice.IsIdentification && !player.Learning.IsPreview &&
          !player.Learning.IsScenarioTask && captionElapsed < 7 &&
          !string.IsNullOrEmpty(player.Voice.CurrentCaption) && player.Voice.CurrentCaption != player.Learning.TaskSpeech &&
          transitionElapsed >= TaskNoticeDuration));
    private bool FeedbackPointerReading => FeedbackVisible && (feedbackHeld || (!controls.UsesTouch &&
        (GameInput.GetKey(Key.LeftAlt) || GameInput.GetKey(Key.RightAlt)) && feedbackRect.Contains(ToUI(GameInput.mousePosition))));

    // Replay icon (open ring with an arrow head) baked once; tinted when drawn.
    private Texture2D replayIcon;
    private Texture2D ReplayIcon
    {
        get
        {
            if (replayIcon != null) return replayIcon;
            const int size = 52; const float units = 26, half = units / 2;
            var points = new Vector2[17];
            for (int i = 0; i < points.Length; i++)
            {
                float angle = -.2f + i * (Mathf.PI * 1.65f) / 16;
                points[i] = new Vector2(half, half) + new Vector2(Mathf.Cos(angle), Mathf.Sin(angle)) * units * .32f;
            }
            Vector2 tip = points[16];
            var pixels = new Color32[size * size];
            for (int y = 0; y < size; y++) for (int x = 0; x < size; x++)
            {
                // Texture rows grow upward; UI y grows downward.
                Vector2 p = new Vector2((x + .5f) * units / size, units - (y + .5f) * units / size);
                float d = Mathf.Min(SegmentDistance(p, tip, tip + new Vector2(-5, -1)), SegmentDistance(p, tip, tip + new Vector2(1, -5)));
                for (int i = 1; i < points.Length; i++) d = Mathf.Min(d, SegmentDistance(p, points[i - 1], points[i]));
                pixels[y * size + x] = new Color32(255, 255, 255, (byte)(Mathf.Clamp01((.85f - d) * 2 + .5f) * 255));
            }
            replayIcon = new Texture2D(size, size, TextureFormat.RGBA32, false)
            { hideFlags = HideFlags.DontSave, filterMode = FilterMode.Bilinear, wrapMode = TextureWrapMode.Clamp };
            replayIcon.SetPixels32(pixels); replayIcon.Apply(false, true);
            return replayIcon;
        }
    }
    private static float SegmentDistance(Vector2 p, Vector2 a, Vector2 b)
    {
        Vector2 ab = b - a;
        return Vector2.Distance(p, a + ab * Mathf.Clamp01(Vector2.Dot(p - a, ab) / ab.sqrMagnitude));
    }
    private bool NoticePointerReading => TaskNoticeVisible && (noticeHeld || (!controls.UsesTouch &&
        (GameInput.GetKey(Key.LeftAlt)||GameInput.GetKey(Key.RightAlt)) && taskNoticeRect.Contains(ToUI(GameInput.mousePosition))));
}
