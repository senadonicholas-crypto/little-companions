& C:\Windows\Microsoft.NET\Framework64\v4.0.30319\csc.exe /nologo /target:winexe /optimize+ /reference:System.Web.Extensions.dll /out:LittleCompanions.exe Companions.cs Spatial.cs QA.cs SocialQA.cs
if($LASTEXITCODE -ne 0){exit 1}
foreach($mode in 'socialqa','qa'){
 $p=Start-Process .\LittleCompanions.exe -ArgumentList $mode -PassThru -WindowStyle Hidden
 $p.WaitForExit()
 if($mode -eq 'socialqa'){Get-Content qa/social.txt}else{Get-Content qa/rota.txt}
}
