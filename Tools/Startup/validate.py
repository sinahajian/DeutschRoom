"""Check real boot scene/resource/build wiring without launching Unity."""
from pathlib import Path
import re
root=Path(__file__).resolve().parents[2]
def read(path):return (root/path).read_text()
def guid(path):return re.search(r'^guid: (.+)$',read(path+'.meta'),re.M)[1]
boot='Assets/Scenes/Startup.unity';home='Assets/Scenes/SampleScene.unity'
scenes=re.findall(r'  - enabled: 1\n    path: (.+)\n    guid: (.+)',read('ProjectSettings/EditorBuildSettings.asset'))
assert [s[0] for s in scenes[:2]]==[boot,home]
for path,value in scenes:assert value==guid(path),path
scene=read(boot)
assert guid('Assets/scripts/StartupLoadingScreen.cs') in scene
assert scene.count('--- !u!1 ')==1 and 'm_Roots:' in scene
assert not re.search(r'm_Script: \{fileID: 0',scene)
image=root/'Assets/Resources/Branding/DeutschRoom-loading.png'
assert image.is_file() and image.read_bytes()[:8]==b'\x89PNG\r\n\x1a\n'
meta=read('Assets/Resources/Branding/DeutschRoom-loading.png.meta')
assert 'enableMipMap: 0' in meta and 'maxTextureSize: 2048' in meta
source=read('Assets/scripts/StartupLoadingScreen.cs')
assert 'LoadSceneAsync(GameplayScenePath, LoadSceneMode.Single)' in source
assert 'Resources.LoadAsync<Texture2D>(ArtworkResource)' in source
assert 'SplashScreen.isFinished' not in source and 'Resources.UnloadAsset(loadedArtwork)' in source
assert 'WaitForSeconds' not in source and 'Thread.Sleep' not in source
for file in ['PlayerControls','PlayerInteraction','MobileControlsUI','RoomExperience']:
 assert 'StartupLoadingScreen.IsVisible' in read('Assets/scripts/'+file+'.cs'),file
builder=read('Assets/Editor/DeutschRoomTestBuild.cs')
assert 'StartupLoadingScreen.StartupScenePath, StartupLoadingScreen.GameplayScenePath' in builder
assert 'StartupLoadingRules.ValidSceneOrder(context.BuildPlayerOptions.scenes' in read('Assets/Editor/StartupBuildValidation.cs')
assert 'm_ShowUnitySplashScreen: 0' in read('ProjectSettings/ProjectSettings.asset')
assert 'm_ShowUnitySplashLogo: 0' in read('ProjectSettings/ProjectSettings.asset')
guard=read('Assets/Editor/StartupBuildValidation.cs')
assert 'PlayerSettings.SplashScreen.show = false' in guard
assert 'PlayerSettings.SplashScreen.showUnityLogo = false' in guard
# Global scene passes must follow scenes loaded after the lightweight boot scene.
for name in ['HouseMirror', 'FurnishingSoftness', 'PantryFoodVisuals']:
 installer=read('Assets/scripts/'+name+'.cs')
 assert 'RuntimeInitializeLoadType.BeforeSceneLoad' in installer, name
 assert 'SceneManager.sceneLoaded -= OnSceneLoaded;' in installer, name
 assert 'SceneManager.sceneLoaded += OnSceneLoaded;' in installer, name
 assert re.search(r'OnSceneLoaded\(Scene scene, LoadSceneMode mode\)\s*=>\s*Install\(\)',installer), name
print('PASS: mirror, furnishing and pantry installers follow async home loads with idempotent scene-event registration.')
print('PASS: actual boot scene/script GUID, first-scene build order, bounded loading texture, native async path, input/HUD cover, test APK scenes and native Unity splash/logo disabled.')
