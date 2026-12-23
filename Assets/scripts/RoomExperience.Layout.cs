using System.Collections.Generic;
using UnityEngine.InputSystem;
using UnityEngine;
using UnityEngine.SceneManagement;

// Safe-area coordinate system, UI scale and fixed HUD rectangles.
public sealed partial class RoomExperience
{
    // Both drawing and hit testing use this exact safe-area coordinate system.
    public static Rect SafeScreenArea
    {
        get
        {
            Rect area = Screen.safeArea;
            return area.width > 0 && area.height > 0 ? area : new Rect(0, 0, Screen.width, Screen.height);
        }
    }
    private float UIScale
    {
        get
        {
            Rect safe = SafeScreenArea;
            float reference = controls != null && controls.UsesTouch ? 430f : 650f;
            return Mathf.Max(.5f, Mathf.Min(safe.width / reference, safe.height / reference));
        }
    }
    private Rect UIArea => new Rect(0, 0, SafeScreenArea.width / UIScale, SafeScreenArea.height / UIScale);
    public Rect QuickMenuRect => new Rect(ShowMapTools ? 148 : 18, 18, 48, 48);
    public Rect PauseRect => new Rect(QuickMenuRect.x, 74, 120, 44);
    public Rect MusicRect => new Rect(QuickMenuRect.x, 124, 120, 44);
    public Rect HearRect => new Rect(UIArea.width - 94, UIArea.height - 210, 76, 76);
    public Rect PartRect => new Rect(UIArea.width - 180, UIArea.height - 210, 76, 76);
    public Rect TaskRect => new Rect(UIArea.width-198,18,180,58);
    public Rect PlacementResetRect => new Rect(TaskRect.x,TaskRect.yMax+50,TaskRect.width,34);
    public Rect ReviewHintRect => new Rect(TaskRect.x,TaskRect.yMax+8,TaskRect.width,34);
    public Rect MinimapRect => mapExpanded
        ? new Rect(18, 138, UIArea.width - 36, Mathf.Max(120, UIArea.height - 220))
        : LessonMinimap.Layout(UIArea.width);
    private Vector2 ToUI(Vector2 screen)
    {
        Rect safe = SafeScreenArea;
        return new Vector2((screen.x - safe.xMin) / UIScale, (safe.yMax - screen.y) / UIScale);
    }
}
