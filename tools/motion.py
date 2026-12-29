"""Run from extract-one beside the MotionKit checkout. Export separate pieces and pose data."""
from pathlib import Path
import sys
sys.path.insert(0,str(Path.cwd().parent))
import animation_lab as mk
from PIL import Image
import numpy as np
import cv2
out=Path('Game/Assets/Resources/Rig')
out.mkdir(exist_ok=True)
for name in ('Rook','Warden','Grove'):
 path=Path('ArtSource')/(name+'.png')
 if not path.exists():continue
 frames,auto=mk.split(path,2 if name=='Grove' else 4,1 if name=='Grove' else 4,repair=False)
 for i,frame in enumerate(frames):
  a=np.asarray(frame)[:,:,3]
  _,_,stats,_=cv2.connectedComponentsWithStats((a>64).astype('uint8'))
  x,y,w,h,_=stats[1:][stats[1:,4].argmax()]
  result=frame.crop((x,y,x+w,y+h))
  print(name,i,result.size)
  result.save(out/f'{name}{i}.png')
# Key the pale matte using the MotionKit Spritegen slicer.
from artlib.slice_asset_sheet import remove_chroma
raw=Image.open('ArtSource/Ruins.png')
for i in range(4):
 x=i%2*632;y=i//2*621
 cell=raw.crop((x+12,y+12,x+620,y+606))
 cell=remove_chroma(cell,(245,245,245),97)
 cell.crop(cell.getbbox()).save(out/f'Ruins{i}.png')
for name,cols in [('Relic',3),('Salvage',4)]:
 frames,_=mk.split(Path('ArtSource')/(name+'.png'),cols,2,repair=False)
 for i,frame in enumerate(frames):
  frame.save(out/f'{name}{i}.png')

# Additional equipment sprites. Keep authored proportions in rectangular slots.
from shutil import copyfile
copyfile('ArtSource/Portrait.png',out/'Courier.png')
gear,_=mk.split(Path('ArtSource/Kit.png'),4,2,repair=False)
for i,frame in enumerate(gear):
 a=np.asarray(frame)[:,:,3]
 _,_,stats,_=cv2.connectedComponentsWithStats((a>75).astype('uint8'))
 x,y,w,h,_=stats[1:][stats[1:,4].argmax()]
 frame.crop((x,y,x+w,y+h)).save(out/f'Kit{i}.png')
 print(i,w,h)
