$ErrorActionPreference='Stop'
Set-Location $PSScriptRoot
$unity='C:\Program Files\Unity\Hub\Editor\6000.6.11f1\Editor\Unity.exe'
$p=Start-Process $unity -ArgumentList "-batchmode -noaudio -nographics -quit -buildTarget StandaloneOSX -projectPath `"$pwd\Game`" -executeMethod Forge.Mac -logFile `"$pwd\mac.log`"" -WindowStyle Hidden -PassThru
if(!$p.WaitForExit(300000) -or $p.ExitCode -ne 0){throw 'See mac.log'}
