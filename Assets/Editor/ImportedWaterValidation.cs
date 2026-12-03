using System;
using System.Linq;
using System.Reflection;
using UnityEngine;

public static class ImportedWaterValidation
{
    static void Check(bool value,string message){if(!value)throw new InvalidOperationException(message);}
    public static void Run(PlayerInteraction player)
    {
        int stage=player.Learning.Stage;
        var flush=GameObject.Find("BathroomFurnishings/Bath_Cistern/FlushButton").GetComponent<LessonDevice>();
        var lid=GameObject.Find("BathroomFurnishings/Bath_Toilet/ToiletLid").GetComponent<LessonDevice>();
        Check(flush!=null&&lid!=null,"Toilet controls were not installed before ordinary exploration.");
        // Reusing a scenario registry must not reset an already operated lid.
        lid.Interact(player);bool state=lid.IsOn;uint sequence=lid.InteractionSequence;
        LessonDeviceRegistry.Create();Check(lid.IsOn==state&&lid.InteractionSequence==sequence,"Registry reuse reset a live device.");
        lid.SetLessonState(true);
        var waters=UnityEngine.Object.FindObjectsByType<SinkWaterEffect>();
        Check(waters.Length==2,"Expected one water simulation per existing sink.");
        var advance=typeof(SinkWaterEffect).GetMethod("Advance",BindingFlags.Instance|BindingFlags.NonPublic);
        var level=typeof(SinkWaterEffect).GetField("level",BindingFlags.Instance|BindingFlags.NonPublic);
        var surface=typeof(SinkWaterEffect).GetField("surface",BindingFlags.Instance|BindingFlags.NonPublic);
        AudioClip sharedSound=null;
        foreach(var water in waters) {
            var visual=water.transform.Find("SinkWaterVisuals");
            var sound=visual.GetComponent<AudioSource>();
            Check(sound!=null&&sound.clip!=null&&sound.loop&&!sound.playOnAwake&&sound.spatialBlend==1,"Bounded positional tap audio missing.");
            Check(sound.clip.length<11&&sound.clip.channels==1&&sound.clip.frequency==24000,"Tap audio is not the compact mono loop.");
            if(sharedSound==null)sharedSound=sound.clip;else Check(sharedSound==sound.clip,"Sinks must share one recording.");
            Check(visual!=null&&visual.GetComponentsInChildren<Collider>(true).Length==0,"Water visuals must not block taps or object identification.");
            int particles=visual.GetComponentsInChildren<ParticleSystem>(true).Length;
            Check(particles==0,"Drain must not emit upward splash particles.");
            var mesh=((Transform)surface.GetValue(water)).GetComponent<MeshFilter>().sharedMesh;
            Check(mesh.vertexCount<100,"Basin surface is unnecessarily dense.");
            Check(((Transform)surface.GetValue(water)).GetComponent<Renderer>().sharedMaterial.shader.name=="DeutschRoom/Basin Water","Clear water shader missing.");
            water.SetRunning(true);advance.Invoke(water,new object[]{0f});
            float before=(float)level.GetValue(water);advance.Invoke(water,new object[]{0f});
            Check((float)level.GetValue(water)==before,"Paused water simulation advanced.");
            advance.Invoke(water,new object[]{6f});
            Check(Mathf.Approximately((float)level.GetValue(water),1f)&&((Transform)surface.GetValue(water)).gameObject.activeSelf,"Running tap did not fill its basin.");
            var waterSurface=(Transform)surface.GetValue(water);Vector3 filledScale=waterSurface.localScale;
            water.SetRunning(false);advance.Invoke(water,new object[]{0f});
            Check(waterSurface.localScale==filledScale,"Closing the tap jumped the surface shape.");
            advance.Invoke(water,new object[]{1.5f});
            Check(Mathf.Approximately((float)level.GetValue(water),.5f),"Closing the tap did not drain gradually.");
            Check(waterSurface.localScale.x<=filledScale.x&&waterSurface.localScale.z<=filledScale.z,"Drain expanded outside the bowl.");
            advance.Invoke(water,new object[]{1.4f});Check(waterSurface.localScale.x<filledScale.x,"Final water film did not recede toward drain.");
            advance.Invoke(water,new object[]{.1f});
            Check(!water.enabled&&!((Transform)surface.GetValue(water)).gameObject.activeSelf,"Empty basin kept its per-frame simulation or water surface active.");
            Check(visual.GetComponentsInChildren<ParticleSystem>(true).Length==particles,"Water simulation spawned extra emitters.");
        }
        Check(player.Learning.Stage==stage,"Water visuals advanced the lesson.");
        Debug.Log("IMPORTED_WATER_VALIDATION_PASS: both existing sinks; bounded reused effects; fill/drain; pause; idle cleanup; no colliders or lesson advancement.");
    }
}
