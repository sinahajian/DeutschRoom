using System;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEngine;

// Run only in a disposable copy. It never opens/saves a scene or changes assets.
public static class AssetDependencyAudit
{
    [Serializable] private sealed class Roots { public string[] roots; }
    [Serializable] private sealed class Report { public string[] roots, retained, unused; }
    public static void Run()
    {
        try
        {
            if (!File.Exists(Path.Combine(Application.dataPath, "../.cleanup-audit-project")))
                throw new InvalidOperationException("Use an isolated cleanup audit project.");
            var roots = JsonUtility.FromJson<Roots>(File.ReadAllText("/tmp/deutschroom-cleanup-roots.json")).roots;
            foreach (string path in roots)
                if (AssetDatabase.LoadMainAssetAtPath(path) == null)
                    throw new InvalidOperationException("Missing audit root: " + path);
            string[] retained = AssetDatabase.GetDependencies(roots, true)
                .Where(path => path.StartsWith("Assets/")).Distinct().OrderBy(path => path).ToArray();
            var all = AssetDatabase.GetAllAssetPaths().Where(path => path.StartsWith("Assets/") && !AssetDatabase.IsValidFolder(path));
            var report = new Report { roots = roots, retained = retained,
                unused = all.Except(retained).OrderBy(path => path).ToArray() };
            File.WriteAllText("/tmp/deutschroom-native-dependencies.json", JsonUtility.ToJson(report, true));
            Debug.Log("ASSET_DEPENDENCY_AUDIT_PASS: " + retained.Length + " retained, " + report.unused.Length + " unused assets.");
            EditorApplication.Exit(0);
        }
        catch (Exception error) { Debug.LogException(error); EditorApplication.Exit(1); }
    }
}
