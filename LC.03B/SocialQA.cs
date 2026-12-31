using System;
using System.IO;
using System.Drawing;
using System.Windows.Forms;
partial class Studio {
 static int seen;
 static void SpatialTest(){
  string path=Path.Combine(root,"qa","social.txt");File.WriteAllText(path,"");
  Action<string> log=s=>File.AppendAllText(path,s+Environment.NewLine);
  fast=true;random=new Random(17);
  foreach(var p in pets)log(p.id+" d="+p.d+" radius="+p.radius+" above="+p.above+" below="+p.below);
  int overlaps=0,maxStep=0,visits=0;long ended=-100000,minWait=999999;
  for(int i=0;i<10000;i++){
   var before=pair;var points=pets.ConvertAll(p=>p.anchor);SpatialTick(30);
   if(before==null&&pair!=null){visits++;minWait=Math.Min(minWait,world-ended);log("visit "+world+" "+previous);}
   if(before!=null&&pair==null)ended=world;
   for(int j=0;j<4;j++){
    Pet p=pets[j];maxStep=Math.Max(maxStep,Math.Abs(points[j].X-p.anchor.X));
    for(int k=0;k<j;k++)if(Near(p,pets[k],p.anchor,0))overlaps++;
   }
  }
  log("300s overlaps="+overlaps+" stages="+seen+" visits="+visits+" minCooldownMs="+minWait+" maxStep="+maxStep);
  if(pair!=null)EndVisit();
  foreach(var p in pets)p.Start("idle");
  if(!BeginVisit())throw new Exception("sem dupla");
  var x=pair.l;var y=pair.r;
  var initial=x.anchor;x.Press(MouseButtons.Left,initial);
  x.MoveTo(y.anchor);x.Release(MouseButtons.Left,y.anchor);
  log("interrupt="+(pair==null)+" timer="+(nextVisit-world));
  for(int i=0;i<120;i++)SpatialTick(30);
  log("separated="+!pets.Exists(q=>Near(x,q,x.anchor,0)));
  var a=pets[0];var b=pets[1];var c=pets[2];var d=pets[3];
  a.paused=true;b.Start("sleep");c.hidden=true;d.Start("idle");
  log("excluded="+!BeginVisit());
  a.paused=false;c.hidden=false;
  foreach(var p in pets){p.Start("idle");p.anchor=new Point(area.Left+area.Width/2,area.Bottom-3);}
  a.ScaleTo(192);b.ScaleTo(80);
  for(int i=0;i<400;i++)SpatialTick(30);
  log("mixedSizesClear="+!pets.Exists(p=>pets.Exists(q=>Near(p,q,p.anchor,0))));
  for(int i=0;i<4;i++)for(int j=i+1;j<4;j++){
   if(pair!=null)EndVisit();detour=null;
   for(int k=0;k<4;k++){
    var p=pets[k];p.paused=k!=i&&k!=j;p.Start("idle");p.ScaleTo(112);
    p.anchor=new Point(area.Left+area.Width/2+(2*k-3)*Px(112),area.Bottom-3);
   }
   seen=0;int collisions=0,steps=0;
   if(!BeginVisit())throw new Exception("Rota "+i+j);
   bool air=pair.flyer!=null;
   while(pair!=null&&steps++<2000){
    SpatialTick(30);
    foreach(var p in pets)if(pets.Exists(q=>Near(p,q,p.anchor,0)))collisions++;
   }
   log("route "+i+j+" air="+air+" stages="+seen+" collisions="+collisions+" steps="+steps);
   if(collisions!=0||seen!=63||pair!=null)throw new Exception("rota incompleta");
  }
  foreach(var p in pets)p.paused=false;
  fast=false;
  if(pair!=null)EndVisit();
  detour=null;
  for(int i=0;i<4;i++){
   var p=pets[i];p.Start("idle");p.ScaleTo(112);p.anchor=new Point(area.Left+area.Width/2+(2*i-3)*Px(112),area.Bottom-3);
   if(i==0||i==3)p.ShowPet(false);
  }
  if(!BeginVisit())throw new Exception("dupla visual");
  using(var board=new Bitmap(4*b.d,6*b.d))using(var g=Graphics.FromImage(board)){
   g.Clear(Color.FromArgb(45,57,76));int rows=0;
   while(pair!=null){
    var phase=pair.stage;
    Social(pair.length/2);
    foreach(var p in new[]{b,c}){
     var pos=new Point(p.Origin.X-area.Left-area.Width/2+2*b.d,rows*b.d);
     var state=g.Save();
     g.TranslateTransform(pos.X+(p.flip?p.d:0),pos.Y);
     if(p.flip)g.ScaleTransform(-1,1);
     g.DrawImageUnscaled(p.shown.image,0,0);g.DrawImageUnscaled(p.shown.mask,0,0);g.Restore(state);
    }
    log(phase+" "+b.state+" "+c.state+" gap="+(c.anchor.X-b.anchor.X-b.radius-c.radius));
    rows++;Social(pair.length-pair.elapsed);
   }
   board.Save(Path.Combine(root,"qa","encontro.png"),System.Drawing.Imaging.ImageFormat.Png);
  }
 }
}


