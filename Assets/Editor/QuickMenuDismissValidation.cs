using System;
using System.Reflection;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

[InitializeOnLoad]
public static class QuickMenuDismissValidation
{
    const string Key="DeutschRoom.QuickMenuDismissValidation";
    static bool failed;
    static double deadline;
    static QuickMenuDismissValidation(){EditorApplication.playModeStateChanged+=Changed;}
    public static void Run()
    {
        EditorSceneManager.OpenScene("Assets/Scenes/SampleScene.unity");
        SessionState.SetBool(Key,true);EditorApplication.isPlaying=true;
    }
    static void Changed(PlayModeStateChange state)
    {
        if(!SessionState.GetBool(Key,false))return;
        if(state==PlayModeStateChange.EnteredPlayMode){deadline=EditorApplication.timeSinceStartup+1;EditorApplication.update+=Check;}
        if(state==PlayModeStateChange.EnteredEditMode){SessionState.SetBool(Key,false);EditorApplication.Exit(failed?1:0);}
    }
    static FieldInfo Field(string name)=>typeof(RoomExperience).GetField(name,BindingFlags.Instance|BindingFlags.NonPublic);
    static void Require(bool ok,string message){if(!ok)throw new InvalidOperationException(message);}
    static bool IsOpen(RoomExperience room)=>(bool)Field("quickMenuOpen").GetValue(room);
    static Vector2 ScreenPoint(RoomExperience room,Vector2 point)
    {
        float scale=(float)typeof(RoomExperience).GetProperty("UIScale",BindingFlags.Instance|BindingFlags.NonPublic).GetValue(room);
        var safe=RoomExperience.SafeScreenArea;return new Vector2(safe.xMin+point.x*scale,safe.yMax-point.y*scale);
    }
    static void Check()
    {
        if(EditorApplication.timeSinceStartup<deadline)return;
        try
        {
            var player=UnityEngine.Object.FindFirstObjectByType<PlayerInteraction>();
            player.Learning.PersistenceEnabled=false;
            var room=player.GetComponent<RoomExperience>();
            room.CloseTutorial();
            foreach(string name in new[]{"languageChoiceOpen","languageCheckpointOpen","tutorialAutoPending"})Field(name).SetValue(room,false);
            room.SetMenu(false);player.ClearFeedback();Field("transitionElapsed").SetValue(room,100f);
            var music=player.GetComponent<BackgroundMusic>();bool originalMusic=music.MusicEnabled;
            foreach(var point in new[]{new Vector2(Screen.width-2,2),ScreenPoint(room,room.TaskRect.center),ScreenPoint(room,new Vector2(room.PauseRect.center.x,room.PauseRect.yMax+2))})
            {
                Require(room.TryPointer(ScreenPoint(room,room.QuickMenuRect.center))&&IsOpen(room),"Menu did not open.");
                int stage=player.Learning.Stage;float notice=(float)Field("transitionElapsed").GetValue(room);
                Require(room.TryPointer(point)&&!IsOpen(room)&&!room.MenuOpen,"Outside press did not dismiss and consume.");
                Require(player.Learning.Stage==stage&&(float)Field("transitionElapsed").GetValue(room)==notice&&music.MusicEnabled==originalMusic,"Dismissal activated underlying UI.");
            }
            room.TryPointer(ScreenPoint(room,room.QuickMenuRect.center));
            room.TryPointer(ScreenPoint(room,room.QuickMenuRect.center));Require(!IsOpen(room),"Menu button no longer toggles closed.");
            room.TryPointer(ScreenPoint(room,room.QuickMenuRect.center));
            room.TryPointer(ScreenPoint(room,room.MusicRect.center));
            Require(IsOpen(room)&&music.MusicEnabled!=originalMusic,"Music option did not act exactly once.");
            room.TryPointer(ScreenPoint(room,room.MusicRect.center));Require(music.MusicEnabled==originalMusic,"Music setting not restored.");
            room.TryPointer(ScreenPoint(room,room.PauseRect.center));Require(room.MenuOpen&&!IsOpen(room),"Pause option no longer opens main menu.");
            Debug.Log("QUICK_MENU_DISMISS_PASS: outside world/UI/gap presses consumed; task untouched; Menu, Music and Pause work.");
        }
        catch(Exception e){failed=true;Debug.LogException(e);}
        EditorApplication.update-=Check;EditorApplication.isPlaying=false;
    }
}
