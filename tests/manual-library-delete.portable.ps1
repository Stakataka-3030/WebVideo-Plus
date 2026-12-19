$ErrorActionPreference='Stop'
$repo=Split-Path $PSScriptRoot -Parent
$temp=Join-Path ([IO.Path]::GetTempPath()) ('wg470profile-' + [Guid]::NewGuid().ToString('N'))
New-Item -ItemType Directory -Path $temp | Out-Null
try {
$core=Get-Content (Join-Path $repo 'src/Core.cs') -Raw -Encoding UTF8
$end=$core.IndexOf(' public static class WorkCache {')
$core=$core.Substring(0,$end)+" public static partial class App {public static readonly object LogLock=new object();}`n}`n"
$corePath=Join-Path $temp 'Core.cs'
[IO.File]::WriteAllText($corePath,$core,[Text.UTF8Encoding]::new($false))
Add-Type -Path @($corePath,(Join-Path $repo 'src/FilterStore.cs'),(Join-Path $repo 'src/PresetEffectStore.cs'),(Join-Path $repo 'tests/engine-adapter-dual-profile.portable-json.cs'))
$all=@(@{type=[NativeVideo.PresetEffectStore]; one='{"name":"same-name","code":"setTransform:{};"}';two='{"name":"same-name","code":"setTransform:{\"brightness\":0.8};"}'},@{type=[NativeVideo.FilterStore];one='{"name":"same-name","effects":[{"brightness":0.8}]}';two='{"name":"same-name","effects":[{"brightness":0.7}]}'})
foreach($case in $all){
 $t=$case.type
 $store=$t::new($temp)
 $null=$store.Save([NativeVideo.J]::Parse($case.one));$null=$store.Save([NativeVideo.J]::Parse($case.two))
 $old=[NativeVideo.J]::Text($store.List())|ConvertFrom-Json
 if($old.saved.Count -ne 2){throw 'Creation control failed'}
 $id=$old.saved[0].id
 $remove=[NativeVideo.J]::Parse('{"id":"'+$id+'"}')
 $null=$store.Delete($remove);$null=$store.Delete($remove)
 $new=[NativeVideo.J]::Text($t::new($temp).List())|ConvertFrom-Json
 if($new.saved.Count -ne 1 -or $new.saved[0].id -ne $old.saved[1].id){throw 'wrong entry deleted or not persistent'}
 Write-Output ($t.Name+' PASS: removing by ID removes one same-name entry, survives reopen, retry remains idempotent')
}
} finally { Remove-Item -LiteralPath $temp -Recurse -Force }
