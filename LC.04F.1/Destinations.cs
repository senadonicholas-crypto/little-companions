using System;
using System.Diagnostics;
using System.IO;
using System.Security.Cryptography;
using System.Windows.Forms;
partial class Studio {
 const string GeminiSite="https://gemini.google.com/";
 const string ChatSite="https://chatgpt.com/";
 static long nextGemini,nextLume,nextAlisio;
 static readonly string AntPath=Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.UserProfile),
  @"AppData\Local\Programs\antigravity\Antigravity.exe");
 static bool MatchesAnt(Stream file){
  using(var sha=SHA256.Create())
   return BitConverter.ToString(sha.ComputeHash(file)).Replace("-","")=="BAA56CFEB0F0934782B60FBA2733313822CFF5F48606D47C5A463A276F2ED138";
 }
#if !TEST_ROUTES
 static void RequestAnt(){
  opening=true;
  try{
   if(MessageBox.Show("Abrir o Antigravity Desktop?\n\n"+AntPath+
    "\n\nO arquivo não tem assinatura digital. A origem não foi confirmada. Só continue se confiar nesta instalação.",
    "Alísio · Little Companions",MessageBoxButtons.YesNo,MessageBoxIcon.Warning,MessageBoxDefaultButton.Button2)!=DialogResult.Yes)return;
   using(var file=File.Open(AntPath,FileMode.Open,FileAccess.Read,FileShare.Read)){
    if(!MatchesAnt(file)){
     MessageBox.Show("O Antigravity mudou desde a verificação. Revise a nova versão antes de abrir pelo Alísio.","Abertura bloqueada");
     return;
    }
    using(var app=Process.Start(new ProcessStartInfo(AntPath){UseShellExecute=false,WorkingDirectory=Path.GetDirectoryName(AntPath)})){}
   }
  }catch(Exception){
   MessageBox.Show("Não foi possível verificar ou iniciar o Antigravity Desktop. Confira a instalação.","Alísio");
  }finally{nextAlisio=Now+1600;opening=false;}
 }
#endif
 static void BindDestination(Pet p){
  p.DoubleRequested+=id=>RequestDestination(p);
 }
 static string Destination(Pet p,long now){
  if(p.drag||p.down||p.hidden||opening)return null;
  switch(p.id){
   case "lume":return now>=nextLume?ChatSite:null;
   case "ponto":return now>=waitUntil?"desktop":null;
   case "gemi":return now>=nextGemini?GeminiSite:null;
   case "alisio":return now>=nextAlisio?"antigravity":null;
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
  if(target=="antigravity"){RequestAnt();return;}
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
