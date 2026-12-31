& C:\Windows\Microsoft.NET\Framework64\v4.0.30319\csc.exe /nologo /target:winexe /optimize+ /reference:System.Web.Extensions.dll /out:LittleCompanions.exe Companions.cs QA.cs
if($LASTEXITCODE -eq 0){$p=Start-Process .\LittleCompanions.exe -ArgumentList qa -PassThru -WindowStyle Hidden; $p.WaitForExit();Get-Content qa/teste.txt}
