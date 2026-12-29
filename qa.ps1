Set-Location $PSScriptRoot
$p=Start-Process "$pwd\Build\ExtractOne.exe" -ArgumentList "-force-d3d11 -raidQA -screen-fullscreen 0 -logFile `"$pwd\raid.log`"" -WindowStyle Hidden -PassThru
if(-not $p.WaitForExit(20000)){throw "QA timeout"}
Select-String raid.log -Pattern 'RAID QA|Exception|ERROR'|Select-Object -First 12
foreach($key in 'win=True hidden=1 kills=2 hp=100','bleeding=1','heal=True','dead=True','reset=True'){
 if(!(Select-String -Path raid.log -SimpleMatch -Pattern $key)){throw "Missing $key"}
}

