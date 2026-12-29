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

# P0: complementary contact, approach and terrain channels.
for key,source,seed,duration in [
 ('guardWood','game.shield_block',17,.48),('cutBody','game.punch_hit',23,.30),
 ('cutHeavy','game.heavy_axe_swing',22,.43),('twig','nature.twig_snap',2,.40),
 ('ground','game.land',4,.42),('air','game.dash',6,.43),
 ('stepB','nature.steps_gravel',33,.22),('chime','game.ricochet',3,.18),
 ('cloth','nature.leaves_rustle',66,.31),('collapse','game.armor_fall',21,.68)]:
 a=f.render(source,seed=seed)[:int(f.SR*duration)]
 n=min(len(a),int(f.SR*.055))
 a[-n:]*=np.linspace(1,0,n).reshape([n]+[1]*(a.ndim-1))
 assert np.max(abs(a))>.005,key
 f.save(a,'Game/Assets/Resources/'+key+'.wav')
 print(key,round(float(np.max(abs(a))),3))
