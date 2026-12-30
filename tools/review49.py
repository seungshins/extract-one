"""Render separate Korean review episodes and a chapter-indexed compilation."""
from pathlib import Path
import re, subprocess, imageio_ffmpeg, json
def run(*args):
 subprocess.run([imageio_ffmpeg.get_ffmpeg_exe(),'-v','error','-y',*args],check=True)
a=Path('Game/Assets')
r=a/'Resources'
p=Path('.deps')
out=p/'Story56'
out.mkdir(exist_ok=True)
s=(a/'ArrivalFilm.cs').read_text('utf8')
lines=re.findall(r'^   "(.*?)",?$',s,re.M)
names=['침수림','구도심','환승선','자동 공단','상층','중심부','에필로그']
meta=';FFMETADATA1\n'
listing=''
t=0
def stamp(x):return f"00:{x//60:02}:{x%60:02}"
for j,(ids,frames) in enumerate(json.loads(Path('tools/cuts49.json').read_text())):
 d=len(ids)*5
 subs=[]
 for k in range(len(ids)):
  sub=lines.pop(0).replace('\\n','\n')
  subs.append(f"{k+1}\n{stamp(k*5)},080 --> {stamp(k*5+4)},920\n"+sub+'\n')
 if j==6:
  subs[:2]=[f"1\n00:00:00,080 --> 00:00:02,960\n{subs[0].splitlines()[2]}\n",
             "2\n00:00:03,000 --> 00:00:05,840\n“죄송합니다. 요청을 처리할 수 없습니다.”\n",
             subs[1].replace("05,080","05,880").replace("09,920","09,040"),
             "4\n00:00:09,080 --> 00:00:09,920\n“죄송합니…”\n"]
  subs=[str(q+1)+s[s.index('\n'):] for q,s in enumerate(subs)]
 f=out/f'Scene{j+1}.srt'
 f.write_text('\n'.join(subs),'utf8')
 vf=f"drawbox=x=0:y=0:w=iw:h=50:color=black:t=fill,drawbox=x=0:y=619:w=iw:h=101:color=black:t=fill,subtitles={f.as_posix()}:force_style='FontName=Malgun Gothic,Fontsize=14,Outline=0,MarginV=8',drawtext=fontfile='Game/Assets/Resources/NanumGothic-Bold.ttf':text='ACT 0{j+1}   {names[j]}':fontcolor=0xe4c68b:fontsize=21:x=34:y=14"
 vol="0.24"
 if j in (0,3,5):
  begin,end={0:(28,35),3:(34,40),5:(19,35)}[j]
  vol=f"'0.24-0.12*clip(min(t-{begin},{end}-t)*2,0,1)':eval=frame"
 if j==6:
  d=120
  vf=vf.replace("ACT 07   ","").replace(":t=fill",":t=fill:enable='lt(t,60)'")+":enable='lt(t,60)'"
  vol="'if(lt(t,60),0.39,0.64)':eval=frame"
 name='Ending.mp4' if j==6 else f'ACT-0{j+1}.mp4'
 run('-i',a/f'StreamingAssets/Act{j+1}.mp4','-i',r/f'EpisodeVoice{j}.wav','-stream_loop','-1','-i',r/('Coda50.wav' if j==6 else f'Battle{j}.wav' if j else 'Overture.wav'),'-filter_complex',f'[2:a]volume={vol},afade=out:st={d-1}:d=1[b];[1:a][b]amix=inputs=2:normalize=0:duration=longest,alimiter=limit=0.89:level=0[a]','-map','0:v','-map','[a]','-vf',vf,'-c:v','libx264','-threads','4','-preset','veryfast','-crf','13','-r','60','-c:a','aac','-ar','48000','-ac','2','-b:a','320k','-t',str(d),'-movflags','+faststart',out/name)
 listing+='file '+name+'\n'
 meta+=f'[CHAPTER]\nTIMEBASE=1/1000\nSTART={t*1000}\nEND={(t+d)*1000}\ntitle=ACT {j+1} {names[j]}\n'
 t+=d
assert not lines
(out/'chapters.txt').write_text(meta.replace('ACT 7 에필로그','에필로그'),'utf8')
(out/'list.txt').write_text(listing)
run('-f','concat','-safe','0','-i',out/'list.txt','-i',out/'chapters.txt','-map_metadata','1','-map_chapters','1','-c','copy','-movflags','+faststart',out/'ExtractOne-Story56.mp4')
