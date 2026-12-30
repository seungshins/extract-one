"""Build the dry directional raider call from the original Sound take."""
import wave, array, sys
with wave.open(sys.argv[1]) as src:
    assert (src.getframerate(),src.getnchannels(),src.getsampwidth())==(48000,2,2)
    raw=array.array('h',src.readframes(src.getnframes()))
mono=[(a+b)/2 for a,b in zip(raw[::2],raw[1::2])]
peak=max(map(abs,mono))
last=max(i for i,v in enumerate(mono) if abs(v)>peak*.02)
mono=mono[:last+2400]
with wave.open("Game/Assets/Resources/raiderCall.wav","wb") as out:
    out.setparams((1,2,48000,0,'NONE','not compressed'))
    out.writeframes(array.array('h',(int(v*26000/peak*min(1,i/96,(len(mono)-i)/1800)) for i,v in enumerate(mono))).tobytes())
print(len(mono)/48000)
