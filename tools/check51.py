"""Offline quality gates for delivery files, no playback to system devices."""
import imageio_ffmpeg,subprocess as sp,re,sys
from pathlib import Path
ff=imageio_ffmpeg.get_ffmpeg_exe()
root=Path('.deps/Story55')
for i,d in enumerate([90,40,40,40,40,40,120,410]):
 f=root/(f'ACT-0{i+1}.mp4' if i<6 else 'Ending.mp4' if i==6 else 'ExtractOne-Story55.mp4')
 cmd=[ff,'-hide_banner','-i',str(f),'-vn','-af','ebur128=peak=true','-f','null','-']
 s=sp.run(cmd,capture_output=True,check=True).stderr.decode(errors='ignore')
 t=re.search('Duration: 00:(..):([0-9.]+)',s)
 peak=float(re.findall('Peak: +([0-9.-]+) dBFS',s)[-1])
 assert abs(int(t[1])*60+float(t[2])-d)<.1 and '60 fps' in s and peak<-0.9,(f,peak,t.groups())
 if i==7:assert re.findall(r'Chapter #0:(\d+):',s.split('Stream mapping:')[0])==list('0123456')
 print(f.name,d,peak)
movies=[Path('.deps')/line[5:] for i in range(1,8) for line in Path(f'.deps/movie51_{i}.txt').read_text().splitlines() if line.startswith('file move51_')]
print('Motion shots',len(movies))
for q in movies:
 data=sp.check_output([ff,'-v','error','-i',str(q),'-vf','scale=120:68,format=gray','-f','rawvideo','-'])
 assert len(data)==120*120*68,q
 assert len({data[t*8160:(t+1)*8160] for t in range(5,114)})>=20,q
