using System;using System.IO;using System.IO.Compression;using System.Linq;using System.Collections.Generic;using System.Text.RegularExpressions;using System.Threading.Tasks;using System.Diagnostics;
namespace NativeVideo {
 public static class ProductIntegration {
  static readonly Dictionary<string,string> TerreBaselines=new Dictionary<string,string>{
   {"4.6.4","3b40aa7bccf427178c6580d9ed1686d3b50cc6617fa95c34632026002a9e7133"},
   {"4.6.5","1c4911a397ad887cba6a13eba4e16b58faea72c6595a6b4a14f146f200232cd4"},
   {"4.6.6","7f448b16c4c44cf8438afa3cc114c1072d2cd66604d07e2b7fc2d332159d8577"},
   {"4.6.7","831744cc246a035397ee8e9b1ef531ee68974048afdbfcaa3b0f0991d2ffed71"},
   {"4.6.7-zip","adb3480aaaef9f320ac58118d64d4fb49368807c58ee9a4c57ec4c263b3bce35"},
   {"4.7.0","ae7fd725f3d5268cbe376e4008079900d0240a39a6d694fa41ecd0c18ab37aeb"},
   {"4.7.1","04f6340c7e392d2f6e5dc2479bcf9c2ac3b876632e282acf699f639b5f4587a3"},
   {"4.7.0-steam","39591ba6f8ea514e596d59bc61044736dd632620b080c885ce9475ea30497cfb"}
  };
  static string HostProfile(string source){string profile=TerreHostCompatibility.Inspect(source,TerreBaselines).Profile;return profile=="4.7.0-steam"?"4.7.0":profile;}
  static string HostAsset(string profile,string file){return Path.Combine(Files.Root,"hosts",profile,file);}
  static string ProductVersion{get{return VersionInfo.Product;}}static string InternalVersion{get{return VersionInfo.Internal;}}static string KernelVersion{get{return VersionInfo.Kernel;}}
  static object UpdateContext(string terre){var engine=J.TryRead(Path.Combine(terre,"assets/templates/WebGAL_Template/webgal-engine.json"));return J.O("productVersion",ProductVersion,"engineId",J.S(engine,"id"),"engineVersion",J.S(engine,"webgalVersion",J.S(engine,"version")));}
  static string ProductFile(string terre){return Path.Combine(terre,"webvideo-plus.json");}
  // --no-recent disables shared recent-record bookkeeping, including uninstall.
  // Resolve the shared path lazily so disabled operations perform no record lookup at all.
  const string RecentRecordName="last-install.json";
  static string RecentInstallFile(){return Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),"WebGALVideoExporter",RecentRecordName);}
  static object ReadRecentInstall(Func<string> path){if(App.Arg("--no-recent")=="true")return null;return J.TryRead(path());}
  static void UpdateRecentInstall(object config,bool delete,Func<string> path){if(App.Arg("--no-recent")=="true")return;string recent=path();if(delete){if(File.Exists(recent))try{File.Delete(recent);}catch{}}else if(config!=null)J.Write(recent,config);}
  static string State(string terre){var p=J.TryRead(ProductFile(terre));var c=J.S(p,"config");if(c!=""&&File.Exists(c))return Path.GetDirectoryName(c);var wrapper=J.TryRead(Path.Combine(terre,"video-export-wrapper.json"));c=J.S(wrapper,"config");if(c!=""&&File.Exists(c))return Path.GetDirectoryName(c);var last=ReadRecentInstall(RecentInstallFile);if(J.S(last,"stateDir")!=""&&J.S(last,"terreDir")!=""&&SamePath(J.S(last,"terreDir"),terre)&&File.Exists(Path.Combine(J.S(last,"stateDir"),"config.json")))return Files.Full(J.S(last,"stateDir"));return Integration.StateFor(terre);}
  static string Once(string text,string find,string replacement){if(text.IndexOf(find,StringComparison.Ordinal)<0||text.IndexOf(find,text.IndexOf(find,StringComparison.Ordinal)+find.Length,StringComparison.Ordinal)>=0)throw new IOException("Terre 接入位置不匹配，尚未更改安装："+find.Substring(0,Math.Min(45,find.Length)));return text.Replace(find,replacement);}
  static string RegexOnceInScope(string text,string scopeStart,string scopeEnd,string pattern,string replacement){int start=text.IndexOf(scopeStart,StringComparison.Ordinal);if(start<0||text.IndexOf(scopeStart,start+scopeStart.Length,StringComparison.Ordinal)>=0)throw new IOException("Terre 接入范围不匹配，尚未更改安装："+scopeStart);int end=text.IndexOf(scopeEnd,start+scopeStart.Length,StringComparison.Ordinal);if(end<0)throw new IOException("Terre 接入范围终点不匹配，尚未更改安装："+scopeEnd);string scope=text.Substring(start,end-start);var regex=new Regex(pattern);var matches=regex.Matches(scope);if(matches.Count!=1)throw new IOException("Terre 接入位置不匹配，尚未更改安装："+pattern.Substring(0,Math.Min(45,pattern.Length)));return text.Substring(0,start)+regex.Replace(scope,replacement,1)+text.Substring(end);}
  public static string Patch(string source,string[] modules,object updateContext=null){
   if(source.Contains("function CodexVideoExport()")||source.Contains("const WebVideoPlus ="))throw new IOException("检测到未匹配记录的挂载，请先恢复 Terre 原版入口");
   string profile=HostProfile(source);
   bool v470=profile=="4.7.0"||profile=="4.7.1";
   source=TerreHostCompatibility.SingleLineReturn(source);
   string prefix="globalThis.WebVideoHostProfile="+J.Text(J.O("terreVersion",profile=="4.6.7-zip"?"4.6.7":profile,"supportsFigureDiff",profile!="4.6.4","transformFrom",profile!="4.6.4","animationV2",v470||profile=="4.6.6"||profile.StartsWith("4.6.7",StringComparison.Ordinal)))+";\n",marker="return jsxRuntimeExports.jsxs(TopbarTab,{children:[";int begin=source.IndexOf("function AddSentenceTab(){"),at=begin<0?-1:source.IndexOf(marker,begin);if(at<0||at-begin>16000)throw new IOException("Terre 工具栏结构不匹配");
   foreach(var patch in J.A(J.Read(HostAsset(profile,"product-ui/menu-patches.json"))))source=Once(source,J.S(patch,"find"),J.S(patch,"replace"));
   prefix+=File.ReadAllText(Path.Combine(Files.Root,"product-ui/editor-runtime.js")).Replace("__WEBVIDEO_CHARACTER_MAP_ENABLED__",ModuleCatalog.NeedsKernel(modules)?"true":"false").Replace("__WEBVIDEO_MODULES__",J.Text(modules))+"\n";
   prefix+="const WebVideoUpdateContext="+J.Text(updateContext??J.O("productVersion",ProductVersion,"engineId","","engineVersion",""))+";\n"+File.ReadAllText(Path.Combine(Files.Root,"product-ui/update-check.js"))+"\n";
   source=Once(source,"jsxRuntimeExports.jsx(FastPreviewTimeoutDialog,{})","jsxRuntimeExports.jsx(WebVideoRuntimeHost,{}),jsxRuntimeExports.jsx(FastPreviewTimeoutDialog,{})");
   if(ModuleCatalog.NeedsKernel(modules)){
    source=Once(source,"function Assets({","function WebVideoLocalAssets({");foreach(var patch in J.A(J.Read(v470?HostAsset(profile,"product-ui/shared-assets-patches.json"):Path.Combine(Files.Root,"product-ui/shared-assets-patches.json"))))source=RegexOnceInScope(source,J.S(patch,"scopeStart"),J.S(patch,"scopeEnd"),J.S(patch,"regex",Regex.Escape(J.S(patch,"find"))),J.S(patch,"replace"));prefix+=File.ReadAllText(Path.Combine(Files.Root,"product-ui/shared-assets.js")).Replace("__WEBVIDEO_SHARED_ENABLED__",modules.Contains("sharedAssets")?"true":"false")+"\n";
    foreach(var patch in J.A(J.Read(HostAsset(profile,"product-ui/character-map-patches.json"))))source=Once(source,J.S(patch,"find"),J.S(patch,"replace"));
    var tip=Regex.Match(source,@"jsxRuntimeExports\.jsx\((Tooltip(?:\$\d+)?),");if(!tip.Success)throw new IOException("未识别到 Terre 提示控件");
    foreach(var patch in J.A(J.Read(v470?HostAsset(profile,"product-ui/project-resources-patches.json"):Path.Combine(Files.Root,"product-ui/project-resources-patches.json"))))source=RegexOnceInScope(source,J.S(patch,"scopeStart"),J.S(patch,"scopeEnd"),J.S(patch,"regex",Regex.Escape(J.S(patch,"find"))),J.S(patch,"replace"));
    prefix+=File.ReadAllText(Path.Combine(Files.Root,"product-ui/project-resources.js")).Replace("__CODEX_TOOLTIP__",tip.Groups[1].Value)+"\n";
    prefix+=File.ReadAllText(Path.Combine(Files.Root,"integration/terre-export-component.js")).Replace("__CODEX_TOOLTIP__",tip.Groups[1].Value)+"\n";
   }
   if(modules.Any(m=>m.StartsWith("timeline"))){
    foreach(var patch in J.A(J.Read(HostAsset(profile,"timeline/patches.json")))){string pattern=J.S(patch,"regex");source=pattern!=""?RegexOnceInScope(source,J.S(patch,"scopeStart"),J.S(patch,"scopeEnd"),pattern,J.S(patch,"replace")):Once(source,J.S(patch,"find"),J.S(patch,"replace"));}
    string css=File.ReadAllText(Path.Combine(Files.Root,"timeline/timeline.css"));
    string host=File.ReadAllText(Path.Combine(Files.Root,"timeline/timeline-host.js")).Replace("__WEBVIDEO_MODULES__",J.Text(modules)).Replace("__WEBVIDEO_NAVIGATOR_VIEW__",modules.Contains("timelineNavigator")?File.ReadAllText(Path.Combine(Files.Root,"timeline/navigator.js")):"null").Replace("__WEBVIDEO_SELECTOR_VIEW__",modules.Contains("timelineSelector")?File.ReadAllText(Path.Combine(Files.Root,"timeline/selector.js")):"null");
    if(modules.Contains("timelineSelector"))host+="\n"+File.ReadAllText(Path.Combine(Files.Root,"timeline/selector-launcher.js"));
    prefix+="(()=>{const s=document.createElement('style');s.dataset.webvideoPlus='0.1.2';s.textContent="+J.Text(css)+";document.head.appendChild(s);})();\n"+File.ReadAllText(Path.Combine(Files.Root,"timeline/timeline-core.js"))+"\n"+host+"\n";
   }
   if(modules.Contains("projectCore")){
    source=Once(source,"jsxRuntimeExports.jsx(WebVideoTimelineHost,{})]","jsxRuntimeExports.jsx(WebVideoTimelineHost,{}),jsxRuntimeExports.jsx(WebVideoToolsHost,{})]");
    foreach(var name in new[]{"project-core.js","project-bridge.js","tools-host.js"})prefix+=File.ReadAllText(Path.Combine(Files.Root,"features/core",name)).Replace("__WEBVIDEO_MODULES__",J.Text(modules))+"\n";
    foreach(var feature in ModuleCatalog.Selectable.Where(m=>!new[]{"timelineNavigator","timelineSelector","exporter","layerExport","subtitles","compactGameTools","sharedAssets"}.Contains(m)&&modules.Contains(m)))prefix+=File.ReadAllText(Path.Combine(Files.Root,"features/modules",feature+".js"))+"\n";
    prefix+="(()=>{const s=document.createElement('style');s.textContent="+J.Text(File.ReadAllText(Path.Combine(Files.Root,"features/core/tools.css")))+";document.head.appendChild(s);})();\n";
   }
   if(ModuleCatalog.NeedsKernel(modules)){
    prefix+="function WebVideoExportHost(){return reactExports.createElement(CodexVideoExport,{hiddenLauncher:true});}\n";
    source=Once(source,"jsxRuntimeExports.jsx(FastPreviewTimeoutDialog,{})","jsxRuntimeExports.jsx(WebVideoExportHost,{}),jsxRuntimeExports.jsx(FastPreviewTimeoutDialog,{})");
   }
   bool compact=modules.Contains("compactGameTools"),editorTools=modules.Any(m=>ModuleCatalog.Selectable.Except(new[]{"timelineNavigator","timelineSelector","compactGameTools"}).Contains(m));
   if(compact||modules.Contains("presetEffects")){foreach(var patch in J.A(J.Read(HostAsset(profile,"product-ui/game-patches.json"))))if(compact||J.S(patch,"scope")=="presets")source=Once(source,J.S(patch,"find"),J.S(patch,"replace"));prefix+=File.ReadAllText(Path.Combine(Files.Root,"product-ui/game-tools.js")).Replace("__WEBVIDEO_MODULES__",J.Text(modules))+"\n";}
   if(Regex.IsMatch(prefix,@"__WEBVIDEO_[A-Z_]+__"))throw new IOException("前端配置存在未替换占位符，已停止安装。");
   if(!editorTools){prefix+="(()=>{const s=document.createElement('style');s.textContent="+J.Text(File.ReadAllText(Path.Combine(Files.Root,"product-ui/toolbar.css")))+";document.head.appendChild(s);})();\n";return Once(source,"function AddSentenceTab(){",prefix+"function AddSentenceTab(){");}
   string onScene=v470?"X":"dt",selectedTab=v470?"P":"tt",setTab=v470?"j":"ot";
   const string exportTab="jsxRuntimeExports.jsx(Tab,{value:\"export\",children:i18n._({id:\"v6FJm2\"})})";
   source=Once(source,exportTab,exportTab+",!"+onScene+"&&jsxRuntimeExports.jsx(Tab,{value:\"webvideoPlus\",children:\"WebVideo+\"})");
   string oldAddTab=selectedTab+"===\"addSentence\"&&jsxRuntimeExports.jsx(AddSentenceTab,{})";
   source=Once(source,oldAddTab,oldAddTab+","+selectedTab+"===\"webvideoPlus\"&&jsxRuntimeExports.jsx(WebVideoToolsTab,{})");
   begin=source.IndexOf("function AddSentenceTab(){");at=source.IndexOf(marker,begin);source=source.Insert(at+marker.Length,"jsxRuntimeExports.jsx(WebVideoToolsTab,{embedded:true}),");
   string oldAutoHide="!"+onScene+"&&"+selectedTab+"===\"addSentence\"&&"+setTab+"(d?void 0:\"config\")";
   source=Once(source,oldAutoHide,oldAutoHide.Replace("\"config\"","\"webvideoPlus\""));
   string autoShow=onScene+"&&"+selectedTab+"!==\"addSentence\"&&";
   source=Once(source,autoShow+"(d||"+setTab+"(\"addSentence\"))",autoShow+"(!d||"+selectedTab+"===\"webvideoPlus\")&&"+setTab+"(\"addSentence\")");
   prefix+=File.ReadAllText(Path.Combine(Files.Root,"product-ui/toolbar.js")).Replace("__WEBVIDEO_MODULES__",J.Text(modules))+"\n";
   prefix+="(()=>{const s=document.createElement('style');s.textContent="+J.Text(File.ReadAllText(Path.Combine(Files.Root,"product-ui/toolbar.css")))+";document.head.appendChild(s);})();\n";
   return Once(source,"function AddSentenceTab(){",prefix+"function AddSentenceTab(){");
  }

  static IOException ForceRequired(string message){return new IOException("[FORCE_AVAILABLE] "+message);}
  static bool OptionalRuntimeArtifact(string path){string name=Path.GetFileName(path.TrimEnd('\\','/'));return name.Equals("dist-types",StringComparison.OrdinalIgnoreCase)||name.EndsWith(".d.ts",StringComparison.OrdinalIgnoreCase)||name.EndsWith(".map",StringComparison.OrdinalIgnoreCase);}
  static int CopyRuntimeTree(string source,string target,bool optionalArtifacts){
   if(!optionalArtifacts){
    if(!SamePath(source,Path.Combine(Files.Root,"bin"))){Files.CopyTree(source,target);return 0;}
    Directory.CreateDirectory(target);
    foreach(var directory in Directory.GetDirectories(source)){if((File.GetAttributes(directory)&FileAttributes.ReparsePoint)!=0)throw new IOException("组件目录不能包含目录链接："+directory);Files.CopyTree(directory,Path.Combine(target,Path.GetFileName(directory)));}
    foreach(var file in Directory.GetFiles(source)){if(new[]{"ffmpeg.exe","ffprobe.exe"}.Contains(Path.GetFileName(file),StringComparer.OrdinalIgnoreCase))continue;Files.CopyFile(file,Path.Combine(target,Path.GetFileName(file)));}
    return 0;
   }
   if(!Directory.Exists(source))throw new IOException("AI 运行组件目录缺失："+source);
   if(Files.Within(source,target,true))throw new IOException("AI 运行组件副本必须位于源目录之外");
   Directory.CreateDirectory(target);int skipped=0;
   foreach(var directory in Directory.GetDirectories(source)){
    if((File.GetAttributes(directory)&FileAttributes.ReparsePoint)!=0)throw new IOException("AI 运行组件不能包含目录链接："+directory);
    if(OptionalRuntimeArtifact(directory)){skipped++;continue;}
    skipped+=CopyRuntimeTree(directory,Path.Combine(target,Path.GetFileName(directory)),true);
   }
   foreach(var file in Directory.GetFiles(source)){
    if(OptionalRuntimeArtifact(file)){skipped++;continue;}
    Files.CopyFile(file,Path.Combine(target,Path.GetFileName(file)));
   }
   return skipped;
  }
  static bool SamePath(string a,string b){if(string.IsNullOrWhiteSpace(a)||string.IsNullOrWhiteSpace(b))return false;return Files.Full(a).TrimEnd('\\','/').Equals(Files.Full(b).TrimEnd('\\','/'),StringComparison.OrdinalIgnoreCase);}
  static bool StrictlyWithin(string parent,string child){string p=Files.Full(parent).TrimEnd('\\','/'),x=Files.Full(child).TrimEnd('\\','/');return !x.Equals(p,StringComparison.OrdinalIgnoreCase)&&x.StartsWith(p+Path.DirectorySeparatorChar,StringComparison.OrdinalIgnoreCase);}
  static bool PatchedSource(string text){return (text??"").Contains("function CodexVideoExport()")||(text??"").Contains("const WebVideoPlus =")||(text??"").Contains("function WebVideoToolsHost");}
  static string RecoveryDir(string state){return Path.Combine(state,"recovery");}
  static string RecoveryMeta(string state){return Path.Combine(RecoveryDir(state),"recovery.json");}
  static bool HasExternalReferences(object previous,string state){
   string games=J.S(previous,"gamesRoot");if(!Directory.Exists(games))return false;
   string id=J.S(J.TryRead(Path.Combine(state,"user-data/shared-assets.json.http.json")),"id");
   foreach(string project in Directory.GetDirectories(games)){
    if((File.GetAttributes(project)&FileAttributes.ReparsePoint)!=0)continue;
    if(File.Exists(Path.Combine(project,".webvideo-engine.json")))return true;
    var roots=new Stack<string>();string scene=Path.Combine(project,"game/scene");if(Directory.Exists(scene))roots.Push(scene);
    var files=new List<string>{Path.Combine(project,"game/config.txt")};
    while(roots.Count>0){string folder=roots.Pop();if((File.GetAttributes(folder)&FileAttributes.ReparsePoint)!=0)continue;files.AddRange(Directory.GetFiles(folder,"*.txt"));foreach(string child in Directory.GetDirectories(folder))roots.Push(child);}
    foreach(string file in files){if(!File.Exists(file)||(File.GetAttributes(file)&FileAttributes.ReparsePoint)!=0)continue;string text=File.ReadAllText(file);if(text.Contains("__shared/")||id!=""&&text.Contains("/webvideo-shared/"+id+"/"))return true;}
   }return false;
  }
  static bool TryCleanBundle(string terre,string html,string preferred,bool scanAll,out string source,out string bundle){
   source=null;bundle=null;string publicDir=Path.Combine(terre,"public"),assets=Path.Combine(publicDir,"assets");
   var names=new List<string>();if(!string.IsNullOrWhiteSpace(preferred))names.Add(preferred);
   foreach(var entry in TerreHostCompatibility.Entries(html))names.Add("assets\\"+entry.FileName);
   if(scanAll&&Directory.Exists(assets))names.AddRange(Directory.GetFiles(assets,"*.js").Select(file=>"assets\\"+Path.GetFileName(file)));
   var seen=new HashSet<string>(StringComparer.OrdinalIgnoreCase);string fallbackSource=null,fallbackBundle=null;
   foreach(var name in names){string file;try{file=Path.IsPathRooted(name)?name:Files.Under(publicDir,name);}catch{continue;}if(!File.Exists(file)||!seen.Add(Files.Full(file)))continue;string candidate;try{candidate=File.ReadAllText(file);}catch{continue;}if(!candidate.Contains("function AddSentenceTab(){")||PatchedSource(candidate))continue;string relative=Path.GetFileName(file);if(TerreBaselines.ContainsValue(Files.HashText(candidate))){source=candidate;bundle=relative;return true;}if(fallbackSource==null){fallbackSource=candidate;fallbackBundle=relative;}}
   if(fallbackSource!=null){source=fallbackSource;bundle=fallbackBundle;return true;}return false;
  }
  static byte[] RecoveryIndex(string state){string file=Path.Combine(RecoveryDir(state),"index.html");if(!File.Exists(file))return null;try{string expected=J.S(J.TryRead(RecoveryMeta(state)),"originalIndexHash");if(expected!=""&&Files.Hash(file)!=expected)return null;return File.ReadAllBytes(file);}catch{return null;}}
  static string RecoveryExe(string state){string file=Path.Combine(RecoveryDir(state),"original.exe");return File.Exists(file)?file:null;}
  static byte[] ResolveOriginalIndex(string terre,string index,object manifest,string state,bool mounted,bool force){
   byte[] current=File.ReadAllBytes(index);if(!mounted)return current;string installedHash=J.S(manifest,"installedEntryHash"),originalFile=J.S(manifest,"originalEntry"),originalHash=J.S(manifest,"originalEntryHash"),originalText=J.S(manifest,"originalIndexText"),oldBundle=Path.GetFileName(J.S(manifest,"originalBundle")),installedBundle=Path.GetFileName(J.S(manifest,"installedBundle"));bool currentMatches=installedHash!=""&&Files.Hash(index)==installedHash;string currentHtml=Files.Utf8.GetString(current);
   Func<byte[]> surgical=()=>{
    if(oldBundle!=""){string candidate=Path.Combine(terre,"public","assets",oldBundle);if(File.Exists(candidate)){string clean=File.ReadAllText(candidate);if(clean.Contains("function AddSentenceTab(){")&&!PatchedSource(clean)){if(installedBundle!=""&&currentHtml.Contains(installedBundle))return Files.Utf8.GetBytes(currentHtml.Replace(installedBundle,oldBundle));}}}
    string source,bundle;if(TryCleanBundle(terre,currentHtml,oldBundle,true,out source,out bundle)){var refs=TerreHostCompatibility.Entries(currentHtml);foreach(var entry in refs){string name=entry.FileName;if(name.StartsWith("webvideo-plus-",StringComparison.OrdinalIgnoreCase)||name.StartsWith("video-export-",StringComparison.OrdinalIgnoreCase))return Files.Utf8.GetBytes(currentHtml.Replace(entry.RawUrl,entry.WithFileName(bundle)));}if(currentMatches&&refs.Length==1)return Files.Utf8.GetBytes(currentHtml.Replace(refs[0].RawUrl,refs[0].WithFileName(bundle)));}
    return null;
   };
   if(currentMatches){byte[] cleaned=surgical();if(cleaned!=null)return cleaned;if(originalFile!=""&&File.Exists(originalFile)&&(originalHash==""||Files.Hash(originalFile)==originalHash))return File.ReadAllBytes(originalFile);var recovery=RecoveryIndex(state);if(recovery!=null)return recovery;if(originalText!="")return Files.Utf8.GetBytes(originalText);if(!force)throw ForceRequired("Terre 原版入口备份缺失，且无法从现有文件自动重建。");}
   else {if(!force)throw ForceRequired("Terre 入口已被其他程序、更新或手动操作修改。");byte[] cleaned=surgical();if(cleaned!=null)return cleaned;}
   if(originalFile!=""&&File.Exists(originalFile))return File.ReadAllBytes(originalFile);var fallback=RecoveryIndex(state);if(fallback!=null)return fallback;if(originalText!="")return Files.Utf8.GetBytes(originalText);
   throw new IOException("强制操作仍无法找到可确认的 Terre 原版前端。当前文件未被覆盖，请先修复或重新安装 Terre。");
  }
  static void SaveRecovery(string state,string originalExe,byte[] originalIndex,string originalBundleFile,string originalBundleName){
   string root=RecoveryDir(state);if(Directory.Exists(root))Files.DeleteTree(state,root);Directory.CreateDirectory(root);string exeHash="";if(!string.IsNullOrWhiteSpace(originalExe)&&File.Exists(originalExe)){Files.CopyFile(originalExe,Path.Combine(root,"original.exe"));exeHash=Files.Hash(originalExe);}File.WriteAllBytes(Path.Combine(root,"index.html"),originalIndex);string bundleHash="";if(!string.IsNullOrWhiteSpace(originalBundleFile)&&File.Exists(originalBundleFile)){Files.CopyFile(originalBundleFile,Path.Combine(root,"original-bundle.js"));bundleHash=Files.Hash(originalBundleFile);}J.Write(RecoveryMeta(state),J.O("schemaVersion",1,"originalExeHash",exeHash,"originalIndexHash",Files.Hash(Path.Combine(root,"index.html")),"originalBundle",Path.GetFileName(originalBundleName),"originalBundleHash",bundleHash,"createdAt",DateTime.UtcNow.ToString("o")));
  }
  static readonly string[] OwnedStateNames={
   "config.json","settings.json","last-output.json","install.json","lifecycle-install.json","lifecycle.json","lifecycle.lock","lifecycle-control.json","runtime-session.json","service-state.json",".webvideo-data.json","legacy-user-data-import.json","automatic-backup.log","lifecycle.log","service.log","service-error.log","update-preferences.json","jobs","media","user-data","recovery","install-backup"
  }
  ;
