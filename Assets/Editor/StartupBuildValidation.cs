using UnityEditor;
using UnityEditor.Build;

// Also catch custom BuildPipeline callers that accidentally omit the first scene.
public sealed class StartupBuildValidation : BuildPlayerProcessor
{
    public override int callbackOrder => -10000;
    public override void PrepareForBuild(BuildPlayerContext context)
    {
        if (!StartupLoadingRules.ValidSceneOrder(context.BuildPlayerOptions.scenes,
            StartupLoadingScreen.StartupScenePath, StartupLoadingScreen.GameplayScenePath))
            throw new BuildFailedException("DeutschRoom requires Startup.unity first and SampleScene.unity afterwards. Use the scenes configured in Build Settings.");
        var target = NamedBuildTarget.FromBuildTargetGroup(BuildPipeline.GetBuildTargetGroup(context.BuildPlayerOptions.target));
        PlayerSettings.SetApplicationIdentifier(target, AppUpdatePolicy.Identifier);
        PlayerSettings.bundleVersion = AppUpdatePolicy.VersionCode.ToString(System.Globalization.CultureInfo.InvariantCulture);
        PlayerSettings.Android.forceInternetPermission = true;
        // CI supplies an increasing Play build code; never replace it with version 1.
        if (PlayerSettings.Android.bundleVersionCode < 1)
            throw new BuildFailedException("Android versionCode must be positive.");
        PlayerSettings.iOS.buildNumber = PlayerSettings.bundleVersion;
        PlayerSettings.tvOS.buildNumber = PlayerSettings.bundleVersion;
        // The user wants DeutschRoom's own startup screen on every build target.
        PlayerSettings.SplashScreen.show = false;
        PlayerSettings.SplashScreen.showUnityLogo = false;
    }
}
