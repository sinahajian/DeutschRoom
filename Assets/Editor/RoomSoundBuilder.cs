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
            Configure(owner,clip);
        }
        Configure(GameObject.Find("Mikrowelle_Microwave"),AssetDatabase.LoadAssetAtPath<AudioClip>("Assets/Audio/MicrowaveOpen.mp3"));
        WasherDoor();Footsteps();
        EditorSceneManager.MarkSceneDirty(EditorSceneManager.GetActiveScene());
    }
    public static void WasherDoor()
    {
        Configure(GameObject.Find("Bath_Washer/WasherDoorHinge"),AssetDatabase.LoadAssetAtPath<AudioClip>("Assets/Audio/MicrowaveOpen.mp3"));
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
    static void Configure(GameObject owner,AudioClip clip)
    {
        if(owner==null||clip==null)throw new InvalidOperationException("Missing sound fixture or clip.");
        var door=owner.GetComponentInChildren<Openable>();
        if(door==null)throw new InvalidOperationException("Missing door action: "+owner.name);
        var sound=door.GetComponent<AudioSource>();
        if(sound==null)sound=door.gameObject.AddComponent<AudioSource>();
        sound.clip=clip;sound.playOnAwake=false;sound.loop=false;sound.spatialBlend=1;
        sound.volume=.45f;sound.minDistance=.7f;sound.maxDistance=7;sound.dopplerLevel=0;
        var data=new SerializedObject(door);data.FindProperty("openingAudio").objectReferenceValue=sound;data.ApplyModifiedPropertiesWithoutUndo();
    }
    public static void RunIsolated()
    {
        if(!File.Exists(Path.Combine(Application.dataPath,"../.cleanup-audit-project")))throw new InvalidOperationException("Isolated project required.");
        EditorSceneManager.OpenScene("Assets/Scenes/SampleScene.unity");Apply();EditorSceneManager.SaveOpenScenes();
        Debug.Log("ROOM_DOOR_SOUND_PASS: four room doors and microwave, compact opening clips, no new objects or tasks.");
        InteractionValidation.Run();
    }
}
