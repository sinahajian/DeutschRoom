using System;
using System.IO;
using System.Security.Cryptography;
using UnityEditor;
using UnityEngine;

// Deterministic packaging variants of the original artwork. No new design,
// GPU render texture, external image service or platform-specific SDK required.
internal static class DeutschRoomIconAssets
{
    private const string Folder = "Assets/Art/Branding/Generated";
    private static readonly Color32 Navy = new Color32(15, 47, 64, 255);
    private static string sourceHash;
    private static Color32[] pixels;
    private static int sourceWidth, sourceHeight;

    public static Texture2D Background() => Canvas("background", 16, 16, 0, Navy);
    public static Texture2D Transparent() => Canvas("transparent", 16, 16, 0, new Color32(0, 0, 0, 0));
    public static Texture2D AdaptiveForeground() => Canvas("adaptive-foreground", 432, 432, .62f, new Color32(0, 0, 0, 0));
    public static Texture2D WebIcon() => Canvas("web-icon", 256, 256, 1, Navy);
    public static Texture2D Wide(int width, int height)
    {
        // Store one variant per aspect ratio; Unity exports required resolutions.
        int divisor = Gcd(width, height), x = width / divisor, y = height / divisor;
        int canvasWidth = width >= height ? 1280 : Math.Max(1, Mathf.RoundToInt(1280f * width / height));
        int canvasHeight = height >= width ? 1280 : Math.Max(1, Mathf.RoundToInt(1280f * height / width));
        return Canvas("wide-" + x + "x" + y, canvasWidth, canvasHeight, .9f, Navy);
    }
    private static int Gcd(int a, int b) { while (b != 0) { int next = a % b; a = b; b = next; } return a; }

    private static Texture2D Canvas(string name, int width, int height, float occupancy, Color32 background)
    {
        byte[] source = File.ReadAllBytes(DeutschRoomApplicationIcon.IconPath);
        string hash;
        using (var sha = SHA256.Create()) hash = BitConverter.ToString(sha.ComputeHash(source)).Replace("-", "");
        Directory.CreateDirectory(Folder);
        string path = Folder + "/" + name + ".png", stamp = Folder + "/" + name + ".stamp.txt";
        string revision = "v1:" + hash + ":" + width + ":" + height;
        if (!File.Exists(path) || !File.Exists(stamp) || File.ReadAllText(stamp) != revision)
        {
            if (sourceHash != hash)
            {
                var decoded = new Texture2D(2, 2, TextureFormat.RGBA32, false);
                try
                {
                    if (!ImageConversion.LoadImage(decoded, source)) throw new InvalidOperationException("Cannot decode the DeutschRoom icon.");
                    sourceWidth = decoded.width; sourceHeight = decoded.height;
                    pixels = decoded.GetPixels32(); sourceHash = hash;
                }
                finally { UnityEngine.Object.DestroyImmediate(decoded); }
            }
            var result = new Color32[width * height];
            for (int i = 0; i < result.Length; i++) result[i] = background;
            if (occupancy > 0)
            {
                float scale = Math.Min(width / (float)sourceWidth, height / (float)sourceHeight) * occupancy;
                float drawWidth = sourceWidth * scale, drawHeight = sourceHeight * scale;
                float left = (width - drawWidth) / 2, bottom = (height - drawHeight) / 2;
                for (int y = 0; y < height; y++) for (int x = 0; x < width; x++)
                {
                    float u = (x + .5f - left) / drawWidth, v = (y + .5f - bottom) / drawHeight;
                    if (u < 0 || u > 1 || v < 0 || v > 1) continue;
                    float sx = u * (sourceWidth - 1), sy = v * (sourceHeight - 1);
                    int x0 = (int)sx, y0 = (int)sy, x1 = Math.Min(x0 + 1, sourceWidth - 1), y1 = Math.Min(y0 + 1, sourceHeight - 1);
                    result[y * width + x] = Color32.Lerp(
                        Color32.Lerp(pixels[y0 * sourceWidth + x0], pixels[y0 * sourceWidth + x1], sx - x0),
                        Color32.Lerp(pixels[y1 * sourceWidth + x0], pixels[y1 * sourceWidth + x1], sx - x0), sy - y0);
                }
            }
            var texture = new Texture2D(width, height, TextureFormat.RGBA32, false);
            try { texture.SetPixels32(result); texture.Apply(); File.WriteAllBytes(path, ImageConversion.EncodeToPNG(texture)); }
            finally { UnityEngine.Object.DestroyImmediate(texture); }
            File.WriteAllText(stamp, revision);
            AssetDatabase.ImportAsset(path, ImportAssetOptions.ForceSynchronousImport);
            var importer = (TextureImporter)AssetImporter.GetAtPath(path);
            importer.mipmapEnabled = false; importer.alphaIsTransparency = background.a == 0;
            importer.textureCompression = TextureImporterCompression.Uncompressed;
            importer.npotScale = TextureImporterNPOTScale.None;
            importer.SaveAndReimport();
        }
        AssetDatabase.ImportAsset(path, ImportAssetOptions.ForceSynchronousImport);
        var asset = AssetDatabase.LoadAssetAtPath<Texture2D>(path);
        if (asset == null) throw new InvalidOperationException("Cannot import the icon variant: " + path);
        return asset;
    }
}
