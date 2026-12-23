using System;
using System.IO;
using System.Linq;
using System.Collections.Generic;
using System.Web.Script.Serialization;
public static class InstallerProductRoutingChecks {
 static int checks;
 static void Check(bool yes,string name){checks++;if(!yes)throw new Exception("Routing check failed: "+name);}
 static void Put(string root,string file,string value=""){string path=Path.Combine(root,file);Directory.CreateDirectory(Path.GetDirectoryName(path));File.WriteAllText(path,value);}
 static Dictionary<string,object> Row(string tag,string product,string engines="[\"4.6.4\",\"4.6.5\"]"){
  bool craft=product=="craft";string name=craft?"WebVideoCraft-Setup-"+tag.Replace("craft-v","")+".exe":"WebVideo+-Setup-"+tag.Substring(1)+".exe";
  return new Dictionary<string,object>{{"tag_name",tag},{"draft",false},{"prerelease",false},{"body","<!-- webvideo-compat: {\"product\":\""+product+"\",\"webgal\":"+engines+"} -->"},{"assets",new object[]{new Dictionary<string,object>{{"name",name},{"state","uploaded"},{"browser_download_url","https://github.com/Stakataka-3030/WebVideo-Plus/releases/download/"+tag+"/"+Uri.EscapeDataString(name)}}}}};
 }
 static Dictionary<string,object> Asset(Dictionary<string,object> row){return (Dictionary<string,object>)((object[])row["assets"])[0];}
 public static void Run(string temp){
  string craft=Path.Combine(temp,"craft"),terre=Path.Combine(temp,"terre"),both=Path.Combine(temp,"both"),fake=Path.Combine(temp,"Craft-by-name-only");
  Put(craft,"webgal-craft.exe");Put(terre,"WebGAL Terre.exe");Put(terre,"public/index.html");Put(both,"webgal-craft.exe");Put(both,"WebGAL_Terre.exe");Put(both,"public/index.html");Directory.CreateDirectory(fake);
  Check(InstallerProductRouting.Detect(craft).Product=="craft","craft folder");Check(InstallerProductRouting.Detect(Path.Combine(craft,"webgal-craft.exe")).WrongForTerre,"craft exe");Check(InstallerProductRouting.Detect("\""+craft+"\"").Product=="craft","quoted path");
  Check(InstallerProductRouting.Detect(terre).WrongForCraft,"terre folder");Check(!InstallerProductRouting.Detect(terre).WrongForTerre,"terre retained");Check(InstallerProductRouting.Detect(both).Product=="ambiguous","mixed product fails closed");Check(InstallerProductRouting.Detect(fake).Product=="unknown","folder name no identity");Check(InstallerProductRouting.Detect(null).Product=="unknown","null path");
  string link=Path.Combine(temp,"host.lnk");File.WriteAllText(link,"");Check(InstallerProductRouting.Detect(link,s=>Path.Combine(craft,"webgal-craft.exe")).Product=="craft","shortcut resolved");Check(InstallerProductRouting.Detect(link,s=>s).Product=="unknown","shortcut cycle bounded");Check(InstallerProductRouting.Detect(link,s=>{throw new IOException();}).Product=="unknown","broken shortcut safe");
  bool blocked=false;try{InstallerProductRouting.RequireTerre(craft);}catch(InvalidOperationException){blocked=true;}Check(blocked,"wrong product blocks action");InstallerProductRouting.RequireTerre(terre);Check(File.ReadAllText(Path.Combine(craft,"webgal-craft.exe"))=="","host unchanged");
  string descriptor="assets/templates/WebGAL_Template/webgal-engine.json";
  Put(terre,descriptor,"{\"id\":\"open-webgal.webgal\",\"version\":\"4.6.4\",\"webgalVersion\":\"4.6.4\"}");Check(InstallerProductRouting.TerreEngine(terre)=="4.6.4","official464");
  Put(terre,descriptor,"{\"id\":\"open-webgal.webgal\",\"version\":\"4.6.5\",\"webgalVersion\":\"4.6.5\"}");Check(InstallerProductRouting.TerreEngine(terre)=="4.6.5","official465");
  Put(terre,descriptor,"{\"id\":\"open-webgal.webgal\",\"version\":\"4.6.6\",\"webgalVersion\":\"4.6.6\"}");Check(InstallerProductRouting.TerreEngine(terre)=="4.6.6","official466 update guidance");
  Put(terre,descriptor,"{\"id\":\"open-webgal.webgal\",\"version\":\"4.6.5\",\"webgalVersion\":\"4.6.6\"}");Check(InstallerProductRouting.TerreEngine(terre)=="","inconsistent465466 version");
  Put(terre,descriptor,"{\"id\":\"open-webgal.webgal\",\"version\":\"4.6.4\",\"webgalVersion\":\"4.6.5\"}");Check(InstallerProductRouting.TerreEngine(terre)=="","inconsistent version");
  Put(terre,descriptor,"{\"id\":\"webgal-mygo.mygo\",\"version\":\"3.2.1\",\"webgalVersion\":\"4.6.4\"}");Check(InstallerProductRouting.TerreEngine(terre)=="4.6.4","MyGO321legacy");
  Put(terre,descriptor,"{\"id\":\"webgal-mygo.mygo\",\"version\":\"3.2.2\",\"webgalVersion\":\"4.6.4\"}");Check(InstallerProductRouting.TerreEngine(terre)=="","unknownMyGO");Put(terre,descriptor,new string('x',65537));Check(InstallerProductRouting.TerreEngine(terre)=="","boundeddescriptor");
  Put(terre,descriptor,"{\"id\":\"open-webgal.webgal\",\"version\":\"4.7.0\",\"webgalVersion\":\"4.7.0\"}");
  Check(InstallerProductRouting.TerreEngine(terre)=="4.7.0","official470");
  var old467=Row("v1.4.1","terre","[\"4.6.7\"]");var next470=Row("v1.5.0","terre","[\"4.7.0\"]");
  Check(InstallerProductRouting.Select(new object[]{next470,old467},"terre","4.7.0").Version=="1.5.0","470 gets 1.5.0");
  Check(InstallerProductRouting.Select(new object[]{next470,old467},"terre","4.6.7").Version=="1.4.1","467 stays on final line");
  Check(CurrentReleaseUpdateCheck.Evaluate(new object[]{next470,old467},"4.6.7","1.4.1").Kind=="keep","no incompatible upgrade to 1.5.0");
  Put(terre,descriptor,"{\"id\":\"open-webgal.webgal\",\"version\":\"4.7.1\",\"webgalVersion\":\"4.7.1\"}");
  Check(InstallerProductRouting.TerreEngine(terre)=="4.7.1","official471");
  var next471=Row("v1.6.0","terre","[\"4.7.1\"]");var final470=Row("v1.5.1","terre","[\"4.7.0\"]");
  Check(InstallerProductRouting.Select(new object[]{next471,final470,old467},"terre","4.7.1").Version=="1.6.0","471 gets 1.6.0");
  Check(InstallerProductRouting.Select(new object[]{next471,final470,old467},"terre","4.7.0").Version=="1.5.1","470 stays on final line");
  var legacy=Row("v1.1.7","terre","[\"4.6.4\"]");var next=Row("v1.2.0","terre","[\"4.6.5\"]");var c=Row("craft-v1.1.8.0c","craft");object[] rows={next,c,legacy};
  Check(InstallerProductRouting.Select(rows,"terre","4.6.4").Version=="1.1.7","464stayslegacy");Check(InstallerProductRouting.Select(rows,"terre","4.6.5").Version=="1.2.0","465latest");Check(InstallerProductRouting.Select(rows,"terre","").Url=="","unknown engine no redirect");Check(InstallerProductRouting.Select(rows,"craft").Version=="1.1.8.0","craft separate");
  Check(InstallerProductRouting.Select(new object[]{next,legacy},"craft").Url=="","no craft release unavailable");Check(InstallerProductRouting.Select(new object[0],"craft").Url=="","empty unavailable");
  foreach(string flag in new[]{"draft","prerelease"}){var bad=Row("craft-v2.0.0.0c","craft");bad[flag]=true;Check(InstallerProductRouting.Select(new object[]{bad,c},"craft").Version=="1.1.8.0",flag+" excluded");}
  foreach(string tag in new[]{"craft-v999999999999.0.0.0c","craft-v1.9.0.0c-cloud-test.1","v9.9.9"}){var bad=Row(tag,"craft");Check(InstallerProductRouting.Select(new object[]{bad,c},"craft").Version=="1.1.8.0","invalid tag "+tag);}
  foreach(string body in new[]{"","<!-- webvideo-compat: {} -->","<!-- webvideo-compat: {\"product\":\"terre\",\"webgal\":[\"4.6.4\"]} -->","<!-- webvideo-compat: {\"product\":\"craft\",\"webgal\":\"4.6.4\"} -->"}){var bad=Row("craft-v2.0.0.0c","craft");bad["body"]=body;Check(InstallerProductRouting.Select(new object[]{bad},"craft").Url=="","invalid marker");}
  foreach(string url in new[]{"https://evil.example/setup.exe","https://github.com/Stakataka-3030/WebVideo-Plus/releases/latest","https://github.com@evil.example/","https://github.com/Stakataka-3030/WebVideo-Plus/releases/download/craft-v2.0.0.0c/WebVideoCraft-Setup-2.0.0.0c.exe?redirect=1","http://github.com/Stakataka-3030/WebVideo-Plus/releases/download/craft-v2.0.0.0c/WebVideoCraft-Setup-2.0.0.0c.exe"}){var bad=Row("craft-v2.0.0.0c","craft");Asset(bad)["browser_download_url"]=url;Check(InstallerProductRouting.Select(new object[]{bad},"craft").Url=="","reject URL "+url);}
  var uploading=Row("craft-v2.0.0.0c","craft");Asset(uploading)["state"]="new";Check(InstallerProductRouting.Select(new object[]{uploading},"craft").Url=="","incomplete asset");
  Check(ReleaseUpdateCheck.Evaluate(rows,"4.6.4","1.1.6").Url.EndsWith("/v1.1.7"),"published native116 selects117");
  Check(ReleaseUpdateCheck.Evaluate(rows,"4.6.4","1.1.7").Kind=="keep","published native116 retains117");
  Check(ReleaseUpdateCheck.Evaluate(rows,"4.6.5","1.1.6").Url.EndsWith("/v1.2.0"),"published native116 selects120for465");
  var final465=Row("v1.2.1","terre","[\"4.6.5\"]");var final466=Row("v1.3.0","terre","[\"4.6.6\"]");var finalCraft=Row("craft-v1.1.12.0c","craft");
  foreach(object[] ordered in new[]{new object[]{legacy,final465,final466,finalCraft},new object[]{finalCraft,final466,legacy,final465}}){
   foreach(string[] pair in new[]{new[]{"4.6.4","1.1.7"},new[]{"4.6.5","1.2.1"},new[]{"4.6.6","1.3.0"}}){
    Check(InstallerProductRouting.Select(ordered,"terre",pair[0]).Version==pair[1],"final download "+pair[0]);
    Check(ReleaseUpdateCheck.Evaluate(ordered,pair[0],"1.1.6").Url.EndsWith("/v"+pair[1]),"final update "+pair[0]);
    Check(CurrentReleaseUpdateCheck.Evaluate(ordered,pair[0],"1.1.6").Url.EndsWith("/v"+pair[1]),"current final update "+pair[0]);
   }
   Check(InstallerProductRouting.Select(ordered,"craft").Version=="1.1.12.0","Craft final retained");
  }
  foreach(string badBody in new[]{"","<!-- webvideo-compat: {bad} -->","<!-- webvideo-compat: {\"product\":\"craft\",\"webgal\":[\"4.6.5\"]} -->","<!-- webvideo-compat: {\"product\":\"terre\",\"webgal\":[\"4.6.5\",\"bad\"]} -->"}){
   var invalid=Row("v9.0.0","terre");invalid["body"]=badBody;
   Check(CurrentReleaseUpdateCheck.Evaluate(new object[]{final465,final466,invalid},"4.6.5","1.2.0").Kind=="unknown","corrupt/wrong-product newer native update");
  }
  Console.WriteLine("Installer product routing passed: "+checks+" assertions; no host executable was run or changed.");
 }
}
