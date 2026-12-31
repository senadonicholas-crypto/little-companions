using System;
using System.Drawing;
using System.Collections.Generic;
using System.IO;

partial class Pet {
 public int radius,above,below;
 public bool pendingInput{get{return pending!=0;}} public bool Fixed {get{return paused||down||menu||pending!=0||state=="sleep"||state=="click";}}
 public bool Available {get{return !hidden&&!Fixed;}}
 public static double Ease(double t){return .5-.5*Math.Cos(Math.PI*Math.Min(1,t));}
 public void Pose(string s,bool facingLeft){
  Start(s);flip=facingLeft;
 }
 public void PoseTime(long ms){age=ms;Render();}
}
partial class Studio {
 enum Stage { Approach,Hello,Share,Rest,Bye,Leave }
 class Meeting {
  public Pet l,r;public Stage stage;public long elapsed,length;
  public int lx,rx,goalL,goalR,ceiling;public Pet flyer;public Point home,landing;
  public bool Has(Pet p){return l==p||r==p;}
 }
 class Detour {public Pet pet;public Point from,target;public long elapsed,length;}
 static Meeting pair;
 static Detour detour;
 static long world,nextVisit=12000;
 static string previous="";
 static Random random=new Random();
 public static bool fast;
 static int Gap(bool social){return Px(social?4:16);}
 static bool Vertical(Pet a,Pet b,int y){
  return y+a.below+Px(5)>b.anchor.Y-b.above&&y-a.above<b.anchor.Y+b.below+Px(5);
 }
 static bool Near(Pet a,Pet b,Point at,int gap){
  return !b.hidden&&a!=b&&Vertical(a,b,at.Y)&&Math.Abs(at.X-b.anchor.X)<a.radius+b.radius+gap;
 }
 // Preserva a ordem horizontal. Um passo autônomo nunca atravessa outro corpo.
 public static int Limit(Pet p,int x,Pet except){
  int start=p.anchor.X;
  foreach(var q in pets){
   if(q==p||q.hidden||q==except||!Vertical(p,q,p.anchor.Y))continue;
   int stop=p.radius+q.radius+Gap(false);
   if(x>start&&q.anchor.X>=start)x=Math.Min(x,Math.Max(start,q.anchor.X-stop));
   if(x<start&&q.anchor.X<=start)x=Math.Max(x,Math.Min(start,q.anchor.X+stop));
  }
  return x;
 }
 public static void Interrupt(Pet p){
  if(detour!=null&&detour.pet==p)detour=null;
  if(pair!=null&&pair.Has(p))EndVisit();
 }
 static void EndVisit(){
  var m=pair;pair=null;ClearFX();
  foreach(var p in new[]{m.l,m.r})if(!p.hidden&&!p.down&&!p.paused)p.Start("idle");
  nextVisit=world+random.Next(30000,50001);
 }
 public static void Dropped(Pet p){
  detour=null;nextVisit=Math.Max(nextVisit,world+5500);
  Separate(p);
 }
 // Escolhe um único destino livre e mantém o plano até completar a curva.
 static bool Separate(Pet p){
  if(p.hidden||p.down||p.menu||p.pendingInput||pair!=null&&pair.Has(p))return false;
  var candidates=new List<Point>();
  foreach(var q in pets){
   if(q==p||q.hidden)continue;
   int space=p.radius+q.radius+Gap(false)+2;
   candidates.Add(new Point(q.anchor.X-space,p.anchor.Y));
   candidates.Add(new Point(q.anchor.X+space,p.anchor.Y));
   candidates.Add(new Point(p.anchor.X,q.anchor.Y-q.above-p.below-Px(9)));
   candidates.Add(new Point(p.anchor.X,q.anchor.Y+q.below+p.above+Px(9)));
  }
  if(!pets.Exists(q=>Near(p,q,p.anchor,Gap(false))))return false;
  Point target=p.anchor;double best=double.MaxValue;
  foreach(var c in candidates){
   if(c.X<area.Left+p.d/2||c.X>area.Right-(p.d-p.d/2)||c.Y<area.Top+p.Pivot||c.Y>area.Bottom-3)continue;
   if(pets.Exists(q=>Near(p,q,c,Gap(false))))continue;
   int dx=c.X-p.anchor.X,dy=c.Y-p.anchor.Y;
   double cost=dx*dx+dy*dy*2.6;
   // Não trocar de lado atravessando um vizinho que já estava livre.
   if(pets.Exists(q=>q!=p&&!q.hidden&&Vertical(p,q,p.anchor.Y)&&!Near(p,q,p.anchor,Gap(false))&&
     (q.anchor.X-p.anchor.X)*(q.anchor.X-c.X)<0))continue;
   if(cost<best){best=cost;target=c;}
  }
  if(target==p.anchor)return false;
  detour=new Detour{pet=p,from=p.anchor,target=target,length=350+(long)(Math.Sqrt(best)*6/dpi)};
  if(p.state=="move")p.Start("idle");
  return true;
 }
 static void Slide(long dt){
  var s=detour;s.elapsed+=dt;double f=Pet.Ease(s.elapsed/(double)s.length);
  s.pet.anchor=new Point(s.from.X+(int)Math.Round((s.target.X-s.from.X)*f),s.from.Y+(int)Math.Round((s.target.Y-s.from.Y)*f));
  s.pet.Render();if(s.elapsed>=s.length)detour=null;
 }
 static bool BeginVisit(){
  var options=new List<Meeting>();
  foreach(var a in pets)foreach(var b in pets){
   if(!a.Available||!b.Available||a.anchor.X>=b.anchor.X||Math.Abs(a.anchor.Y-b.anchor.Y)>Px(26))continue;
   int travel=b.anchor.X-a.anchor.X-a.radius-b.radius-Gap(true);
   if(travel<0)continue;
   int l=a.anchor.X+travel/2,r=b.anchor.X-(travel-travel/2);
   if(Limit(a,l,b)!=l||Limit(b,r,a)!=r||travel>Px(325)){
    Meeting flight=PlanFlight(a,b);
    if(flight!=null)options.Add(flight);
    continue;
   }
   options.Add(new Meeting{l=a,r=b,goalL=l,goalR=r});
  }
  if(options.Count==0)return false;
  if(options.Count>1)options.RemoveAll(m=>Key(m)==previous);
  int low=int.MaxValue;
  foreach(var o in options)low=Math.Min(low,Frequency(o));
  options.RemoveAll(o=>Frequency(o)>low);
  pair=options[random.Next(options.Count)];previous=Key(pair);frequency[previous]=low+1;
  if(pair.flyer!=null)foreach(var p in pets)if(!pair.Has(p)&&p.Available&&p.state=="move")p.Start("idle");
  Phase(Stage.Approach);return true;
 }
 static string Key(Meeting m){return String.CompareOrdinal(m.l.id,m.r.id)<0?m.l.id+m.r.id:m.r.id+m.l.id;}
 static void Phase(Stage stage){
  var m=pair;m.stage=stage;m.elapsed=0;m.lx=m.l.anchor.X;m.rx=m.r.anchor.X;
  bool leave=stage==Stage.Leave;
  if(leave){
   m.goalL=Math.Max(area.Left+m.l.d/2,Limit(m.l,m.lx-Px(36),m.r));
   m.goalR=Math.Min(area.Right-(m.r.d-m.r.d/2),Limit(m.r,m.rx+Px(36),m.l));
  }
  string pose=stage==Stage.Approach||leave?"move":stage==Stage.Rest?"idle":stage==Stage.Share?"work":"click";
  m.l.Pose(pose,leave);m.r.Pose(pose,!leave);
  m.length=Math.Max(m.l.data.animations[pose].Length,m.r.data.animations[pose].Length);
  if(pose=="move")m.length=700+(long)(Math.Max(Math.Abs(m.goalL-m.lx),Math.Abs(m.goalR-m.rx))*20/dpi);
  if(stage==Stage.Rest)m.length=random.Next(2300,3801);
  if(stage==Stage.Share){
   m.length=random.Next(3700,5001);
   foreach(var p in new[]{m.l,m.r})p.Pose(Activity(p,Key(m)),p==m.r);
  }
  if(m.flyer!=null&&pose=="move"){
   m.length=2300+(int)(Math.Abs(m.home.X-m.landing.X)*6/dpi);
   (m.flyer==m.l?m.r:m.l).Pose("idle",m.flyer==m.l);
  }
  if(fast)seen|=1<<(int)stage;
 }
 static void Social(long dt){
  var m=pair;m.elapsed=Math.Min(m.length,m.elapsed+dt);
  if(m.flyer!=null&&(m.stage==Stage.Approach||m.stage==Stage.Leave)){if(!Fly(m)){EndVisit();return;}}
  else if(m.stage==Stage.Approach||m.stage==Stage.Leave){
   double f=Pet.Ease(m.elapsed/(double)m.length);
   int l=m.lx+(int)Math.Round((m.goalL-m.lx)*f),r=m.rx+(int)Math.Round((m.goalR-m.rx)*f);
   if(Limit(m.l,l,m.r)!=l||Limit(m.r,r,m.l)!=r){EndVisit();return;}
   m.l.anchor.X=l;m.r.anchor.X=r;
  }
  if(m.stage==Stage.Share){
   foreach(var p in new[]{m.l,m.r}){
    long duration=p.data.animations[p.state].Length;
    long at=(long)(m.elapsed*(duration-1)/(double)m.length);
    p.PoseTime(at);
   }
   if(!fast)PaintFX(m);
  }else{m.l.PoseTime(m.elapsed);m.r.PoseTime(m.elapsed);}
  if(m.stage==Stage.Share&&m.elapsed>=m.length)ClearFX();
  if(m.elapsed>=m.length){if(m.stage==Stage.Leave)EndVisit();else Phase(m.stage+1);}
 }
 static void SpatialTick(long dt){
  world+=dt;
  if(detour==null){
   foreach(var p in pets){
    if(!p.Available||pair!=null&&pair.Has(p))continue;
    if(pets.Exists(q=>!q.drag&&Near(p,q,p.anchor,Gap(false)))&&Separate(p))break;
   }
  }
  if(detour!=null)Slide(dt);
  if(pair==null&&detour==null&&world>=nextVisit&&!pets.Exists(p=>p.down)){
   if(!BeginVisit())nextVisit=world+2000;
  }
  if(pair!=null)Social(dt);
  foreach(var p in pets)if((pair==null||!pair.Has(p))&&(detour==null||detour.pet!=p)){p.Advance(dt);if(pair!=null&&pair.flyer!=null&&p.state=="move")p.Start("idle");}
 }
}




