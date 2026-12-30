"""Edit private Sound performance masters by line, preserve quiet releases."""
import numpy as np, wave
from pathlib import Path
assets=Path("Game/Assets/Resources")
def take(name):
    with wave.open(".deps/"+name+".wav") as f:
        assert f.getparams()[:3]==(2,2,48000)
        return np.frombuffer(f.readframes(f.getnframes()),"<i2").reshape(-1,2).mean(1)/32768
lead=take("Take470")
edges=[0,4,8,12,16,20.52,24,28,32,37,41,47,51,56,61,65,71,76,81,85.5,91.5,96,101.5,106,111.3,115.6,121,126,131]
other={2:("Sunny47",0,4),11:("Take473",0,5),20:("Take472",0,5),21:("Take472",5,10),30:("Take473",5,10),32:("Ai47",0,4)}
cuts={}
for i in range(34):
    if i in other:
        n,a,b=other[i];cuts[i]=take(n)[a*48000:b*48000]
    else:
        a,b=edges.pop(0),edges[0];cuts[i]=lead[round(a*48000):round(b*48000)]
for i,a,b in [(0,0,4),(13,4,8),(25,8,13),(33,13,16)]:
    cuts[i]=take("Lead47")[a*48000:b*48000]
n=0
for z in range(6):
    dst=[]
    for d in ([4]*9+[5]*4+[4] if z==0 else [5]*4):
        x=cuts[n];n+=1
        ids=np.flatnonzero(np.abs(x)>.011)
        x=x[max(0,ids[0]-5800):ids[-1]+8200].copy()
        gain=.105/max(.012,np.sqrt(np.mean(x*x)))
        x=np.tanh(x*gain*.94)*.90
        x[:800]*=np.linspace(0,1,800);x[-1600:]*=np.linspace(1,0,1600)
        pad=d*48000-len(x)
        if pad<6000:
            import subprocess,imageio_ffmpeg
            speed=len(x)/(d*48000-9200)
            print("retime",n,speed)
            x=np.frombuffer(subprocess.check_output([imageio_ffmpeg.get_ffmpeg_exe(),"-v","error","-f","f32le","-ar","48000","-ac","1","-i","-","-af",f"atempo={speed}","-f","f32le","-"],input=x.astype("<f4").tobytes()),"<f4")
            pad=d*48000-len(x)
            assert pad>=0,(n,pad)
        front=min(pad//2,16500)
        dst.append(np.pad(x,(front,pad-front)))
    with wave.open(str(assets/f"EpisodeVoice{z}.wav"),"wb") as f:
        f.setparams((1,2,48000,0,"NONE","not compressed"))
        f.writeframes((np.concatenate(dst)*32767).astype("<i2").tobytes())
