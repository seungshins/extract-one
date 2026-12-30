using UnityEngine;
using System.Collections;
using Z=Loadout.Zone;
using V=UnityEngine.Vector2;
public partial class Floodline{
 IEnumerator DepotChecks(){
  void Check(string n,bool ok)=>Debug.Log("CHECK "+n+" "+(ok?"PASS":"FAIL"));
  void Drag(V a,V b){Interact(a,true,false,false,false);Interact(b,false,false,true,false);}
  void Press(Rect b){mouse=b.center;DepotClick();}
  ResetRun();home=true;OpenBag(true);
  r.gear.Add(0);r.gear.Add(0);
  Drag(ItemRect(r.gear.Find(0)).center,VaultGrid.center);
  ArrangeStash();
  r.gear.Add(6);
  Drag(ItemRect(r.gear.Find(6)).center,bankRects[0].center);
  Check("occupied-keeps-item",r.gear.Count(6)==1&&r.stash[6]==0&&r.stash[0]==2);
  r.gear.Add(0);
  Drag(ItemRect(r.gear.Find(0)).center,bankRects[0].center);
  Check("occupied-same-stack",r.stash[0]==3&&r.gear.Count(0)==0);
  ResetRun();home=true;OpenBag(true);r.gear.Add(0);r.gear.Add(0);
  Drag(ItemRect(r.gear.Find(0)).center,VaultGrid.center);
  Check("vault-stack",r.stash[0]==2&&r.gear.Count(0)==0&&r.total==90);
  Drag(EquipRect(Z.Weapon).center,VaultGrid.center);
  Check("keep-issued",r.weapon==12&&r.stash[12]==0);
  r.gear.Receive(21,false,Z.Weapon);
  Drag(EquipRect(Z.Weapon).center,VaultGrid.position+new V(75,24));
  Check("vault-equipped",r.weapon<0&&r.stash[21]==1);
  ArrangeStash();Drag(bankRects[21].center,EquipRect(Z.Weapon).center);
  Check("vault-take-back",r.weapon==21&&r.stash[21]==0);
  r.gear.Add(8);ShowInside(r.gear.Find(8));Inside.Add(3);
  Drag(ItemRect(Inside.Find(3)).center,VaultGrid.position+new V(200,110));
  Check("vault-nested",r.stash[3]==1&&Inside.Count(3)==0);
  OpenBag(false);Visit(0);Press(TradeTab(1));Drag(EquipRect(Z.Weapon).center,Counter.center);Press(Pay);
  Check("sale-worn-guard",salePending&&r.weapon==21);
  Press(Pay);Check("sale-worn",r.dollars==810&&r.weapon<0);
  Press(Pay);Check("sale-repeat",r.dollars==810);
  Check("trade-reject",!r.Buy(14,10)&&!r.Buy(14,-1)&&!r.Sell(0,3)&&r.dollars==810);
  Check("sale-issued",r.SellCarried(r.gear.Find(10),r.gear,1)&&r.dollars==813);
  tradeLock=0;Press(TradeTab(0));Press(Quantity(1));Press(Pay);
  Check("trade-two",r.stash[14]==2&&r.dollars==475);
  Press(Collect);Check("trade-carry",r.stash[14]==1&&r.gear.Count(14)==2);
  if(show)yield return Shot(1201);
  while(r.gear.Add(6)){}
  Press(Collect);Check("trade-full",r.stash[14]==1);
  ResetRun();home=true;Visit(1);
  for(int i=0;i<Loadout.Book.Length;i++){r.stash[i]=1+i%4;r.total+=r.stash[i]*Loadout.Book[i].price;}
  ArrangeStash();bool valid=true;
  for(int i=0;i<bankRects.Length;i++){
   var b=bankRects[i];valid&=b.width*b.height==Loadout.Book[i].Cells*48*48;
   for(int j=0;j<i;j++)valid&=!b.Overlaps(bankRects[j]);
  }
  Check("vault-96",valid&&pageCount==1);
  var last=VaultGrid.position+new V(9*48+12,7*48+12);
  Drag(bankRects[22].position+new V(12,12),last);
  OpenBag(false);Visit(1);ArrangeStash();
  Check("vault-rearrange",bankRects[22].Contains(last)&&r.cells[22]==94&&r.stash[22]==3);
  Drag(last,bankRects[0].center);
  Check("vault-overlap-rejected",r.cells[22]==94&&r.stash[22]==3);
  chosenBank=22;mouse=bankRects[22].center;
  if(show)yield return Shot(1202);
  OpenBag(false);Visit(0);Press(TradeTab(1));ArrangeStash();
  Drag(bankRects[22].center,Counter.center);
  Check("counter-prepare",SellId==22&&Available==3&&r.dollars==0);
  if(show)yield return Shot(1211);
  Press(Quantity(1));Press(Pay);
  Check("counter-quantity",r.stash[22]==1&&r.dollars==2960);
  tradeLock=0;Drag(EquipRect(Z.Weapon).center,Counter.center);Press(Pay);Press(Pay);
  Check("counter-issued",r.weapon<0&&r.dollars==2964);
  OpenBag(false);Visit(2);if(show)yield return Shot(1203);Press(Bench);
  if(show)yield return Shot(1204);
  OpenBag(false);Visit(3);if(show)yield return Shot(1205);
  OpenBag(false);paused=true;wiping=true;if(show)yield return Shot(1206);
  ResetInput(false,true);Check("reset-cancel",!wiping&&r.stash[1]==2);
  var prefix="qa.grid."+System.Guid.NewGuid()+".";
  r=new Raid(0);r.Load(true,prefix);r.gear.Add(5);r.ReturnToCamp(r.gear.Find(5));r.Sell(5);
  r.gear.Add(0);r.ReturnToCamp(r.gear.Find(0));Check("reset-seed",r.dollars>0&&r.total>0);
  wiping=true;mouse=LeaveRun.center;ResetInput(true,false);
  var read=new Raid(0);read.Load(true,prefix);
  Check("reset-progress",!wiping&&read.total==0&&read.dollars==0&&read.BuildCount==0);
  Raid.EraseTest(prefix);
  ResetRun();r.bleed=true;r.Tick(.02f,new Raid.Keys{aid=true});
  for(int i=0;i<105;i++)r.Tick(.02f,default);
  Check("tap-aid",!r.bleed&&r.gear.Count(15)==0);
  ResetRun();r.bleed=true;r.Tick(.02f,new Raid.Keys{aid=true});r.Tick(.02f,new Raid.Keys{dir=1});
  Check("interrupt-aid",r.bleed&&r.gear.Count(15)==1&&r.heal==0);
  for(int i=0;i<1020;i++)r.Tick(.02f,default);
  Check("bleed-cap",!r.bleed&&Mathf.Abs(r.hp-88)<.03f);
  foreach(float zoom in new[]{.8f,1f}){
   uiScale=zoom;var center=Marker(r.caches[0]).center;
   var pos=new V(center.x/WorldSpan,Ground+(center.y-Ground)/WorldSpan);
   Check("field-pointer-"+zoom,V.Distance(center,WorldPointer(ScalePointer(pos,zoom)))<.01f);
  }
  var small=FitArea(new Vector2Int(2560,1440),1872,944);
  Check("window-fit",small.x<=1872&&small.y<=944&&Mathf.Abs(small.x-small.y*16/9)<2);
  Check("window-no-enlarge",FitArea(new Vector2Int(1280,720),1872,944)==new Vector2Int(1280,720));
  ResetRun();home=true;r.stash[3]=1;r.total=340;r.dollars=400;
  Visit(3);mouse=Dispatch.center;PlanClick();
  Check("dispatch-no-bank",!home&&!r.AtCamp&&!r.Withdraw(3)&&r.stash[3]==1);
  Check("dispatch-no-trade",!r.Buy(14)&&!r.SellCarried(r.gear.Find(12),r.gear,1)&&r.dollars==400);
  Check("qhd-span",Span(1920,1080)==1&&Mathf.Approximately(Span(2560,1440),1.2f));
  ResetRun();r.x=630;r.cam=120;r.index=1;r.viewWidth=1280*WorldSpan;
  Debug.Log($"VIEW {Screen.width}x{Screen.height} width={r.viewWidth}");
  if(show)yield return Shot(1207);
  ResetRun();
 }
}
