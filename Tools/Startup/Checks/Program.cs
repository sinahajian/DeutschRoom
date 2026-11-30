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
