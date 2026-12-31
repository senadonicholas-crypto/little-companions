using System;
using System.IO;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Imaging;
using System.Drawing.Drawing2D;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using System.Web.Script.Serialization;
using System.Windows.Forms;

public class Frame {public string src; public int durationMs; public Bitmap image;}
public class Clip {public Frame[] frames; public bool loop; public string completion;
 public int Length {get{int t=0;foreach(var f in frames)t+=f.durationMs;return t;}}
 public Frame At(long t){
  if(loop)t%=Length;
  foreach(var f in frames){if(t<f.durationMs)return f;t-=f.durationMs;}
  return frames[frames.Length-1];
 }}
public class Character { public Dictionary<string,Clip> animations; }
public class Pivot {public int x,y;}
public class CanvasInfo {public int width,height;public Pivot pivot;}
public class Manifest {public Dictionary<string,Character> characters;public CanvasInfo canvas;public int defaultDisplaySize;}
class Pet {
 public Character data; public string state="idle"; public long since,until;
 public int step,slot,x; public bool left; public double offset,origin,target;
 public Frame current; public string[] cycle;
 public void Start(string name,long now,int ms){
  state=name;since=now;until=now+ms;
  if(name=="move"){origin=offset;target=offset>=0? -1:1;left=target<origin;}
  else left=false;
 }
 public bool Advance(long now,int width,int d){
  if(now>=until){
   if(state=="click")Start("idle",now,2400);
   else{
    string s=cycle[step++%cycle.Length];int length=data.animations[s].Length;
    Start(s,now,s=="sleep"?length+3200:length*(s=="move"?5:2));
   }
  }
  if(state=="move")offset=origin+(target-origin)*(.5-.5*Math.Cos(Math.PI*Math.Min(1,(now-since)/(double)(until-since))));
  var f=data.animations[state].At(now-since);
  int pos=(int)Math.Round((slot+.5)*width/4-d*.5+offset*(width/4.0-d)*.45);
  bool change=current!=f||pos!=x;current=f;x=pos;return change;
 }
}
class Companions:Form {
 [DllImport("user32.dll")] static extern bool SetProcessDPIAware();
 [DllImport("user32.dll")] static extern IntPtr WindowFromPoint(Point p);
 [DllImport("gdi32.dll")] static extern IntPtr CreateCompatibleDC(IntPtr dc);
 [DllImport("gdi32.dll")] static extern IntPtr SelectObject(IntPtr dc,IntPtr obj);
 [DllImport("gdi32.dll")] static extern bool DeleteObject(IntPtr obj);
 [DllImport("gdi32.dll")] static extern bool DeleteDC(IntPtr dc);
 [StructLayout(LayoutKind.Sequential,Pack=1)] struct Blend {public byte op,flags,alpha,format;}
 [DllImport("user32.dll",SetLastError=true)] static extern bool UpdateLayeredWindow(IntPtr window,IntPtr dst,ref Point pos,ref Size sz,IntPtr dc,ref Point src,int key,ref Blend blend,int flags);
 protected override CreateParams CreateParams {get{var p=base.CreateParams;p.ExStyle|=0x80000;return p;}}
 static string root=AppDomain.CurrentDomain.BaseDirectory;
 static string folder=Path.GetFullPath(Path.Combine(root,@"..\assets\Little_Companions_LC01F"));
 static string qa=Path.Combine(root,"qa");
 static string[] ids={"lume","ponto","gemi","alisio"};
 static Rectangle area;
 static int d;
 static Rectangle CalculateStripBounds(){
  area=Screen.PrimaryScreen.WorkingArea;
  using(var g=Graphics.FromHwnd(IntPtr.Zero))d=Math.Min(area.Width/5,(int)Math.Round(112*g.DpiX/96));
  int width=Math.Min(area.Width,8*d);
  return new Rectangle(area.Left+(area.Width-width)/2,area.Bottom-d+d/8-3,width,d-d/8+3);
 }
 Pet[] pets=new Pet[4]; Timer timer=new Timer(); Stopwatch clock=new Stopwatch();
 // Uma superfície BGRA premultiplicada compartilhada entre GDI+ e a janela.
 [StructLayout(LayoutKind.Sequential)] struct Header {
  public uint size;public int width,height;public ushort planes,bits;
  public uint compression,bytes;public int xppm,yppm;public uint colors,important;
 }
 [DllImport("gdi32.dll")] static extern IntPtr CreateDIBSection(IntPtr dc,ref Header header,uint usage,out IntPtr pixels,IntPtr section,uint offset);
 IntPtr dc,h,old;
 Bitmap surface; Manifest manifest; bool test; int anchor;
 bool simulated;int external;int[] perPet=new int[4];int updates,checks,bodies,gaps,clicks,phase;long start,last,maxGap;TimeSpan cpu;
 Process me=Process.GetCurrentProcess(); IntPtr under;
 void Log(string s){File.AppendAllText(Path.Combine(qa,"teste.txt"),s+Environment.NewLine);}
 Companions(bool testing,IntPtr background){
  test=testing;under=background;
  FormBorderStyle=FormBorderStyle.None;TopMost=true;StartPosition=FormStartPosition.Manual;Text="Little Companions · LC.02A";
  Bounds=CalculateStripBounds();
  manifest=new JavaScriptSerializer().Deserialize<Manifest>(File.ReadAllText(Path.Combine(folder,"manifest.json")));
  var cv=manifest.canvas;
  anchor=(int)Math.Round(d*cv.pivot.y/(double)cv.height);
  if(cv.width!=cv.height||cv.pivot.x*2!=cv.width||manifest.defaultDisplaySize!=112)throw new InvalidDataException();
  // Mantém as margens abaixo do pivô, inclusive as sombras.
  Bounds=new Rectangle(Left,area.Bottom-anchor-3,Width,d);
  dc=CreateCompatibleDC(IntPtr.Zero);
  Header header=new Header{size=40,width=Width,height=-d,planes=1,bits=32};
  IntPtr pixels;
  h=CreateDIBSection(dc,ref header,0,out pixels,IntPtr.Zero,0);
  if(h==IntPtr.Zero||dc==IntPtr.Zero)throw new InvalidOperationException("Falha na superfície gráfica");
  old=SelectObject(dc,h);
  surface=new Bitmap(Width,d,Width*4,PixelFormat.Format32bppPArgb,pixels);
  int count=0,clips=0;
  for(int i=0;i<4;i++){
   var p=pets[i]=new Pet{data=manifest.characters[ids[i]],slot=i,offset=i%2==0?-.55:.55};
   string extra=i==1?"build":i==2?"discover":"work";
   p.cycle=new[]{"move","work","idle","move",extra,"sleep","idle"};
   p.step=new[]{0,1,3,5}[i];p.Start("idle",0,1300+1100*i);
   foreach(var a in p.data.animations.Values){
    clips++;
    foreach(var f in a.frames){
     using(var src=new Bitmap(Path.Combine(folder,f.src))){
      if(src.Width!=cv.width||src.Height!=cv.height||f.durationMs<=0)throw new InvalidDataException(f.src);
      f.image=new Bitmap(d,d,PixelFormat.Format32bppPArgb);
      using(var g=Graphics.FromImage(f.image)){
       g.InterpolationMode=InterpolationMode.HighQualityBicubic;g.PixelOffsetMode=PixelOffsetMode.HighQuality;
       g.DrawImage(src,new Rectangle(0,0,d,d));
      }
     } count++;
    }
   }
  }
  if(test){Log("sprites="+count+" clips="+clips+" canvas="+d+" anchor="+anchor+" bounds="+Bounds);Sheet();}
  timer.Interval=30;timer.Tick+=(s,e)=>TickScene();
  KeyDown+=(s,e)=>{if(e.KeyCode==Keys.Escape)Close();};
 }
 protected override void OnShown(EventArgs e){
  base.OnShown(e);clock.Start();cpu=me.TotalProcessorTime;
  if(test)foreach(var p in pets)p.Start("idle",0,60000);
  TickScene();timer.Start();
 }
 protected override void OnMouseDown(MouseEventArgs e){
  if(test&&!simulated&&e.Button==MouseButtons.Left){external++;return;}
  if(e.Button==MouseButtons.Right){Close();return;}
  if(e.Button!=MouseButtons.Left)return;
  foreach(var p in pets)if(e.X>=p.x&&e.X<p.x+d&&surface.GetPixel(e.X,e.Y).A>0){
   p.Start("click",clock.ElapsedMilliseconds,p.data.animations["click"].Length);clicks++;perPet[p.slot]++;break;
  }
 }
 void Present(){
  using(var g=Graphics.FromImage(surface)){
   g.Clear(Color.Transparent);
   foreach(var p in pets){
    if(p.left){g.TranslateTransform(p.x+d,0);g.ScaleTransform(-1,1);g.DrawImageUnscaled(p.current.image,0,0);g.ResetTransform();}
    else g.DrawImageUnscaled(p.current.image,p.x,0);
   }
  }

  {
   var pos=Location;var sz=surface.Size;var src=Point.Empty;var blend=new Blend{alpha=255,format=1};
   if(!UpdateLayeredWindow(Handle,IntPtr.Zero,ref pos,ref sz,dc,ref src,0,ref blend,2))throw new System.ComponentModel.Win32Exception();
  }
  updates++;
 }
 void TickScene(){
  long now=clock.ElapsedMilliseconds;bool dirty=false;
  foreach(var p in pets){if(test&&phase==1&&now>=p.until)p.Start("move",now,p.data.animations["move"].Length*5);dirty|=p.Advance(now,Width,d);}
  if(dirty)Present();
  if(!test)return;
  maxGap=Math.Max(maxGap,now-last);last=now;
  if(phase==2){Validate(now);return;}
  if(now-start<20000)return;
  me.Refresh();var used=me.TotalProcessorTime;
  Log(string.Format("phase={0} ms={1} CPUms={2} private={3} workingSet={4} updates={5} maxTickMs={6}",phase,now-start,(used-cpu).TotalMilliseconds,me.PrivateMemorySize64,me.WorkingSet64,updates,maxGap));
  phase++;cpu=used;start=now;maxGap=updates=0;
  foreach(var p in pets)p.Start("move",now,phase==1?p.data.animations["move"].Length*5:5000);
 }
 void Validate(long now){
  if(checks<80){
   var p=pets[checks%4];Point center=new Point(p.x+d/2,d*2/3);
   for(int y=d/3;y<d && surface.GetPixel(center.X,center.Y).A<160;y++)center.Y=y;
   if(WindowFromPoint(PointToScreen(center))==Handle)bodies++;
   var gap=WindowFromPoint(PointToScreen(new Point(p.x+3,2)));if(checks==0)Log("firstGap="+gap+" foreground="+Handle);if(gap==under && under!=IntPtr.Zero)gaps++;
   if(checks>=76){simulated=true;OnMouseDown(new MouseEventArgs(MouseButtons.Left,1,center.X,center.Y,0));simulated=false;}
   checks++;
  }else if(now-start>4600){
   Log("body="+bodies+"/80 gaps="+gaps+"/80 greetings="+clicks+" perPet="+string.Join(",",perPet)+" otherLeft="+external+" final="+string.Join(",",Array.ConvertAll(pets,p=>p.state)));
   OnMouseDown(new MouseEventArgs(MouseButtons.Right,1,0,0,0));
  }
 }
 void Sheet(){
  using(var sheet=new Bitmap(4*d,6*d))using(var g=Graphics.FromImage(sheet)){
   for(int row=0;row<6;row++)for(int i=0;i<4;i++){
    var a=pets[i].data.animations[new[]{"idle","idle","move","work","sleep","click"}[row]];
    g.FillRectangle(row%2==0?Brushes.White:Brushes.MidnightBlue,i*d,row*d,d,d);
    g.DrawImageUnscaled(a.frames[row>=3?a.frames.Length-1:0].image,i*d,row*d);
   }
   sheet.Save(Path.Combine(qa,"poses.png"),ImageFormat.Png);
  }
 }
 protected override void OnFormClosed(FormClosedEventArgs e){
  timer.Stop();timer.Dispose();surface.Dispose();SelectObject(dc,old);DeleteObject(h);DeleteDC(dc);
  foreach(var p in pets)foreach(var a in p.data.animations.Values)foreach(var f in a.frames)f.image.Dispose();
  me.Dispose();base.OnFormClosed(e);
 }
 [STAThread] static void Main(string[] args){
  SetProcessDPIAware();bool test=args.Length>0&&args[0]=="qa";
  try{
   if(args.Length>0&&args[0]=="back"){
    using(var b=new Form{StartPosition=FormStartPosition.Manual,FormBorderStyle=FormBorderStyle.None,Bounds=CalculateStripBounds(),TopMost=true,BackColor=Color.White,Text="LC QA"}){
     b.Shown+=(s,e)=>File.WriteAllText(Path.Combine(qa,"background.txt"),b.Handle.ToInt64().ToString());var t=new Timer{Interval=60000};t.Tick+=(s,e)=>b.Close();t.Start();Application.Run(b);t.Dispose();
    }return;
   }
   Process other=null;IntPtr background=IntPtr.Zero;
   if(test){
    other=Process.Start(Application.ExecutablePath,"back");other.WaitForInputIdle(5000);System.Threading.Thread.Sleep(500);background=new IntPtr(long.Parse(File.ReadAllText(Path.Combine(qa,"background.txt"))));
    File.WriteAllText(Path.Combine(qa,"teste.txt"),"pid="+Process.GetCurrentProcess().Id+" background="+background+Environment.NewLine);
   }
   try{using(var app=new Companions(test,background)){Application.Run(app);if(test)app.Log("closed="+app.IsDisposed);}}
   finally{if(other!=null){if(!other.HasExited)other.CloseMainWindow();other.Dispose();}}
  }catch(Exception ex){if(test)File.AppendAllText(Path.Combine(qa,"teste.txt"),ex.ToString());else MessageBox.Show(ex.Message,"Little Companions");Environment.ExitCode=1;}
 }
}



