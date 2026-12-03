using System;
using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;

public static class CurtainSelectionBuilder
{
    [MenuItem("Tools/DeutschRoom/Repair Kitchen Curtain Selection")]
    public static void Apply()
    {
        var root=GameObject.Find("Vorhaenge_Curtains");
        if(root==null)throw new InvalidOperationException("Missing kitchen curtain.");
        foreach(var renderer in root.GetComponentsInChildren<Renderer>())
        {
            if(renderer.name!="Curtain_FabricPleat")continue;
            var collider=renderer.GetComponent<BoxCollider>();
            if(collider==null)throw new InvalidOperationException("Missing curtain selection geometry.");
            // Physics queries still hit the visible cloth; contact filtering keeps
            // the formerly nonblocking fabric out of player/item collision response.
            collider.excludeLayers=~0;collider.layerOverridePriority=1;
            collider.isTrigger=false;collider.enabled=true;
        }
        EditorSceneManager.MarkSceneDirty(root.scene);
    }
}
