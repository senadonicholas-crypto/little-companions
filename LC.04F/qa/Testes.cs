using System;
using System.IO;
using System.Drawing;
using System.Windows.Forms;
using System.Web.Script.Serialization;
using System.Threading;
partial class Studio {
 static string observed;static int requests;
 [STAThread] static int TestMain(){
  try{
   Layer.SetProcessDPIAware();Application.EnableVisualStyles();
   root=Path.GetFullPath(Path.Combine(AppDomain.CurrentDomain.BaseDirectory,".."));
   folder=Path.Combine(root,@"..\assets\Little_Companions_LC01F");
   area=Screen.PrimaryScreen.WorkingArea;
   using(var g=Graphics.FromHwnd(IntPtr.Zero))dpi=g.DpiX/96.0;
   var manifest=new JavaScriptSerializer().Deserialize<Manifest>(File.ReadAllText(Path.Combine(folder,"manifest.json")));
   watch.Start();
   using(var f=System.IO.File.OpenRead(AntPath))if(!MatchesAnt(f))throw new Exception("hash local");
   using(var f=new MemoryStream(new byte[]{1}))if(MatchesAnt(f))throw new Exception("hash divergente");
   Console.WriteLine("Hash local e rejeicao de divergencia OK");
   int signals=0;string[] ids={"lume","ponto","gemi","alisio"};
   for(int i=0;i<4;i++){
    var p=new Pet(i,ids[i],ids[i],"#F3C67A",manifest.characters[ids[i]]);
    pets.Add(p);BindDestination(p);p.DoubleRequested+=id=>signals++;
    string expected=new string[]{"https://chatgpt.com/","desktop","https://gemini.google.com/","antigravity"}[i];
    requests=0;observed=null;
    using(var m=Build(p)){
     if(m.Items[1].Enabled!=true)throw new Exception("menu");
     m.Items[1].PerformClick();
     if(observed!=expected||requests!=1)throw new Exception("rota menu");
     observed=null;requests=0;
    }
    Point pt=p.anchor;
    p.Press(MouseButtons.Left,pt);p.Release(MouseButtons.Left,pt);
    Thread.Sleep(SystemInformation.DoubleClickTime+40);p.Advance(1);
    if(p.singles!=1||signals!=i)throw new Exception("simples");
    p.Start("idle");
    p.Press(MouseButtons.Left,pt);p.MoveTo(new Point(pt.X,pt.Y-35));p.Release(MouseButtons.Left,p.anchor);
    if(signals!=i||p.anchor.Y!=pt.Y-35)throw new Exception("arraste");
    if(requests!=0)throw new Exception("abertura indevida");
    for(int k=0;k<2;k++){p.Press(MouseButtons.Left,p.anchor);p.Release(MouseButtons.Left,p.anchor);}
    if(observed!=expected||requests!=1||signals!=i+1)throw new Exception("duplo");
    Console.WriteLine(p.id+" menu, simples, arraste, duplo OK");
   }
   fast=true;random=new Random(17);int visits=0;
   for(int i=0;i<10000;i++){var before=pair;SpatialTick(30);if(before==null&&pair!=null)visits++;}
   Console.WriteLine("300s simulados, encontros="+visits);
   if(visits<1)return 1;
   Console.WriteLine("Identidade local confirmada="+ChatGPT.Verified());
   nextAlisio=nextGemini=nextLume=waitUntil=1600;
   foreach(var p in pets){
    if(Destination(p,1599)!=null||Destination(p,1600)==null)throw new Exception("intervalo");
    p.drag=true;if(Destination(p,2000)!=null)throw new Exception("arraste");p.drag=false;
   }
   Console.WriteLine("Rotas, bloqueio por arraste e intervalo OK. Sem abertura real.");
   return 0;
  }catch(Exception ex){Console.WriteLine(ex.GetType().Name+" "+ex.Message);return 1;}
  finally{DisposeFX();foreach(var p in pets)p.Dispose();}
 }
}
class TestEntry { [STAThread] public static int Main(){return Studio.RunTests();} }
partial class Studio {public static int RunTests(){return TestMain();}}


