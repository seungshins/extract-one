from lift55 import art,read,render,ease,shot,cv2,np

def release():
    base=cv2.resize(read(art/'gate56.png'),(1280,720),interpolation=cv2.INTER_AREA)
    flood=shot('act0cut12')
    y,x=np.indices(base.shape[:2],dtype='float32')
    # Rectify each trapezoid so steel slides in its own tracks.
    gates=[]
    for j,(a,b,c,d,top) in enumerate([(87,120,75,107,160),(142,178,128,166,154),(206,248,191,236,150),(275,311,259,307,145),(338,392,326,387,140),(424,480,415,480,134),(520,588,514,588,129)]):
        height=234-top
        v=(y*.5-top)/height
        u=(x*.5-a-(c-a)*v)/(b-a+(d-c-b+a)*v)
        part=(u>=0)&(u<=1)&(v>=0)&(v<=1)
        gates.append((j,a,b,c,d,top,height,u[part],v[part],part))
    for i in range(120):
        img=base.copy()
        foam=np.zeros_like(x)
        for j,a,b,c,d,top,height,u,v,part in gates:
            t=i-9-abs(j-3)*7
            lift=.8*ease(t/47)
            if lift<=0:continue
            q=v+lift
            src_x=2*(a+(c-a)*q+u*(b-a+(d-c-b+a)*q))
            panel=base[(2*(top+height*np.minimum(1,q))).astype(int),src_x.astype(int)]
            panel[q>1]=[36,27,23]
            img[part]=panel
            # Gravity accelerates the leading edge down to the spill basin.
            h=y-468+lift*height*2
            fall=np.maximum(h,0)/max(1,68+lift*height*2)
            width=d-c
            w=(x*.5-c+15*fall**2-(a-c)*lift)/(width+9*fall**2)
            stream=np.clip(np.minimum(w,1-w)*12,0,1)*np.clip(h*.24,0,1)*np.clip((1-fall)*7,0,1)
            impact=np.exp(-((x-(c+d-27))/(width*1.6))**2-((y-524)/24)**2)*ease((t-10)/16)
            foam=np.maximum(foam,np.maximum(stream,impact)*ease(t/10))
        # Keep rooftop silhouettes in front.
        foam*=np.clip((y*.0+432+.47*x-y)/12,0,1)*np.clip((1020-.45*x-y)/14,0,1)
        water=cv2.remap(flood,x+2*np.sin(.09*y-.4*i),y+5*np.sin(.04*x+.12*y-.94*i),cv2.INTER_LINEAR)
        foam=foam.astype('float32')
        yield cv2.blendLinear(img,water,1-foam,foam)

if __name__=='__main__':
    render('spill56.mp4',release())
