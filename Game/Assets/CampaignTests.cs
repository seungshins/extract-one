using UnityEngine;
using System;
using System.Collections;
public partial class Floodline{
 IEnumerator CampaignTests(){
  var key="qa.grid."+Guid.NewGuid().ToString("N")+".";
  Raid early=null;Raid game=null;int runs=0,id=1;
  void Must(bool ok,string step){
   if(!ok)throw new InvalidOperationException($"{step} facility={id} run={runs} district={game.district} x={game.x} state={game.state} hp={game.hp}");
  }
  void Reload(){game=new Raid(runs%6,true);game.Load(true,key);}
  void Tick(Raid.Keys k=default)=>game.Tick(1f/60,k);
  void Wait(int n){for(int i=0;i<n;i++)Tick();}
  void Walk(float x){
   for(int i=0;i<400&&Mathf.Abs(game.x-x)>11;i++)Tick(new Raid.Keys{dir=Mathf.Sign(x-game.x)});
   Wait(12);Must(Mathf.Abs(game.x-x)<24,"walk");
  }
  void Collect(int z){
   Must(++runs<120&&game.Choose(z),"choose");
   for(int n=0;n<3;n++){
    Walk(game.cover[n]-38);
    for(int t=0;t<1200&&game.index==n;t++){
     bool guard=game.state==Raid.State.Wind&&game.t<.14f&&game.guard<=0;
     Tick(new Raid.Keys{block=guard,press=guard,attack=game.state==Raid.State.Open});
    }
    Must(game.index==n+1,"fight");
    if(z>0&&n==2){
     var body=game.caches.FindLast(c=>c.body&&Array.IndexOf(c.items,32+z)>=0);
     Must(body!=null,"district salvage");
     Walk(body.pos);Tick(new Raid.Keys{search=true,target=body});Wait(140);
     Must(game.Pick(Array.IndexOf(body.items,32+z)),"take salvage");game.Cancel();
    }
    var cache=game.caches[n];Walk(cache.pos);Tick(new Raid.Keys{search=true,target=cache});Wait(140);
    Must(game.active==cache&&cache.opened,"search");
    for(int i=0;i<cache.items.Length;i++){
     int part=cache.items[i];
     if(part<0||Loadout.Book[part].Wearable||Loadout.Book[part].SaleOnly)continue;
     if(z>0&&part!=Raid.Plans[id].part)continue;
     if(!game.Pick(i)){game.gear.Sort();Must(game.Pick(i),"capacity");}
     Must(cache.items[i]<0&&game.left==0,"instant-transfer");
    }
    Tick(new Raid.Keys{search=true});
   }
   Walk(2310);
   if(game.CanCheck){Tick(new Raid.Keys{search=true});Wait(110);}
   Walk(2500);game.ChooseRoad(3);Wait(215);Must(game.won,"extract");Reload();
   Must(game.Completed(z),"mission");
  }
  try{
   Reload();
   // Counterfactual sale values, without granting success or modifying the campaign save.
   for(int z=0;z<6;z++){
    const int trials=600;
    var values=new int[trials];var first=new int[trials];
    int bags=0,helmets=0,starter=0;
    for(int seed=0;seed<trials;seed++){
     var sim=new Raid(seed){district=z};sim.Load(false);
     bool bag=false,helm=false;
     for(int n=0;n<3;n++){
      var cache=sim.caches[n];sim.active=cache;cache.opened=true;
      for(int j=0;j<cache.items.Length;j++){
       int item=cache.items[j];if(item<0)continue;
       bag|=Loadout.Book[item].slot==Loadout.Zone.Back;
       helm|=Loadout.Book[item].slot==Loadout.Zone.Head;
       sim.Pick(j);
      }
      sim.Cancel();if(n==0)first[seed]=sim.cash;
     }
     if(bag)bags++;if(helm)helmets++;
     if(sim.gear.Count(0)>=2&&sim.gear.Count(2)>=1)starter++;
     values[seed]=sim.cash;
     // Unload the pack before attempting to remove its carrier.
     var carrier=sim.gear.At(Loadout.Zone.Back);
     foreach(var item in sim.gear.items.ToArray())if(item!=carrier)Must(sim.ReturnToCamp(item),"trial stash "+item.id);
     if(carrier!=null)Must(sim.ReturnToCamp(carrier),"trial pack");
     Must(sim.total==values[seed],"trial appraisal");
     for(int j=0;j<sim.stash.Length;j++)if(sim.Stocked(j))Must(sim.Sell(j,sim.stash[j]),"trial resale");
     Must(sim.total==0&&sim.dollars==values[seed],"trial proceeds");
    }
    Array.Sort(first);Array.Sort(values);
    Debug.Log($"ECON act={z+1} bags={bags} helmets={helmets} first={first[300]} p10={values[60]} median={values[300]} p90={values[540]} power={starter}");
    Debug.Log($"CHECK economy-{z} PASS");
   }
   Reload();Must(!game.Choose(1)&&!game.Invest(6)&&!game.Construct(6),"locked");
   Collect(0);
   Must(game.Deliver(0)&&game.Deliver(0)&&game.Deliver(2)&&game.RestorePower(),"power");
   for(id=2;id<=36;id++){
    int zone=(id-1)/6;var p=Raid.Plans[id];
    Must(game.Ready(id),"dependency");
    if(!game.Completed(zone))Collect(zone);
    while(game.paid[id]<p.count){
     if(game.Invest(id)){Reload();continue;}
     int source=-1;
     for(int z=zone;z>=0&&source<0;z--){
      Must(game.Choose(z),"select");
      foreach(var c in game.caches)if(Array.IndexOf(c.items,p.part)>=0)source=z;
     }
     Must(source>=0,"source");Collect(source);
    }
    while(game.tokens<p.price)Collect(zone);
    int cost=Raid.Labor(id);
    if(id==2)Must(!game.CanInstall(id)&&!game.Construct(id),"reject no cash");
    while(game.dollars<cost){
     bool sold=false;
     foreach(int item in new[]{37,36,35,34,33,5,15,4,7}){
      if(!game.Stocked(item))continue;
      Must(game.Sell(item),"sell surplus");sold=true;break;
     }
     if(!sold)Collect(zone);
    }
    int budget=game.tokens,money=game.dollars;
    Must(!game.Install(id,Vector2.zero)&&!game.Built(id)&&game.tokens==budget&&game.dollars==money,"occupied");
    Must(game.Install(id,Raid.Layout[Raid.Wing(id)])&&!game.Construct(id),"build once");Reload();
    Must(game.Built(id)&&game.BuildCount==id&&game.dollars==money-cost&&game.tokens==budget-p.price,"persistence");
    Must(Stage(game)==(id>=25?4:id>=13?3:id>=3?2:1),"workshop stage");
    for(int f=1;f<=id;f++)Must(game.Available(f,game.yard[Raid.Wing(f)]),"clear entrance");

    if(id==12)early=game;
    if(id%6==0)Debug.Log($"CHECK district-{zone}-run-{runs} PASS");
   }
   Must(game.Level==6&&game.missions==63&&game.ExitSeconds==2,"final");
   for(int g=0;g<6;g++)Must(game.WingCount(g)==6,"six upgrades");
   Must(!game.Available(4,game.yard[0])&&game.Available(4,new Vector2(145,432)),"overlap rules");
   var clinic=game.yard[1];var point=game.SnapSite(12,clinic);
   Must(game.Available(12,point)&&game.yard[1]==clinic&&point!=clinic,"signal snap");
   Debug.Log("CHECK signal-snap PASS");
   int before=game.tokens,oldCash=game.dollars;
   Must(!game.Install(4,game.yard[0])&&game.Install(4,new Vector2(137,426))&&game.tokens==before&&game.dollars==oldCash,"move");
   Reload();Must(game.yard[1]==new Vector2(137,426)&&game.tokens==before,"move persistence");
   Must(!game.Install(4,new Vector2(640,450))&&game.yard[1]==new Vector2(137,426),"road");
   game.ArrangeYard();Reload();Must(game.yard[1]==Raid.Layout[1],"layout reset");
   Debug.Log("CHECK move-full-base PASS");
   Must(game.Choose(1),"select old town");game.BeginRaid();Reload();
   Must(game.DepartureZone==1&&game.Choose(4),"last departure");
   Reload();Must(game.DepartureZone==1,"preview must not persist");
   Debug.Log("CHECK campaign PASS");
   for(int z=2;z<=5;z++){
    Reload();Must(game.Choose(z),"choose late");game.BeginRaid();
    int banked=game.tokens;
    for(int leg=0;leg<2;leg++){
     for(int n=0;n<3;n++){
      Walk(game.cover[n]-38);
      for(int frame=0;frame<1800&&game.index==n;frame++){
       bool guard=game.Wave?Mathf.Abs(game.x-game.waveX)<95:game.state==Raid.State.Wind&&!game.charging&&game.t<.14f;
       bool open=game.state==Raid.State.Open;
       Tick(new Raid.Keys{press=guard&&game.guard<=0,block=guard,attack=open&&game.Range<=game.Reach,
        dir=open&&game.Range>game.Reach-10?Mathf.Sign(game.foe-game.x):0});
      }
      Must(game.index==n+1&&game.hp>0,"late fight "+leg+"-"+n);
     }
     if(leg==1){
      int prize=z switch{2=>46,3=>49,4=>52,_=>53};
      var chest=game.caches.FindLast(c=>Array.IndexOf(c.items,prize)>=0);
      Must(chest!=null,"late prize");Walk(chest.pos);Tick(new Raid.Keys{search=true,target=chest});Wait(150);
      Must(game.Pick(Array.IndexOf(chest.items,prize)),"recover late prize");game.Cancel();
     }
     Walk(2500);
     if(leg==0){
      game.ChooseRoad(2);
      Must(game.Deep&&!game.won&&game.index==0&&!game.WestOpen,"late transition");
     }
    }
    Wait(200);Must(game.won&&game.kills==6&&game.tokens>=banked+Raid.DeepPay[z],"deep exit");
    Debug.Log($"CHECK deep-route-{z} PASS");
   }
   Reload();Must(game.Choose(5),"loss setup");game.BeginRaid();
   for(int t=0;t<2400&&game.hp>0;t++)Tick(new Raid.Keys{dir=game.x<game.cover[0]?1:0});
   Must(game.injured,"death by enemy");Reload();
   int balance=game.dollars;
   for(int i=0;i<3;i++){
    Must(game.Recover(true),"intro care");Reload();game.injured=true;
   }
   Must(game.Fee==(game.Built(4)?150:200)&&game.Recover(true),"pay treatment");Reload();
   Must(!game.injured&&game.hp==100&&game.dollars==balance-game.Fee,"paid treatment persistence");
   Debug.Log("CHECK campaign-paid-recovery PASS");
  }catch(Exception e){Debug.Log("CHECK campaign FAIL "+e.Message);}
  finally{Raid.EraseTest(key);}
  if(show&&game!=null&&early!=null){ResetRun();home=true;r=early;yield return Shot(980);r=game;yield return Shot(981);placing=4;yield return Shot(996);placing=0;}
  var testKey="qa.grid."+Guid.NewGuid().ToString("N")+".";
  PlayerPrefs.SetInt(testKey+"generator",1);
  foreach(int n in new[]{2,6,12,14,16})PlayerPrefs.SetInt(testKey+"facility."+n,-1);
  PlayerPrefs.SetInt(testKey+"facility.8",2);PlayerPrefs.SetInt(testKey+"lastDistrict",2);
  PlayerPrefs.SetInt(testKey+"tokens",3);PlayerPrefs.SetInt(testKey+"dollars",125);PlayerPrefs.SetInt(testKey+"1",5);
  ResetRun();home=true;r=new Raid(0);r.Load(true,testKey);Visit(2);
  bool workshop=planning&&planZone==2&&!routeMenu;
  ArrangeStash();
  Visit(1);ArrangeStash();Debug.Log("CHECK vault-tier3 "+(pageCount==4?"PASS":"FAIL"));Visit(2);
  mouse=TreeNode(15).center;PlanClick();
  Debug.Log("CHECK miner-locked "+(workshop&&planId==15&&Column(8)<Column(15)&&StageIcon(15)==3&&StageIcon(8)==2&&StageIcon(12)==0?"PASS":"FAIL"));
  if(show){
   yield return Shot(1400);
   FocusPlan(25);yield return Shot(1602);
   FocusPlan(9);yield return Shot(1603);
   FocusPlan(15);
  }
  mouse=NeedRect(2,1).center;PlanClick();
  bool jumped=planId==8&&planZone==1;r.tokens++;
  bool installed=r.Install(8,r.yard[0]);
  Debug.Log("CHECK miner-unlocked "+(jumped&&installed&&r.Ready(15)&&StageIcon(15)==2?"PASS":"FAIL"));
  bool distinct=true;
  for(int k=1;k<=36;k++)distinct&=!Loadout.Book[Raid.Plans[k].part].SaleOnly;
  Debug.Log("CHECK sale-only-separated "+(distinct&&Loadout.Book[49].SaleOnly?"PASS":"FAIL"));
  FocusPlan(15);r.stash[1]=4;r.tokens=1;r.dollars=500;
  bool stages=NodeStatus(15)=="납품 가능";
  if(show)yield return Shot(1620);
  r.paid[15]=2;stages&=NodeStatus(15)=="토큰 부족";
  if(show)yield return Shot(1621);
  r.dollars=0;stages&=NodeStatus(15)=="비용 부족";
  r.tokens=6;stages&=NodeStatus(15)=="시공비 부족";
  r.dollars=180;stages&=NodeStatus(15)=="설치 가능";
  Debug.Log("CHECK build-states "+(stages?"PASS":"FAIL"));
  r=new Raid(0);r.Load(true,testKey);
  Visit(1);Interact(StationTab.center,true,false,false,false);
  Debug.Log("CHECK inventory-workshop "+(planning&&depot&&!routeMenu?"PASS":"FAIL"));
  Visit(3);bool selectable=true;
  for(int z=0;z<6;z++){Interact(landmarks[z],true,false,false,false);selectable&=planZone==z&&routeMenu&&!r.deployed;}
  Debug.Log("CHECK map-select "+(selectable?"PASS":"FAIL"));
  if(show)yield return Shot(1401);
  Raid.EraseTest(testKey);
  ResetRun();home=true;OpenBag(true);planning=depot=true;routeMenu=false;
  bool treeOK=true;
  for(int z=5;z>=0;z--){
   ScrollPlans(firstColumn[z]-treeLeft);
   for(id=z*6+1;id<=z*6+6;id++){
    mouse=TreeNode(id).center;PlanClick();treeOK&=planId==id&&planZone==z;
   }
   if(show)yield return Shot(1300+z);
  }
  Debug.Log("CHECK tree-36 "+(treeOK?"PASS":"FAIL"));
  ScrollPlans(-99);mouse=TreeNode(4).center;PlanClick();
  if(show)yield return Shot(979);
  ResetRun();OpenBag(true);
  Interact(PlanTab.center,true,false,false,false);
  Interact(ZoneButton(1).center,true,false,false,false);
  Interact(Dispatch.center,true,false,false,false);
  Debug.Log("CHECK locked-dispatch "+(planning&&r.district==0?"PASS":"FAIL"));
  if(show&&game!=null){
   r=game;OpenBag(true);Interact(PlanTab.center,true,false,false,false);
   yield return Shot(800);
   Interact(ZoneButton(5).center,true,false,false,false);yield return Shot(801);
   Interact(PlanTab.center,true,false,false,false);yield return Shot(802);
   OpenBag(false);
   for(int z=1;z<=5;z++)if(r.Choose(z))yield return Shot(802+z);
  }
  if(game!=null){
   r=game;OpenBag(true);Interact(PlanTab.center,true,false,false,false);
   Interact(ZoneButton(4).center,true,false,false,false);
   Interact(Dispatch.center,true,false,false,false);
   Debug.Log("CHECK unlocked-dispatch "+(!inventory&&r.district==4?"PASS":"FAIL"));
  }
  ResetRun();
 }
}
