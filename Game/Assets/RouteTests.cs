using UnityEngine;
using System;

public partial class Floodline {
 // Inputs begin at the actual spawn; no teleports, HP changes or granted materials.
 void RouteTest(int seed,int hz){
  var key="qa.grid."+Guid.NewGuid().ToString("N")+".";
  var walk=new Raid(seed,true);walk.Load(true,key);
  var dt=1f/hz;
  void Tick(Raid.Keys input=default)=>walk.Tick(dt,input);
  void Must(bool ok,string where){
   if(!ok)throw new InvalidOperationException($"{where} x={walk.x} hp={walk.hp} index={walk.index} phase={walk.state}");
  }
  void Walk(float to){
   for(int i=0;i<5*hz&&Mathf.Abs(to-walk.x)>11&&!walk.Live;i++)Tick(new Raid.Keys{dir=Mathf.Sign(to-walk.x)});
   for(int i=0;i<hz/6;i++)Tick();
   Must(Mathf.Abs(walk.x-to)<25||walk.Live&&Mathf.Abs(walk.C-to)<50,"walk");
  }
  void Take(int place,int which,bool equip=false){
   if(walk.active==null){
    Tick(new Raid.Keys{search=true});for(int i=0;i<3*hz&&walk.left>0;i++)Tick();
   }
   Must(walk.active!=null&&walk.active==walk.caches[place]&&walk.active.opened,"open");
   if(equip)Must(walk.Pick(which,Loadout.Zone.Back),"wear");
   else Tick(new Raid.Keys{pick=which+1});
   for(int i=0;i<hz*2&&walk.left>0;i++)Tick();
   Must(walk.caches[place].items[which]<0,"take");
  }
  try{
   for(int i=0;i<3;i++){
    float c=walk.cover[i];
    Walk(c-38);
    for(int frame=0;frame<12*hz&&walk.index==i;frame++){
     bool deflect=walk.state==Raid.State.Wind&&walk.t<.14f&&walk.guard<=0;
     Tick(new Raid.Keys{block=deflect,press=deflect,attack=walk.state==Raid.State.Open});
    }
    Must(walk.index==i+1,"fight");
    Walk(c-138);
    if(i==1)Take(i,1,true);
    else{Take(i,0);if(i==2)Take(i,1);}
    if(walk.active!=null)Tick(new Raid.Keys{search=true});
   }
   Must(walk.gear.Capacity==28&&walk.gear.Valid(),"larger pack");
   Walk(2310);Tick(new Raid.Keys{search=true});
   for(int i=0;i<2*hz;i++)Tick();
   Must(walk.inspected,"inspect");
   Walk(2500);if(seed<6)walk.ChooseRoad(3);
   if(seed>=6){
    int value=walk.cash;float hp=walk.hp;
    walk.ChooseRoad(2);
    Must(walk.plant&&walk.inspected&&!walk.AtCamp&&walk.hp==hp&&walk.cash==value&&walk.tokens==0,"transition");
    for(int i=0;i<3;i++){
     float c=walk.cover[i];Walk(c-38);
     for(int frame=0;frame<15*hz&&walk.index==i;frame++){
      bool deflect=walk.state==Raid.State.Wind&&walk.t<.14f&&walk.guard<=0;
      Tick(new Raid.Keys{block=deflect,press=deflect,attack=walk.state==Raid.State.Open});
     }
     Must(walk.index==i+1,"plant-fight");
     if(seed==9)break;
     Walk(c-138);
     if(i==2)Take(i,0);
     if(walk.active!=null)Tick(new Raid.Keys{search=true});
    }
    if(seed==9)Walk(65);else Walk(2500);
   }
   for(int i=0;i<4*hz;i++)Tick();
   if(seed>=6)Must(walk.tokens==(seed==9?3:7)&&walk.jobs==(seed==9?0:1)&&walk.stash[5]==(seed==9?0:1),"bonus");
   Must(walk.won&&walk.report&&walk.stash[0]==2&&walk.stash[2]==1&&walk.stash[8]==1,"extract");
   var camp=new Raid(seed);camp.Load(true,key);
   Must(camp.tokens==walk.tokens&&camp.jobs==walk.jobs,"saved-bonus");
   Must(camp.Deliver(0)&&camp.Deliver(0)&&camp.Deliver(2)&&camp.RestorePower(),"repair");
   Must(camp.Withdraw(8,Loadout.Zone.Back)&&camp.gear.Capacity==28,"reequip");
   Debug.Log($"CHECK route-{seed}-{hz} PASS");
  }catch(Exception err){Debug.Log($"CHECK route-{seed}-{hz} FAIL {err.Message}");}
  finally{Raid.EraseTest(key);}
 }
}
