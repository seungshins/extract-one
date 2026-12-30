"""Finish the seven reels. Run after motion50 and episode47 (acts 1–6)."""
from pathlib import Path
from subprocess import run
import imageio_ffmpeg,json
ff=imageio_ffmpeg.get_ffmpeg_exe()
def call(*args):run([ff,'-v','error','-y',*args],check=True)
def encode(src,fil,d,dst):
 call('-i',src,'-vf',fil+f',setsar=1,format=yuv420p,tpad=stop_mode=clone:stop_duration={d},fade=in:d=0.12,fade=out:st={d-.16}:d=0.16','-frames:v',str(24*d),'-r','24','-an','-threads','4','-c:v','libx264','-preset','veryfast','-crf','16',dst)
res=Path('Game/Assets/Resources')
tmp=Path('.deps')
call('-i',tmp/'Requiem50.wav','-i',tmp/'Credits50.wav','-filter_complex','[0:a]afade=out:st=58:d=2[a];[1:a]afade=in:d=1,afade=out:st=57:d=3[b];[a][b]concat=n=2:v=0:a=1','-ar','48000',res/'Coda50.wav')
def join(z,parts):
 f=tmp/f'reel{z}.txt'
 f.write_text(''.join(f'file {x}.mp4\n' for x in parts))
 call('-f','concat','-safe','0','-i',f,'-c','copy','-movflags','+faststart',f'Game/Assets/StreamingAssets/Act{z+1}.mp4')
for z,i,n in [(3,7,'shaft'),(4,4,'optic')]:
 arr=[f'act{z}cut{k}' for k in range(8)]
 call('-i',tmp/(arr[i]+'.mp4'),'-vf','fade=out:st=1.8:d=0.2','-t','2','-threads','3','-c:v','libx264','-crf','16',tmp/(n+'lead.mp4'))
 arr[i:i+1]=[n+'lead',n]
 join(z,arr)
arr=[]
for i,f in enumerate(json.loads(Path('tools/cuts49.json').read_text())[6][1]):
 name=f'final{i}'
 arr.append(name)
 src='Choice50' if f>=8 else 'Dawn48' if f in [4,5] else 'Memory2' if f==6 else 'Cut49_6'
 filt=f'crop=trunc(iw/4)*2-12:trunc(ih/4)*2-12:iw/2*{f%2}+6:ih/2*{f%4//2}+6,scale=1280:720:flags=lanczos'
 if f in [4,5]:filt=f'crop=iw:trunc(ih/4)*2:0:ih/2*{f-4},scale=1280:360,pad=1280:720:0:180'
 if i==6:
  # Exact 12 photographic drawings, independently cropped. No interpolated deformation.
  filt='loop=loop=119:size=1:start=0,setpts=N/(24*TB),crop=trunc(iw/6)*2-10:trunc(ih/14)*2:iw/3*mod(clip(floor((n-30)/5)\\,0\\,11)\\,3)+5:ih/4*floor(clip(floor((n-30)/5)\\,0\\,11)/3)+ih/4*.155,scale=1280:720:flags=lanczos'
  encode('ArtSource/Grief50.png',filt,5,tmp/(name+'.mp4'))
 elif i==10:encode(res/'Memory2.png','fps=24,crop=trunc(iw/4)*2-12:trunc(ih/4)*2-12:6:ih/2+6,scale=1280:720:flags=lanczos',5,tmp/(name+'.mp4'))
 else:encode(res/(src+'.png'),'fps=24,'+filt,5,tmp/(name+'.mp4'))
credits=[('EXTRACT ONE','폐역의 생존자들'),('이야기와 게임 디자인','Extract One'),('주인공   ·   서윤   ·   기술자   ·   중앙 AI','OpenAI Sound   /   가상 배역'),('영상 미술','OpenAI ImageGen'),('캐릭터와 동작','MotionKit'),('환경과 소품','NVIDIA SimReady   /   CC BY 4.0'),('음향과 효과','FoleyKit   /   PixelFx'),('오리지널 음악','OpenAI Sound'),('개발 도구','Unity   /   Codex'),('글꼴','나눔고딕   /   네이버'),('플레이해 주셔서 감사합니다','EXTRACT ONE')]
filters=[]
for i,(a,b) in enumerate(credits):
 for k,text in enumerate((a,b)):
  filters.append(f"drawtext=fontfile=Game/Assets/Resources/NanumGothic-Bold.ttf:text='{text}':fontsize={30 if not k else 22}:fontcolor={'0xe7c497' if not k else '0xf2f1ed'}:x=(w-text_w)/2:y={730+i*276+55*k}-57*t")
call('-f','lavfi','-i','color=c=0x070b10:s=1280x720:r=24:d=60','-vf',','.join(filters)+',fade=out:st=58:d=2','-threads','4','-c:v','libx264','-crf','17','-preset','veryfast',tmp/'credits50.mp4')
join(6,arr+['credits50'])
