import subprocess as sp,imageio_ffmpeg
from pathlib import Path
folder=Path('.deps/Story56')
args=[]
filters=[]
pairs=''
n=0
import sys
for z,times in enumerate([[60],[],[],[35],[0,35],[],[10]] if "--lift" in sys.argv else [[10,20,50,60,65,75,80],[15,35],[10,15,25,35],[5,10,25,35],[0,15,20,25,30,35],[5,10,15,20,25,30,35],[0,5,10,30,35,40]],1):
 for t in times:
  args+=['-ss',str(t),'-t','5','-threads','1','-i',folder/('Ending.mp4' if z==7 else f'ACT-0{z}.mp4')]
  filters.extend([f'[{n}:v]setpts=PTS-STARTPTS[v{n}]',f'[{n}:a]asetpts=PTS-STARTPTS,afade=in:d=0.03,afade=out:st=4.94:d=0.06[a{n}]'])
  pairs+=f'[v{n}][a{n}]'
  n+=1
filters.append(pairs+f'concat=n={n}:v=1:a=1[v][a]')
sp.run([imageio_ffmpeg.get_ffmpeg_exe(),'-v','error','-y',*args,'-filter_complex',';'.join(filters),'-map','[v]','-map','[a]','-threads','4','-preset','veryfast','-crf','14','-r','60','-c:a','aac','-b:a','320k',folder/('Lift56.mp4' if '--lift' in sys.argv else 'Motion56.mp4')],check=True)
