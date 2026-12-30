# Locked cabin and actor plate. Project the shaft through the open areas of the cage.
import cv2,numpy as np,subprocess as sp,imageio_ffmpeg
cv2.setNumThreads(2)
cap=cv2.VideoCapture('.deps/act0cut10.mp4')
cap.set(1,24)
ok,front=cap.read()
assert ok
back=cv2.imdecode(np.fromfile('ArtSource/Shaft54.png',np.uint8),1)
back=cv2.resize(back,(1280,round(1280*back.shape[0]/back.shape[1])),interpolation=cv2.INTER_CUBIC)
back=cv2.GaussianBlur(back,(5,5),1.1)
mask=np.zeros((720,1280),np.uint8)
def opening(points,value=255):
 cv2.fillPoly(mask,[np.array(points,np.int32)],value)
opening([(80,0),(1168,0),(1192,109),(1060,262),(1030,260),(865,255),(842,239),(818,236),(796,246),(784,255),(468,246),(474,232),(490,205),(497,172),(482,141),(451,118),(410,122),(385,137),(355,166),(348,201),(356,236),(342,244),(246,239),(228,222),(74,53)])
for x,dx in [(294,-50),(988,57)]:opening([(x-14,0),(x+14,0),(x+dx+12,266),(x+dx-12,266)],0)
opening([(490,287),(550,288),(544,398),(514,351),(510,327)],140)
opening([(585,290),(719,294),(726,420),(706,501),(700,550),(712,597),(585,597),(588,564),(576,528)],162)
opening([(747,296),(759,296),(750,350),(757,390),(770,399),(753,404)],130)
opening([(890,300),(1025,303),(1054,511),(1020,454),(997,420),(966,376),(910,369),(905,327)],155)
opening([(589,629),(666,629),(665,719),(593,719)],142)
opening([(689,630),(743,630),(711,665),(705,719),(689,719)],145)
alpha=cv2.GaussianBlur(mask,(7,7),1.3).astype('float32')/255
# Preserve narrow wires in front of passing floors.
yy,xx=np.mgrid[:720,:1280]
alpha[(yy>280)&(((xx-yy*.018)%13<1.7)|((yy-xx*.02)%13<1.7))]*=.28
with sp.Popen([imageio_ffmpeg.get_ffmpeg_exe(),'-v','error','-y','-f','rawvideo','-s','1280x720','-pix_fmt','bgr24','-r','24','-i','-','-vf','format=yuv420p,fade=in:d=0.13,fade=out:st=4.84:d=0.16','-threads','3','-c:v','libx264','-preset','veryfast','-crf','13','.deps/descent54.mp4'],stdin=sp.PIPE) as p:
 for i in range(120):
  t=i/119
  y=min(len(back)-721,1100)*(t*t*(3-2*t)*.46+.54*t)
  row=int(y)
  bg=cv2.addWeighted(back[row:row+720],1-y+row,back[row+1:row+721],y-row,0)
  result=cv2.blendLinear(front,bg,1-alpha,alpha)
  p.stdin.write(result.tobytes())
 p.stdin.close()
 assert p.wait()==0
