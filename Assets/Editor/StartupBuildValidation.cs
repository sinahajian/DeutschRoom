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
    }
}
