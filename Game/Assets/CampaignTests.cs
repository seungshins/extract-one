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
    var cache=game.caches[n];Walk(cache.pos);Tick(new Raid.Keys{search=true,target=cache});Wait(140);
    Must(game.active==cache&&cache.opened,"search");
    for(int i=0;i<cache.items.Length;i++){
     int part=cache.items[i];
     if(part<0||part==8)continue;
     if(z>0&&part!=Raid.Plans[id].part)continue;
     if(!game.Pick(i)){game.gear.Sort();Must(game.Pick(i),"capacity");}
     Must(cache.items[i]<0&&game.left==0,"instant-transfer");
    }
    Tick(new Raid.Keys{search=true});
   }
   Walk(2310);
   if(game.CanCheck){Tick(new Raid.Keys{search=true});Wait(110);}
   Walk(2500);Wait(215);Must(game.won,"extract");Reload();
   Must(game.Completed(z),"mission");
  }
  try{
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
    int budget=game.tokens;
    Must(!game.Install(id,Vector2.zero)&&!game.Built(id)&&game.tokens==budget,"occupied");
    Must(game.Install(id,Raid.Layout[Raid.Wing(id)])&&!game.Construct(id),"build once");Reload();
    Must(game.Built(id)&&game.BuildCount==id,"persistence");
    Must(Stage(game)==(id>=25?4:id>=13?3:id>=3?2:1),"workshop stage");
    for(int f=1;f<=id;f++)Must(game.Available(f,game.yard[Raid.Wing(f)]),"clear entrance");

    if(id==12)early=game;
    if(id%6==0)Debug.Log($"CHECK district-{zone}-run-{runs} PASS");
   }
   Must(game.Level==6&&game.missions==63&&game.ExitSeconds==2,"final");
   for(int g=0;g<6;g++)Must(game.WingCount(g)==6,"six upgrades");
   Must(!game.Available(4,game.yard[0])&&game.Available(4,new Vector2(145,432)),"overlap rules");
   int before=game.tokens;
   Must(!game.Install(4,game.yard[0])&&game.Install(4,new Vector2(137,426))&&game.tokens==before,"move");
   Reload();Must(game.yard[1]==new Vector2(137,426)&&game.tokens==before,"move persistence");
   Must(!game.Install(4,new Vector2(640,450))&&game.yard[1]==new Vector2(137,426),"road");
   game.ArrangeYard();Reload();Must(game.yard[1]==Raid.Layout[1],"layout reset");
   Debug.Log("CHECK move-full-base PASS");
   Debug.Log("CHECK campaign PASS");
  }catch(Exception e){Debug.Log("CHECK campaign FAIL "+e.Message);}
  finally{Raid.EraseTest(key);}
  if(show&&game!=null){ResetRun();home=true;r=early;yield return Shot(980);r=game;yield return Shot(981);placing=4;yield return Shot(996);placing=0;}
  ResetRun();home=true;OpenBag(true);planning=depot=true;routeMenu=false;firstPlan=1;
  ScrollPlans(100);mouse=FacilityButton(4).center;PlanClick();
  Debug.Log("CHECK list-end "+(planId==36&&planZone==5?"PASS":"FAIL"));
  ScrollPlans(-100);mouse=FacilityButton(3).position+new Vector2(51,31);PlanClick();
  Debug.Log("CHECK list-art "+(planId==4&&planZone==0?"PASS":"FAIL"));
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
