import urllib.request as u,json,concurrent.futures as cf
from PIL import Image
def get(n):
 name,asset=n
 data=json.load(u.urlopen('https://huggingface.co/api/datasets/nvidia/simready-assets/tree/main/'+asset+'?recursive=true'))
 path=next(i['path'] for i in data if i['path'].endswith('_transparent.png'))
 base='https://huggingface.co/datasets/nvidia/simready-assets/resolve/main/'
 dest='Game/Assets/Resources/'+name+'.png'
 u.urlretrieve(base+path,dest)
 u.urlretrieve(base+asset+'/.metadata/LICENSE.txt','Notices/'+name+'.txt')
 im=Image.open(dest);print(name,im.size,im.getbbox(),path,flush=True)
with cf.ThreadPoolExecutor(4) as pool:list(pool.map(get,[('gen','crate_black_a14'),('crate','crate_gray_a08'),('gate','barrier_fence_metal_a02'),('box','container_orange_c04')]))

