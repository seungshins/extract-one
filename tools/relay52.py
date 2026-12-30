from pathlib import Path
import cv2,numpy as np,subprocess as sp,imageio_ffmpeg
def render(name,frames):
 with sp.Popen([imageio_ffmpeg.get_ffmpeg_exe(),'-v','error','-y','-f','rawvideo','-s','1280x720','-pix_fmt','bgr24','-r','24','-i','-','-vf','format=yuv420p,fade=in:d=0.13,fade=out:st=4.84:d=0.16','-threads','3','-c:v','libx264','-preset','veryfast','-crf','13','.deps/'+name+'.mp4'],stdin=sp.PIPE) as p:
  for frame in frames:p.stdin.write(frame.tobytes())
  p.stdin.close()
  assert p.wait()==0
sheet=cv2.imdecode(np.fromfile('ArtSource/Relay52.png',np.uint8),1)
for name,y,x in [('terminal52',4,585),('radio52',631,586)]:
 frame=cv2.resize(sheet[y:y+306,x:x+544],(1280,720),interpolation=cv2.INTER_LANCZOS4)
 render(name,[frame]*120)
def signal():
 cap=cv2.VideoCapture('.deps/act4cut4.mp4')
 cap.set(1,24)
 ok,img=cap.read()
 assert ok
 patch=img[140:610,720:1120].astype('float32')
 b,g,r=cv2.split(patch)
 y,x=np.mgrid[140:610,720:1120].astype('float32')
 mask=np.clip((b-g-12)/60,0,1)*np.clip((b-r+20)/50,0,1)
 rad=np.hypot(x-957,y-377)
 for i in range(120):
  phase=(i+6)%40
  pulse=np.exp(-((rad-(320-phase*12))/24)**2)
  flash=np.exp(-((phase-27)/3.8)**2)
  glow=mask*(pulse*1.55+flash*np.exp(-rad/100))
  bloom=cv2.GaussianBlur(glow,(0,0),9)
  out=img.copy()
  out[140:610,720:1120]=np.clip(patch+(glow+bloom*.72)[:,:,None]*[95,86,108]+(flash*np.exp(-rad/110))[:,:,None]*[65,26,45],0,255)
  yield out
render('signal52',signal())

def detail(coffee):
 cap=cv2.VideoCapture('.deps/'+('act5cut1' if coffee else 'act4cut5')+'.mp4')
 cap.set(1,24)
 ok,img=cap.read()
 assert ok
 rng=np.random.default_rng(53)
 spray=rng.random((900,3)).astype(np.float32)
 y,x=np.mgrid[:210,:140].astype('float32')
 for i in range(120):
  t=i/24
  out=img.copy()
  if coffee:
   for cx,cy,phi in [(465,512,0),(591,521,3.1)]:
    h=210-y
    m=np.zeros_like(h)
    for j in range(5):
     u=h*.048-t*2.4+phi+j*.46
     dx=x-70-(4+h*.10)*np.sin(u)-8*np.sin(.61*u+j)-h*.06
     m+=np.exp(-(dx/(3+h*.045))**2)*(.6+.4*np.sin(h*.08-t*3+j))
    patch=out[cy-210:cy,cx-70:cx+70]
    alpha=(m*.071*(1-h/210)**1.4)[:,:,None]
    patch[:]=patch*(1-alpha)+alpha*[222,232,255]
  else:
   layer=np.zeros((720,710),np.uint8)
   for center,start,rad,slope,ring in [(412,298,24,.078,398),(637,148,12,.01,432)]:
    v=(spray[:,0]+t*(.48+spray[:,2]*.38))%1
    yy=(start+(720-start)*v**1.45).astype(int)
    xx=(center+slope*(yy-start)+(spray[:,1]*2-1)*rad+np.sin(v*18)*2).astype(int)
    for a,b,c in zip(xx,yy,spray[:,2]):
     if abs(b-ring)>16 and abs(b-start)>8:cv2.line(layer,(a,b),(a,b+int(2+c*7)),int(24+c*113),1,cv2.LINE_AA)
   for a,b,c in spray:
    u=(a+t*(.34+c*.14))%1
    x0=60+593*u
    y0=405-316*u+(b-.5)*(93-60*u)+11*np.sin(17*u+t*4)
    if 461<x0<510 or x0>631:continue
    cv2.line(layer,(int(x0),int(y0)),(int(x0+5),int(y0-3)),int(33+c*145),1,cv2.LINE_AA)
   light=cv2.GaussianBlur(layer,(5,5),.95)
   out[:,:710]=cv2.add(out[:,:710],cv2.merge([light]*3))
  yield out
render('steam53',detail(True))
render('water53',detail(False))
