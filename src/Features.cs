using System;
using System.Linq;
using System.IO;
using System.Drawing;
using System.Windows.Forms;
using System.Collections.Generic;
using Microsoft.Win32;

partial class PanelApp {
 const string prefs=@"Software\EMMA DiskHealth", run=@"Software\Microsoft\Windows\CurrentVersion\Run", title="EMMA DiskHealth";
 bool en,light;
 NotifyIcon tray=new NotifyIcon();
 ContextMenuStrip menu=new ContextMenuStrip();
 Dictionary<string,string> last=new Dictionary<string,string>();
 string L(string ro,string english){return en?english:ro;}
 string Translate(string s){
 if(!en)return s;
 string[] ro={"Ultima citire","Se citesc discurile","Administrator activ","Se citește","Actualizează","CAPACITATE FĂRĂ USB","OCUPAT PE VOLUME","LIBER PE VOLUME","TEMPERATURĂ MAXIMĂ","VOLUM","TIP","STARE","SĂNĂTATE","SPAȚIU LIBER","Ore de funcționare","Bună","Atenție","Critică","Necunoscut","Pornit","Citit","Scris","Erori media","Opriri nesigure","Uzură","Avertizare","Realocate","În așteptare","Nerecuperabile","Reporniri motor","Realocări","DISC ","discuri   •","Derulează pentru alte discuri","Selectează un disc pentru detalii","Actualizare la 2 min","Portocaliu sub 10% liber","date indisponibile","Niciun disc detectat","Citire eșuată. Încearcă modul admin.","Altele"};
 string[] eng={"Last scan","Reading drives","Administrator","Reading","Refresh","NON-USB CAPACITY","VOLUME USAGE","VOLUME FREE SPACE","PEAK TEMPERATURE","VOLUME","TYPE","STATUS","HEALTH","FREE SPACE","Power-on hours","Good","Warning","Critical","Unknown","Uptime","Read","Written","Media errors","Unsafe shutdowns","Wear","Warning","Reallocated","Pending","Uncorrectable","Spin retries","Reallocation events","DISK ","drives   •","Scroll for more drives","Select a drive for details","Refresh every 2 min","Orange below 10% free","unavailable","No drives detected","Read failed. Try admin mode.","Other"};
 if(s.StartsWith("Pentru ore"))return "For HDD hours and sector counts, click SMART HDD (admin) and approve the Windows prompt.";
 if(s.StartsWith("Driverul"))return "No additional SMART data available.";
 if(s.StartsWith("HDD ·"))return "HDD · SMART score based on IDs 5, 10, 196, 197, 198. No lifespan prediction.     NVMe · Estimated life based on reported wear.";
 for(int i=0;i<ro.Length;i++)s=s.Replace(ro[i],eng[i]);return s;
 }
 void Theme(){
 bg=C(light?0xf0f5fb:0x0b121e);card=C(light?0xffffff:0x141f30);white=C(light?0x13263e:0xf1f6ff);dim=C(light?0x45607b:0xa6b8d1);
 green=C(light?0x00775c:0x59e5bd);blue=C(light?0x125cab:0x7dbaff);amber=C(light?0xa44908:0xffbf70);track=C(light?0xcbd7e3:0x2b3a50);BackColor=bg;Invalidate();
 }
 void RestorePanel(){Show();WindowState=FormWindowState.Normal;Activate();}
 void Options(){
 using(var k=Registry.CurrentUser.CreateSubKey(prefs)){en="1"==""+k.GetValue("English");light="1"==""+k.GetValue("Light");}
 Theme();tray.Icon=Icon;tray.Text=title+" 1.2";tray.ContextMenuStrip=menu;tray.DoubleClick+=(s,e)=>RestorePanel();tray.Visible=true;
 Resize+=(s,e)=>{if(WindowState==FormWindowState.Minimized)Hide();};
 FormClosed+=(s,e)=>{tray.Visible=false;tray.Dispose();menu.Dispose();};
 menu.Opening+=(s,e)=>{
 menu.Items.Clear();
 menu.Items.Add(L("Deschide EMMA","Open EMMA"),null,(a,b)=>RestorePanel());
 menu.Items.Add(L("Istoric · 30 zile","History · 30 days"),null,(a,b)=>{RestorePanel();History();}).Enabled=disks.Count>0;
 menu.Items.Add(L("Exportă raport TXT","Export TXT report"),null,(a,b)=>{RestorePanel();Report();}).Enabled=disks.Count>0;
 menu.Items.Add(light?L("Temă întunecată","Dark theme"):L("Temă luminoasă","Light theme"),null,(a,b)=>{light=!light;Theme();SavePrefs();});
 menu.Items.Add(en?"Română":"English",null,(a,b)=>{en=!en;SavePrefs();Invalidate();});
 bool auto=Registry.GetValue(@"HKEY_CURRENT_USER\"+run,title,null)!=null;
 menu.Items.Add((auto?"✓ ":"")+L("Pornire cu Windows","Start with Windows"),null,(a,b)=>{
 using(var k=Registry.CurrentUser.CreateSubKey(run)){if(auto)k.DeleteValue(title,false);else k.SetValue(title,"\""+Application.ExecutablePath+"\" /tray");}});
 menu.Items.Add(L("Închide","Exit"),null,(a,b)=>Close());
 };
 }
 void SavePrefs(){using(var k=Registry.CurrentUser.CreateSubKey(prefs)){k.SetValue("English",en?1:0);k.SetValue("Light",light?1:0);}}
 void Report(){
 using(var dlg=new SaveFileDialog{Filter="Text|*.txt",FileName="EMMA-"+DateTime.Now.ToString("yyyyMMdd-HHmm")+".txt"}){
 if(dlg.ShowDialog(this)!=DialogResult.OK)return;
 try{File.WriteAllLines(dlg.FileName,new[]{title+" 1.2    "+stamp}.Concat(disks.Select(d=>Translate(String.Join("  |  ",d.vol,d.name,d.type,d.bus,Disk.TB(d.size),d.state,d.temp<0?"—":d.temp+" °C",d.life<0?"—":d.life+"%",d.hours,"Citit "+d.reads,"Scris "+d.writes,"SPAȚIU LIBER "+(d.free+d.used>0?Disk.TB(d.free):"—"),d.detail)))),System.Text.Encoding.UTF8);}
 catch(Exception ex){MessageBox.Show(ex.Message,title);}
 }}
 class Day {public int date,t=-1,h=-1;}
 int Today(int delta){return (int)(DateTime.Today.AddDays(delta)-new DateTime(2000,1,1)).TotalDays;}
 List<Day> LoadDays(Disk d){
 var days=new List<Day>();
 using(var k=Registry.CurrentUser.OpenSubKey(prefs)){
 if(k!=null)foreach(string row in (""+k.GetValue(d.key)).Split(';')){
 var v=row.Split(',');var p=new Day();
 if(v.Length==3&&int.TryParse(v[0],out p.date)&&int.TryParse(v[1],out p.t)&&int.TryParse(v[2],out p.h)&&p.date>=Today(-29)&&p.date<=Today(0))days.Add(p);
 }}
 return days;
 }
 void Record(){
 var alerts=new List<string>();
 foreach(var d in disks){
 var days=LoadDays(d);var prev=days.LastOrDefault(x=>x.h>=0);
 var today=days.LastOrDefault(x=>x.date==Today(0));
 if(today==null){today=new Day{date=Today(0)};days.Add(today);}
 bool drop=prev!=null&&d.life>=0&&d.life<prev.h;
 bool hot=d.temp>=(d.type=="HDD"?50:70);
 string flags=(hot?"T":"")+(d.warn?"S":"")+(d.life>=0&&d.life<=10?"L":"");
 string old;last.TryGetValue(d.key,out old);
 if(drop||(flags!=""&&flags!=old))alerts.Add(d.vol+d.name+"  "+(hot?d.temp+" °C  ":"")+(d.life>=0?d.life+"% ":"")+(d.warn?"SMART ":"")+(drop?L("scădere","decline"):""));
 last[d.key]=flags;
 if(today.t<d.temp||d.life>=0&&today.h!=d.life||days.Count==1&&today.t<0&&today.h<0){
 today.t=Math.Max(today.t,d.temp);if(d.life>=0)today.h=d.life;
 using(var k=Registry.CurrentUser.CreateSubKey(prefs))k.SetValue(d.key,String.Join(";",days.Select(p=>p.date+","+p.t+","+p.h)));
 }}
 if(alerts.Count>0)tray.ShowBalloonTip(8000,title,String.Join(Environment.NewLine,alerts),ToolTipIcon.Warning);
 }
 void History(){
 if(disks.Count==0)return;
 var d=disks[sel];var days=LoadDays(d);
 using(var f=new Form{Text=title+"   /   "+d.vol+d.name,ClientSize=new Size(740,380),StartPosition=FormStartPosition.CenterParent,BackColor=bg,Icon=Icon,FormBorderStyle=FormBorderStyle.FixedDialog,MaximizeBox=false}){
 f.Paint+=(s,e)=>{
 var a=e.Graphics;a.SmoothingMode=System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
 using(var font=new Font("Segoe UI",10))using(var ink=new SolidBrush(white))using(var axis=new Pen(track)){
 for(int j=0;j<2;j++){
 int y=18+j*165;
 using(var brush=new SolidBrush(j==0?blue:green)){
 a.DrawString(j==0?L("Temperatură maximă zilnică · °C","Daily maximum temperature · °C"):L("Sănătate · ultima valoare zilnică (%)","Health · last daily reading (%)"),font,ink,25,y);
 a.DrawLine(axis,30,y+134,710,y+134);
 foreach(var p in days){
 int v=j==0?p.t:p.h;if(v<0)continue;
 int x=34+(p.date-Today(-29))*23,h=Math.Min(100,v);
 a.FillRectangle(brush,x,y+134-h,15,Math.Max(1,h));
 if(p==days.Last()||p==days.First()&&days.Last().date-p.date>1)a.DrawString(v.ToString(),font,ink,x-6,y+113-h);
 }}}
 a.DrawString(DateTime.Today.AddDays(-29).ToString("dd MMM"),font,ink,25,344);
 a.DrawString(L("Zilele fără date rămân goale","Days without readings are blank"),font,ink,245,344);
 a.DrawString(DateTime.Today.ToString("dd MMM"),font,ink,660,344);
 }};
 f.ShowDialog(this);
 }}
}
