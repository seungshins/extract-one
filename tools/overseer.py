"""Build original Korean PA barks from the approved 25 s stereo Sound master."""
import sys, wave
from pathlib import Path
import numpy as np
dest=Path("Game/Assets/Resources")
with wave.open(sys.argv[1]) as f:
    assert f.getparams()[:3]==(2,2,48000)
    x=np.frombuffer(f.readframes(f.getnframes()),"<i2").reshape(-1,2).mean(1)
def save(name,y,rate):
    with wave.open(str(name),"wb") as o:
        o.setparams((1,2,rate,0,"NONE","not compressed"))
        o.writeframes(np.clip(y*32767,-32766,32766).astype('<i2').tobytes())
for i,(a,b) in enumerate([(.19,3.6),(4.08,7.55),(8.13,11.55),(16.16,19.72),(20.12,24.8),(2.53,3.62),(9.68,11.5)]):
    v=x[round(a*48000):round(b*48000)]
    v=v/np.max(abs(v))
    t=np.arange(len(v))/48000
    y=v*(.89+.075*np.sin(t*2*np.pi*46))
    y+=.13*np.pad(v,(690,0))[:len(v)]+.06*np.pad(v,(1450,0))[:len(v)]
    y=np.tanh(y*1.46)*.86*np.clip(t/.008,0,1)*np.clip((t[-1]-t)/.055,0,1)
    save(dest/('Overseer%d.wav'%i),y,48000)
