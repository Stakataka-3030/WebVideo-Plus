using System;
using System.IO;
using NativeVideo;

// Runs the real manager patcher without installing, starting Terre, or touching
// user state. The caller stages the product assets and compiles manager sources.
public static class TerreHostPatchChecks {
 public static void Run(string repository,string packageRoot,string outputRoot){
  string previousRoot=Files.Root;Files.Root=Path.GetFullPath(packageRoot);Directory.CreateDirectory(outputRoot);
  try{
   var selections=new[]{new[]{"compactGameTools"},new[]{"timelineNavigator","timelineSelector"},new[]{"exporter","compactGameTools"},ModuleCatalog.Advanced};
   foreach(string version in new[]{"4.6.4","4.6.5","4.6.6","4.6.7","4.6.7-zip","4.7.0","4.7.0-steam","4.7.1"}){
    bool steam470=version=="4.7.0-steam";
    string original=File.ReadAllText(Path.Combine(repository,"baseline","terre-"+(steam470?"4.7.0":version)+".js"));
    if(steam470){
     var steam=J.Get(J.Read(Path.Combine(repository,"baseline","terre-4.7.0.json")),"steam");
     string from="time$1=new Date("+J.S(steam,"zipBuildTimeMs")+")",to="time$1=new Date("+J.S(steam,"steamBuildTimeMs")+")";
     int at=original.IndexOf(from,StringComparison.Ordinal);
     if(at<0||original.IndexOf(from,at+from.Length,StringComparison.Ordinal)>=0)throw new Exception("Steam source reconstruction anchor changed");
     original=original.Replace(from,to);
     if(TerreHostCompatibility.SourceHash(original)!=J.S(steam,"baseHash"))throw new Exception("Reconstructed Steam exact SHA-256 does not match Build 27336414");
    }
    for(int index=0;index<selections.Length;index++){
     string[] modules=ModuleCatalog.Resolve(selections[index]);
     foreach(bool variant in (version.StartsWith("4.6.7")||version.StartsWith("4.7."))?new[]{false}:new[]{false,true}){
      string source=original+(variant?"\n// structural compatibility fixture\n":""),result=ProductIntegration.Patch(source,modules);
      if(!result.Contains("globalThis.WebVideoHostProfile="))throw new Exception("Missing host profile: "+version);
      if(!result.Contains("\"terreVersion\":\""+(version=="4.6.7-zip"?"4.6.7":steam470?"4.7.0":version)+"\""))throw new Exception("Wrong host profile: "+version);
      if(!result.Contains("\"supportsFigureDiff\":"+(version!="4.6.4"?"true":"false")))throw new Exception("Wrong native diff capability: "+version);
      File.WriteAllText(Path.Combine(outputRoot,"terre-"+version+"-"+index+(variant?"-variant":"")+".mjs"),result);
      bool repeatedRejected=false;try{ProductIntegration.Patch(result,modules);}catch(IOException){repeatedRejected=true;}
      if(!repeatedRejected)throw new Exception("Repeated patch must be rejected: "+version);
     }
    }
    if((version.StartsWith("4.6.7")||version.StartsWith("4.7."))){
     bool unknownRejected=false;try{ProductIntegration.Patch(original+"\n// unknown 4.6.7 fingerprint\n",ModuleCatalog.Resolve(new[]{"compactGameTools"}));}catch(IOException){unknownRejected=true;}
     if(!unknownRejected)throw new Exception("Unknown character editor host must not be treated as 4.6.6");
    }
    bool corruptRejected=false;try{ProductIntegration.Patch(original.Replace("function AddSentenceTab(){","function MissingAddSentenceTab(){"),ModuleCatalog.Resolve(new[]{"compactGameTools"}));}catch(IOException){corruptRejected=true;}
    if(!corruptRejected)throw new Exception("Missing anchor must stop patching: "+version);
   }
  }finally{Files.Root=previousRoot;}
  Console.WriteLine("Terre 4.6.4 through 4.7.1 native manager patch checks passed.");
 }
}
