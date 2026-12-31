using UnityEngine;
using System.Collections;
using System;
public partial class Floodline{
 bool StorageProbe(){
  if(!qa)return false;
  string[] args=Environment.GetCommandLineArgs();
  int at=Array.IndexOf(args,"-storageProbe");
  if(at<0||args.Length<=at+2||!Guid.TryParseExact(args[at+2],"N",out _))return false;
  string key="qa.grid."+args[at+2]+".";
  var trial=new Raid(0);trial.Load(true,key);bool ok=false;
  if(args[at+1]=="death"){
   trial.tokens=2;trial.dollars=135;
   ok=trial.ExpandPouch()&&trial.gear.Receive(27,false,Loadout.Zone.Weapon)&&trial.gear.Receive(5,false,Loadout.Zone.Pouch,0,1);
   trial.BeginRaid();trial.hp=.001f;trial.bleed=true;trial.Tick(.02f,default);
   ok&=trial.injured;
  }else if(args[at+1]=="rescue"){
   ok=trial.injured&&trial.rescued==1&&trial.lost==510&&trial.stash[5]==1&&trial.weapon<0&&trial.Recover(true);
  }else if(args[at+1]=="healed"){
   ok=!trial.injured&&trial.hp==100&&trial.dollars==135&&trial.FreeCare==2&&trial.stash[5]==1&&trial.gear.pouchSize==5;
   Raid.EraseTest(key);
  }else if(args[at+1]=="write"){
   trial.stash[0]=2;trial.stash[2]=1;trial.stash[3]=1;trial.total=560;
   trial.report=true;trial.tokens=3;
   ok=trial.Sell(3)&&trial.Deliver(0)&&trial.Deliver(0)&&trial.Deliver(2)&&trial.RestorePower();
   trial.gear.Add(8);trial.gear.Toggle(trial.gear.Find(8));trial.x=55;
   for(int i=0;i<260;i++)trial.Tick(.016f,new Raid.Keys());
   ok&=trial.won;
  }else if(args[at+1]=="camp"){
   trial.stash[21]=1;trial.stash[8]=1;trial.stash[3]=2;trial.total=2050;
   ok=trial.Withdraw(21,Loadout.Zone.Weapon)&&trial.Withdraw(8,Loadout.Zone.Back);
   ok&=trial.gear.Add(7);var inner=trial.gear.Interior(trial.gear.Find(7));
   ok&=inner!=null&&inner.Add(5)&&inner.Add(5)&&inner.Receive(1,false,Loadout.Zone.Pack,2,1,true);
   inner.Find(1).reversed=true;
   trial.cells[3]=94;trial.SaveHome();
  }else if(args[at+1]=="resume"){
   var inner=trial.gear.Find(7)?.inner;
   ok=trial.weapon==21&&trial.gear.Worn(Loadout.Zone.Back)==8&&trial.stash[21]==0&&trial.stash[8]==0&&
    trial.stash[3]==2&&trial.cells[3]==94&&trial.gear.Valid()&&inner!=null&&inner.Valid()&&inner.Count(5)==2&&
    inner.Find(1)?.x==2&&inner.Find(1).y==1&&inner.Find(1).turned&&inner.Find(1).reversed;
   trial.BeginRaid();trial.SaveHome();
  }else if(args[at+1]=="abandon"){
   ok=trial.hasDeparted&&trial.weapon==-1&&trial.gear.items.Count==0&&trial.gear.Count(21)==0&&trial.gear.Count(8)==0&&
    trial.stash[21]==0&&trial.stash[8]==0&&trial.stash[3]==2&&trial.cells[3]==94;
   Raid.EraseTest(key);
  }else if(args[at+1]=="read"){
   ok=trial.powered&&trial.yard[0]==Raid.Layout[0]&&trial.tokens==0&&trial.report&&trial.copper==2&&trial.coil==1&&trial.dollars==340&&trial.stash[8]==1&&trial.total==560;
   Raid.EraseTest(key);
  }
  Debug.Log("STORAGE "+args[at+1]+" "+(ok?"PASS":"FAIL"));Application.Quit();return true;
 }
 IEnumerator StationTests(){
  void Check(string label,bool ok)=>Debug.Log("CHECK "+label+" "+(ok?"PASS":"FAIL"));
  void Step(int count){for(int i=0;i<count;i++)r.Tick(.016f,new Raid.Keys());}
  ResetRun();r.district=1;r.state=Raid.State.Clear;r.index=3;r.x=2300;
  r.Tick(.016f,new Raid.Keys{search=true});Step(40);r.Tick(.016f,new Raid.Keys{dir=-1});
  Check("switch-cancel",!r.inspected&&r.inspection==0);
  ResetRun();r.index=2;r.state=Raid.State.Down;r.t=0;Step(1);
  Check("record-auto",r.inspected&&!r.CanCheck);
  var repeat=new Raid(0){report=true,index=2,state=Raid.State.Down};
  repeat.Tick(.016f,default);
  Check("record-once",!repeat.inspected&&!repeat.CanCheck);
  var early=new Raid(0){tokens=3,copper=2,coil=1};
  Check("generator-no-report",!early.report&&early.RestorePower()&&early.tokens==0);
  Check("switch-no-credit-yet",r.inspected&&!r.report&&r.tokens==0);
  r.x=2500;r.ChooseRoad(3);Step(220);
  Check("switch-paid",r.won&&r.tokens==3&&r.tokenGain==3&&r.dollarGain==0&&r.report);
  ResetRun();r.state=Raid.State.Clear;r.index=3;r.inspected=true;r.hp=.01f;r.bleed=true;Step(2);
  Check("switch-loss",r.hp<=0&&!r.report&&r.tokens==0);
  ResetRun();r.stash[0]=2;r.stash[2]=1;r.stash[3]=1;r.total=560;
  r.tokens=3;r.report=true;
  Check("generator-gated",!r.RestorePower()&&r.tokens==3);
  OpenBag(true);ArrangeStash();
  Interact(bankRects[3].center,false,true,false,false);
  Interact(ActionRect(2).center,true,false,false,false);
  Check("sale-confirm",r.stash[3]==1&&r.dollars==0&&salePending&&splitMax==1);
  Interact(SplitButton(3).center,true,false,false,false);
  Check("sale-one",r.dollars==340&&r.total==220&&r.stash[3]==0&&!r.Withdraw(3));
  Interact(StationTab.center,true,false,false,false);
  Interact(Delivery(0).center,true,false,false,false);
  Check("partial-delivery",depot&&r.copper==1&&r.stash[0]==1);
  if(show)yield return Shot(510);
  int old=r.Cost(14);
  Check("delivery-exclusive",r.Deliver(0)&&!r.Sell(0)&&!r.Deliver(0)&&r.Deliver(2)&&!r.Withdraw(2));
  Interact(StartPower.center,true,false,false,false);
  Check("preview-generator",placing==1&&!r.powered&&r.tokens==3);
  Check("auto-yard-default",suggestLayout);suggestLayout=false;
  ConfirmSite(Vector2.zero);Check("reject-road",placing==1&&!r.powered);
  bool clear=!r.Available(1,new Vector2(640,495));
  foreach(var point in Raid.Layout)clear&=r.Available(1,point);
  Check("yard-path",clear);
  r.yard[1]=Raid.Layout[0];
  suggestLayout=true;ConfirmSite(Raid.Layout[0]);
  Check("auto-yard-confirm",r.yard[1]==Raid.Layout[1]&&r.yard[0]==Raid.Layout[0]);
  Check("restore-once",r.powered&&r.tokens==0&&!r.RestorePower()&&r.Cost(14)<old);
  int cost=r.Cost(14);
  Check("supply-trade",r.Buy(14)&&r.dollars==340-cost&&r.stash[14]==1&&r.total==125);
  r.x=300;Check("no-remote-trade",!r.Buy(14)&&!r.Sell(14)&&!r.Withdraw(14));
  ResetRun();r.gear.Add(9);r.gear.Toggle(r.gear.Find(9));r.x=450;Step(180);
  Check("armor-hit",r.bleed&&r.hp>66&&r.hp<=72);
  ResetRun();r.x=312;r.active=new Raid.Cache(312,false,8,9){opened=true};var box=r.active;
  bool request=r.Pick(0,Loadout.Zone.Back);
  r.Tick(.016f,new Raid.Keys{attack=true});
  Check("attack-after-equip",request&&box.items[0]<0&&r.gear.Capacity==28);
  ResetRun();r.x=450;r.active=new Raid.Cache(450,false,8,0){opened=true};box=r.active;
  r.state=Raid.State.Wind;r.t=.075f;r.span=.8f;r.foe=558;r.enemyFace=-1;
  OpenBag(true);request=r.Pick(0,Loadout.Zone.Back);Step(10);
  Check("hit-after-equip",request&&!inventory&&r.hp<100&&r.active==null&&box.items[0]<0&&r.gear.Capacity==28);
  ResetRun();r.x=450;r.gear.Add(8);OpenBag(true);ShowInside(r.gear.Find(8));
  r.active=box=new Raid.Cache(450,true,1,0){opened=true};
  Interact(WorldRect(0).center,true,false,false,false);
  Interact(InnerGrid.center,false,false,false,false);
  Check("drag-before-hit",dragging&&Inside!=null&&inventory);
  r.state=Raid.State.Wind;r.t=.075f;r.span=.8f;r.foe=558;r.enemyFace=-1;Step(10);
  Check("hit-dismiss-all",!inventory&&!dragging&&grab==null&&innerBag==null&&r.active==null&&r.hp<100&&box.items[0]==1&&r.gear.Count(1)==0);
  OpenBag(true);Check("hit-lock",!inventory);
  Step(28);OpenBag(true);Check("bleed-reopen",inventory&&r.bleed);
  ResetRun();r.gear.Add(1);var original=r;RequestExit(false);
  Check("restart-confirm",askLeave&&r.cash==180);
  ResolveExit(false);Check("restart-cancel",!askLeave&&original==r&&r.cash==180);
  RequestExit(false);ResolveExit(true);Check("restart-clear",original!=r&&r.cash==0&&!askLeave);
  r.inspected=true;RequestExit(false);
  Check("protect-report",askLeave);ResolveExit(false);
  ResetRun();
 }
}
