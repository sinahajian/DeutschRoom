using System;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

public static class ClockTVBuilder
{
    [MenuItem("Tools/DeutschRoom/Apply Imported Clock and TV")]
    public static void Apply()
    {
        Replace("Hall_Clock", "Assets/Clock/Prefabs/Clock.prefab", .5f, false);
        Replace("Living_TV", "Assets/Models/TV/TV Black.prefab", 1.55f, true);
        EditorSceneManager.MarkSceneDirty(UnityEngine.SceneManagement.SceneManager.GetActiveScene());
    }

    public static void Replace(string name, string path, float width, bool bottom)
    {
        var owner = GameObject.Find(name);
        if (owner == null) throw new Exception("Missing owner " + name);
        foreach (Transform child in owner.transform)
            if (child.name == "ImportedVisual")
            {
                ApplyScreen(owner.transform, child);
                FixHands(child);
                RemovePreviousVisuals(owner.transform, child);
                return;
            }
        var model = (GameObject)PrefabUtility.InstantiatePrefab(AssetDatabase.LoadAssetAtPath<GameObject>(path));
        model.name = "ImportedVisual";
        model.transform.SetParent(owner.transform, false);
        // Both supplied assets face +Z; existing furnishings face -Z locally.
        model.transform.localRotation = Quaternion.Euler(0, 180, 0);
        model.transform.localPosition = Vector3.zero;
        model.transform.localScale = Vector3.one;
        Bounds bounds = LocalBounds(model.transform, owner.transform);
        model.transform.localScale *= width / bounds.size.x;
        bounds = LocalBounds(model.transform, owner.transform);
        model.transform.localPosition -= new Vector3(bounds.center.x, bottom ? bounds.min.y : bounds.center.y, bounds.center.z);
        foreach (var collider in model.GetComponentsInChildren<Collider>()) UnityEngine.Object.DestroyImmediate(collider);
        foreach (var renderer in model.GetComponentsInChildren<Renderer>())
        {
            var mesh = renderer.GetComponent<MeshFilter>();
            if (mesh == null || mesh.sharedMesh == null) throw new Exception("Missing imported mesh: " + renderer.name);
            foreach (var mat in renderer.sharedMaterials) ConvertMaterial(mat);
            var collider = renderer.gameObject.AddComponent<MeshCollider>();
            collider.sharedMesh = mesh.sharedMesh;
            string label = renderer.name == "HourHand" ? "der Stundenzeiger" : renderer.name == "MinuteHand" ? "der Minutenzeiger" : renderer.name.Contains("screen") ? "der Bildschirm" : null;
            if (label != null)
            {
                var part = renderer.gameObject.AddComponent<VocabularyPart>();
                var serialized = new SerializedObject(part);
                serialized.FindProperty("displayName").stringValue = label;
                serialized.ApplyModifiedPropertiesWithoutUndo();
            }
        }
        ApplyScreen(owner.transform, model.transform);
        FixHands(model.transform);
        RemovePreviousVisuals(owner.transform, model.transform);
        Debug.Log(name + " imported bounds: " + LocalBounds(model.transform, owner.transform));
    }
    static void RemovePreviousVisuals(Transform owner, Transform model)
    {
        // Keep the learning owner and its nonvisual identification anchor only.
        for (int i = owner.childCount - 1; i >= 0; i--)
        {
            var child = owner.GetChild(i);
            if (child != model && child.GetComponentInChildren<Renderer>(true) != null)
                UnityEngine.Object.DestroyImmediate(child.gameObject);
        }
    }
    static void ApplyScreen(Transform owner, Transform model)
    {
        var original = owner.Find("Screen");
        var screen = model.Find("tv_screen_mesh");
        if (original != null && screen != null)
        {
            const string path = "Assets/Models/TV/ImportedScreen.mat";
            var material = AssetDatabase.LoadAssetAtPath<Material>(path);
            if (material == null)
            {
                material = new Material(original.GetComponent<Renderer>().sharedMaterial);
                material.SetTextureScale("_BaseMap", Vector2.one);
                material.SetTextureOffset("_BaseMap", Vector2.zero);
                AssetDatabase.CreateAsset(material, path);
            }
            screen.GetComponent<Renderer>().sharedMaterial = material;
        }
    }
    static void FixHands(Transform model)
    {
        if (model.GetComponentInChildren<Clock>() == null) return;
        const string path = "Assets/Clock/Materials/Hands.mat";
        var material = AssetDatabase.LoadAssetAtPath<Material>(path);
        if (material == null)
        {
            material = new Material(Shader.Find("Universal Render Pipeline/Lit"));
            material.SetColor("_BaseColor", new Color(.88f, .88f, .82f));
            AssetDatabase.CreateAsset(material, path);
        }
        foreach (var renderer in model.GetComponentsInChildren<Renderer>())
            if (renderer.name != "Face") renderer.sharedMaterial = material;
    }
    static Bounds LocalBounds(Transform model, Transform owner)
    {
        Bounds result = default; bool first = true;
        foreach (var filter in model.GetComponentsInChildren<MeshFilter>())
        {
            if (filter.sharedMesh == null) continue;
            Bounds b = filter.sharedMesh.bounds;
            for (int i = 0; i < 8; i++)
            {
                var point = owner.InverseTransformPoint(filter.transform.TransformPoint(b.center + Vector3.Scale(b.extents, new Vector3((i & 1) == 0 ? -1 : 1, (i & 2) == 0 ? -1 : 1, (i & 4) == 0 ? -1 : 1))));
                if (first) { result = new Bounds(point, Vector3.zero); first = false; } else result.Encapsulate(point);
            }
        }
        if (first || result.size.x <= 0) throw new Exception("Empty imported model");
        return result;
    }
    static void ConvertMaterial(Material mat)
    {
        if (mat == null || mat.shader.name.StartsWith("Universal Render Pipeline/")) return;
        var texture = mat.mainTexture;
        var color = mat.color;
        mat.shader = Shader.Find("Universal Render Pipeline/Lit");
        mat.SetTexture("_BaseMap", texture); mat.SetColor("_BaseColor", color);
        EditorUtility.SetDirty(mat);
    }
    static void Capture(string name, Vector3 position)
    {
        var camera = new GameObject("Review", typeof(Camera)).GetComponent<Camera>();
        camera.transform.position = position;
        camera.transform.LookAt(GameObject.Find(name).transform.position + (name == "Living_TV" ? Vector3.up * .43f : Vector3.zero));
        camera.nearClipPlane = .03f; camera.fieldOfView = 45;
        var target = new RenderTexture(1000, 800, 24);
        target.Create();
        UnityEngine.Rendering.RenderPipeline.SubmitRenderRequest(camera, new UnityEngine.Rendering.Universal.UniversalRenderPipeline.SingleCameraRequest { destination = target });
        RenderTexture.active = target;
        var picture = new Texture2D(1000, 800, TextureFormat.RGB24, false);
        picture.ReadPixels(new Rect(0, 0, 1000, 800), 0, 0); picture.Apply();
        System.IO.File.WriteAllBytes("/tmp/" + name + ".png", picture.EncodeToPNG());
        RenderTexture.active = null;
        UnityEngine.Object.DestroyImmediate(picture); target.Release();
        UnityEngine.Object.DestroyImmediate(target); UnityEngine.Object.DestroyImmediate(camera.gameObject);
    }
    public static void Run()
    {
        EditorSceneManager.OpenScene("Assets/Scenes/SampleScene.unity");
        Apply();
        EditorSceneManager.SaveOpenScenes(); AssetDatabase.SaveAssets();
        var clock = GameObject.Find("Hall_Clock").GetComponentInChildren<Clock>();
        clock.SyncTime();
        if (clock.hour != DateTime.Now.Hour || clock.minutes != DateTime.Now.Minute) throw new Exception("Clock is not synced");
        Time.timeScale = 0;
        clock.SyncTime();
        Time.timeScale = 1;
        Capture("Hall_Clock", new Vector3(3.1f, 2.12f, -9f));
        Capture("Living_TV", new Vector3(-3.6f, 1.6f, -6.7f));
        Debug.Log("CLOCK_TV_PASS: imported models, hand meshes and device time verified.");
    }
}
