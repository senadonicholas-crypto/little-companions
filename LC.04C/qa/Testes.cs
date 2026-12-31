using System;
using System.IO;
using System.Drawing;
using System.Windows.Forms;
using System.Web.Script.Serialization;
using System.Threading;
partial class Studio {
 [STAThread] static int TestMain(){
  try{
   Layer.SetProcessDPIAware();Application.EnableVisualStyles();
   root=Path.GetFullPath(Path.Combine(AppDomain.CurrentDomain.BaseDirectory,".."));
   folder=Path.Combine(root,@"..\assets\Little_Companions_LC01F");
   area=Screen.PrimaryScreen.WorkingArea;
   using(var g=Graphics.FromHwnd(IntPtr.Zero))dpi=g.DpiX/96.0;
   var manifest=new JavaScriptSerializer().Deserialize<Manifest>(File.ReadAllText(Path.Combine(folder,"manifest.json")));
   watch.Start();
   int signals=0;string[] ids={"lume","ponto","gemi","alisio"};
   for(int i=0;i<4;i++){
    var p=new Pet(i,ids[i],ids[i],"#F3C67A",manifest.characters[ids[i]]);
    pets.Add(p);p.DoubleRequested+=id=>signals++;
    using(var m=Build(p)){
     if(m.Items[1].Enabled!=(i==0||i==2))throw new Exception("menu");
    }
    Point pt=p.anchor;
    p.Press(MouseButtons.Left,pt);p.Release(MouseButtons.Left,pt);
    Thread.Sleep(SystemInformation.DoubleClickTime+40);p.Advance(1);
    if(p.singles!=1||signals!=i)throw new Exception("simples");
    p.Start("idle");
    p.Press(MouseButtons.Left,pt);p.MoveTo(new Point(pt.X,pt.Y-35));p.Release(MouseButtons.Left,p.anchor);
    if(signals!=i||p.anchor.Y!=pt.Y-35)throw new Exception("arraste");
    for(int k=0;k<2;k++){p.Press(MouseButtons.Left,p.anchor);p.Release(MouseButtons.Left,p.anchor);}
    if(signals!=i+1)throw new Exception("duplo");
    Console.WriteLine(p.id+" menu, simples, arraste, duplo OK");
   }
   fast=true;random=new Random(17);int visits=0;
   for(int i=0;i<10000;i++){var before=pair;SpatialTick(30);if(before==null&&pair!=null)visits++;}
   Console.WriteLine("300s simulados, encontros="+visits);
   if(visits<1)return 1;
   Console.WriteLine("Identidade local confirmada="+ChatGPT.Verified());
   if(GeminiSite!="https://gemini.google.com/")throw new Exception("URL");
   foreach(var pet in pets)if(CanAskGemini(pet,0)!=(pet.id=="gemi"))throw new Exception("mascote");
   var gemi=pets[2];gemi.drag=true;if(CanAskGemini(gemi,100))throw new Exception("drag");gemi.drag=false;
   nextGemini=1600;if(CanAskGemini(gemi,1599)||!CanAskGemini(gemi,1600))throw new Exception("intervalo");
   Console.WriteLine("Gemini: destino fixo, exclusividade, arraste e intervalo OK. Sem abrir aplicativos.");
   return 0;
  }catch(Exception ex){Console.WriteLine(ex.GetType().Name+" "+ex.Message);return 1;}
  finally{DisposeFX();foreach(var p in pets)p.Dispose();}
 }
}
class TestEntry { [STAThread] public static int Main(){return Studio.RunTests();} }
partial class Studio {public static int RunTests(){return TestMain();}}

