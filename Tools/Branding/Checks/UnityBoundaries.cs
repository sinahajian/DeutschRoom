// Native Editor boundaries only; the build routing and WebGL packaging under
// test are the actual production callback, not a second implementation.
namespace UnityEngine {
 public sealed class Texture2D { public string Path; public Texture2D(string path){Path=path;} }
}
namespace UnityEditor.Build.Reporting {
 public sealed class BuildSummary {public UnityEditor.BuildTarget platform;public string outputPath="";}
 public sealed class BuildReport {public BuildSummary summary=new BuildSummary();}
}
namespace UnityEditor.Build {
 public interface IPreprocessBuildWithReport {int callbackOrder{get;} void OnPreprocessBuild(Reporting.BuildReport report);}
 public interface IPostprocessBuildWithReport {int callbackOrder{get;} void OnPostprocessBuild(Reporting.BuildReport report);}
 public sealed class BuildFailedException : Exception {public BuildFailedException(string s):base(s){} }
 public readonly record struct NamedBuildTarget(string Name) {
  public static readonly NamedBuildTarget Unknown=new(""),Standalone=new("Standalone"),Android=new("Android"),iOS=new("iPhone"),tvOS=new("tvOS");
  public static NamedBuildTarget FromBuildTargetGroup(UnityEditor.BuildTargetGroup g)=>g switch {
   UnityEditor.BuildTargetGroup.Standalone=>Standalone,UnityEditor.BuildTargetGroup.iOS=>iOS,
   UnityEditor.BuildTargetGroup.Android=>Android,UnityEditor.BuildTargetGroup.tvOS=>tvOS,
   _=>new(g.ToString())};
 }
}
namespace UnityEditor {
 using UnityEngine;using UnityEditor.Build;
 [AttributeUsage(AttributeTargets.Method)] public sealed class MenuItem:Attribute{public MenuItem(string path){} }
 public enum ImportAssetOptions {ForceSynchronousImport}
 public enum IconKind {Any=-1,Application=0,Notification=1,Settings=2,Spotlight=3,Store=4}
 public enum BuildTarget {StandaloneWindows64,StandaloneOSX,StandaloneLinux64,Android,iOS,tvOS,WebGL,OtherConsole}
 public enum BuildTargetGroup {Standalone,Android,iOS,tvOS,WebGL,OtherConsole}
 public static class BuildPipeline {public static BuildTargetGroup GetBuildTargetGroup(BuildTarget t)=>t switch {
  BuildTarget.StandaloneWindows64 or BuildTarget.StandaloneOSX or BuildTarget.StandaloneLinux64=>BuildTargetGroup.Standalone,
  _=>Enum.Parse<BuildTargetGroup>(t.ToString())};}
 public sealed class PlatformIconKind(string name){public override string ToString()=>name;}
 public sealed class PlatformIcon(int w,int h,int min=1,int max=1){
  public int width=w,height=h,minLayerCount=min,maxLayerCount=max;Texture2D[] textures=[];
  public Texture2D[] GetTextures()=>textures;
  public void SetTextures(params Texture2D[] value){if(value.Length<minLayerCount||value.Length>maxLayerCount)throw new Exception("Invalid layer count");textures=value;}
 }
 public static class AssetDatabase {
  static readonly Dictionary<string,Texture2D> assets=[];
  public static void ImportAsset(string p,ImportAssetOptions o){}
  public static T LoadAssetAtPath<T>(string p) where T:class {if(!assets.TryGetValue(p,out var t)) assets[p]=t=new Texture2D(p);return t as T;}
  public static string GetAssetPath(Texture2D t)=>t.Path;
  public static void SaveAssets(){}
 }
 public static class PlayerSettings {
  public static readonly Dictionary<NamedBuildTarget,Dictionary<PlatformIconKind,PlatformIcon[]>> Modern=[];
  public static readonly Dictionary<(NamedBuildTarget,IconKind),Texture2D[]> Legacy=[];
  public static readonly List<NamedBuildTarget> Queried=[];
  public static Texture2D[] GetIcons(NamedBuildTarget t,IconKind k)=>Legacy.GetValueOrDefault((t,k),[]);
  public static void SetIcons(NamedBuildTarget t,Texture2D[] a,IconKind k)=>Legacy[(t,k)]=a;
  public static int[] GetIconSizes(NamedBuildTarget t,IconKind k)=>t==NamedBuildTarget.Standalone&&k==IconKind.Application?[1024,512,256,128,64,48,32,16]:[];
  public static PlatformIconKind[] GetSupportedIconKinds(NamedBuildTarget t){Queried.Add(t);return Modern.TryGetValue(t,out var v)?v.Keys.ToArray():[];}
  public static PlatformIcon[] GetPlatformIcons(NamedBuildTarget t,PlatformIconKind k)=>Modern[t][k];
  public static void SetPlatformIcons(NamedBuildTarget t,PlatformIconKind k,PlatformIcon[] a)=>Modern[t][k]=a;
 }
}
internal static class DeutschRoomIconAssets {
 public static string WebPath="";
 static UnityEngine.Texture2D T(string p)=>UnityEditor.AssetDatabase.LoadAssetAtPath<UnityEngine.Texture2D>(p);
 public static UnityEngine.Texture2D Background()=>T("background");
 public static UnityEngine.Texture2D Transparent()=>T("transparent");
 public static UnityEngine.Texture2D AdaptiveForeground()=>T("adaptive-foreground");
 public static UnityEngine.Texture2D Wide(int w,int h)=>T("wide");
 public static UnityEngine.Texture2D WebIcon()=>T(WebPath);
}
