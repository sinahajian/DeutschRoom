using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

// Authored presentation only. The original interaction owners and collider trees survive.
public static class FoodAndApartmentRefresh
{
    const string Art = "Assets/Art/FoodRefresh";
    const string Visual = "FoodAndApartmentVisual";
    const string Kit = "Assets/Brick Project Studio/Apartment Kit/_Prefabs/";
    static Material white, blue, orange, yellow, silver, green, red;
    static Transform root;

    [MenuItem("Tools/DeutschRoom/Refresh Food and Selected Apartment Models")]
    public static void Apply()
    {
        EditorSceneManager.OpenScene("Assets/Scenes/SampleScene.unity");
        var before = Snapshot();
        Directory.CreateDirectory(Art); AssetDatabase.Refresh();
        white = Mat("PorcelainWhite", new Color(.97f,.96f,.9f));
        blue = Mat("DairyBlue", new Color(.025f,.23f,.58f));
        orange = Mat("OrangeJuice", new Color(1,.38f,.025f));
        yellow = Mat("Butter", new Color(1,.79f,.25f));
        silver = Mat("BrushedMetal", new Color(.72f,.79f,.83f), .7f, .52f);
        green = Mat("LeafGreen", new Color(.13f,.36f,.04f));
        red = Mat("BerryJam", new Color(.48f,.025f,.055f));
        Imported("Contents_Milk", "Assets/Carton of Milk 4K PBR/Prefab/Milk.prefab", new Vector3(.125f,.265f,.12f));
        Begin("Contents_Juice");
        Box("Orange carton", new Vector3(0,.115f,0), new Vector3(.12f,.23f,.115f), orange);
        Box("Folded top", new Vector3(0,.243f,0), new Vector3(.12f,.026f,.055f), white);
        Cylinder("Cap",new Vector3(.029f,.263f,0),.029f,.013f,green);
        Label("ORANGEN\nSAFT",new Vector3(0,.15f,-.058f),.022f,white);
        Sphere("Orange illustration",new Vector3(0,.067f,-.059f),new Vector3(.064f,.064f,.008f),yellow);
        Sphere("Orange leaf",new Vector3(.018f,.099f,-.062f),new Vector3(.034f,.012f,.006f),green);
        // The carton stands on the top fridge shelf (about 18 cm below the fridge ceiling).
        root.localScale=Vector3.one*KitchenContentBuilder.JuiceScale;
        Begin("Contents_Yogurt");
        Lathe("Tapered yogurt pot", new[]{new Vector2(0,0),new Vector2(.041f,0),new Vector2(.057f,.105f),new Vector2(0,.105f)},white);
        Cylinder("Foil lid",new Vector3(0,.108f,0),.12f,.006f,blue);
        Box("Peel tab",new Vector3(.059f,.108f,0),new Vector3(.026f,.004f,.02f),silver);
        Lathe("Printed blue band",new[]{new Vector2(.047f,.033f),new Vector2(.054f,.077f)},blue);
        Label("JOGHURT",new Vector3(0,.057f,-.053f),.0105f,white);
        Begin("Contents_Butter");
        Box("Opened foil wrapper",new Vector3(0,.009f,0),new Vector3(.20f,.008f,.13f),silver);
        Box("Butter block",new Vector3(0,.034f,0),new Vector3(.155f,.05f,.095f),yellow);
        Box("Paper sleeve",new Vector3(.048f,.036f,0),new Vector3(.062f,.055f,.101f),white);
        Label("BUTTER",new Vector3(.047f,.038f,-.052f),.010f,blue);
        Begin("Contents_Cheese"); Cheese();
        Begin("Contents_Jam");
        Cylinder("Berry preserve jar",new Vector3(0,.075f,0),.105f,.15f,red);
        Cylinder("Metal screw lid",new Vector3(0,.157f,0),.114f,.016f,silver);
        Box("Jam paper label",new Vector3(0,.08f,-.052f),new Vector3(.085f,.066f,.003f),white);
        Label("BEEREN\nMARMELADE",new Vector3(0,.085f,-.055f),.010f,red);
        for(int i=0;i<3;i++) Sphere("Berry picture",new Vector3((i-1)*.017f,.057f,-.056f),new Vector3(.015f,.015f,.005f),red);
        Begin("Contents_Egg");
        Lathe("Egg shell",Enumerable.Range(0,25).Select(i=> { float a=i*Mathf.PI/24;return new Vector2(Mathf.Sin(a)*.030f*(1-.18f*Mathf.Cos(a)),.044f+Mathf.Cos(a)*.044f); }).Reverse().ToArray(),Mat("EggShell",new Color(.85f,.69f,.48f),0,.24f));
        Begin("Contents_Cucumber");
        Sphere("Long curved cucumber",new Vector3(0,.028f,0),new Vector3(.055f,.054f,.235f),green);
        for(int i=0;i<7;i++) { float a=i*Mathf.PI*2/7; Sphere("Lengthwise skin ridge",new Vector3(Mathf.Cos(a)*.024f,.028f+Mathf.Sin(a)*.023f,0),new Vector3(.004f,.004f,.197f),Mat("CucumberRidge",new Color(.22f,.43f,.065f))); }
        Begin("Contents_IceCream");
        Box("Ice cream tub",new Vector3(0,.047f,0),new Vector3(.20f,.094f,.14f),white);
        Box("Blue snap lid",new Vector3(0,.099f,0),new Vector3(.212f,.014f,.151f),blue);
        Box("Blue label",new Vector3(0,.05f,-.071f),new Vector3(.18f,.064f,.003f),blue);
        Label("VANILLE\nEIS",new Vector3(-.025f,.052f,-.074f),.016f,white);
        Sphere("Vanilla scoop illustration",new Vector3(.055f,.05f,-.076f),new Vector3(.047f,.047f,.006f),yellow);
        Begin("Contents_Colander"); Colander();
        // Static furniture only: articulated cabinets, appliances, lamps and doors retain their authored models.
        Imported("Living_Sofa",Kit+"Furniture/Living Room/Sofa_Apt_01.prefab");
        RestoreAuthored("Living_Armchair"); // This kit supplies sofas, not a suitable single-seat armchair.
        Imported("Living_CoffeeTable",Kit+"Furniture/Living Room/Table_Coffee_01.prefab");
        RestoreAuthored("Hall_Bench"); // The taller kit bench does not fit the existing shallow seat/part labels.
        foreach(string name in new[]{"Stuhl_Chair_Front_Left","Stuhl_Chair_Front_Right","Stuhl_Chair_Back_Left","Stuhl_Chair_Back_Right"})
            ImportedHomeBuilder.ApplyChair(GameObject.Find(name),"DiningChair");
        RefreshPantry();
        AssetDatabase.SaveAssets();
        if(before != Snapshot()) throw new InvalidOperationException("Interaction identities changed");
        EditorSceneManager.MarkSceneDirty(EditorSceneManager.GetActiveScene());
        EditorSceneManager.SaveScene(EditorSceneManager.GetActiveScene());
        Validate(); Capture();
        Debug.Log("FOOD_APARTMENT_REFRESH_PASS");
    }

