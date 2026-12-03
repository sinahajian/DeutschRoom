using System;
using System.IO;
using System.Linq;
using UnityEngine;
using UnityEditor;
using UnityEditor.Build.Reporting;
public static class MobileBuildAudit
{
    [Serializable] public sealed class Entry { public string path; public ulong bytes; }
    [Serializable] public sealed class Result { public string target, result; public ulong bytes, packageBytes; public Entry[] assets; public Entry[] files; }
    public static void Android() => Build(BuildTarget.Android, "/tmp/deutschroom-mobile-audit/DeutschRoom.apk");
    public static void IOS() => Build(BuildTarget.iOS, "/tmp/deutschroom-mobile-audit/iOS");
    static void Build(BuildTarget target,string output)
    {
        try {
            if(!File.Exists(Path.Combine(Application.dataPath,"../.cleanup-audit-project")))throw new Exception("Isolated project required.");
            Directory.CreateDirectory("/tmp/deutschroom-mobile-audit");
            EditorUserBuildSettings.buildAppBundle=false;
            var report=BuildPipeline.BuildPlayer(new BuildPlayerOptions {
                scenes=new[]{StartupLoadingScreen.StartupScenePath,StartupLoadingScreen.GameplayScenePath},
                target=target,locationPathName=output,options=BuildOptions.DetailedBuildReport|BuildOptions.CompressWithLz4HC
            });
            var result=new Result{target=target.ToString(),result=report.summary.result.ToString(),bytes=report.summary.totalSize,packageBytes=File.Exists(output)?(ulong)new FileInfo(output).Length:0,
                files=report.GetFiles().Select(f=>new Entry{path=f.path,bytes=f.size}).ToArray(),
                assets=report.packedAssets.SelectMany(p=>p.contents).GroupBy(c=>c.sourceAssetPath)
                    .Select(g=>new Entry{path=g.Key,bytes=g.Aggregate(0UL,(n,c)=>n+c.packedSize)}).OrderByDescending(e=>e.bytes).ToArray()};
            File.WriteAllText("/tmp/deutschroom-mobile-audit/"+target+".json",JsonUtility.ToJson(result,true));
            if(report.summary.result!=BuildResult.Succeeded)throw new Exception("Build failed: "+report.summary.result);
            Debug.Log("MOBILE_BUILD_AUDIT_PASS: "+target+" "+report.summary.totalSize+" bytes");EditorApplication.Exit(0);
        }catch(Exception e){Debug.LogException(e);EditorApplication.Exit(1);}
    }
}
