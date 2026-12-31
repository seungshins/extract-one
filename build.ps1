$ErrorActionPreference="Stop"
Set-Location $PSScriptRoot
$unity='C:\Program Files\Unity\Hub\Editor\6000.6.11f1\Editor\Unity.exe'
$p=Start-Process $unity -ArgumentList "-batchmode -noaudio -nographics -quit -buildTarget Win64 -projectPath `"$pwd\Game`" -executeMethod Forge.Build -logFile `"$pwd\build.log`"" -WindowStyle Hidden -PassThru
$p.Id
if(!$p.WaitForExit(150000) -or $p.ExitCode -ne 0){throw "Build failed. Check build.log"}
Copy-Item Notices Build-v17p3 -Recurse -Force
Copy-Item docs/design/06-inventory.md Build-v17p3/PLAY.txt
Copy-Item docs/design/07-turbine.md Build-v17p3/REGION.txt
Copy-Item docs/design/08-civilization.md Build-v17p3/BASE.txt

