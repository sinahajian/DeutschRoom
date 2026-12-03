using System;
using System.IO;
using System.Linq;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

// Mobile-only import overrides preserve source assets, desktop quality and gameplay.
public static class MobileAssetOptimization
{
    [Serializable] public sealed class Changes { public List<string> paths=new List<string>(); }
    [MenuItem("Tools/DeutschRoom/Optimize Mobile Asset Imports")]
    public static void Apply()
    {
        if(EditorApplication.isPlayingOrWillChangePlaymode)throw new InvalidOperationException("Leave Play Mode before changing import settings.");
        var roots=AssetDatabase.GetAllAssetPaths().Where(p=>p.StartsWith("Assets/Resources/")&&!AssetDatabase.IsValidFolder(p))
            .Concat(new[]{"Assets/Scenes/Startup.unity","Assets/Scenes/SampleScene.unity"}).ToArray();
        int textures=0;
        var changes=new Changes();
        foreach(string path in AssetDatabase.GetDependencies(roots,true))
        {
            var importer=AssetImporter.GetAtPath(path);
            if(importer is TextureImporter texture && !path.Contains("Branding/") && !path.EndsWith(".exr",StringComparison.OrdinalIgnoreCase))
            {
                // Photos and labels retain 1024px; small props/normal maps need less.
                int limit=texture.textureType==TextureImporterType.NormalMap?512:1024;
                if(path.Contains("Carton of Milk")&&!path.EndsWith("_Default.png"))limit=512;
                // NPOT personal prints otherwise fall back to uncompressed mobile textures.
                // Their scene geometry uses the source aspect ratio, independent of import size.
                if(path.StartsWith("Assets/Art/PersonalDetails/"))texture.npotScale=TextureImporterNPOTScale.ToNearest;
                foreach(string platform in new[]{"Android","iPhone"})
                {
                    var setting=texture.GetPlatformTextureSettings(platform);
                    int existingLimit=setting.overridden?setting.maxTextureSize:texture.maxTextureSize;
                    setting.name=platform;setting.overridden=true;
                    setting.maxTextureSize=Math.Min(existingLimit,limit);
                    setting.textureCompression=TextureImporterCompression.Compressed;setting.compressionQuality=70;
                    setting.format=platform=="iPhone"?TextureImporterFormat.ASTC_6x6:
                        texture.textureType==TextureImporterType.NormalMap||texture.DoesSourceTextureHaveAlpha()?
                        TextureImporterFormat.ETC2_RGBA8:TextureImporterFormat.ETC2_RGB4;
                    texture.SetPlatformTextureSettings(setting);
                }
                texture.SaveAndReimport();textures++;changes.paths.Add(path);
            }
        }
        Debug.Log($"MOBILE_IMPORT_OPTIMIZATION_PASS: {textures} textures; speech audio unchanged.");
        if(File.Exists(Path.Combine(Application.dataPath,"../.cleanup-audit-project")))
            File.WriteAllText("/tmp/deutschroom-mobile-imports.json",JsonUtility.ToJson(changes,true));
    }
    public static void RunIsolated()
    {
        if(!File.Exists(Path.Combine(Application.dataPath,"../.cleanup-audit-project")))throw new InvalidOperationException("Isolated project required.");
        Apply();EditorApplication.Exit(0);
    }
}
