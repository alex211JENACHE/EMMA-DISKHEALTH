using System;
using System.IO;
using System.Management;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Microsoft.Win32.SafeHandles;
class Disk {
 public int id,temp=-1,life=-1; public double size,used,free; public string key,name,type,bus,vol="",state="Necunoscut",detail="",hours="—",writes="—",reads="—"; public bool warn;
 [DllImport("kernel32.dll",CharSet=CharSet.Unicode)] static extern SafeFileHandle CreateFile(string path,uint access,int share,IntPtr security,int mode,int flags,IntPtr template);
 [DllImport("kernel32.dll")] static extern bool DeviceIoControl(SafeFileHandle h,uint code,byte[] input,int n,[Out] byte[] output,int len,out int count,IntPtr ov);
 static void Put(byte[] b,int i,int v){BitConverter.GetBytes(v).CopyTo(b,i);}
 public void Smart(){
 bool nv=bus=="NVMe";
 if(!nv)using(var th=CreateFile(@"\\.\PhysicalDrive"+id,0,3,IntPtr.Zero,3,0,IntPtr.Zero)){
 byte[] q=new byte[512];Put(q,0,52);byte[] res=new byte[512];int len;
 if(!th.IsInvalid&&DeviceIoControl(th,0x2d1400,q,12,res,512,out len,IntPtr.Zero)&&len>=28&&BitConverter.ToUInt16(res,12)>0){int t=BitConverter.ToInt16(res,26);if(t>0&&t<126)temp=t;}
 }
 if(!nv && bus!="SATA" && bus!="ATA")return;
 using(var h=CreateFile(@"\\.\PhysicalDrive"+id,nv?0u:0xc0000000u,3,IntPtr.Zero,3,0,IntPtr.Zero)){
 if(h.IsInvalid)return;
 byte[] a=new byte[560],b=new byte[560];int n;
 if(nv){
 Put(a,0,50);Put(a,8,3);Put(a,12,2);Put(a,16,2);Put(a,24,40);Put(a,28,512);
 if(!DeviceIoControl(h,0x2d1400,a,560,b,560,out n,IntPtr.Zero)||n<560||BitConverter.ToInt32(b,24)!=40||BitConverter.ToInt32(b,28)<512)return;
 int p=48;int k=BitConverter.ToUInt16(b,p+1);if(k<200||k>500)return;
 temp=k-273;life=Math.Max(0,100-b[p+5]);ulong err=BitConverter.ToUInt64(b,p+160);
 warn=b[p]!=0||err>0||life==0;
 hours=BitConverter.ToUInt64(b,p+128).ToString("N0")+" h";
 reads=(BitConverter.ToUInt64(b,p+32)*0.000000512).ToString("N2")+" TB";
 writes=(BitConverter.ToUInt64(b,p+48)*0.000000512).ToString("N2")+" TB";
 detail="Erori media "+err+"     •     Opriri nesigure "+BitConverter.ToUInt64(b,p+144)+"     •     Uzură "+b[p+5]+"%     •     Avertizare 0x"+b[p].ToString("X2");
 }else{
 Put(a,0,512);a[4]=0xd0;a[5]=1;a[6]=1;a[7]=0x4f;a[8]=0xc2;a[9]=(byte)(0xa0|((id&1)<<4));a[10]=0xb0;a[12]=(byte)id;
 if(DeviceIoControl(h,0x7c088,a,32,b,528,out n,IntPtr.Zero)&&n>=528&&b[4]==0&&Valid(b,16)){Decode(b,16);return;}
 a=new byte[560];b=new byte[560];a[0]=48;a[2]=2;Put(a,8,512);Put(a,12,5);Put(a,24,48);
 a[40]=0xd0;a[41]=1;a[42]=1;a[43]=0x4f;a[44]=0xc2;a[45]=0xa0;a[46]=0xb0;
 if(DeviceIoControl(h,0x4d02c,a,560,b,560,out n,IntPtr.Zero)&&n>=560&&(b[46]&1)==0)Decode(b,48);
 }
 }}
 bool Valid(byte[] b,int pos){
 int sum=0;for(int z=pos;z<pos+512;z++)sum+=b[z];return sum!=0&&sum%256==0;
 }
 public void Decode(byte[] b,int pos){
 if(!Valid(b,pos))return;
 int mask=0;double score=100;
 for(int i=pos+2;i<pos+362;i+=12){
 uint v=BitConverter.ToUInt32(b,i+5);
 switch(b[i]){
 case 194:case 190:if(b[i+5]>0&&b[i+5]<126&&(temp<0||b[i]==194))temp=b[i+5];break;
 case 9:hours=(v&0xffffff).ToString("N0")+" h";break;
 case 5:case 197:case 198:case 196:case 10:
 if(type!="HDD")break;
 int k=b[i];if(k==5)mask|=1;if(k==197)mask|=2;if(k==198)mask|=4;
 double weight=k==10?3:k==196||k==197?0.6:1;
 int cap=k==10?60:k==196?30:k==197?48:70;
 score*=1-Math.Min(cap,v*weight)/100.0;
 warn|=v>0;
 detail+=(k==5?"Realocate ":k==197?"În așteptare ":k==198?"Nerecuperabile ":k==10?"Reporniri motor ":"Realocări ")+v+"    ";
 break;
 }
 }
 if(mask==7&&!(score==100&&warn))life=(int)Math.Floor(score+1e-8);
 }
 public static string TB(double s){return s>=1e12?(s/1e12).ToString("0.##")+" TB":(s/1e9).ToString("0.#")+" GB";}
 static ManagementObjectCollection Query(string table){return new ManagementObjectSearcher(@"root\Microsoft\Windows\Storage","SELECT * FROM MSFT_"+table).Get();}
 public static List<Disk> Scan(){
 var list=new List<Disk>();
 using(var rows=Query("PhysicalDisk"))foreach(ManagementObject r in rows)using(r){
 Disk d=new Disk();if(!int.TryParse(""+r["DeviceId"],out d.id))continue;
 d.name=(""+r["FriendlyName"]).Trim();using(var sha=System.Security.Cryptography.SHA256.Create())d.key="History-"+BitConverter.ToString(sha.ComputeHash(System.Text.Encoding.UTF8.GetBytes(d.name+"|"+(r["UniqueId"]??d.id)))).Replace("-","");d.size=Convert.ToDouble(r["Size"]);if(d.size<=0)continue;
 int bus=Convert.ToInt32(r["BusType"]);d.bus=bus==17?"NVMe":bus==11?"SATA":bus==7?"USB":bus==3?"ATA":"Altele";
 int m=Convert.ToInt32(r["MediaType"]);d.type=m==3?"HDD":m==4?"SSD":"Disc";
 string s=""+r["HealthStatus"];d.state=s=="0"?"Bună":s=="1"?"Atenție":s=="2"?"Critică":"Necunoscut";d.warn=s=="1"||s=="2";
 try{d.Smart();}catch{}if(d.warn&&d.state!="Critică")d.state="Atenție";list.Add(d);
 }
 try{using(var parts=Query("Partition"))foreach(ManagementObject p in parts)using(p){
 string l=(""+p["DriveLetter"]).Trim('\0',' ');if(l.Length!=1||!char.IsLetter(l[0]))continue;
 var d=list.Find(x=>x.id==Convert.ToInt32(p["DiskNumber"]));if(d==null)continue;
 try{var v=new DriveInfo(l);if(v.IsReady){d.vol+=l+": ";d.used+=v.TotalSize-v.TotalFreeSpace;d.free+=v.TotalFreeSpace;}}catch{}
 }}catch{}
 list.Sort((a,b)=>a.id.CompareTo(b.id));return list;
 }
 public override string ToString(){return id+" "+name+" "+type+" "+bus+" "+vol+" "+TB(size)+"  liber "+TB(free)+" "+state+" "+temp+" C "+life+"% "+hours+" "+writes+" "+detail;}
}



