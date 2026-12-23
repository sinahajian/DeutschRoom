using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using UnityEngine.SceneManagement;

// Mobile runtime settings. Nothing here changes saved assets: the URP asset and the
// volume profile are only modified in players (never in the Editor), and only in memory.
public sealed class MobileFramePacing : MonoBehaviour
{
    public const float MinimumScale = .65f;
    private const float Window = 2f, ProbeAfter = 20f;
    private UniversalRenderPipelineAsset pipeline;
    private float startScale, windowStart, goodSince;
    private readonly float[] samples = new float[256];
    private int count;
    private bool probing, probeFailed;
    private int slowAtMinimum;
    private const string TierCapKey = "DeutschRoom.QualityTierCap", TierBuildKey = "DeutschRoom.QualityTierBuild";
    // The Play versionCode advances with every CI build while VersionCode stays the release number.
    private static string InstalledBuild => Application.version + "/" + StartupLoadingScreen.InstalledVersionCode;

    // Hardware tier for this run. Desktop and the Editor keep the authored (high) settings.
    public static DeviceQualityTier Tier { get; private set; } = DeviceQualityTier.High;
    public static DeviceQualityProfile Profile => DeviceQualityRules.Profile(Tier);

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void ResetStatics() => Tier = DeviceQualityTier.High;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    private static void Configure()
    {
        if (!Application.isMobilePlatform) return;
        // Avoid Unity's default 30 FPS mobile cap. Touch/camera input still uses
        // current-frame displacement; this does not add smoothing or input delay.
        Application.targetFrameRate = 60;
        // Reading, listening and loading involve no touches; without this the
        // system dims the screen after its timeout and then turns it off.
        Screen.sleepTimeout = SleepTimeout.NeverSleep;
        // A cap learned from slow play applies until the next app update.
        if (PlayerPrefs.GetString(TierBuildKey, "") != InstalledBuild) PlayerPrefs.DeleteKey(TierCapKey);
        Tier = DeviceQualityRules.Effective(
            DeviceQualityRules.Classify(Application.platform == RuntimePlatform.Android, SystemInfo.systemMemorySize, SystemInfo.processorCount),
            PlayerPrefs.GetInt(TierCapKey, -1));
        PreferEvenRefreshRate();
        SceneManager.sceneLoaded -= OnSceneLoaded;
        SceneManager.sceneLoaded += OnSceneLoaded;
        if (Application.isEditor) return;
        var go = new GameObject("Mobile frame pacing") { hideFlags = HideFlags.HideAndDontSave };
        DontDestroyOnLoad(go);
        go.AddComponent<MobileFramePacing>();
    }

    // 60 FPS on a 90 Hz panel alternates one- and two-refresh frames, which reads as
    // stutter while walking or turning. Ask for a 60 Hz mode when the display has one.
    private static void PreferEvenRefreshRate()
    {
#if UNITY_ANDROID && !UNITY_EDITOR
        var current = Screen.currentResolution;
        double hz = current.refreshRateRatio.value;
        if (hz < 61 || System.Math.Abs(hz / 60 - System.Math.Round(hz / 60)) < .02) return;
        foreach (var mode in Screen.resolutions)
        {
            if (System.Math.Abs(mode.refreshRateRatio.value - 60) > 1.5) continue;
            Screen.SetResolution(Screen.width, Screen.height, Screen.fullScreenMode, mode.refreshRateRatio);
            return;
        }
#endif
    }

