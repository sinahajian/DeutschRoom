using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

// Match the actual decorative meshes without adding physics or blocking movement.
public sealed class GardenNaming : MonoBehaviour
{
    sealed class Shape
    {
        public MeshFilter filter;
        public Renderer renderer;
        public Vector3[] vertices;
        public int[] indices;
        public Bounds bounds;
        public GardenVocabulary owner;
    }
    private readonly List<Shape> shapes = new List<Shape>();
    private static GardenNaming current;
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void ResetCurrent() => current = null;
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    static void Register()
    {
        SceneManager.sceneLoaded -= Loaded;
        SceneManager.sceneLoaded += Loaded;
    }
    static void Loaded(Scene scene, LoadSceneMode mode) => Install();
    public static void Install()
    {
        var root=SceneBindings.Find(SceneBindings.WindowGarden);
        if(root==null)return;
        current=root.GetComponent<GardenNaming>();
        if(current==null)current=root.AddComponent<GardenNaming>();
        if(current.shapes.Count==0)current.Build();
    }
    static string Word(string name)
    {
        if(name.StartsWith("Baum_"))return "der Baum";
        if(name.StartsWith("Gras_"))return "das Gras";
        if(name.StartsWith("Strauch_"))return "der Strauch";
        if(name.StartsWith("Blume_"))return "die Blume";
        if(name.StartsWith("Gartenweg_"))return "der Gartenweg";
        if(name.StartsWith("Gartenbank_"))return "die Gartenbank";
        if(name.StartsWith("Huegel_"))return "der Hügel";
        if(name.StartsWith("Stein_"))return "der Stein";
        return null;
    }
    void Build()
    {
        var filters=GetComponentsInChildren<MeshFilter>();
        foreach(var filter in filters)
        {
            var renderer=filter.GetComponent<Renderer>();string word=Word(filter.name);
            if(renderer==null || filter.sharedMesh==null || word==null)continue;
            Transform owner=filter.transform;
            string group=filter.name=="Baum_Canopy" ? "Baum_Trunk" : filter.name=="Blume_Stem" ? "Blume_Flower" : filter.name.StartsWith("Gartenbank_") ? "Gartenbank_Seat" : null;
            if(group!=null)
            {
                float nearest=float.PositiveInfinity;
                foreach(var candidate in filters)
                {
                    if(candidate.name!=group)continue;
                    Vector3 delta=candidate.transform.position-filter.transform.position;delta.y=0;
                    if(delta.sqrMagnitude<nearest){nearest=delta.sqrMagnitude;owner=candidate.transform;}
                }
            }
            var target=owner.GetComponent<GardenVocabulary>();
            if(target==null)target=owner.gameObject.AddComponent<GardenVocabulary>();
            target.Configure(word);
            var mesh=filter.sharedMesh;
            shapes.Add(new Shape{filter=filter,renderer=renderer,vertices=mesh.vertices,indices=mesh.triangles,bounds=mesh.bounds,owner=target});
        }
    }
    public static bool IsWindowPane(Collider collider)
    {
        if(collider==null)return false;
        return collider.name=="Window_Glass" || collider.name.EndsWith("WindowGlass");
    }
    public static bool TryFind(Ray ray,float distance,out GardenVocabulary target)
    {
        target=null;
        if(current==null)return false;
        float closest=distance;
        foreach(var shape in current.shapes)
        {
            if(shape.filter==null || !shape.renderer.enabled || !shape.filter.gameObject.activeInHierarchy)continue;
            Transform t=shape.filter.transform;
            Vector3 origin=t.InverseTransformPoint(ray.origin),direction=t.InverseTransformVector(ray.direction).normalized;
            var localRay=new Ray(origin,direction);
            if(!shape.bounds.IntersectRay(localRay,out _))continue;
            for(int i=0;i<shape.indices.Length;i+=3)
            {
                Vector3 a=shape.vertices[shape.indices[i]],b=shape.vertices[shape.indices[i+1]],c=shape.vertices[shape.indices[i+2]];
                Vector3 edge=b-a,other=c-a,p=Vector3.Cross(direction,other);
                float determinant=Vector3.Dot(edge,p);
                if(Mathf.Abs(determinant)<.000001f)continue;
                float inverse=1/determinant;Vector3 offset=origin-a;
                float u=Vector3.Dot(offset,p)*inverse;if(u<0 || u>1)continue;
                Vector3 q=Vector3.Cross(offset,edge);float v=Vector3.Dot(direction,q)*inverse;
                if(v<0 || u+v>1)continue;
                float along=Vector3.Dot(other,q)*inverse;if(along<0)continue;
                float worldDistance=Vector3.Distance(ray.origin,t.TransformPoint(origin+direction*along));
                if(worldDistance<closest){closest=worldDistance;target=shape.owner;}
            }
        }
        return target!=null;
    }
    void OnDestroy(){if(current==this)current=null;}
}
