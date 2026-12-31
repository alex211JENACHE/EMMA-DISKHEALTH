class Check {static void Main(){
foreach(int v in new[]{0,1,100}){
var b=new byte[512];int i=2;foreach(byte k in new byte[]{5,9,10,196,197,198}){b[i]=k;b[i+5]=(byte)(k==9?45:k==5?v:0);i+=12;}
for(int j=0;j<511;j++)b[511]-=b[j];
var d=new Disk{type="HDD"};d.Decode(b,0);System.Console.WriteLine(d.life+" "+d.hours);
if(d.life!=(v==0?100:v==1?99:30)||d.hours!="45 h")throw new System.Exception();
b[0]++;d=new Disk{type="HDD"};d.Decode(b,0);if(d.life!=-1)throw new System.Exception();
}
}}
