& C:\Windows\Microsoft.NET\Framework64\v4.0.30319\csc.exe /nologo /target:winexe /optimize+ /reference:System.Web.Extensions.dll /define:STORIES /out:LittleCompanions.exe Companions.cs Spatial.cs QA.cs SocialQA.cs Stories.cs Bench.cs
if($LASTEXITCODE -ne 0){exit 1}
foreach($mode in 'socialqa','bench','qa'){
 $p=Start-Process .\LittleCompanions.exe -ArgumentList $mode -PassThru -WindowStyle Hidden
 $p.WaitForExit();if($p.ExitCode -ne 0){Get-Content qa/social.txt -Tail 5;exit 1}
 if($mode -eq 'socialqa'){Get-Content qa/social.txt}elseif($mode -eq 'qa'){Get-Content qa/rota.txt}
}



