using System;
using System.IO;
using System.Linq;
using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;

// Curated sources contain only the selected vendor geometry and URP materials.
// Stable learning roots/orders and scenario action-owner paths are retained.
public static class ImportedHomeBuilder
{
    public const string AssetsRoot = "Assets/Art/ImportedHome";
    public const string DiningChair = AssetsRoot + "/DiningChair.prefab";
    static T Asset<T>(string relative) where T : UnityEngine.Object =>
        AssetDatabase.LoadAssetAtPath<T>(AssetsRoot + "/" + relative) ?? throw new InvalidOperationException("Missing curated asset: " + relative);
    static GameObject Required(string name) => GameObject.Find(name) ?? throw new InvalidOperationException("Missing home object: " + name);
    static void SetName(Component component, string name)
    { var data = new SerializedObject(component); data.FindProperty("displayName").stringValue = name; data.ApplyModifiedPropertiesWithoutUndo(); }
    static void Clear(GameObject owner)
    {
        foreach (Transform child in owner.transform.Cast<Transform>().ToArray()) UnityEngine.Object.DestroyImmediate(child.gameObject);
        foreach (var component in owner.GetComponents<Component>())
            if (component is Renderer || component is MeshFilter || component is Collider) UnityEngine.Object.DestroyImmediate(component);
    }
    static GameObject Instantiate(string relative, Transform parent)
    {
        var instance = (GameObject)PrefabUtility.InstantiatePrefab(Asset<GameObject>(relative), parent);
        PrefabUtility.UnpackPrefabInstance(instance,PrefabUnpackMode.Completely,InteractionMode.AutomatedAction);
        instance.transform.localPosition = Vector3.zero; instance.transform.localRotation = Quaternion.identity;
        return instance;
    }
    static Bounds BoundsIn(Transform root)
    {
        bool found=false;Bounds bounds=default;
        foreach(var f in root.GetComponentsInChildren<MeshFilter>()) {
            var b=f.sharedMesh.bounds;var matrix=root.worldToLocalMatrix*f.transform.localToWorldMatrix;
            for(int i=0;i<8;i++){var p=matrix.MultiplyPoint3x4(b.center+Vector3.Scale(b.extents,new Vector3((i&1)==0?-1:1,(i&2)==0?-1:1,(i&4)==0?-1:1)));if(!found){bounds=new Bounds(p,Vector3.zero);found=true;}else bounds.Encapsulate(p);}
        }
        if(!found)throw new InvalidOperationException("No curated mesh in " + root.name);
        return bounds;
    }
    static void Fit(GameObject visual, Vector3 size)
    {
        Bounds bounds=BoundsIn(visual.transform);
        var scale=new Vector3(size.x/bounds.size.x,size.y/bounds.size.y,size.z/bounds.size.z);
        visual.transform.localScale=scale;
        visual.transform.localPosition=-Vector3.Scale(new Vector3(bounds.center.x,bounds.min.y,bounds.center.z),scale);
    }
    static Transform Box(Transform owner,string name,Vector3 at,Vector3 size,string word=null)
    {
        var obj=new GameObject(name,typeof(BoxCollider));obj.transform.SetParent(owner,false);obj.transform.localPosition=at;obj.GetComponent<BoxCollider>().size=size;
        if(word!=null)SetName(obj.AddComponent<VocabularyPart>(),word);return obj.transform;
    }
    static void Anchor(GameObject owner,Vector3 local)
    {
        var point=new GameObject("IdentificationPoint").transform;point.SetParent(owner.transform,false);point.localPosition=local;
        var label=owner.GetComponent<KitchenInteractable>();var data=new SerializedObject(label);data.FindProperty("identificationPoint").objectReferenceValue=point;data.ApplyModifiedPropertiesWithoutUndo();
    }
    static GameObject Geometry(Transform owner,string name,Mesh mesh,Material material, string word=null)
    {
        var obj=new GameObject(name,typeof(MeshFilter),typeof(MeshRenderer),typeof(MeshCollider));obj.transform.SetParent(owner,false);
        obj.GetComponent<MeshFilter>().sharedMesh=mesh;obj.GetComponent<Renderer>().sharedMaterial=material;obj.GetComponent<MeshCollider>().sharedMesh=mesh;
        if(word!=null)SetName(obj.AddComponent<VocabularyPart>(),word);return obj;
    }
    public static void ApplyChair(GameObject owner,string kind)
    {
        Clear(owner);bool office=kind=="OfficeChair",arm=kind=="Armchair";
        var visual=Instantiate(kind+".prefab",owner.transform);visual.name="ImportedVisual";
        Fit(visual,office?new Vector3(.64f,1.08f,.64f):arm?new Vector3(.86f,.91f,.86f):new Vector3(.49f,.97f,.50f));
        // Original dining/desk roots have their backrest on local -Z.
        if(!arm) {var facing=Quaternion.Euler(0,180,0);visual.transform.localRotation=facing;visual.transform.localPosition=facing*visual.transform.localPosition;}
        float sign=arm?1:-1;
        Box(owner.transform,"Seat",new Vector3(0,.46f,0),new Vector3(arm?.70f:.45f,.13f,arm?.65f:.42f),arm?"das Sitzpolster":"die Sitzfläche");
        Box(owner.transform,"Back",new Vector3(0,arm?.69f:.76f,sign*(arm?.30f:.21f)),new Vector3(arm?.72f:.44f,arm?.43f:.45f,.075f),"die Rückenlehne");
        if(office){
            Box(owner.transform,"ChairBase",new Vector3(0,.22f,0),new Vector3(.14f,.42f,.14f));
            for(int i=0;i<5;i++){float angle=i*Mathf.PI*2/5;Box(owner.transform,"Caster",new Vector3(Mathf.Cos(angle)*.25f,.055f,Mathf.Sin(angle)*.25f),new Vector3(.075f,.10f,.075f),"die Rolle");}
        } else foreach(float x in new[]{-.18f,.18f})foreach(float z in new[]{-.18f,.18f})Box(owner.transform,"ChairLeg",new Vector3(x,.20f,z),new Vector3(.055f,.40f,.055f),"das Stuhlbein");
        if(arm||office)foreach(float x in new[]{-.29f,.29f})Box(owner.transform,"Armrest",new Vector3(x,.61f,0),new Vector3(.10f,.15f,.46f),"die Armlehne");
        Anchor(owner,new Vector3(0,.60f,-sign*.17f));
    }
    public static void ApplyBed(string room)
    {
        var bed=Required(room+"_Bed");Vector3 at=bed.transform.position;Quaternion rotation=bed.transform.rotation;
        var material=Asset<Material>("Materials/Bed.mat");Vector3 scale=new Vector3(1.65f/2.02f,1f,2.14f/2.10f);
        foreach(string part in new[]{"Frame","Mattress","Pillow","Duvet","Sheet"}){
            string target=room+"_"+(part=="Frame"?"Bed":part);var owner=GameObject.Find(target);
            if(owner==null){if(part=="Sheet"&&room=="Bedroom2")continue;throw new InvalidOperationException(target);}
            Clear(owner);owner.transform.SetPositionAndRotation(at,rotation);
            Mesh mesh=Asset<Mesh>("Meshes/Bed-"+part+".asset");
            var visual=Geometry(owner.transform,"Imported"+part,mesh,material,part=="Frame"?"der Bettrahmen":null);visual.transform.localScale=scale;
            // Bedroom 2 has no separate sheet objective; its sheet stays with its mattress.
            if(part=="Mattress"&&room=="Bedroom2"){var sheet=Geometry(owner.transform,"ImportedSheet",Asset<Mesh>("Meshes/Bed-Sheet.asset"),material);sheet.transform.localScale=scale;}
            if(part=="Frame") foreach(float x in new[]{-.72f,.72f})foreach(float z in new[]{-.93f,.93f})
                Box(owner.transform,"BedFoot",new Vector3(x,.13f,z),new Vector3(.10f,.26f,.10f),"der Bettfuß");
            Bounds bounds=mesh.bounds;Vector3 point=Vector3.Scale(bounds.center,scale);
            if(part=="Sheet"){point.x=bounds.max.x*scale.x-.02f;point.z=bounds.max.z*scale.z-.04f;}
            if(part=="Mattress")point.x=bounds.max.x*scale.x;
            Anchor(owner,point);
        }
    }
    public static void ApplyToilet(GameObject toilet,GameObject cistern)
    {
        var root=toilet.transform.parent.gameObject;
        if(root.GetComponent<ImportedHomeActions>()==null)root.AddComponent<ImportedHomeActions>();
        Clear(toilet);Clear(cistern);
        var visual=Instantiate("Toilet.prefab",toilet.transform);visual.name="ImportedToilet";
        var tank=visual.transform.Find("CisternBody");var tankCover=visual.transform.Find("TankCover");
        tank.SetParent(cistern.transform,true);tankCover.SetParent(cistern.transform,true);
        foreach(var filter in visual.GetComponentsInChildren<MeshFilter>()){
            if(filter.name=="Water"||filter.name=="FlushHandle")continue;
            var collider=filter.gameObject.GetComponent<MeshCollider>();if(collider==null)collider=filter.gameObject.AddComponent<MeshCollider>();collider.sharedMesh=filter.sharedMesh;
            if(filter.name=="ToiletBase")SetName(filter.gameObject.AddComponent<VocabularyPart>(),"die Toilettenschüssel");
            if(filter.name=="ToiletSeat")SetName(filter.gameObject.AddComponent<VocabularyPart>(),"der Toilettensitz");
        }
        foreach(var filter in cistern.GetComponentsInChildren<MeshFilter>()){var collider=filter.gameObject.AddComponent<MeshCollider>();collider.sharedMesh=filter.sharedMesh;}
        var handle=visual.transform.Find("FlushHandle");var handleBounds=handle.GetComponent<Renderer>().bounds;
        var button=Box(cistern.transform,"FlushButton",cistern.transform.InverseTransformPoint(handleBounds.center),handleBounds.size+Vector3.one*.015f,"der Spülhebel");
        var cover=visual.transform.Find("ToiletSeatCover");var lid=new GameObject("ToiletLid").transform;lid.SetParent(toilet.transform,false);lid.position=cover.position;lid.rotation=cover.rotation;
        cover.SetParent(lid,true);SetName(cover.gameObject.AddComponent<VocabularyPart>(),"der Toilettendeckel");
        Anchor(toilet,toilet.transform.InverseTransformPoint(visual.transform.Find("ToiletSeat").GetComponent<Renderer>().bounds.center));
        Anchor(cistern,cistern.transform.InverseTransformPoint(tankCover.GetComponent<Renderer>().bounds.center));
    }
    static Mesh KitchenWaterSurface()
    {
        const string path=AssetsRoot+"/Meshes/SinkSurfaceRect.asset";
        var mesh=AssetDatabase.LoadAssetAtPath<Mesh>(path);if(mesh!=null)return mesh;
        var vertices=new System.Collections.Generic.List<Vector3>{Vector3.zero};
        var uv=new System.Collections.Generic.List<Vector2>{new Vector2(.5f,.5f)};
        var triangles=new System.Collections.Generic.List<int>();const float radius=.14f;
        for(int corner=0;corner<4;corner++)for(int step=0;step<=8;step++)
        {
            float angle=(corner*90+step*90f/8)*Mathf.Deg2Rad;
            var centre=new Vector2(corner==0||corner==3?.5f-radius:-.5f+radius,corner<2?.5f-radius:-.5f+radius);
            var point=centre+new Vector2(Mathf.Cos(angle),Mathf.Sin(angle))*radius;
            vertices.Add(new Vector3(point.x,0,point.y));uv.Add(point+Vector2.one*.5f);
        }
        for(int n=1;n<vertices.Count;n++)triangles.AddRange(new[]{0,n==vertices.Count-1?1:n+1,n});
        mesh=new Mesh{name="Rounded kitchen water surface"};mesh.SetVertices(vertices);mesh.SetUVs(0,uv);mesh.SetTriangles(triangles,0);mesh.RecalculateNormals();mesh.RecalculateBounds();AssetDatabase.CreateAsset(mesh,path);return mesh;
    }
    static void SetupWater(GameObject owner,Vector3 center,float width,float depth,float empty,float full,bool tapered,Vector3 drain)
    {
        var previous=owner.GetComponent<SinkWaterEffect>();if(previous!=null)UnityEngine.Object.DestroyImmediate(previous);
        var old=owner.transform.Find("SinkWaterVisuals");if(old!=null)UnityEngine.Object.DestroyImmediate(old.gameObject);
        var root=new GameObject("SinkWaterVisuals").transform;root.SetParent(owner.transform,false);root.position=new Vector3(center.x,empty,center.z);root.rotation=Quaternion.identity;
        var surface=new GameObject("WaterSurface",typeof(MeshFilter),typeof(MeshRenderer)).transform;surface.SetParent(root,false);
        surface.GetComponent<MeshFilter>().sharedMesh=tapered?Asset<Mesh>("Meshes/SinkSurface.asset"):KitchenWaterSurface();surface.GetComponent<Renderer>().sharedMaterial=Asset<Material>("Materials/SinkWater.mat");surface.localScale=new Vector3(width,1,depth);
        var effect=owner.AddComponent<SinkWaterEffect>();var data=new SerializedObject(effect);
        var sound=root.gameObject.AddComponent<AudioSource>();
        sound.clip=AssetDatabase.LoadAssetAtPath<AudioClip>("Assets/Audio/SinkTap.mp3");
        sound.playOnAwake=false;sound.loop=true;sound.spatialBlend=1;sound.volume=.3f;
        sound.rolloffMode=AudioRolloffMode.Logarithmic;sound.minDistance=.65f;sound.maxDistance=7;
        sound.dopplerLevel=0;
        data.FindProperty("runningSound").objectReferenceValue=sound;
        data.FindProperty("surface").objectReferenceValue=surface;
        data.FindProperty("taperedBowl").boolValue=tapered;data.FindProperty("drainPosition").vector3Value=root.InverseTransformPoint(drain);
        data.FindProperty("emptyHeight").floatValue=0;data.FindProperty("fullHeight").floatValue=full-empty;
        data.ApplyModifiedPropertiesWithoutUndo();
    }
    public static void ApplyWater()
    {
        const string audioPath="Assets/Audio/SinkTap.mp3";
        var importer=(AudioImporter)AssetImporter.GetAtPath(audioPath);
        var settings=importer.defaultSampleSettings;
        if(settings.loadType!=AudioClipLoadType.CompressedInMemory || settings.quality!=.35f || !importer.forceToMono)
        {
            settings.loadType=AudioClipLoadType.CompressedInMemory;settings.compressionFormat=AudioCompressionFormat.Vorbis;
            settings.quality=.35f;settings.sampleRateSetting=AudioSampleRateSetting.OverrideSampleRate;settings.sampleRateOverride=24000;
            settings.preloadAudioData=false;importer.defaultSampleSettings=settings;importer.forceToMono=true;importer.SaveAndReimport();
        }
        var waterMaterial=Asset<Material>("Materials/SinkWater.mat");
        waterMaterial.shader=Shader.Find("DeutschRoom/Basin Water");waterMaterial.SetColor("_Tint",new Color(.24f,.48f,.56f,.16f));EditorUtility.SetDirty(waterMaterial);
        var faucet=UnityEngine.Object.FindAnyObjectByType<Faucet>();var bottom=Required("Spuele_BasinBottom").GetComponent<Renderer>().bounds;
        var rim=Required("Spuele_Rim").GetComponent<Renderer>().bounds;
        var kitchenDrain=Required("Spuele_Drain").GetComponent<Renderer>().bounds;
        SetupWater(faucet.gameObject,bottom.center,bottom.size.x*.97f,bottom.size.z*.97f,Mathf.Max(bottom.max.y,kitchenDrain.max.y)+.002f,rim.max.y-.035f,false,kitchenDrain.center);
        SetupWater(Required("Bath_BasinTap"),new Vector3(6.15f,.849f,-11.52f),.76f,.49f,.849f,.94f,true,Required("BasinDrain").GetComponent<Renderer>().bounds.center);
    }
    public static void ApplySelection()
    {
        foreach(string room in new[]{"Bedroom1","Bedroom2"})ApplyBed(room);
        ApplyChair(Required("Bedroom2_OfficeChair"),"OfficeChair");ApplyChair(Required("Living_Armchair"),"Armchair");
        foreach(string name in new[]{"Stuhl_Chair_Front_Left","Stuhl_Chair_Front_Right","Stuhl_Chair_Back_Left","Stuhl_Chair_Back_Right"})ApplyChair(Required(name),"DiningChair");
        ApplyToilet(Required("Bath_Toilet"),Required("Bath_Cistern"));ApplyWater();
    }
    [MenuItem("Tools/DeutschRoom/Apply Selected Imported Home Models")]
    public static void Apply()
    {
        if(EditorApplication.isPlayingOrWillChangePlaymode)throw new InvalidOperationException("Leave Play Mode first.");
        EditorSceneManager.OpenScene("Assets/Scenes/SampleScene.unity");
        ApplySelection();
        EditorSceneManager.MarkSceneDirty(EditorSceneManager.GetActiveScene());EditorSceneManager.SaveScene(EditorSceneManager.GetActiveScene());AssetDatabase.SaveAssets();
    }
    public static void RunIsolated()
    {
        try{if(!File.Exists(Path.Combine(Application.dataPath,"../.cleanup-audit-project")))throw new InvalidOperationException("Use an isolated project.");Apply();Debug.Log("IMPORTED_HOME_APPLY_PASS");EditorApplication.Exit(0);}
        catch(Exception error){Debug.LogException(error);EditorApplication.Exit(1);}
    }
}
