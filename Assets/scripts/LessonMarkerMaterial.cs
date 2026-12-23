using UnityEngine;

// Shared source for lesson highlight materials. A missing Resources asset logs once and
// falls back to a plain unlit material instead of breaking the lesson with a null.
public static class LessonMarkerMaterial
{
    private const string ResourcePath = "Lessons/PlacementZone";
    private static Material fallback;
    private static bool reported;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void ResetStatics() { fallback = null; reported = false; }

    public static Material Template
    {
        get
        {
            var loaded = Resources.Load<Material>(ResourcePath);
            if (loaded != null) return loaded;
            if (!reported) { Debug.LogError("Missing lesson marker material Resources/" + ResourcePath); reported = true; }
            if (fallback == null)
            {
                Shader shader = Shader.Find("Universal Render Pipeline/Unlit") ?? Shader.Find("Sprites/Default");
                fallback = new Material(shader) { name = "Lesson marker fallback", hideFlags = HideFlags.DontSave };
            }
            return fallback;
        }
    }

    // A private instance the caller owns and destroys.
    public static Material Instance() => new Material(Template) { hideFlags = HideFlags.DontSave };
}
