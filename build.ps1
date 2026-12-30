$ErrorActionPreference="Stop"
Set-Location $PSScriptRoot
$unity='C:\Program Files\Unity\Hub\Editor\6000.6.11f1\Editor\Unity.exe'
$p=Start-Process $unity -ArgumentList "-batchmode -quit -projectPath `"$pwd\Game`" -executeMethod Forge.Build -logFile `"$pwd\build.log`"" -WindowStyle Hidden -PassThru
$p.Id
if(!$p.WaitForExit(150000) -or $p.ExitCode -ne 0){throw "Build failed. Check build.log"}
Copy-Item Notices Build-v06 -Recurse -Force
Copy-Item docs/design/06-inventory.md Build-v06/PLAY.txt
