import foleykit as f
import numpy as np
for name in ['game.parry_ting','game.sword_clash','game.sword_draw','game.sword_swing','game.mace_hit','nature.bush_rustle','nature.forest_dawn','nature.steps_leaves','mecha.train_horn']:
 a=f.render(name,seed=41)
 if 'steps' in name:a=a[:int(f.SR*.24)]
 if 'rustle' in name:a=a[:int(f.SR*.6)]
 n=min(len(a),int(f.SR*.04))
 a[-n:]*=np.linspace(1,0,n).reshape([n]+[1]*(a.ndim-1))
 print(name,len(a)/f.SR,np.max(abs(a)))
 f.save(a,'Game/Assets/Resources/'+name.split('.')[1]+'.wav')
