using System;
using System.Drawing;
using System.Windows.Forms;
using System.Runtime.InteropServices;
using System.Diagnostics;
class Probe:Form {
 [DllImport("user32.dll")] static extern IntPtr WindowFromPoint(Point p);
 [DllImport("user32.dll")] static extern bool SetProcessDPIAware();
 int frame, hits, gaps, ticks; bool moving=true; int[] clicks=new int[3];
 Timer timer=new Timer(); Form backdrop; bool test; static bool perf; Stopwatch watch=new Stopwatch(); TimeSpan cpu;
 Rectangle Body(int i){return new Rectangle(24+i*108+(int)(15*Math.Sin(frame*.08+i)),16,42,42);}
 void UpdateRegion(){
  using(var r=new Region()){
   r.MakeEmpty();for(int i=0;i<3;i++)r.Union(Body(i));
   var old=Region;Region=r.Clone();if(old!=null)old.Dispose();
  } Invalidate();
 }
 protected override void OnPaint(PaintEventArgs e){
  for(int i=0;i<3;i++)e.Graphics.FillRectangle(clicks[i]%2==1?Brushes.White:new Brush[]{Brushes.Orange,Brushes.Teal,Brushes.SlateBlue}[i],Body(i));
 }
 protected override void OnMouseDown(MouseEventArgs e){
  if(e.Button==MouseButtons.Right){Close();return;}
  for(int i=0;i<3;i++)if(Body(i).Contains(e.Location)){clicks[i]++;Invalidate();}
 }
 Probe(bool qa){
  test=qa; FormBorderStyle=FormBorderStyle.None;TopMost=true;StartPosition=FormStartPosition.Manual;DoubleBuffered=true;
  var w=Screen.PrimaryScreen.WorkingArea;Bounds=new Rectangle(w.Left+(w.Width-324)/2,w.Bottom-58,324,58);
  if(test && !perf){backdrop=new Form{FormBorderStyle=FormBorderStyle.None,TopMost=true,StartPosition=FormStartPosition.Manual,Bounds=Bounds,BackColor=Color.Gray};backdrop.Show();}
  KeyDown+=(s,e)=>{if(e.KeyCode==Keys.Escape)Close();if(e.KeyCode==Keys.Space)moving=!moving;};
  UpdateRegion();timer.Interval=33;timer.Tick+=(s,e)=>{
   ticks++;
   if(perf){if(ticks==1){moving=false;watch.Start();cpu=Process.GetCurrentProcess().TotalProcessorTime;} if(watch.Elapsed.TotalSeconds>=60){var p=Process.GetCurrentProcess();Console.WriteLine("moving={0} seconds={1:F2} cpu_seconds={2:F3} private_bytes={3} working_set={4}",moving,watch.Elapsed.TotalSeconds,(p.TotalProcessorTime-cpu).TotalSeconds,p.PrivateMemorySize64,p.WorkingSet64);if(moving){Close();return;}moving=true;watch.Restart();cpu=p.TotalProcessorTime;}}else if(test){
    int i=ticks%3;var b=Body(i);
    if(WindowFromPoint(PointToScreen(new Point(b.X+20,32)))==Handle)hits++;
    if(WindowFromPoint(PointToScreen(new Point(98+(ticks%2)*108,32)))==backdrop.Handle)gaps++;
    OnMouseDown(new MouseEventArgs(MouseButtons.Left,1,b.X+20,32,0));
    if(ticks==60){Console.WriteLine("WindowFromPoint bodies="+hits+"/60 gaps="+gaps+"/60 handler="+string.Join(",",clicks));Close();return;}
   }
   if(moving){frame++;UpdateRegion();}
  };timer.Start();
 }
 [STAThread] static void Main(string[] args){
  perf=args.Length>0 && args[0]=="perf";SetProcessDPIAware();using(var f=new Probe(args.Length>0)){Application.Run(f);f.timer.Dispose();if(f.backdrop!=null)f.backdrop.Dispose();Console.WriteLine("closed="+f.IsDisposed);}
 }
}


