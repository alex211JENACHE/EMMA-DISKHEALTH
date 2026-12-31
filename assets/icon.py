import math,struct,zlib
def pixel(x,y):
 c=(0,0,0,0)
 r=math.hypot(x-128,y-115)
 if r<84 or (90<r<110 and math.cos(16*math.atan2(y-115,x-128))>.65): c=(255,int(225-y*.55),45,255)
 if 90<y<237 and abs(x-128)<min(119,78+(y-90)*.5):
  c=(13,32,55,255)
  if 105<y<180 and abs(x-128)<62+(y-100)*.53:
   c=(53,91,130,255)
   d=math.hypot(x-128,2*(y-142))
   if 21<d<61:c=(235,248,255,255)
   if d<12:c=(72,244,198,255)
   if 146<x<200 and abs(y-150-(x-146)*.32)<6:c=(12,32,54,255)
  if math.hypot(x-46,y-208)<11:c=(72,244,198,255)
  if 75<x<218 and 203<y<213:c=(170,202,225,255)
 return bytes(c)
def chunk(t,d):return struct.pack('>I',len(d))+t+d+struct.pack('>I',zlib.crc32(t+d))
def png(n):
 data=b''.join(b'\0'+b''.join(pixel((x+.5)*256/n,(y+.5)*256/n) for x in range(n)) for y in range(n))
 return b'\x89PNG\r\n\x1a\n'+chunk(b'IHDR',struct.pack('>IIBBBBB',n,n,8,6,0,0,0))+chunk(b'IDAT',zlib.compress(data))+chunk(b'IEND',b'')
sizes=[16,24,32,48,64,128,256]
head=struct.pack('<HHH',0,1,len(sizes));body=b''
for n in sizes:
 p=png(n);head+=struct.pack('<BBBBHHII',n%256,n%256,0,0,1,32,len(p),118+len(body));body+=p
open('work/emma.ico','wb').write(head+body)
open('work/icon.png','wb').write(p)
