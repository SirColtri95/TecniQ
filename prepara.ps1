$ErrorActionPreference='Stop'
$ProgressPreference='SilentlyContinue'
$righe=foreach($n in '0.6','1.7','4','8'){
 $repo="unsloth/Qwen3-$($n)B-GGUF"
 $info=Invoke-RestMethod "https://huggingface.co/api/models/$($repo)?blobs=true" -MaximumRetryCount 3
 $f=$info.siblings | Where-Object { $_.rfilename -match '^Qwen3-.*-Q4_K_M\.gguf$' } | Select-Object -First 1
 if($f.lfs.sha256 -notmatch '^[a-f0-9]{64}$' -or $info.sha -notmatch '^[a-f0-9]{40}$'){throw "Metadati mancanti per $repo"}
 "$n|https://huggingface.co/$repo/resolve/$($info.sha)/$($f.rfilename)|$($f.lfs.size)|$($f.lfs.sha256)"
}
$righe | Set-Content modelli.txt -Encoding ascii
Get-Content modelli.txt
$rel=Invoke-RestMethod https://api.github.com/repos/ggml-org/llama.cpp/releases/tags/b7814 -Headers @{Authorization="Bearer $env:GH_TOKEN"}
$rel.assets.name | Where-Object {$_ -like '*win*'}
foreach($tipo in 'cpu','vulkan'){
 $asset=$rel.assets | Where-Object name -like "llama-*-bin-win-$tipo-x64.zip" | Select-Object -First 1
 if(!$asset){throw "Pacchetto assente per $tipo"}
 Write-Host $asset.name
 Invoke-WebRequest $asset.browser_download_url -OutFile "$tipo.zip" -MaximumRetryCount 3
 if("sha256:$((Get-FileHash "$tipo.zip").Hash)" -ne $asset.digest){throw "Integrità non verificata per $tipo"}
 Expand-Archive "$tipo.zip" "estratto-$tipo"
 $base=(Get-ChildItem "estratto-$tipo" -Recurse -Filter llama-server.exe | Select-Object -First 1).DirectoryName
 New-Item -ItemType Directory $tipo
 Copy-Item "$base\*" $tipo -Recurse
 Get-ChildItem $tipo -Filter *.exe | Where-Object Name -ne 'llama-server.exe' | Remove-Item
 Invoke-WebRequest "https://raw.githubusercontent.com/ggml-org/llama.cpp/$($rel.tag_name)/LICENSE" -OutFile "$tipo\LICENZA-llama.txt"
}
& 'C:\Program Files (x86)\Inno Setup 6\ISCC.exe' /Qp setup.iss
if($LASTEXITCODE){throw 'Compilazione installer fallita'}
$p=Start-Process .\TecniQ-Setup.exe -ArgumentList '/VERYSILENT /SUPPRESSMSGBOXES /NORESTART' -PassThru -Wait -WindowStyle Hidden
if($p.ExitCode){throw "Installazione fallita $($p.ExitCode)"}
$dest="$env:LOCALAPPDATA\Programs\TecniQ"
$p=Start-Process "$dest\TecniQ.exe" -ArgumentList '--prova' -WorkingDirectory $PWD -Wait -PassThru -WindowStyle Hidden
Get-Content prova.txt
if($p.ExitCode){throw 'Prova IA fallita'}
$p=Start-Process "$dest\unins000.exe" -ArgumentList '/VERYSILENT /NORESTART' -PassThru -WindowStyle Hidden -Wait
if($p.ExitCode -or (Test-Path "$dest\TecniQ.exe")){throw 'Disinstallazione fallita'}
(Get-FileHash TecniQ-Setup.exe).Hash | Set-Content SHA256.txt