#if LIFECYCLE_TESTS
  static Action<string> Fault=null;
#endif
  [Conditional("LIFECYCLE_TESTS")]
  static void Phase(string name){
#if LIFECYCLE_TESTS
   if(Fault!=null)Fault(name);
#endif
  }
  static void CheckCancellation(){
   string file=App.Arg("--cancel-file");
   if(file!=""&&File.Exists(file))throw new OperationCanceledException("已取消");
  }
  static bool ProtectedState(string state,string terre,string games){
   string full=Files.Full(state).TrimEnd('\\','/');
   string[] protectedRoots={
    terre,games,Environment.GetFolderPath(Environment.SpecialFolder.UserProfile),Environment.GetFolderPath(Environment.SpecialFolder.Windows),Environment.GetFolderPath(Environment.SpecialFolder.System)
   }
   ;
   return SamePath(full,Path.GetPathRoot(full))||protectedRoots.Where(x=>!string.IsNullOrWhiteSpace(x)).Any(x=>Files.Within(full,x,true));
  }
  static void RemoveEmptyOwnedDirectory(string directory){if(Directory.Exists(directory)&&(File.GetAttributes(directory)&FileAttributes.ReparsePoint)==0&&!Directory.EnumerateFileSystemEntries(directory).Any())Directory.Delete(directory);}
  static void RemoveKnownFiles(string directory,Func<string,bool> owned){if(!Directory.Exists(directory)||(File.GetAttributes(directory)&FileAttributes.ReparsePoint)!=0)return;foreach(string file in Directory.GetFiles(directory))if(owned(Path.GetFileName(file)))File.Delete(file);RemoveEmptyOwnedDirectory(directory);}
  static void RemoveOwnedState(string state,bool portable=false){
   foreach(string name in OwnedStateNames){string path=Files.Under(state,name);if(File.Exists(path))File.Delete(path);}
   string jobs=Path.Combine(state,"jobs");if(Directory.Exists(jobs)&&(File.GetAttributes(jobs)&FileAttributes.ReparsePoint)==0){foreach(string directory in Directory.GetDirectories(jobs)){Guid id;if((File.GetAttributes(directory)&FileAttributes.ReparsePoint)!=0||!Guid.TryParse(Path.GetFileName(directory),out id))continue;var request=J.TryRead(Path.Combine(directory,"request.json"));Guid recorded;if(Guid.TryParse(J.S(request,"id"),out recorded)&&recorded==id&&(SamePath(J.S(request,"recordDir"),directory)||J.S(request,"sourceSnapshot")!=""&&Files.Within(directory,J.S(request,"sourceSnapshot"))))Files.DeleteTree(jobs,directory);}RemoveEmptyOwnedDirectory(jobs);}
   string media=Path.Combine(state,"media");if(Directory.Exists(media)&&(File.GetAttributes(media)&FileAttributes.ReparsePoint)==0){foreach(string metadata in Directory.GetFiles(media,"*.json")){Guid id,recorded;var item=J.TryRead(metadata);string dataFile=J.S(item,"file");if(!Guid.TryParse(Path.GetFileNameWithoutExtension(metadata),out id)||!Guid.TryParse(J.S(item,"id"),out recorded)||id!=recorded||dataFile==""||!Files.Within(media,dataFile)||!Guid.TryParse(Path.GetFileNameWithoutExtension(dataFile),out recorded)||recorded!=id||!new[]{".mp3",".wav",".ogg",".flac",".m4a",".aac",".webm"}.Contains(Path.GetExtension(dataFile).ToLowerInvariant()))continue;if(File.Exists(dataFile))File.Delete(dataFile);File.Delete(metadata);}RemoveEmptyOwnedDirectory(media);}
   string user=Path.Combine(state,"user-data");foreach(var entry in new[]{new[]{"character-map","characters.json","characters.before-reset-"},new[]{"anogo-actions","actions.json","actions.before-reset-"},new[]{"filters","filters.json",""},new[]{"preset-effects","effects.json",""},new[]{"ai","providers.json",""}}){string[] item=entry;RemoveKnownFiles(Path.Combine(user,item[0]),name=>name==item[1]||item[2]!=""&&name.StartsWith(item[2],StringComparison.Ordinal)&&name.EndsWith(".json",StringComparison.OrdinalIgnoreCase)||item[0]=="ai"&&name=="model-lists.json");}if(portable)RemoveKnownFiles(user,name=>new[]{"shared-assets.json","shared-assets.json.http.json","external-engines.json"}.Contains(name));else RemoveEmptyOwnedDirectory(user);
   RemoveKnownFiles(Path.Combine(state,"recovery"),name=>new[]{"recovery.json","original.exe","index.html","original-bundle.js"}.Contains(name));
   foreach(string file in Directory.GetFiles(state,"settings.json.invalid-*.json"))File.Delete(file);
   RemoveEmptyOwnedDirectory(state);
  }
  static void RequirePlainDirectories(string root){
   if(!Directory.Exists(root))return;
   if((File.GetAttributes(root)&FileAttributes.ReparsePoint)!=0)throw new IOException("数据目录不能包含目录链接："+root);
   foreach(string child in Directory.GetDirectories(root))RequirePlainDirectories(child);
  }
  static string[] CaptureMigrationFiles(string target){
   RequirePlainDirectories(target);
   return Directory.Exists(target)?Directory.GetFiles(target,"*",SearchOption.AllDirectories).Concat(Directory.GetDirectories(target,"*",SearchOption.AllDirectories)).Select(Files.Full).ToArray():new string[0];
  }
  static void RollbackMigration(string state,string source,string[] retained){
   if(!Directory.Exists(source))return;
   var keep=new HashSet<string>(retained,StringComparer.OrdinalIgnoreCase);
   string prefix=Files.Full(source).TrimEnd('\\','/')+Path.DirectorySeparatorChar;
   foreach(string original in Directory.GetFiles(source,"*",SearchOption.AllDirectories)){
    string file=Files.Under(state,Files.Full(original).Substring(prefix.Length));
    if(keep.Contains(Files.Full(file))||!File.Exists(file))continue;
    if(Files.Hash(file)!=Files.Hash(original))throw new IOException("迁移副本已变化，已保留："+file);
    File.Delete(file);
   }
   foreach(string original in Directory.GetDirectories(source,"*",SearchOption.AllDirectories).OrderByDescending(x=>x.Length)){
    string dir=Files.Under(state,Files.Full(original).Substring(prefix.Length));
    if(!keep.Contains(Files.Full(dir))&&Directory.Exists(dir)&&!Directory.EnumerateFileSystemEntries(dir).Any())Directory.Delete(dir);
   }
   if(!Directory.EnumerateFileSystemEntries(state).Any())Directory.Delete(state);
  }
  static string TreeHash(string root){
   if(!Directory.Exists(root))return "";
   var entries=Directory.GetFiles(root,"*",SearchOption.AllDirectories).OrderBy(x=>x,StringComparer.OrdinalIgnoreCase).Select(file=>file.Substring(root.Length).Replace('\\','/')+":"+Files.Hash(file));
   return Files.HashText(string.Join("\n",entries));
  }
  static void SaveInstallTransaction(string transaction,Dictionary<string,byte[]> before,string terre,string state,string addon,string stage,string retired){
   var entries=new List<object>();
   int index=0;
   foreach(var pair in before){
    string copy="file-"+(index++)+".bin";
    if(pair.Value!=null)File.WriteAllBytes(Path.Combine(transaction,copy),pair.Value);
    entries.Add(J.O("target",pair.Key,"copy",copy,"existed",pair.Value!=null,"hash",pair.Value==null?"":Files.Hash(Path.Combine(transaction,copy))));
   }
   J.Write(Path.Combine(transaction,"transaction.json"),J.O("schemaVersion",1,"state","prepared","terreDir",terre,"stateDir",state,"entries",entries,"addon",addon,"stage",stage,"retired",retired,"oldTreeHash",TreeHash(addon),"newTreeHash",TreeHash(stage),"hadRecovery",Directory.Exists(RecoveryDir(state))));
  }
  static string ByteHash(byte[] bytes){
   if(bytes==null)return "";
   using(var sha=System.Security.Cryptography.SHA256.Create())return BitConverter.ToString(sha.ComputeHash(bytes)).Replace("-","").ToLowerInvariant();
  }
  static void ExpectInstallWrite(string transaction,string target,byte[] bytes){
   string journal=Path.Combine(transaction,"transaction.json");
   var doc=J.D(J.Read(journal));
   foreach(var entry in J.A(J.Get(doc,"entries")))if(SamePath(J.S(entry,"target"),target))J.D(entry)["expectedAfter"]=ByteHash(bytes);
   J.Write(journal,doc);
  }
  static void WriteInstallJson(string transaction,string file,object value){
   ExpectInstallWrite(transaction,file,Files.Utf8.GetBytes(J.Text(value)));
   J.Write(file,value);
  }
  static void RequireRecoverableFile(object entry,string transaction){
   string target=J.S(entry,"target"),current=File.Exists(target)?Files.Hash(target):"";
   if(current!=J.S(entry,"hash")&&current!=J.S(entry,"expectedAfter"))throw new IOException("恢复目标已被更改，副本保留于 "+transaction+"："+target);
  }
  static bool HasInstallRecovery(string state){
   string root=Path.Combine(state,"transactions");
   return Directory.Exists(root)&&Directory.GetDirectories(root).Any(dir=>File.Exists(Path.Combine(dir,"transaction.json")));
  }
  static void RecoverInstallTransactions(string state,string terre){
   string root=Path.Combine(state,"transactions");
   if(!Directory.Exists(root))return;
   foreach(string transaction in Directory.GetDirectories(root)){
    string file=Path.Combine(transaction,"transaction.json");
    if(!File.Exists(file))continue;
    var doc=J.Read(file);
    if(J.N(doc,"schemaVersion")!=1||!SamePath(J.S(doc,"terreDir"),terre)||!SamePath(J.S(doc,"stateDir"),state))throw new IOException("安装恢复记录归属无效："+transaction);
    if(J.S(doc,"state")=="committed"){
     Files.DeleteTree(state,transaction);
     continue;
    }
    string addon=J.S(doc,"addon"),stage=J.S(doc,"stage"),retired=J.S(doc,"retired"),oldHash=J.S(doc,"oldTreeHash"),newHash=J.S(doc,"newTreeHash");
    if(!SamePath(addon,Files.Under(terre,"video-export"))||!Files.Within(terre,stage)||!Path.GetFileName(stage).StartsWith("video-export.next-")||!Files.Within(terre,retired)||!Path.GetFileName(retired).StartsWith("video-export.replaced-"))throw new IOException("安装恢复目录无效："+transaction);
    var entries=J.A(J.Get(doc,"entries"));
    foreach(var entry in entries){
     string target=J.S(entry,"target"),copy=J.S(entry,"copy");
     if(!Files.Within(terre,target)&&!Files.Within(state,target)&&Path.GetFileName(target)!="instances.json")throw new IOException("安装恢复目标无效："+transaction);
     if(Path.GetFileName(copy)!=copy||J.B(entry,"existed")&&(!File.Exists(Files.Under(transaction,copy))||Files.Hash(Files.Under(transaction,copy))!=J.S(entry,"hash")))throw new IOException("安装恢复副本校验失败："+transaction);
     RequireRecoverableFile(entry,transaction);
    }
    if(Directory.Exists(retired)){
     if(TreeHash(retired)!=oldHash||Directory.Exists(addon)&&TreeHash(addon)!=newHash)throw new IOException("安装恢复目录已变化："+transaction);
     if(Directory.Exists(addon))Files.DeleteTree(terre,addon);
     Directory.Move(retired,addon);
    }
    else if(oldHash==""){
     if(Directory.Exists(addon)){
      if(TreeHash(addon)!=newHash)throw new IOException("安装目录已变化："+transaction);
      Files.DeleteTree(terre,addon);
     }
    }
    else if(TreeHash(addon)!=oldHash)throw new IOException("原组件恢复目录缺失："+transaction);
    foreach(var entry in entries){
     string target=J.S(entry,"target");
     if(J.B(entry,"existed"))Files.AtomicBytes(target,File.ReadAllBytes(Files.Under(transaction,J.S(entry,"copy"))));
     else if(File.Exists(target))File.Delete(target);
    }
    if(Directory.Exists(RecoveryDir(state)))Files.DeleteTree(state,RecoveryDir(state));
    string prior=Path.Combine(transaction,"recovery-old");
    if(J.B(doc,"hadRecovery")&&Directory.Exists(prior))Files.CopyTree(prior,RecoveryDir(state));
    if(Directory.Exists(stage)){
     if(TreeHash(stage)!=newHash)throw new IOException("临时组件已变化："+transaction);
     Files.DeleteTree(terre,stage);
    }
    Files.DeleteTree(state,transaction);
   }
  }
  static void CopyStateVerified(string source,string target){
   RequirePlainDirectories(source);RequirePlainDirectories(target);Directory.CreateDirectory(target);if(!Directory.Exists(source))return;string prefix=Files.Full(source).TrimEnd('\\','/')+Path.DirectorySeparatorChar;
   foreach(var dir in Directory.GetDirectories(source,"*",SearchOption.AllDirectories)){if((File.GetAttributes(dir)&FileAttributes.ReparsePoint)!=0)throw new IOException("WebVideo+ 数据目录不能包含目录链接："+dir);string relative=Files.Full(dir).Substring(prefix.Length),copy=Path.Combine(target,relative);if(File.Exists(copy))throw new IOException("目标数据目录存在与 WebVideo+ 子目录冲突的同名文件："+relative);}
   foreach(var file in Directory.GetFiles(source,"*",SearchOption.AllDirectories)){if((File.GetAttributes(file)&FileAttributes.ReparsePoint)!=0)continue;string relative=Files.Full(file).Substring(prefix.Length),copy=Path.Combine(target,relative);if(Directory.Exists(copy))throw new IOException("目标数据目录存在与 WebVideo+ 文件冲突的同名目录："+relative);if(File.Exists(copy))throw new IOException("目标数据目录已有不同内容的同名文件，未覆盖："+relative);}
   Files.CopyTree(source,target);
   foreach(var file in Directory.GetFiles(source,"*",SearchOption.AllDirectories)){if((File.GetAttributes(file)&FileAttributes.ReparsePoint)!=0)continue;string relative=Files.Full(file).Substring(prefix.Length),copy=Path.Combine(target,relative);if(!File.Exists(copy)||new FileInfo(copy).Length!=new FileInfo(file).Length||Files.Hash(copy)!=Files.Hash(file))throw new IOException("WebVideo+ 数据目录迁移校验失败："+relative);}
   foreach(var transient in new[]{"lifecycle.lock","lifecycle-control.json","service-state.json","runtime-session.json"}){string file=Path.Combine(target,transient);if(File.Exists(file))File.Delete(file);}RelocateJobStatePaths(source,target);
  }
  static object RelocateStateValue(object value,string source,string target){
   if(value is string){string text=(string)value;try{string full=Files.Full(text),root=Files.Full(source).TrimEnd('\\','/');if(full.Equals(root,StringComparison.OrdinalIgnoreCase))return Files.Full(target);string prefix=root+Path.DirectorySeparatorChar;if(full.StartsWith(prefix,StringComparison.OrdinalIgnoreCase))return Path.Combine(Files.Full(target),full.Substring(prefix.Length));}catch{}return value;}
   var dict=value as Dictionary<string,object>;if(dict!=null){foreach(var key in dict.Keys.ToArray())dict[key]=RelocateStateValue(dict[key],source,target);return dict;}var array=value as object[];if(array!=null){for(int i=0;i<array.Length;i++)array[i]=RelocateStateValue(array[i],source,target);return array;}var list=value as List<object>;if(list!=null){for(int i=0;i<list.Count;i++)list[i]=RelocateStateValue(list[i],source,target);return list;}return value;
  }
  static void RelocateJobStatePaths(string source,string target){
   string jobs=Path.Combine(target,"jobs");if(!Directory.Exists(jobs))return;foreach(var dir in Directory.GetDirectories(jobs))foreach(var name in new[]{"request.json","status.json"}){string file=Path.Combine(dir,name);if(!File.Exists(file))continue;try{var data=RelocateStateValue(J.Read(file),source,target);J.Write(file,data);}catch(Exception e){throw new IOException("迁移任务记录路径失败："+file,e);}}
  }
  static void CleanupWorkCaches(object config,string state){
   string jobs=Path.Combine(state,"jobs");if(Directory.Exists(jobs))foreach(var record in Directory.GetDirectories(jobs)){var request=J.TryRead(Path.Combine(record,"request.json"));if(request==null)continue;string root=J.S(request,"cacheRoot"),target=J.S(request,"jobDir");if(root!=""&&target!=""&&StrictlyWithin(root,target)&&Directory.Exists(target))try{Files.DeleteTree(root,target);}catch{}}
   string work=J.S(config,"workDir");if(work!=""&&Directory.Exists(work)){foreach(var file in Directory.GetFiles(work).Where(x=>Path.GetFileName(x).StartsWith(".webvideo-",StringComparison.OrdinalIgnoreCase)))try{File.Delete(file);}catch{}try{if(!Directory.EnumerateFileSystemEntries(work).Any())Directory.Delete(work);}catch{}}
   if(Directory.Exists(jobs))foreach(var job in Directory.GetDirectories(jobs)){foreach(var name in new[]{"parts","planning","music-snapshot","subtitle-snapshot","imported-music"}){string dir=Path.Combine(job,name);if(Directory.Exists(dir))try{Files.DeleteTree(job,dir);}catch{}}foreach(var name in new[]{"audio.wav","concat.txt","mix.log","subtitle.log"}){string file=Path.Combine(job,name);if(File.Exists(file))try{File.Delete(file);}catch{}}}
   string media=Path.Combine(state,"media");if(Directory.Exists(media))try{Files.DeleteTree(state,media);}catch{}
  }
  static void DeleteOwnedData(string state,string terre){
   if(string.IsNullOrWhiteSpace(state)||!Directory.Exists(state))return;var config=PortablePaths.LoadConfig(J.TryRead(Path.Combine(state,"config.json")),terre);var marker=J.TryRead(Path.Combine(state,".webvideo-data.json"));bool owned=config!=null&&SamePath(J.S(config,"terreDir"),terre)||marker!=null&&SamePath(J.B(config,"portable")?PortablePaths.Resolve(terre,J.S(marker,"terreDir")):J.S(marker,"terreDir"),terre);if(!owned){Console.WriteLine("无法确认数据目录仅属于当前 WebVideo+ 实例，已保留："+state);return;}string games=J.S(config,"gamesRoot");if(ProtectedState(state,terre,games)){Console.WriteLine("数据目录位于高风险根目录，已保留目录本身，避免递归删除外部文件："+state);return;}RemoveOwnedState(state,J.B(config,"portable"));
  }
  static void CleanupProjectMetadata(string gamesRoot){
   if(string.IsNullOrWhiteSpace(gamesRoot)||!Directory.Exists(gamesRoot))return;foreach(var game in Directory.GetDirectories(gamesRoot)){string meta=Path.Combine(game,".webvideo-plus");if(Directory.Exists(meta))try{Files.DeleteTree(game,meta);}catch{}string music=Path.Combine(game,"video-project.json");if(File.Exists(music))try{File.Delete(music);}catch{}}
  }
  static void UpdateInstallRegistry(string installCache,string terre,string state,bool add,string transaction="",bool portable=false){
   if(string.IsNullOrWhiteSpace(installCache))return;installCache=Files.Full(installCache);Directory.CreateDirectory(installCache);string file=Path.Combine(installCache,"instances.json");var map=new Dictionary<string,object>(StringComparer.OrdinalIgnoreCase);
   if(portable){
    if(add){var local=J.O("schemaVersion",1,"instances",new[]{J.O("terreDir",".","stateDir",PortablePaths.Store(terre,state))});if(transaction!="")WriteInstallJson(transaction,file,local);else J.Write(file,local);}
    else if(File.Exists(file)){if(transaction!="")ExpectInstallWrite(transaction,file,null);File.Delete(file);}
    return;
   }
   Action<string,string> remember=(t,s)=>{try{t=Files.Full(t);s=Files.Full(s);if(!Directory.Exists(t)||!File.Exists(Path.Combine(s,"config.json")))return;map[t]=J.O("terreDir",t,"stateDir",s);}catch{}};
   var existing=J.TryRead(file);foreach(var item in J.A(J.Get(existing,"instances")))remember(J.S(item,"terreDir"),J.S(item,"stateDir"));
   string defaultRoot=Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),"WebGALVideoExporter"),instances=Path.Combine(defaultRoot,"instances");if(Directory.Exists(instances))foreach(var dir in Directory.GetDirectories(instances)){var cfg=J.TryRead(Path.Combine(dir,"config.json"));string root=J.S(cfg,"installCacheDir",defaultRoot);try{if(SamePath(root,installCache))remember(J.S(cfg,"terreDir"),dir);}catch{}}
   string key=Files.Full(terre);if(add)map[key]=J.O("terreDir",key,"stateDir",Files.Full(state));else map.Remove(key);
   if(map.Count==0){if(File.Exists(file)){if(transaction!="")ExpectInstallWrite(transaction,file,null);File.Delete(file);}}else {var value=J.O("schemaVersion",1,"instances",map.Values.ToArray(),"updatedAt",DateTime.UtcNow.ToString("o"));if(transaction!="")WriteInstallJson(transaction,file,value);else J.Write(file,value);}
  }
  public static async Task Run(){
   string command=App.Args.FirstOrDefault()??"help",terre=Files.Full(App.Arg("--terre-dir","."));
   if(command=="modules"){Console.WriteLine(J.Text(J.O("selectable",ModuleCatalog.Selectable,"labels",ModuleCatalog.Labels,"dependencies",ModuleCatalog.Graph())));return;}
   if(command=="launch"){var launchRecord=J.Read(ProductFile(terre));Process.Start(new ProcessStartInfo(Files.Under(terre,J.S(launchRecord,"exeName"))){UseShellExecute=true,WorkingDirectory=terre});return;}
   if(command!="install"&&command!="uninstall")throw new ArgumentException("使用 install / uninstall / launch --terre-dir DIR");
   CheckCancellation();bool force=App.Arg("--force","false")=="true",deleteCache=App.Arg("--delete-cache","false")=="true",deleteData=App.Arg("--delete-data","false")=="true";
   var requestedModules=command=="uninstall"?new string[0]:App.Arg("--modules",string.Join(",",ModuleCatalog.Advanced)).Split(',').Where(x=>x!="").Distinct().ToArray();requestedModules=ModuleCatalog.Normalize(requestedModules);var modules=ModuleCatalog.Resolve(requestedModules);bool export=ModuleCatalog.NeedsKernel(modules),timeline=modules.Contains("timelineCore");
   var installedMode=J.TryRead(ProductFile(terre))??J.TryRead(Path.Combine(terre,"video-export-wrapper.json"));
   string requestedMode=App.Arg("--portable","");
   bool portable=installedMode!=null?J.B(installedMode,"portable"):requestedMode=="true";
   if(command=="install"&&installedMode!=null&&requestedMode!=""&&(requestedMode=="true")!=portable)
    throw new IOException("已安装的 WebVideo+ 无法更换安装方式。请先卸载，再重新安装。");
   string discoveredState=portable?PortablePaths.State(terre):Files.Full(State(terre));
   string requestedState=portable?discoveredState:Files.Full(App.Arg("--state-dir",discoveredState)),state=requestedState;bool requestedHasState=File.Exists(Path.Combine(requestedState,"config.json"));string sourceState=command=="uninstall"?requestedState:!SamePath(requestedState,discoveredState)&&requestedHasState?requestedState:discoveredState;
   if(HasInstallRecovery(sourceState)){var recoveryConfig=PortablePaths.LoadConfig(J.TryRead(Path.Combine(sourceState,"config.json")),terre);if(recoveryConfig!=null)await Integration.StopInstance(recoveryConfig);RecoverInstallTransactions(sourceState,terre);}string oldConfigFile=Path.Combine(sourceState,"config.json"),oldManifestFile=Path.Combine(sourceState,"install.json"),oldLifeFile=Path.Combine(sourceState,"lifecycle-install.json");
   string index=Path.Combine(terre,"public/index.html"),assets=Path.Combine(terre,"public/assets"),addon=Files.Under(terre,"video-export"),wrapperFile=Path.Combine(terre,"video-export-wrapper.json");if(!File.Exists(index))throw new IOException("缺少 Terre public/index.html");
   var product=J.TryRead(ProductFile(terre));var manifest=J.TryRead(oldManifestFile);var previous=PortablePaths.LoadConfig(J.TryRead(oldConfigFile),terre);if(portable&&J.S(manifest,"originalEntry")!="")J.D(manifest)["originalEntry"]=PortablePaths.Resolve(terre,J.S(manifest,"originalEntry"));var life=J.TryRead(oldLifeFile);if(previous!=null&&J.S(previous,"terreDir")!=""&&!SamePath(J.S(previous,"terreDir"),terre))throw new IOException("所选 WebVideo+ 数据目录属于另一份 Terre，未更改文件。");bool wrapped=File.Exists(wrapperFile),mounted=product!=null||wrapped||manifest!=null||life!=null;
   if(!export&&HasExternalReferences(previous,sourceState))throw new IOException("已有项目引用外部资源；请先将引用复制到项目，再拆卸本机服务。");if(previous!=null)await Integration.StopInstance(previous);
   if(portable)PortablePaths.RebaseJobs(terre,state);
   bool migrated=false,migrationStarted=false,migrationPublished=false;string[] retainedMigrationFiles=new string[0];try{
    if(!SamePath(state,sourceState)){
     string full=Files.Full(state).TrimEnd('\\','/'),drive=Path.GetPathRoot(full).TrimEnd('\\','/');if(full.Equals(drive,StringComparison.OrdinalIgnoreCase)||Files.Within(terre,full,true)||Files.Within(full,terre,true))Console.WriteLine("警告：WebVideo+ 数据目录使用了高风险位置，将按用户选择继续；若存在同名文件冲突则停止迁移而不覆盖："+state);
     if(Files.Within(sourceState,state,true)||Files.Within(state,sourceState,true))throw new IOException("数据迁移目录不能互相包含");retainedMigrationFiles=CaptureMigrationFiles(state);migrationStarted=true;CopyStateVerified(sourceState,state);migrated=true;Phase("state-copied");
    }else Directory.CreateDirectory(state);
    string configFile=Path.Combine(state,"config.json"),manifestFile=Path.Combine(state,"install.json"),lifeFile=Path.Combine(state,"lifecycle-install.json");
    byte[] originalEntry=ResolveOriginalIndex(terre,index,manifest,sourceState,mounted,force);string html=Files.Utf8.GetString(originalEntry),source=null,bundleName=Path.GetFileName(J.S(manifest,"originalBundle"));if(bundleName=="")bundleName=Path.GetFileName(J.S(J.TryRead(RecoveryMeta(sourceState)),"originalBundle"));string recoveryBundle="";if(bundleName!=""&&!File.Exists(Path.Combine(assets,bundleName))){var recoveryMeta=J.TryRead(RecoveryMeta(sourceState));string candidate=Path.Combine(RecoveryDir(sourceState),"original-bundle.js");if(File.Exists(candidate)&&J.S(recoveryMeta,"originalBundleHash")!=""&&Files.Hash(candidate)==J.S(recoveryMeta,"originalBundleHash"))recoveryBundle=candidate;}
    if(modules.Length>0){
     if(recoveryBundle!=""){source=File.ReadAllText(recoveryBundle);}else if(!TryCleanBundle(terre,html,bundleName,force,out source,out bundleName)){if(!force)throw ForceRequired("无法从记录的 Terre 原版入口找到可安装的前端文件。");throw new IOException("强制修复仍无法识别 Terre 原版前端文件，未更改安装。");}
     string sourceHash=Files.HashText(source);bool exactBaseline=TerreBaselines.ContainsValue(sourceHash);if(!exactBaseline)Console.WriteLine("前端哈希与已知 Terre 4.6.4–4.7.1 基线不同；正在使用结构锚点兼容性校验。");try{source=Patch(source,modules,UpdateContext(terre));}catch(IOException e){if(!exactBaseline&&!force)throw new IOException("前端结构接入位置不匹配，安装未更改："+e.Message);throw;}
    }else if(string.IsNullOrWhiteSpace(bundleName)){string ignored;if(!TryCleanBundle(terre,html,"",true,out ignored,out bundleName))bundleName="";}
    string exeName=J.S(product,"exeName",J.S(life,"exeName",""));if(exeName==""){foreach(var name in new[]{"WebGAL_Terre.exe","WebGAL Terre.exe"})if(File.Exists(Path.Combine(terre,name))){exeName=name;break;}if(exeName==""){var matches=Directory.GetFiles(terre,"*.exe").Where(f=>Regex.Replace(Path.GetFileNameWithoutExtension(f),@"[\s_-]+","").Equals("WebGALTerre",StringComparison.OrdinalIgnoreCase)).ToArray();if(matches.Length==1)exeName=Path.GetFileName(matches[0]);}if(exeName=="")throw new IOException("未找到 Terre 主程序（支持 WebGAL_Terre.exe / WebGAL Terre.exe）");}
    string exe=Files.Under(terre,exeName),originalName=J.S(life,"originalName",Path.GetFileNameWithoutExtension(exeName)+".video-original.exe"),original=Files.Under(terre,originalName),recordedOriginalHash=J.S(life,"originalHash"),recordedWrapperHash=J.S(life,"wrapperHash");
    string recoveryOriginal="";bool originalValid=File.Exists(original)&&(recordedOriginalHash==""||Files.Hash(original)==recordedOriginalHash),wrapperValid=File.Exists(exe)&&(recordedWrapperHash==""||Files.Hash(exe)==recordedWrapperHash);
    if(wrapped&&life==null&&!force)throw ForceRequired("Terre 启动程序的安装校验记录缺失。");
    if(!wrapped&&life!=null&&originalValid&&wrapperValid&&!force)throw ForceRequired("WebVideo+ 挂载标记缺失，但仍检测到已记录的启动器和原程序副本。");
    if(life!=null&&!originalValid){string candidate=RecoveryExe(sourceState);var recoveryMeta=J.TryRead(RecoveryMeta(sourceState));string expected=J.S(recoveryMeta,"originalExeHash");if(candidate!=null&&expected!=""&&Files.Hash(candidate)==expected&&(recordedOriginalHash==""||recordedOriginalHash==expected)){recoveryOriginal=candidate;originalValid=true;}}
    if(wrapped&&(!originalValid||!wrapperValid)){
     if(!force)throw ForceRequired("Terre 启动程序或原版备份与安装记录不一致。");
     if(!originalValid){if(File.Exists(original)){originalValid=true;Console.WriteLine("强制模式：接受现有 Terre 原程序备份。");}else if(File.Exists(exe)&&!wrapperValid){recoveryOriginal=exe;originalValid=true;Console.WriteLine("强制模式：当前 Terre 主程序不像已记录的 WebVideo+ 启动器，已将其作为新的原程序备份。");}else throw new IOException("强制修复仍找不到可恢复的 Terre 原程序。请重新安装 Terre 后再试。");}
    }
    if(!wrapped&&life!=null&&wrapperValid&&!originalValid&&force)throw new IOException("检测到 Terre 主程序仍与已记录的 WebVideo+ 启动器一致，但原程序备份和恢复副本都已丢失。为避免把 WebVideo+ 启动器误当作 Terre 原程序，请先修复或重新安装 Terre。");
    bool managedLauncher=wrapped||life!=null&&originalValid&&wrapperValid;
    if(!wrapped&&File.Exists(original)&&!managedLauncher&&!force)throw ForceRequired("发现未匹配安装记录的 Terre 原程序备份。");
    if(!File.Exists(exe)&&!(force&&originalValid))throw new IOException("Terre 主程序不存在。");
    string url=App.Arg("--terre-url",J.S(previous,"terreUrl","http://localhost:3001"));Uri uri;if(!Uri.TryCreate(url,UriKind.Absolute,out uri)||!new[]{"localhost","127.0.0.1"}.Contains(uri.Host))throw new IOException("Terre 地址必须是本机地址");
    string gamesRoot=Files.Full(App.Arg("--games-root",J.S(previous,"gamesRoot",TerreUserData.GamesRoot(terre)))),outputDir=Files.Full(App.Arg("--output-dir",J.S(previous,"outputDir",Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.MyVideos),"WebGAL Exports")))),workDir=Files.Full(App.Arg("--work-dir",J.S(previous,"workDir",Path.Combine(outputDir,".webvideo-cache")))),installCacheDir=Files.Full(App.Arg("--install-cache-dir",J.S(previous,"installCacheDir",Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),"WebGALVideoExporter"))));bool keepRecovery=App.Arg("--keep-recovery",J.B(previous,"keepRecoveryBackup",true)?"true":"false")!="false";
    if(portable){outputDir=PortablePaths.Output(terre);workDir=Path.Combine(outputDir,".webvideo-cache");installCacheDir=PortablePaths.Data(terre);}
    foreach(var path in new[]{state,workDir,installCacheDir}){string full=Files.Full(path).TrimEnd('\\','/'),drive=Path.GetPathRoot(full).TrimEnd('\\','/');if(full.Equals(drive,StringComparison.OrdinalIgnoreCase)||SamePath(full,terre)||SamePath(full,gamesRoot))Console.WriteLine("警告：WebVideo+ 数据或缓存目录使用了高风险根目录，将继续操作并在清理时采用保守策略："+path);}if(SamePath(state,workDir)||SamePath(state,installCacheDir)||SamePath(workDir,installCacheDir)||StrictlyWithin(state,workDir)||StrictlyWithin(workDir,state)||StrictlyWithin(installCacheDir,workDir)||StrictlyWithin(workDir,installCacheDir)||!portable&&StrictlyWithin(state,installCacheDir))Console.WriteLine("警告：WebVideo+ 存储目录存在重叠，将继续操作；清理时只处理能够确认归属的内容。");
    Directory.CreateDirectory(state);Directory.CreateDirectory(workDir);Directory.CreateDirectory(installCacheDir);if(File.Exists(exe))using(var access=new FileStream(exe,FileMode.Open,FileAccess.ReadWrite,FileShare.None)){}
    string stage=Files.Under(terre,"video-export.next-"+Guid.NewGuid().ToString("N")),retired=Files.Under(terre,"video-export.replaced-"+Guid.NewGuid().ToString("N"));
    if(modules.Length>0){Directory.CreateDirectory(stage);if(export){foreach(var directory in Directory.GetDirectories(Files.Root)){string name=Path.GetFileName(directory);if(new[]{"source","timeline","features","product-ui"}.Contains(name)||name=="ai-runtime"&&!modules.Contains("generativeAI"))continue;int omitted=CopyRuntimeTree(directory,Path.Combine(stage,name),name=="ai-runtime");if(omitted>0)Console.WriteLine("AI 运行组件：已跳过 "+omitted+" 个非运行时类型声明或 source map 条目。");}foreach(var file in Directory.GetFiles(Files.Root)){string name=Path.GetFileName(file);if(name.StartsWith("WebVideoPlus.Manager")||name=="product.json"||name=="MANIFEST.json")continue;Files.CopyFile(file,Path.Combine(stage,name));}}foreach(var doc in Directory.GetFiles(Files.Root).Where(f=>Path.GetFileName(f)=="README.md"||Path.GetFileName(f).StartsWith("LICENSE")||Path.GetFileName(f).EndsWith("ATTRIBUTION.txt")))Files.CopyFile(doc,Path.Combine(stage,Path.GetFileName(doc)));Files.CopyTree(Path.Combine(Files.Root,"product-ui"),Path.Combine(stage,"product-ui"));if(timeline){var timelineFiles=new List<string>{"timeline-core.js","timeline-host.js","timeline.css","patches.json"};if(modules.Contains("timelineNavigator"))timelineFiles.Add("navigator.js");if(modules.Contains("timelineSelector"))timelineFiles.AddRange(new[]{"selector.js","selector-launcher.js"});foreach(var name in timelineFiles)Files.CopyFile(Path.Combine(Files.Root,"timeline",name),Path.Combine(stage,"timeline",name));}if(modules.Contains("projectCore")){Files.CopyTree(Path.Combine(Files.Root,"features/core"),Path.Combine(stage,"features/core"));foreach(var feature in ModuleCatalog.Selectable.Where(m=>!new[]{"timelineNavigator","timelineSelector","exporter","layerExport","subtitles","compactGameTools","sharedAssets"}.Contains(m)&&modules.Contains(m)))Files.CopyFile(Path.Combine(Files.Root,"features/modules",feature+".js"),Path.Combine(stage,"features/modules",feature+".js"));}var stagedProduct=J.O("name","WebVideo+","version",ProductVersion,"kernelVersion",export?KernelVersion:null,"modules",modules,"dependencies",timeline?new[]{"timelineCore"}:new string[0]);if(InternalVersion!="")J.D(stagedProduct)["internalVersion"]=InternalVersion;J.Write(Path.Combine(stage,"product.json"),stagedProduct);}
    try{CheckCancellation();}catch{if(Directory.Exists(stage))Files.DeleteTree(terre,stage);throw;}string transaction=Path.Combine(state,"transactions",Guid.NewGuid().ToString("N"));Directory.CreateDirectory(transaction);string oldRecovery=Path.Combine(transaction,"recovery-old");if(Directory.Exists(RecoveryDir(state)))Files.CopyTree(RecoveryDir(state),oldRecovery);
    string newBundle=modules.Length>0?"webvideo-plus-"+Files.HashText(source).Substring(0,12)+".js":"",bundle=newBundle==""?"":Path.Combine(assets,newBundle);
    var changed=new[]{index,exe,original,wrapperFile,ProductFile(terre),configFile,manifestFile,lifeFile,Path.Combine(assets,"video-export-instance.json"),Path.Combine(assets,"video-export-service.json"),Path.Combine(state,".webvideo-data.json"),Path.Combine(installCacheDir,"instances.json"),Path.Combine(J.S(previous,"installCacheDir",installCacheDir),"instances.json"),recoveryBundle==""?"":Path.Combine(assets,bundleName),bundle,bundle==""?"":bundle+".gz"}.Where(x=>!string.IsNullOrWhiteSpace(x)).ToArray();var rollback=changed.Distinct(StringComparer.OrdinalIgnoreCase).ToDictionary(file=>file,file=>File.Exists(file)?File.ReadAllBytes(file):null,StringComparer.OrdinalIgnoreCase);bool moved=false,staged=false,success=false,rollbackComplete=false;SaveInstallTransaction(transaction,rollback,terre,state,addon,stage,retired);
    try{
     if(recoveryOriginal!=""&&!File.Exists(original)){ExpectInstallWrite(transaction,original,File.ReadAllBytes(recoveryOriginal));Files.CopyFile(recoveryOriginal,original);}if(!File.Exists(exe)&&File.Exists(original)){ExpectInstallWrite(transaction,exe,File.ReadAllBytes(original));Files.CopyFile(original,exe);}if(recoveryBundle!=""){ExpectInstallWrite(transaction,Path.Combine(assets,bundleName),File.ReadAllBytes(recoveryBundle));Files.CopyFile(recoveryBundle,Path.Combine(assets,bundleName));}string baselineExe=managedLauncher&&File.Exists(original)?original:exe,originalBundleFile="";try{if(bundleName!="")originalBundleFile=Files.Under(Path.Combine(terre,"public","assets"),Path.GetFileName(bundleName));}catch{}if(modules.Length>0&&keepRecovery)SaveRecovery(state,export?baselineExe:null,originalEntry,originalBundleFile,bundleName);
     if(Directory.Exists(addon)){Directory.Move(addon,retired);moved=true;}if(modules.Length>0){Directory.Move(stage,addon);staged=true;}
     string originalHash=Files.Hash(baselineExe);
     if(export){if(!managedLauncher){if(File.Exists(original)){if(!force)throw ForceRequired("发现冲突的 Terre 原程序备份。");File.Delete(original);}ExpectInstallWrite(transaction,original,File.ReadAllBytes(exe));File.Move(exe,original);}ExpectInstallWrite(transaction,exe,File.ReadAllBytes(Path.Combine(addon,"TerreLauncher.exe")));Files.CopyFile(Path.Combine(addon,"TerreLauncher.exe"),exe);}
     else if(managedLauncher){if(File.Exists(original)){ExpectInstallWrite(transaction,exe,File.ReadAllBytes(original));ExpectInstallWrite(transaction,original,null);Files.CopyFile(original,exe);File.Delete(original);}else if(!(force&&File.Exists(exe)))throw new IOException("无法恢复 Terre 原程序。");}
     else if(force&&File.Exists(original)){ExpectInstallWrite(transaction,exe,File.ReadAllBytes(original));ExpectInstallWrite(transaction,original,null);Files.CopyFile(original,exe);File.Delete(original);}
     if(modules.Length>0){ExpectInstallWrite(transaction,bundle,Files.Utf8.GetBytes(source));Files.Atomic(bundle,source);byte[] compressed;using(var memory=new MemoryStream()){using(var gz=new GZipStream(memory,CompressionMode.Compress,true)){var bytes=Files.Utf8.GetBytes(source);gz.Write(bytes,0,bytes.Length);}compressed=memory.ToArray();}ExpectInstallWrite(transaction,bundle+".gz",compressed);Files.AtomicBytes(bundle+".gz",compressed);if(string.IsNullOrWhiteSpace(bundleName)||!html.Contains(bundleName))throw new IOException("无法在 Terre 原版入口中定位前端脚本引用，未覆盖入口。");ExpectInstallWrite(transaction,index,Files.Utf8.GetBytes(html.Replace(bundleName,newBundle)));Files.Atomic(index,html.Replace(bundleName,newBundle));}else {if(bundleName!=""&&!File.Exists(Path.Combine(assets,Path.GetFileName(bundleName))))throw new IOException("Terre 原版前端脚本缺失，且没有可验证的恢复副本；未写入原版入口。");ExpectInstallWrite(transaction,index,originalEntry);Files.AtomicBytes(index,originalEntry);}
     var config=J.D(previous);if(portable)config["portable"]=true;else config.Remove("portable");config["terreDir"]=terre;config["terreUrl"]=url;config["stateDir"]=state;config["runtimePath"]=App.Arg("--runtime-path",J.S(previous,"runtimePath"));config["ffmpegSourceDir"]=App.Arg("--ffmpeg-source-dir",J.S(previous,"ffmpegSourceDir"));config["gamesRoot"]=gamesRoot;config["outputDir"]=outputDir;config["workDir"]=workDir;config["installCacheDir"]=installCacheDir;config["keepRecoveryBackup"]=keepRecovery;config["userDataRoot"]=Path.Combine(state,"user-data");config["allowedOrigins"]=new[]{uri.GetLeftPart(UriPartial.Authority),new UriBuilder(uri){Host=uri.Host=="localhost"?"127.0.0.1":"localhost"}.Uri.GetLeftPart(UriPartial.Authority)};config["sourcePackageRoot"]=addon;config["instanceId"]=Files.HashText(terre.ToLowerInvariant()).Substring(0,20);config["exeName"]=exeName;config["modules"]=modules;string configReference=portable?PortablePaths.Store(terre,configFile):configFile;
     Phase("write-config");WriteInstallJson(transaction,configFile,PortablePaths.StoreConfig(config,terre));WriteInstallJson(transaction,Path.Combine(state,".webvideo-data.json"),J.O("terreDir",portable?".":terre,"createdAt",DateTime.UtcNow.ToString("o")));
     if(export){var wrapper=J.O("version",KernelVersion,"backend",originalName,"addon","video-export","native","WebGAL.Video.exe","config",configReference);if(portable)J.D(wrapper)["portable"]=true;WriteInstallJson(transaction,wrapperFile,wrapper);WriteInstallJson(transaction,Path.Combine(assets,"video-export-instance.json"),J.O("id",config["instanceId"]));WriteInstallJson(transaction,lifeFile,J.O("version",KernelVersion,"exeName",exeName,"originalName",originalName,"originalHash",originalHash,"wrapperHash",Files.Hash(exe),"addon",addon));}
     else foreach(var file in new[]{wrapperFile,lifeFile,Path.Combine(assets,"video-export-instance.json"),Path.Combine(assets,"video-export-service.json")})if(File.Exists(file)){ExpectInstallWrite(transaction,file,null);File.Delete(file);}
     if(modules.Length>0){var installedProduct=J.O("name","WebVideo+","version",ProductVersion,"kernelVersion",export?KernelVersion:null,"modules",modules,"requestedModules",requestedModules,"config",configReference,"exeName",exeName);if(portable)J.D(installedProduct)["portable"]=true;if(InternalVersion!="")J.D(installedProduct)["internalVersion"]=InternalVersion;WriteInstallJson(transaction,ProductFile(terre),installedProduct);string recoveryIndex=keepRecovery?Path.Combine(RecoveryDir(state),"index.html"):"";if(portable)recoveryIndex=PortablePaths.Store(terre,recoveryIndex);WriteInstallJson(transaction,manifestFile,J.O("terreDir",terre,"originalBundle",bundleName,"originalEntry",recoveryIndex,"originalEntryHash",Files.HashText(Files.Utf8.GetString(originalEntry)),"installedBundle",newBundle,"installedEntryHash",Files.Hash(index),"installedAt",DateTime.UtcNow.ToString("o")));if(!keepRecovery&&Directory.Exists(RecoveryDir(state)))Files.DeleteTree(state,RecoveryDir(state));}
     else {if(File.Exists(ProductFile(terre))){ExpectInstallWrite(transaction,ProductFile(terre),null);File.Delete(ProductFile(terre));}if(File.Exists(manifestFile)){ExpectInstallWrite(transaction,manifestFile,null);File.Delete(manifestFile);}}
     if(modules.Length>0){UpdateInstallRegistry(installCacheDir,terre,state,true,transaction,portable);string previousInstallCache=J.S(previous,"installCacheDir",Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),"WebGALVideoExporter"));if(!portable&&previous!=null&&!SamePath(previousInstallCache,installCacheDir))UpdateInstallRegistry(previousInstallCache,terre,sourceState,false,transaction);}Phase("before-commit");var committedRecord=J.D(J.Read(Path.Combine(transaction,"transaction.json")));committedRecord["state"]="committed";J.Write(Path.Combine(transaction,"transaction.json"),committedRecord);success=true;migrationPublished=true;
    }catch(Exception operationError){var recoveryErrors=new List<string>();foreach(var pair in rollback){try{var recoveryEntry=J.A(J.Get(J.Read(Path.Combine(transaction,"transaction.json")),"entries")).First(entry=>SamePath(J.S(entry,"target"),pair.Key));RequireRecoverableFile(recoveryEntry,transaction);Phase("rollback:"+Path.GetFileName(pair.Key));if(pair.Value==null){if(File.Exists(pair.Key))File.Delete(pair.Key);}else{Files.EnsureParent(pair.Key);Files.AtomicBytes(pair.Key,pair.Value);}}catch(Exception restoreError){recoveryErrors.Add(pair.Key+": "+restoreError.Message);}}try{if(Directory.Exists(RecoveryDir(state)))Files.DeleteTree(state,RecoveryDir(state));if(Directory.Exists(oldRecovery))Files.CopyTree(oldRecovery,RecoveryDir(state));}catch(Exception recoveryError){recoveryErrors.Add(recoveryError.Message);}try{if(staged&&Directory.Exists(addon))Files.DeleteTree(terre,addon);if(moved&&Directory.Exists(retired))Directory.Move(retired,addon);}catch(Exception directoryError){recoveryErrors.Add(directoryError.Message);}rollbackComplete=recoveryErrors.Count==0;if(!rollbackComplete){var recoveryRecord=J.D(J.Read(Path.Combine(transaction,"transaction.json")));recoveryRecord["state"]="recovery-required";recoveryRecord["errors"]=recoveryErrors;J.Write(Path.Combine(transaction,"transaction.json"),recoveryRecord);throw new IOException(operationError.Message+"；恢复副本保留于 "+transaction+"；"+string.Join("；",recoveryErrors),operationError);}throw;}
    finally{if(Directory.Exists(stage))Files.DeleteTree(terre,stage);if((success||rollbackComplete)&&Directory.Exists(transaction))try{Files.DeleteTree(state,transaction);}catch{}}
    if(Directory.Exists(retired))Files.DeleteTree(terre,retired);string legacyBackups=Path.Combine(state,"install-backup");if(modules.Length>0&&Directory.Exists(legacyBackups))try{Files.DeleteTree(state,legacyBackups);}catch{}string transactions=Path.Combine(state,"transactions");if(Directory.Exists(transactions))try{if(!Directory.EnumerateFileSystemEntries(transactions).Any())Directory.Delete(transactions);}catch{}string oldBundle=J.S(manifest,"installedBundle");if(oldBundle!=""&&(oldBundle!=newBundle||modules.Length==0)){foreach(var name in new[]{oldBundle,oldBundle+".gz"}){string file;try{file=Files.Under(assets,name);}catch{continue;}if(File.Exists(file))File.Delete(file);}}if(modules.Length==0&&bundle!=""&&File.Exists(bundle))File.Delete(bundle);
    if(success&&migrated&&Directory.Exists(sourceState)){try{if(!ProtectedState(sourceState,terre,gamesRoot))RemoveOwnedState(sourceState);}catch(Exception e){Console.WriteLine("旧数据目录未能自动删除："+e.Message);}}
    if(modules.Length==0){var currentConfig=PortablePaths.LoadConfig(J.TryRead(configFile),terre)??previous;UpdateInstallRegistry(J.S(currentConfig,"installCacheDir",Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),"WebGALVideoExporter")),terre,state,false,portable:portable);if(deleteCache)CleanupWorkCaches(currentConfig,state);if(deleteData){string installedGames=J.S(currentConfig,"gamesRoot",gamesRoot);if(!portable||Files.Within(terre,installedGames))CleanupProjectMetadata(installedGames);string legacy=Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),"WebVideoPlus");if(!portable&&Directory.Exists(legacy))try{Files.DeleteTree(Path.GetDirectoryName(legacy),legacy);}catch{}DeleteOwnedData(state,terre);}if(portable)UpdateRecentInstall(PortablePaths.StoreConfig(currentConfig,terre),deleteData,()=>Path.Combine(PortablePaths.Data(terre),RecentRecordName));else UpdateRecentInstall(currentConfig,deleteData,RecentInstallFile);}
    else if(portable)UpdateRecentInstall(J.Read(configFile),false,()=>Path.Combine(PortablePaths.Data(terre),RecentRecordName));
    else if(App.Arg("--no-recent")!="true")UpdateRecentInstall(J.Read(configFile),false,RecentInstallFile);
    Console.WriteLine(modules.Length>0?"WebVideo+ "+ProductVersion+(InternalVersion!=""?"（内部 "+InternalVersion+"）":"")+" 已安装："+string.Join(", ",modules):"WebVideo+ 已拆卸，Terre 原程序已尽量恢复；已导出的成片和 WebGAL 游戏工程未删除。");
   }catch{if(migrationStarted&&!migrationPublished&&Directory.Exists(state)&&!HasInstallRecovery(state)){try{RollbackMigration(state,sourceState,retainedMigrationFiles);}catch(Exception cleanup){throw new IOException("迁移未完成，目标副本保留于 "+state+"；"+cleanup.Message);}}throw;}
  }
 }
}
