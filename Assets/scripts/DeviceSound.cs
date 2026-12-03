using UnityEngine;

// Authored shared effects; silent state presets never create switch clicks.
public sealed class DeviceSound : MonoBehaviour
{
    [SerializeField] private AudioSource speaker;
    [SerializeField] private bool looping;
    private bool running,paused;
    public uint PlayedActions { get; private set; }
    public void SetState(bool value,bool feedback)
    {
        if(speaker==null)return;
        if(looping)
        {
            if(running==value)return;
            running=value;paused=false;
            if(value)speaker.Play();else speaker.Stop();
        }
        else if(feedback)
        {
            speaker.Play();PlayedActions=unchecked(PlayedActions+1);
        }
    }
    private void Update()
    {
        if(speaker==null)return;
        if(Time.timeScale==0&&!paused){speaker.Pause();paused=true;}
        else if(Time.timeScale>0&&paused){speaker.UnPause();paused=false;}
    }
    private void OnDisable(){running=false;paused=false;if(speaker!=null)speaker.Stop();}
}
