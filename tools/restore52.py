from pathlib import Path
import shutil,subprocess
root=Path('.deps')
src=root/'srinput61'
dst=root/'srout'
for d in (src,dst):d.mkdir(exist_ok=True)
pending=[]
for f in root.glob('Motion5?_*/*.png'):
 if f.stem=='check':continue
 name=f.parent.name+'_'+f.name
 if not (dst/name).exists():
  shutil.copyfile(f,src/name)
  pending.append(name)
if not pending:raise SystemExit(0)
subprocess.run([str((root/'sr2/realesrgan-ncnn-vulkan.exe').resolve()),'-i','../srinput61','-o','../srout','-n','realesrgan-x4plus','-s','4','-j','1:1:1'],cwd=root/'sr2',stderr=subprocess.PIPE,check=True)
