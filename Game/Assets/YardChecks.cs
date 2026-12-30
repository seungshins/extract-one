using UnityEngine;
using System.Collections;
using V=UnityEngine.Vector2;
using Z=Loadout.Zone;
public partial class Floodline {
 IEnumerator YardChecks(){
  string prefix="qa.grid."+System.Guid.NewGuid()+".";
  void Assert(string name,bool ok)=>Debug.Log("CHECK yard-"+name+(ok?" PASS":" FAIL"));
  void Steps(int n,Raid.Keys k=default){for(int i=0;i<n;i++)r.Tick(1f/60,k);}
  void Reload(){r=new Raid(2);r.Load(true,prefix);}
  ResetRun();Reload();r.BeginRaid();r.state=Raid.State.Clear;r.index=3;r.x=2490;r.inspected=true;
  Steps(49,new Raid.Keys{enter=true});Assert("entry",r.outdoor&&!r.plant&&!r.won);
  if(!r.outdoor){Raid.EraseTest(prefix);yield break;}
  Steps(40);
  for(int m=0;m<Arsenal.Models;m++){
   int id=Arsenal.Gun(m);Assert("model-"+m,Loadout.Book[id].slot==Z.Rifle&&Arsenal.Cycle(id)>0&&Arsenal.Damage(id)>0&&Arsenal.Range(id)>0&&Arsenal.Mobility(id)>0);
  }
  Assert("center",V.Distance(r.YardScreen(r.foot-V.up*Raid.SightHeight),new V(640,360))<.001f);
  Assert("building",!r.ClearSpot(new V(410,200))&&r.RayStop(new V(200,210),V.right,550)==75);
  var pickup=r.sites[r.caches[0]];
  Assert("zoom-pick",r.YardCache(r.YardWorld(r.YardScreen(pickup)),1)==r.caches[0]);
  if(show){
   yield return Shot(1700);
   float hp=r.hp,energy=r.energy;r.hp=23;r.energy=42;yield return Shot(1710);r.hp=hp;r.energy=energy;
  }
  Steps(1,new Raid.Keys{search=true});Steps(76,new Raid.Keys{bag=true});
  Assert("pickup",r.Pick(0)&&r.GunId==67&&r.Pick(1)&&r.gear.Count(63)==1);r.Cancel();
  OpenBag(true);
  Interact(StationTab.center,true,false,false,false);Interact(PlanTab.center,true,false,false,false);
  Assert("field-bag",!BaseMenu&&!Wide&&!depot&&!planning&&chosenBank<0);
  if(show)yield return Shot(1701);
  OpenBag(false);
  if(show){
   var before=r.foot;var look=r.aim;
   r.foot=new V(459,453);r.aim=V.right;
   yield return Shot(1711);r.foot=before;r.aim=look;
  }
  Assert("wall",r.RayStop(new V(300,320),V.right,390)<43&&!r.ClearSpot(new V(385,330)));
  var enemy=r.watchers[0];V start=r.foot;
  for(int i=0;i<150&&enemy.hp>0;i++){
   Steps(1,new Raid.Keys{dir=1,vertical=i<28?-1:0,cursor=enemy.pos-V.up*Raid.SightHeight,block=true,attack=true});
   if(i==2&&show)yield return Shot(1702);
  }
  if(show){var at=r.foot;var look=r.aim;r.foot=new V(465,455);r.aim=new V(.67f,-.74f);r.shine=0;yield return Shot(1705);r.foot=at;r.aim=look;}
  Assert("strafe",r.rounds>=2&&enemy.hp<=0&&V.Distance(r.foot,start)>30);
  for(int i=0;i<300&&V.Distance(r.foot,Raid.boat)>35;i++){
   var d=(Raid.boat-r.foot).normalized;Steps(1,new Raid.Keys{dir=d.x,vertical=d.y});
  }
  Steps(136,new Raid.Keys{enter=true});
  Assert("extract",r.won&&r.stash[67]==1&&r.stash[63]==1&&r.tokens==3);
  Reload();home=true;
  Assert("withdraw",r.Withdraw(67,Z.Rifle)&&r.FitPart(1,1)&&r.GunId==70&&r.stash[63]==0);
  int t=r.tokens;
  Assert("reject",!r.Make(4)&&r.tokens==t&&!r.FitPart(0,1));
  r.powered=true;r.tokens=16;r.stash[0]=4;r.stash[6]=3;r.stash[16]=2;
  r.total=r.stash[0]*45+r.stash[6]*25+150;
  Assert("facility",r.Invest(3)&&!r.Invest(3));
  r.dollars=400;Assert("workshop",r.Install(3,Raid.Layout[2]));
  Assert("craft",r.Make(4)&&r.Make(6)&&r.stash[65]==1&&r.stash[67]==1&&r.FitPart(2,1)&&r.GunId==79);
  r.stash[67]++;r.stash[62]++;
  OpenMod(67,null);mouse=Supply(1).center;ModInput(true,false);mouse=Socket(1).center;ModInput(false,true);
  Assert("wrong-slot",modGun==67&&r.stash[62]==1);
  mouse=Supply(1).center;ModInput(true,false);mouse=Socket(0).center;ModInput(false,true);
  Assert("drop",modGun==69&&r.stash[67]==1&&r.stash[69]==1&&r.stash[62]==0&&r.GunId==79);
  ModInput(true,false);Assert("detach",modGun==67&&r.stash[67]==2&&r.stash[62]==1);
  modGun=-1;r.stash[67]--;r.stash[62]--;r.SaveHome();
  if(show){Visit(1);benchOpen=true;recipe=4;yield return Shot(1703);OpenMod(r.GunId,r.gear.At(Z.Rifle));yield return Shot(1706);modGun=-1;benchOpen=false;yield return Shot(1704);OpenBag(false);}
  Reload();Assert("save",r.GunId==79&&r.stash[67]==1&&r.FitPart(1,0)&&r.stash[63]==1&&r.FitPart(1,1));
  home=false;r.BeginRaid();r.state=Raid.State.Clear;r.index=3;r.x=2490;Steps(50,new Raid.Keys{enter=true});
  Assert("redeploy",r.outdoor&&r.GunId==79);
  r.foot=Raid.plantDoor;Steps(100,new Raid.Keys{enter=true});
  Assert("plant",r.plant&&!r.outdoor&&r.GunId==79&&r.index==0);
  r.state=Raid.State.Clear;r.index=3;r.x=2500;Steps(230);Reload();
  Assert("variants",r.stash[79]==1&&r.stash[67]==1&&r.Withdraw(79,Z.Rifle));
  r.BeginRaid();r.EnterYard();r.gear.Receive(61,false,Z.Pouch);r.hp=.001f;r.bleed=true;r.bleedLeft=10;Steps(2);
  Reload();Assert("loss",r.injured&&r.stash[61]==1&&r.GunId<0&&r.stash[79]==0&&r.stash[67]==1);
  Raid.EraseTest(prefix);
  foreach(int site in new[]{3,9,13,21,25,31})PlayerPrefs.SetInt(prefix+"facility."+site,-1);
  Reload();
  Assert("upgrades",r.ShotDamage(67)==42&&r.ShotCycle(67)<.39f&&r.ShotKick(67)<1.33f&&r.ShotRange(67)==943&&r.ShotSpread(67,true,false)<3.7f);
  r.EnterYard();r.gear.Receive(67,false,Z.Rifle);Steps(36);
  var target=r.watchers[0];target.pos=r.foot+V.right*170;target.hp=84;
  Steps(1,new Raid.Keys{attack=true,cursor=target.pos-V.up*Raid.SightHeight});
  Assert("in-flight",target.hp==84&&r.shots.Count==1&&Mathf.Approximately(r.cd,r.ShotCycle(67)));
  if(show){Steps(3);yield return Shot(1812);Steps(4);}else Steps(7);
  Assert("upgrade-hit",target.hp==42&&target.hurt>0);
  Assert("field-grade",Loadout.Book[Arsenal.Gun(4,1,2,2)].Rank<2&&Loadout.Book[Arsenal.Salvaged(4)].Rank==4&&Arsenal.Damage(Arsenal.Salvaged(4))>Arsenal.Damage(Arsenal.Gun(4)));
  Raid.EraseTest(prefix);ResetRun();
  for(int m=0;m<Arsenal.Models;m++){
   r=new Raid(2);r.EnterYard();r.gear.Receive(Arsenal.Gun(m),false,Z.Rifle);
   Steps(36);Steps(1,new Raid.Keys{attack=true,cursor=r.foot+new V(510,-Raid.SightHeight)});
   Assert("fire-"+m,r.rounds==1&&r.cd>0&&r.shine>0&&V.Distance(r.trace,r.origin)<=Arsenal.Range(r.GunId)+1);
  }
  ResetRun();
  for(int z=1;z<6;z++){
   bool gun=false,part=false;
   for(int seed=0;seed<60;seed++){
    var map=new Raid(seed){district=z};map.Load(false);
    foreach(var box in map.caches)foreach(int item in box.items){gun|=item>=67;part|=item>=61&&item<67;}
   }
   Assert("stock-"+z,gun&&part);
  }
  for(int zone=1;zone<=5;zone++){
   ResetRun();r.district=zone;r.state=Raid.State.Clear;r.index=3;r.x=2490;r.inspected=true;
   Steps(48,new Raid.Keys{enter=true});
   bool open=r.outdoor&&r.ClearSpot(Raid.boat)&&r.ClearSpot(Raid.plantDoor)&&r.ClearSpot(Raid.tower);
   foreach(var e in r.watchers)open&=r.ClearSpot(e.pos);
   foreach(var site in r.sites.Values)open&=r.ClearSpot(site);
   Assert("route-"+zone,open&&r.inspected);
   Steps(40);r.foot=new V(465,467);r.aim=V.right;
   if(show)yield return Shot(1800+zone);
   r.foot=Raid.plantDoor;Steps(50,new Raid.Keys{enter=true});
   Assert("next-"+zone,r.plant&&!r.outdoor&&r.district==zone&&r.inspected);
   ResetRun();r.district=zone;r.EnterYard();r.foot=Raid.boat;Steps(165,new Raid.Keys{enter=true});
   Assert("extract-"+zone,r.won);
  }
  ResetRun();r=new Raid(1);r.EnterYard();Steps(36);
  var foe=r.watchers[0];foe.pos=r.foot+V.right*185;foe.hp=18;
  Steps(6,new Raid.Keys{attack=true,cursor=foe.pos-V.up*Raid.SightHeight});
  Assert("bow",r.GunId<0&&r.shots.Count==1&&r.shots[0].model<0&&foe.hp==18);
  if(show)yield return Shot(1810);
  Steps(18);Assert("fall",foe.hp<=0&&foe.down>0&&r.kills==1);
  if(show)yield return Shot(1811);
  ResetRun();r.EnterYard();Steps(38);r.foot=new V(262,320);
  var shielded=r.watchers[0];shielded.pos=new V(539,320);shielded.cool=5;
  Steps(12,new Raid.Keys{attack=true,cursor=shielded.pos-V.up*Raid.SightHeight});
  Assert("projectile-wall",r.blockedShot&&shielded.hp==84&&r.shots.Count==0);
  for(int m=0;m<5;m++)foreach(int body in new[]{Arsenal.Gun(m),Arsenal.Salvaged(m)}){
   bool stable=true;
   for(int j=1;j<27;j++)stable&=Loadout.Book[body+j].Rank==Loadout.Book[body].Rank;
   Assert("stable-grade-"+body,stable);
  }
  ResetRun();r=new Raid(1);r.EnterYard();r.gear.Receive(Arsenal.Gun(4),false,Z.Rifle);
  foreach(var guard in r.watchers)guard.cool=30;
  Steps(40);var laser=new Raid.Keys{attack=true,cursor=r.foot+V.left*150};
  Steps(75,laser);int fired=r.rounds;Steps(18,laser);
  Assert("heat-lock",r.venting&&r.rounds==fired);
  Steps(105);Steps(1,laser);Assert("heat-recover",!r.venting&&r.rounds==fired+1);
  ResetRun();r.district=3;r.EnterYard();Steps(40);
  var listener=r.watchers[0];listener.pos=new V(387,460);listener.cool=30;
  Steps(1,new Raid.Keys{run=true,vertical=1});
  r.travel=53;Steps(1,new Raid.Keys{run=true,vertical=1});
  Assert("sprint-noise",listener.alert>0&&listener.last==r.foot);
  for(int mode=0;mode<3;mode++){
   ResetRun();r.district=3;r.EnterYard();Steps(40);
   foreach(var guard in r.watchers)guard.cool=30;
   r.watchers[0].pos=r.foot+V.right*100;Steps(150);
   Assert("spotter-"+mode,r.salvo>0);
   if(show&&mode==0)yield return Shot(1813);
   if(mode==1)r.foot=Raid.boat;
   if(mode==2){r.foot=Raid.tower;Steps(1,new Raid.Keys{search=true});}
   Steps(113);Assert("battery-"+mode,mode==0?r.hp<100:r.hp==100&&(mode==1||r.signalOff&&r.salvo==0));
  }
  ResetRun();r.EnterYard();r.foot=Raid.tower;Steps(40);Steps(1,new Raid.Keys{search=true});
  Assert("radio",r.signalOff);
  r.foot=Raid.plantDoor;Steps(52,new Raid.Keys{enter=true});
  Assert("quiet-entry",r.plant&&r.life==60);ResetRun();
 }
}
