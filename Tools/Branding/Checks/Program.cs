using UnityEditor;
using UnityEditor.Build;
using UnityEditor.Build.Reporting;
void Check(bool v,string reason){if(!v)throw new Exception(reason);}
var app=new PlatformIconKind("Application");var adaptive=new PlatformIconKind("Adaptive");
var ios=new PlatformIcon(1024,1024);var tv=new PlatformIcon(1280,768,3,5);var android=new PlatformIcon(432,432,2,3);
var other=new NamedBuildTarget("OtherConsole");
PlayerSettings.Modern[NamedBuildTarget.iOS]=new(){[app]=[ios]};
PlayerSettings.Modern[NamedBuildTarget.tvOS]=new(){[app]=[tv]};
PlayerSettings.Modern[NamedBuildTarget.Android]=new(){[adaptive]=[android]};
PlayerSettings.Modern[other]=new(){[app]=[new PlatformIcon(512,512)]};
var callback=new DeutschRoomApplicationIcon();
foreach(var target in new[]{BuildTarget.StandaloneWindows64,BuildTarget.StandaloneOSX,BuildTarget.StandaloneLinux64,BuildTarget.iOS,BuildTarget.tvOS,BuildTarget.Android,BuildTarget.OtherConsole})
{
 PlayerSettings.Queried.Clear();
 callback.OnPreprocessBuild(new BuildReport{summary=new(){platform=target}});
 var expected=NamedBuildTarget.FromBuildTargetGroup(BuildPipeline.GetBuildTargetGroup(target));
 Check(PlayerSettings.Queried.SequenceEqual(new[]{expected}),"Pre-build did not use the report's actual platform: "+target);
}
Check(PlayerSettings.Legacy[(NamedBuildTarget.Unknown,IconKind.Any)].Single().Path==DeutschRoomApplicationIcon.IconPath,"Shared default missing");
Check(PlayerSettings.Legacy[(NamedBuildTarget.Standalone,IconKind.Application)].Length==8,"Desktop size slots missing");
Check(ios.GetTextures().Single().Path==DeutschRoomApplicationIcon.IconPath,"iOS still has its former icon");
Check(tv.GetTextures().Length==3&&tv.GetTextures()[0].Path=="wide"&&tv.GetTextures().Skip(1).All(t=>t.Path=="transparent"),"Layered wide icon stretched or repeated artwork");
Check(android.GetTextures().Select(t=>t.Path).SequenceEqual(new[]{"background","adaptive-foreground"}),"Adaptive layer ordering incorrect");
Check(PlayerSettings.Modern[other][app].Single().GetTextures().Single().Path==DeutschRoomApplicationIcon.IconPath,"Non-hardcoded platform ignored");
string root=Path.Combine(Path.GetTempPath(),"deutschroom-icon-export-check-"+Guid.NewGuid());Directory.CreateDirectory(root);
try
{
 string png=Path.Combine(root,"test.png");byte[] bytes=[137,80,78,71,13,10,26,10];File.WriteAllBytes(png,bytes);DeutschRoomIconAssets.WebPath=png;
 string index=Path.Combine(root,"index.html");File.WriteAllText(index,"<html><head><link rel='shortcut icon' href='old.ico'></head><body>KEEP THIS CONTENT</body></html>");
 var report=new BuildReport{summary=new(){platform=BuildTarget.WebGL,outputPath=root}};
 callback.OnPostprocessBuild(report);callback.OnPostprocessBuild(report);
 string result=File.ReadAllText(index);
 Check(result.Contains("KEEP THIS CONTENT")&&!result.Contains("old.ico"),"Favicon update destroyed page content or kept old branding");
 Check(result.Split("id=\"deutschroom-favicon\"").Length==2,"Repeated export duplicates favicon tags");
 Check(File.ReadAllBytes(Path.Combine(root,"TemplateData/deutschroom-icon.png")).SequenceEqual(bytes),"PNG export missing");
 using(var reader=new BinaryReader(File.OpenRead(Path.Combine(root,"TemplateData/favicon.ico"))))
 {
  Check(reader.ReadUInt16()==0&&reader.ReadUInt16()==1&&reader.ReadUInt16()==1,"ICO directory invalid");
  reader.BaseStream.Position=14;Check(reader.ReadInt32()==bytes.Length&&reader.ReadInt32()==22,"ICO size/offset invalid");
  Check(reader.ReadBytes(bytes.Length).SequenceEqual(bytes),"ICO payload missing");
 }
 File.WriteAllText(index,"<html><body>no head</body></html>");bool refused=false;
 try{callback.OnPostprocessBuild(report);}catch(BuildFailedException){refused=true;}
 Check(refused,"Custom host with no head silently claimed favicon success");
}
finally{Directory.Delete(root,true);}
Console.WriteLine("PASS: actual build-target routing, shared/default desktop/iOS/other icons, adaptive/layered slots, idempotent WebGL HTML/PNG/ICO export and invalid-host reporting. Native Editor/texture boundaries are stubbed.");
