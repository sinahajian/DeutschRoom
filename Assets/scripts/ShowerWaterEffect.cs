using UnityEngine;

// Presentation only: the existing shower device remains the lesson/action owner.
public sealed class ShowerWaterEffect : MonoBehaviour
{
    [SerializeField] private Transform pool;
    [SerializeField] private MeshFilter drops;
    private Mesh dropMesh;
    private readonly Vector3[] vertices = new Vector3[180 * 4];
    private float level, elapsed;
    private bool running;
    private MaterialPropertyBlock properties;
    public float Level => level;
    public void SetRunning(bool value) { running = value; enabled = running || level > 0; Refresh(); }
    void Awake()
    {
        properties = new MaterialPropertyBlock();
        dropMesh = new Mesh { name = "Shower spray droplets" }; dropMesh.MarkDynamic();
        drops.sharedMesh = dropMesh;
        Refresh(); enabled = false;
    }
    void Update() => Advance(Time.deltaTime);
    public void Advance(float delta)
    {
        elapsed += Mathf.Max(0, delta);
        level = Mathf.MoveTowards(level, running ? 1 : 0, Mathf.Max(0, delta) / (running ? 9f : 5f));
        Refresh();
        if (!running && level <= 0) enabled = false;
    }
    void Refresh()
    {
        if (pool == null || properties == null) return;
        pool.gameObject.SetActive(level > .001f);
        pool.localPosition = new Vector3(0, Mathf.Lerp(.107f, .155f, level), 0);
        float extent = Mathf.Lerp(.25f, 1, Mathf.Sqrt(level));
        pool.localScale = new Vector3(1.43f * extent, 1, 1.65f * extent);
        properties.SetFloat("_Fill", level); properties.SetFloat("_Running", running ? 1 : 0);
        properties.SetFloat("_Aspect", 1.43f / 1.65f);
        pool.GetComponent<Renderer>().SetPropertyBlock(properties);
        drops.gameObject.SetActive(running);
        if (!running) return;
        const int count = 180;
        var triangles = dropMesh.vertexCount == 0 ? new int[count * 6] : null;
        // Many short falling droplets spread from the head, not one solid line.
        for (int i = 0; i < count; i++)
        {
            float phase = Mathf.Repeat(i * .618034f + elapsed * 1.8f, 1);
            float angle = i * 2.399963f;
            float radius = Mathf.Sqrt(Mathf.Repeat(i * .754877f, 1)) * Mathf.Lerp(.085f, .24f, phase);
            Vector3 p = new Vector3(.05f + Mathf.Cos(angle) * radius, Mathf.Lerp(2.02f, .16f, phase), -.47f + Mathf.Sin(angle) * radius);
            Vector3 side = new Vector3(Mathf.Cos(angle), 0, Mathf.Sin(angle)) * .0025f;
            Vector3 length = Vector3.up * (.022f + phase * .026f);
            int v = i * 4, t = i * 6;
            vertices[v] = p - side; vertices[v+1] = p + side; vertices[v+2] = p - side + length; vertices[v+3] = p + side + length;
            if (triangles != null)
            {
                triangles[t] = v; triangles[t+1] = v+2; triangles[t+2] = v+1;
                triangles[t+3] = v+1; triangles[t+4] = v+2; triangles[t+5] = v+3;
            }
        }
        dropMesh.vertices = vertices; if (triangles != null) dropMesh.triangles = triangles; dropMesh.RecalculateBounds();
    }
    void OnDestroy() { if (dropMesh != null) Destroy(dropMesh); }
}
