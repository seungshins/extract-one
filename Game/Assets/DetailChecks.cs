using UnityEngine;
using System.Collections;
public partial class Floodline{
 IEnumerator DetailChecks(){
  void Assert(string name,bool ok){Debug.Log($"CHECK {name} "+(ok?"PASS":"FAIL"));}
  foreach(int mode in new[]{0,1,2}){
   ResetRun();r.index=mode==0?0:1;r.x=mode==2?580:r.C-138;
   if(mode==2)r.caches.Add(new Raid.Cache(r.x,true,0,1));
   int calls=0,feet=0;float warning=0;
   r.cue=(key,level)=>{
    if(key=="raiderCall"){calls++;warning=r.time;}
    if(key=="foeStep"||key=="foeLeaf")feet++;
    if(key=="raiderCall"||key=="foeStep"||key=="foeLeaf"||key=="chime"||key=="twig"||key=="sword_draw")
     Debug.Log($"CUE {mode} {r.time:F3} {key} {level:F2} {Direction(r.foe-r.x):F2}");
   };
   r.Tick(1f/60,new Raid.Keys{search=true});
   for(int i=0;i<360&&r.hp==100;i++)r.Tick(1f/60,new Raid.Keys{bag=true});
   Debug.Log($"WARNING {mode} start={warning:F2} hit={r.time:F2} lead={r.time-warning:F2} steps={feet}");
   Assert("threat-"+mode,calls==1&&feet>=3&&r.time-warning>2&&r.hp<100);
  }
  ResetRun();r.x=312;mouse=Marker(r.caches[0]).center;mouse=new Vector2(mouse.x/WorldSpan,Ground+(mouse.y-Ground)/WorldSpan);
  Assert("marker-click",PointedCache()==r.caches[0]&&Mathf.Abs(WorldPointer(mouse).x-r.x)>35);
  r.Tick(.016f,new Raid.Keys{attack=true});
  r.Tick(.016f,new Raid.Keys{block=true});
  Assert("swing-keeps-pose",r.swing>0&&r.link>.4f);
  ResetRun();r.gear.Add(8);OpenBag(true);ShowInside(r.gear.Find(8));
  r.active=new Raid.Cache(140,true,1,2){opened=true};r.Pick(0);
  DismissInventory();Assert("escape-all",!inventory&&!paused&&Inside==null&&r.active==null&&r.left==0);
  ResetRun();OpenBag(true);r.hp=65;
  var med=r.gear.Find(14);
  Interact(ItemRect(med).center,false,true,false,false);
  Interact(TurnButton.center,true,false,false,false);
  Interact(ItemRect(med).position+new Vector2(8,8),true,false,false,false);
  Assert("turn-without-use",med.turned&&r.usingItem==null&&inventory&&r.hp==65);
  if(show)yield return Shot(951);
  Interact(ActionRect(0).center,true,false,false,false);
  Assert("use-after-turn",r.usingItem==med&&!inventory);
  ResetRun();OpenBag(true);
  r.gear.Receive(4,false,Loadout.Zone.Pack,3,1,true);
  var drive=r.gear.Find(4);
  Interact(ItemRect(drive).center,false,true,false,false);
  Interact(TurnButton.center,true,false,false,false);
  Interact(PackRect.position+new Vector2(2.5f,1.5f)*Unit,true,false,false,false);
  Assert("pivot-at-edge",drive.x==1&&drive.W==3&&drive.y==1&&r.gear.Valid());
  if(show)yield return Shot(952);
  void Click(Vector2 pos){
   Interact(pos,true,false,false,false);
   Interact(pos,false,false,true,false);
  }
  {
   ResetRun();OpenBag(true);r.gear.Add(7);
   ShowInside(r.gear.items.FindLast(t=>t.id==7));
   r.active=new Raid.Cache(0,true,15,-1){opened=true};
   var pos=WorldRect(0).center;Click(pos);Click(pos);
   Assert("corpse-inner",Inside?.Find(15)!=null&&r.active.Empty);
   if(Inside?.Find(15)!=null){pos=ItemRect(Inside.Find(15)).center;Click(pos);Click(pos);}
   Assert("corpse-back",!r.active.Empty&&Inside?.Find(15)==null);
   OpenBag(false);
   ResetRun();OpenBag(true);r.gear.items.Clear();r.gear.Add(7);ShowInside(r.gear.Find(7));
   Inside.Add(63);r.gear.Receive(67,false,Loadout.Zone.Rifle);
   var gun=r.gear.At(Loadout.Zone.Rifle);
   Interact(ItemRect(Inside.Find(63)).center,true,false,false,false);
   Interact(ShowWornDrop?WornPartDrop.center:ItemRect(gun).center,false,false,true,false);
   Assert("pack-drag-optic",Arsenal.Mod(gun.id,1)==1&&Inside.Find(63)==null);
   for(int n=1;n<=2;n++){
    var mob=new Raid(n){state=Raid.State.Chase,x=400,foe=510};
    mob.Tick(.016f,new Raid.Keys());
    Assert("mob-style-"+n,mob.state==Raid.State.Wind&&(n==1?mob.slam&&mob.t>1&&mob.ContactPower==44:mob.lunge&&mob.t<.8f&&mob.ContactPower==26));
   }
   for(int n=0;n<2;n++){
    var patient=new Raid(0);patient.gear.Add(15);
    if(n==1){patient.EnterYard();patient.entry=0;patient.watchers=System.Array.Empty<Raid.Watch>();}
    patient.bleed=true;var origin=patient.foot;
    for(int f=0;f<125;f++)patient.Tick(1f/60,new Raid.Keys{dir=1,run=true,aid=f==0});
    float walked=n==0?patient.x-140:Vector2.Distance(origin,patient.foot);
    Assert("aid-walk-"+n,!patient.bleed&&patient.gear.Count(15)==0&&walked>5&&walked<186);
   }
   const string key="qa74.packs.";
   r=new Raid(0);r.Load(true,key);r.ResetProgress();r=new Raid(0);r.Load(true,key);
   OpenBag(true);r.stash[7]=2;r.stash[15]=2;LayoutVault();
   Assert("storage-distinct",sparePacks.Count==1);
   for(int n=0;n<2;n++){
    LayoutVault();Interact(bankRects[7].center,false,true,false,false);LayoutVault();
    pos=bankRects[15].center;Click(pos);Click(pos);
   }
   r.SaveHome();OpenBag(false);r=new Raid(0);r.Load(true,key);
   Assert("storage-reload",r.stash[7]==0&&r.stash[15]==0&&r.packed.Count==2&&r.packed.TrueForAll(a=>a.inner.Find(15)?.qty==1));
   r.ResetProgress();
   foreach(int facility in new[]{8,21,34})PlayerPrefs.SetInt(key+"facility."+facility,-1);
   r=new Raid(0);r.Load(true,key);r.energy=102;r.gear.Add(13);
   Assert("energy-water",r.MaxEnergy==130&&r.Use(r.gear.Find(13))&&r.energy==130);
   r.energy=119;r.SaveHome();r=new Raid(0);r.Load(true,key);
   Assert("energy-save",r.energy==119&&r.MaxEnergy==130);r.ResetProgress();
  }
  foreach(int id in new[]{12,67}){
   ResetRun();OpenBag(true);r.gear.Add(id);
   var item=r.gear.items.FindLast(x=>x.id==id&&x.zone<Loadout.Zone.Weapon);var center=ItemRect(item).center;
   Click(center);Interact(center,true,false,false,false);
   Assert("equip-down-"+id,r.gear.At(item.Info.slot)==item&&pendingGun<0);
   Interact(center,false,false,true,false);
   Assert("equip-up-"+id,r.gear.At(item.Info.slot)==item&&pendingGun<0);
  }
  ResetRun();OpenBag(true);r.hp=35;r.gear.Add(8);
  var bag=r.gear.Find(8);var pt=ItemRect(bag).center;
  Click(pt);Assert("single-bag-select",Inside==null&&selectedItem==bag);
  Click(pt+new Vector2(19,12));Assert("double-bag-open",Inside!=null);
  Inside.Add(14);med=Inside.Find(14);pt=ItemRect(med).center;
  Click(pt);Click(pt);
  Assert("double-inner-use",!inventory&&r.usingItem==med);
  for(int i=0;i<320;i++)r.Tick(.016f,default);
  Assert("inner-heal-once",r.hp==85&&bag.inner.Count(14)==0&&r.gear.Count(14)==1);
  ResetRun();OpenBag(true);r.energy=30;
  pt=ItemRect(r.gear.Find(13)).center;Click(pt);Click(pt);
  Assert("double-drink",!inventory&&r.energy==75&&r.gear.Count(13)==0);
  ResetRun();OpenBag(true);med=r.gear.Find(14);pt=ItemRect(med).center;
  Click(pt);Interact(pt,false,false,false,true,true);
  Assert("left-rotation",floating&&rot&&inverted&&!med.turned&&r.usingItem==null);
  Interact(pt,false,false,false,true,false);
  Assert("right-rotation",floating&&!rot&&!inverted&&r.gear.Valid());
  Click(pt);Assert("commit-floating",!floating&&r.gear.Valid());
  while(r.gear.Used()<r.gear.Capacity&&r.gear.Add(0)){}
  Click(pt);Interact(pt,false,false,false,true);
  Interact(new Vector2(500,40),true,false,false,false);
  Assert("full-floating",floating&&rot&&!med.turned&&r.gear.Used()==r.gear.Capacity);
  Interact(pt,false,true,false,false);
  Assert("cancel-floating",!floating&&grab==null&&!med.turned&&r.gear.Valid());
  foreach(int id in new[]{13,14,15}){
   ResetRun();OpenBag(true);if(r.gear.Find(id)==null)r.gear.Add(id);
   var item=r.gear.Find(id);pt=ItemRect(item).center;Click(pt);
   Interact(pt,false,false,false,true);
   Assert("rotate-consumable-"+id,floating&&rot!=item.turned&&r.usingItem==null);
   Interact(pt,false,true,false,false);
  }
  if(show){paused=true;inventory=false;yield return Shot(953);paused=false;}

  if(show){ResetRun();r.x=312;yield return Shot(900);OpenBag(true);depot=true;yield return Shot(901);}
  ResetRun();OpenBag(true);Interact(StationTab.center,true,false,false,false);
  Interact(Bench.center,true,false,false,false);
  Assert("bench-link",planning&&depot);
  foreach(int sign in new[]{1,-1}){
   ResetRun();r.x=620;r.cam=120;r.face=sign;r.state=Raid.State.Clear;r.index=3;
   for(int pass=0;pass<2;pass++){
    r.Tick(1f/60,new Raid.Keys{attack=true});
    Assert("stroke-"+sign+"-"+pass,r.rising==(pass==1));
    for(int i=1;i<=25;i++){
     if(show&&sign==1&&(i==4||i==8||i==10||i==15))yield return Shot(910+pass*20+i);
     r.Tick(1f/60,default);
    }
   }
  }
  var thrust=StrikePose(12,Vector2.zero,.16f,false);
  Assert("dagger-thrust",thrust.grip.x>55&&Mathf.Abs(thrust.angle-90)<6&&BladeLength(12)<BladeLength(20));
  Assert("great-grips",TwoHanded(11)&&TwoHanded(21)&&TwoHanded(22)&&!TwoHanded(12)&&!TwoHanded(20));
  if(show){
   ResetRun();r.x=800;r.cam=220;yield return Shot(992);
   r.cam+=96;yield return Shot(993);
  }
  if(show){ResetRun();gaitSheet=true;yield return Shot(990);gaitSheet=false;ResetRun();combatSheet=true;yield return Shot(991);combatSheet=false;}
  ResetRun();
 }
}
