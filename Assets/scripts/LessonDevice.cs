using UnityEngine;

// An action owner on an existing model part; identification metadata and fixture counts stay intact.
public sealed class LessonDevice : KitchenInteractable
{
    public enum DeviceMode { Toggle, Flush, Lid }
    private DeviceMode mode;
    private bool configured;
    private Light lamp;
    private SinkWaterEffect basin;
    private ShowerWaterEffect shower;
    private DeviceSound sound;
    private EZPZGames.FunctionalBathroom.ToiletController flushAnimation;
    private GameObject effect;
    private Material effectMaterial;
    private Vector3 openPosition;
    private Quaternion openRotation;
    private float remaining, lidProgress;
    public bool IsOn { get; private set; }
    public bool IsBusy => (mode == DeviceMode.Flush && flushAnimation != null && IsOn) || remaining > 0 || (mode == DeviceMode.Lid && !Mathf.Approximately(lidProgress, IsOn ? 1 : 0));
    public uint InteractionSequence { get; private set; }
    public uint CompletedCycles { get; private set; }

    public void Configure(DeviceMode type, string name, Light light = null)
    {
        if (configured) return;
        configured = true;
        mode = type; lamp = light; SetDisplayName(name);
        basin = GetComponentInParent<SinkWaterEffect>();
        sound = GetComponentInParent<DeviceSound>();
        openPosition = transform.localPosition; openRotation = transform.localRotation;
        SetLessonState(type == DeviceMode.Lid || (light != null && light.enabled));
    }
    public void ConfigureShower(ShowerWaterEffect value)
    {
        ClearFlow();
        shower = value;
        if (shower != null) shower.SetRunning(IsOn);
    }
    public void ConfigureFlush(EZPZGames.FunctionalBathroom.ToiletController animation)
    {
        flushAnimation = animation;
    }
    public void AddFlow(Vector3 from, Vector3 to, bool hood = false)
    {
        ClearFlow();
        effect = new GameObject("LessonDeviceEffect") { hideFlags = HideFlags.DontSave };
        effect.transform.SetParent(transform, true);
        effectMaterial = LessonMarkerMaterial.Instance();
        effectMaterial.color = hood ? new Color(.7f,.9f,.82f) : new Color(.25f,.72f,1);
        var line = effect.AddComponent<LineRenderer>(); line.sharedMaterial = effectMaterial;
        line.useWorldSpace = true; line.positionCount = 2; line.SetPositions(new[] { from, to });
        line.startWidth = hood ? .06f : .018f; line.endWidth = hood ? .12f : .025f;
        line.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
        effect.SetActive(IsOn);
    }
    public override string GetAction(PlayerInteraction player) => mode == DeviceMode.Flush ? (IsBusy ? "Spülung läuft" : "Spülen") :
        mode == DeviceMode.Lid ? (IsOn ? "Schließen" : "Öffnen") : (IsOn ? "Ausschalten" : "Einschalten");
    public override void Interact(PlayerInteraction player)
    {
        if (IsBusy) return;
        InteractionSequence = unchecked(InteractionSequence + 1);
        if (mode == DeviceMode.Flush)
        {
            IsOn = true;
            if (flushAnimation != null) flushAnimation.Flush();
            else { remaining = 1.6f; if (effect != null) effect.SetActive(true); }
        }
        else { IsOn = !IsOn; if(sound!=null)sound.SetState(IsOn,true); if (basin != null) basin.SetRunning(IsOn); if (shower != null) shower.SetRunning(IsOn); if (lamp != null) lamp.enabled = IsOn; if (effect != null) effect.SetActive(IsOn); }
    }
    public void SetLessonState(bool value)
    {
        if (flushAnimation != null) flushAnimation.CancelFlush();
        remaining = 0; IsOn = mode != DeviceMode.Flush && value;
        if (sound != null) sound.SetState(IsOn,false);
        if (basin != null) basin.SetRunning(IsOn); if (shower != null) shower.SetRunning(IsOn);
        if (lamp != null) lamp.enabled = IsOn;
        if (effect != null) effect.SetActive(IsOn);
        if (mode == DeviceMode.Lid) { lidProgress = IsOn ? 1 : 0; ApplyLid(); }
    }
    private void Update()
    {
        if (mode == DeviceMode.Lid && IsBusy)
        { lidProgress = Mathf.MoveTowards(lidProgress, IsOn ? 1 : 0, Time.deltaTime / .3f); ApplyLid(); Physics.SyncTransforms(); }
        if (mode == DeviceMode.Flush && flushAnimation != null)
        {
            if (IsOn && !flushAnimation.IsFlushing)
            { IsOn = false; CompletedCycles = unchecked(CompletedCycles + 1); }
            return;
        }
        if (remaining <= 0) return;
        remaining -= Time.deltaTime;
        if (remaining <= 0)
        { IsOn = false; CompletedCycles = unchecked(CompletedCycles + 1); if (effect != null) effect.SetActive(false); }
    }
    private void ApplyLid()
    {
        transform.localPosition = openPosition;
        transform.localRotation = Quaternion.Slerp(openRotation * Quaternion.Euler(90,0,0), openRotation, lidProgress);
    }
    private void ClearFlow()
    {
        if (effect != null) { effect.SetActive(false); Destroy(effect); effect = null; }
        if (effectMaterial != null) { Destroy(effectMaterial); effectMaterial = null; }
    }
    private void OnDestroy()
    {
        if (!SceneTeardown.InProgress(this)) { ClearFlow(); return; }
        if (effectMaterial != null) Destroy(effectMaterial);
    }
}
