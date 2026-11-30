using System;
using System.IO;
using System.Text.RegularExpressions;
using UnityEditor;
using UnityEditor.Build;
using UnityEditor.Build.Reporting;
using UnityEngine;

// Apply the same identity to the actual build target, independent of which
// platform happened to be selected when the project was last saved.
public sealed class DeutschRoomApplicationIcon : IPreprocessBuildWithReport, IPostprocessBuildWithReport
{
    public const string IconPath = "Assets/Art/Branding/DeutschRoom-icon.png";
    public int callbackOrder => 10000;

    [MenuItem("Tools/DeutschRoom/Apply Application Icon")]
    public static void Apply()
    {
        Texture2D icon = LoadIcon();
        ApplyDefaults(icon);
        foreach (var target in new[] { NamedBuildTarget.Standalone, NamedBuildTarget.Android, NamedBuildTarget.iOS, NamedBuildTarget.tvOS })
            ApplyTarget(icon, target);
        AssetDatabase.SaveAssets();
    }

    private static Texture2D LoadIcon()
    {
        AssetDatabase.ImportAsset(IconPath, ImportAssetOptions.ForceSynchronousImport);
        var icon = AssetDatabase.LoadAssetAtPath<Texture2D>(IconPath);
        if (icon == null) throw new BuildFailedException("DeutschRoom application icon is missing: " + IconPath);
        return icon;
    }

    private static void ApplyDefaults(Texture2D icon)
    {
        var current = PlayerSettings.GetIcons(NamedBuildTarget.Unknown, IconKind.Any);
        if (current.Length != 1 || current[0] != icon)
            PlayerSettings.SetIcons(NamedBuildTarget.Unknown, new[] { icon }, IconKind.Any);
    }

    private static void ApplyTarget(Texture2D icon, NamedBuildTarget target)
    {
        var kinds = PlayerSettings.GetSupportedIconKinds(target);
        foreach (var kind in kinds)
        {
            var slots = PlayerSettings.GetPlatformIcons(target, kind);
            bool changed = false;
            foreach (var slot in slots)
            {
                Texture2D[] textures;
                if (target == NamedBuildTarget.Android && kind.ToString().IndexOf("adaptive", StringComparison.OrdinalIgnoreCase) >= 0)
                    textures = new[] { DeutschRoomIconAssets.Background(), DeutschRoomIconAssets.AdaptiveForeground() };
                else
                {
                    textures = new Texture2D[Math.Max(1, slot.minLayerCount)];
                    textures[0] = slot.width == slot.height ? icon : DeutschRoomIconAssets.Wide(slot.width, slot.height);
                    // Layered platforms receive the complete artwork as a flat
                    // base and transparent overlays, rather than duplicated art.
                    for (int layer = 1; layer < textures.Length; layer++) textures[layer] = DeutschRoomIconAssets.Transparent();
                }
                var previous = slot.GetTextures();
                bool same = previous.Length == textures.Length;
                for (int i = 0; same && i < textures.Length; i++) same = previous[i] == textures[i];
                if (!same) { slot.SetTextures(textures); changed = true; }
            }
            if (changed) PlayerSettings.SetPlatformIcons(target, kind, slots);
        }
        if (kinds.Length != 0) return;
        // Desktop and other legacy backends expose their actual required sizes
        // here. Query them instead of assuming Windows/macOS/Linux size lists.
        foreach (IconKind kind in Enum.GetValues(typeof(IconKind)))
        {
            if (kind == IconKind.Any) continue;
            var sizes = PlayerSettings.GetIconSizes(target, kind);
            if (sizes.Length == 0) continue;
            var icons = new Texture2D[sizes.Length];
            var current = PlayerSettings.GetIcons(target, kind);
            bool changed = current.Length != icons.Length;
            for (int i = 0; i < icons.Length; i++)
            {
                icons[i] = icon;
                if (i >= current.Length || current[i] != icon) changed = true;
            }
            if (changed) PlayerSettings.SetIcons(target, icons, kind);
        }
    }

    public void OnPreprocessBuild(BuildReport report)
    {
        Texture2D icon = LoadIcon();
        ApplyDefaults(icon);
        ApplyTarget(icon, NamedBuildTarget.FromBuildTargetGroup(BuildPipeline.GetBuildTargetGroup(report.summary.platform)));
        AssetDatabase.SaveAssets();
    }

    public void OnPostprocessBuild(BuildReport report)
    {
        if (report.summary.platform != BuildTarget.WebGL) return;
        string root = report.summary.outputPath;
        string assets = Path.Combine(root, "TemplateData");
        Directory.CreateDirectory(assets);
        string png = Path.Combine(assets, "deutschroom-icon.png");
        File.Copy(AssetDatabase.GetAssetPath(DeutschRoomIconAssets.WebIcon()), png, true);
        // ICO containing a PNG image supports browsers requesting favicon.ico.
        byte[] bytes = File.ReadAllBytes(png);
        using (var stream = File.Create(Path.Combine(assets, "favicon.ico")))
        using (var writer = new BinaryWriter(stream))
        {
            writer.Write((ushort)0); writer.Write((ushort)1); writer.Write((ushort)1);
            writer.Write((byte)0); writer.Write((byte)0); writer.Write((byte)0); writer.Write((byte)0);
            writer.Write((ushort)1); writer.Write((ushort)32); writer.Write(bytes.Length); writer.Write(22);
            writer.Write(bytes);
        }
        string index = Path.Combine(root, "index.html");
        if (!File.Exists(index))
            throw new BuildFailedException("Web export has no index.html; add TemplateData/deutschroom-icon.png to your custom host page.");
        string html = File.ReadAllText(index);
        const string tag = "<link id=\"deutschroom-favicon\" rel=\"icon\" type=\"image/png\" href=\"TemplateData/deutschroom-icon.png\">";
        html = Regex.Replace(html, @"<link\b[^>]*\brel\s*=\s*[""'](?:shortcut\s+)?icon[""'][^>]*>", "", RegexOptions.IgnoreCase);
        if (!Regex.IsMatch(html, @"</head\s*>", RegexOptions.IgnoreCase))
            throw new BuildFailedException("Web export index.html has no head element for the DeutschRoom favicon.");
        html = new Regex(@"</head\s*>", RegexOptions.IgnoreCase).Replace(html, tag + "\n</head>", 1);
        File.WriteAllText(index, html);
    }
}
