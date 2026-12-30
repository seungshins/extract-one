from rail54 import read,render,root
from pathlib import Path
import cv2,numpy as np
art=Path('ArtSource')
def shot(name):
 c=cv2.VideoCapture(str(root/(name+'.mp4')))
 c.set(1,24)
 ok,img=c.read()
 assert ok and img.shape==(720,1280,3)
 return img
def ease(t):
 t=np.clip(t,0,1)
 return t*t*(3-2*t)
def ascent():
 front=shot('act3cut7')
 bg=read(art/'sky55.png')
 bg=cv2.resize(bg,(960,1440),interpolation=cv2.INTER_AREA)
 mask=np.zeros(front.shape[:2],np.uint8)
 for poly in [[(541,139),(620,146),(703,145),(787,134),(882,111),(975,76),(1054,35),(1116,0),(1144,0),(1279,467),(1279,670),(753,715),(554,719),(520,608)],
              [(203,24),(300,72),(397,109),(490,133),(488,166),(465,138),(420,119),(348,118),(280,153),(244,194),(217,250),(232,313),(263,344),(202,366),(170,449),(99,477),(82,507)]]:
  cv2.fillPoly(mask,[np.int32(poly)],255)
 alpha=cv2.GaussianBlur(mask,(9,9),2).astype('float32')/255
 for i in range(120):
  t=i/119
  offset=715*(1-.62*t-.38*ease(t))
  y=int(offset)
  b=cv2.addWeighted(bg[y:y+720],1-offset+y,bg[y+1:y+721],offset-y,0)
  view=np.hstack([b[:, :320],b])
  yield cv2.blendLinear(front,view,1-alpha,alpha)
def entry():
 cabin=cv2.resize(read(art/'entry55.png'),(1280,720),interpolation=cv2.INTER_AREA)
 metal=cv2.resize(read(art/'metal55.png'),(672,720),interpolation=cv2.INTER_AREA)
 exit=shot('act4cut0')
 rng=np.random.default_rng(55)
 petals=rng.random((27,4))
 for i in range(120):
  dx=round(336*ease((i-4)/47))
  img=cabin.copy() if i<65 else exit.copy()
  if dx<336:
   img[:,304:640-dx]=metal[:,dx:336]
   img[:,640+dx:976]=metal[:,336:672-dx]
  for x,y,size,v in petals:
   u=int((x*1280-i*(2+3*v))%1280)
   h=int((y*720+i*(1+2*v))%720)
   if u<760 and 110<h<550:continue
   cv2.ellipse(img,(u,h),(int(2+5*size),2),i*4+x*180,0,360,(210,180,255),-1,cv2.LINE_AA)
  yield img
def shutdown():
 scene=shot('final2')
 y,x=np.mgrid[:720,:1280].astype('float32')
 b,g,r=cv2.split(scene.astype('float32'))
 tint=np.clip((b-g-15)/50,0,1)*np.clip((r-g-4)/25,0,1)
 tower=tint*(x>721)*(x<846)*(y<228)
 crystal=tint*(y>575)
 screens=np.zeros_like(x)
 for k,points in enumerate([[(126,110),(221,144),(212,212),(114,184)],[(232,144),(326,168),(318,231),(223,216)],[(336,172),(421,186),(416,248),(327,236)],[(433,189),(499,197),(495,256),(429,248)],[(766,234),(834,231),(838,291),(765,295)],[(844,228),(914,220),(918,286),(848,292)],[(924,218),(993,210),(1000,278),(929,286)]]):
  cv2.fillPoly(screens,[np.int32(points)],k+1)
 eyes=[np.hypot(x-xx,y-yy) for xx,yy in [(915,508),(940,532),(972,526),(986,562)]]
 pixels=scene.astype('float32')
 for i in range(120):
  light=np.zeros_like(x)
  for k,d in enumerate(eyes):
   power=(1-ease((i-20-7*k)/8))*(.45 if i in (11,12,18) else 1)
   light+=power*(np.exp(-(d/8)**2)+.32*np.exp(-(d/27)**2))
  light+=(screens>0)*(i<8+screens*4)*(.21+.07*np.sin(y*.8-i))
  dim=tower*ease((i-32)/29)*.71+crystal*ease((i-47)/56)*.69
  light+=crystal*.29*(1-ease((i-45)/39))
  yield np.clip(pixels*(1-dim[:,:,None])+light[:,:,None]*[238,88,172],0,255).astype('uint8')
