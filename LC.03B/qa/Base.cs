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

public class Frame {public string src; public int durationMs; public Bitmap image,mask;}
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
class Layer:Form {
 [DllImport("user32.dll")] public static extern bool SetProcessDPIAware();
 [DllImport("user32.dll")] public static extern IntPtr WindowFromPoint(Point p);
 [DllImport("gdi32.dll")] static extern IntPtr CreateCompatibleDC(IntPtr dc);
 [DllImport("gdi32.dll")] static extern IntPtr SelectObject(IntPtr dc,IntPtr obj);
 [DllImport("gdi32.dll")] static extern bool DeleteObject(IntPtr obj);
 [DllImport("gdi32.dll")] static extern bool DeleteDC(IntPtr dc);
 [StructLayout(LayoutKind.Sequential,Pack=1)] struct Blend {public byte op,flags,alpha,format;}
 [DllImport("user32.dll",SetLastError=true)] static extern bool UpdateLayeredWindow(IntPtr window,IntPtr dst,ref Point pos,ref Size sz,IntPtr dc,ref Point src,int key,ref Blend blend,int flags);
 [StructLayout(LayoutKind.Sequential)] struct Header { public uint size;public int width,height;public ushort planes,bits;
  public uint compression,bytes;public int xppm,yppm;public uint colors,important;
 }
 [DllImport("gdi32.dll")] static extern IntPtr CreateDIBSection(IntPtr dc,ref Header header,uint usage,out IntPtr pixels,IntPtr section,uint offset);
 IntPtr dc,h,old;
 Bitmap surface;

