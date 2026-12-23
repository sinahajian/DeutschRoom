using UnityEngine;

// OnDestroy also runs while a scene unloads or the app quits. Other scene objects may
// already be gone then, so restoring poses/activation would touch destroyed objects.
public static class SceneTeardown
{
    private static bool quitting;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void Register()
    {
        quitting = false;
        Application.quitting -= OnQuitting;
        Application.quitting += OnQuitting;
    }

    private static void OnQuitting() => quitting = true;

    // True when the component is destroyed as part of scene unload or application quit,
    // rather than by gameplay code while its scene keeps running.
    public static bool InProgress(Component owner) =>
        quitting || owner == null || !owner.gameObject.scene.isLoaded;
}