    public static void CorrectAndRefreshPantry()
    {
        EditorSceneManager.OpenScene("Assets/Scenes/SampleScene.unity");
        var before=Snapshot();
        white=Mat("PorcelainWhite",new Color(.97f,.96f,.9f));
        blue=Mat("DairyBlue",new Color(.025f,.23f,.58f));
        green=Mat("LeafGreen",new Color(.13f,.36f,.04f));
        foreach(var text in UnityEngine.Object.FindObjectsByType<TextMesh>())
        {
            if(!text.name.StartsWith("Packaging "))continue;
            root=text.transform.parent;
            var pos=text.transform.localPosition;var value=text.text;
            var color=text.color;var size=text.characterSize*6.4f;
            UnityEngine.Object.DestroyImmediate(text.gameObject);
            Label(value,pos,size,white);
            root.GetComponentsInChildren<TextMesh>().Last().color=color;
        }
        foreach(string name in new[]{"Stuhl_Chair_Front_Left","Stuhl_Chair_Front_Right","Stuhl_Chair_Back_Left","Stuhl_Chair_Back_Right"})
            ImportedHomeBuilder.ApplyChair(GameObject.Find(name),"DiningChair");
        RefreshPantry();
        if(before!=Snapshot())throw new Exception("Interaction identities changed");
        AssetDatabase.SaveAssets();
        EditorSceneManager.SaveScene(EditorSceneManager.GetActiveScene());
        Validate();Capture();
        Debug.Log("PANTRY_CHAIR_DEPTH_REFRESH_PASS");
    }

