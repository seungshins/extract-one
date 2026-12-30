"""Check each outdoor level's static walking routes without teleporting."""
from collections import deque
from pathlib import Path
import re

source = (Path(__file__).resolve().parents[1]/'Game/Assets/Reservoir.cs').read_text('utf8')
base = re.search(r'reservoirWalls=\{(.*?)\};', source)[1]
rects = [tuple(map(int, v.split(','))) for v in re.findall(r'new\(([\d,]+)\)',base)]
assert len(rects)==12
yard = source.split('public void EnterYard()')[1].split('public Cache YardCache')[0]
east,west,relay = [tuple(map(int,v.split(','))) for v in re.findall(r'new\(([\d,]+)\)',source.split('V plantDoor=')[1].split(';')[0])]
for zone in range(6):
    walls = rects.copy()
    if zone:
        block = source.split('case %d:'%zone)[1].split('break;')[0]
        for v in re.findall(r'Place\(([\d,]+)\)',block):
            i,*box = map(int,v.split(','))
            walls[i]=box
    available = {(x,y) for x in range(60,1901,10) for y in range(140,866,10)
                 if not any(a-17<x<a+w+17 and b-12<y<b+h+12 for a,b,w,h in walls)}
    queue = deque([(150,460)])
    reached = set()
    while queue:
        x,y=queue.popleft()
        if (x,y) in reached or (x,y) not in available:
            continue
        reached.add((x,y))
        queue.extend(((x+10,y),(x-10,y),(x,y+10),(x,y-10)))
    points=[east,west,relay]
    caches = yard.split('return;')[0 if zone else 1]
    points.extend(tuple(map(int,v.split(','))) for v in re.findall(r'Scatter\(new V\(([\d,]+)\)',caches))
    assert len(points)==(8 if zone else 9)
    for a,b in points:
        assert any((x-a)**2+(y-b)**2<30**2 for x,y in reached),(zone+1,a,b)
    print('ACT',zone+1,len(points),'reachable')
