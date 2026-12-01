DeutschRoom startup loading

Entry: Assets/Scenes/Startup.unity
Home:  Assets/Scenes/SampleScene.unity
Art:   Assets/Resources/Branding/DeutschRoom-loading.png
Prompt: Documentation/Presentation/assets/DeutschRoom-loading.prompt.txt

Build Settings and the test APK builder use Startup first, then SampleScene.
Custom BuildPipeline callers must pass the same ordering; the pre-build context
validator rejects a missing startup or home instead of silently bypassing it.
To preview entry in the Unity Editor, open Startup.unity and press Play.
Opening SampleScene directly intentionally skips the loader for development.

The first scene contains only a loader root; its UI and clear camera are created
at runtime. The illustration is requested asynchronously and fitted without
stretching. Safe-area text/progress supports landscape and portrait. The loader
starts directly without waiting for the native Unity splash. Both the native
splash and Unity logo are disabled in PlayerSettings and before every build.

SceneManager.LoadSceneAsync drives progress; 5% is reserved for activation and
home startup. There is no minimum seconds timer or simulated progress. The
persistent cover suppresses gameplay input and IMGUI until home initialization
has run. It then exits automatically, releasing its loaded texture. The normal
language/entry-menu flow begins afterwards. No account, lesson save, runtime
vocabulary target or course objective is added by this screen.

Missing artwork leaves a readable navy/title/loading UI. Missing/unloadable
home scenes leave a German restart message and an error log. The loader does
not claim to diagnose driver errors, licensing failures or faster loading.

Checks:
  python3 Tools/Startup/validate.py
  dotnet run --project Tools/Startup/Checks/Checks.csproj \
    -p:BaseIntermediateOutputPath=/tmp/deutschroom-startup-checks/obj/ \
    -p:OutputPath=/tmp/deutschroom-startup-checks/bin/ \
    -p:UseSharedCompilation=false

The Python check verifies actual scene/resource/GUID/build wiring. Managed
checks execute production progress and scene-order rules, including invalid
inputs and activation reserve. Compile Runtime and Editor sources separately
against Unity to check API compatibility. Native scene deserialization, real
first-frame appearance, async engine timing and device behavior still need
Unity Play Mode or an installed build; compile/static checks are not those tests.
