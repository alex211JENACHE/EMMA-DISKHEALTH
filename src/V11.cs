using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Security.Principal;
using System.Diagnostics;
partial class PanelApp:Form{
 [System.Runtime.InteropServices.DllImport("user32.dll")]static extern bool SetProcessDPIAware();
 bool admin=new WindowsPrincipal(WindowsIdentity.GetCurrent()).IsInRole(WindowsBuiltInRole.Administrator);
 List<Disk> disks=new List<Disk>();int sel=0,start=0;bool busy;string stamp="Se citesc discurile…";
 Timer timer=new Timer();float sx,sy;
 Color bg=C(0x0b121e),card=C(0x141f30),white=C(0xf1f6ff),dim=C(0xa6b8d1),green=C(0x59e5bd),blue=C(0x7dbaff),amber=C(0xffbf70),track=C(0x2b3a50);
 static Color C(int x){return Color.FromArgb(x>>16,x>>8&255,x&255);}
 Graphics g;
 void Box(float x,float y,float w,float h,Color c,float r=10){
 if(w<1)return;float d=Math.Min(Math.Min(w,h),2*r);
 using(var p=new GraphicsPath())using(var b=new SolidBrush(c)){
 p.AddArc(x,y,d,d,180,90);p.AddArc(x+w-d,y,d,d,270,90);p.AddArc(x+w-d,y+h-d,d,d,0,90);p.AddArc(x,y+h-d,d,d,90,90);p.CloseFigure();g.FillPath(b,p);}
 }
 void T(string s,int x,int y,int size,Color c,bool bold=false,int width=1050){
 using(var f=new Font("Segoe UI",size,bold?FontStyle.Bold:FontStyle.Regular,GraphicsUnit.Pixel))
 using(var b=new SolidBrush(c))using(var fmt=new StringFormat{Trimming=StringTrimming.EllipsisCharacter,FormatFlags=StringFormatFlags.NoWrap})
 g.DrawString(Translate(s),f,b,new RectangleF(x,y,width,2*size),fmt);
 }
 void Stat(int x,string label,string value,Color color){Box(x,80,242,80,card);T(label,x+16,91,12,dim,true);T(value,x+14,110,27,color,true);}
 void Draw(Graphics canvas){
 g=canvas;g.Clear(bg);sx=ClientSize.Width/1060f;sy=ClientSize.Height/730f;g.ScaleTransform(sx,sy);g.SmoothingMode=SmoothingMode.AntiAlias;g.TextRenderingHint=System.Drawing.Text.TextRenderingHint.AntiAliasGridFit;
 g.DrawImage(logo,18,11,45,45);
 T("EMMA DiskHealth",65,19,23,white,true);T(stamp,286,28,13,dim,false,213);Box(507,19,157,38,card);T(L("Meniu  •  Istoric","Menu  •  History"),523,28,14,blue,true);
 Box(676,19,195,38,card);T(admin?"Administrator activ":"SMART HDD (admin)",694,28,14,blue,true);
 Box(883,19,153,38,green);T(busy?"Se citește…":"Actualizează",905,27,15,bg,true);
 var local=disks.Where(d=>d.bus!="USB").ToList();
 Stat(24,"CAPACITATE FĂRĂ USB",Disk.TB(local.Sum(d=>d.size)),white);
 Stat(280,"OCUPAT PE VOLUME",Disk.TB(local.Sum(d=>d.used)),blue);
 Stat(536,"LIBER PE VOLUME",Disk.TB(local.Sum(d=>d.free)),green);
 Stat(792,"TEMPERATURĂ MAXIMĂ",disks.Any(d=>d.temp>=0)?disks.Max(d=>d.temp)+" °C":"—",white);
 int[] xx={32,111,354,465,565,675,780,888};
 string[] heads={"VOLUM","MODEL","TIP","TOTAL","STARE","TEMP.","SĂNĂTATE","SPAȚIU LIBER"};
 for(int i=0;i<8;i++)T(heads[i],xx[i],180,12,dim,true);
 for(int i=start;i<Math.Min(start+8,disks.Count);i++){
 var d=disks[i];int y=206+(i-start)*44;
 Box(24,y,1012,41,i==sel?C(light?0xcde6fd:0x203955):i%2==0?card:C(light?0xe8f0f8:0x101b2b),7);
 if(i==sel)Box(24,y+6,4,29,green);
 T(d.vol==""?"#"+d.id:d.vol,32,y+10,15,blue,true,76);T(d.name,111,y+1,14,white,true,239);T("Ore de funcționare   "+d.hours,111,y+21,12,dim,false,239);
 T(d.type+" "+d.bus,354,y+11,13,dim,false,110);T(Disk.TB(d.size),465,y+11,14,white);
 T(d.state,565,y+11,14,d.warn?amber:d.state=="Bună"?green:dim,true,108);
 T(d.temp<0?"—":d.temp+" °C",675,y+11,14,d.temp>=(d.type=="HDD"?50:70)?amber:white,true);
 T(d.life<0?"—":d.life+"%",780,y+11,14,d.life<0?dim:d.warn||d.life<=10?amber:green,true);
 if(d.used+d.free>0){float f=(float)(d.free/(d.used+d.free));Color c=f<.1?amber:blue;
 T(Disk.TB(d.free)+" · "+(f*100).ToString("0.#")+"%",888,y+3,13,c,true,146);Box(890,y+27,129,4,track);Box(890,y+27,129*f,4,c);}
 else T("—",888,y+10,14,dim);
 }
 if(disks.Count>0){
 var a=disks[sel];Box(24,571,1012,117,card);
 T("DISC "+a.id+"    /    "+a.name,40,582,16,white,true,475);
 T("Pornit  "+a.hours,518,583,14,dim);T("Citit  "+a.reads,687,583,14,dim);T("Scris  "+a.writes,857,583,14,dim);
 T(a.detail!=""?a.detail:a.type=="HDD"&&!admin?"Pentru ore și sectoare HDD, apasă SMART HDD (admin) și confirmă solicitarea Windows.":"Driverul nu a furnizat detalii SMART suplimentare.",40,616,15,a.warn?amber:blue,false,975);
 T("HDD · Scor SMART pentru ID 5, 10, 196, 197, 198. Nu prezice durata rămasă.     SSD NVMe · Viață estimată din uzura raportată.",40,651,14,dim);
 }
 T(disks.Count+" discuri   •   "+(disks.Count>8?"Derulează pentru alte discuri":"Selectează un disc pentru detalii")+"   •   Actualizare la 2 min",24,699,13,dim);
 T("Portocaliu sub 10% liber     /     —  date indisponibile",700,699,13,dim);
 }
 protected override void OnPaint(PaintEventArgs e){Draw(e.Graphics);}
 async void RefreshData(){
 if(busy)return;busy=true;Invalidate();
 try{int id=disks.Count>0?disks[sel].id:-1;disks=await Task.Run(()=>Disk.Scan());try{Record();}catch(Exception err){Debug.WriteLine(err);}if(Environment.GetCommandLineArgs().Contains("/inspect"))Text="EMMA DiskHealth "+(admin?"Admin ":"Standard ")+String.Join(" | ",disks.Where(d=>d.type=="HDD").Select(d=>d.vol+(d.life<0?"—":d.life+"%")+" "+d.hours+" "+d.detail)); sel=Math.Max(0,disks.FindIndex(x=>x.id==id));start=Math.Min(start,Math.Max(0,disks.Count-8));stamp=disks.Count==0?"Niciun disc detectat":"Ultima citire   "+DateTime.Now.ToString("HH:mm:ss");}
 catch{disks.Clear();start=sel=0;stamp="Citire eșuată. Încearcă modul admin.";}
 busy=false;Invalidate();
 }
 Bitmap logo=new Bitmap(typeof(PanelApp).Assembly.GetManifestResourceStream("icon.png")); PanelApp(){ Icon=Icon.ExtractAssociatedIcon(Application.ExecutablePath);
 Text="EMMA DiskHealth 1.2";Options();BackColor=bg;DoubleBuffered=true;ResizeRedraw=true;StartPosition=FormStartPosition.CenterScreen;
 var a=Screen.PrimaryScreen.WorkingArea;float scale=Math.Min(1.25f,Math.Min((a.Width-40)/1060f,(a.Height-60)/730f));
 ClientSize=new Size((int)(1060*scale),(int)(730*scale));MinimumSize=new Size(Math.Min(910,Width),Math.Min(620,Height));
 Shown+=(s,e)=>{if(Environment.GetCommandLineArgs().Contains("/tray"))WindowState=FormWindowState.Minimized;RefreshData();timer.Interval=120000;timer.Tick+=(u,v)=>RefreshData();timer.Start();};
 MouseWheel+=(s,e)=>{start=Math.Max(0,Math.Min(disks.Count-8,start-Math.Sign(e.Delta)));Invalidate();};
 MouseClick+=(s,e)=>{
 int x=(int)(e.X/sx),y=(int)(e.Y/sy);
 if(x>=507&&x<=664&&y>=19&&y<=57)menu.Show(this,e.Location);if(y>=206&&y<558&&start+(y-206)/44<disks.Count){sel=start+(y-206)/44;Invalidate();}
 if(y>=19&&y<=57&&x>=883)RefreshData();
 if(y>=19&&y<=57&&x>=676&&x<=871&&!admin)try{if(Process.Start(new ProcessStartInfo(Application.ExecutablePath){Verb="runas",UseShellExecute=true})!=null)Close();}catch(System.ComponentModel.Win32Exception){}
 };
 }
 [STAThread]static void Main(string[] args){
 SetProcessDPIAware();System.Threading.Thread.CurrentThread.CurrentCulture=new System.Globalization.CultureInfo("ro-RO");Application.EnableVisualStyles();
 var f=new PanelApp();if(args.Contains("/test")){try{f.disks.Add(new Disk{key="Test",name="Demo",type="HDD",temp=33,life=98});f.ClientSize=new Size(1060,730);foreach(bool english in new[]{true,false}){f.en=english;f.light=english;f.Theme();using(var bmp=new Bitmap(1060,730))using(var gr=Graphics.FromImage(bmp))f.Draw(gr);}f.menu.Show(f,10,10);f.menu.Close();if(f.menu.Items.Count!=7)Environment.ExitCode=2;}catch{Environment.ExitCode=1;}finally{f.tray.Dispose();f.Dispose();}return;}
#if PREVIEW
 f.disks=Disk.Scan();f.stamp="Ultima citire   "+DateTime.Now.ToString("HH:mm:ss");f.ClientSize=new Size(1060,730);
 using(var bmp=new Bitmap(1060,730))using(var gr=Graphics.FromImage(bmp)){f.Draw(gr);bmp.Save("work\\preview.png");}
#else
 Application.Run(f);
#endif
 }
}



