$ErrorActionPreference="Stop"
Set-Location $PSScriptRoot
function Invoke-RaidCheck([string]$logName,[string]$options){
 $p=Start-Process "$pwd\Build-v12p12\ExtractOne.exe" -ArgumentList "-raidQA $options -screen-fullscreen 0 -logFile `"$pwd\$logName.log`"" -WindowStyle Hidden -PassThru
 if(!$p.WaitForExit(60000)){throw "QA timeout"}
 $trace=Get-Content -LiteralPath "$logName.log"
 if($p.ExitCode -ne 0 -or ($trace -cmatch ' FAIL$|Exception|^ERROR')){ $trace |Select-Object -Last 55|Out-Host;throw "QA failed: $logName"}
 return $trace
}
$lines=Invoke-RaidCheck "raid" ""
$checks=$lines -match '^CHECK .+ PASS$'
if($checks.Count -lt 280 -or !($lines -match '^CHECK done')){throw "Incomplete run: $($checks.Count)"}
"$($checks.Count) gameplay checks passed"
$probe=[guid]::NewGuid().ToString("N")
foreach($mode in "write","read","camp","resume","abandon","death","rescue","healed"){
 $lines=Invoke-RaidCheck "probe-$mode" "-storageProbe $mode $probe"
 if(!($lines -match "STORAGE $mode PASS")){throw "Storage $mode failed"}
 "Storage $mode passed"
}
