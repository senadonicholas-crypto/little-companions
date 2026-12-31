$src=Get-Content ../LC.03A/Companions.cs -Raw -Encoding UTF8
$src=$src.Replace('static string root=AppDomain.CurrentDomain.BaseDirectory','static string root=Path.GetFullPath(Path.Combine(AppDomain.CurrentDomain.BaseDirectory,".."))').Replace('if(args.Length>0&&args[0]=="socialqa")','if(args.Length>0&&args[0]=="bench"){Bench();return;}if(args.Length>0&&args[0]=="socialqa")')
$src | Set-Content qa/Base.cs -Encoding utf8BOM
& C:\Windows\Microsoft.NET\Framework64\v4.0.30319\csc.exe /nologo /target:winexe /optimize+ /reference:System.Web.Extensions.dll "/out:$PWD\qa\Base03A.exe" "$PWD\qa\Base.cs" "$PWD\..\LC.03A\Spatial.cs" "$PWD\..\LC.03A\QA.cs" "$PWD\..\LC.03A\SocialQA.cs" "$PWD\Bench.cs"
if($LASTEXITCODE -eq 0){$p=Start-Process .\qa\Base03A.exe -ArgumentList bench -PassThru -WindowStyle Hidden; $p.WaitForExit();Get-Content qa/Base03A-bench.txt -First 3}

