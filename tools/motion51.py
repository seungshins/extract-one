"""Compose sequential drawings as authored poses; no optical flow or facial deformation."""
from pathlib import Path
import subprocess as sp,imageio_ffmpeg,sys,ast
tmp=Path('.deps')
dst=Path('Game/Assets/StreamingAssets')
def ff(*args):
 sp.run([imageio_ffmpeg.get_ffmpeg_exe(),'-v','error','-y',*args],check=True)
beats={
(1,2):[0,18,32,44,55,65,70,73,75,78,85,96],
(1,4):[0,12,23,34,44,53,61,68,76,85,96,106],
(1,12):[0,12,18,22,24,26,29,32,35,37,42,46,48,50,53,56,59,61,66,70,72,74,77,80,85,93,104],
(1,14):[0,14,28,40,48,53,59,64,69,74,79,84],
(2,3):[0,10,20,28,37,44,54,60,66,72,87,103],
(3,7):[0,11,19,30,39,52,64,73,84,93,101,110],
(4,1):[0,10,19,29,38,48,59,67,74,82,94,106],
(5,7):[0,5,9,13,17,21,25,29,33,37,41,45],
(6,6):[0,9,18,28,35,42,50,58,67,76,91,104],
(7,1):[0,14,27,39,45,49,54,60,67,77,90,105],
(7,6):[0,18,28,36,43,49,54,58,73,96]}
def animate(z,i,source,out):
 key=(z,i)
 grief=key==(7,6) and source.stem=="Grief50"
 frames=list(range(12))
 if grief:frames=list(range(9))+[11]
 if key==(7,6) and not grief:beats[key]=[0,14,24,33,40,47,54,61,70,80,90,102]
 if key==(1,12):frames=list(range(9))+list(range(1,9))+list(range(1,11))
 times=beats.get(key,[0,12,22,32,41,48,55,62,69,79,91,104])
 assert len(times)==len(frames)
 sel='+'.join(f'{b-a}*gte(n,{t})' for t,a,b in zip(times[1:],frames,frames[1:]))
 w,h,y=(352,284,25) if grief else (448,252,3 if key==(5,7) else 16)
 filt=f"loop=loop=119:size=1:start=0,setpts=N/(24*TB),crop={w}:{h}:'trunc(iw/3)*mod(({sel}),3)+5':'trunc(ih/4)*floor(({sel})/3)+{y}'"
 if grief:
  filt+=",split[clear][base];[base]scale=1280:-2,crop=1280:720,gblur=sigma=38,eq=brightness=-0.14[back];[clear]scale=-2:720:flags=lanczos[front];[back][front]overlay=(W-w)/2:0"
 else:filt+=",scale=1280:720:flags=lanczos"
 filt+=",setsar=1,format=yuv420p,fade=in:d=0.13,fade=out:st=4.84:d=0.16"
 ff('-framerate','24','-i',source,'-vf',filt,'-frames:v','120','-an','-c:v','libx264','-threads','3','-preset','veryfast','-crf','13',out)
def credits():
 data=ast.literal_eval(next(l for l in Path('tools/finish50.py').read_text('utf8').splitlines() if l.startswith('credits='))[8:])
 filters=['format=yuv444p']
 for i,pair in enumerate(data):
  for k,txt in enumerate(pair):
   filters.append(f"drawtext=fontfile=Game/Assets/Resources/NanumGothic-Bold.ttf:text='{txt}':fontsize={31 if not k else 23}:fontcolor={'0xe7c497' if not k else '0xf2f1ed'}:x=(w-text_w)/2:y={735+i*288+57*k}-n")
 ff('-f','lavfi','-i','color=c=0x070b10:s=1280x720:r=60:d=60','-vf',','.join(filters)+',format=yuv420p,fade=out:st=58:d=2','-threads','4','-c:v','libx264','-crf','12','-preset','veryfast',tmp/'credits51.mp4')
for z in map(int,sys.argv[1:]):
 parts=[]
 for i in range(18 if z==1 else 12 if z==7 else 8):
  original=f'final{i}' if z==7 else f'act{z-1}cut{i}'
  idx={13:12,15:14,12:-1,14:-1}.get(i,i) if z==1 else i
  src=Path(f'ArtSource/Motion51_{z}_{idx}.png')
  if (z,i)==(7,6) and not src.exists():src=Path('ArtSource/Grief50.png')
  if src.exists():
   clip=f'move51_{z}_{i}'
   animate(z,idx,src,tmp/(clip+'.mp4'))
   parts.append(clip)
  elif (z,i)==(4,7):parts+=['shaftlead','shaft']
  elif (z,i)==(5,4):parts+=['opticlead','optic']
  else:parts.append(original)
 listing=tmp/f'movie51_{z}.txt'
 listing.write_text(''.join('file '+f+'.mp4\n' for f in parts))
 target=dst/f'Act{z}.mp4'
 if z==7:
  credits()
  ff('-f','concat','-safe','0','-i',listing,'-i',tmp/'credits51.mp4','-filter_complex','[0:v]fps=60[v];[v][1:v]concat=n=2:v=1:a=0[out]','-map','[out]','-threads','4','-c:v','libx264','-preset','veryfast','-crf','13','-movflags','+faststart',target)
 else:ff('-f','concat','-safe','0','-i',listing,'-c','copy','-movflags','+faststart',target)
 print(z,parts,flush=True)
