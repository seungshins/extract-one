import imageio_ffmpeg as ff,subprocess as sp,sys,re,os
from pathlib import Path
ffmpeg=ff.get_ffmpeg_exe()
art=Path("Game/Assets/Resources")
out=Path("Game/Assets/StreamingAssets")
out.mkdir(exist_ok=True)
base=[ffmpeg,"-loglevel","error","-y"]
for z in map(int,sys.argv[1:]):
    frames=[0,1,2,12,13,14,15,3,4,5,6,7,8,9,10,11] if not z else list(range(4))
    lengths=[4,4,4,2,2,2,2,4,4,4,4,5,5,5,5,4] if not z else [5]*4
    parts=[]
    for i,(f,d) in enumerate(zip(frames,lengths)):
        pic=art/(("Episode"+str(z)) if z else "Memory"+str(f//4))
        temp=f".deps/act{z}cut{i}.mp4"
        parts.append(temp)
        filt=f"crop=trunc(iw/4)*2-14:trunc(ih/4)*2-12:iw/2*{f%2}+7:ih/2*{f%4//2}+6,scale=1280:720:flags=lanczos,setsar=1,format=yuv420p,tpad=stop_mode=clone:stop_duration={d},fade=in:d=0.14,fade=out:st={d-.16}:d=0.16"
        sp.run(base+["-framerate","24","-i",str(pic)+".png","-vf",filt,"-frames:v",str(24*d),"-an","-c:v","libx264","-threads","5","-preset","veryfast","-crf","16",temp],check=True)
    listing=Path(f".deps/act{z}.txt")
    listing.write_text("".join("file "+Path(f).name+chr(10) for f in parts))
    sp.run(base+["-f","concat","-safe","0","-i",str(listing),"-c","copy","-movflags","+faststart",str(out/f"Act{z+1}.mp4")],check=True)
    print("Act",z+1,sum(lengths))
