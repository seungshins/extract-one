from pathlib import Path
import re, subprocess,imageio_ffmpeg
def run(*args):
 subprocess.run([imageio_ffmpeg.get_ffmpeg_exe(),'-v','error','-y',*args],check=True)
a=Path('Game/Assets')
r=a/'Resources'
p=Path('.deps')
s=(a/'ArrivalFilm.cs').read_text('utf8')
lines=re.findall(r'^   "(.*?)",?$',s,re.M)
assert len(lines)==34
t=0
subs=[]
def stamp(x):return f"00:{x//60:02}:{x%60:02}"
for i,(l,d) in enumerate(zip(lines,[4]*9+[5]*4+[4]+[5]*20)):
 subs.append(f"{i+1}\n{stamp(t)},080 --> {stamp(t+d-1)},920\n"+l.replace('\\n','\n')+'\n')
 t+=d
(p/'scene47.srt').write_text('\n'.join(subs),'utf8')
for j,d in enumerate([60]+[20]*5):
 run('-i',r/f'EpisodeVoice{j}.wav','-stream_loop','-1','-i',r/(f'Battle{j}.wav' if j else 'Overture.wav'),'-filter_complex',f'[1:a]volume=0.24,afade=out:st={d-1}:d=1[b];[0:a][b]amix=inputs=2:normalize=0:duration=first,alimiter=limit=0.95','-ar','44100','-ac','2','-t',str(d),p/f'mix47{j}.wav')
args=[]
for key,pattern in [('cuts','../Game/Assets/StreamingAssets/Act{}.mp4'),('voices','mix47{}.wav')]:
 f=p/(key+'47.txt')
 f.write_text(''.join("file '"+pattern.format(j+int(key=='cuts'))+"'\n" for j in range(6)))
 args.extend(['-f','concat','-safe','0','-i',f])
run(*args,'-vf',"drawbox=x=0:y=0:w=iw:h=50:color=black:t=fill,drawbox=x=0:y=619:w=iw:h=101:color=black:t=fill,subtitles=.deps/scene47.srt:force_style='FontName=Malgun Gothic,Fontsize=14,Outline=0,MarginV=8'",'-c:v','libx264','-preset','veryfast','-crf','17','-c:a','aac','-b:a','192k','-movflags','+faststart',p/'ExtractOne-Story47.mp4')
run('-ss','66','-i',p/'ExtractOne-Story47.mp4','-frames:v','1',p/'shot47.jpg')
