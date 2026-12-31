param([switch]$CaptureQHD,[switch]$Background,[switch]$Release)
if($CaptureQHD -and $Background){throw "Choose one QA mode"}
$quiet=if($Background){"-batchmode -noaudio"}else{""}
$ErrorActionPreference="Stop"
Set-Location $PSScriptRoot
$player=if(!$Release -and ($CaptureQHD -or $Background)){".deps\RaidQA\ExtractOne.exe"}else{"Build-v18p3\ExtractOne.exe"}
function Invoke-RaidCheck([string]$logName,[string]$options){
 $p=Start-Process "$pwd\$player" -ArgumentList "$quiet -raidQA $options -logFile `"$pwd\$logName.log`"" -WindowStyle Hidden -PassThru
 if(!$p.WaitForExit(180000)){throw "QA timeout"}
 $trace=Get-Content -LiteralPath "$logName.log"
 if($p.ExitCode -ne 0 -or ($trace -cmatch ' FAIL$|Exception|^ERROR|ReadPixels was called')){ $trace |Select-Object -Last 55|Out-Host;throw "QA failed: $logName"}
 return $trace
}
$lines=if($CaptureQHD){
 Invoke-RaidCheck "raid-qhd" "-monitor 1 -testDisplay -capture -screen-fullscreen 1 -window-mode borderless -screen-width 2560 -screen-height 1440"
}else{Invoke-RaidCheck "raid" "-screen-fullscreen 0"}
$required=@("record-auto","record-once","generator-no-report","study-basic-477","study-basic-478","lesson-counter","retry-learning","queued-great-30","queued-great-60","queued-great-120","yard-intro-0","yard-intro-5","yard-intro-reset","yard-search-bonus-4","yard-care-duration","yard-edge-clear","yard-projectile-through","yard-projectile-wall","yard-limb-0","yard-limb-1","yard-limb-2","yard-limb-3","yard-camera-left","yard-center","yard-camera-right","mix-defaults","mix-size","mix-preview","mix-cancel","mix-restore","yard-ambience","economy-0","economy-5","yard-machine-hit","yard-surface-audio","chief-return","chief-reflect","yard-flyby-4","yard-placements-5","yard-dash-recovery-delay","yard-interiors","yard-direction--1","yard-direction-1","yard-salvo-audio-2","yard-moving-target-0","yard-moving-target-1","campaign","campaign-paid-recovery","tree-36","vault-sorted-save","sale-only-separated","build-states","auto-yard-confirm","yard-strafe","yard-extract","yard-save","yard-loss","yard-redeploy","yard-variants","yard-craft","yard-quiet-entry","vault-wheel-row")
$required+="yard-round-clips"
0..5|ForEach-Object {$required+="yard-trophy-$_"}
$required+=@("yard-cylinder-count","yard-dry-lock","yard-dry-full","yard-return-ramp-5","plaza-space","yard-mist","yard-bypass","yard-rejoin","yard-limb-4","great-windup","combo-2","dodge-thrust")
foreach($model in 0..6){$required+="yard-reload-audio-$model";$required+="yard-mag-$model";$required+="yard-refill-$model"}
if($Background){$required+="silent-batch"}elseif(!$CaptureQHD){$required+="video-window"}
foreach($scene in "forest","TollHall","EastStrip","DeepStrip","HighStrip","Sluice","Platform"){$required+="detail-$scene"}
foreach($mode in 0..2){$required+="yard-threshold-$mode"}
foreach($wing in 0..5){$required+="yard-room-$wing";$required+="yard-traverse-$wing"}
foreach($zone in 1..5){$required+="yard-route-$zone";$required+="yard-next-$zone";$required+="yard-extract-$zone"}
$required+=@("yard-projectile-wall","yard-bow","yard-fall","yard-field-grade","yard-in-flight","video-default","video-restore","yard-field-bag","yard-field-refit-open","yard-field-refit-fit","yard-field-direct","yard-first-aid-0","yard-first-aid-1","yard-first-aid-2","yard-lesson-end-2","yard-call-start-0","yard-call-end-0","yard-call-start-1","yard-call-end-1","yard-novice-12","yard-novice-21","yard-novice-30","yard-kit-start","yard-kit-once","yard-kit-bandage","yard-kit-heal","yard-kit-spent","yard-kit-reset","yard-field-refit-clock","yard-loss-cause","yard-field-full-swap","yard-field-refit-return","yard-upgrades","yard-upgrade-hit","yard-center","yard-zoom-pick","yard-building","yard-wrong-slot","yard-drop","yard-detach")
foreach($model in 0..5){$required+="yard-fire-$model"}
foreach($district in 2..5){$required+="deep-route-$district"}
if($CaptureQHD){
 $required+=@("display-full","display-back","sky-dock-native")
 if(!($lines -match '^VIEW 2560x1440 ')){throw "QHD resolution not reached"}
}
$required+=@("yard-operation-strike","yard-operation-escort","yard-operation-miss","yard-power-cap","yard-suit-24-58","yard-no-hold","yard-serum-total","yard-restore","yard-back-5","yard-train-1","yard-train-device","yard-quiet-trigger","yard-reenter-5","yard-rescue-exit","yard-piercing","yard-repair","yard-edge","yard-grip","yard-remove","reselect")
0..6|ForEach-Object {$required+="yard-topup-$_"}
30,60,120|ForEach-Object {$required+="contact-combo-$_"}
foreach($hz in 30,60,120){0..6|ForEach-Object {$required+="cadence-$hz-$_"}}
0..5|ForEach-Object {$required+=@("study-ledger-$_","study-boss-$_","study-mist-$_","study-drops-$_","study-creek-$_")}
0..7|ForEach-Object {$required+="study-sight-$_"}
$required+=@("yard-arena-limit","yard-boss-break","yard-boss-recover","yard-training-locked","yard-training-specialize")
if(!$Release -and ($Background -or $CaptureQHD)){
 $required+=@("yard-enemy-reload","yard-enemy-cover","yard-advanced-lock","yard-advanced-choose","yard-advanced-save","yard-blade-stats","yard-rare-sell","equip-down-12","equip-up-12","equip-down-67","equip-up-67","yard-scope","yard-scope-release","yard-refine","yard-refine-save","corpse-inner","corpse-back","storage-distinct","storage-reload","pack-drag-optic","mob-style-1","mob-style-2","walk-bandage","walk-aid","aid-walk-0","aid-walk-1","energy-water","energy-save")
 0..5|ForEach-Object {$required+="yard-rare-safe-$_"}
 0..6|ForEach-Object {$required+="yard-trait-$_"}
}
foreach($name in $required){if($lines -cnotcontains "CHECK $name PASS"){throw "Missing check: $name"}}
$checks=$lines -match '^CHECK .+ PASS$'
$minimum=if($CaptureQHD){376}else{373}
if($checks.Count -lt $minimum -or !($lines -match '^CHECK done')){throw "Incomplete run: $($checks.Count)"}
"$($checks.Count) gameplay checks passed"
$probe=[guid]::NewGuid().ToString("N")
foreach($mode in "write","read","camp","resume","abandon","death","rescue","healed"){
 $lines=Invoke-RaidCheck "probe-$mode" "-screen-fullscreen 0 -storageProbe $mode $probe"
 if(!($lines -match "STORAGE $mode PASS")){throw "Storage $mode failed"}
 "Storage $mode passed"
}
