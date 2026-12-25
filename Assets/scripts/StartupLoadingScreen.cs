using System;
using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.Networking;
using UnityEngine.UI;
using UnityEngine.Rendering.Universal;

// A deliberately small first scene: render artwork before requesting the home.
[DefaultExecutionOrder(-10000)]
public sealed class StartupLoadingScreen : MonoBehaviour
{
    public const string StartupScenePath = "Assets/Scenes/Startup.unity";
    public const string GameplayScenePath = "Assets/Scenes/SampleScene.unity";
    public const string ArtworkResource = "Branding/DeutschRoom-loading";
    private static StartupLoadingScreen instance;
    public static bool IsVisible => instance != null;
    private RectTransform safeRoot, titleRect, statusRect, trackRect;
    private Canvas loadingCanvas;
    private RawImage artwork;
    private Image fill;
    private Text status;
    private Texture2D loadedArtwork;
    private Vector2 lastSize;
    private Rect lastSafeArea;
    private bool failed;
    private bool updateCheckWaiting, retryUpdateCheck, continueWithoutUpdate, updateRequired;
    private string updateStoreUrl, updateMessage;
    private float progress;
    private static readonly Color Navy = new Color(.035f, .10f, .16f);
    private static readonly Color Mint = new Color(.60f, .89f, .79f);

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void ResetStatics() { instance = null; cachedVersionCode = -1; }

