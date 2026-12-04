param(
 [Parameter(Mandatory=$true)][ValidateSet('terre467','terre464','craft')][string]$Channel,
 [Parameter(Mandatory=$true)][string]$PackageRoot,
 [Parameter(Mandatory=$true)][string]$MediaToolDirectory,
 [Parameter(Mandatory=$true)][string]$OutputRoot
)
$ErrorActionPreference='Stop'
if($env:GITHUB_ACTIONS -ne 'true' -or $env:RUNNER_ENVIRONMENT -ne 'github-hosted' -or $env:OS -ne 'Windows_NT'){throw 'Hosted Windows only'}
$root = [IO.Path]::GetFullPath($OutputRoot)
New-Item -ItemType Directory -Path $root | Out-Null
$env:PATH = $MediaToolDirectory + ';' + $env:PATH
$old = @{
 terre467=@('v1.4.0/WebVideo%2B-Setup-1.4.0.exe','a79e98da62f71cfcf432e7943d9d1b2c0e52ff689e7bb99dcd85d1fe0e4bd820');
 terre464=@('v1.1.19/WebVideo%2B-Setup-1.1.19.exe','b05af9bc20a6644b9948540c833cbf9181fc8f9e784b9fce38949db20f0b90e0');
 craft=@('craft-v1.2.5.0c/WebVideoCraft-Setup-1.2.5.0c.exe','15d79860e26465d8bf23e3cdb5d1c7485411f66240bd280c780d2f55adef6259')
}[$Channel]
function Get-PinnedAsset([string]$Url,[string]$File,[string]$Expected){
 & curl.exe --fail --location --silent --show-error --retry 3 --max-time 180 --output $File $Url
 if($LASTEXITCODE -ne 0 -or (Get-FileHash -LiteralPath $File -Algorithm SHA256).Hash.ToLowerInvariant() -ne $Expected){throw 'Acceptance input digest mismatch or download failed'}
}
$previousExe=Join-Path $root 'previous.exe'
Get-PinnedAsset ('https://github.com/Stakataka-3030/WebVideo-Plus/releases/download/'+$old[0]) $previousExe $old[1]
$previousRoot=& node (Join-Path $PSScriptRoot 'unpack-hevc-release-baseline.mjs') $previousExe (Join-Path $root 'previous') $old[1]
if($LASTEXITCODE -ne 0 -or -not(Test-Path -LiteralPath (Join-Path $previousRoot 'WebGAL.Video.exe'))){throw 'Previous public payload unavailable'}
$engineRoot=Join-Path $PackageRoot 'runtime/web'
if($Channel -eq 'terre467'){
 $engineZip=Join-Path $root 'terre467.zip'
 Get-PinnedAsset 'https://github.com/OpenWebGAL/WebGAL_Terre/releases/download/4.6.7/WebGAL_Terre_Windows_4.6.7.zip' $engineZip 'b6f5d0db8453d13fe012bb8bb94fff12d7979a52db729254386283975c0b753d'
 $engineFiles=Join-Path $root 'official'
 Expand-Archive -LiteralPath $engineZip -DestinationPath $engineFiles
 $engineRoot=Join-Path $engineFiles 'release/assets/templates/WebGAL_Template'
}
$project=Join-Path $root 'project'
New-Item -ItemType Directory -Path $project | Out-Null
foreach($entry in @('assets','lib','index.html','webgal-engine.json','favicon.ico')){
 $source=Join-Path $engineRoot $entry
 if(Test-Path -LiteralPath $source){Copy-Item -LiteralPath $source -Destination $project -Recurse}
}
function Write-Input([string]$Relative,[string]$Value){
 $file=Join-Path $project $Relative
 New-Item -ItemType Directory -Path ([IO.Path]::GetDirectoryName($file)) -Force | Out-Null
 [IO.File]::WriteAllText($file,$Value,[Text.UTF8Encoding]::new($false))
}
Write-Input 'game/config.txt' "Game_name:Encoder acceptance;`nDefault_Language:zh_CN;`nStage_Width:1920;`nStage_Height:1080;`n"
Write-Input 'game/animation/animationTable.json' '[]'
Write-Input 'game/userStyleSheet.css' ''
Write-Input 'game/scene/start.txt' @'
Narrator:Alpha and beta;
wait:300;
Narrator:Gamma and delta;
wait:500;
Narrator:Text sample 0123456789;
wait:700;
Narrator:End of the sample;
'@
function Invoke-Kernel([string]$Package,[string[]]$Arguments,[string]$Name){
 $exe=Join-Path $Package 'WebGAL.Video.exe'
 $stdout=Join-Path $root ($Name+'.log');$stderr=Join-Path $root ($Name+'-error.log')
 $watch=[Diagnostics.Stopwatch]::StartNew()
 $p=Start-Process -FilePath $exe -ArgumentList $Arguments -PassThru -WindowStyle Hidden -RedirectStandardOutput $stdout -RedirectStandardError $stderr
 $null=$p.Handle
 if(-not $p.WaitForExit(180000)){& taskkill.exe /PID $p.Id /T /F | Out-Null;throw "$Name exceeded 180 seconds"}
 $p.WaitForExit();$watch.Stop();$exit=$p.ExitCode;$p.Dispose()
 if($exit -ne 0){throw "$Name failed with exit $exit. $(Get-Content -LiteralPath $stderr -Raw)"}
 return $watch.Elapsed.TotalSeconds
}
$probe=Join-Path $PackageRoot 'bin/ffprobe.exe'
if(-not(Test-Path -LiteralPath $probe)){$probe=Join-Path $MediaToolDirectory 'ffprobe.exe'}
$media=Join-Path $PackageRoot 'bin/ffmpeg.exe'
if(-not(Test-Path -LiteralPath $media)){$media=Join-Path $MediaToolDirectory 'ffmpeg.exe'}
function Check-Output([string]$Name,[string]$Family,[double]$Wall){
 $file=Join-Path $root ($Name+'.mp4')
 $work=Join-Path $root ($Name+'-work')
 $status=Get-Content -LiteralPath (Join-Path $work 'status.json') -Raw | ConvertFrom-Json
 if($status.state -ne 'completed' -or $status.phase -ne 'completed'){throw "$Name did not complete: $($status.message)"}
 $result=Get-Content -LiteralPath (Join-Path $root ($Name+'.json')) -Raw | ConvertFrom-Json
 $mediaJson=& $probe -v error -select_streams v:0 -count_frames -show_entries 'stream=codec_name,codec_tag_string,width,height,nb_read_frames,r_frame_rate,duration' -of json $file
 if($LASTEXITCODE -ne 0){throw "$Name ffprobe failed"}
 $stream=($mediaJson | ConvertFrom-Json).streams[0]
 if($stream.codec_name -ne $Family -or $stream.width -ne 1280 -or $stream.height -ne 720 -or $stream.r_frame_rate -ne '30/1' -or [int]$stream.nb_read_frames -lt 60 -or [int]$stream.nb_read_frames -ne [int]$result.totalFrames -or [Math]::Abs([double]$stream.duration-$result.totalFrames/30.0) -gt .035){throw "$Name wrong decoded codec, size, frames or duration: $($stream | ConvertTo-Json -Compress)"}
 if($result.pipeline -ne 'gpu-raw' -or ($Family -eq 'hevc' -and ($result.codec -ne 'hevc' -or $stream.codec_tag_string -ne 'hvc1')) -or ($Family -eq 'h264' -and $result.codec -ne 'x264')){throw "$Name did not use the expected production encoder: $($result.pipeline)/$($result.codec)/$($stream.codec_tag_string)"}
 if($Channel -eq 'terre467' -and $result.engine.version -ne '4.6.7'){throw "$Name did not use the 4.6.7 runtime"}
 [pscustomobject]@{name=$Name;wallSeconds=$Wall;totalSeconds=$result.totalSeconds;frames=$result.totalFrames;duration=$result.durationSeconds;codec=$stream.codec_name;codecTag=$stream.codec_tag_string;encoder=$result.codec;runtime=$result.engine.version;fallback=$status.encoderFallback}
}
function Export-Case([string]$Package,[string]$Name,[string]$Family){
 $output=Join-Path $root ($Name+'.mp4');$work=Join-Path $root ($Name+'-work')
 $arguments=@('export','--project',('"'+$project+'"'),'--scene','start.txt','--out',('"'+$output+'"'),'--work-dir',('"'+$work+'"'),'--width','1280','--height','720','--fps','30','--workers','2','--mode','manual','--hold','0.25','--text-speed','100','--story-scope','sceneOnly')
 if($Family -eq 'hevc'){$arguments+=@('--gpu-raw-export','hevc')}
 $wall=Invoke-Kernel $Package $arguments $Name
 Check-Output $Name $Family $wall
}
$results=@()
for($i=1;$i -le 3;$i++){
 if($i%2 -eq 1){
  $results+=Export-Case $previousRoot ("old-"+$i) h264
  $results+=Export-Case $PackageRoot ("new-"+$i) h264
 }else{
  $results+=Export-Case $PackageRoot ("new-"+$i) h264
  $results+=Export-Case $previousRoot ("old-"+$i) h264
 }
}
$frames=@($results.frames | Sort-Object -Unique)
if($frames.Count -ne 1){throw 'Default H.264 frame count changed'}
$oldTimes=@($results | Where-Object name -Like 'old-*' | ForEach-Object wallSeconds | Sort-Object)
$newTimes=@($results | Where-Object name -Like 'new-*' | ForEach-Object wallSeconds | Sort-Object)
if($newTimes[1]-$oldTimes[1] -gt [Math]::Max(1.0,$oldTimes[1]*0.15)){throw "Default H.264 median slowed down: $($oldTimes[1]) -> $($newTimes[1]) sec"}
Write-Output "PASS default H.264 median seconds: previous=$($oldTimes[1]) candidate=$($newTimes[1])"
$results+=Export-Case $PackageRoot 'software-hevc' hevc
Write-Output 'PASS explicit software HEVC with hvc1 and decoded output check'
# Enter the actual JobRunner with an unavailable hardware codec so CLI pre-selection
# cannot silently turn this case into a repeat of the plain software-export test.
$unavailable=$null
foreach($encoder in @('hevc_nvenc','hevc_qsv','hevc_amf')){
 # Start-Process avoids PowerShell treating native stderr as a terminating error.
 $preflight=Start-Process -FilePath $media -ArgumentList @('-v','error','-f','lavfi','-i','color=c=black:s=1280x720:r=30','-frames:v','3','-c:v',$encoder,'-f','null','-') -Wait -PassThru -WindowStyle Hidden -RedirectStandardOutput (Join-Path $root ($encoder+'.log')) -RedirectStandardError (Join-Path $root ($encoder+'-error.log'))
 if($preflight.ExitCode -ne 0){$unavailable=$encoder;break}
}
if(-not $unavailable){throw 'No unavailable HEVC hardware encoder to exercise the fallback'}
$name='hardware-fallback';$work=Join-Path $root ($name+'-work')
New-Item -ItemType Directory -Path $work | Out-Null
$request=Get-Content -LiteralPath (Join-Path $root 'software-hevc-work/request.json') -Raw | ConvertFrom-Json
$request.jobDir=$work;$request.output=Join-Path $root ($name+'.mp4');$request.gpuRawCodec=$unavailable
# A completed job can remove its queue snapshots. The fallback job owns fresh
# copies of this one-scene fixture, just as a new enqueue would.
$sceneFile = Join-Path $project 'game/scene/start.txt'
$request.sourceSnapshot = Join-Path $work 'source-at-queue.txt'
$request.sceneSnapshotRoot = Join-Path $work 'scene-at-queue'
Copy-Item -LiteralPath $sceneFile -Destination $request.sourceSnapshot
New-Item -ItemType Directory -Path $request.sceneSnapshotRoot | Out-Null
Copy-Item -LiteralPath $sceneFile -Destination (Join-Path $request.sceneSnapshotRoot 'start.txt')
$requestPath=Join-Path $work 'request.json'
[IO.File]::WriteAllText($requestPath,($request|ConvertTo-Json -Depth 60),[Text.UTF8Encoding]::new($false))
$wall=Invoke-Kernel $PackageRoot @('job','--request',('"'+$requestPath+'"')) $name
$fallback=Check-Output $name hevc $wall
if($fallback.fallback.from -ne $unavailable -or $fallback.fallback.to -ne 'hevc' -or -not $fallback.fallback.reason){throw 'Actual hardware-to-software HEVC preflight fallback was not observed'}
$results+=$fallback
if(@($results.frames | Sort-Object -Unique).Count -ne 1){throw 'Export lengths differ between H.264, software HEVC and HEVC fallback'}
$summary=[pscustomobject]@{passed=$true;channel=$Channel;sourceCommit=$env:GITHUB_SHA;previousInstallerSha256=$old[1];kernelSha256=(Get-FileHash -LiteralPath (Join-Path $PackageRoot 'WebGAL.Video.exe')).Hash.ToLowerInvariant();previousMedianSeconds=$oldTimes[1];candidateMedianSeconds=$newTimes[1];actualHardwareEncodingTested=$false;cases=$results}
$summary|ConvertTo-Json -Depth 12|Set-Content -LiteralPath (Join-Path $root 'hevc-summary.json') -Encoding utf8
$summary|ConvertTo-Json -Depth 12 -Compress|Write-Output
