using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
partial class Studio {
 static Dictionary<string,int> frequency=new Dictionary<string,int>();
 static int Frequency(Meeting m){int n;return frequency.TryGetValue(Key(m),out n)?n:0;}
 static string Activity(Pet p,string key){
  if(p.id=="ponto")return key=="lumeponto"?"build":"work";
  if(p.id=="gemi")return key=="gemilume"?"discover":"work";
  if(p.id=="alisio")return key=="alisiogemi"?"idle":key=="alisioponto"?"click":"work";
  return key=="alisiolume"?"click":"work";
 }
 static Meeting PlanFlight(Pet a,Pet b){
  Pet f=b.id=="gemi"||b.id=="alisio"?b:a.id=="gemi"||a.id=="alisio"?a:null;
  if(f==null)return null;
  var host=f==a?b:a;
  var dest=new Point(host.anchor.X+(f==a?-1:1)*(a.radius+b.radius+Gap(true)),host.anchor.Y);
  if(dest.X<area.Left+f.d/2||dest.X>area.Right-(f.d-f.d/2)||dest.Y<area.Top+f.Pivot)return null;
  int top=Math.Min(f.anchor.Y,dest.Y)-Px(42);
  foreach(var q in pets){
   if(q==f||q==host||q.hidden)continue;
   if(q.anchor.X+q.radius<Math.Min(f.anchor.X,dest.X)-f.radius||q.anchor.X-q.radius>Math.Max(f.anchor.X,dest.X)+f.radius)continue;
   if(Math.Abs(q.anchor.X-dest.X)<q.radius+f.radius+Gap(false)||Math.Abs(q.anchor.X-f.anchor.X)<q.radius+f.radius+Gap(false))return null;
   top=Math.Min(top,q.anchor.Y-q.above-f.below-Px(17));
  }
  if(top<area.Top+f.Pivot||f.anchor.Y-top>Px(220))return null;
  return new Meeting{l=a,r=b,flyer=f,home=f.anchor,landing=dest,ceiling=top};
 }
 static bool Fly(Meeting m){
  double t=Math.Min(1,m.elapsed/(double)m.length);
  if(m.stage==Stage.Leave)t=1-t;
  var f=m.flyer;
  int x=m.home.X+(int)Math.Round((m.landing.X-m.home.X)*Pet.Ease(Math.Max(0,(t-.23)/.54)));
  int y=t<.5?m.home.Y+(int)Math.Round((m.ceiling-m.home.Y)*Pet.Ease(t/.23)):
             m.landing.Y+(int)Math.Round((m.ceiling-m.landing.Y)*Pet.Ease((1-t)/.23));
  Point pt=new Point(x,y);
  if(pets.Exists(q=>!m.Has(q)&&Near(f,q,pt,0)))return false;
  f.anchor=pt;return true;
 }
 static Layer overlay;static Bitmap canvas;static Point origin;static long paintAt;
 static void ClearFX(){if(overlay!=null)overlay.Hide();paintAt=0;}
 static void DisposeFX(){if(overlay!=null)overlay.Dispose();if(canvas!=null)canvas.Dispose();}
 static void PaintFX(Meeting m){
  if(m.elapsed<paintAt)return;paintAt=m.elapsed+48;
  int unit=Math.Max(m.l.d,m.r.d),n=unit*2;
  if(overlay==null)overlay=new Layer(true);
  if(canvas==null||canvas.Width!=n){if(canvas!=null)canvas.Dispose();canvas=new Bitmap(n,n,PixelFormat.Format32bppPArgb);}
  int center=(m.l.anchor.X+m.l.radius+m.r.anchor.X-m.r.radius)/2;
  int ground=(m.l.anchor.Y+m.r.anchor.Y)/2;
  origin=new Point(center-unit,ground-unit*5/4);
  double t=Math.Min(1,m.elapsed/(double)m.length);
  using(var g=Graphics.FromImage(canvas)){
   g.Clear(Color.Transparent);g.SmoothingMode=SmoothingMode.AntiAlias;
   g.TranslateTransform(unit,unit*1.25f);g.ScaleTransform(unit/112f,unit/112f);
   var a=m.l;var b=m.r;
   if(a.id=="alisio"||b.id=="lume"&&a.id!="lume"&&b.id!="alisio"||a.id=="gemi"&&b.id=="ponto"){
    g.ScaleTransform(-1,1);a=m.r;b=m.l;
   }
   int alpha=(int)(245*Math.Min(1,Math.Min(t,1-t)*6));
   DrawStory(g,Key(m),t,alpha,(b.anchor.X-center)*112f/unit*(b==m.r?1:-1),(b.anchor.Y-ground)*112f/unit,b.d*112f/unit);
  }
  overlay.Put(canvas,origin,false);if(!overlay.Visible)overlay.Show();
 }
 static void Star(Graphics g,float x,float y,float r,Color color){
  PointF[] v=new PointF[8];for(int i=0;i<8;i++){double a=i*Math.PI/4;float k=i%2==0?r:r*.34f;v[i]=new PointF(x+k*(float)Math.Cos(a),y+k*(float)Math.Sin(a));}
  using(var b=new SolidBrush(color))g.FillPolygon(b,v);
 }
 static void DrawStory(Graphics g,string key,double t,int alpha,float bx,float by,float bd){
  float wave=(float)Math.Sin(t*6.28),lift=(float)Pet.Ease(t/.75);
  Color gold=Color.FromArgb(alpha,255,197,89),blue=Color.FromArgb(alpha,114,207,242),pink=Color.FromArgb(alpha,239,125,122),cream=Color.FromArgb(alpha,255,241,204);
  using(var line=new Pen(gold,1.35f))using(var wind=new Pen(blue,1.4f))
  using(var red=new Pen(pink,1.25f))using(var paper=new SolidBrush(cream))using(var amber=new SolidBrush(gold)){
   if(key=="lumeponto"){
    // A engrenagem de Lume impulsiona a hélice do foguete de Ponto.
    g.TranslateTransform(0,-30-lift*38);g.RotateTransform((float)t*540);
    for(int j=0;j<8;j++){g.FillRectangle(amber,-1.6f,-10,3.2f,4);g.RotateTransform(45);}
    g.DrawEllipse(line,-7,-7,14,14);g.FillEllipse(paper,-3,-3,6,6);
    if(t>.5){Star(g,13,4,4,gold);Star(g,-12,-6,3,cream);}return;
   }
   if(key=="gemilume"){
    g.TranslateTransform(-16+lift*30,-40-lift*45+wave*4);g.RotateTransform(-12+wave*10);
    g.FillPolygon(paper,new[]{new PointF(-13,-7),new PointF(14,0),new PointF(-10,7),new PointF(-6,0)});
    g.DrawLines(line,new[]{new PointF(-13,-7),new PointF(-6,0),new PointF(14,0),new PointF(-10,7)});
    for(int i=0;i<3;i++)Star(g,-18-i*8,2+i*4,3+i%2,gold);return;
   }
   if(key=="alisiolume"){
    for(int j=0;j<3;j++){
     float v=(float)((t*1.6+j/3.0)%1),y=-24-66*v,x=wave*5+v*12-6;
     var pen=j==1?wind:line;
     g.DrawBezier(pen,x-11,y+4,x+20,y,x-19,y-8,x+10,y-11);
     Star(g,x+10,y-11,2.6f,j==1?blue:gold);
    }return;
   }
   if(key=="alisioponto"){
    float x=wave*11,y=-38-lift*48;
    g.DrawBezier(red,-29,-18,-4,-7,x-7,y+33,x,y);
    g.TranslateTransform(x,y);g.RotateTransform(10+wave*14);
    var kite=new[]{new PointF(0,-11),new PointF(10,-3),new PointF(0,12),new PointF(-10,-3)};
    g.FillPolygon(paper,kite);g.DrawPolygon(red,kite);g.DrawLine(wind,0,-11,0,12);g.DrawLine(red,-10,-3,10,-3);
    g.DrawBezier(wind,0,12,0,18,12,14,9,24);return;
   }
   bool pebble=key=="alisiogemi";
   var nodes=new[]{new PointF(-27,-24),new PointF(-13,-43),new PointF(-19,-65),new PointF(1,-79),new PointF(14,-55),pebble?new PointF(bx,by-bd*.055f):new PointF(27,-29)};
   float progress=(float)Math.Min(5,t*6.7);
   for(int j=0;j<5&&j<progress;j++){
    var u=nodes[j];var v=nodes[j+1];float s=Math.Min(1,progress-j);
    float x=u.X+(v.X-u.X)*s,y=u.Y+(v.Y-u.Y)*s;
    if(!pebble)red.DashStyle=DashStyle.Dash;
    g.DrawLine(pebble?wind:red,u.X,u.Y,x,y);Star(g,u.X,u.Y,4,gold);
    Star(g,x,y,3,cream);
    if(pebble&&j==4&&s==1)g.DrawEllipse(wind,x-8,y-4,16,8);
   }
  }
 }
}

