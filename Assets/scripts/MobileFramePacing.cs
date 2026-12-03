using UnityEngine;

public static class MobileFramePacing
{
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    private static void Configure()
    {
        // Avoid Unity's default 30 FPS mobile cap. Touch/camera input still uses
        // current-frame displacement; this does not add smoothing or input delay.
        if(Application.isMobilePlatform)Application.targetFrameRate=60;
    }
}
