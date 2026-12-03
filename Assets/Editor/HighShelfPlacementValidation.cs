using System;
using UnityEditor.SceneManagement;
using UnityEngine;

public static class HighShelfPlacementValidation
{
    static void Check(bool ok, string message) { if (!ok) throw new Exception(message); }
    public static void Run()
    {
        EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
        var shelf = GameObject.CreatePrimitive(PrimitiveType.Cube);
        shelf.transform.position = new Vector3(0, 2, 1);
        shelf.transform.localScale = new Vector3(1, .06f, .5f);
        var collider = shelf.GetComponent<Collider>();
        Vector3 eye = new Vector3(0, 1.6f, 0);
        Physics.SyncTransforms();
        Check(collider.Raycast(new Ray(eye, shelf.transform.position - eye), out var edge, 3), "Aim missed shelf");
        Check(edge.normal.y < .25f, "Test must hit the shelf edge");
        Check(PlacementSurfaceResolver.TryResolve(edge, eye, 2.7f, out var top) && top.collider == collider && Mathf.Abs(top.point.y - 2.03f) < .001f,
            "Cannot return an item to an above-eye-level shelf");
        var reference = top.point;
        Check(!PlacementSurfaceResolver.TryResolve(edge, eye, .5f, out _), "Unreachable shelf accepted");
        shelf.transform.localScale = new Vector3(1, 3, .5f);
        Physics.SyncTransforms();
        Check(collider.Raycast(new Ray(eye, Vector3.forward), out var wall, 3) && !PlacementSurfaceResolver.TryResolve(wall, eye, 2.7f, out _), "Tall vertical wall accepted");
        shelf.transform.localScale = new Vector3(1, .06f, .5f);
        shelf.transform.position = new Vector3(0, .8f, 1);
        Physics.SyncTransforms();
        Check(collider.Raycast(new Ray(eye, shelf.transform.position - eye), out var low, 3) && low.normal.y > .9f &&
            PlacementSurfaceResolver.TryResolve(low, eye, 2.7f, out var unchanged) && unchanged.point == low.point, "Normal tabletop placement changed");
        shelf.transform.position = new Vector3(0, 2, 1);
        shelf.AddComponent<Openable>(); Physics.SyncTransforms();
        Check(collider.Raycast(new Ray(eye, shelf.transform.position - eye), out edge, 3) &&
            !PlacementSurfaceResolver.TryResolve(edge, eye, 2.7f, out _), "Closed door can be bypassed");
        UnityEngine.Object.DestroyImmediate(shelf);
        Debug.Log("HIGH_SHELF_PLACEMENT_PASS: above-eye shelf top resolved at " + reference + "; reach, walls, doors and normal surfaces checked.");
    }
}