    static void RefreshPantry()
    {
        RefreshPantryJars();
        RefreshPantryPackaging();
    }
    // Regenerates only the rice/pasta/coffee jar visuals into their existing mesh/material assets.
    internal static void RefreshPantryJars()
    {
        foreach(string id in new[]{"Rice","Pasta","Coffee"})
        {
            var item=GameObject.Find("Contents_"+id);
            var old=item.transform.Find("Pantry food visual");if(old!=null)UnityEngine.Object.DestroyImmediate(old.gameObject);
            var builder=item.AddComponent<PantryFoodVisuals>();builder.Build(item.name);
            var visual=item.transform.Find("Pantry food visual");
            foreach(var filter in visual.GetComponentsInChildren<MeshFilter>())
            {
                var mesh=filter.sharedMesh;string path=Art+"/Pantry-"+id+"-"+filter.name+".asset";
                var existing=AssetDatabase.LoadAssetAtPath<Mesh>(path);
                if(existing==null)AssetDatabase.CreateAsset(mesh,path);else {EditorUtility.CopySerialized(mesh,existing);filter.sharedMesh=existing;}
                var renderer=filter.GetComponent<MeshRenderer>();var mat=renderer.sharedMaterial;
                path=Art+"/Pantry-"+id+"-"+filter.name+".mat";
                var stored=AssetDatabase.LoadAssetAtPath<Material>(path);
                if(stored==null)AssetDatabase.CreateAsset(mat,path);else {EditorUtility.CopySerialized(mat,stored);renderer.sharedMaterial=stored;}
            }
            UnityEngine.Object.DestroyImmediate(builder);
        }
    }
    static void RefreshPantryPackaging()
    {
        foreach(string id in new[]{"Flour","Tea","Cereal","SugarBowl"})
        {
            Begin("Contents_"+id);
            var paper=Mat("Pantry"+id,id=="Tea"?new Color(.17f,.36f,.23f):id=="Cereal"?new Color(.75f,.30f,.065f):new Color(.9f,.83f,.65f));
            if(id=="SugarBowl")
            {
                Lathe("Ceramic sugar bowl",new[]{new Vector2(0,0),new Vector2(.045f,0),new Vector2(.065f,.035f),new Vector2(.059f,.105f),new Vector2(0,.105f)},white);
                Cylinder("Fitted lid",new Vector3(0,.109f,0),.125f,.012f,blue);
                Sphere("Lid knob",new Vector3(0,.123f,0),new Vector3(.026f,.022f,.026f),blue);
            }
            else
            {
                Box("Paper package",new Vector3(0,.105f,0),new Vector3(.12f,.21f,.09f),paper);
                Box("Folded seam",new Vector3(0,.213f,0),new Vector3(.115f,.012f,.02f),paper);
                Box("Cream label",new Vector3(0,.12f,-.046f),new Vector3(.105f,.095f,.002f),white);
                Label(id=="Flour"?"WEIZEN\nMEHL":id=="Tea"?"FEINER\nTEE":"KNUSPER\nMÜSLI",new Vector3(0,.123f,-.048f),.013f,blue);
                for(int i=0;i<5;i++)Sphere("Ingredient illustration",new Vector3((i-2)*.017f,.045f,-.047f),new Vector3(.009f,.024f,.003f),id=="Tea"?green:paper);
            }
        }
    }

