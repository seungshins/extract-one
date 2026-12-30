from pathlib import Path
import cv2,numpy as np,subprocess as sp,imageio_ffmpeg
cv2.setNumThreads(2)
ff=imageio_ffmpeg.get_ffmpeg_exe()
root=Path('.deps')
def read(f):return cv2.imdecode(np.fromfile(f,np.uint8),1)
def render(target,frames):
 with sp.Popen([ff,'-v','error','-y','-f','rawvideo','-s','1280x720','-pix_fmt','bgr24','-r','24','-i','-','-vf','format=yuv420p,fade=in:d=0.13,fade=out:st=4.84:d=0.16','-threads','3','-c:v','libx264','-preset','veryfast','-crf','13',root/target],stdin=sp.PIPE) as p:
  for frame in frames:p.stdin.write(frame.tobytes())
  p.stdin.close()
  assert p.wait()==0
def stabilize():
 base=root/'Motion53_3_2'
 inp=root/'fixedRail'
 out=root/'railMotion'
 for d in (inp,out):d.mkdir(exist_ok=True)
 ref=read(base/'input/000.png')
 for i in range(23):
  img=read(base/f'input/{i:03}.png')
  xy=[]
  for x,y,w,h in [(50,60,90,70),(395,485,120,120),(696,50,150,100)]:
   m=cv2.matchTemplate(img[y-45:y+h+45,x-45:x+w+45],ref[y:y+h,x:x+w],cv2.TM_CCOEFF_NORMED)
   xy.append(cv2.minMaxLoc(m)[3])
  dx,dy=np.median(xy,axis=0)-45
  a=cv2.warpAffine(img,np.float32([[1,0,-dx],[0,1,-dy]]),(1280,720),borderMode=cv2.BORDER_REFLECT)
  cv2.imencode('.png',a)[1].tofile(inp/f'{i:03}.png')
 exe=next((root/'interp').glob('*/rife-ncnn-vulkan.exe')).resolve()
 sp.run([exe,'-m',exe.parent/'rife-v4.6','-i',inp,'-o',out,'-n','126','-j','1:1:1'],check=True,stderr=sp.PIPE)
 render('rail54.mp4',(read(f) for f in sorted(out.glob('*.png'))[:120]))
def exchange():
 base=root/'Motion51_3_7'
 anchor=read(base/'input/000.png')
 mask=np.zeros((720,1280),np.uint8)
 cv2.fillPoly(mask,[np.int32([(367,334),(945,330),(1035,400),(1279,365),(1279,615),(1010,610),(800,580),(780,719),(313,719),(352,480)])],255)
 alpha=cv2.GaussianBlur(mask,(41,41),9).astype('float32')/255
 for t in range(120):
  im=read(base/f'output/{1+round(t*44/119):08}.png')
  yield cv2.blendLinear(anchor,im,1-alpha,alpha)
if __name__=='__main__':
 stabilize()
 render('exchange54.mp4',exchange())
