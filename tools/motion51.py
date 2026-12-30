"""Compose sequential drawings as authored poses; optional RIFE in-betweens for review 052."""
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
(5,7):[0,12,23,34,45,56,68,77,86,95,105,116],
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
 if '--double' in sys.argv:
  import cv2,numpy as np
  sheet=cv2.imdecode(np.fromfile(source,np.uint8),cv2.IMREAD_COLOR)
  base=tmp/source.stem
  base.mkdir(exist_ok=True)
  def cell(k):
   x=sheet.shape[1]//3*(k%3)+5
   y=sheet.shape[0]//4*(k//3)+(3 if key==(5,7) else 16)
   return sheet[y:y+252,x:x+448]
  def save(f,img):cv2.imencode('.png',img)[1].tofile(base/f)
  for k in set(frames):save(f'{k}.png',cell(k))
  exe=next((tmp/'interp').glob('*/rife-ncnn-vulkan.exe')).resolve()
  if source.stem.startswith('Motion53'):
   low=base/'low'
   mids=base/'mids'
   for folder in (low,mids):folder.mkdir(exist_ok=True)
   for k in range(12):save(f'low/{k:02}.png',cell(k))
   if not (mids/'00000024.png').exists():
    sp.run([exe,'-m',exe.parent/'rife-v4.6','-i',low,'-o',mids,'-n','24','-j','1:1:1'],check=True,stderr=sp.PIPE)
   for k in range(11):(base/f'{k}-{k+1}.png').write_bytes((mids/f'{2*k+2:08}.png').read_bytes())
  poses=[]
  for j,k in enumerate(frames):
   poses.append((times[j],cell(k)))
   if j+1==len(frames):break
   l=frames[j+1]
   mid=f'{k}-{l}.png'
   if not (base/mid).exists():
    sp.run([exe,'-m',exe.parent/'rife-v4.6','-0',f'{k}.png','-1',f'{l}.png','-o',mid],cwd=base,stderr=sp.PIPE,check=True)
   poses.append(((times[j]+times[j+1])//2,cv2.imdecode(np.fromfile(base/mid,np.uint8),1)))
  indices=list(range(len(poses)))
  if key==(6,6):
   indices=[0,1,2,3,4,5,6,7,8,9,10,9,8,7,6,5,6,7,8,9,8,7,6]
   poses=[(j*5,poses[k][1]) for j,k in enumerate(indices)]
  save('check.png',cv2.resize(np.vstack([np.hstack([x[1] for x in poses[n:n+3]]) for n in (0,6,12)]),(720,405),interpolation=cv2.INTER_AREA))
  if '--prepare' in sys.argv:return
  def restore(k,img):
   name=f'{frames[k//2]}' if k%2==0 else f'{frames[k//2]}-{frames[k//2+1]}'
   f=tmp/'srout'/f'{source.stem}_{name}.png'
   sr=cv2.imdecode(np.fromfile(f,np.uint8),1)
   return cv2.addWeighted(cv2.resize(img,(1280,720),interpolation=4),.38,cv2.resize(sr,(1280,720),interpolation=3),.62,0)
  movie=base/'poses.raw'
  if '--quad' in sys.argv:
   inp=base/'input'
   outp=base/'output'
   for directory in (inp,outp):directory.mkdir(exist_ok=True)
   if not (outp/f'{len(poses)*2:08}.png').exists():
    for j,(_,img) in enumerate(poses):save(f'input/{j:03}.png',restore(indices[j],img))
    sp.run([exe,'-m',exe.parent/'rife-v4.6','-i',inp,'-o',outp,'-n',str(len(poses)*2),'-j','1:1:1'],check=True,stderr=sp.PIPE)
   files=sorted(outp.glob('*.png'))[:len(poses)*2-1]
   assert len(files)==len(poses)*2-1,len(files)
   times=[t for t,_ in poses]
   # Interleave half steps without extending the cut.
   marks=[max(0,round(np.interp(j/2,np.arange(len(times)),times))) for j in range(len(files))]
   marks=[round(m*116/marks[-1]) for m in marks]
   if key==(7,7):
    still=cv2.imdecode(np.fromfile(files[0],np.uint8),1)
    area=np.zeros(still.shape[:2],np.uint8)
    cv2.fillPoly(area,[np.int32([(290,270),(745,267),(886,397),(923,720),(520,720),(290,487)])],255)
    matte=cv2.GaussianBlur(area,(37,37),8).astype('float32')/255
   with movie.open('wb') as stream:
    for j,f in enumerate(files):
     count=(marks[j+1] if j+1<len(files) else 120)-marks[j]
     if count:
      pic=cv2.imdecode(np.fromfile(f,np.uint8),1)
      if key==(7,7):pic=cv2.blendLinear(still,pic,1-matte,matte)
      stream.write(pic.tobytes()*count)
  else:
   with movie.open('wb') as stream:
    for j,(t,img) in enumerate(poses):
     buf=restore(indices[j],img).tobytes()
     for _ in range((poses[j+1][0] if j+1<len(poses) else 120)-t):stream.write(buf)
  ff('-f','rawvideo','-pix_fmt','bgr24','-s','1280x720','-r','24','-i',movie,'-vf','scale=1280:720:flags=lanczos,setsar=1,format=yuv420p,fade=in:d=0.13,fade=out:st=4.84:d=0.16','-an','-c:v','libx264','-threads','3','-preset','veryfast','-crf','13',out)
  movie.unlink()
  return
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
for z in map(int,filter(str.isdigit,sys.argv[1:])):
 parts=[]
 for i in range(18 if z==1 else 12 if z==7 else 8):
  original=f'final{i}' if z==7 else f'act{z-1}cut{i}'
  idx={13:12,15:14,12:-1,14:-1}.get(i,i) if z==1 else i
  src=Path(f'ArtSource/Motion51_{z}_{idx}.png')
  if (z,i)==(7,6) and not src.exists():src=Path('ArtSource/Grief50.png')
  if (z,i)==(6,3):src=Path("ArtSource/Motion51_6_4.png")
  replacement=Path(f'ArtSource/Motion53_{z}_{i}.png')
  if (z,i)==(3,3):
   if '--prepare' in sys.argv:animate(z,i,replacement,tmp/'run-pre.mp4')
   replacement=Path('ArtSource/Motion54_3_3.png')
  if (z,i)==(7,7):replacement=Path('ArtSource/Motion54_7_7.png')
  if (z,i)==(7,1):replacement=Path("ArtSource/Motion54_7_1.png")
  if replacement.exists():src=replacement
  fixed={(3,3):'chase',(4,2):'patrol',(4,5):'weld',(5,0):'doors',(5,6):'connect'}
  lift={(1,12):'spill56',(4,7):'up55',(5,0):'arrival55',(5,7):'bridge55',(7,2):'shutdown55'}
  if (z,i) in lift:parts.append(lift[z,i])
  elif (z,i)==(7,8):parts.append("gates54")
  elif (z,i) in fixed and not any(flag in sys.argv for flag in ("--prepare","--plates")):parts.append(fixed[z,i]+'54')
  elif (z,i)==(3,2) and '--plates' not in sys.argv and '--prepare' not in sys.argv:parts.append('rail54')
  elif (z,i)==(3,7) and '--plates' not in sys.argv and '--prepare' not in sys.argv:parts.append('exchange54')
  elif (z,i)==(1,10):parts.append("descent54")
  elif src.exists():
   clip=f'move51_{z}_{i}'
   if '--fresh' not in sys.argv or replacement.exists():animate(z,idx,src,tmp/(clip+'.mp4'))
   if (z,i)==(3,3) and '--plates' in sys.argv:animate(z,i,Path('ArtSource/Motion53_3_3.png'),tmp/'run-pre.mp4')
   parts.append(clip)
  elif (z,i)==(5,5):parts.append("water53")
  elif (z,i)==(6,1):parts.append("steam53")
  elif z==5 and i in (3,4,6):parts.append({3:'terminal52',4:'signal52',6:'radio52'}[i])
  else:parts.append(original)
 listing=tmp/f'movie51_{z}.txt'
 listing.write_text(''.join('file '+f+'.mp4\n' for f in parts))
 target=dst/f'Act{z}.mp4'
 if '--prepare' in sys.argv or '--plates' in sys.argv:continue
 if z==7:
  credits()
  ff('-f','concat','-safe','0','-i',listing,'-i',tmp/'credits51.mp4','-filter_complex','[0:v]fps=60[v];[v][1:v]concat=n=2:v=1:a=0[out]','-map','[out]','-threads','4','-c:v','libx264','-preset','veryfast','-crf','13','-movflags','+faststart',target)
 else:ff('-f','concat','-safe','0','-i',listing,'-c','copy','-movflags','+faststart',target)
 print(z,parts,flush=True)
