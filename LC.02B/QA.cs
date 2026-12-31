using System;
using System.IO;
using System.Drawing;
using System.Drawing.Imaging;
using System.Diagnostics;
using System.Runtime.InteropServices;
using System.Windows.Forms;
partial class Studio {
 [DllImport("user32.dll")]static extern IntPtr SendMessage(IntPtr h,int msg,IntPtr w,IntPtr l);
 static Form back;static int phase,hits,gaps,glow,extra,events;
 static long begin,peak;static TimeSpan cpu;static Process proc=Process.GetCurrentProcess();
 static string qa=Path.Combine(root,"qa");
 static void Log(string s){File.AppendAllText(Path.Combine(qa,"teste.txt"),s+Environment.NewLine);}
 static void Prepare(){
  Directory.CreateDirectory(qa);File.WriteAllText(Path.Combine(qa,"teste.txt"),"DPI="+dpi+Environment.NewLine);
  back=new Form{FormBorderStyle=FormBorderStyle.None,StartPosition=FormStartPosition.Manual,Bounds=new Rectangle(area.Left,area.Bottom-Px(190),area.Width,Px(190)),TopMost=true,BackColor=Color.White,ShowInTaskbar=false};
  back.Show();
 }
 static void Finish(){if(back!=null)back.Dispose();Log("closed");}
 static Point Body(Pet p){
  for(int y=p.d*2/3;y>=0;y--)for(int x=p.d/3;x<p.d*2/3;x++)
   if(p.shown.mask.GetPixel(x,y).A>0)return new Point(p.flip?p.d-1-x:x,y);
  throw new Exception("corpo");
 }
 static void Msg(Pet p,int msg,Point pt){SendMessage(p.hit.Handle,msg,(IntPtr)(msg==513||msg==512?1:0),(IntPtr)(pt.X+(pt.Y<<16)));}
 static void Click(Pet p){var pt=Body(p);Msg(p,513,pt);Msg(p,514,pt);}
 static void Check(long now,long dt){
  try{
   var p=pets[0];
   if(phase==0){
    foreach(var x in pets){x.Start("idle");x.DoubleRequested+=id=>events++;}
    foreach(var x in pets)x.paused=true;
    Msg(p,516,Body(p));
    using(var b=new Bitmap(active.Width,active.Height)){active.DrawToBitmap(b,new Rectangle(Point.Empty,b.Size));b.Save(Path.Combine(qa,"menu.png"));}
    Log("menu="+active.Visible+" disabled="+!active.Items[1].Enabled);
    active.Close();phase++;return;
   }
   if(phase==1){
    foreach(var x in pets){
     using(var m=Build(x)){
      m.Items[2].PerformClick();bool sleep=x.state=="sleep";
      m.Items[3].PerformClick();bool pause=x.paused;
      var sizes=((ToolStripMenuItem)m.Items[4]).DropDownItems;
      Point a=x.anchor;bool ok=true;
      foreach(ToolStripMenuItem q in sizes){q.PerformClick();Log("scale "+x.size+" expected="+x.d+" mask="+x.hit.Width+" visual="+x.pic.Width+" anchor="+x.anchor+" base="+a);ok&=x.anchor==a&&x.hit.Width==x.d&&x.pic.Width==x.d&&x.hit.Location==x.Origin&&x.pic.Location==x.Origin;}
      sizes[2].PerformClick();m.Items[5].PerformClick();
      Log(x.name+" rest="+sleep+" pause="+pause+" scale="+ok+" hidden="+!x.hit.Visible);
     }
    }
    using(var menu=Build(null))menu.Items[1].PerformClick();
    Log("restored="+pets.TrueForAll(x=>x.hit.Visible&&x.pic.Visible)+" tray="+tray.Visible);
    foreach(var x in pets){x.paused=false;x.Start("idle");x.Render();Click(x);}
    phase++;begin=Now;return;
   }
   if(phase==2){
    if(now-begin<SystemInformation.DoubleClickTime+100)return;
    Log("singles="+pets.TrueForAll(x=>x.singles==1&&x.state=="click"));
    foreach(var x in pets){
     Click(x);Click(x);
     var pt=Body(x);var a=x.anchor;Msg(x,513,pt);Msg(x,512,new Point(pt.X,pt.Y-40));Msg(x,514,pt);
     Log(x.id+" drag="+(x.anchor.Y==a.Y-40)+" double="+x.doubles+" singles="+x.singles);
     x.anchor=a;x.Start("idle");x.Render();
    }
    Log("reserved="+events);AskExit();
    phase++;return;
   }
   if(phase==3){
    foreach(var x in pets){
     for(int i=0;i<20;i++){
      if(Layer.WindowFromPoint(x.hit.PointToScreen(Body(x)))==x.hit.Handle)hits++;
      if(Layer.WindowFromPoint(x.hit.PointToScreen(new Point(i,1)))==back.Handle)gaps++;
     }
     for(int y=0;y<x.d;y++)for(int u=0;u<x.d;u++){
      int alpha=x.shown.image.GetPixel(u,y).A;
      if(alpha>5&&alpha<120&&x.shown.mask.GetPixel(u,y).A==0&&extra<100*(pets.IndexOf(x)+1)){
       extra++;if(Layer.WindowFromPoint(x.hit.PointToScreen(new Point(u,y)))==back.Handle)glow++;
      }
     }
     x.Start("idle");x.duration=60000;x.draws=0;
    }
    Log("body="+hits+"/80 gap="+gaps+"/80 halo="+glow+"/"+extra);
    phase++;begin=now;cpu=proc.TotalProcessorTime;return;
   }
   peak=Math.Max(peak,dt);
   foreach(var x in pets){
    if(phase==4&&x.state!="idle")x.Start("idle");
    if(phase==5&&x.state!="move")x.Start("move");
   }
   if(now-begin<20000)return;
   proc.Refresh();var used=proc.TotalProcessorTime;int draws=0;
   foreach(var x in pets){draws+=x.draws;x.draws=0;x.Start("move");}
   Log("phase="+phase+" ms="+(now-begin)+" CPUms="+(used-cpu).TotalMilliseconds+" private="+proc.PrivateMemorySize64+" peak="+peak+" draws="+draws);
   peak=0;cpu=used;begin=now;phase++;if(phase==6)Application.ExitThread();
  }catch(Exception ex){Log(ex.ToString());Application.ExitThread();}
 }
}