    static string Snapshot() => string.Join("|",UnityEngine.Object.FindObjectsByType<KitchenInteractable>().Select(x=>x.name+":"+x.GetType().Name+":"+EditorJsonUtility.ToJson(x)+":"+x.transform.position+":"+x.transform.rotation).OrderBy(x=>x));
    static void RestoreAuthored(string name)
    {
        var item=GameObject.Find(name);
        var old=item.transform.Find(Visual);
        if(old!=null) UnityEngine.Object.DestroyImmediate(old.gameObject);
        foreach(var r in item.GetComponentsInChildren<Renderer>(true))r.enabled=true;
    }

    static Transform Begin(string name)
    {
        var item=GameObject.Find(name) ?? throw new Exception("Missing "+name);
        var old=item.transform.Find(Visual); if(old!=null) UnityEngine.Object.DestroyImmediate(old.gameObject);
        foreach(var r in item.GetComponentsInChildren<Renderer>(true)) r.enabled=false;
        root=new GameObject(Visual).transform; root.SetParent(item.transform,false); return root;
    }
    static Material Mat(string name,Color color,float metal=0,float smooth=.3f)
    {
        string path=Art+"/"+name+".mat";
        var m=AssetDatabase.LoadAssetAtPath<Material>(path);
        if(m==null) {m=new Material(Shader.Find("Universal Render Pipeline/Lit"));AssetDatabase.CreateAsset(m,path);}
        m.SetColor("_BaseColor",color);m.SetFloat("_Metallic",metal);m.SetFloat("_Smoothness",smooth); EditorUtility.SetDirty(m);return m;
    }
    static Transform Part(string name,PrimitiveType type,Vector3 position,Vector3 size,Material m)
    {
        var o=GameObject.CreatePrimitive(type);o.name=name;o.transform.SetParent(root,false);o.transform.localPosition=position;o.transform.localScale=size;
        UnityEngine.Object.DestroyImmediate(o.GetComponent<Collider>());o.GetComponent<Renderer>().sharedMaterial=m;return o.transform;
    }
    static Transform Box(string n,Vector3 p,Vector3 s,Material m)
    {
        var part=Part(n,PrimitiveType.Cube,p,s,m);
        part.GetComponent<MeshFilter>().sharedMesh=VisualPolishBuilder.FurnitureBox(s);
        return part;
    }
    static Transform Sphere(string n,Vector3 p,Vector3 s,Material m)=>Part(n,PrimitiveType.Sphere,p,s,m);
    static void Cylinder(string n,Vector3 p,float diameter,float h,Material m)=>Part(n,PrimitiveType.Cylinder,p,new Vector3(diameter,h/2,diameter),m);
    static void Label(string value,Vector3 p,float size,Material m)
    {
        var o=new GameObject("Packaging "+value,typeof(TextMesh));o.transform.SetParent(root,false);o.transform.localPosition=p;
        o.transform.localRotation=Quaternion.identity;
        var t=o.GetComponent<TextMesh>();t.text=value;t.font=Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");t.fontSize=64;t.characterSize=size/6.4f;t.anchor=TextAnchor.MiddleCenter;t.alignment=TextAlignment.Center;t.color=m.GetColor("_BaseColor");
        string path=Art+"/PackagingText.mat";
        var material=AssetDatabase.LoadAssetAtPath<Material>(path);
        if(material==null) { material=new Material(Shader.Find("DeutschRoom/Packaging Text")); AssetDatabase.CreateAsset(material,path); }
        material.mainTexture=t.font.material.mainTexture;
        o.GetComponent<MeshRenderer>().sharedMaterial=material;
    }
    static void Mesh(string n,List<Vector3> v,List<int> t,Material m)
    {
        string path=Art+"/"+root.parent.name+"-"+n+".asset";
        var mesh=AssetDatabase.LoadAssetAtPath<Mesh>(path);if(mesh==null){mesh=new Mesh();AssetDatabase.CreateAsset(mesh,path);}else mesh.Clear();
        mesh.SetVertices(v);mesh.SetTriangles(t,0);mesh.RecalculateNormals();mesh.RecalculateBounds();EditorUtility.SetDirty(mesh);
        var o=new GameObject(n,typeof(MeshFilter),typeof(MeshRenderer));o.transform.SetParent(root,false);o.GetComponent<MeshFilter>().sharedMesh=mesh;o.GetComponent<MeshRenderer>().sharedMaterial=m;
    }
    static void Quad(List<Vector3> v,List<int> t,Vector3 a,Vector3 b,Vector3 c,Vector3 d)
    {int k=v.Count;v.AddRange(new[]{a,b,c,d});t.AddRange(new[]{k,k+1,k+2,k,k+2,k+3});}
    static void Lathe(string n,Vector2[] p,Material m)
    {
        var v=new List<Vector3>();var t=new List<int>();
        for(int j=0;j<p.Length-1;j++)for(int i=0;i<64;i++){float a=i*Mathf.PI/32,b=(i+1)*Mathf.PI/32;
        Quad(v,t,new Vector3(p[j].x*Mathf.Cos(a),p[j].y,p[j].x*Mathf.Sin(a)),new Vector3(p[j+1].x*Mathf.Cos(a),p[j+1].y,p[j+1].x*Mathf.Sin(a)),new Vector3(p[j+1].x*Mathf.Cos(b),p[j+1].y,p[j+1].x*Mathf.Sin(b)),new Vector3(p[j].x*Mathf.Cos(b),p[j].y,p[j].x*Mathf.Sin(b)));}
        Mesh(n,v,t,m);
    }
    static void Cheese()
    {
        var v=new List<Vector3>();var t=new List<int>();
        Vector3 a=new Vector3(-.085f,.004f,-.065f),b=new Vector3(.085f,.004f,-.065f),c=new Vector3(-.085f,.004f,.065f),u=Vector3.up*.067f;
        Quad(v,t,a,c,b,b);Quad(v,t,a+u,b+u,c+u,c+u);Quad(v,t,a,b,b+u,a+u);Quad(v,t,b,c,c+u,b+u);Quad(v,t,c,a,a+u,c+u);t.Reverse();Mesh("Cheese wedge",v,t,yellow);
        var holes=Mat("Cheese holes",new Color(.67f,.38f,.04f));
        for(int i=0;i<3;i++) Sphere("Cheese eye",new Vector3(-.055f+i*.049f,.035f,-.066f),new Vector3(.019f,.017f,.003f),holes);
        for(int i=0;i<3;i++) Sphere("Top cheese eye",new Vector3(-.057f+i*.035f,.072f,-.03f),new Vector3(.018f,.002f,.017f),holes);
    }
    static Vector3 Bowl(float y,float a){float r=.043f+.087f*Mathf.Sin(y*Mathf.PI/2);return new Vector3(r*Mathf.Cos(a),.018f+y*.105f,r*Mathf.Sin(a));}
    static void Colander()
    {
        var v=new List<Vector3>();var t=new List<int>();
        // Actual open cells: narrow metal webs bound every hole; no opaque bowl underneath.
        for(int row=0;row<12;row++)for(int i=0;i<64;i++)
        {
            float y=row/12f,a=i*Mathf.PI/32,dy=1/12f,da=Mathf.PI/32;
            Quad(v,t,Bowl(y,a),Bowl(y+dy*.24f,a),Bowl(y+dy*.24f,a+da),Bowl(y,a+da));
            Quad(v,t,Bowl(y,a),Bowl(y+dy,a),Bowl(y+dy,a+da*.26f),Bowl(y,a+da*.26f));
        }
        var metal=Mat("ColanderMetal",new Color(.76f,.82f,.86f),.65f,.4f);metal.SetFloat("_Cull",0);Mesh("Perforated bowl",v,t,metal);
        Lathe("Rolled rim",new[]{new Vector2(.128f,.116f),new Vector2(.135f,.119f),new Vector2(.135f,.126f),new Vector2(.128f,.128f),new Vector2(.126f,.123f),new Vector2(.128f,.116f)},silver);
        Lathe("Foot ring",new[]{new Vector2(.043f,0),new Vector2(.047f,.018f),new Vector2(.039f,.018f),new Vector2(.038f,0),new Vector2(.043f,0)},silver);
        Cylinder("Perforation base",new Vector3(0,.019f,0),.085f,.003f,silver);
        foreach(float side in new[]{-1f,1f})
        {for(int j=0;j<20;j++){float a=j*Mathf.PI*2/20,b=(j+1)*Mathf.PI*2/20;Line("Loop handle",new Vector3(side*(.141f+.036f*Mathf.Cos(a)),.113f,.028f*Mathf.Sin(a)),new Vector3(side*(.141f+.036f*Mathf.Cos(b)),.113f,.028f*Mathf.Sin(b)),.004f,silver);}}
    }
    static void Line(string n,Vector3 a,Vector3 b,float r,Material m)
    {var p=Part(n,PrimitiveType.Cylinder,(a+b)/2,new Vector3(r*2,(b-a).magnitude/2,r*2),m);p.localRotation=Quaternion.FromToRotation(Vector3.up,b-a);}

