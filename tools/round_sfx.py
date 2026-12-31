"""Original metallic insertion foley. Run from repository root."""
import math, random, wave, struct
from pathlib import Path

for name, scale in [('RoundInsert', 1.0), ('ShellInsert', 0.72)]:
    rng = random.Random(183)
    samples = []
    last = 0
    for i in range(8160):
        t = i / 48000
        noise = rng.uniform(-1, 1)
        x = (noise-last)*0.035*math.exp(-38*t)
        last = noise
        for start, level, freq in [(0, .29, 2750), (.032/scale, .53, 920), (.042/scale, .24, 1970)]:
            u = t - start
            if u < 0:
                continue
            ring = sum(g*math.sin(math.tau*f*freq*scale*u)*math.exp(-u*d)
                       for f,g,d in [(1,.55,94),(1.71,.38,65),(3.09,.18,120),(.28,.75,135)])
            x += level*(ring+noise*.56*math.exp(-u*280))*min(1,u*4200)
        samples.append(x*min(1,(8160-i)/480))
    peak = max(map(abs,samples))
    with wave.open(str(Path('Game/Assets/Resources')/(name+'.wav')), 'wb') as out:
        out.setparams((1,2,48000,0,'NONE',''))
        out.writeframes(struct.pack('<8160h',*(int(s*26500/peak) for s in samples)))
