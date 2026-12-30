import cv2,numpy as np
from pathlib import Path
root=Path('.deps/Story56')
video=cv2.VideoCapture(str(root/'ExtractOne-Story56.mp4'))
assert video.isOpened()
video.set(cv2.CAP_PROP_POS_FRAMES,0)
rows=[]
scores=[]
for i in range(82):
 frames=[]
 for j in range(300):
  ok,a=video.read()
  assert ok
  frames.append(cv2.resize(a[50:618],(160,72),interpolation=cv2.INTER_AREA))
 x=np.array(frames).astype('int16')
 if i>=70:continue
 diff=np.abs(np.diff(x,axis=0)).mean((1,2,3))
 idx=np.argsort(diff[12:-12])[-1]+12
 scores.append((round(float(diff[idx]),2),i*5,idx))
 if diff[idx]>1:
  rows.append(np.hstack([frames[k] for k in [idx-10,idx-5,idx,idx+1,idx+6,idx+11]]))
  print(i*5,idx,round(float(diff[idx]),2))
for i in range(0,len(rows),6):cv2.imwrite(str(root/f'jumps{i}.jpg'),np.vstack(rows[i:i+6]))
print(sorted(scores,reverse=True)[:8])
