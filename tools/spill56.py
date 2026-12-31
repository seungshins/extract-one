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
    # Flow only inside the channels. Tower, concrete piers and rooftops stay fixed.
    basin=np.clip((y-416)/115,0,1)
    land=np.interp(np.arange(1280),[0,125,260,383,527,714,932,1062,1170,1279],
                   [410,444,498,538,591,655,639,548,460,391]).astype('float32')
    edge=np.clip((land-y)/19,0,1)
    rng=np.random.default_rng(62)
    noise=cv2.resize(rng.normal(size=(55,330)).astype('float32'),(1280,720),interpolation=cv2.INTER_CUBIC)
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
            # The first jet reaches the apron before spray spreads across the pool.
            h=y-468+lift*height*2
            fall=np.clip(h/(69+lift*height*2),0,1)
            front=468+1.35*max(0,t)**2
            center=c+d+(a+b-c-d)*lift*(1-fall)-25*fall**2
            spread=ease((t-6)/38)
            radius=(d-c)+(9+23*spread)*fall**2
            stream=np.clip((radius-np.abs(x-center)+noise*fall*3)/6,0,1)
            stream*=np.clip(h/3,0,1)*np.clip((front-y+noise*4)/12,0,1)*np.clip((550-y)/36,0,1)
            dist=np.sqrt(((x-c-d+25)*.74)**2+((y-517)*1.08)**2)
            reach=4.8*max(0,t-6)
            spray=np.clip((reach-dist+noise*6)/34,0,1)*np.clip((y-394+noise*7)/100,0,1)
            foam=np.maximum(foam,np.maximum(stream*ease(t/6),spray))
        foam*=edge
        # Advect foam highlights downward with two staggered parcels, softening each reset.
        water=np.zeros_like(flood,dtype='float32')
        for shift in [0,.5]:
            phase=(i/12+shift)%1
            delta=phase-.5
            dx=(20-6*noise)*delta
            dy=(42+noise*3)*(1-basin)*delta+basin*delta*10
            sample=cv2.remap(flood,x+dx,y-dy,cv2.INTER_LINEAR,borderMode=cv2.BORDER_REPLICATE)
            water+=sample*(1-abs(delta)*2)
        water=np.clip(water,0,255).astype('uint8')
        foam=foam.astype('float32')
        yield cv2.blendLinear(img,water,1-foam,foam)

if __name__=='__main__':
    render('spill56.mp4',release())
