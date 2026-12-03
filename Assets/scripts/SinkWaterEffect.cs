using UnityEngine;

// A bounded visual only; faucet/device state continues to own lesson completion.
public sealed class SinkWaterEffect : MonoBehaviour
{
    [SerializeField] private Transform surface;
    [SerializeField] private float emptyHeight,fullHeight;
    [SerializeField] private float fillSeconds=6f,drainSeconds=3f;
    [SerializeField] private AudioSource runningSound;
    [SerializeField] private bool taperedBowl;
    [SerializeField] private Vector3 drainPosition;
    private float level;
    private bool running,soundPaused;
    private Vector3 fullScale;
    private Renderer waterRenderer;
    private MaterialPropertyBlock properties;
    private static readonly int Fill=Shader.PropertyToID("_Fill"),Flow=Shader.PropertyToID("_Running"),Aspect=Shader.PropertyToID("_Aspect"),Drain=Shader.PropertyToID("_DrainUV");

    private void Awake()
    {
        if(surface!=null)
        {
            fullScale=surface.localScale;waterRenderer=surface.GetComponent<Renderer>();
            properties=new MaterialPropertyBlock();surface.gameObject.SetActive(false);
        }
        if(runningSound!=null)runningSound.Stop();
        enabled=false;
    }
    public void SetRunning(bool value)
    {
        if(running==value)return;
        running=value;soundPaused=false;
        if(runningSound!=null){if(value)runningSound.Play();else runningSound.Stop();}
        enabled=running||level>0;
        UpdateSurface();
    }
    private void Update()=>Advance(Time.deltaTime);
    private void Advance(float elapsed)
    {
        if(running&&runningSound!=null)
        {
            if(Time.timeScale==0&&!soundPaused){runningSound.Pause();soundPaused=true;}
            else if(Time.timeScale>0&&soundPaused){runningSound.UnPause();soundPaused=false;}
        }
        float previous=level;
        level=Mathf.MoveTowards(level,running?1:0,Mathf.Max(0,elapsed)/Mathf.Max(.1f,running?fillSeconds:drainSeconds));
        if(level!=previous)UpdateSurface();
        if(!running&&level<=0)enabled=false;
    }
    private void UpdateSurface()
    {
        if(surface==null||properties==null)return;
        surface.gameObject.SetActive(level>.001f);
        float height=Mathf.SmoothStep(0,1,level);
        // Match the inside profile of the washbasin rather than float a fixed disk
        // through its sloping sides. The final thin film recedes into the drain.
        float radius=taperedBowl?(height<.15f?Mathf.Lerp(.57f,.73f,height/.15f):Mathf.Lerp(.73f,.889f,(height-.15f)/.85f)):1;
        float film=Mathf.SmoothStep(0,1,Mathf.Clamp01(level/.05f));
        Vector3 scale=fullScale* (radius*Mathf.Sqrt(film));scale.y=1;
        surface.localScale=scale;
        surface.localPosition=new Vector3(drainPosition.x*(1-film),Mathf.Lerp(emptyHeight,fullHeight,height),drainPosition.z*(1-film));
        properties.SetFloat(Fill,level);properties.SetFloat(Flow,running?1:0);
        properties.SetFloat(Aspect,fullScale.x/Mathf.Max(.001f,fullScale.z));
        properties.SetVector(Drain,new Vector4(.5f+(drainPosition.x-surface.localPosition.x)/Mathf.Max(.001f,scale.x),.5f+(drainPosition.z-surface.localPosition.z)/Mathf.Max(.001f,scale.z),0,0));
        waterRenderer.SetPropertyBlock(properties);
    }
    private void OnDisable(){if(runningSound!=null)runningSound.Stop();}
}