    static Material Convert(Material source)
    {
        if(source==null)return white;
        if(source.shader.name.StartsWith("Universal Render Pipeline/"))return source;
        string path=Art+"/Imported-"+AssetDatabase.AssetPathToGUID(AssetDatabase.GetAssetPath(source))+".mat";
        var m=AssetDatabase.LoadAssetAtPath<Material>(path);if(m!=null)return m;
        m=new Material(Shader.Find("Universal Render Pipeline/Lit")){name=source.name+" URP"};
        m.SetColor("_BaseColor",source.HasProperty("_Color")?source.GetColor("_Color"):Color.white);
        if(source.HasProperty("_MainTex")){m.SetTexture("_BaseMap",source.GetTexture("_MainTex"));m.SetTextureScale("_BaseMap",source.GetTextureScale("_MainTex"));m.SetTextureOffset("_BaseMap",source.GetTextureOffset("_MainTex"));}
        m.SetFloat("_Smoothness",source.HasProperty("_Glossiness")?Mathf.Min(.65f,source.GetFloat("_Glossiness")):.3f);
        if(source.HasProperty("_BumpMap")&&source.GetTexture("_BumpMap")!=null){m.SetTexture("_BumpMap",source.GetTexture("_BumpMap"));m.EnableKeyword("_NORMALMAP");}
        if(source.HasProperty("_Metallic"))m.SetFloat("_Metallic",source.GetFloat("_Metallic"));
        AssetDatabase.CreateAsset(m,path);return m;
    }
    static void Imported(string target,string path,Vector3? dimensions=null)
    {
        var item=GameObject.Find(target)??throw new Exception(target);
        var prefab=AssetDatabase.LoadAssetAtPath<GameObject>(path)??throw new Exception(path);
        Bounds bounds=new Bounds();bool first=true;
        foreach(var mf in item.GetComponentsInChildren<MeshFilter>())
        {
            if(mf.transform.IsChildOf(item.transform.Find(Visual)))continue;
            Bounds b=mf.sharedMesh.bounds;for(int i=0;i<8;i++){var p=item.transform.InverseTransformPoint(mf.transform.TransformPoint(b.center+Vector3.Scale(b.extents,new Vector3((i&1)==0?-1:1,(i&2)==0?-1:1,(i&4)==0?-1:1))));if(first){bounds=new Bounds(p,Vector3.zero);first=false;}else bounds.Encapsulate(p);}
        }
        Begin(target);
        // Copy the visual hierarchy, then discard all imported behaviour/physics.
        var imported=UnityEngine.Object.Instantiate(prefab,root);imported.name="Imported model";
        foreach(var c in imported.GetComponentsInChildren<Component>(true))if(!(c is Transform)&&!(c is MeshFilter)&&!(c is MeshRenderer))UnityEngine.Object.DestroyImmediate(c);
        imported.transform.localPosition=Vector3.zero;imported.transform.localRotation=Quaternion.Euler(0,target=="Contents_Milk"||target=="Living_Sofa"?90:0,0);imported.transform.localScale=Vector3.one;
        Bounds src=new Bounds();first=true;
        foreach(var r in imported.GetComponentsInChildren<MeshRenderer>())
        {r.enabled=true;r.sharedMaterials=r.sharedMaterials.Select(Convert).ToArray();Bounds b=r.bounds;if(first){src=b;first=false;}else src.Encapsulate(b);}
        if(target.StartsWith("Stuhl_Chair_",StringComparison.Ordinal))
        {
            // Infer the imported backrest axis from the upper vertices, then match the
            // original chair whose backrest is at local -Z. Root/colliders stay intact.
            var points=imported.GetComponentsInChildren<MeshFilter>().SelectMany(f=>f.sharedMesh.vertices.Select(v=>root.InverseTransformPoint(f.transform.TransformPoint(v)))).ToArray();
            float low=points.Min(v=>v.y), high=points.Max(v=>v.y);
            Vector3 upper=Vector3.zero; int count=0;
            foreach(var point in points) if(point.y>Mathf.Lerp(low,high,.75f)) { upper+=point; count++; }
            var allBounds=new Bounds(points[0],Vector3.zero);foreach(var point in points)allBounds.Encapsulate(point);
            Vector3 back=upper/count-allBounds.center;back.y=0;
            imported.transform.localRotation=Quaternion.FromToRotation(back.normalized,Vector3.back)*imported.transform.localRotation;
        }
        Vector3 size=dimensions??bounds.size;
        // World bounds here are axis aligned because imported local rotation is identity; target can be rotated.
        // Recompute in visual-local space so dining chairs retain their existing facing.
        src=new Bounds();first=true;
        foreach(var f in imported.GetComponentsInChildren<MeshFilter>()) {var b=f.sharedMesh.bounds;for(int i=0;i<8;i++){var p=root.InverseTransformPoint(f.transform.TransformPoint(b.center+Vector3.Scale(b.extents,new Vector3((i&1)==0?-1:1,(i&2)==0?-1:1,(i&4)==0?-1:1))));if(first){src=new Bounds(p,Vector3.zero);first=false;}else src.Encapsulate(p);}}
        root.localScale=new Vector3(size.x/src.size.x,size.y/src.size.y,size.z/src.size.z);
        var center=dimensions.HasValue?new Vector3(0,size.y/2,0):bounds.center;
        imported.transform.localPosition=-src.center;
        root.localPosition=center;
    }
    public static void Validate()
    {
        if(UnityEngine.Object.FindObjectsByType<PickupItem>().Length!=53||UnityEngine.Object.FindObjectsByType<FixedLearningTarget>().Length!=79)throw new Exception("Population changed");
        foreach(var visual in UnityEngine.Object.FindObjectsByType<Transform>().Where(t=>t.name==Visual))
        {
            if(visual.GetComponentsInChildren<Collider>(true).Length!=0 || visual.GetComponentsInChildren<KitchenInteractable>(true).Length!=0)
                throw new Exception("Imported visual owns interaction: "+visual.parent.name);
            foreach(var r in visual.GetComponentsInChildren<MeshRenderer>())
                foreach(var m in r.sharedMaterials)
                    if(m==null || !m.shader.isSupported)throw new Exception("Unsupported material: "+r.name);
        }
        Debug.Log("FOOD_REFRESH_VALIDATION_PASS: 53 portable, 79 fixed; original interactions preserved.");
    }
    public static void Review()
    {
        EditorSceneManager.OpenScene("Assets/Scenes/SampleScene.unity");
        Validate();
        Capture();
    }

