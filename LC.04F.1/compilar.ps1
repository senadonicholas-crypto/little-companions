$ErrorActionPreference='Stop'
Push-Location $PSScriptRoot
try {
 $dir='..\assets\Little_Companions_LC01F'
 $manifest=Get-Content "$dir\manifest.json" -Raw -Encoding UTF8 | ConvertFrom-Json
 $files=foreach($character in $manifest.characters.psobject.Properties){
  foreach($anim in $character.Value.animations.psobject.Properties){$anim.Value.frames.src}
 }
 $files=@($files | Sort-Object -Unique)
 if($files.Count -ne 100){throw "Sprites: $($files.Count)"}
 $resources=foreach($name in (@('manifest.json')+$files)){"/resource:$dir\$name,$name"}
 $csc='C:\Windows\Microsoft.NET\Framework64\v4.0.30319\csc.exe'
 $common=@('/nologo','/codepage:65001','/platform:x64','/optimize+','/reference:System.Web.Extensions.dll','Companions.cs','Spatial.cs','Stories.cs','ChatGPT.cs','Destinations.cs')
 & $csc /target:winexe /out:LittleCompanions.exe @resources @common
 if($LASTEXITCODE){throw 'Build'}
 & $csc /define:TEST_ROUTES /main:TestEntry /out:qa\Testes.exe @resources @common qa\Testes.cs
 if($LASTEXITCODE){throw 'QA'}
} finally {Pop-Location}
