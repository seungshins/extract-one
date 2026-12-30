from rail54 import *
closed=cv2.resize(read('ArtSource/Closed54.png')[57:667,:2170],(1280,360),interpolation=cv2.INTER_AREA)
cap=cv2.VideoCapture('.deps/final8.mp4')
cap.set(1,24)
surge=cap.read()[1][180:540]
def ease(t):
 t=np.clip(t,0,1)
 return t*t*(3-2*t)
def gates():
 y,x=np.mgrid[:360,:1280].astype('float32')
 foam=np.zeros_like(x)
 cv2.fillPoly(foam,[np.int32([(314,215),(422,210),(700,195),(847,178),(732,239),(670,279),(577,306),(457,267),(444,237)])],1)
 foam=cv2.GaussianBlur(foam,(23,23),5)
 for i in range(120):
  plate=closed.copy()
  alpha=foam*(1-ease((i-48)/67))
  for j,(a,b,top,bottom) in enumerate([(288,385,106,203),(439,513,110,198),(556,615,113,190),(650,694,116,184)]):
   phase=ease((i-6-j*5)/62)
   rise=round((bottom-top)*.74*(1-phase))
   lip=bottom-rise
   plate[top:lip,a:b]=closed[top+rise:bottom,a:b]
   if j==0 and rise:plate[top:lip,a:316]=closed[top+rise:bottom,315:343]
   if rise:
    plate[lip:bottom,a:b]=[34,28,26]
    plate[lip:lip+2,a:b]=[89,86,84]
   width=b-a
   d=(y-lip)/max(1.,bottom+38-lip)
   u=(x-a)/width-.33*d*d
   flow=np.clip(np.minimum(u,1-u)*18,0,1)*np.clip(d*16,0,1)*np.clip((1-d)*6,0,1)
   alpha=np.maximum(alpha,flow*(1-ease((phase-.65)/.35)))
  # Keep the foreground platform and spectators out of the moving water.
  alpha[195:235,286:317]=0
  alpha[232:,:444]=0
  water=cv2.remap(surge,x+2*np.sin(y*.13-i*.45),y-6*np.sin(y*.07-i*.65+x*.04),cv2.INTER_LINEAR)
  alpha=alpha.astype("float32")
  base=cv2.blendLinear(plate,water,1-alpha,alpha)
  yield cv2.copyMakeBorder(base,180,180,0,0,cv2.BORDER_CONSTANT)
render('gates54.mp4',gates())
