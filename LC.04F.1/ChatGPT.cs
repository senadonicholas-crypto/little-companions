using System;
using System.IO;
using System.Security.Cryptography;
using System.Runtime.InteropServices;
using System.Windows.Forms;

// Identidade e SHA-256 conferidos localmente em 31/12/2026.
internal static class ChatGPT {
 const string AppId="OpenAI.Codex_2p2nqsd0c76g0!App";
 const string Package="OpenAI.Codex_26.1218.14179.0_x64__2p2nqsd0c76g0";
 const string Digest="9429026A913953932E3446741FBA7FF0EA4337C401EDA795699EF2996E349474";
 [ComImport, Guid("2e941141-7f97-4756-ba1d-9decde894a3d"), InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
 interface IApplicationActivationManager {
  [PreserveSig] int ActivateApplication([MarshalAs(UnmanagedType.LPWStr)] string id,
   [MarshalAs(UnmanagedType.LPWStr)] string arguments,uint options,out uint pid);
 }
 internal static bool Verified(){
  string path=Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ProgramFiles),"WindowsApps",Package);
  dynamic shell=Activator.CreateInstance(Type.GetTypeFromProgID("Shell.Application"));
  dynamic item=shell.NameSpace("shell:AppsFolder").ParseName(AppId);
  if(item==null||item.Path!=AppId||item.Name!="ChatGPT"||
     !String.Equals((string)item.ExtendedProperty("System.AppUserModel.PackageInstallPath"),path,StringComparison.OrdinalIgnoreCase))return false;
  using(var input=File.OpenRead(Path.Combine(path,"app","ChatGPT.exe")))
  using(var sha=SHA256.Create())
   return BitConverter.ToString(sha.ComputeHash(input)).Replace("-","")==Digest;
 }
 internal static uint OpenVerified(){
  if(!Verified())throw new InvalidOperationException("A instalação do ChatGPT mudou ou não pôde ser confirmada. A abertura foi bloqueada.");
  var manager=(IApplicationActivationManager)Activator.CreateInstance(Type.GetTypeFromCLSID(new Guid("45BA127D-10A8-46EA-8AB7-56EA9078943C")));
  try{
   uint pid;int hr=manager.ActivateApplication(AppId,null,0,out pid);
   Marshal.ThrowExceptionForHR(hr);
   if(pid==0)throw new InvalidOperationException("O Windows não confirmou a abertura.");
   return pid;
  }finally{Marshal.ReleaseComObject(manager);}
 }
}
partial class Studio {
 static bool authorized,opening;
 static long waitUntil;
 static void RequestChat(Pet pet){
  if(pet.id!="ponto"||pet.hidden||pet.down||pet.drag||opening||Now<waitUntil)return;
  opening=true;
  try{
   if(!authorized){
    if(MessageBox.Show("Permitir que Ponto abra o ChatGPT Desktop durante esta sessão?\n\nSe necessário, selecione Codex no menu do aplicativo.","Little Companions",MessageBoxButtons.YesNo,MessageBoxIcon.Question,MessageBoxDefaultButton.Button2)!=DialogResult.Yes)return;
   }
   ChatGPT.OpenVerified();authorized=true;
  }catch(Exception){
   authorized=false;
   MessageBox.Show("Não foi possível confirmar a instalação ou abrir o ChatGPT. Verifique se o aplicativo foi atualizado. Nenhum destino alternativo será usado.","Little Companions",MessageBoxButtons.OK,MessageBoxIcon.Warning);
  }finally{waitUntil=Now+1600;opening=false;}
 }
}