    private void Awake()
    {
        if (instance != null) { Destroy(gameObject); return; }
        instance = this;
        DontDestroyOnLoad(gameObject);
        var cameraRoot = new GameObject("Loading camera");
        cameraRoot.transform.SetParent(transform, false);
        var camera = cameraRoot.AddComponent<Camera>();
        camera.clearFlags = CameraClearFlags.SolidColor;
        camera.backgroundColor = Navy;
        camera.cullingMask = 0;
        camera.depth = -100;
        var canvasRoot = new GameObject("Loading canvas", typeof(RectTransform), typeof(Canvas), typeof(CanvasScaler));
        canvasRoot.transform.SetParent(transform, false);
        var canvas = loadingCanvas = canvasRoot.GetComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = 32767;
        var scaler = canvasRoot.GetComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1280, 720);
        scaler.matchWidthOrHeight = .5f;
        var background = Rect("Background", canvasRoot.transform);
        Stretch(background);
        background.gameObject.AddComponent<Image>().color = Navy;
        var artRect = Rect("Loading artwork", canvasRoot.transform);
        Stretch(artRect);
        artwork = artRect.gameObject.AddComponent<RawImage>();
        artwork.color = Color.clear;
        artwork.raycastTarget = false;
        var fit = artRect.gameObject.AddComponent<AspectRatioFitter>();
        fit.aspectMode = AspectRatioFitter.AspectMode.FitInParent;
        fit.aspectRatio = 16f / 9f;
        safeRoot = Rect("Safe area", canvasRoot.transform);
        titleRect = Label("DeutschRoom", 56, Color.white).rectTransform;
        status = Label("Wird geladen ...", 22, Mint);
        statusRect = status.rectTransform;
        trackRect = Rect("Progress track", safeRoot);
        trackRect.gameObject.AddComponent<Image>().color = new Color(.15f, .28f, .34f);
        var fillRect = Rect("Progress", trackRect);
        fill = fillRect.gameObject.AddComponent<Image>();
        fill.color = Mint;
        fillRect.anchorMin = Vector2.zero; fillRect.anchorMax = new Vector2(0, 1);
        fillRect.offsetMin = fillRect.offsetMax = Vector2.zero;
        RefreshLayout();
    }

    private IEnumerator Start()
    {
        if (instance != this) yield break;
        var request = Resources.LoadAsync<Texture2D>(ArtworkResource);
        yield return request;
        loadedArtwork = request.asset as Texture2D;
        if (loadedArtwork != null)
        {
            artwork.texture = loadedArtwork;
            artwork.color = Color.white;
            artwork.GetComponent<AspectRatioFitter>().aspectRatio = loadedArtwork.width / (float)loadedArtwork.height;
        }
        else Debug.LogWarning("Loading artwork is missing; the readable loading panel remains available.");
        // Give the actual loading UI a rendered frame before the expensive scene.
        yield return null;
        yield return null;
        // The version check runs while the home loads; activation waits for its answer,
        // so a forced update still blocks play but no longer delays loading.
        versionCheckDone = false;
        StartCoroutine(RunVersionCheck());
        AsyncOperation load = null;
        try
        {
            if (!Application.CanStreamedLevelBeLoaded(GameplayScenePath))
                throw new InvalidOperationException("The home scene is absent from the build: " + GameplayScenePath);
            load = SceneManager.LoadSceneAsync(GameplayScenePath, LoadSceneMode.Single);
            if (load != null) load.allowSceneActivation = false;
        }
        catch (Exception error) { failed = true; Debug.LogException(error); }
        if (load == null) { failed = true; status.text = "Laden fehlgeschlagen. Bitte neu starten."; yield break; }
        // Without activation, native progress stops at 0.9.
        while (load.progress < .9f || !versionCheckDone)
        {
            if (load.progress >= .9f && !updateCheckWaiting) status.text = "Version wird geprüft ...";
            else if (!updateCheckWaiting) SetProgress(StartupLoadingRules.Progress(load.progress, false));
            yield return null;
        }
        load.allowSceneActivation = true;
        while (!load.isDone)
        {
            SetProgress(StartupLoadingRules.Progress(load.progress, false));
            yield return null;
        }
        // Start callbacks (including the paused entry menu) run before removal.
        yield return null;
        SetProgress(StartupLoadingRules.Progress(load.progress, true));
        yield return null;
        yield return WarmUpHome();
        Destroy(gameObject);
    }

    // Google Play versionCode can advance while the displayed release stays "1".
    // Read once per run; MobileFramePacing also keys device data to the installed build.
    private static int cachedVersionCode = -1;
    public static int InstalledVersionCode
    {
        get
        {
            if (cachedVersionCode < 0) cachedVersionCode = ReadInstalledVersionCode();
            return cachedVersionCode;
        }
    }

    private static int ReadInstalledVersionCode()
    {
#if UNITY_ANDROID && !UNITY_EDITOR
            try
            {
                using (var player = new AndroidJavaClass("com.unity3d.player.UnityPlayer"))
                using (var activity = player.GetStatic<AndroidJavaObject>("currentActivity"))
                using (var manager = activity.Call<AndroidJavaObject>("getPackageManager"))
                using (var info = manager.Call<AndroidJavaObject>("getPackageInfo", Application.identifier, 0))
                using (var version = new AndroidJavaClass("android.os.Build$VERSION"))
                {
                    // versionCode is deprecated from API 28; getLongVersionCode is its replacement.
                    // Play codes fit in an int (CI uses the run number), so the low part is exact.
                    if (version.GetStatic<int>("SDK_INT") >= 28) return (int)info.Call<long>("getLongVersionCode");
                    return info.Get<int>("versionCode");
                }
            }
            catch (Exception error)
            {
                Debug.LogWarning("Installed Android versionCode could not be read: " + error.GetType().Name);
                return 0;
            }
#else
            return AppUpdatePolicy.VersionCode;
#endif
    }

    // Only a real update policy interrupts start-up. Offline devices, server errors and
    // invalid replies continue silently; a forced update blocks, an optional one can be skipped.
    private bool versionCheckDone;
    private IEnumerator RunVersionCheck()
    {
        try { yield return CheckAppVersion(); }
        finally { versionCheckDone = true; }
    }

    private IEnumerator CheckAppVersion()
    {
        while (true)
        {
            AppUpdatePolicy.Response response = null;
            using (var request = UnityWebRequest.Get(AppUpdatePolicy.CheckUrl))
            {
                request.timeout = 5;
                yield return request.SendWebRequest();
                if (request.result == UnityWebRequest.Result.Success)
                {
                    try { response = JsonUtility.FromJson<AppUpdatePolicy.Response>(request.downloadHandler.text); }
                    catch (ArgumentException) { response = null; }
                }
            }
            int installedVersion = InstalledVersionCode;
            bool required = AppUpdatePolicy.RequiresUpdate(response, installedVersion);
            bool optional = AppUpdatePolicy.HasOptionalUpdate(response, installedVersion);
            if (!required && !optional) yield break;

            updateRequired = required;
            updateStoreUrl = AppUpdatePolicy.IsSafeStoreUrl(response.storeUrl) ? response.storeUrl : null;
            updateMessage = response.updateMessage;
            status.text = required ? "Update erforderlich" : "Update verfügbar";
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
            ShowUpdateDialog();
            updateCheckWaiting = true;
            retryUpdateCheck = continueWithoutUpdate = false;
            while (!retryUpdateCheck && !continueWithoutUpdate) yield return null;
            updateCheckWaiting = false;
            updateDialog.gameObject.SetActive(false);
            if (continueWithoutUpdate) yield break;
        }
    }

    // Under the cover, render every room once in four directions. The GPU compiles shader
    // pipelines and uploads textures here instead of stuttering during the first minutes of
    // play. Frame-count bound (no timed hold); the gameplay camera is untouched.
    private IEnumerator WarmUpHome()
    {
        Camera main = Camera.main;
        if (main == null) yield break;
        if (!failed) status.text = "Wird vorbereitet ...";
        var points = new System.Collections.Generic.List<Vector3> { main.transform.position };
        var kitchen = SceneBindings.Find(SceneBindings.KitchenFloor);
        if (kitchen != null && kitchen.TryGetComponent(out Collider kitchenFloor)) points.Add(EyeAbove(kitchenFloor.bounds));
        var home = SceneBindings.Find(SceneBindings.HomeExpansion);
        if (home != null)
            foreach (var floor in home.GetComponentsInChildren<Collider>())
                if (floor.name.EndsWith(SceneBindings.FloorSuffix, StringComparison.Ordinal)) points.Add(EyeAbove(floor.bounds));
        var warm = new GameObject("Shader warm-up camera").AddComponent<Camera>();
        warm.CopyFrom(main);
        warm.fieldOfView = 90;
        warm.depth = main.depth;
        var source = main.GetUniversalAdditionalCameraData();
        var target = warm.GetUniversalAdditionalCameraData();
        target.renderPostProcessing = source.renderPostProcessing;
        target.antialiasing = source.antialiasing;
        target.antialiasingQuality = source.antialiasingQuality;
        target.renderShadows = source.renderShadows;
        target.requiresColorOption = source.requiresColorOption;
        target.requiresDepthOption = source.requiresDepthOption;
        target.volumeLayerMask = source.volumeLayerMask;
        bool mainEnabled = main.enabled;
        main.enabled = false;
        try
        {
            for (int p = 0; p < points.Count; p++)
                for (int yaw = 0; yaw < 360; yaw += 90)
                {
                    warm.transform.SetPositionAndRotation(points[p], Quaternion.Euler(20, yaw, 0));
                    yield return null;
                }
        }
        finally
        {
            if (main != null) main.enabled = mainEnabled;
            Destroy(warm.gameObject);
        }
    }
    private static Vector3 EyeAbove(Bounds floor) => new Vector3(floor.center.x, floor.max.y + 1.6f, floor.center.z);

    private void Update()
    {
        RefreshLayout();
        if (updateCheckWaiting) PollUpdateDialog();
    }

    // Update prompt on the loading canvas (uGUI). Forced: open the store or re-check.
    // Optional: open the store or continue. Enter triggers the first available action.
    private RectTransform updateDialog;
    private Text updateText;
    private UiButton openStoreButton, secondaryButton;
    private static readonly Color DialogPanel = new Color(.06f, .14f, .20f, .97f);
    private static readonly Color ButtonNormal = new Color(.15f, .35f, .39f), ButtonHover = new Color(.21f, .45f, .49f);

    private void ShowUpdateDialog()
    {
        if (updateDialog == null)
        {
            updateDialog = UiKit.Panel("Update dialog", safeRoot, DialogPanel).rectTransform;
            UiKit.Place(updateDialog, new Vector2(.5f, .5f), new Vector2(.5f, .5f), Vector2.zero, new Vector2(640, 440));
            updateText = UiKit.Label("Message", updateDialog, "", 23, Color.white, TextAnchor.UpperCenter);
            UiKit.Place(updateText.rectTransform, new Vector2(.5f, 1), new Vector2(.5f, 1), new Vector2(0, -24), new Vector2(592, 250));
            openStoreButton = UiKit.Button("Open update", updateDialog, "Update öffnen", 24, ButtonNormal, ButtonHover, Color.white);
            UiKit.Place(openStoreButton.Rect, new Vector2(.5f, 1), new Vector2(.5f, 1), new Vector2(0, -290), new Vector2(592, 58));
            secondaryButton = UiKit.Button("Retry or later", updateDialog, "", 24, ButtonNormal, ButtonHover, Color.white);
            UiKit.Place(secondaryButton.Rect, new Vector2(.5f, 1), new Vector2(.5f, 1), new Vector2(0, -360), new Vector2(592, 58));
        }
        string message = updateRequired
            ? "Update erforderlich. Bitte installiere die aktuelle Version, um weiterzuspielen."
            : "Eine neue Version ist verfügbar. Du kannst jetzt aktualisieren oder später weiterspielen.";
        if (!string.IsNullOrWhiteSpace(updateMessage)) message += "\n" + updateMessage;
        updateText.text = message;
        openStoreButton.Visible = !string.IsNullOrEmpty(updateStoreUrl);
        secondaryButton.Caption.text = updateRequired ? "Erneut prüfen" : "Später";
        secondaryButton.Reset();
        updateDialog.SetAsLastSibling();
        updateDialog.gameObject.SetActive(true);
    }

    private void PollUpdateDialog()
    {
        bool enter = GameInput.GetKeyDown(UnityEngine.InputSystem.Key.Enter) || GameInput.GetKeyDown(UnityEngine.InputSystem.Key.NumpadEnter);
        bool hasStore = !string.IsNullOrEmpty(updateStoreUrl);
        if (openStoreButton.Poll() || (enter && hasStore)) Application.OpenURL(updateStoreUrl);
        if (secondaryButton.Poll() || (enter && !hasStore))
        {
            if (updateRequired) retryUpdateCheck = true; else continueWithoutUpdate = true;
        }
    }
    private void SetProgress(float value)
    {
        progress = Mathf.Max(progress, Mathf.Clamp01(value));
        fill.rectTransform.anchorMax = new Vector2(progress, 1);
        if (!failed) status.text = "Wird geladen ... " + Mathf.RoundToInt(progress * 100) + "%";
    }
    private void RefreshLayout()
    {
        Vector2 size = new Vector2(Mathf.Max(1, Screen.width), Mathf.Max(1, Screen.height));
        Rect safe = Screen.safeArea;
        if (safe.width <= 0 || safe.height <= 0) safe = new Rect(Vector2.zero, size);
        if (size == lastSize && safe == lastSafeArea) return;
        lastSize = size; lastSafeArea = safe;
        safeRoot.anchorMin = new Vector2(safe.xMin / size.x, safe.yMin / size.y);
        safeRoot.anchorMax = new Vector2(safe.xMax / size.x, safe.yMax / size.y);
        safeRoot.offsetMin = safeRoot.offsetMax = Vector2.zero;
        bool portrait = safe.width < safe.height;
        Place(titleRect, portrait ? new Vector2(.5f, .83f) : new Vector2(.05f, .56f), portrait ? new Vector2(.5f, .5f) : new Vector2(0, .5f), new Vector2(500, 94));
        Place(statusRect, portrait ? new Vector2(.5f, .24f) : new Vector2(.05f, .43f), portrait ? new Vector2(.5f, .5f) : new Vector2(0, .5f), new Vector2(500, 58));
        Place(trackRect, portrait ? new Vector2(.5f, .17f) : new Vector2(.05f, .34f), portrait ? new Vector2(.5f, .5f) : new Vector2(0, .5f), new Vector2(430, 7));
        titleRect.GetComponent<Text>().alignment = status.alignment = portrait ? TextAnchor.MiddleCenter : TextAnchor.MiddleLeft;
    }
    private Text Label(string text, int size, Color color)
    {
        var label = Rect(text, safeRoot).gameObject.AddComponent<Text>();
        label.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        label.fontSize = size; label.color = color; label.text = text;
        label.raycastTarget = false; label.resizeTextForBestFit = true;
        label.resizeTextMinSize = size == 56 ? 30 : 16;
        label.resizeTextMaxSize = size;
        return label;
    }
    private static RectTransform Rect(string name, Transform parent)
    {
        var rect = new GameObject(name, typeof(RectTransform)).GetComponent<RectTransform>();
        rect.SetParent(parent, false); return rect;
    }
    private static void Stretch(RectTransform rect)
    { rect.anchorMin = Vector2.zero; rect.anchorMax = Vector2.one; rect.offsetMin = rect.offsetMax = Vector2.zero; }
    private static void Place(RectTransform rect, Vector2 anchor, Vector2 pivot, Vector2 size)
    { rect.anchorMin = rect.anchorMax = anchor; rect.pivot = pivot; rect.anchoredPosition = Vector2.zero; rect.sizeDelta = size; }
    private void OnDestroy()
    {
        if (instance != this) return;
        instance = null;
        if (loadedArtwork != null) Resources.UnloadAsset(loadedArtwork);
    }
}
