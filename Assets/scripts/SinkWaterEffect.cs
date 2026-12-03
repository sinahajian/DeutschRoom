using UnityEngine;

// A visual simulation only: faucet state continues to own lesson completion.
// Effects are created in the authored scene, reused, and idle when fully drained.
public sealed class SinkWaterEffect : MonoBehaviour
{
    [SerializeField] private Transform surface;
    [SerializeField] private Transform effectsRoot;
    [SerializeField] private ParticleSystem[] agitation;
    [SerializeField] private ParticleSystem[] draining;
    [SerializeField] private float emptyHeight, fullHeight;
    [SerializeField] private float fillSeconds = 6f, drainSeconds = 3f;
    [SerializeField] private AudioSource runningSound;
    private float level;
    private bool running;
    private bool soundPaused;

    private void Awake()
    {
        level = 0;
        if (surface != null) surface.gameObject.SetActive(false);
        Stop(agitation); Stop(draining);
        if (runningSound != null) runningSound.Stop();
        enabled = false;
    }

    public void SetRunning(bool value)
    {
        if (running == value) return;
        running = value;
        if (runningSound != null)
        {
            soundPaused = false;
            if (value) runningSound.Play();
            else runningSound.Stop();
        }
        enabled = running || level > 0;
        if (value) { Stop(draining); Play(agitation); }
        else { Stop(agitation); if (level > 0) Play(draining); }
    }

    private void Update() => Advance(Time.deltaTime);

    private void Advance(float elapsed)
    {
        if (running && runningSound != null)
        {
            if (Time.timeScale == 0 && !soundPaused) { runningSound.Pause(); soundPaused = true; }
            else if (Time.timeScale > 0 && soundPaused) { runningSound.UnPause(); soundPaused = false; }
        }
        float previousLevel = level;
        level = Mathf.MoveTowards(level, running ? 1f : 0f,
            Mathf.Max(0, elapsed) / Mathf.Max(.1f, running ? fillSeconds : drainSeconds));
        if (surface != null && level != previousLevel)
        {
            surface.gameObject.SetActive(level > .001f);
            Vector3 at = surface.localPosition;
            at.y = Mathf.Lerp(emptyHeight, fullHeight, level);
            surface.localPosition = at;
            if (effectsRoot != null) { var effectsAt = effectsRoot.localPosition; effectsAt.y = at.y + .006f; effectsRoot.localPosition = effectsAt; }
        }
        if (!running && level <= 0) { Stop(draining); enabled = false; }
    }

    private static void Play(ParticleSystem[] effects)
    { if (effects != null) foreach (var effect in effects) if (effect != null) effect.Play(false); }
    private static void Stop(ParticleSystem[] effects)
    { if (effects != null) foreach (var effect in effects) if (effect != null) effect.Stop(false, ParticleSystemStopBehavior.StopEmitting); }
    private void OnDisable()
    {
        Stop(agitation); Stop(draining);
        if (runningSound != null) runningSound.Stop();
    }
}
