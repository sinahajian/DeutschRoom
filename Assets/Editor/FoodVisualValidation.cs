using System;
using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

// A focused integration check, including the actual asynchronous Startup entry scene.
[InitializeOnLoad]
public static class FoodVisualValidation
{
    const string Key = "DeutschRoom.FoodVisualValidation";
    static double deadline;
    static bool failed;
    static FoodVisualValidation() { EditorApplication.playModeStateChanged += Changed; }
    public static void Run()
    {
        EditorSceneManager.OpenScene("Assets/Scenes/Startup.unity");
        SessionState.SetBool(Key,true);
        EditorApplication.isPlaying=true;
    }
    static void Changed(PlayModeStateChange state)
    {
        if(!SessionState.GetBool(Key,false))return;
        if(state==PlayModeStateChange.EnteredPlayMode)
        {
            deadline=EditorApplication.timeSinceStartup+30;
            EditorApplication.update+=Check;
        }
        if(state==PlayModeStateChange.EnteredEditMode)
        {
            SessionState.SetBool(Key,false);
            EditorApplication.Exit(failed?1:0);
        }
    }
    static void Require(bool ok,string message) { if(!ok)throw new InvalidOperationException(message); }
    static void Check()
    {
        try
        {
            var player=UnityEngine.Object.FindFirstObjectByType<PlayerInteraction>();
            if(player==null)
            {
                Require(EditorApplication.timeSinceStartup<deadline,"Startup failed to load the home.");return;
            }
            player.Learning.PersistenceEnabled=false;
            FoodAndApartmentRefresh.Validate();
            foreach(string name in new[]{"Milk","Juice","Yogurt","Butter","Cheese","Jam","Egg","Cucumber","IceCream","Colander","Rice","Pasta","Coffee","Flour","Tea","Cereal","SugarBowl"})
            {
                var item=GameObject.Find("Contents_"+name).GetComponent<PickupItem>();
                Require(item.LocalBounds.size.magnitude>.04f && item.LocalBounds.size.magnitude<.8f,"Invalid pickup bounds: "+name);
                var colliders=item.GetComponentsInChildren<Collider>();
                var enabled=colliders.Select(c=>c.enabled).ToArray();
                var position=item.transform.position;
                var parent=item.transform.parent;
                item.BeginCarry();
                Require(item.IsHeld&&colliders.All(c=>!c.enabled),"Carry did not disable physics: "+name);
                item.ReturnToPreviousPose();
                Require(!item.IsHeld&&item.transform.parent==parent&&Vector3.Distance(position,item.transform.position)<.0001f,"Return changed authored placement: "+name);
                Require(colliders.Select(c=>c.enabled).SequenceEqual(enabled),"Return lost collider states: "+name);
            }
            Require(player.Learning.TotalStages==428,"Task population changed.");
            Debug.Log("FOOD_VISUAL_RUNTIME_PASS: Startup loaded home; seventeen refreshed pickups carry and return; 53/79 targets and 428 tasks retained.");
            Finish();
        }
        catch(Exception e) { failed=true;Debug.LogException(e);Finish(); }
    }
    static void Finish()
    {
        EditorApplication.update-=Check;
        EditorApplication.isPlaying=false;
    }
}
