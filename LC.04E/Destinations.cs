using System;
using System.Diagnostics;
using System.Windows.Forms;
partial class Studio {
 const string GeminiSite="https://gemini.google.com/";
 const string ChatSite="https://chatgpt.com/";
 static long nextGemini,nextLume;
 static void BindDestination(Pet p){
  if(p.id=="lume"||p.id=="ponto"||p.id=="gemi")p.DoubleRequested+=id=>RequestDestination(p);
 }
 static string Destination(Pet p,long now){
  if(p.drag||p.down||p.hidden||opening)return null;
  switch(p.id){
   case "lume":return now>=nextLume?ChatSite:null;
   case "ponto":return now>=waitUntil?"desktop":null;
   case "gemi":return now>=nextGemini?GeminiSite:null;
   default:return null;
  }
 }
 static void RequestDestination(Pet p){
  string target=Destination(p,Now);
  if(target==null)return;
#if TEST_ROUTES
  observed=target;requests++;
#else
  if(target=="desktop"){RequestChat(p);return;}
  bool lume=p.id=="lume";
  opening=true;
  try{
   var answer=MessageBox.Show("Abrir o site oficial do "+(lume?"ChatGPT":"Gemini")+" no navegador padrão?\n\n"+target,
    p.name+" · Little Companions",MessageBoxButtons.YesNo,MessageBoxIcon.Question,MessageBoxDefaultButton.Button2);
   if(answer!=DialogResult.Yes)return;
   using(var process=Process.Start(new ProcessStartInfo(target){UseShellExecute=true})){}
  }catch(Exception){
   MessageBox.Show("O Windows não conseguiu abrir o site. Confira o navegador padrão.",
    "Little Companions",MessageBoxButtons.OK,MessageBoxIcon.Warning);
  }finally{if(lume)nextLume=Now+1600;else nextGemini=Now+1600;opening=false;}
#endif
 }
}