    public static void Capture()
    {
        var cam=new GameObject("Food review",typeof(Camera)).GetComponent<Camera>();cam.enabled=false;cam.nearClipPlane=.01f;cam.fieldOfView=38;
        var light=new GameObject("Review softbox",typeof(Light)).GetComponent<Light>();light.type=LightType.Directional;light.intensity=2;light.transform.rotation=Quaternion.Euler(45,-25,0);
        var rt=new RenderTexture(1200,900,24);rt.Create();
        foreach(string name in new[]{"Contents_Milk","Contents_Juice","Contents_Yogurt","Contents_Butter","Contents_Cheese","Contents_Jam","Contents_Egg","Contents_Cucumber","Contents_IceCream","Contents_Colander","Contents_Rice","Contents_Pasta","Contents_Coffee","Contents_Flour","Contents_Tea","Contents_Cereal","Contents_SugarBowl","Living_Sofa","Living_CoffeeTable","Stuhl_Chair_Front_Left"})
        {
            var item=GameObject.Find(name);var copy=UnityEngine.Object.Instantiate((item.transform.Find(Visual)??item.transform.Find("Pantry food visual")).gameObject);copy.transform.position=new Vector3(40,4,40);copy.transform.rotation=Quaternion.identity;
            var bounds=new Bounds();bool first=true;foreach(var r in copy.GetComponentsInChildren<Renderer>()){if(first){bounds=r.bounds;first=false;}else bounds.Encapsulate(r.bounds);}
            float distance=bounds.size.magnitude*1.65f;
            cam.transform.position=bounds.center+new Vector3(.5f,.4f,-1).normalized*distance;cam.transform.LookAt(bounds.center);cam.clearFlags=CameraClearFlags.SolidColor;cam.backgroundColor=new Color(.14f,.17f,.20f);
            RenderPipeline.SubmitRenderRequest(cam,new UniversalRenderPipeline.SingleCameraRequest{destination=rt});var prev=RenderTexture.active;RenderTexture.active=rt;
            var tex=new Texture2D(rt.width,rt.height,TextureFormat.RGB24,false);tex.ReadPixels(new Rect(0,0,rt.width,rt.height),0,0);tex.Apply();File.WriteAllBytes("Documentation/VisualReview/refresh-"+name+".png",tex.EncodeToPNG());RenderTexture.active=prev;UnityEngine.Object.DestroyImmediate(tex);UnityEngine.Object.DestroyImmediate(copy);
        }
        var copies=new List<GameObject>();
        Vector3 offset=new Vector3(40,4,40)-GameObject.Find("Table").transform.position;
        foreach(string name in new[]{"Table","Stuhl_Chair_Front_Left","Stuhl_Chair_Front_Right","Stuhl_Chair_Back_Left","Stuhl_Chair_Back_Right"})
        {
            var source=GameObject.Find(name);var copy=UnityEngine.Object.Instantiate(source);
            copy.transform.SetParent(null,true);copy.transform.position=source.transform.position+offset;copies.Add(copy);
        }
        var center=new Vector3(40,4.55f,40);
        cam.transform.position=center+new Vector3(2.2f,2.4f,-3.1f);cam.transform.LookAt(center);
        RenderPipeline.SubmitRenderRequest(cam,new UniversalRenderPipeline.SingleCameraRequest{destination=rt});
        var previous=RenderTexture.active;RenderTexture.active=rt;
        var overview=new Texture2D(rt.width,rt.height,TextureFormat.RGB24,false);
        overview.ReadPixels(new Rect(0,0,rt.width,rt.height),0,0);overview.Apply();
        File.WriteAllBytes("Documentation/VisualReview/refresh-dining-overview.png",overview.EncodeToPNG());
        RenderTexture.active=previous;UnityEngine.Object.DestroyImmediate(overview);
        foreach(var copy in copies)UnityEngine.Object.DestroyImmediate(copy);
        rt.Release();UnityEngine.Object.DestroyImmediate(rt);UnityEngine.Object.DestroyImmediate(cam.gameObject);UnityEngine.Object.DestroyImmediate(light.gameObject);
    }
}
