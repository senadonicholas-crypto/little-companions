using System;
using System.Drawing;
using System.IO;
using System.Windows.Forms;
using System.Runtime.InteropServices;
partial class Studio {

 static bool diagnostic;
 public static void TraceHit(string id,string evt){
  if(diagnostic)try{File.AppendAllText(Path.Combine(root,"qa","mouse.txt"),id+" "+evt+Environment.NewLine);}catch(IOException){}
 }
 [DllImport("user32.dll")]static extern IntPtr SendMessage(IntPtr h,int msg,IntPtr w,IntPtr l);
 static bool routed;
 static Form back;static Point at;static int phase,index,gaps,left,right,up;static long next;
 static string file=Path.Combine(root,"qa","rota.txt");
 static void Log(string text){File.AppendAllText(file,text+Environment.NewLine);}
 static void Prepare(){
  File.WriteAllText(file,"WindowFromPoint + SendMessage, escala="+dpi+Environment.NewLine);
  back=new Form{FormBorderStyle=FormBorderStyle.None,StartPosition=FormStartPosition.Manual,Bounds=new Rectangle(area.Left,area.Bottom-Px(200),area.Width,Px(200)),TopMost=true,ShowInTaskbar=false};
  back.MouseDown+=(s,e)=>gaps++;back.Show();next=300;
 }
 static void Finish(){if(back!=null)back.Dispose();Log("fim");}
 static Point Body(Pet p){
  for(int y=p.d*2/3;y>0;y--)for(int x=p.d/2;x<p.d*2/3;x++)if(p.shown.mask.GetPixel(x,y).A>180)return p.hit.PointToScreen(new Point(x,y));
  throw new Exception("Sem corpo");
 }
 static void Input(Point pt,uint flag){
  
  var h=Layer.WindowFromPoint(pt);
  if(!back.Bounds.Contains(pt)||(h!=back.Handle&&!pets.Exists(p=>p.hit.Handle==h||p.pic.Handle==h)))throw new Exception("Ponto fora do teste");
  {
   routed=false;
   var point=Control.FromHandle(h).PointToClient(pt);
   SendMessage(h,flag==2?513:flag==4?514:flag==8?516:517,(IntPtr)(flag==2?1:0),(IntPtr)(point.X+(point.Y<<16)));
  }
 }
 static void Check(long now,long dt){
  if(now<next)return;next=now+110;
  try{
   var p=pets[index];
   switch(phase++){
    case 0: routed=false;
     foreach(var t in pets){
      t.paused=true;
      t.hit.MouseDown+=(s,e)=>{if(e.Button==MouseButtons.Left)left++;else right++;};
      t.hit.MouseUp+=(s,e)=>up++;
     }break;
    case 1:
     at=Body(p);Log(p.id+" hit="+(Layer.WindowFromPoint(at)==p.hit.Handle));Input(at,2);break;
    case 2:Input(at,4);next=now+SystemInformation.DoubleClickTime+150;break;
    case 3:Log("saudacao="+p.singles+" estado="+p.state);p.Start("idle");p.Render();at=Body(p);Input(at,2);break;
    case 4:p.MoveTo(new Point(at.X,at.Y-35));break;
    case 5:Input(new Point(at.X,at.Y-35),4);break;
    case 6:Log("arraste="+(area.Bottom-3-p.anchor.Y));at=p.hit.PointToScreen(new Point(3,3));Input(at,2);Input(at,4);break;
    case 7:at=Body(p);Input(at,8);Input(at,16);break;
    case 8:Log("menu="+(active!=null&&active.Visible));if(active!=null)active.Close();
     if(++index<4){phase=1;break;}
     Log("cursorDisponivel="+routed);Log("esquerdo="+left+" direito="+right+" soltou="+up+" fundo="+gaps);Application.ExitThread();break;
   }
  }catch(Exception e){Log(e.Message);Application.ExitThread();}
 }
}



