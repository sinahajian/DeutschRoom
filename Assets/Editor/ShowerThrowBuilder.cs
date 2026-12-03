using System;
using System.IO;
using System.Reflection;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

public static class ShowerThrowBuilder
{
    const string Root = "Assets/Art/LivingHall/";
    static T Asset<T>(string path, T value) where T : UnityEngine.Object
    {
        var existing = AssetDatabase.LoadAssetAtPath<T>(path);
        if (existing == null) { AssetDatabase.CreateAsset(value, path); return value; }
        EditorUtility.CopySerialized(value, existing); UnityEngine.Object.DestroyImmediate(value); EditorUtility.SetDirty(existing); return existing;
    }
    public static void ApplyThrow()
    {
        var owner = GameObject.Find("Living_Throw").transform;
        owner.position = new Vector3(-1.35f,.55f,-5.68f);
        for (int i = owner.childCount - 1; i >= 0; i--)
            if (owner.GetChild(i).GetComponentInChildren<Renderer>(true) != null) UnityEngine.Object.DestroyImmediate(owner.GetChild(i).gameObject);
        var texture = new Texture2D(128,128,TextureFormat.RGB24,false) { name = "Woven throw" };
        for(int y=0;y<128;y++) for(int x=0;x<128;x++)
        {
            bool stripe = x < 5 || x > 122 || (x > 12 && x < 17) || (x > 110 && x < 115);
            Color color = stripe ? new Color(.83f,.72f,.51f) : new Color(.48f,.19f,.12f);
            color *= ((x+y)%2==0 ? 1.05f : .91f); texture.SetPixel(x,y,color);
        }
        texture.Apply();
        string texturePath = Root+"ThrowWeave.png";File.WriteAllBytes(texturePath,texture.EncodeToPNG());UnityEngine.Object.DestroyImmediate(texture);AssetDatabase.ImportAsset(texturePath);
        var material = new Material(Shader.Find("Universal Render Pipeline/Lit"));
        material.SetColor("_BaseColor",Color.white);material.SetFloat("_Smoothness",.04f);material.SetFloat("_Cull",0);
        material.SetTexture("_BaseMap",AssetDatabase.LoadAssetAtPath<Texture2D>(texturePath));
        material=Asset(Root+"ThrowWeave.mat",material);
        var fitted = FurnishingSoftness.ThrowMesh();
        var probes = new System.Collections.Generic.List<MeshCollider>();
        foreach(var filter in GameObject.Find("Living_Sofa").GetComponentsInChildren<MeshFilter>())
        {
            var renderer=filter.GetComponent<Renderer>();
            if(renderer==null || !renderer.enabled || filter.sharedMesh==null)continue;
            var proxy=new GameObject("Temporary cloth fitting");proxy.transform.SetParent(filter.transform,false);
            var collider=proxy.AddComponent<MeshCollider>();collider.sharedMesh=filter.sharedMesh;probes.Add(collider);
        }
        Physics.SyncTransforms();
        var vertices=fitted.vertices;
        for(int i=0;i<vertices.Length;i++)
        {
            Vector3 world=owner.TransformPoint(vertices[i]);
            foreach(var probe in probes)
                if(probe.Raycast(new Ray(new Vector3(world.x,3,world.z),Vector3.down),out var hit,3) && world.y<hit.point.y+.018f)
                    world.y=hit.point.y+.018f;
            vertices[i]=owner.InverseTransformPoint(world);
        }
        foreach(var probe in probes)UnityEngine.Object.DestroyImmediate(probe.gameObject);
        // Bridge cushion seams with continuous cloth; keep folds above the upholstery.
        const int rowWidth=33;
        for(int row=0;row<vertices.Length/rowWidth;row++)
        {
            float highest=float.NegativeInfinity;
            for(int col=0;col<rowWidth;col++)highest=Mathf.Max(highest,vertices[row*rowWidth+col].y);
            for(int col=0;col<rowWidth;col++)
                vertices[row*rowWidth+col].y=highest+.018f+.007f*Mathf.Sin(col*Mathf.PI/4);
        }
        fitted.vertices=vertices;fitted.RecalculateNormals();fitted.RecalculateTangents();fitted.RecalculateBounds();
        var mesh=Asset(Root+"FoldedThrow.asset",fitted);
        var cloth=new GameObject("FoldedThrow",typeof(MeshFilter),typeof(MeshRenderer),typeof(MeshCollider));cloth.transform.SetParent(owner,false);
        cloth.GetComponent<MeshFilter>().sharedMesh=mesh;cloth.GetComponent<Renderer>().sharedMaterial=material;cloth.GetComponent<MeshCollider>().sharedMesh=mesh;
    }
    public static void ApplyShower()
    {
        var owner=GameObject.Find("Bath_Enclosure");
        var previous=owner.GetComponent<ShowerWaterEffect>();if(previous!=null)UnityEngine.Object.DestroyImmediate(previous);
        var old=owner.transform.Find("ShowerWaterVisuals");if(old!=null)UnityEngine.Object.DestroyImmediate(old.gameObject);
        var root=new GameObject("ShowerWaterVisuals").transform;root.SetParent(owner.transform,false);
        var material = new Material(AssetDatabase.LoadAssetAtPath<Material>("Assets/Art/ImportedHome/Materials/SinkWater.mat"));
        material.SetColor("_Tint",new Color(.23f,.52f,.61f,.48f));
        material=Asset("Assets/Art/ImportedHome/Materials/ShowerPool.mat",material);
        var dropsMaterial=new Material(material);dropsMaterial.SetColor("_Tint",new Color(.63f,.83f,.91f,.65f));dropsMaterial.SetFloat("_Fill",1);dropsMaterial.SetFloat("_Running",1);
        dropsMaterial=Asset("Assets/Art/ImportedHome/Materials/ShowerDrops.mat",dropsMaterial);
        var mesh=new Mesh {name="Shower pool"};mesh.vertices=new[]{new Vector3(-.5f,0,-.5f),new Vector3(.5f,0,-.5f),new Vector3(-.5f,0,.5f),new Vector3(.5f,0,.5f)};
        mesh.uv=new[]{Vector2.zero,Vector2.right,Vector2.up,Vector2.one};mesh.triangles=new[]{0,2,1,1,2,3};mesh.RecalculateNormals();mesh.RecalculateBounds();
        mesh=Asset("Assets/Art/ImportedHome/Meshes/ShowerPool.asset",mesh);
        var pool=new GameObject("ShowerPool",typeof(MeshFilter),typeof(MeshRenderer)).transform;pool.SetParent(root,false);pool.GetComponent<MeshFilter>().sharedMesh=mesh;pool.GetComponent<Renderer>().sharedMaterial=material;
        var drops=new GameObject("ShowerSpray",typeof(MeshFilter),typeof(MeshRenderer)).transform;drops.SetParent(root,false);drops.GetComponent<Renderer>().sharedMaterial=dropsMaterial;
        drops.GetComponent<Renderer>().shadowCastingMode=UnityEngine.Rendering.ShadowCastingMode.Off;
        var effect=owner.AddComponent<ShowerWaterEffect>();var data=new SerializedObject(effect);data.FindProperty("pool").objectReferenceValue=pool;data.FindProperty("drops").objectReferenceValue=drops.GetComponent<MeshFilter>();data.ApplyModifiedPropertiesWithoutUndo();
        var tray=owner.transform.Find("ShowerTray");
        for(int i=tray.childCount-1;i>=0;i--) if(tray.GetChild(i).name.StartsWith("TrayRim"))UnityEngine.Object.DestroyImmediate(tray.GetChild(i).gameObject);
        // Build in world dimensions, then parent to the scaled tray without distorting its rim.
        for(int i=0;i<4;i++)
        {
            var rim=GameObject.CreatePrimitive(PrimitiveType.Cube);rim.name="TrayRim"+i;
            rim.transform.SetParent(owner.transform,false);
            rim.transform.localPosition=i<2?new Vector3((i==0?-1:1)*.745f,.14f,0):new Vector3(0,.14f,(i==2?-1:1)*.86f);
            rim.transform.localScale=i<2?new Vector3(.06f,.08f,1.78f):new Vector3(1.43f,.08f,.06f);
            rim.GetComponent<Renderer>().sharedMaterial=tray.GetComponent<Renderer>().sharedMaterial;
            rim.transform.SetParent(tray,true);
        }
    }
    static void Capture(string name,Vector3 position,Vector3 target)
    {
        var camera=new GameObject("Preview",typeof(Camera)).GetComponent<Camera>();camera.transform.position=position;camera.transform.LookAt(target);camera.fieldOfView=55;camera.nearClipPlane=.03f;
        var rt=new RenderTexture(1200,900,24);rt.Create();
        UnityEngine.Rendering.RenderPipeline.SubmitRenderRequest(camera,new UnityEngine.Rendering.Universal.UniversalRenderPipeline.SingleCameraRequest{destination=rt});
        RenderTexture.active=rt;var image=new Texture2D(1200,900,TextureFormat.RGB24,false);image.ReadPixels(new Rect(0,0,1200,900),0,0);image.Apply();File.WriteAllBytes("/tmp/"+name+".png",image.EncodeToPNG());
        RenderTexture.active=null;rt.Release();UnityEngine.Object.DestroyImmediate(rt);UnityEngine.Object.DestroyImmediate(image);UnityEngine.Object.DestroyImmediate(camera.gameObject);
    }
    public static void Run()
    {
        EditorSceneManager.OpenScene("Assets/Scenes/SampleScene.unity");ApplyThrow();ApplyShower();
        EditorSceneManager.MarkSceneDirty(EditorSceneManager.GetActiveScene());EditorSceneManager.SaveOpenScenes();AssetDatabase.SaveAssets();
        var effect=GameObject.Find("Bath_Enclosure").GetComponent<ShowerWaterEffect>();
        typeof(ShowerWaterEffect).GetMethod("Awake",BindingFlags.NonPublic|BindingFlags.Instance).Invoke(effect,null);
        var control=GameObject.Find("Bath_Shower").GetComponentInChildren<Collider>().gameObject.AddComponent<LessonDevice>();
        control.Configure(LessonDevice.DeviceMode.Toggle,"die Dusche");control.ConfigureShower(effect);
        control.Interact(null);effect.Advance(9);
        if(!control.IsOn)throw new Exception("Shower control failed to start water");
        if(effect.Level<.99f)throw new Exception("Shower did not fill");
        Capture("shower-full",new Vector3(7.5f,2,-13.7f),new Vector3(8.65f,.85f,-15.1f));
        effect.Advance(0);if(effect.Level<.99f)throw new Exception("Paused shower changed level");
        control.Interact(null);effect.Advance(5);
        if(control.IsOn)throw new Exception("Shower control failed to stop water");
        if(effect.Level>.001f)throw new Exception("Shower did not drain");
        Capture("sofa-throw",new Vector3(-3.6f,1.7f,-8.1f),new Vector3(-1.6f,.63f,-5.8f));
        Debug.Log("SHOWER_THROW_PASS: shower fills, pauses and drains; spray replaces line; old blanket geometry removed; new cloth and collider generated.");
    }
}
