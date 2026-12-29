$ErrorActionPreference="Stop"
Set-Location $PSScriptRoot
$p=Start-Process "$pwd\Build\ExtractOne.exe" -ArgumentList "-raidQA -screen-fullscreen 0 -logFile `"$pwd\raid.log`"" -WindowStyle Hidden -PassThru
if(!$p.WaitForExit(50000)){throw "QA timeout"}
$hits=Select-String -Path raid.log -Pattern 'CHECK|^END |Exception|ERROR'
$hits.Line
if($p.ExitCode -ne 0 -or ($hits.Line -match 'FAIL|Exception|ERROR') -or ($hits.Line -match ' PASS').Count -lt 64){throw "QA failed"}







