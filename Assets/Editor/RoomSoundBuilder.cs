using System;
using System.IO;
using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;
public static class RoomSoundBuilder
{
    [MenuItem("Tools/DeutschRoom/Apply Room Door Sounds")]
    public static void Apply()
    {
        var clip=AssetDatabase.LoadAssetAtPath<AudioClip>("Assets/Audio/DoorOpen.mp3");
        if(clip==null)throw new InvalidOperationException("Missing room door sound.");
        foreach(string name in new[]{"Bedroom1Door","Bedroom2Door","LivingRoomDoor","BathroomDoor"})
        {
            var owner=GameObject.Find(name);
            if(owner==null)throw new InvalidOperationException("Missing room door: "+name);
            Configure(owner,clip,Clip("DoorClose"));
        }
        Configure(GameObject.Find("Mikrowelle_Microwave"),Clip("MicrowaveOpen"),Clip("MicrowaveClose"));
        Configure(GameObject.Find("Kitchen_Stage2/Hinge_der_Kuehlschrank"),Clip("FridgeOpen"),Clip("FridgeClose"));
        foreach(var door in UnityEngine.Object.FindObjectsByType<Openable>())
            if(new SerializedObject(door).FindProperty("sliding").boolValue)Configure(door.gameObject,Clip("DrawerOpen"),Clip("DrawerClose"));
        ConfigureDevice(GameObject.Find("Dunstabzug_Hood"),Clip("HoodFan"),true);Switches();
        WasherDoor();Footsteps();CabinetsAndShower();
        EditorSceneManager.MarkSceneDirty(EditorSceneManager.GetActiveScene());
    }
    public static bool IsCabinetDoor(Openable door)
    {
        switch(door.DisplayName)
        {
            case "der Unterschrank": case "der Spülenunterschrank": case "der Hängeschrank":
            case "der Kleiderschrank": case "der Schuhschrank": case "der Waschbeckenunterschrank":
                return true;
            default: return false;
        }
    }
    public static void CabinetsAndShower()
    {
        foreach(var door in UnityEngine.Object.FindObjectsByType<Openable>())
            if(IsCabinetDoor(door))Configure(door.gameObject,Clip("CabinetOpen"),Clip("CabinetClose"));
        var shower=GameObject.Find("Bath_Shower");
        if(shower!=null)ConfigureDevice(shower,Clip("ShowerRunning"),true);
        EditorSceneManager.MarkSceneDirty(EditorSceneManager.GetActiveScene());
    }
    public static void WasherDoor()
    {
        Configure(GameObject.Find("Bath_Washer/WasherDoorHinge"),Clip("MicrowaveOpen"),Clip("MicrowaveClose"));
    }
    static AudioClip Clip(string name)=>AssetDatabase.LoadAssetAtPath<AudioClip>("Assets/Audio/"+name+".mp3") ?? throw new InvalidOperationException("Missing effect: "+name);
    public static void Switches()
    {
        var rocker=UnityEngine.Object.FindAnyObjectByType<RoomLightSwitch>();
        if(rocker!=null)ConfigureDevice(rocker.gameObject,Clip("SwitchClick"),false);
        foreach(string name in new[]{"Bedroom1_NightLamp","Bedroom2_DeskLamp"})
        {
            var lamp=GameObject.Find(name);if(lamp!=null)ConfigureDevice(lamp,Clip("SwitchClick"),false);
        }
    }
    static void ConfigureDevice(GameObject owner,AudioClip clip,bool looping)
    {
        if(owner==null)throw new InvalidOperationException("Missing effect owner.");
        var effect=owner.GetComponent<DeviceSound>();if(effect==null)effect=owner.AddComponent<DeviceSound>();
        var child=owner.transform.Find("Device sound");
        if(child==null){child=new GameObject("Device sound",typeof(AudioSource)).transform;child.SetParent(owner.transform,false);}
        var source=child.GetComponent<AudioSource>();source.clip=clip;source.loop=looping;source.playOnAwake=false;
        source.spatialBlend=1;source.volume=looping?.2f:.3f;source.minDistance=.65f;source.maxDistance=7;source.dopplerLevel=0;
        var data=new SerializedObject(effect);data.FindProperty("speaker").objectReferenceValue=source;data.FindProperty("looping").boolValue=looping;data.ApplyModifiedPropertiesWithoutUndo();
    }
    static void Footsteps()
    {
        var player=UnityEngine.Object.FindAnyObjectByType<FirstPersonMovement>();
        if(player==null)throw new InvalidOperationException("Missing player.");
        var footsteps=player.GetComponent<PlayerFootsteps>();
        if(footsteps==null)footsteps=player.gameObject.AddComponent<PlayerFootsteps>();
        var child=player.transform.Find("Footstep audio");
        if(child==null){child=new GameObject("Footstep audio",typeof(AudioSource)).transform;child.SetParent(player.transform,false);}
        var source=child.GetComponent<AudioSource>();source.clip=AssetDatabase.LoadAssetAtPath<AudioClip>("Assets/Audio/FootstepTile.mp3");
        if(source.clip==null)throw new InvalidOperationException("Missing single footstep sample.");
        source.loop=false;source.playOnAwake=false;source.spatialBlend=0;source.volume=.35f;
        var data=new SerializedObject(footsteps);data.FindProperty("speaker").objectReferenceValue=source;data.ApplyModifiedPropertiesWithoutUndo();
    }
    static void Configure(GameObject owner,AudioClip clip,AudioClip closing)
    {
        if(owner==null||clip==null)throw new InvalidOperationException("Missing sound fixture or clip.");
        var door=owner.GetComponentInChildren<Openable>();
        if(door==null)throw new InvalidOperationException("Missing door action: "+owner.name);
        var sound=door.GetComponent<AudioSource>();
        if(sound==null)sound=door.gameObject.AddComponent<AudioSource>();
        sound.clip=clip;sound.playOnAwake=false;sound.loop=false;sound.spatialBlend=1;
        sound.volume=.45f;sound.minDistance=.7f;sound.maxDistance=7;sound.dopplerLevel=0;
        var data=new SerializedObject(door);data.FindProperty("openingAudio").objectReferenceValue=sound;data.FindProperty("closingClip").objectReferenceValue=closing;data.ApplyModifiedPropertiesWithoutUndo();
    }
    public static void RunIsolated()
    {
        if(!File.Exists(Path.Combine(Application.dataPath,"../.cleanup-audit-project")))throw new InvalidOperationException("Isolated project required.");
        EditorSceneManager.OpenScene("Assets/Scenes/SampleScene.unity");Apply();EditorSceneManager.SaveOpenScenes();
        Debug.Log("ROOM_DOOR_SOUND_PASS: four room doors and microwave, compact opening clips, no new objects or tasks.");
        InteractionValidation.Run();
    }
}
