using System;
using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

public static class PersonalDetailsBuilder
{
    public const string Root = "Assets/Art/PersonalDetails/";

    static Material Print(string name, string texture)
    {
        var importer = AssetImporter.GetAtPath(Root + texture) as TextureImporter;
        if (importer != null && (importer.maxTextureSize != 1024 || importer.npotScale != TextureImporterNPOTScale.ToNearest))
        {
            importer.maxTextureSize = 1024;
            importer.npotScale = TextureImporterNPOTScale.ToNearest;
            importer.SaveAndReimport();
        }
        string path = Root + name + ".mat";
        var material = AssetDatabase.LoadAssetAtPath<Material>(path);
        if (material == null)
        {
            material = new Material(Shader.Find("Universal Render Pipeline/Lit"));
            AssetDatabase.CreateAsset(material, path);
        }
        material.SetColor("_BaseColor", Color.white);
        material.SetTexture("_BaseMap", AssetDatabase.LoadAssetAtPath<Texture2D>(Root + texture));
        material.SetTextureScale("_BaseMap", Vector2.one);
        material.SetTextureOffset("_BaseMap", Vector2.zero);
        material.SetFloat("_Smoothness", .15f);
        material.SetFloat("_Cull", 0);
        EditorUtility.SetDirty(material);
        return material;
    }

    public static void BedroomPicture()
    {
        var source = GameObject.Find("Living_Picture");
        var bedroom = GameObject.Find("BedroomFurnishings");
        if (source == null || bedroom == null) throw new InvalidOperationException("Missing picture or bedroom root.");
        var old = bedroom.transform.Find("Bedroom2_SiosepolPicture");
        if (old != null) UnityEngine.Object.DestroyImmediate(old.gameObject);
        var picture = UnityEngine.Object.Instantiate(source, bedroom.transform);
        picture.name = "Bedroom2_SiosepolPicture";
        picture.transform.position = new Vector3(6.1f, 1.95f, -5.12f);
        foreach (var component in picture.GetComponentsInChildren<Component>(true))
            if (!(component is Transform) && !(component is MeshFilter) && !(component is Renderer))
                UnityEngine.Object.DestroyImmediate(component);
        var landscape = picture.transform.Find("Landscape");
        UnityEngine.Object.DestroyImmediate(landscape.gameObject);
        var print = GameObject.CreatePrimitive(PrimitiveType.Quad);
        print.name = "Si-o-se-Pol";
        print.transform.SetParent(picture.transform, false);
        print.transform.localPosition = new Vector3(0, 0, -.021f);
        // The entire supplied photograph fits inside the existing wooden frame.
        var material = Print("SiosepolPrint", "Si-o-se-Pol.jpg");
        var photoImporter = (TextureImporter)AssetImporter.GetAtPath(Root + "Si-o-se-Pol.jpg");
        photoImporter.GetSourceTextureWidthAndHeight(out int sourceWidth, out int sourceHeight);
        float width = Mathf.Min(1.14f, .56f * sourceWidth / sourceHeight);
        print.transform.localScale = new Vector3(width, width * sourceHeight / sourceWidth, 1);
        UnityEngine.Object.DestroyImmediate(print.GetComponent<Collider>());
        print.GetComponent<Renderer>().sharedMaterial = material;
    }

    public static void Book(Transform book)
    {
        var decoration = book.Find("CoverDecoration");
        if (decoration != null) UnityEngine.Object.DestroyImmediate(decoration.gameObject);
        var old = book.Find("PrintedCover");
        if (old != null) UnityEngine.Object.DestroyImmediate(old.gameObject);
        var print = GameObject.CreatePrimitive(PrimitiveType.Quad);
        print.name = "PrintedCover";
        print.transform.SetParent(book, false);
        print.transform.localPosition = new Vector3(0, .029f, 0);
        print.transform.localRotation = Quaternion.Euler(90, 0, 0);
        print.transform.localScale = new Vector3(.207f, .285f, 1);
        UnityEngine.Object.DestroyImmediate(print.GetComponent<Collider>());
        print.GetComponent<Renderer>().sharedMaterial = Print("GameDevelopmentCover", "GameDevelopmentCover.png");
    }

    public static void LivingPicture()
    {
        var picture = GameObject.Find("Living_Picture");
        if (picture == null) throw new InvalidOperationException("Missing living-room picture.");
        var panel = picture.transform.Find("Landscape");
        var material = Print("ShirazUniversity", "ShirazUniversity.jpg");
        var importer = (TextureImporter)AssetImporter.GetAtPath(Root + "ShirazUniversity.jpg");
        importer.GetSourceTextureWidthAndHeight(out int width, out int height);
        float displayWidth = Mathf.Min(1.14f, .56f * width / height);
        panel.localPosition = new Vector3(0, 0, -.021f);
        panel.localScale = new Vector3(displayWidth, displayWidth * height / width, .008f);
        var quad = GameObject.CreatePrimitive(PrimitiveType.Quad);
        panel.GetComponent<MeshFilter>().sharedMesh = quad.GetComponent<MeshFilter>().sharedMesh;
        UnityEngine.Object.DestroyImmediate(quad);
        panel.GetComponent<Renderer>().sharedMaterial = material;
    }

