"""Original vector props and tileable procedural water, steam and ironwork."""
import numpy as np
import cv2, resvg_py
from pathlib import Path
root=Path("Game/Assets/Resources")
rng=np.random.default_rng(64)
def art(name,w,h,body,vertical=True):
    gradients=""
    for key,palette in zip("sgw",["202329 888989 444951 1c2027 65605d","533821 f0c47a b58142 613c20 bd9057","311b17 89432a 552d1f 2b1713 642815"]):
        stops="".join(f'<stop offset="{i/4}" stop-color="#{c}"/>' for i,c in enumerate(palette.split()))
        gradients+=f'<linearGradient id="{key}" x2="{int(not vertical)}" y2="{int(vertical)}">{stops}</linearGradient>'
    svg=f'<svg xmlns="http://www.w3.org/2000/svg" width="{w*3}" height="{h*3}" viewBox="0 0 {w} {h}"><defs>{gradients}</defs><g stroke="#151719" stroke-width="1" fill="url(#s)">{body}</g></svg>'
    (root/(name+".png")).write_bytes(resvg_py.svg_to_bytes(svg_string=svg))
def rect(x,y,w,h,k="s",r=1):
    return f'<rect x="{x}" y="{y}" width="{w}" height="{h}" rx="{r}" fill="url(#{k})"/>'
art("BrassSix",210,112,
    '<path d="M13 19L24 9L36 24H104V53L55 55L37 107L4 101Q20 69 21 46Z"/><path fill="url(#w)" d="M30 51L51 57L34 104L7 99Z"/><path fill="none" stroke-width="4" d="M47 54Q78 89 85 49M66 49Q60 60 70 64"/>'+
    rect(87,20,121,24)+rect(95,13,109,7)+rect(192,9,9,6)+rect(91,39,88,8,"g")+rect(39,16,55,40,"g",7)+
    "".join(rect(43,i,48,9,"s",3)+rect(52,i+1,33,6,"s",3) for i in (18,31,44))+
    '<circle cx="29" cy="39" r="5" fill="url(#g)"/><circle cx="29" cy="75" r="4" fill="url(#g)"/>')
art("MistCan",82,120,rect(9,22,57,93,"s",10)+rect(20,9,35,17,"g")+rect(15,6,52,8)+rect(63,9,9,63)+rect(8,30,59,6,"g")+rect(8,99,59,7,"g")+rect(9,47,57,40)+
    '<circle cx="15" cy="18" r="12" stroke="#c8ad75" fill="none" stroke-width="3"/><path stroke="#f4edcd" fill="none" stroke-width="3" d="M22 62q10 -6 17 0t15 0M22 69q10 -6 17 0t15 0M22 76q10 -6 17 0t15 0"/>',False)
art("TurbineFan",100,100,'<circle cx="50" cy="50" r="49" fill="#1a1715"/>'+"".join(f'<path transform="rotate({i*45} 50 50)" d="M50 50Q26 33 37 9L60 6Z" fill="url(#g)"/>' for i in range(8))+'<circle cx="50" cy="50" r="13" fill="url(#s)"/>')
y,x=np.indices((512,512))
def noise():
    return sum(cv2.resize(rng.normal(size=(i,i)),(512,512),interpolation=cv2.INTER_CUBIC)/i**.43 for i in (6,14,36,88,200))
def save(name,rgb,a):
    img=np.dstack([rgb[...,::-1],a]).clip(0,255).astype(np.uint8)
    cv2.imwrite(str(root/(name+".png")),img)
n=noise()
save("SmokeRoll",159+54*n[:,:,None]+np.array([2,4,9]),255*np.clip((1-((x%256-128)**2+(y%256-128)**2)/14500),0,1)**1.5*(1+n*.52))
t=x*np.pi/256
wave=sum(np.sin(t*i+y*k+np.cos(y*.16+i)*2) for i,k in [(6,.31),(13,.46),(4,.17),(21,.72)])
save("CreekWater",np.array([35,63,62])+(wave*6+np.maximum(0,wave-2)**2*26)[:,:,None],x*0+255)
deck=np.array([98,83,64])+(n*18+noise()[::6].repeat(6,0)[:512]*12)[:,:,None]
deck[x%64<4]=28
deck[x%64==5]+=40
for j in [15,473]:
    deck[j:j+22]=[46,41,36]
    deck[j+2:j+5]=[151,129,86]
    deck[j+6:j+18][((x[:12]+y[:12])%64)<30]=[157,108,42]
    deck[(x%64-32)**2+(y-j-11)**2<24]=[29,26,25]
save("CreekDeck",deck,x*0+255)

art("Press64",94,110,rect(10,4,17,102)+rect(5,99,83,10)+rect(9,2,73,14)+rect(43,13,24,9,"g")+
    '<path fill="url(#s)" d="M29 66H92L74 77H69L62 92L78 94V99H34V94L48 92L41 77H28Z"/>'+rect(37,62,36,5,"g"))
art("Ram64",34,54,rect(11,1,12,39)+rect(4,31,26,15,"g")+rect(1,43,32,10))
art("Freight64",82,84,rect(1,1,80,82)+rect(6,6,70,75)+
    '<path fill="#171717" d="M8 8H74V81H8Z"/>'+rect(15,57,25,24,"w")+rect(41,62,29,19,"w")+rect(43,41,21,21,"g"))
art("Shutter64",66,8,rect(0,0,66,8))

art("ReloadKit",90,56,rect(4,3,22,49,"s",3)+rect(4,2,22,6,"g")+rect(8,11,4,35)+rect(17,11,4,35)+rect(2,49,26,6)+rect(39,8,12,34,"g")+rect(37,39,16,4,"g")+'<path fill="url(#w)" d="M39 8L45 1L51 8Z"/>'+rect(64,4,22,49)+rect(67,1,16,8,"g")+'<rect x="70" y="12" width="10" height="29" fill="#62e7fa"/>',False)
