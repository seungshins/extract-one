from pathlib import Path
import zipfile,plistlib,struct,subprocess,shutil
out=Path('.deps')
win=Path('Build-v12p12')
app=Path('Mac-v12p12/Floodline.app')
exe=app/'Contents/MacOS/Floodline'
data=exe.read_bytes()
assert data[:8]==bytes.fromhex('cafebabe00000002')
assert {struct.unpack_from('>I',data,i)[0] for i in (8,28)}=={0x1000007,0x100000c}
assert plistlib.loads((app/'Contents/Info.plist').read_bytes())['CFBundleExecutable']==exe.name
with zipfile.ZipFile('ExtractOne-v0.12.12-Mac.zip','w',zipfile.ZIP_DEFLATED) as z:
 for p in app.rglob('*'):
  if not p.is_file():continue
  info=zipfile.ZipInfo.from_file(p,p.relative_to(app.parent))
  info.create_system=3
  info.external_attr=(0o100755 if p==exe or p.suffix=='.dylib' else 0o100644)<<16
  z.writestr(info,p.read_bytes(),zipfile.ZIP_DEFLATED)
 for name in ('PLAY.txt','BASE.txt','REGION.txt',*(p.as_posix() for p in Path('Notices').glob('*.txt'))):z.write(win/name,name)
with zipfile.ZipFile('ExtractOne-v0.12.12-Mac.zip') as z:
 assert not z.testzip() and z.getinfo('Floodline.app/Contents/MacOS/Floodline').external_attr>>16==0o100755
print('Universal app archive OK',flush=True)
src=out/'stage12p12'
shutil.copytree(win,src,dirs_exist_ok=True,ignore=shutil.ignore_patterns('raid*.png'))
def wix(tool,*args):
 subprocess.run([str(out/'wix'/(tool+'.exe')),*args,'-nologo'],check=True)
wix('heat','dir',str(src),'-cg','GameFiles','-dr','INSTALLDIR','-srd','-sfrag','-sreg','-scom','-gg','-var','var.Stage','-out','.deps/files.wxs')
wix('candle','-arch','x64','-dStage=.deps/stage12p12','-out','.deps\\','tools/game.wxs','.deps/files.wxs')
wix('light','-sval','-out','ExtractOne-v0.12.12-Windows.msi','.deps/game.wixobj','.deps/files.wixobj')
