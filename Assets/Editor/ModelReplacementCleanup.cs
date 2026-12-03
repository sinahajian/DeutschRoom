using System;
using System.Reflection;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

public static class ModelReplacementCleanup
{
    public static void Run()
    {
        EditorSceneManager.OpenScene("Assets/Scenes/SampleScene.unity");
        ClockTVBuilder.Apply();
        // Exercise the existing-model cleanup twice: subsequent runs must be harmless.
        ClockTVBuilder.Apply();
        foreach (var name in new[] { "Hall_Clock", "Living_TV" })
        {
            var owner = GameObject.Find(name).transform;
            var model = owner.Find("ImportedVisual");
            foreach (var renderer in owner.GetComponentsInChildren<Renderer>(true))
                if (!renderer.transform.IsChildOf(model)) throw new Exception("Previous renderer remains: " + renderer.name);
            foreach (var collider in owner.GetComponentsInChildren<Collider>(true))
                if (!collider.transform.IsChildOf(model)) throw new Exception("Previous collider remains: " + collider.name);
            foreach (var part in model.GetComponentsInChildren<VocabularyPart>())
                if (part.Owner == null) throw new Exception("Part lost its owner: " + part.name);
            if (owner.GetComponent<FixedLearningTarget>() == null) throw new Exception("Learning target lost");
        }
        var hinge = GameObject.Find("HouseAccessories/Bath_Washer/WasherDoorHinge");
        var door = hinge.GetComponent<Openable>();
        var data = new SerializedObject(door);
        data.FindProperty("openAngle").floatValue = 105f;
        data.ApplyModifiedPropertiesWithoutUndo();
        typeof(Openable).GetMethod("Awake", BindingFlags.Instance | BindingFlags.NonPublic).Invoke(door, null);
        var handle = hinge.transform.Find("WasherHandle");
        var washer = hinge.transform.parent;
        Vector3 closed = washer.InverseTransformPoint(handle.position);
        door.SetLessonState(true);
        Vector3 opened = washer.InverseTransformPoint(handle.position);
        if (opened.z >= closed.z - .2f) throw new Exception("Washer door must swing out in front of casing");
        door.SetLessonState(false);
        if (Vector3.Distance(washer.InverseTransformPoint(handle.position), closed) > .0001f) throw new Exception("Washer did not close correctly");
        EditorSceneManager.MarkSceneDirty(hinge.scene);
        EditorSceneManager.SaveOpenScenes();
        AssetDatabase.SaveAssets();
        Debug.Log("MODEL_CLEANUP_PASS: no previous clock/TV renderers or colliders; part owners and fixed targets preserved; repeated apply safe.");
        Debug.Log("WASHER_OUTWARD_PASS: handle local z " + closed.z + " -> " + opened.z + "; door closes to original pose.");
    }
}
