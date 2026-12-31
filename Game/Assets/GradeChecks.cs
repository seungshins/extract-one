using UnityEngine;
using System.Collections;
using Z=Loadout.Zone;
public partial class Floodline{
 IEnumerator GradeChecks(){
  void Assert(string name,bool ok)=>Debug.Log($"CHECK {name} "+(ok?"PASS":"FAIL"));
  var key="qa.grid."+System.Guid.NewGuid().ToString("N")+".";
  Raid Reload(){var game=new Raid(0);game.Load(true,key);return game;}
  var test=Reload();test.tokens=20;test.dollars=125;
  Assert("base-eight",test.gear.Capacity==8&&test.gear.pouchSize==4&&test.gear.Add(4));
  Assert("locked-pouch",!test.gear.Receive(0,false,Z.Pouch,0,1)&&!test.gear.Receive(7,false,Z.Pouch));
  for(int size=5;size<=8;size++)Assert("upgrade-"+size,test.ExpandPouch()&&test.gear.pouchSize==size&&!test.gear.Receive(0,false,Z.Pouch,(size-4)%4,size==8?2:1,true,true));
  Assert("max-pouch",!test.ExpandPouch()&&test.tokens==0);
  test.gear.Receive(12,false,Z.Weapon);test.gear.Receive(7,false,Z.Back);
  test.gear.Receive(5,false,Z.Pouch,3,1);test.gear.Receive(5,false,Z.Pouch,3,1);
  test.gear.Sort();test.SaveHome();test=Reload();
  Assert("reload-pouch",test.gear.At(Z.Pouch,3,1)?.qty==2&&test.weapon==12&&test.gear.pouchSize==8);
  test.BeginRaid();test.hp=.001f;test.bleed=true;test.Tick(.02f,default);test=Reload();
  Assert("protected-loss",test.injured&&test.lost==650&&test.stash[5]==2&&test.stash[4]==0&&test.stash[7]==0&&test.weapon<0&&!test.CanEdit);
  if(show){ResetRun();home=true;r=test;yield return Shot(995);}
  for(int left=3;left>0;left--){
   Assert("intro-care-"+left,test.FreeCare==left&&test.Fee==0&&test.Recover(true)&&test.hp==100&&test.dollars==125&&!test.Recover(true));
   test=Reload();test.BeginRaid();test.hp=.001f;test.bleed=true;test.Tick(.02f,default);test=Reload();
  }
  test.dollars=65;
  Assert("paid-care",test.FreeCare==0&&test.Fee==40&&test.Recover(true)&&test.hp==100&&test.dollars==25&&!test.Recover(true));
  test=Reload();Assert("recover-reload",!test.injured&&test.stash[5]==2&&test.dollars==25);
  test.BeginRaid();test.hp=.001f;test.bleed=true;test.Tick(.02f,default);test=Reload();
  Assert("free-care",!test.Recover(true)&&test.Recover(false)&&Reload().hp==30);
  Raid.EraseTest(key);
  ResetRun();home=true;OpenBag(true);r.tokens=3;r.gear.Add(5);
  var chip=r.gear.Find(5);var start=ItemRect(chip).center;var end=PouchRect.position+new Vector2(15,15);
  Interact(start,true,false,false,false);Interact(end,false,false,false,false);Interact(end,false,false,true,false);
  Assert("drag-pouch",chip.zone==Z.Pouch);
  if(show)yield return Shot(994);
  Interact(ExpandRect.center,true,false,false,false);Assert("click-expand",r.gear.pouchSize==5&&r.tokens==1);
  ResetRun();
  foreach(int id in new[]{-1,12,26,27}){
   var duel=new Raid(0);
   if(id>=0)duel.gear.Receive(id,false,Z.Weapon);
   duel.Tick(.016f,new Raid.Keys{press=true,block=true});
   Assert("guard-"+id,duel.blocking==(id>=0)&&duel.guard>0&&duel.parryAttempts==1);
   duel.Tick(.016f,new Raid.Keys{evade=true});
   Assert("dodge-"+id,duel.step>0&&duel.energy==100-10-duel.DodgeCost);
   foreach(int gap in new[]{-1,1}){
    var trial=new Raid(0);
    if(id>=0)trial.gear.Receive(id,false,Z.Weapon);
    trial.foe=trial.x+trial.Reach+gap;trial.state=Raid.State.Rest;trial.t=trial.span=1;
    for(int f=0;f<Mathf.CeilToInt(trial.SwingDuration*.39f/.016f);f++)trial.Tick(.016f,new Raid.Keys{attack=f==0});
    Assert("reach-"+id+"-"+gap,trial.normalHits==(gap<0?1:0));
   }
  }
  var building=new Raid(1);
  Assert("plaza-space",building.Available(1,new Vector2(490,590))&&building.Available(1,new Vector2(780,590))&&!building.Available(1,new Vector2(640,590)));
  var duel64=new Raid(0){district=3};
  duel64.gear.Receive(30,false,Loadout.Zone.Weapon);
  for(int beat=0;beat<4;beat++){
   duel64.Tick(.016f,new Raid.Keys{attack=true});
   Assert("combo-"+beat,duel64.combo==beat&&duel64.Cleave==(beat==2)&&duel64.StrikeRange==228+(beat==2?57:0));
   for(int j=0;j<39;j++)duel64.Tick(.016f,default);
  }
  var lesson=new Raid(0){tutorialRun=true};
  bool incentive=lesson.counter>lesson.damage;
  lesson.index=1;
  Assert("lesson-counter",incentive&&lesson.counter==20);
  foreach(int hz in new[]{30,60,120}){
   var queue=new Raid(0){district=3};
   queue.gear.Receive(30,false,Z.Weapon);
   for(int f=0;f<hz;f++)queue.Tick(1f/hz,new Raid.Keys{attack=f==0||f==Mathf.RoundToInt(.45f*hz)});
   Assert("queued-great-"+hz,queue.combo==1&&queue.energy==58);
   var target=new Raid(0){district=3,x=140,foe=295,state=Raid.State.Rest,t=2,span=2,life=1000};
   target.gear.Receive(30,false,Loadout.Zone.Weapon);
   bool finisher=false;
   for(int f=0;f<hz*2;f++){
    target.Tick(1f/hz,new Raid.Keys{attack=f%Mathf.RoundToInt(hz*.65f)==0});
    if(target.Cleave&&target.normalHits>=3)finisher=true;
   }
   Debug.Log($"MELEE68 hz={hz} hits={target.normalHits} combo={target.combo} energy={target.energy} life={target.life}");
   Assert("contact-combo-"+hz,finisher);
  }
  var stab=new Raid(1);stab.gear.Receive(12,false,Loadout.Zone.Weapon);
  stab.Tick(.016f,new Raid.Keys{evade=true});
  for(int j=0;j<17;j++)stab.Tick(.016f,default);
  stab.Tick(.016f,new Raid.Keys{attack=true});
  Assert("dodge-thrust",stab.thrust&&stab.StrikeRange==181);
  var meds=new Raid(0);
  for(int i=0;i<6;i++)meds.gear.Add(15);
  Assert("bandage-cap",meds.gear.Find(15).qty==5&&meds.gear.Count(15)==6);
  meds.bleed=true;meds.Tick(.016f,new Raid.Keys{aid=true});
  for(int i=0;i<140;i++)meds.Tick(.016f,default);
  Assert("one-bandage",!meds.bleed&&meds.gear.Count(15)==5);
  meds.bleed=true;meds.Use(meds.gear.Find(15));
  for(int i=0;i<140;i++)meds.Tick(.016f,default);
  Assert("use-bandage",!meds.bleed&&meds.gear.Count(15)==4);
  meds.bleed=true;meds.Use(meds.gear.Find(15));
  meds.Tick(.016f,new Raid.Keys{dir=1});
  Assert("walk-bandage",meds.usingItem!=null&&meds.velocity>0);
  meds.Tick(.016f,new Raid.Keys{cancel=true});
  Assert("cancel-bandage",meds.bleed&&meds.gear.Count(15)==4);
  var water=new Raid(0);water.energy=10;water.gear.Receive(7,false,Z.Back);
  water.gear.Add(13);water.gear.Add(13);
  Assert("one-drink",water.Use(water.gear.Find(13))&&water.energy==55&&water.gear.Count(13)==1);
  var pack=new Loadout(false);
  pack.Receive(7,false,Z.Back);pack.Add(13);pack.Add(13);pack.Add(14);pack.Add(14);
  Assert("medical-limits",pack.Find(13).qty==2&&pack.Find(14).qty==1&&pack.Count(14)==2);
  int rares=0,bags=0,armed=0,empty=0;
  for(int seed=0;seed<600;seed++){
   var sim=new Raid(seed);sim.Load(false);
   if(sim.gear.items.Count==0&&sim.gear.Capacity==8)empty++;
   for(int i=0;i<3;i++){
    sim.state=Raid.State.Down;sim.t=0;sim.Tick(.016f,default);
   }
   foreach(var c in sim.caches)foreach(int item in c.items){
    if(item==8)bags++;
    if(item>=0&&Loadout.Book[item].Rank==2)rares++;
   }
  }
  Assert("forest-empty-600",empty==600);
  Assert("forest-blue-budget",rares<=230&&bags>=48);
  for(int z=0;z<6;z++){
   int missing=0,big=0,value=0,baseValue=0;
   for(int seed=0;seed<600;seed++){
    var map=new Raid(seed){district=z};map.Load(false);
    void Audit(){
     int count=0;
     foreach(var cache in map.caches)foreach(int item in cache.items){
      if(item<0)continue;
      if(Loadout.Book[item].slot==Z.Back)count++;
      if(item==40||item==41)big++;
      if(Loadout.Book[item].SaleOnly)value+=Loadout.Book[item].price;
     }
     if(count==0)missing++;
    }
    int previous=value;Audit();baseValue+=value-previous;
    {
     map.index=3;map.state=Raid.State.Clear;map.x=2500;
     map.ChooseRoad(2);
     if(!map.plant)missing++;Audit();
    }
   }
   Debug.Log($"TREASURE district={z} maps=1200 missing={missing} large={big} value={value} first={baseValue} second={value-baseValue}");
   Assert("pack-guarantee-"+z,missing==0&&value>0);
  }
  foreach(int id in new[]{38,39,40,41}){
   var bag=new Loadout(false);bag.Receive(id,false,Z.Back);
   Assert("pack-size-"+id,bag.Valid()&&bag.Capacity==8+new[]{12,18,24,30}[id-38]);
  }
  foreach(int hz in new[]{30,60,120})for(int seed=0;seed<6;seed++){
   var sim=new Raid(seed);sim.Load(false);
   for(int j=0;j<hz*15&&sim.index==0&&sim.hp>0;j++){
    float distance=sim.foe-sim.x;
    sim.Tick(1f/hz,new Raid.Keys{dir=distance>101?1:0,attack=sim.Live&&distance<=110});
   }
   if(sim.index!=1)continue;
   var body=sim.caches[3];
   for(int i=0;i<hz&&Mathf.Abs(body.pos-sim.x)>40;i++)sim.Tick(1f/hz,new Raid.Keys{dir=Mathf.Sign(body.pos-sim.x)});
   sim.Tick(1f/hz,new Raid.Keys{search=true,target=body});
   for(int i=0;i<hz*2&&!body.opened;i++)sim.Tick(1f/hz,default);
   if(sim.Pick(0)&&sim.weapon==12&&sim.hp>0)armed++;
  }
  Assert("punch-loot-equip-18",armed==18);
  Assert("embedded-korean",font==Resources.Load<Font>("NanumGothic-Bold")&&font.HasCharacter('폐')&&font.HasCharacter('역')&&font.HasCharacter('힣'));
  int[] blades={12,20,11,21,22},armor={10,23,9,24,25};
  int dmg=0,def=-1,counter=0;
  for(int i=0;i<5;i++){
   ResetRun();
   bool ok=(i==0||r.gear.Receive(blades[i],false,Z.Weapon)&&r.gear.Receive(armor[i],false,Z.Armor));
   Assert("grade-"+i,ok&&Loadout.Book[blades[i]].Rank==i&&Loadout.Book[armor[i]].Rank==i&&r.damage>dmg&&r.protection>def&&r.counter>counter);
   dmg=r.damage;def=r.protection;counter=r.counter;
  }
  for(int i=0;i<7;i++)Assert("voice-"+i,clips.TryGetValue("Overseer"+i,out var c)&&c.length>1&&c.length<5);
  foreach(int id in new[]{0,5}){
   var bag=new Loadout(false);
   for(int j=0;j<11;j++)bag.Add(id);
   var a=bag.items[0];
   Assert("stack-"+id,bag.Used()==2&&a.qty==10&&bag.Count(id)==11&&bag.Value==11*a.Info.price);
   bag.TakeOne(a);var b=bag.items[1];
   Assert("stack-preview-"+id,bag.Shift(b,bag,a.zone,a.x,a.y,false,true)&&a.qty==9&&bag.Count(id)==10);
   Assert("stack-merge-"+id,bag.Shift(b,bag,a.zone,a.x,a.y,false,false)&&a.qty==10&&bag.Used()==1);
   ResetRun();r.gear.Add(id);r.gear.Add(id);r.gear.Add(id);
   r.active=new Raid.Cache(r.x,true,-1,-1){opened=true};
   Assert("stack-deposit-"+id,r.Deposit(r.gear,r.gear.Find(id),0,0,false,false)&&r.gear.Count(id)==2);
   r.Cancel();Assert("stack-bank-"+id,r.ReturnToCamp(r.gear.Find(id))&&r.stash[id]==2&&r.total==2*a.Info.price);
  }
  ResetRun();int n=0;r.taunt=id=>n++;r.x=r.C-150;
  for(int j=0;j<40;j++)r.Tick(.016f,default);
  Assert("patrol-announce",n==1);
  ResetRun();r.gear.Receive(22,false,Z.Weapon);r.gear.Receive(24,false,Z.Armor);
  foreach(int id in new[]{1,2,3,19})r.gear.Add(id);
  OpenBag(true);r.active=new Raid.Cache(r.x,true,21,25){opened=true};mouse=WorldRect(1).center;
  yield return Shot(961);OpenBag(false);yield return Shot(962);ResetRun();
  home=true;yield return Shot(970);
  r.stash[0]=2;r.total=90;r.dollars=215;Visit(0);
  mouse=TradeTab(1).center;DepotClick();ArrangeStash();
  Interact(bankRects[0].center,true,false,false,false);
  Interact(Counter.center,false,false,true,false);
  Assert("trader-confirm",r.stash[0]==2&&salePending);
  Interact(SplitButton(3).center,true,false,false,false);Assert("trader-sale",r.stash[0]==1&&r.dollars==260);
  tradeLock=0;mouse=TradeTab(0).center;DepotClick();mouse=Pay.center;DepotClick();
  Assert("trader-buy",r.stash[14]==1&&r.dollars==260-r.Cost(14));
  yield return Shot(971);OpenBag(false);Visit(3);mouse=Dispatch.center;PlanClick();
  Assert("board-train",!home&&!inventory&&!r.AtCamp&&r.deployed);ResetRun();
 }
}
