using System;
using System.IO;
using UnityEditor;
using UnityEditor.Build.Reporting;
using UnityEngine;

// Produces an APK without installing it or changing the application's identity/saves.
public static class DeutschRoomTestBuild
{
    // GameCI custom methods must report failures through the process exit code.
    public static void BuildFromCI()
    {
        // The CI APK is a debug-signed test, independent of the local upload key.
        PlayerSettings.Android.useCustomKeystore = false;
        try
        {
            Build();
            EditorApplication.Exit(0);
        }
        catch (Exception error)
        {
            Debug.LogException(error);
            EditorApplication.Exit(1);
        }
    }

    [MenuItem("Tools/DeutschRoom/Build Android Test APK")]
    public static void Build()
    {
        if (EditorApplication.isPlayingOrWillChangePlaymode)
            throw new InvalidOperationException("Leave Play Mode before building the test APK.");
        if (!BuildPipeline.IsBuildTargetSupported(BuildTargetGroup.Android, BuildTarget.Android))
            throw new InvalidOperationException("Android Build Support is required.");
        if (PlayerSettings.GetUseDefaultGraphicsAPIs(BuildTarget.Android) ||
            !Array.TrueForAll(PlayerSettings.GetGraphicsAPIs(BuildTarget.Android),
                api => api == UnityEngine.Rendering.GraphicsDeviceType.OpenGLES3) ||
            PlayerSettings.GetGraphicsAPIs(BuildTarget.Android).Length != 1)
            throw new InvalidOperationException("The Android test build must use explicit OpenGL ES 3.");
        bool previousBundle = EditorUserBuildSettings.buildAppBundle;
        try
        {
            EditorUserBuildSettings.buildAppBundle = false;
            string output = Environment.GetEnvironmentVariable("DEUTSCHROOM_TEST_APK");
            if (string.IsNullOrEmpty(output)) output = "Builds/DeutschRoom-" + PlayerSettings.bundleVersion + ".apk";
            output = Path.GetFullPath(output);
            Directory.CreateDirectory(Path.GetDirectoryName(output));
            var report = BuildPipeline.BuildPlayer(new BuildPlayerOptions {
                scenes = new[] { StartupLoadingScreen.StartupScenePath, StartupLoadingScreen.GameplayScenePath },
                locationPathName = output, target = BuildTarget.Android, options = BuildOptions.CompressWithLz4HC
            });
            if (report.summary.result != BuildResult.Succeeded)
                throw new InvalidOperationException("Android test build failed: " + report.summary.result);
            Debug.Log("DEUTSCHROOM_TEST_APK_PASS: " + output + " (" + report.summary.totalSize + " bytes)");
        }
        finally { EditorUserBuildSettings.buildAppBundle = previousBundle; }
    }
}