def strides():
 poses=[]
 for sheet in ['run56','other56']:
  key=read(art/(sheet+'.png')).astype('float32')
  b,g,r=cv2.split(key)
  a=np.clip(1-(g-np.maximum(b,r)-5)/125,0,1)
  key[:,:,1]=np.minimum(g,np.maximum(b,r)+5)
  for row in np.vsplit(np.dstack((key,a)),3):
   for cell in np.hsplit(row,3):
    cell[:4,:,3]=0
    cell[:,:,:3]*=cell[:,:,3:]
    poses.append(cell)
 # Head centres measured in a 140-unit cell. Alternate left and right arm drives.
 cycle=[(0,79),(5,79),(1,79),(2,79),(17,78),(9,78),(10,78),(11,78),(12,79),(13,78),(14,77),(16,78),(3,78),(6,78)]
 for i in range(120):
  index,cx=cycle[i%len(cycle)]
  scale=round(565+235*ease(i/130))
  tile=cv2.resize(poses[index],(scale,scale),interpolation=cv2.INTER_LINEAR)
  x=round(566+173*ease(i/119)-cx*scale/140+9*np.sin(i*np.pi/7))
  y=round(197-89*ease(i/119)-13*np.cos(i*np.pi/3.5))
  yield x,y,tile[:720-y]
def bridge():
 bg=cv2.resize(read(art/'span56.png'),(1280,720),interpolation=cv2.INTER_AREA).astype('float32')
 drone=shot('act4cut7')[:170,:400]
 mask=np.zeros(drone.shape[:2],np.uint8)
 outline=[(60,48),(80,34),(108,26),(146,25),(192,34),(244,28),(302,45),(320,59),(324,75),(365,89),(382,105),(386,124),(375,137),(350,142),(307,139),(280,130),(252,150),(215,156),(183,147),(180,129),(165,117),(137,130),(134,118),(161,102),(112,95),(74,83),(59,69)]
 cv2.fillPoly(mask,[np.int32(outline)],255)
 for hole in [[(80,60),(108,51),(155,51),(145,78),(110,78)],[(314,100),(351,104),(369,118),(345,126),(306,121)]]:
  cv2.fillPoly(mask,[np.int32(hole)],0)
 alpha=cv2.GaussianBlur(mask,(5,5),1).astype('float32')[:,:,None]/255
 y,x=np.indices(bg.shape[:2],dtype='float32')
 violet=np.clip((np.minimum(bg[:,:,0],bg[:,:,2])-bg[:,:,1]-20)/80,0,1)*(x>900)*(y<450)
 for i,(left_px,top_px,hero) in enumerate(strides()):
  t=i/119
  dx,dy=round(310*ease(t)-125),round(39+17*np.sin(t*5))
  h=y-133-dy
  d=x-261-dx-h*(1.6-1.55*t)
  beam=np.exp(-(d/(15+.28*np.maximum(h,0)))**2)*np.clip(1-h/405,0,1)**2*(h>0)
  pulse=violet*np.exp(-((x-880-460*((2*t)%1))/53)**2)
  frame=bg+beam[:,:,None]*np.float32([92,152,188])+pulse[:,:,None]*np.float32([54,80,71])
  left=max(0,-dx)
  area=frame[dy:dy+170,dx+left:dx+400]
  area+=(drone[:,left:]-area)*alpha[:,left:]
  region=frame[top_px:,left_px:left_px+hero.shape[1]]
  region[:]=region*(1-hero[:,:,3:])+hero[:,:,:3]
  yield frame.clip(0,255).astype('uint8')
if __name__=='__main__':
 for name,f in [('bridge55',bridge),('up55',ascent),('arrival55',entry),('shutdown55',shutdown)]:render(name+'.mp4',f())