    public static void AdditionalPictures()
    {
        var root = GameObject.Find("PersonalPictures");
        if (root == null) root = new GameObject("PersonalPictures");
        Picture(root.transform, "Bedroom1_ShazdehPicture", "ShazdehGarden", new Vector3(-2.9f, 2f, -15.86f), 180);
        Picture(root.transform, "Hall_FerdowsiPicture", "Ferdowsi", new Vector3(3.67f, 1.95f, -6.55f), 90);
    }

    static void Picture(Transform root, string name, string image, Vector3 position, float yaw)
    {
        var old = root.Find(name);
        if (old != null) UnityEngine.Object.DestroyImmediate(old.gameObject);
        var picture = new GameObject(name).transform;
        picture.SetParent(root, false);
        picture.SetPositionAndRotation(position, Quaternion.Euler(0, yaw, 0));
        var label = picture.gameObject.AddComponent<VocabularyObject>();
        var data = new SerializedObject(label);
        data.FindProperty("displayName").stringValue = "das Bild";
        data.ApplyModifiedPropertiesWithoutUndo();
        var material = Print(image, image + ".jpg");
        var importer = (TextureImporter)AssetImporter.GetAtPath(Root + image + ".jpg");
        importer.GetSourceTextureWidthAndHeight(out int width, out int height);
        float photoHeight = .7f, photoWidth = photoHeight * width / height;
        var frameMaterial = AssetDatabase.LoadAssetAtPath<Material>("Assets/Art/VisualPolish/Oak.mat");
        Box(picture, "Backing", Vector3.zero, new Vector3(photoWidth + .08f, photoHeight + .08f, .025f), frameMaterial);
        foreach (float side in new[] { -1f, 1f })
        {
            Box(picture, "Frame", new Vector3(side * (photoWidth / 2 + .02f), 0, -.02f), new Vector3(.04f, photoHeight + .08f, .04f), frameMaterial);
            Box(picture, "Frame", new Vector3(0, side * (photoHeight / 2 + .02f), -.02f), new Vector3(photoWidth, .04f, .04f), frameMaterial);
        }
        var print = GameObject.CreatePrimitive(PrimitiveType.Quad);
        print.name = "Photograph";
        print.transform.SetParent(picture, false);
        print.transform.localPosition = new Vector3(0, 0, -.025f);
        print.transform.localScale = new Vector3(photoWidth, photoHeight, 1);
        UnityEngine.Object.DestroyImmediate(print.GetComponent<Collider>());
        print.GetComponent<Renderer>().sharedMaterial = material;
        var collider = picture.gameObject.AddComponent<BoxCollider>();
        collider.center = new Vector3(0, 0, -.02f);
        collider.size = new Vector3(photoWidth + .08f, photoHeight + .08f, .045f);
        collider.excludeLayers = ~0;
        collider.layerOverridePriority = 1;
    }

    static void Box(Transform root, string name, Vector3 position, Vector3 size, Material material)
    {
        var box = GameObject.CreatePrimitive(PrimitiveType.Cube);
        box.name = name;
        box.transform.SetParent(root, false);
        box.transform.localPosition = position;
        box.transform.localScale = size;
        box.GetComponent<Renderer>().sharedMaterial = material;
        UnityEngine.Object.DestroyImmediate(box.GetComponent<Collider>());
    }

    [MenuItem("Tools/DeutschRoom/Apply Personal Details")]
    public static void Apply()
    {
        var book = GameObject.Find("Bedroom2_Book");
        if (book == null) throw new InvalidOperationException("Missing bedroom desk book.");
        Book(book.transform);
        BedroomPicture();
        LivingPicture();
        AdditionalPictures();
        EditorSceneManager.MarkSceneDirty(book.scene);
        AssetDatabase.SaveAssets();
    }

    public static void RunIsolated()
    {
        if (!File.Exists(Path.Combine(Application.dataPath, "../.cleanup-audit-project")))
            throw new InvalidOperationException("Use an isolated authoring project.");
        EditorSceneManager.OpenScene("Assets/Scenes/SampleScene.unity");
        Apply();
        EditorSceneManager.SaveOpenScenes();
        Debug.Log("PERSONAL_DETAILS_PASS");
        EditorApplication.Exit(0);
    }
}
