using System;

// Scene loading reaches 0.9 before activation; reserve the final 5% for entry
// initialization. Completion is explicitly set only after the home is ready.
public static class StartupLoadingRules
{
    public static float Progress(float sceneProgress, bool ready)
    {
        if (ready) return 1;
        if (float.IsNaN(sceneProgress) || float.IsInfinity(sceneProgress)) return 0;
        return Math.Max(0, Math.Min(.95f, sceneProgress / .9f * .95f));
    }
    public static bool ValidSceneOrder(string[] scenes, string startup, string gameplay) =>
        scenes != null && scenes.Length >= 2 && scenes[0] == startup && Array.IndexOf(scenes, gameplay) > 0;
}
