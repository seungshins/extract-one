import subprocess, imageio_ffmpeg, uuid
from pathlib import Path
assets=Path("Game/Assets/Resources")
for name in ["Overture"]+["Battle"+str(i) for i in range(6)]:
    target=assets/(name+".wav")
    subprocess.run([imageio_ffmpeg.get_ffmpeg_exe(),"-v","error","-y","-i",".deps/"+name+".wav","-af","loudnorm=I=-17:TP=-2:LRA=12,afade=in:d=0.18,afade=out:st=59:d=1","-ar","48000",str(target)],check=True)
    meta=Path(str(target)+".meta")
    if not meta.exists():
        meta.write_text((assets/"AfterRain.wav.meta").read_text().replace("f58ddbebaa944ea895a6d9cd264d708d",uuid.uuid4().hex))
