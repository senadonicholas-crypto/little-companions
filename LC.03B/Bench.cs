using System;
using System.IO;
using System.Drawing;
using System.Diagnostics;
using System.Windows.Forms;
partial class Studio {
 static void Bench(){
  var output=Path.Combine(root,"qa",Path.GetFileNameWithoutExtension(Application.ExecutablePath)+"-bench.txt");
  File.WriteAllText(output,"");var proc=Process.GetCurrentProcess();
  Action<string> log=s=>File.AppendAllText(output,s+Environment.NewLine);
  random=new Random(17);
  foreach(var p in pets)p.ShowPet(false);
  // Mesma carga de desenho nas duas versões, sem sondar cliques durante a medição.
  for(int round=0;round<3;round++){
   var startCpu=proc.TotalProcessorTime;var wall=Stopwatch.StartNew();
   for(int i=0;i<4;i++)for(int j=i+1;j<4;j++){
    var a=pets[i];var b=pets[j];int mid=area.Left+area.Width/2;
    a.anchor=new Point(mid-a.radius-Px(2),area.Bottom-4);b.anchor=new Point(mid+b.radius+Px(2),area.Bottom-4);
    a.ShowPet(true);b.ShowPet(true);pair=new Meeting{l=a,r=b};Phase(Stage.Share);
    for(int k=0;k<150;k++){if(pair==null){pair=new Meeting{l=a,r=b};Phase(Stage.Share);}Social(30);}
    if(pair!=null)EndVisit();a.ShowPet(false);b.ShowPet(false);
   }
   proc.Refresh();log("900 ticks CPUms="+(proc.TotalProcessorTime-startCpu).TotalMilliseconds+" wallMs="+wall.ElapsedMilliseconds+" private="+proc.PrivateMemorySize64);
  }
  random=new Random(17);
  using(var backTest=new Form{FormBorderStyle=FormBorderStyle.None,StartPosition=FormStartPosition.Manual,TopMost=true,Bounds=new Rectangle(area.Left,area.Bottom-Px(200),area.Width,Px(200))})
  using(var sheet=new Bitmap(840,3*220))using(var g=Graphics.FromImage(sheet)){
   backTest.Show();int idx=0;g.Clear(Color.FromArgb(43,54,71));
   for(int i=0;i<4;i++)for(int j=i+1;j<4;j++){
    Pet a=pets[i],b=pets[j];int mid=area.Left+area.Width/2;
    a.anchor=new Point(mid-a.radius-Px(2),area.Bottom-4);b.anchor=new Point(mid+b.radius+Px(2),area.Bottom-4);
    a.ShowPet(true);b.ShowPet(true);
    pair=new Meeting{l=a,r=b};Phase(Stage.Share);
    var m=pair;long length=m.length;
    var start=proc.TotalProcessorTime;var clock=Stopwatch.StartNew();
    int hits=0,free=0,visible=0,pass=0;bool saved=false;
    for(int frame=0;frame<150;frame++){
     if(pair==null){pair=new Meeting{l=a,r=b};Phase(Stage.Share);}
     Social(30);
     if(pair==null)continue;
#if STORIES
     if(!saved&&m.elapsed>=length*.79){
      saved=true;int dx=(idx%2)*420+210-mid,dy=(idx/2)*220+195-a.anchor.Y;
      foreach(var p in new[]{a,b}){
       var state=g.Save();g.TranslateTransform(dx+p.Origin.X+(p.flip?p.d:0),dy+p.Origin.Y);
       if(p.flip)g.ScaleTransform(-1,1);
       g.DrawImageUnscaled(p.shown.image,0,0);g.DrawImageUnscaled(p.shown.mask,0,0);g.Restore(state);
      }
      g.SetClip(new Rectangle(idx%2*420,idx/2*220,420,220));g.DrawImageUnscaled(canvas,dx+origin.X,dy+origin.Y);g.ResetClip();
      for(int y=0;y<canvas.Height;y+=2)for(int x=0;x<canvas.Width;x+=2){
       if(canvas.GetPixel(x,y).A<100)continue;
       var point=new Point(x+origin.X,y+origin.Y);var h=Layer.WindowFromPoint(point);
       visible++;if(h!=overlay.Handle)pass++;if(h==backTest.Handle)free++;if(h==a.hit.Handle||h==b.hit.Handle)hits++;
      }
     }
#endif
    }
    proc.Refresh();log(a.id+"+"+b.id+" share="+length+"ms CPUms="+(proc.TotalProcessorTime-start).TotalMilliseconds+" wall="+clock.ElapsedMilliseconds+" private="+proc.PrivateMemorySize64+" pass="+pass+"/"+visible+" background="+free+" body="+hits);
    if(pair!=null)EndVisit();a.ShowPet(false);b.ShowPet(false);idx++;
   }
#if STORIES
   sheet.Save(Path.Combine(root,"qa","duplas.png"),System.Drawing.Imaging.ImageFormat.Png);
#endif
  }
 }
}


