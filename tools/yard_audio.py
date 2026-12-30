"""Extract One original mono transients, stdlib Python 3."""
import wave, math, random, array
from pathlib import Path
sr=48000
for j,(name,secs,low) in enumerate([("yardCrack",.86,115),("yardBurst",.56,146),("yardEnemy",.68,195),("yardHit",.34,85),("yardPing",.54,2600),("forgeClick",.26,1100)]):
    rng=random.Random(140+j)
    data=[]
    lp=slow=0.
    for i in range(int(sr*secs)):
        t=i/sr
        white=rng.uniform(-1,1)
        lp+=.38*(white-lp)
        slow+=.074*(lp-slow)
        def tone(hz,decay):
            return math.sin(math.tau*hz*t)*math.exp(-t*decay)
        if j<4:
            body=math.sin(math.tau*low*(.61*t+.013*(1-math.exp(-75*t))))*math.exp(-t*(24+j*3))
            y=body*.73+(white*.67+lp*1.9)*math.exp(-t*(62 if j<3 else 130))+slow*2.8*math.exp(-t*(7+j*2))
            if j<3:
                for delay,amp in ((.048,.38),(.126,.23),(.238,.09)):
                    if t>delay:y+=amp*lp*math.exp(-(t-delay)*26)
                if t>.074:y+=.22*(white+tone(1680,4))*math.exp(-(t-.074)*115)
            else:y+=tone(423,37)*.36
        else:
            y=.48*white*math.exp(-t*144)+tone(low,14)*.25+tone(low*1.43,24)*.24+tone(774,43)*.35
            if j==5 and t>.09:y+=(lp+tone(430,5))*math.exp(-(t-.09)*55)
        data.append(math.tanh(1.6*y)*min(1,i/10,(secs-t)*70))
    out=Path("Game/Assets/Resources")/(name+".wav")
    with wave.open(str(out),"wb") as w:
        w.setparams((1,2,sr,0,"NONE",""));w.writeframes(array.array('h',(int(y*28000) for y in data)).tobytes())
    print(name,round(max(map(abs,data)),2),round(math.sqrt(sum(y*y for y in data)/len(data)),3))