    private static void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        if (!Application.isMobilePlatform) return;
        ApplySceneQuality();
    }

    private static void ApplySceneQuality()
    {
        DeviceQualityProfile profile = Profile;
        // Bicubic bloom upsampling at full resolution is costly on phone GPUs; the subtle
        // 0.1-intensity glow looks the same with standard filtering at quarter resolution.
        // Weak phones skip the glow entirely.
        foreach (var volume in FindObjectsByType<Volume>())
        {
            if (volume.sharedProfile == null || !volume.sharedProfile.Has<Bloom>()) continue;
            if (!volume.profile.TryGet(out Bloom bloom)) continue;
            bloom.active = profile.bloom;
            bloom.highQualityFiltering.Override(false);
            bloom.downscale.Override(BloomDownscaleMode.Quarter);
        }
        if (profile.softShadows) return;
        // Soft shadow filtering samples the shadow map many times per pixel.
        foreach (var light in FindObjectsByType<Light>())
            if (light.shadows == LightShadows.Soft) light.shadows = LightShadows.Hard;
    }

    private void ApplyPipelineQuality()
    {
        DeviceQualityProfile profile = Profile;
        pipeline.msaaSampleCount = profile.msaa;
        pipeline.mainLightShadowmapResolution = profile.shadowResolution;
        pipeline.shadowDistance = profile.shadowDistance;
        // Room lights stay realtime because players switch them; limit how many shade one object.
        pipeline.maxAdditionalLightsCount = profile.lightsPerObject;
    }

    private void Start()
    {
        pipeline = GraphicsSettings.currentRenderPipeline as UniversalRenderPipelineAsset;
        if (pipeline == null) { enabled = false; return; }
        // Start from the hardware tier's resolution and adapt from there.
        startScale = DeviceQualityRules.StartScale(Tier, Mathf.Min(Screen.width, Screen.height), MinimumScale);
        pipeline.renderScale = startScale;
        ApplyPipelineQuality();
        windowStart = Time.unscaledTime;
    }

    private void Update()
    {
        // Loading, pauses and menus are not representative of play.
        if (StartupLoadingScreen.IsVisible || Time.timeScale <= 0 || !Application.isFocused)
        { count = 0; windowStart = Time.unscaledTime; goodSince = Time.unscaledTime; return; }
        float dt = Time.unscaledDeltaTime;
        if (dt < .25f && count < samples.Length) samples[count++] = dt;
        if (Time.unscaledTime - windowStart < Window) return;
        float median = Median();
        count = 0; windowStart = Time.unscaledTime;
        float scale = pipeline.renderScale;
        if (median > AdaptiveRenderScale.Slow && scale <= MinimumScale + .001f) { if (++slowAtMinimum >= 2) Demote(); }
        else slowAtMinimum = 0;
        int decision = AdaptiveRenderScale.Decide(median, scale, startScale, Time.unscaledTime - goodSince >= ProbeAfter && !probeFailed);
        if (decision < 0)
        {
            if (probing) probeFailed = true; // the last raise was too much; stay below it
            probing = false;
            pipeline.renderScale = Mathf.Max(MinimumScale, scale - .1f);
            goodSince = Time.unscaledTime;
        }
        else if (decision > 0)
        {
            probing = true;
            pipeline.renderScale = Mathf.Min(1, scale + .05f);
            goodSince = Time.unscaledTime;
        }
        else if (median > AdaptiveRenderScale.Smooth) goodSince = Time.unscaledTime;
    }

    // Still slow at the lowest resolution: drop to the next lighter feature set and
    // remember it, so the next launch on this device starts there.
    private void Demote()
    {
        slowAtMinimum = 0;
        if (Tier == DeviceQualityTier.Low) return;
        Tier = Tier - 1;
        PlayerPrefs.SetInt(TierCapKey, (int)Tier);
        PlayerPrefs.SetString(TierBuildKey, InstalledBuild);
        PlayerPrefs.Save();
        ApplyPipelineQuality();
        ApplySceneQuality();
        probeFailed = false; probing = false;
        goodSince = Time.unscaledTime;
    }

    private float Median()
    {
        if (count == 0) return 0;
        System.Array.Sort(samples, 0, count);
        return samples[count / 2];
    }
}

public static class AdaptiveRenderScale
{
    public const float Slow = 1f / 52, Smooth = 1f / 57;
    // -1 lowers resolution, +1 tries a little more, 0 keeps it.
    public static int Decide(float medianFrame, float scale, float startScale, bool mayProbe)
    {
        if (medianFrame <= 0) return 0;
        if (medianFrame > Slow && scale > MobileFramePacing.MinimumScale + .001f) return -1;
        if (mayProbe && medianFrame <= Smooth && scale < 1 - .001f) return 1;
        return 0;
    }
}
