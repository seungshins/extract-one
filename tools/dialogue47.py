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
import subprocess,imageio_ffmpeg
raw=take("Intro48")
for i in range(14):
    if i in (2,11):continue
    a=i*5+max(0,i-9)
    cuts[i]=raw[a*48000:(a+(6 if 9<=i<=12 else 5))*48000]
loss=take("Loss48")
for k,i in enumerate([8,None,10,12,15,14,16,17,34,35]):
    if i!=None:cuts[i]=loss[k*240000:(k+1)*240000]
cuts[14],cuts[15]=np.split(take("Ticket48"),2)
cuts[20],cuts[21]=np.split(take("Tech48"),[int(4.8*48000)])
import json
order=[a for a,b in json.loads(Path('tools/cuts49.json').read_text())]
order.append(["c6"]+order[2][1:])
for k,name in zip("scyw",["Story49","Code49","City49","Win49"]):
    audio=take(name)
    for i,x in enumerate(np.split(audio,len(audio)//240000)):cuts[k+str(i)]=x
office=take("Office49")
for i,a,b in [(1,4.74,9.8),(2,9.8,14.65),(4,20.9,27)]:cuts["o"+str(i)]=office[round(48000*a):round(48000*b)]
cuts[30],cuts[32]=np.split(take("Director49"),2)
firm=take("Firm52")
cuts["s22"],cuts[33]=firm[:264000],take("Pace53")[:192000]
choice=take("Choice50")
for k,(a,b) in enumerate([(2.39,5.3),(5.3,10.55),(10.55,15.84),(15.84,21.1),(21.1,26.44),(26.44,32)]):
    cuts['h'+str(k)]=choice[round(48000*a):round(48000*b)]
# Keep the clearest diction for 프로그램 and 인공지능 across the pickup.
close=take("Opening51c")
cuts["o1"]=close[int(10.6*48000):int(15.75*48000)]
cuts["o2"]=close[int(15.75*48000):]
station=take("Station52")
end=take("End51b")
above=take("Above51")
for j,k in enumerate(order[1]):
    cuts[k]=station[j*264000:(j+1)*264000]
def span51(track,a,b):return track[round(48000*a):round(48000*b)]

for k,j in zip(["w0","w1","w2","h0"],[0,1,5,4]):
    cuts[k]=span51(end,5.5*j+.15,5.5*j+5.4)
cuts[13]=span51(above,11,16.2)
cuts["h1"]=span51(above,16.2,21.65)
revision=take("Rev53")
cuts["s8"]=revision[:264000]
cuts["s9"]=revision[264000:528000]
cuts["h1"]=revision[528000:792000]
last=take("Last53")
cuts["w5"]=last[:264000]
cuts["h5"]=last[264000:528000]
water=take("Water52")
for j,k in enumerate(order[4]):cuts[k]=water[j*264000:(j+1)*264000]
def synthetic(x):
    # Fixed harmonic carrier with speech envelopes and unvoiced consonant band.
    N=1536
    win=np.hanning(N)
    a=np.pad(x,N)
    out=np.zeros_like(a)
    bins=np.fft.rfftfreq(N,1/48000)
    t=np.arange(len(a))/48000
    carrier=sum(np.sin(2*np.pi*f*t+.37*i*i) for i in range(1,58) for f in (i*94,i*141))
    for i in range(0,len(a)-N,N//4):
        spec=np.fft.rfft(a[i:i+N]*win)
        env=np.sqrt(np.convolve(abs(spec)**2,np.hanning(11)/5,'same'))
        c=np.fft.rfft(carrier[i:i+N]*win)
        v=c*env/np.maximum(np.sqrt(np.convolve(abs(c)**2,np.ones(11)/11,'same')),1)
        out[i:i+N]+=win*np.fft.irfft(v*.91+spec*np.where(bins>3300,.67,.095))
    y=out[N:-N]
    return y*min(np.linalg.norm(x)/max(np.linalg.norm(y),1e-6),.89/max(abs(y)))
for z,sequence in enumerate(order):
    dst=[]
    for key in sequence:
        d=5
        x=cuts[key];n=key+1 if isinstance(key,int) else -1
        ids=np.flatnonzero(np.abs(x)>.011)
        x=x[max(0,ids[0]-5800):ids[-1]+8200].copy()
        gain=.105/max(.012,np.sqrt(np.mean(x*x)))
        x=np.tanh(x*gain*.94)*.90
        x[:800]*=np.linspace(0,1,800);x[-1600:]*=np.linspace(1,0,1600)
        if n-1 not in (11,20,21,30,32):
            eq="highpass=f=114,equalizer=f=220:t=q:w=1.2:g=-3.6,equalizer=f=520:t=q:w=1:g=-1.7,equalizer=f=2900:t=q:w=1.25:g=-1.8,highshelf=f=6400:g=-2.4"
            if n==3:eq="highpass=f=115,equalizer=f=350:t=q:w=1:g=-2.8,highshelf=f=4900:g=-3.4"
            if n==3:eq+=",volume=-3dB,equalizer=f=3200:t=q:w=1:g=-1.5"
            x=np.frombuffer(subprocess.check_output([imageio_ffmpeg.get_ffmpeg_exe(),"-v","error","-f","f32le","-ar","48000","-ac","1","-i","-","-af",eq,"-f","f32le","-"],input=x.astype("<f4").tobytes()),"<f4")
        if n not in (12,31,33):
            # Reduce the close mic effect with quiet short early reflections and smooth low-level mouth noise.

            x=x.astype(float)
            env=np.sqrt(np.maximum(0,np.convolve(x*x,np.ones(480)/480,mode="same")))
            x*=.52+.48*np.minimum(1,env/.009)

            room=np.convolve(x,np.ones(7)/7,mode='same')
            for lag,amt in [(553,.078),(903,-.054),(1453,.034),(2063,.019)]:
                x[lag:]+=room[:-lag]*amt
            x*=.92
        if n in (12,31,33):
            # Central dispatch. Keep consonants dry above a modulated metallic double.
            x=synthetic(x)
        if n==34:x*=1+.22*np.clip(np.linspace(-1,2,len(x)),0,1)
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
    if z==6:
        # Offline Korean legacy system prompt. Keep a gap for the narrator.
        with wave.open(".deps/Error53.wav") as prompt:
            raw=np.frombuffer(prompt.readframes(prompt.getnframes()),"<i2").astype(float)/32768
            hz=prompt.getframerate()
        raw=np.r_[raw[int(.08*hz):int(1.07*hz)],raw[int(1.76*hz):int(3.83*hz)]]
        line=synthetic(np.interp(np.linspace(0,len(raw)-1,round(2.84*48000)),np.arange(len(raw)),raw))
        line*=.073/np.sqrt(np.mean(line**2))
        dst[1]=np.roll(dst[1],round(.54*48000))
        head=np.concatenate(dst[:2])
        for start,length in [(3.,2.84),(9.08,.65)]:
            part=line[:round(length*48000)].copy()
            part[-500:]*=np.linspace(1,0,500)
            j=round(start*48000)
            head[j:j+len(part)]+=part
        # Three short answering taps in the pause before the final two lines.
        t=np.arange(10560)/48000
        for k,pos in enumerate((4.05,4.33,4.61)):
            tap=sum(np.sin(2*np.pi*t*f*(1+.006*k))*a*np.exp(-t*decay) for f,a,decay in [(205,.075,39),(573,.053,31),(1304,.029,28),(2758,.014,59)])
            i=round(pos*48000)
            dst[9][i:i+len(t)]+=tap
        dst[:2]=np.split(np.clip(head,-.96,.96),2)
    with wave.open(str(assets/("Bypass49.wav" if z==7 else f"EpisodeVoice{z}.wav")),"wb") as f:
        f.setparams((1,2,48000,0,"NONE","not compressed"))
        f.writeframes((np.concatenate(dst)*32767).astype("<i2").tobytes())
