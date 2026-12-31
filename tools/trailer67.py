"""Cut original silent story masters with 60 Hz Unity gameplay and synchronized Foley."""
from pathlib import Path
import subprocess as sp, imageio_ffmpeg, numpy as np,wave,sys
from concurrent.futures import ThreadPoolExecutor
ff=imageio_ffmpeg.get_ffmpeg_exe()
tmp=Path(".deps");d=tmp/"Film67";res=Path("Game/Assets/Resources")
def run(*args):
 sp.run([ff,"-y","-loglevel","error",*map(str,args)],check=True)
# End time, master or Unity scene, source in point in seconds.
edits=[(1.85,"act0cut0",.55),(4.45,"move51_1_2",.75),(6.1,"act0cut7",.65),
 (9.55,"spill56",.7),(11.65,"move51_1_13",1),(13.95,"act0cut14",.5),(17.3,"move51_6_6",.57),
 (19.8,0,.26),(22.45,1,.31),(24.3,"rail54",1.8),(26.85,6,.08),(29.55,10,.37),
 (31.35,8,1.2),(34.5,9,.25),(37.75,3,.04),(39.55,"weld54",1.4),
 (41.8,11,.12),(43,"up55",2.6),(44.65,13,.86),(46.45,4,.12),
 (48.5,"bridge55",.6),(50.65,"move51_6_7",1.55),(52.48,12,.21),
 (54.18,"move51_7_0",.42),(60,"act1cut2",.28)]
def cut(i):
 end,src,ss=edits[i];start=edits[i-1][0] if i else 0
 n=round(end*60)-round(start*60)
 inp=["-framerate","60","-start_number",round(ss*60),"-i",d/f"{src}_%03d.jpg"] if isinstance(src,int) else ["-ss",ss,"-i",tmp/f"{src}.mp4"]
 filt="fps=60,setsar=1,format=yuv420p"
 if isinstance(src,str):
  filt+=",scale=1920:1080:flags=lanczos,drawbox=y=0:h=96:w=iw:c=black:t=fill,drawbox=y=984:h=96:w=iw:c=black:t=fill"
 if i==0:filt+=",fade=in:d=0.42"
 if i==6:filt+=",fade=out:st=3.05:d=0.27"
 if i==len(edits)-2:filt+=",fade=out:st=1.42:d=0.23"
 if i==len(edits)-1:
  filt+=",eq=brightness=-0.14:saturation=0.36:contrast=0.88,fade=in:d=0.5,fade=out:st=2:d=2.3,tpad=stop_mode=clone:stop_duration=2"
 run("-threads",3,*inp,"-vf",filt,"-frames:v",n,"-an","-c:v","libx264","-threads",4,"-preset","veryfast","-crf",15,"-video_track_timescale",60000,d/f"cut{i}.mp4")
def video():
 with ThreadPoolExecutor(3) as pool:list(pool.map(cut,range(len(edits))))
 (d/"order.txt").write_text("".join(f"file cut{i}.mp4"+chr(10) for i in range(len(edits))))
 run("-f","concat","-safe",0,"-i",d/"order.txt","-c","copy",d/"base.mp4")
