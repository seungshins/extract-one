using UnityEngine;
using System.Collections;
using Z=Loadout.Zone;
public partial class Floodline{
 IEnumerator GradeChecks(){
  void Assert(string name,bool ok)=>Debug.Log($"CHECK {name} "+(ok?"PASS":"FAIL"));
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
  Interact(Counter.center,false,false,true,false);mouse=Pay.center;DepotClick();
  Assert("trader-confirm",r.stash[0]==2&&salePending);
  DepotClick();Assert("trader-sale",r.stash[0]==1&&r.dollars==260);
  tradeLock=0;mouse=TradeTab(0).center;DepotClick();mouse=Pay.center;DepotClick();
  Assert("trader-buy",r.stash[14]==1&&r.dollars==260-r.Cost(14));
  yield return Shot(971);OpenBag(false);Visit(3);mouse=Dispatch.center;PlanClick();
  Assert("board-train",!home&&!inventory&&!r.AtCamp&&r.deployed);ResetRun();
 }
}
