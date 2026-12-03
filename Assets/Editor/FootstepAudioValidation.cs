using System;
using UnityEngine;
public static class FootstepAudioValidation
{
    static void Check(bool value,string message){if(!value)throw new InvalidOperationException(message);}
    public static void Run(PlayerInteraction player)
    {
        var steps=player.GetComponent<PlayerFootsteps>();Check(steps!=null,"Missing player footstep sampler.");
        var source=player.transform.Find("Footstep audio").GetComponent<AudioSource>();
        Check(source.clip!=null&&source.clip.length<.4f&&!source.loop&&!source.playOnAwake,"Footsteps must use one short non-looping sample.");
        float scale=Time.timeScale;bool listenerPaused=AudioListener.pause;uint start=steps.PlayedSteps;int stage=player.Learning.Stage;
        try {
            Time.timeScale=1;AudioListener.pause=false;steps.Silence();
            steps.Sample(.1f,1,true);steps.Sample(.51f,1,true);steps.Sample(.52f,1,true);steps.Sample(1.01f,1,true);
            Check(steps.PlayedSteps==start+2,"Repeated animation frames duplicated a footstep.");
            steps.Sample(1.02f,1,false);steps.Sample(1.1f,1,true);steps.Sample(1.51f,1,true);
            Check(steps.PlayedSteps==start+3,"Stopping/resuming produced an extra step.");
            steps.Sample(1.6f,2,true);steps.Sample(2.01f,2,true);
            Check(steps.PlayedSteps==start+4,"Gait transition duplicated a step.");
            steps.Sample(10.1f,2,true);Check(steps.PlayedSteps==start+4,"Seek/teleport queued catch-up footsteps.");
            Time.timeScale=0;steps.Sample(10.51f,2,true);Check(steps.PlayedSteps==start+4,"Paused footstep played.");
            Time.timeScale=1;steps.Sample(11.1f,2,true);steps.Sample(11.51f,2,true);
            Check(steps.PlayedSteps==start+5,"Resume duplicated a footstep.");
            AudioListener.pause=true;steps.Sample(12.01f,2,true);
            Check(steps.PlayedSteps==start+5,"Globally paused audio queued a footstep.");
            AudioListener.pause=false;steps.Sample(12.1f,2,true);steps.Sample(12.51f,2,true);
            Check(steps.PlayedSteps==start+6,"Listener resume replayed a stale footstep.");
            Check(player.Learning.Stage==stage,"Audio advanced a lesson.");
            var washer=GameObject.Find("Bath_Washer/WasherDoorHinge").GetComponent<AudioSource>();
            var microwave=GameObject.Find("Mikrowelle_Microwave").GetComponentInChildren<Openable>().GetComponent<AudioSource>();
            Check(washer!=null&&washer.clip==microwave.clip,"Washer and microwave must share one door effect.");
        }finally{steps.Silence();Time.timeScale=scale;AudioListener.pause=listenerPaused;}
        Debug.Log("FOOTSTEP_AUDIO_VALIDATION_PASS: one sound per half-cycle; duplicate frames, idle, gait changes, seek and pause/resume; shared washer/microwave clip; no lesson advancement.");
    }
}