 readonly bool art;
 public Layer(bool visual){
  art=visual;FormBorderStyle=FormBorderStyle.None;StartPosition=FormStartPosition.Manual;
  ShowInTaskbar=false;TopMost=true;AutoScaleMode=AutoScaleMode.None;
  SetStyle(ControlStyles.StandardDoubleClick,false);
  FormClosing+=(s,e)=>{if(e.CloseReason==CloseReason.UserClosing){e.Cancel=true;Studio.AskExit();}};
 }
 protected override bool ShowWithoutActivation{get{return true;}}
 protected override CreateParams CreateParams{get{var p=base.CreateParams;p.ExStyle|=0x80000|0x80|(art?0x08000020:0);return p;}}
 void Release(){
  if(surface!=null){surface.Dispose();surface=null;}
  if(dc!=IntPtr.Zero){SelectObject(dc,old);DeleteObject(h);DeleteDC(dc);dc=IntPtr.Zero;}
 }
 protected override void Dispose(bool disposing){if(disposing)Release();base.Dispose(disposing);}
 public void Put(Bitmap image,Point pos,bool flip){
  int d=image.Width;
  if(surface==null||surface.Width!=d){
   Release();Bounds=new Rectangle(pos,new Size(d,d));dc=CreateCompatibleDC(IntPtr.Zero);
   Header header=new Header{size=40,width=d,height=-d,planes=1,bits=32};
   IntPtr pixels;h=CreateDIBSection(dc,ref header,0,out pixels,IntPtr.Zero,0);
   if(h==IntPtr.Zero)throw new System.ComponentModel.Win32Exception();
   old=SelectObject(dc,h);surface=new Bitmap(d,d,d*4,PixelFormat.Format32bppPArgb,pixels);
  }
  using(var g=Graphics.FromImage(surface)){
   g.Clear(Color.Transparent);
   if(flip){g.TranslateTransform(d,0);g.ScaleTransform(-1,1);}
   g.DrawImageUnscaled(image,0,0);
  }
  var sz=surface.Size;var src=Point.Empty;var blend=new Blend{alpha=255,format=1};
  if(!UpdateLayeredWindow(Handle,IntPtr.Zero,ref pos,ref sz,dc,ref src,0,ref blend,2))throw new System.ComponentModel.Win32Exception();
 }
}
partial class Pet:IDisposable {
 public string name,id;public Color accent;public Character data;
 public Layer pic=new Layer(true),hit=new Layer(false);
 public int size,d,step,singles,doubles,draws;
 public bool paused,hidden,drag,down,menu,flip;
 public string state="idle";public Frame shown;
 public Point anchor;Point press,prior,clickAt;long pending,age;public long duration;
 int from,to,slot;string[] cycle;bool mirrored;
 public event Action<string> DoubleRequested;
 public Pet(int i,string key,string title,string color,Character c){
  id=key;name=title;slot=i;accent=ColorTranslator.FromHtml(color);data=c;
  cycle=new[]{"move","idle","work","idle","move","idle",i==1?"build":i==2?"discover":"work","sleep","idle"};
  step=new[]{0,2,4,7}[i];duration=1800+i*1050;
  var a=Studio.area;int w=Math.Min(a.Width,Studio.Px(896));
  anchor=new Point(a.Left+(a.Width-w)/2+(2*i+1)*w/8,a.Bottom-3);
  ScaleTo(112);
  hit.MouseDown+=(s,e)=>{Studio.TraceHit(id,"down "+e.Button);Press(e.Button,hit.PointToScreen(e.Location));};
  hit.MouseMove+=(s,e)=>{if((e.Button&MouseButtons.Left)!=0)MoveTo(hit.PointToScreen(e.Location));};
  hit.MouseUp+=(s,e)=>{Studio.TraceHit(id,"up "+e.Button+(drag?" drag":""));Release(e.Button,hit.PointToScreen(e.Location));};
  hit.MouseCaptureChanged+=(s,e)=>{if(!hit.Capture&&down)hit.BeginInvoke((Action)(()=>{if(down&&!hit.Capture)down=drag=false;}));};
 }
 // Apenas o maior componente conectado de alpha forte recebe cliques.
 Bitmap Mask(Bitmap src){
  int n=src.Width,N=n*n;var r=new Rectangle(0,0,n,n);var fmt=PixelFormat.Format32bppPArgb;
  var bits=src.LockBits(r,ImageLockMode.ReadOnly,fmt);int[] a=new int[N],q=new int[N],best=new int[0];
  Marshal.Copy(bits.Scan0,a,0,N);src.UnlockBits(bits);
  for(int j=0;j<N;j++)if(a[j]<0){
   radius=Math.Max(radius,Math.Abs(j%n-n/2)+1);
   above=Math.Max(above,Pivot-j/n);below=Math.Max(below,j/n-Pivot+1);
  }
  for(int i=0;i<N;i++){
   if(a[i]>=0)continue;int tail=1;q[0]=i;a[i]=0;
   for(int j=0;j<tail;j++){
    int p=q[j];
    if(p%n>0&&a[p-1]<0){a[p-1]=0;q[tail++]=p-1;}
    if(p%n<n-1&&a[p+1]<0){a[p+1]=0;q[tail++]=p+1;}
    if(p>=n&&a[p-n]<0){a[p-n]=0;q[tail++]=p-n;}
    if(p<N-n&&a[p+n]<0){a[p+n]=0;q[tail++]=p+n;}
   }
   if(tail>best.Length){best=new int[tail];Array.Copy(q,best,tail);}
  }
  if(best.Length==0)throw new InvalidDataException("Máscara vazia");
   // O corpo recebe os pixels originais. A camada passiva conserva os efeitos.
  bits=src.LockBits(r,ImageLockMode.ReadWrite,fmt);
  Marshal.Copy(bits.Scan0,q,0,N);
  Array.Clear(a,0,N);
  foreach(int p in best){a[p]=q[p];q[p]=0;}
  Marshal.Copy(q,0,bits.Scan0,N);src.UnlockBits(bits);
  var result=new Bitmap(n,n,fmt);bits=result.LockBits(r,ImageLockMode.WriteOnly,fmt);
  Marshal.Copy(a,0,bits.Scan0,N);result.UnlockBits(bits);return result;
 }
 public void ScaleTo(int logical){
  Studio.Interrupt(this);radius=above=below=0;size=logical;d=Studio.Px(size);shown=null;
  foreach(var a in data.animations.Values)foreach(var f in a.frames){
   using(var src=new Bitmap(Path.Combine(Studio.folder,f.src))){
    if(f.image!=null){f.image.Dispose();f.mask.Dispose();}
    f.image=new Bitmap(d,d,PixelFormat.Format32bppPArgb);
    using(var g=Graphics.FromImage(f.image)){
     g.InterpolationMode=InterpolationMode.HighQualityBicubic;g.PixelOffsetMode=PixelOffsetMode.HighQuality;
     g.DrawImage(src,new Rectangle(0,0,d,d));
    }f.mask=Mask(f.image);
   }
  }
  Clamp();from=anchor.X;if(state=="move")Start("idle");Render();
 }
 void Clamp(){
  var a=Studio.area;
  anchor.X=Math.Max(a.Left+d/2,Math.Min(a.Right-(d-d/2),anchor.X));
  anchor.Y=Math.Max(a.Top+Pivot,Math.Min(a.Bottom-3,anchor.Y));
 }
 public int Pivot{get{return (int)Math.Round(d*.875);}}
 public Point Origin{get{return new Point(anchor.X-d/2,anchor.Y-Pivot);}}
 public void ShowPet(bool show){
  Studio.Interrupt(this);hidden=!show;pending=0;
  if(show){Render();pic.Show();hit.Show();}else{hit.Hide();pic.Hide();}
 }
 public void Start(string s){
  state=s;age=0;int len=data.animations[s].Length;
  duration=s=="sleep"?len+4200:s=="click"?len:len*2;
  if(s=="move"){
   from=anchor.X;var a=Studio.area;
   int sign=flip?1:-1;if(from<a.Left+d)sign=1;if(from>a.Right-d)sign=-1;
   int span=Studio.Px(new[]{70,60,88,96}[slot]);
   to=Math.Max(a.Left+d/2,Math.Min(a.Right-(d-d/2),from+sign*span));
   flip=to<from;duration=len*new[]{5,6,6,6}[slot];
  }
 }
 public void Render(){
  if(Studio.fast)return;
  Frame f=data.animations[state].At(age);var pos=Origin;
  if(shown!=f||mirrored!=flip){
   pic.Put(f.image,pos,flip);hit.Put(f.mask,pos,flip);shown=f;mirrored=flip;draws++;
  }else if(hit.Location!=pos){pic.Location=pos;hit.Location=pos;draws++;}
 }
 public void Advance(long delta){
  if(hidden||down||menu)return;
  if(pending!=0){if(Studio.Now>=pending)Greet();return;}
  if(paused&&state!="click")return;
  age+=delta;
  if(state=="move"){
   int x=from+(int)Math.Round((to-from)*Ease(age/(double)duration));
   int safe=Studio.Limit(this,x,null);
   anchor.X=safe;
   if(safe!=x){Start("idle");Render();return;}
  }
  if(age>=duration){
   if(state=="click"||state=="sleep")Start("idle");
   else Start(cycle[step++%cycle.Length]);
  }
  Render();
 }
 public void Press(MouseButtons button,Point at){
  Studio.Interrupt(this);
  if(button==MouseButtons.Right){pending=0;return;}
  if(button!=MouseButtons.Left)return;
  down=true;drag=false;press=at;prior=anchor;hit.Capture=true;
 }
 static bool Near(Point a,Point b,Size s){return Math.Abs(a.X-b.X)<=s.Width/2&&Math.Abs(a.Y-b.Y)<=s.Height/2;}
 public void MoveTo(Point at){
  if(!down)return;
  if(!drag&&Near(press,at,SystemInformation.DragSize))return;
  drag=true;pending=0;anchor=new Point(prior.X+at.X-press.X,prior.Y+at.Y-press.Y);Clamp();Render();
 }
 public void Release(MouseButtons button,Point at){
  if(button==MouseButtons.Right){Studio.Open(this,at);return;}
  if(!down||button!=MouseButtons.Left)return;
  MoveTo(at);down=false;hit.Capture=false;
  if(drag){drag=false;Studio.Dropped(this);Start("idle");Render();return;}
  if(pending!=0){
   if(Studio.Now<=pending&&Near(at,clickAt,SystemInformation.DoubleClickSize)){
    pending=0;doubles++;if(DoubleRequested!=null)DoubleRequested(id);return;
   }
   Greet();
  }
  clickAt=at;pending=Studio.Now+SystemInformation.DoubleClickTime;
 }
 void Greet(){Studio.TraceHit(id,"saudacao");pending=0;singles++;Start("click");Render();}
 public void Dispose(){
  hit.Dispose();pic.Dispose();
  foreach(var a in data.animations.Values)foreach(var f in a.frames){f.image.Dispose();f.mask.Dispose();}
 }
}
class Paper:ProfessionalColorTable {
 public Color accent;public static Color bg=Color.FromArgb(255,250,240);
 public override Color ToolStripDropDownBackground{get{return bg;}}
 public override Color ImageMarginGradientBegin{get{return bg;}}
 public override Color ImageMarginGradientMiddle{get{return bg;}}
 public override Color ImageMarginGradientEnd{get{return bg;}}
 public override Color MenuItemSelected{get{return Color.FromArgb((accent.R+510)/3,(accent.G+510)/3,(accent.B+510)/3);}}
 public override Color MenuItemBorder{get{return MenuItemSelected;}}
 public override Color MenuBorder{get{return Color.FromArgb(208,197,179);}}
}
partial class Studio {
 public static string root=Path.GetFullPath(Path.Combine(AppDomain.CurrentDomain.BaseDirectory,"..")),folder=Path.GetFullPath(Path.Combine(root,@"..\assets\Little_Companions_LC01F"));
 public static Rectangle area;
 static double dpi;
 public static int Px(int v){return (int)Math.Round(v*dpi);}
 static Stopwatch watch=new Stopwatch();public static long Now{get{return watch.ElapsedMilliseconds;}}
 static List<Pet> pets=new List<Pet>();static Timer timer=new Timer();
 static ContextMenuStrip active;static NotifyIcon tray;static bool confirming,testing;
 static long last;
 static ToolStripMenuItem Item(ToolStripItemCollection list,string title,Action action){
  var item=new ToolStripMenuItem(title){Padding=new Padding(6,5,10,5),ForeColor=Color.FromArgb(37,52,73)};
  if(action!=null)item.Click+=(s,e)=>action();
  list.Add(item);return item;
 }
 public static void AskExit(){
  if(confirming)return;confirming=true;
  bool yes=testing?false:MessageBox.Show("Encerrar todos os companheiros?","Little Companions",MessageBoxButtons.YesNo,MessageBoxIcon.Question,MessageBoxDefaultButton.Button2)==DialogResult.Yes;
  confirming=false;if(yes)Application.ExitThread();
 }
 static void Settings(ToolStripItemCollection items,Pet p){
  Item(items,"Abrir aplicativo associado",null).Enabled=false;
  Item(items,"Descansar",()=>{Interrupt(p);p.paused=false;p.Start("sleep");p.Render();});
  Item(items,p.paused?"Retomar animações":"Pausar animações",()=>{Interrupt(p);p.paused=!p.paused;});
  var sizes=Item(items,"Alterar tamanho",null);
  foreach(int v in new[]{80,96,112,144,192}){
   int value=v;Item(sizes.DropDownItems,value+" px",()=>p.ScaleTo(value)).Checked=p.size==v;
  }
  Item(items,p.hidden?"Mostrar mascote":"Ocultar mascote",()=>p.ShowPet(p.hidden));
 }
 static ContextMenuStrip Build(Pet p){
  var color=p==null?Color.FromArgb(229,189,112):p.accent;
  var m=new ContextMenuStrip{Renderer=new ToolStripProfessionalRenderer(new Paper{accent=color}),BackColor=Paper.bg,ShowImageMargin=false};
  var title=Item(m.Items,p==null?"Little Companions":p.name,null);
  title.Font=new Font(SystemFonts.MenuFont,FontStyle.Bold);title.BackColor=color;title.Padding=new Padding(12,9,12,9);
  if(p!=null)Settings(m.Items,p);
  else{
   Item(m.Items,"Mostrar todos",()=>pets.ForEach(x=>x.ShowPet(true)));
   foreach(var pet in pets){
    Pet x=pet;var sub=Item(m.Items,x.name+(x.hidden?" · oculto":""),null);
    sub.BackColor=x.accent;Settings(sub.DropDownItems,x);
   }
  }
  m.Items.Add(new ToolStripSeparator());
  Item(m.Items,"Encerrar todos os companheiros…",AskExit).ForeColor=Color.FromArgb(142,59,48);
  return m;
 }
 public static void Open(Pet p,Point at){
  if(active!=null)active.Close();
  var m=Build(p);active=m;if(p!=null)p.menu=true;
  m.Closed+=(s,e)=>{
   if(p!=null)p.menu=false;if(active==m)active=null;
   pets[0].pic.BeginInvoke((Action)(()=>{m.Items[0].Font.Dispose();m.Dispose();}));
  };
  m.Show(at);
 }
 static void InitTray(){
  tray=new NotifyIcon{Icon=SystemIcons.Information,Text="Little Companions · Configurações",Visible=true};
  tray.MouseClick+=(s,e)=>Open(null,Cursor.Position);
 }
 [STAThread] static void Main(string[] args){
  Layer.SetProcessDPIAware();Application.EnableVisualStyles();
  testing=args.Length>0&&args[0]=="qa";diagnostic=args.Length>0&&args[0]=="diagnostico";
  try{
   area=Screen.PrimaryScreen.WorkingArea;
   using(var g=Graphics.FromHwnd(IntPtr.Zero))dpi=g.DpiX/96.0;
   var manifest=new JavaScriptSerializer().Deserialize<Manifest>(File.ReadAllText(Path.Combine(folder,"manifest.json")));
   if(manifest.canvas.width!=288||manifest.canvas.height!=288||manifest.canvas.pivot.x!=144||manifest.canvas.pivot.y!=252)throw new InvalidDataException();
   if(testing)Prepare();
   string[] keys={"lume","ponto","gemi","alisio"},names={"Lume de Bolso","Ponto","Gemi","Alísio"},colors={"#F3C67A","#9CD6BD","#D8BCF7","#ADDDF4"};
   for(int i=0;i<4;i++){
    var p=new Pet(i,keys[i],names[i],colors[i],manifest.characters[keys[i]]);
    pets.Add(p);p.ShowPet(true);
   }
   if(args.Length>0&&args[0]=="bench"){Bench();return;}if(args.Length>0&&args[0]=="socialqa"){SpatialTest();return;}
   InitTray();timer.Interval=30;watch.Start();
   timer.Tick+=(s,e)=>{
    long now=Now,dt=now-last;last=now;
    SpatialTick(Math.Min(dt,100));
    if(testing)Check(now,dt);
   };
   timer.Start();Application.Run();
  }catch(Exception ex){if(args.Length>0&&args[0]=="bench"){Bench();return;}if(args.Length>0&&args[0]=="socialqa")File.AppendAllText(Path.Combine(root,"qa","social.txt"),ex.ToString());else if(testing)Log(ex.ToString());else MessageBox.Show(ex.Message,"Little Companions");Environment.ExitCode=1;}
  finally{
   timer.Dispose();if(tray!=null){tray.Visible=false;tray.Dispose();}
   foreach(var p in pets)p.Dispose();if(testing)Finish();
  }
 }
}







