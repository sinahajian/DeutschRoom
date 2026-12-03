using UnityEngine;

// One non-looping sample per footfall, driven once by the avatar's gait phase.
// This component never advances lessons or owns movement.
[DisallowMultipleComponent]
public sealed class PlayerFootsteps : MonoBehaviour
{
    [SerializeField] private AudioSource speaker;
    private int gait, halfCycle;
    private bool tracking,active;
    public uint PlayedSteps { get; private set; }

    public void Sample(float normalizedTime,int currentGait,bool moving)
    {
        if(!moving || Time.timeScale<=0 || AudioListener.pause || speaker==null) { Silence();return; }
        int half=Mathf.FloorToInt(normalizedTime*2);
        if(!tracking || gait!=currentGait) { gait=currentGait;halfCycle=half;tracking=true;return; }
        int crossed=half-halfCycle;
        halfCycle=half;
        // Repeated samples cannot duplicate a footfall. A seek/hitch never queues
        // catch-up sounds or creates a burst of overlapping footsteps.
        if(crossed!=1)return;
        speaker.Play();
        active=true;
        PlayedSteps=unchecked(PlayedSteps+1);
    }
    public void Silence()
    {
        tracking=false;
        if(speaker!=null && active)speaker.Stop();
        active=false;
    }
    private void OnDisable()=>Silence();
}
