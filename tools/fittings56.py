"""Render the six original inventory symbols with resvg-py."""
from pathlib import Path
import resvg_py
svg = """<svg xmlns="http://www.w3.org/2000/svg" width="2048" height="1536" viewBox="0 0 1024 768"><defs>"""
for name,colors in [('steel','161d28 738693 d1d5c9 485765 28333e 10141c 657483'),('gold','573420 e3b061 ffe6ac a56a33 512b13 b88242'),('glass','0b1724 32c9dc 095773 091c28'),('wood','846652 503730 392620 19161b')]:
    svg+=f'<linearGradient id="{name}" x2="0" y2="1">'+''.join(f'<stop offset="{i/(len(colors.split())-1)}" stop-color="#{c}"/>' for i,c in enumerate(colors.split()))+'</linearGradient>'
svg+='</defs>'
def box(x,y,w,h,c="steel",r=5):
    return f'<rect x="{x}" y="{y}" width="{w}" height="{h}" rx="{r}" fill="url(#{c})"/>'
def body(d,c="steel"):
    return f'<path d="{d}" fill-rule="evenodd" fill="url(#{c})"/>'
for n in range(6):
    svg+=f'<g transform="translate({512*(n%2)} {256*(n//2)})" stroke="#0b1018" stroke-width="4" stroke-linejoin="round">'
    if n<2:
        x=27+58*n
        svg+=box(x,95,68,66)+box(x+46,103,385-116*n,50)+box(x+55,80,72,96)
        for i in range(4):svg+=box(x+55+i*14,82,10,92)
        svg+=box(x+122,89,15,78,'gold')+box(390-128*n,86,90+60*n,84)
        for i in range(3+n*3):svg+=box(404-128*n+i*20,110,10,38,'wood')
        svg+=box(467-68*n,83,16,90,'gold')
    elif n==2:
        svg+=body('M145 177L160 120L277 112L295 36L344 44L352 181Z')+body('M284 112L302 42L326 48L318 111Z','glass')
        svg+=box(135,177,233,39)+box(168,152,127,16,'gold')+box(184,111,72,39)
    elif n==3:
        svg+=box(99,89,279,78)+box(29,67,110,122)+body('M325 92L410 53H474V203H410L325 164Z')
        svg+=box(216,43,69,52)+box(211,40,79,16,'gold')+box(214,92,74,72,'gold',36)+box(227,105,48,46,'glass',23)
        for x in [52,76,100,146,319,413,441]:svg+=box(x,61 if x<130 else 78,14,134 if x<130 else 100)
        svg+=box(456,54,24,148,'glass')
    else:
        svg+=box(295,58,177,56)+box(379,50,18,72,'gold')
        svg+=body('M53 34H319L350 108L118 213H53Z M119 92H259L119 161Z' if n==4 else 'M54 29H303L356 111L225 129L131 215H54Z')
        if n==5:svg+=body('M78 66H308L321 99L202 114L113 189H78Z','wood')
        svg+=box(35,22,49,206,'wood',11)+box(96,42,156,20,'gold')
        for x in [108,288]:svg+=box(x,73,17,17,'gold',8)
    svg+='</g>'
Path('Game/Assets/Resources/Fittings.png').write_bytes(resvg_py.svg_to_bytes(svg_string=svg+'</svg>'))
