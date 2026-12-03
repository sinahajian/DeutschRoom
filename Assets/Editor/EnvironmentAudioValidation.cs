using System;
using System.Reflection;
using UnityEngine;
public static class EnvironmentAudioValidation
{
    static void Check(bool value,string message){if(!value)throw new InvalidOperationException(message);}
    public static void Run(PlayerInteraction player)
    {
        var registry=LessonDeviceRegistry.Create();int stage=player.Learning.Stage;
        foreach(string key in new[]{"living","lamp","desk"})
        {
            var owner=registry.Get(key);var effect=owner.GetComponentInParent<DeviceSound>();
            Check(effect!=null,"Missing switch effect: "+key);
            bool original=registry.State(key);uint clicks=effect.PlayedActions;
            registry.SetState(key,!original);Check(effect.PlayedActions==clicks,"Preset played a switch click.");
            owner.Interact(null);Check(effect.PlayedActions==clicks+1,"Switch did not produce exactly one click.");
            registry.SetState(key,original);
        }
        var hood=registry.Get("hood").GetComponentInParent<DeviceSound>();
        Check(hood!=null,"Missing hood sound.");bool prior=registry.State("hood");
        var source=hood.transform.Find("Device sound").GetComponent<AudioSource>();
        Check(source.loop&&!source.playOnAwake&&source.clip.length<6,"Hood must use a bounded shared loop.");
        var running=typeof(DeviceSound).GetField("running",BindingFlags.Instance|BindingFlags.NonPublic);
        registry.SetState("hood",true);Check((bool)running.GetValue(hood),"Hood on did not start its loop.");
        registry.SetState("hood",false);Check(!(bool)running.GetValue(hood),"Hood off did not stop its loop.");registry.SetState("hood",prior);
        var closing=typeof(Openable).GetField("closingClip",BindingFlags.Instance|BindingFlags.NonPublic);
        foreach(string key in new[]{"fridge","drawer","washer","detergent"})
            Check(closing.GetValue(registry.Get(key)) is AudioClip,"Missing closing effect: "+key);
        Check(player.Learning.Stage==stage,"Environmental audio advanced a lesson.");
        Debug.Log("ENVIRONMENT_AUDIO_VALIDATION_PASS: one click per manual switch action; silent presets; bounded hood on/off loop; closing bindings; unchanged lesson progress.");
    }
}