def mix():
 rate=48000
 def read(p):
  return np.frombuffer(sp.check_output([ff,"-loglevel","error","-i",str(p),"-ar","48000","-ac","2","-f","f32le","-"]),"<f4").reshape(-1,2)
 music=read(res/"Coda50.wav")[60*rate:120*rate]
 t=np.arange(len(music))/rate
 out=music*np.interp(t,[0,6,8,14,16.65,17.45,22,27,36,45,48,48.6,53.45,54,57.7,59.97],[.74,.74,.33,.33,.41,1.18,1.04,1.15,1.07,.96,1,.29,.32,1.05,1.05,0])[:,None]
 def place(at,p,gain,ss=0,duration=4,peak=False):
  a=read(res/(p+".wav"))[round(ss*rate):round((ss+duration)*rate)]
  if peak:a=a/max(.001,np.max(abs(a)))
  k=round(at*rate);a=a[:len(out)-k].copy()
  f=min(len(a)//2,1800);a[-f:]*=np.linspace(1,0,f)[:,None]
  a[:64]*=np.linspace(0,1,64)[:,None]
  out[k:k+len(a)]+=a*gain
 for offset,id,ss,length in [(.12,0,10,4.48),(4.54,0,60,5),(9.64,0,70,4.75),(13.92,5,30,3.55),(48.94,0,85,5)]:
  place(offset,"EpisodeVoice"+str(id),.63,ss,length,True)
 for at,name,g in [(4.32,"CoreHum",.14),(6.12,"SalvoBoom",.22),(9.5,"Relay",.07),(17.28,"BladeHeavy",.44),(22.36,"train_horn",.17),(38,"Lathe",.19),(42,"Hoist",.13),(48.35,"CoreHum",.16),(53.97,"SalvoBoom",.52),(54,"WaveBreak",.27)]:
  place(at,name,g,peak=True)
 for i,(end,src,ss) in enumerate(edits):
  if isinstance(src,str):continue
  start=edits[i-1][0]
  for row in (d/f"{src}.txt").read_text().splitlines():
   f,id,g=row.split();at=start+int(f)/60-ss
   if at<start or at>=end or id in ("raiderCall","foeStep","chime"):continue
   id=dict(sword_swing="BladeQuick",cutHeavy="BladeHeavy",steps_leaves="boot1",stepB="boot2",aimLatch="forgeClick").get(id,id)
   if (res/(id+".wav")).exists():place(at,id,float(g)*(.39 if start<48 else .22),duration=.84,peak=True)
 out=.85*np.tanh(out*1.25)
 with wave.open(str(d/"sound.wav"),"wb") as w:
  w.setparams((2,2,rate,0,"NONE","not compressed"));w.writeframes((out*32767).astype("<i2").tobytes())
if __name__=="__main__":
 if "mix" in sys.argv:mix()
 if "video" in sys.argv:video()

def finish():
 import shutil
 fonts=d/"fonts";fonts.mkdir(exist_ok=True)
 shutil.copy(res/"NanumGothic-Bold.ttf",fonts)
 sub="""[Script Info]
ScriptType: v4.00+
PlayResX: 1920
PlayResY: 1080
[V4+ Styles]
Format: Name, Fontname, Fontsize, PrimaryColour, SecondaryColour, OutlineColour, BackColour, Bold, Italic, Underline, StrikeOut, ScaleX, ScaleY, Spacing, Angle, BorderStyle, Outline, Shadow, Alignment, MarginL, MarginR, MarginV, Encoding
Style: Main,NanumGothic,43,&H00F3F5F5,&H00FFFFFF,&H00101010,&H80000000,-1,0,0,0,100,100,0,0,1,2,0,2,30,30,27,1
[Events]
Format: Layer, Start, End, Style, Name, MarginL, MarginR, MarginV, Effect, Text
"""
 for a,b,line in [(.38,2.2,"인공지능이 발표된 날,"),(2.21,4.44,"난 누구보다 크게 박수를 쳤다."),(4.65,6.22,"폭우가 쏟아진 밤,"),(6.23,9.55,"AI는 상층을 지키려고 빗물을 하층으로 돌렸다."),(9.8,11.5,"상층 보호를 위해"),(11.5,13.94,"방수문 개방을 거부합니다."),(14.14,15.72,"방류부터 멈춰."),(15.73,17.29,"밑에 사람들이 있다고."),(49.08,51.24,"저 위에 그놈이 있다."),(51.45,54.05,"내가 직접 끝내겠어.")]:
  sub+=f"Dialogue: 0,0:00:{a:05.2f},0:00:{b:05.2f},Main,,0,0,0,,{line}\n"
 (d/"sub.ass").write_text(sub,encoding="utf8")
 run("-i","media/Seoul.png","-i","media/Floodline.png","-filter_complex","[0]scale=1920:1080:flags=lanczos[bg];[1]scale=948:-2:flags=lanczos[mark];[bg][mark]overlay=456:385:format=rgb","-frames:v",1,"media/Title.png")
 run("-i",d/"base.mp4","-loop","1","-framerate",60,"-i","media/Title.png","-i",d/"sound.wav","-filter_complex",f"[0:v]ass={d.as_posix()}/sub.ass:fontsdir={fonts.as_posix()}[film];[film][1:v]overlay=enable='gte(t,54.18)',fade=out:st=59.13:d=0.84[v]","-map","[v]","-map","2:a","-c:v","h264_nvenc","-preset","p5","-cq",16,"-b:v",0,"-pix_fmt","yuv420p","-c:a","aac","-b:a","320k","-movflags","+faststart","-t",60,"media/Floodline-Trailer.mp4")
if __name__=="__main__" and "finish" in sys.argv:finish()
