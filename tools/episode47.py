import imageio_ffmpeg as ff,subprocess as sp,sys,re,os
from pathlib import Path
ffmpeg=ff.get_ffmpeg_exe()
art=Path("Game/Assets/Resources")
out=Path("Game/Assets/StreamingAssets")
out.mkdir(exist_ok=True)
base=[ffmpeg,"-loglevel","error","-y"]
for z in map(int,sys.argv[1:]):
    frames=__import__('json').loads(Path('tools/cuts49.json').read_text())[z][1]
    lengths=[5]*len(frames)
    parts=[]
    for i,(f,d) in enumerate(zip(frames,lengths)):
        pic=art/(("Episode"+str(z)) if z else "Memory"+str(f//4))
        if f>=(4 if z else 16):pic=art/f"Cut49_{z}"
        if z==6:pic=art/("Dawn48" if f in [4,5] else "Memory2" if f==6 else "Cut49_6")
        temp=f".deps/act{z}cut{i}.mp4"
        parts.append(temp)
        filt=f"crop=trunc(iw/4)*2-14:trunc(ih/4)*2-12:iw/2*{f%2}+7:ih/2*{f%4//2}+6,scale=1280:720:flags=lanczos,setsar=1,format=yuv420p,tpad=stop_mode=clone:stop_duration={d},fade=in:d=0.14,fade=out:st={d-.16}:d=0.16"
        if z==6 and f in [4,5]:
            filt=f"crop=iw:trunc(ih/4)*2:0:ih/2*{f-4},scale=1280:360,pad=1280:720:0:180,"+"setsar"+filt.split("setsar")[1]
        sp.run(base+["-framerate","24","-i",str(pic)+".png","-vf",filt,"-frames:v",str(24*d),"-an","-c:v","libx264","-threads","5","-preset","veryfast","-crf","16",temp],check=True)
    listing=Path(f".deps/act{z}.txt")
    listing.write_text("".join("file "+Path(f).name+chr(10) for f in parts))
    sp.run(base+["-f","concat","-safe","0","-i",str(listing),"-c","copy","-movflags","+faststart",str(out/f"Act{z+1}.mp4")],check=True)
    print("Act",z+1,sum(lengths))
