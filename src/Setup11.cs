using System;
using System.IO;
using System.Diagnostics;
using System.Reflection;
using System.Windows.Forms;
using Microsoft.Win32;
class Setup{
 const string title="EMMA DiskHealth", key=@"Software\Microsoft\Windows\CurrentVersion\Uninstall\EmmaDiskHealth";
 static string dir=Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),"Programs",title);
 static string app=Path.Combine(dir,"EMMA DiskHealth.exe");
 static void Extract(string dest){
 using(var r=Assembly.GetExecutingAssembly().GetManifestResourceStream("Emma.exe"))
 using(var f=File.Create(dest))r.CopyTo(f);
 }
 static void Links(bool remove){
 foreach(var folder in new[]{Environment.SpecialFolder.DesktopDirectory,Environment.SpecialFolder.Programs}){
 string path=Path.Combine(Environment.GetFolderPath(folder),title+".lnk");
 if(remove){File.Delete(path);continue;}
 dynamic shell=Activator.CreateInstance(Type.GetTypeFromProgID("WScript.Shell"));
 dynamic link=shell.CreateShortcut(path);link.TargetPath=app;link.WorkingDirectory=dir;link.Save();
 }}
 [STAThread]static void Main(string[] args){
 Application.EnableVisualStyles();
 try{
 if(args.Length==1&&args[0]=="/verify"){string tmp=Path.GetTempFileName();try{Extract(tmp);AssemblyName.GetAssemblyName(tmp);}finally{File.Delete(tmp);}return;}
 if(args.Length==1&&args[0]=="/remove"){
 if(MessageBox.Show("Dezinstalezi "+title+" și elimini scurtăturile?",title,MessageBoxButtons.YesNo)!=DialogResult.Yes)return;
 File.Delete(app);Links(true);using(var run=Registry.CurrentUser.OpenSubKey(@"Software\Microsoft\Windows\CurrentVersion\Run",true)){if(run!=null)run.DeleteValue(title,false);}Registry.CurrentUser.DeleteSubKeyTree(key,false);
 MessageBox.Show("Aplicația a fost eliminată. Poți șterge și copia installerului din "+dir,title);return;}
 bool update=args.Length==1&&args[0]=="/update";if(!update&&MessageBox.Show("Instalezi EMMA DiskHealth pentru contul tău?\n\n"+dir+"\n\nSe vor crea scurtături pe desktop și în Start. Închide versiunea EMMA anterioară înainte de actualizare.",title+"  •  Instalare",MessageBoxButtons.YesNo,MessageBoxIcon.Information)!=DialogResult.Yes)return;
 Directory.CreateDirectory(dir);Extract(app);
 string setup=Path.Combine(dir,"Setup.exe");if(!String.Equals(Application.ExecutablePath,setup,StringComparison.OrdinalIgnoreCase))File.Copy(Application.ExecutablePath,setup,true);
 using(var k=Registry.CurrentUser.CreateSubKey(key)){
 k.SetValue("DisplayName",title);k.SetValue("DisplayVersion","1.2.1");k.SetValue("DisplayIcon",app);k.SetValue("UninstallString","\""+setup+"\" /remove");}
 Links(false);if(update)return;
 if(MessageBox.Show("Instalare finalizată. Deschizi aplicația în modul administrator pentru citirea SMART a HDD-urilor?\n\nAlege Nu pentru pornire normală.",title,MessageBoxButtons.YesNo)==DialogResult.Yes){
 try{Process.Start(new ProcessStartInfo(app){UseShellExecute=true,Verb="runas"});return;}catch(System.ComponentModel.Win32Exception){}
 }
 Process.Start(app);
 }catch(Exception e){if(args.Length>0){Environment.ExitCode=1;return;}MessageBox.Show(e.Message,title,MessageBoxButtons.OK,MessageBoxIcon.Error);}
 }}



