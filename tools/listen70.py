"""Offline 60-minute music bus stress pass. No speaker output."""
import imageio_ffmpeg as ff, subprocess as sp, numpy as np
from pathlib import Path
def samples(name):
 return np.frombuffer(sp.check_output([ff.get_ffmpeg_exe(),"-v","error","-i",str(Path("Game/Assets/Resources")/(name+".wav")),"-ar","48000","-ac","2","-f","f32le","-"]),"<f4").reshape(-1,2)
for name in ["AfterRain"]+["Battle"+str(i) for i in range(6)]:
 a=samples(name)
 peak=0; powers=[]; zeros=longest=0
 for t in range(600 if name=="AfterRain" else 500):
  start=t*48000%len(a)
  v=a[start:start+48000]
  if len(v)<48000:v=np.vstack([v,a[:48000-len(v)]])
  v=v*(.46 if name=="AfterRain" else .29 if t%30<20 else .39)
  peak=max(peak,float(abs(v).max()))
  powers.append(np.mean(v*v))
  zeros=zeros+1 if powers[-1]<1e-7 else 0
  longest=max(longest,zeros)
 print(name,"rms",round(10*np.log10(np.mean(powers)),2),"peak",round(peak,3),"quiet_s",longest,"loop_delta",round(float(abs(a[0]-a[-1]).max()),4))
 assert peak<1 and np.isfinite(powers).all()
