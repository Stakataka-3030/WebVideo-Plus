using System;using System.IO;using System.Linq;using System.Text.RegularExpressions;using System.Collections.Generic;
namespace NativeVideo {
 public sealed partial class AiProviderStore {
  IEnumerable<string> StageFiles(string root){if(!Directory.Exists(root))yield break;if((File.GetAttributes(root)&FileAttributes.ReparsePoint)!=0)throw new IOException("素材目录不能是目录链接。");foreach(var path in Directory.EnumerateFileSystemEntries(root).OrderBy(p=>p,StringComparer.OrdinalIgnoreCase)){var attributes=File.GetAttributes(path);if((attributes&FileAttributes.ReparsePoint)!=0)throw new IOException("素材目录含链接，请先检查："+Path.GetFileName(path));if((attributes&FileAttributes.Directory)!=0){foreach(var file in StageFiles(path))yield return file;}else yield return path;}}
  bool FigureEntry(string path){if(path.Replace('\\','/').Split('/').Any(part=>part.Equals(".mtn_exp",StringComparison.OrdinalIgnoreCase)))return false;string ext=Path.GetExtension(path).ToLowerInvariant();if(ext==".jsonl"||ext==".wmdl")return true;if(ext!=".json")return false;try{if(new FileInfo(path).Length>16*1024*1024)return false;var doc=J.Read(path);return J.Get(doc,"FileReferences")!=null||J.Get(doc,"model")!=null&&J.Get(doc,"textures")!=null;}catch{return false;}}
  bool ActorPath(string path,string alias){if(string.IsNullOrWhiteSpace(alias))return false;return Regex.IsMatch(path,@"(?<![a-zA-Z])"+Regex.Escape(alias)+@"(?![a-zA-Z])",RegexOptions.IgnoreCase|RegexOptions.CultureInvariant);}
  static string StageProjectRoot(string gamesRoot,string project){
   if(string.IsNullOrWhiteSpace(project)||project.IndexOfAny(new[]{'/','\\',':'})>=0||project=="."||project=="..")throw new ArgumentException("游戏目录无效。");
   return Files.Under(gamesRoot,project);
  }
  sealed class StageModel {
   public string Path, Description;
   public string[] CharacterNames;
  }
  IEnumerable<StageModel> StageModels(string root){
   foreach(var file in StageFiles(root).Where(p=>Path.GetFileName(p).Equals("config.json",StringComparison.OrdinalIgnoreCase))){
    var models=J.A(J.Get(J.TryRead(file),"components")).Where(c=>J.S(c,"type")=="model").ToArray();
    var integrated=models.Length==1&&J.S(models[0],"role")=="integrated";
    var heads=models.Where(c=>J.S(c,"role")=="head").ToArray();
    var bodies=models.Where(c=>J.S(c,"role")=="body").ToArray();
    if(!integrated&&!(models.Length==2&&heads.Length==1&&bodies.Length==1))continue;
    var identity=integrated?models[0]:heads[0];
    var label=integrated?identity:bodies[0];
    string description=J.S(identity,"description");
    string group=J.S(identity,"group");
    if(!integrated&&(group==""||group!=J.S(label,"group")||!Equals(J.Get(identity,"renderProfile"),J.Get(label,"renderProfile"))))continue;
    string[] characterNames;
    if(group=="garupa"||group=="garupa-michelle"){
     characterNames=Regex.Matches(description,@"[（(]([^（）()]+)[）)]").Cast<Match>().Select(m=>m.Groups[1].Value).ToArray();
    }else if(group=="hasunosora"){
     characterNames=description.Split('_').Select(part=>Regex.Split(part,@"[（(]")[0]).ToArray();
    }else{
     characterNames=description.Split('/','／').Take(1).ToArray();
    }
    yield return new StageModel {
     Path=file.Substring(root.Length+1).Replace('\\','/'),
     Description=J.S(label,"description",description),
     CharacterNames=characterNames,
    };
   }
  }
  static string StageCharacterName(string value){return Regex.Replace(value,@"\s+","");}
  object CollectStageAssets(string gamesRoot,string project,object cast,object frozenMapping=null,bool loveLive=false){
   string root=StageProjectRoot(gamesRoot,project),figures=Path.Combine(root,"game","figure"),background=Path.Combine(root,"game","background");
   var paths=StageFiles(figures).Select(p=>p.Substring(figures.Length+1).Replace('\\','/')).ToArray();
   var backgrounds=StageFiles(background).Select(p=>p.Substring(background.Length+1).Replace('\\','/')).ToArray();
   var mapping=frozenMapping??new CharacterMapStore(Path.GetDirectoryName(folder)).Read();
   if(J.B(mapping,"fatal"))throw new IOException("角色对应表不可用。");
   var names=J.Get(mapping,"nameToId") as Dictionary<string,string>;
   if(names==null&&J.Get(mapping,"nameToId") is Dictionary<string,object>)names=J.D(J.Get(mapping,"nameToId")).ToDictionary(pair=>pair.Key,pair=>Convert.ToString(pair.Value));
   if(names==null)throw new IOException("角色别名表类型无效，未继续生成空素材列表。");
   var actors=new List<object>();
   var ids=new HashSet<string>(StringComparer.OrdinalIgnoreCase);
   StageModel[] models=null;
   foreach(var name in J.A(cast).Select(Convert.ToString).Distinct()){
    string id;
    if(!names.TryGetValue(name.ToLowerInvariant(),out id)||id=="")id="wvp-actor-"+(actors.Count+1);
    if(!ids.Add(id))continue;
    var aliases=names.Where(pair=>Convert.ToString(pair.Value).Equals(id,StringComparison.OrdinalIgnoreCase)).Select(pair=>pair.Key).Concat(new[]{name,id}).Distinct(StringComparer.OrdinalIgnoreCase).ToArray();
    var candidates=paths.Where(p=>aliases.Any(alias=>ActorPath(p,alias))).Where(p=>FigureEntry(Path.Combine(figures,p.Replace('/',Path.DirectorySeparatorChar)))).ToArray();
    var actor=J.O("key","actor-"+actors.Count,"name",name,"id",id,"aliases",aliases,"figures",candidates);
    if(loveLive&&candidates.Length==0){
     if(models==null)models=StageModels(Path.Combine(root,"game","3d","figure")).ToArray();
     var normalized=new HashSet<string>(aliases.Select(StageCharacterName).Where(alias=>alias.Length>0),StringComparer.OrdinalIgnoreCase);
     var selected=models.Where(model=>model.CharacterNames.Any(value=>normalized.Contains(StageCharacterName(value)))).ToArray();
     actor["figures"]=selected.Select(model=>model.Path).ToArray();
     actor["figureDescriptions"]=selected.Where(model=>model.Description!="").ToDictionary(model=>model.Path,model=>(object)model.Description);
    }
    actors.Add(actor);
   }
   var assets=J.O("actors",actors,"backgrounds",backgrounds);
   if(loveLive)assets["loveLive"]=true;
   return assets;
  }
 }
}
