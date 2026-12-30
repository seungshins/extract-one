"""Encode the captured six-act storyboard at 24 fps with the game soundtrack."""
import os
from pathlib import Path
import subprocess
import imageio_ffmpeg

ff = imageio_ffmpeg.get_ffmpeg_exe()
frames = Path(os.environ["TEMP"]) / "Extract One/Floodline/ExtractOneReel"
assets = Path("Game/Assets/Resources")
assert all((frames / f"{i:04}.jpg").stat().st_size > 10000 for i in range(1152))
cmd = [ff, "-loglevel", "error", "-y", "-framerate", "24", "-i", str(frames / "%04d.jpg")]
cues = ["twig", "sword_draw", "train_horn", "mace_hit", "chime", "yardPulse"]
for name in ["AfterRain"] + cues + [f"boot{i}" for i in range(4)]:
    cmd += ["-i", str(assets / (name + ".wav"))]
mix = ["[1:a]volume=1.5,afade=t=in:d=1,afade=t=out:st=46:d=2[s0]"]
for i in range(6):
    mix.append(f"[{i+2}:a]volume=0.43,adelay={8000*i+2500}:all=1[s{i+1}]")
for i in range(4):
    mix.append(f"[{i+8}:a]asplit=15" + "".join(f"[b{4*j+i}]" for j in range(15)))
for i in range(60):
    ms = 8000*(i//10)+3000+250*(i%10)
    mix.append(f"[b{i}]volume=0.12,adelay={ms}:all=1[s{i+7}]")
mix.append("".join(f"[s{i}]" for i in range(67))+"amix=inputs=67:normalize=0,alimiter=limit=0.92[a]")
cmd += ["-filter_complex", ";".join(mix), "-map", "0:v", "-map", "[a]", "-t", "48",
        "-c:v", "libx264", "-threads", "5", "-preset", "veryfast", "-crf", "17",
        "-pix_fmt", "yuv420p", "-c:a", "aac", "-b:a", "192k", "-movflags", "+faststart",
        ".deps/ExtractOne-ActPreview.mp4"]
subprocess.run(cmd, check=True)
