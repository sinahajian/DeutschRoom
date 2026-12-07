using System;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;

// Rendering cost setup for the home scene. Rerun after any builder regenerates architecture,
// furnishings or pantry visuals, because regenerated objects lose these settings.
//  1. Regenerates the lighter rice/pasta/coffee jar contents.
//  2. Small renderers (handles, knobs, cutlery, food) stop casting shadows.
//  3. Fixed walls, floors and ceilings become occluders; occlusion culling is baked, so rooms
//     hidden behind walls are no longer drawn. Nothing that moves is marked static, and no
//     static batching is used, so pickups, doors, drawers and help proxies are unaffected.
public static class PerformanceSetup
{
    private const string ScenePath = "Assets/Scenes/SampleScene.unity";
    private const float SmallCasterDiagonal = .25f; // metres
    private const StaticEditorFlags OcclusionFlags = StaticEditorFlags.OccluderStatic | StaticEditorFlags.OccludeeStatic;

    [MenuItem("Tools/DeutschRoom/Apply Performance Setup")]
    public static void Apply()
    {
        if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;
        Run();
    }

    public static void Run()
    {
        var scene = EditorSceneManager.OpenScene(ScenePath);
        FoodAndApartmentRefresh.RefreshPantryJars();
        int shadowsOff = DisableSmallShadowCasters(out int casters);
        int occluders = MarkOccluders();
        EditorSceneManager.MarkSceneDirty(scene);
        EditorSceneManager.SaveScene(scene);

        StaticOcclusionCulling.smallestOccluder = 1f;
        StaticOcclusionCulling.smallestHole = .1f;
        StaticOcclusionCulling.backfaceThreshold = 100;
        bool computed = StaticOcclusionCulling.Compute();
        Debug.Log($"PERFORMANCE_SETUP_BAKE: computed={computed} running={StaticOcclusionCulling.isRunning} " +
                  $"data={StaticOcclusionCulling.umbraDataSize} occluders={occluders}");
        // umbraDataSize can read 0 in batch mode; the written data asset is authoritative.
        string dataPath = System.IO.Path.ChangeExtension(ScenePath, null) + "/OcclusionCullingData.asset";
        if (!computed || !System.IO.File.Exists(dataPath) || new System.IO.FileInfo(dataPath).Length < 1024)
            throw new Exception("Occlusion culling bake failed.");
        EditorSceneManager.MarkSceneDirty(scene);
        EditorSceneManager.SaveScene(scene);
        AssetDatabase.SaveAssets();

        FoodAndApartmentRefresh.Validate();
        Debug.Log($"PERFORMANCE_SETUP_PASS: {shadowsOff} small renderers stopped casting shadows " +
                  $"({casters} still cast); {occluders} wall/floor/ceiling occluders; occlusion data " +
                  $"{new System.IO.FileInfo(System.IO.Path.ChangeExtension(ScenePath, null) + "/OcclusionCullingData.asset").Length / 1024} KB.");
    }

    private static int DisableSmallShadowCasters(out int remaining)
    {
        int changed = 0; remaining = 0;
        foreach (var renderer in UnityEngine.Object.FindObjectsByType<MeshRenderer>(FindObjectsInactive.Include))
        {
            if (renderer.shadowCastingMode != ShadowCastingMode.On) continue;
            var filter = renderer.GetComponent<MeshFilter>();
            if (filter == null || filter.sharedMesh == null) continue;
            // The diagonal of an oriented box is rotation independent; works for disabled renderers too.
            float diagonal = Vector3.Scale(filter.sharedMesh.bounds.size, renderer.transform.lossyScale).magnitude;
            if (diagonal < SmallCasterDiagonal)
            {
                Undo.RecordObject(renderer, "Small renderer shadows");
                renderer.shadowCastingMode = ShadowCastingMode.Off;
                changed++;
            }
            else remaining++;
        }
        return changed;
    }

    private static int MarkOccluders()
    {
        int count = 0;
        foreach (var renderer in UnityEngine.Object.FindObjectsByType<MeshRenderer>(FindObjectsInactive.Include))
        {
            GameObject go = renderer.gameObject;
            StaticEditorFlags flags = GameObjectUtility.GetStaticEditorFlags(go);
            bool occluder = IsArchitecture(renderer);
            StaticEditorFlags wanted = occluder ? flags | OcclusionFlags : flags & ~OcclusionFlags;
            if (wanted != flags) GameObjectUtility.SetStaticEditorFlags(go, wanted);
            if (occluder) count++;
        }
        return count;
    }

    // Only fixed, opaque building shell pieces; never doors, glass, frames or anything movable.
    private static bool IsArchitecture(MeshRenderer renderer)
    {
        Transform t = renderer.transform;
        string name = t.name;
        if (name.Contains("Glass") || name.Contains("Frame")) return false;
        // Walls/floors are fixed vocabulary targets ("die Wand"), so only movers are excluded.
        if (t.GetComponentInParent<Openable>(true) != null || t.GetComponentInParent<PickupItem>(true) != null ||
            t.GetComponentInParent<Rigidbody>(true) != null)
            return false;
        var material = renderer.sharedMaterial;
        if (material == null || material.renderQueue >= (int)RenderQueue.AlphaTest + 50) return false;
        if (renderer.GetComponent<BoxCollider>() == null) return false;

        Transform parent = t.parent;
        if (parent == null)
            return name == "Floor" || name == "Ceiling" || name.StartsWith("Wall_", StringComparison.Ordinal);
        if (parent.name == "RoomWalls_WithOpenings")
            return name.StartsWith("DoorWall_", StringComparison.Ordinal) || name.StartsWith("WindowWall_", StringComparison.Ordinal);
        if (parent.name == "HomeExpansion")
            return true; // outer walls, dividers, corridor walls, headers, window sides/sills
        if (parent.parent != null && parent.parent.name == "HomeExpansion")
            return name.EndsWith("_Floor", StringComparison.Ordinal) || name.EndsWith("_Ceiling", StringComparison.Ordinal);
        return false;
    }
}
