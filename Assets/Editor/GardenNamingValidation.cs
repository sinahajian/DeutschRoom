using System;
using System.Linq;
using System.Reflection;
using UnityEditor.SceneManagement;
using UnityEngine;

public static class GardenNamingValidation
{
    static void Check(bool ok,string message){if(!ok)throw new Exception(message);}
    public static void Run()
    {
        EditorSceneManager.OpenScene("Assets/Scenes/SampleScene.unity");
        int pickups=UnityEngine.Object.FindObjectsByType<PickupItem>(FindObjectsSortMode.None).Length;
        int fixtures=UnityEngine.Object.FindObjectsByType<FixedLearningTarget>(FindObjectsSortMode.None).Length;
        var root=GameObject.Find("WindowGarden");int colliders=root.GetComponentsInChildren<Collider>().Length;
        GardenNaming.Install();GardenNaming.Install();
        Check(root.GetComponents<GardenNaming>().Length==1,"Duplicate installer");
        Check(root.GetComponentsInChildren<Collider>().Length==colliders,"Garden naming added physics");
        Check(root.GetComponentsInChildren<GardenVocabulary>().Select(t=>t.DisplayName).Distinct().Count()==8,"Garden vocabulary incomplete");
        Check(UnityEngine.Object.FindObjectsByType<PickupItem>(FindObjectsSortMode.None).Length==pickups && UnityEngine.Object.FindObjectsByType<FixedLearningTarget>(FindObjectsSortMode.None).Length==fixtures,"Course population changed");
        var pane=GameObject.Find("Window_Glass").GetComponent<Collider>();
        Check(GardenNaming.IsWindowPane(pane),"Kitchen pane not recognized");
        var player=UnityEngine.Object.FindAnyObjectByType<PlayerInteraction>();
        var raycast=typeof(PlayerInteraction).GetMethod("RaycastWorld",BindingFlags.NonPublic|BindingFlags.Instance);
        var resolve=typeof(PlayerInteraction).GetMethod("OutdoorTarget",BindingFlags.NonPublic|BindingFlags.Instance);
        Vector3 eye=pane.bounds.center+Vector3.right*.8f;Ray chosen=default;GardenVocabulary found=null;
        foreach(var trunk in root.GetComponentsInChildren<GardenVocabulary>().Where(t=>t.DisplayName=="der Baum"))
        {
            var ray=new Ray(eye,trunk.transform.position-eye);
            object[] args={ray,2.7f,default(RaycastHit),false};
            if(!(bool)raycast.Invoke(player,args))continue;
            var hit=(RaycastHit)args[2];if(hit.collider!=pane)continue;
            found=(GardenVocabulary)resolve.Invoke(player,new object[]{ray,hit});
            if(found!=null && found.DisplayName=="der Baum"){chosen=ray;break;}
        }
        Check(found!=null && found.DisplayName=="der Baum","Cannot name a visible tree through the kitchen pane");
        Check(GermanVoice.Key(found.DisplayName)!=GermanVoice.Key("das Fenster"),"Window still overrides tree");
        object[] near={chosen,.25f,default(RaycastHit),false};
        Check(!(bool)raycast.Invoke(player,near),"Near-ray test unexpectedly hits pane");
        var blocker=GameObject.CreatePrimitive(PrimitiveType.Cube);blocker.transform.position=chosen.GetPoint(.35f);blocker.transform.localScale=Vector3.one*.2f;Physics.SyncTransforms();
        object[] blocked={chosen,2.7f,default(RaycastHit),false};
        Check((bool)raycast.Invoke(player,blocked) && ((RaycastHit)blocked[2]).collider==blocker.GetComponent<Collider>() &&
            resolve.Invoke(player,new object[]{chosen,(RaycastHit)blocked[2]})==null,"Naming bypasses a solid foreground object");
        UnityEngine.Object.DestroyImmediate(blocker);
        Debug.Log("GARDEN_NAMING_PASS: actual tree mesh through kitchen pane, solid occlusion, eight words, collider-free geometry and idempotent install; "+pickups+" pickups / "+fixtures+" fixed targets unchanged.");
    }
}
