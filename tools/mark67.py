"""Draw a flood-stained condensed wordmark with a depth scale."""
from pathlib import Path
import random,math,resvg_py
rng=random.Random(2039)
glyph={
'F':(84,'M0 0H84V33H36V96H76V129H36V230H0Z'),
'L':(81,'M0 0H36V197H81V230H0Z'),
'O':(105,'M0 49Q0 -3 52 -3Q105 -3 105 49V181Q105 233 52 233Q0 233 0 181ZM36 46V184Q36 202 52 202Q69 202 69 184V46Q69 28 52 28Q36 28 36 46Z'),
'D':(106,'M0 0H50Q106 0 106 53V177Q106 230 50 230H0ZM36 32V198H49Q70 198 70 176V54Q70 32 49 32Z'),
'I':(36,'M0 0H36V230H0Z'),
'N':(110,'M0 230V0H35L78 132L76 0H110V230H77L32 95L34 230Z'),
'E':(85,'M0 0H85V33H36V95H77V127H36V197H85V230H0Z')}
x=0;word=""
for c in "FLOODLINE":
 w,d=glyph[c];word+=f'<path transform="translate({x} 0)" d="{d}"/>';x+=w+12
x-=12
def y(i):return 146-i*.019+1.2*math.sin(i*.044)+rng.uniform(-1.6,1.6)
edge=" ".join(f"L{i} {y(i):.1f}" for i in range(-40,x+42,2))
damage=""
for i in range(7900):
 a=rng.randrange(x);b=rng.randrange(236) if i<6100 else int(y(a)+rng.gauss(0,6))
 w=rng.choice([.4,.6,1,1,2,3]);h=rng.choice([.4,.6,1,2,3])
 damage+=f'M{a} {b}l{w} -0.5 -0.4 {h} -{w} 0.4Z'
for i in range(95):
 a=rng.randrange(x);b=int(y(a));h=rng.randrange(6,84)
 damage+=f'M{a} {b}l1 0 -1 {h}Z'
ticks="".join(f'<path d="M-13 {i}h{-16 if i%40==0 else -8}" stroke="#afa997" stroke-width="1.7"/>' for i in range(0,231,10))
svg=f"""<svg xmlns="http://www.w3.org/2000/svg" width="3360" height="1140" viewBox="-46 -35 992 337">
<defs><clipPath id="word" clip-rule="evenodd">{word}</clipPath>
<mask id="erosion"><rect x="-46" y="-20" width="992" height="280" fill="white"/><path d="{damage}" fill="black"/></mask>
<linearGradient id="wet" x2="0" y2="1"><stop stop-color="#607b7c"/><stop offset="1" stop-color="#99aca4"/></linearGradient></defs>
<g mask="url(#erosion)"><g clip-path="url(#word)"><path fill-rule="evenodd" fill="#e2dfd1" d="M0 -5H{x}V240H0Z"/>
<path d="M-40 146{edge}V243H-40Z" fill="url(#wet)"/><path d="M-40 146{edge}" stroke="#181d1b" stroke-width="4" fill="none"/>
</g>{ticks}<path d="M-40 146{edge}" stroke="#aa4931" stroke-width="1.7" fill="none"/>
<path d="M-38 140L-24 146L-38 152Z" fill="#da603c"/></g>
<text x="{x/2}" y="281" font-family="Arial" font-size="19" font-weight="bold" fill="#c4c6bc" text-anchor="middle" letter-spacing="12">EXTRACT ONE</text></svg>"""
Path("media/Floodline.svg").write_text(svg)
for path,width in [("media/Floodline.png",3360),(".deps/proof67.png",900)]:
 Path(path).write_bytes(resvg_py.svg_to_bytes(svg_string=svg,width=width))
