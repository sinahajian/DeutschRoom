void Check(bool ok,string message){if(!ok)throw new Exception(message);}
// Do not display completion while Unity still has activation/entry work to do.
foreach(float value in new[]{-1f,0f,.3f,.9f,1f,10f,float.NaN,float.PositiveInfinity})
{
 float p=StartupLoadingRules.Progress(value,false);
 Check(p>=0&&p<1,"Premature or invalid completion for "+value);
 Check(StartupLoadingRules.Progress(value,true)==1,"Ready phase does not finish");
}
Check(StartupLoadingRules.Progress(0,false)==0,"Fresh load must start at zero");
Check(StartupLoadingRules.Progress(.9f,false)==.95f,"Scene preparation must reserve final entry work");
Check(StartupLoadingRules.Progress(.3f,false)<StartupLoadingRules.Progress(.6f,false),"Progress detached from native scene progress");
const string boot="Assets/Scenes/Startup.unity",home="Assets/Scenes/SampleScene.unity";
Check(StartupLoadingRules.ValidSceneOrder(new[]{boot,home},boot,home),"Configured build sequence rejected");
Check(StartupLoadingRules.ValidSceneOrder(new[]{boot,"extra",home},boot,home),"Additional scenes should be allowed");
foreach(var scenes in new string[][]{null,[],[home],[home,boot],[boot],[boot,"extra"]})
 Check(!StartupLoadingRules.ValidSceneOrder(scenes,boot,home),"Build could silently omit/bypass startup or home");
Console.WriteLine("PASS: native progress bounds/activation reserve, ready completion, invalid values and required startup/home scene ordering. Rendering/async engine boundaries require Unity/device checks.");

var supported = new AppUpdatePolicy.Response { latestVersionCode = 2, minimumSupportedVersionCode = 1 };
Check(!AppUpdatePolicy.RequiresUpdate(supported, 1), "An optional newer release must not block play");
Check(AppUpdatePolicy.HasOptionalUpdate(supported, 1), "An optional newer release must be offered");
Check(!AppUpdatePolicy.HasOptionalUpdate(supported, 2), "The latest release must not be offered an update");
Check(!AppUpdatePolicy.HasOptionalUpdate(null, 1), "A missing response must not offer an update");
supported.minimumSupportedVersionCode = 2;
Check(AppUpdatePolicy.RequiresUpdate(supported, 1), "Below-minimum release must require update");
Check(!AppUpdatePolicy.RequiresUpdate(supported, 2), "Equal minimum must be accepted");
Check(!AppUpdatePolicy.RequiresUpdate(supported, 3), "Newer installed release must be accepted");
Check(!AppUpdatePolicy.IsValid(null), "Null response accepted");
Check(!AppUpdatePolicy.IsValid(new AppUpdatePolicy.Response()), "Missing version fields accepted");
Check(!AppUpdatePolicy.IsValid(new AppUpdatePolicy.Response { latestVersionCode = 1, minimumSupportedVersionCode = 2 }), "Inconsistent policy accepted");
Check(AppUpdatePolicy.IsSafeStoreUrl("https://play.google.com/store/apps/details?id=com.Sinahm.DeutschRoom"), "App listing rejected");
Check(AppUpdatePolicy.IsSafeStoreUrl("https://sinahm.de/downloads/DeutschRoom.apk"), "Direct HTTPS download rejected");
Check(!AppUpdatePolicy.IsSafeStoreUrl("https://play.google.com/store/apps"), "Generic placeholder accepted");
Check(!AppUpdatePolicy.IsValid(new AppUpdatePolicy.Response { latestVersionCode = 1 }), "Missing minimum accepted");
foreach (var url in new string[] { null, "", "http://example.com", "javascript:alert(1)", "file:///tmp/app", "https://user:pass@example.com" })
 Check(!AppUpdatePolicy.IsSafeStoreUrl(url), "Unsafe store URL accepted: " + url);
Console.WriteLine("PASS: mandatory/optional/equal/newer versions, absent/inconsistent policy and HTTPS download links.");
