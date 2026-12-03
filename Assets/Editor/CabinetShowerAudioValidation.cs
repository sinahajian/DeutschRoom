using System;
using System.Reflection;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

[InitializeOnLoad]
public static class CabinetShowerAudioValidation
{
    const string Key="DeutschRoom.CabinetShowerAudioValidation";
    static int step;
    static double deadline;
    static bool failed;
    static Openable door;
    static LessonDevice shower;
    static AudioSource doorSource,showerSource;
    static CabinetShowerAudioValidation(){EditorApplication.playModeStateChanged+=Changed;}
    static void Check(bool ok,string message){if(!ok)throw new Exception(message);}
    static AudioClip Clip(string name)=>AssetDatabase.LoadAssetAtPath<AudioClip>("Assets/Audio/"+name+".mp3");
    public static void Run()
    {
        EditorSceneManager.OpenScene("Assets/Scenes/SampleScene.unity");
        RoomSoundBuilder.CabinetsAndShower();
        int count=0;
        foreach(var cabinet in UnityEngine.Object.FindObjectsByType<Openable>())
        {
            if(!RoomSoundBuilder.IsCabinetDoor(cabinet))continue;
            count++;
            var data=new SerializedObject(cabinet);
            var source=(AudioSource)data.FindProperty("openingAudio").objectReferenceValue;
            Check(source!=null && source.clip==Clip("CabinetOpen") && !source.playOnAwake && source.spatialBlend==1,"Cabinet opening binding missing");
            Check(data.FindProperty("closingClip").objectReferenceValue==Clip("CabinetClose"),"Cabinet closing binding missing");
        }
        Check(count>=16,"Cabinet/wardrobe coverage incomplete");
        var sound=GameObject.Find("Bath_Shower/Device sound").GetComponent<AudioSource>();
        Check(sound.clip==Clip("ShowerRunning") && sound.loop && !sound.playOnAwake && sound.spatialBlend==1,"Shower loop binding invalid");
        EditorSceneManager.SaveOpenScenes();AssetDatabase.SaveAssets();
        Debug.Log("CABINET_SHOWER_BINDINGS_PASS: "+count+" cupboard/wardrobe doors share opening/closing clips; shower has spatial loop.");
        // Test actual playback in an empty scene without touching the player's profile.
        EditorSceneManager.NewScene(NewSceneSetup.EmptyScene,NewSceneMode.Single);
        var cabinetObject=new GameObject("Audio test cabinet",typeof(AudioSource));
        door=cabinetObject.AddComponent<Openable>();doorSource=cabinetObject.GetComponent<AudioSource>();
        doorSource.clip=Clip("CabinetOpen");doorSource.playOnAwake=false;
        var serialized=new SerializedObject(door);serialized.FindProperty("openingAudio").objectReferenceValue=doorSource;serialized.FindProperty("closingClip").objectReferenceValue=Clip("CabinetClose");serialized.ApplyModifiedPropertiesWithoutUndo();
        var showerObject=new GameObject("Audio test shower",typeof(AudioSource),typeof(DeviceSound),typeof(LessonDevice));
        showerSource=showerObject.GetComponent<AudioSource>();showerSource.clip=Clip("ShowerRunning");showerSource.loop=true;showerSource.playOnAwake=false;
        serialized=new SerializedObject(showerObject.GetComponent<DeviceSound>());serialized.FindProperty("speaker").objectReferenceValue=showerSource;serialized.FindProperty("looping").boolValue=true;serialized.ApplyModifiedPropertiesWithoutUndo();
        new GameObject("Test listener",typeof(AudioListener));
        SessionState.SetBool(Key,true);EditorApplication.isPlaying=true;
    }
    static void Changed(PlayModeStateChange state)
    {
        if(!SessionState.GetBool(Key,false))return;
        if(state==PlayModeStateChange.EnteredPlayMode)
        {
            step=0;deadline=EditorApplication.timeSinceStartup+.3;
            EditorApplication.update-=Tick;EditorApplication.update+=Tick;
        }
        if(state==PlayModeStateChange.EnteredEditMode)
        {SessionState.SetBool(Key,false);if(Application.isBatchMode)EditorApplication.Exit(failed?1:0);}
    }
    static void Tick()
    {
        if(EditorApplication.timeSinceStartup<deadline)return;
        try
        {
            switch(step++)
            {
                case 0:
                    Time.timeScale=1;AudioListener.pause=false;
                    door=GameObject.Find("Audio test cabinet").GetComponent<Openable>();doorSource=door.GetComponent<AudioSource>();
                    shower=GameObject.Find("Audio test shower").GetComponent<LessonDevice>();showerSource=shower.GetComponent<AudioSource>();
                    Check(!doorSource.isPlaying&&!showerSource.isPlaying,"Sound played on scene entry");
                    shower.Configure(LessonDevice.DeviceMode.Toggle,"die Dusche");shower.Interact(null);door.Interact(null);
                    deadline=EditorApplication.timeSinceStartup+.08;break;
                case 1:
                    Check(doorSource.isPlaying&&doorSource.clip==Clip("CabinetOpen"),"Accepted opening did not play opening clip");
                    Check(shower.IsOn&&showerSource.isPlaying,"Shower on did not start loop");
                    deadline=EditorApplication.timeSinceStartup+.7;break;
                case 2:
                    door.Interact(null);deadline=EditorApplication.timeSinceStartup+.7;break;
                case 3:
                    Check(doorSource.isPlaying&&doorSource.clip==Clip("CabinetClose"),"Closing did not play closing clip");
                    Time.timeScale=0;deadline=EditorApplication.timeSinceStartup+.1;break;
                case 4:
                    Check(!doorSource.isPlaying&&!showerSource.isPlaying,"Pause did not pause sound");
                    Time.timeScale=1;deadline=EditorApplication.timeSinceStartup+.1;break;
                case 5:
                    Check(showerSource.isPlaying,"Resume did not restore shower loop");
                    shower.Interact(null);Check(!showerSource.isPlaying&&!shower.IsOn,"Shower off did not stop loop");
                    Debug.Log("CABINET_SHOWER_PLAYBACK_PASS: opening/closing clips on motion; shower on/off; pause/resume; no profile loaded.");
                    EditorApplication.update-=Tick;EditorApplication.isPlaying=false;break;
            }
        }
        catch(Exception error){failed=true;Debug.LogException(error);Time.timeScale=1;EditorApplication.update-=Tick;EditorApplication.isPlaying=false;}
    }
}
