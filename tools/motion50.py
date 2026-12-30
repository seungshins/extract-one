"""Five-second mechanical inserts. Perspective projection in camera space, CPU only."""
import cv2 as c, numpy as np, math, imageio_ffmpeg,subprocess
from pathlib import Path
c.setNumThreads(1)
rng=np.random.default_rng(208)
W,H=1280,720
yy,xx=np.mgrid[:H,:W].astype('f')
grain=rng.normal(0,2.4,(H,W,1)).astype('f')
def lens(x,y,z):
 return (round(640+800*x/z),round(360+800*y/z))
def steel(t):
 # Travelling inside the shaft looking up at the open sky. Rails and ring trusses overtake the camera.
 phase=3*t*t-2*t*t*t
 light=np.exp(-((xx-640)**2+(yy-360)**2)/(30000+phase*68000))
 im=np.clip(np.array([20,13,12],dtype='f')+light[:,:,None]*np.array([250,221,175],dtype='f')+grain,0,255).astype('uint8')
 for i in range(48):
  a=i*np.pi/24
  u,v=math.cos(a),math.sin(a)
  c.line(im,lens(u,v,7.4),lens(u,v,.82),(83,78,73),2,c.LINE_AA)
 for j in range(18,-1,-1):
  z=1.05+j*.48-phase*4.8
  if z<.64 or z>7.4:continue
  r=round(800/z)
  thick=max(2,int(r*.083))
  for rad,col,w in [(r,(26,23,27),thick),(r-thick//2,(92,96,102),2),(r+thick//2,(20,14,11),4),(r+thick//3,(41,48,56),2)]:
   c.circle(im,(640,360),rad,col,w,c.LINE_AA)
  for a in range(0,360,45):
   if j%2==0:
    for b,col in [(5,(52,110,183)),(2,(163,240,255))]:c.ellipse(im,(640,360),(r,r),0,a+5,a+27,col,max(1,int(b*r/300)),c.LINE_AA)
   x,y=lens(math.cos(math.radians(a)),math.sin(math.radians(a)),z)
   c.circle(im,(x,y),max(1,thick//5),(8,9,14),-1,c.LINE_AA)
 for side in [-1,1]:
  for off,col,w in [(-18,(10,9,7),24),(0,(69,70,76),14),(5,(141,149,161),3),(9,(9,8,8),5)]:
   c.line(im,(640+side*114,360+off//5),(640+side*660,360+off),col,w,c.LINE_AA)
 return im
def optic(t):
 im=np.zeros((720,1280,3),np.uint8);im[:]=(21,10,14)
 v=np.linspace(-.12,1.15,520)
 for i in range(23):
  z=2.5-i*.064
  x=640+(v-.5)*1400
  y=360+(i-11)*22+np.sin(5*v+i*.19+.15*np.sin(t*np.pi))*127/z+np.sin(10*v+i*.08)*22/z
  pts=np.column_stack((x,y)).astype('int32')
  for ofs,col,w in [(0,(9,5,7),20),(0,(55,31,44),14),(-4,(107,70,98),2),(2,(24,12,21),7)]:
   c.polylines(im,[pts+[0,ofs]],False,col,w,c.LINE_AA)
  start=((t*1.55-i*.038)%1.45)-.21
  for k in range(14):
   b=np.searchsorted(v,start+k*.014)
   c.polylines(im,[pts[b:b+9]],False,(75+12*k,30+8*k,58+11*k),4,c.LINE_AA)
  q=np.searchsorted(v,start+.18)
  if q<len(pts):c.circle(im,tuple(pts[q]),3,(255,239,251),-1,c.LINE_AA)
  if i in (4,17):im=c.GaussianBlur(im,(17,17),5)
 return im
for key,fn in [('shaft',steel),('optic',optic)]:
 pipe=subprocess.Popen([imageio_ffmpeg.get_ffmpeg_exe(),'-y','-loglevel','error','-f','rawvideo','-pix_fmt','bgr24','-s','1280x720','-r','24','-i','-','-vf','fade=in:d=0.12,fade=out:st=2.84:d=0.16','-threads','3','-pix_fmt','yuv420p','-crf','16','.deps/'+key+'.mp4'],stdin=subprocess.PIPE)
 for i in range(72):
  im=fn(i/71)
  glow=c.GaussianBlur(c.resize(c.subtract(im,(100,80,80,0)),(320,180)),(17,17),4)
  im=c.addWeighted(im,1,c.resize(glow,(1280,720)),.72,0)
  if i==35:c.imwrite('.deps/'+key+'.jpg',im)
  pipe.stdin.write(im.tobytes())
 pipe.stdin.close()
 assert pipe.wait()==0
