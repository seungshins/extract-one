from pathlib import Path
import subprocess, imageio_ffmpeg
for i in range(7):
    subprocess.run([imageio_ffmpeg.get_ffmpeg_exe(),'-loglevel','error','-y','-ss',str(4*i),'-t','4','-i','.deps/Ai47.wav' if i==1 else '.deps/Control47.wav','-af','highpass=f=132,tremolo=f=83:d=0.62,aecho=0.85:0.86:21:0.18,equalizer=f=3200:t=q:w=1.2:g=2.5,acompressor=threshold=0.09:ratio=3:attack=12:release=125,loudnorm=I=-15:TP=-2:LRA=7','-ar','48000','-ac','1',f'Game/Assets/Resources/Overseer{i}.wav'],check=True)
