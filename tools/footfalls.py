"""Layer existing CC0 FoleyKit gravel and leaves with a boot impact for directional mono cues."""
import numpy as np
import wave
from pathlib import Path
root=Path("Game/Assets/Resources")
def read(name):
    with wave.open(str(root/(name+".wav"))) as f:
        assert f.getsampwidth()==3 and f.getframerate()==44100
        a=np.frombuffer(f.readframes(f.getnframes()),dtype=np.uint8).reshape(-1,f.getnchannels(),3).astype(float)
        x=(a@np.array([1,256,65536])+8388608)%16777216-8388608
        x=x.mean(axis=1)/8388608
        print(name,round(np.std(x),4),round(abs(x).max(),4))
        return x/abs(x).max()
thud=read("ground")
for src,name in [("steps_leaves","foeLeaf"),("stepB","foeStep")]:
    x=read(src)[:len(thud)]
    t=np.arange(len(x))/44100
    y=np.tanh((x+thud[:len(x)]*.64)*2.3)*np.clip((t[-1]-t)/.048,0,1)*np.clip(t/.003,0,1)
    with wave.open(str(root/(name+".wav")),"wb") as f:
        f.setparams((1,2,44100,0,"NONE","not compressed"))
        f.writeframes((y*27500).astype("<i2").tobytes())
    print(name,round(np.std(y)*.84,4))

