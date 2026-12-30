# Original non-musical game effects. Only NumPy and the standard library.
from pathlib import Path
import wave
import numpy as np
assets=Path('Game/Assets/Resources')
rng=np.random.default_rng(5701)
sr=48000

def noise(lo,hi):
    f=np.fft.rfftfreq(len(t),1/sr)
    freq=rng.standard_normal(len(f))+1j*rng.standard_normal(len(f))
    a=np.fft.irfft(freq*np.minimum(1,f/lo)**3/(1+(f/hi)**6))
    return a/a.std()

def save(name,sound,rms):
    sound=sound-np.mean(sound)
    sound*=rms/sound.std()
    sound*=min(1,.92/np.abs(sound).max())
    with wave.open(str(assets/(name+'.wav')),'wb') as out:
        out.setparams((1,2,sr,0,'NONE','NONE'))
        out.writeframes((sound*32767).astype('<i2').tobytes())
    print(name,round(sound.std(),3),round(np.abs(sound).max(),3),round(abs(sound[-1]-sound[0]),4))

t=np.arange(sr*16)/sr
phase=np.pi*t/8
gust=.6+.17*np.sin(phase*3)+.14*np.cos(phase*5)+.08*np.sin(phase*11)
save('SkyWind',gust*(noise(95,400)+.32*noise(490,1260))+.12*gust**3*noise(2000,5200),.084)
for name,base,pace,grain in [('Dynamo',59,27,320),('Clinic',220,5,1250),('Lathe',116,15,2100),('Relay',380,17,3000),('Hoist',73,7,690)]:
    motor=np.sin(phase*16*base+.3*np.sin(phase*5))+.45*np.sin(phase*32*base)
    work=(.5-.5*np.cos(phase*pace))**5
    bed=noise(70,320)+.18*noise(400,1900)
    if name=='Clinic':
        bed+=.35*np.sin(phase*16*915)*(.5+.5*np.cos(phase*15))**100
    if name=='Relay':
        bed+=.21*noise(650,2850)*(.5+.5*np.sin(phase*31))**18
    save(name,bed+(.1+.23*work)*motor+work*noise(grain*.6,grain)*(.25 if name=='Clinic' else .64),.062)

t=np.arange(sr*2)/sr
def decay(start,rate):
    u=np.maximum(0,t-start)
    return (1-np.exp(-u*460))*np.exp(-u*rate)
low=noise(42,138);air=noise(210,1420)
rumble=low*decay(.012,3.6)+air*.52*decay(0,7)+noise(1800,4900)*.68*decay(0,28)
rumble+=np.sin(2*np.pi*(39*t-4*np.exp(-t*28)))*decay(0,7)
for hit in (.13,.21,.36,.46,.61):
    rumble+=.13*noise(460,3680)*decay(hit,23)
save('SalvoBoom',np.tanh(1.3*rumble)*np.minimum(1,(2-t)*5),.146)
