using System;
using System.Diagnostics;
using System.Windows.Forms;
partial class Studio {
 const string GeminiSite="https://gemini.google.com/";
 static long nextGemini;
 static bool CanAskGemini(Pet pet,long now){
  return pet.id=="gemi"&&!pet.down&&!pet.drag&&!pet.hidden&&!opening&&now>=nextGemini;
 }
 static void RequestGemini(Pet pet){
  if(!CanAskGemini(pet,Now))return;
  opening=true;
  try{
   var answer=MessageBox.Show("Abrir o site oficial do Gemini no navegador padrão?\n\n"+GeminiSite,
    "Gemi · Little Companions",MessageBoxButtons.YesNo,MessageBoxIcon.Question,MessageBoxDefaultButton.Button2);
   if(answer!=DialogResult.Yes)return;
   using(var process=Process.Start(new ProcessStartInfo(GeminiSite){UseShellExecute=true})){}
  }catch(Exception){
   MessageBox.Show("O Windows não conseguiu abrir o site do Gemini. Confira o navegador padrão.",
    "Little Companions",MessageBoxButtons.OK,MessageBoxIcon.Warning);
  }finally{nextGemini=Now+1600;opening=false;}
 }
}
