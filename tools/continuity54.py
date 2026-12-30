from rail54 import *
def pose(n,i):
 return read(root/f'Motion53_{n}/output/{i+1:08}.png')
def original(key):
 c=cv2.VideoCapture(str(root/(key+'.mp4')))
 c.set(1,24)
 return c.read()[1]
def chase():
 for i in range(32):yield pose('3_3',round(i*41/31))
 for i in range(88):yield read(root/f'Motion54_3_3/output/{1+round(i*44/87):08}.png')
def drone():
 anchor=pose('4_2',0)
 y,x=np.mgrid[:720,:1280].astype('float32')
 mask=np.clip((210-y)/32,0,1)*np.clip((x-158)/35,0,1)
 for i in range(120):
  t=i/119
  im=cv2.blendLinear(anchor,pose('4_2',round(t*44)),1-mask,mask)
  cx=1280-1270*t
  u=x-cx+(y-124)*.43
  beam=np.exp(-np.square(u/np.maximum(16,.19*y)))*np.clip((y-110)/70,0,1)
  im=cv2.add(im,(beam[:,:,None]*[45,33,22]).astype('uint8'))
  yield im
def welding():
 a=original('act3cut5')
 rng=np.random.default_rng(104)
 clouds=rng.random((100,4))
 for i in range(120):
  layer=np.zeros_like(a)
  for x,y,k in [(614,363,0),(802,379,11),(930,397,22)]:
   f=(i+k)%38
   if f>27:continue
   for a0,b,c,d in clouds:
    age=f-int(d*14)
    if not 0<=age<13:continue
    vx=(a0-.5)*18
    vy=-b*13
    u,v=int(x+age*vx),int(y+vy*age+.85*age**2)
    cv2.line(layer,(u,v),(int(u+vx*.55),int(v+(vy+1.7*age)*.55)),(68,157,251),1,cv2.LINE_AA)
   if f<15:cv2.circle(layer,(x,y),int(rng.integers(5,18)),(251,250,255),-1)
  bloom=cv2.resize(cv2.GaussianBlur(cv2.resize(layer,(320,180)),(17,17),4),(1280,720))
  yield cv2.add(a,cv2.addWeighted(layer,.95,bloom,1.7,0))
def doors():
 closed=pose('5_0',0)
 cabin=pose('5_0',8)
 for i in range(120):
  t=np.clip(i/32,0,1)
  dx=int(130*t*t*(3-2*t))
  img=cabin.copy() if i<=32 else pose('5_0',8+round(36*(i-32)/87))
  img[:,:153]=cabin[:,:153]
  img[:,720:]=cabin[:,720:]
  if dx<130:
   img[:,215:345-dx]=closed[:,215+dx:345]
   img[:,345+dx:475]=closed[:,345:475-dx]
  yield img
def radio():
 # Cut on contact to the wider shot. The connected cable is a single rigid plate.
 a=original('radio52')
 y,x=np.mgrid[:720,:1280].astype('float32')
 for i in range(120):
  if i<42:
   yield pose('5_6',round(i*15/41))
  else:
   r=np.hypot(x-1040,y-487)
   energy=np.exp(-r/90)*(.5+.5*np.cos(i*.4))
   yield cv2.add(a,(energy[:,:,None]*[33,112,163]).astype('uint8'))
for n,seq in [('chase',chase),('weld',welding),('patrol',drone),('doors',doors),('connect',radio)]:
 render(n+'54.mp4',seq())
