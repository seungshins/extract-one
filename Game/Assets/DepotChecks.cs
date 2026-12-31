using UnityEngine;
using System.Collections;
using Z=Loadout.Zone;
using V=UnityEngine.Vector2;
public partial class Floodline{
 IEnumerator DepotChecks(){
  void Check(string n,bool ok)=>Debug.Log("CHECK "+n+" "+(ok?"PASS":"FAIL"));
  void Drag(V a,V b){Interact(a,true,false,false,false);Interact(b,false,false,true,false);}
  void Press(Rect b){mouse=b.center;DepotClick();}
  void TapAt(V p){Interact(p,true,false,false,false);Interact(p,false,false,true,false);}
  ResetRun();home=true;OpenBag(true);r.gear.items.Clear();
  for(int id=54;id<=58;id++){
   r.stash[id]=1;r.total=Loadout.Book[id].price;ArrangeStash();
   Drag(bankRects[id].center,EquipRect(Z.Head).center);
   Check("helm-"+id,r.gear.Worn(Z.Head)==id&&r.protection==id-53&&r.gear.Valid());
   if(id==57&&show)yield return Shot(1500);
   r.gear.items.Clear();
  }
  foreach(int med in new[]{13,14,15}){
   r.stash[med]=4;r.total=Loadout.Book[med].price*4;ArrangeStash();
   V center=bankRects[med].center;
   TapAt(center);TapAt(center);
   Check("quick-med-"+med,r.gear.Count(med)==1&&r.stash[med]==3&&r.total==Loadout.Book[med].price*3&&splitMax==0&&r.usingItem==null);
   r.gear.items.Clear();r.stash[med]=0;
  }
  r.stash[14]=9;r.total=9*125;ArrangeStash();
  V pocket=PocketRect.position+V.one*12;
  Drag(bankRects[14].position+V.one*8,pocket);
  Check("loose-limit",splitMax==4&&r.gear.items.Count==0);
  TapAt(SplitButton(3).center);
  Check("loose-commit",r.gear.Valid()&&r.gear.Count(14)==4&&r.stash[14]==5);
  TapAt(bankRects[14].center);TapAt(bankRects[14].center);
  Check("quick-full",r.gear.Count(14)==4&&r.stash[14]==5);
  ResetRun();home=true;OpenBag(true);r.gear.items.Clear();
  r.gear.Add(15);r.gear.Add(15);r.gear.Add(15);
  Drag(pocket,pocket+V.right*Unit);TapAt(SplitButton(0).center);TapAt(SplitButton(3).center);
  Check("pocket-split",r.gear.At(Z.Pocket,1,0)?.qty==2&&r.gear.Count(15)==3);
  r.active=new Raid.Cache(r.x,true,-1,-1){opened=true};home=false;
  Drag(PocketRect.position+V.one*12+V.right*Unit,SourceGrid.position+V.one*12);
  Check("cache-split-dialog",splitMax==2);
  TapAt(SplitButton(3).center);
  Check("cache-split",r.gear.Count(15)==1&&r.active.items[0]==15&&r.active.items[1]==15);
  ResetRun();home=true;OpenBag(true);
  r.gear.items.Clear();r.gear.Receive(20,false,Z.Weapon);
  r.stash[11]=1;r.total=375;ArrangeStash();
  V blade=bankRects[11].center;TapAt(blade);TapAt(blade);
  Check("double-bank-weapon",r.weapon==11&&r.stash[20]==1&&r.stash[11]==0&&r.total==210);
  r.gear.Toggle(r.gear.At(Z.Weapon));
  Check("first-unarmed",!r.WarnUnarmed);
  r.hasDeparted=true;Visit(3);mouse=Dispatch.center;PlanClick();
  Check("unarmed-confirm",confirmUnarmed&&home&&!r.deployed);
  if(show)yield return Shot(982);
  mouse=CheckKit.center;PlanClick();
  Check("unarmed-return",!depot&&inventory&&home&&!confirmUnarmed);
  r.gear.items.Clear();
  for(int j=0;j<8;j++)r.gear.Add(0);
  var wire=r.gear.Find(0);
  Interact(ItemRect(wire).center,true,false,false,false);mouse=VaultGrid.center;
  Interact(mouse,false,false,true,false);
  Check("split-start",splitMax==8&&splitCount==8);
  for(int i=0;i<4;i++)TapAt(SplitButton(0).center);
  if(show)yield return Shot(981);
  TapAt(SplitButton(0).center);TapAt(SplitButton(3).center);
  Check("split-deposit",r.gear.Count(0)==5&&r.stash[0]==3&&r.total==345);
  ArrangeStash();Interact(bankRects[0].center,true,false,false,false);mouse=ItemRect(wire).center;
  Interact(mouse,false,false,true,false);
  Check("split-back",splitMax==3);TapAt(SplitButton(0).center);TapAt(SplitButton(0).center);
  TapAt(SplitButton(3).center);
  Check("split-withdraw",r.gear.Count(0)==6&&r.stash[0]==2&&r.total==300);
  Interact(bankRects[0].center,true,false,false,false);mouse=ItemRect(wire).center;
  StartSplit(Z.Pocket,0,0);TapAt(SplitButton(2).center);
  Check("split-cancel",r.gear.Count(0)==6&&r.stash[0]==2&&r.total==300);
  r.gear.Add(6);var scrap=r.gear.Find(6);
  Drag(ItemRect(wire).center,ItemRect(scrap).center);
  Check("pack-swap",wire.x==1&&scrap.x==0&&wire.qty==6&&r.gear.Valid());
  ArrangeStash();Drag(bankRects[20].center,ItemRect(scrap).center);
  Check("vault-swap-collision",r.stash[20]==1&&r.gear.Count(6)==1&&r.gear.Valid());
  Visit(3);mouse=Dispatch.center;PlanClick();mouse=GoBare.center;PlanClick();
  Check("unarmed-proceed",!home&&r.deployed&&r.weapon<0);
  ResetRun();home=false;OpenBag(true);
  r.gear.items.Clear();r.gear.Receive(20,false,Z.Weapon);
  r.active=new Raid.Cache(r.x,true,11,-1){opened=true};
  blade=WorldRect(0).center;TapAt(blade);TapAt(blade);
  Check("double-loot-weapon",r.weapon==20&&r.gear.Count(11)==1&&r.gear.Valid()&&r.active.Empty);
  ResetRun();home=true;OpenBag(true);
  r.gear.Add(0);r.gear.Add(0);
  Drag(ItemRect(r.gear.Find(0)).center,VaultGrid.center);TapAt(SplitButton(3).center);
  ArrangeStash();
  r.gear.Add(6);
  Drag(ItemRect(r.gear.Find(6)).center,bankRects[0].center);
  Check("occupied-swaps-one",r.gear.Count(6)==0&&r.stash[6]==1&&r.stash[0]==1&&r.gear.Count(0)==1);
  ArrangeStash();Drag(ItemRect(r.gear.Find(0)).center,bankRects[6].center);
  ArrangeStash();
  r.gear.Add(0);
  Drag(ItemRect(r.gear.Find(0)).center,bankRects[0].center);TapAt(SplitButton(3).center);
  Check("occupied-same-stack",r.stash[0]==3&&r.gear.Count(0)==0);
  ResetRun();home=true;OpenBag(true);r.gear.Add(0);r.gear.Add(0);
  Drag(ItemRect(r.gear.Find(0)).center,VaultGrid.center);TapAt(SplitButton(3).center);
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
  OpenBag(false);Visit(0);Press(TradeTab(1));Drag(EquipRect(Z.Weapon).center,Counter.center);
  Check("sale-worn-guard",salePending&&r.weapon==21);
  TapAt(SplitButton(3).center);Check("sale-worn",r.dollars==810&&r.weapon<0);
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
  string vaultKey="qa.grid."+System.Guid.NewGuid()+".";
  r=new Raid(0);r.Load(true,vaultKey);
  for(int i=0;i<Loadout.Book.Length;i++){r.stash[i]=1+i%4;r.total+=r.stash[i]*Loadout.Book[i].price;}
  ArrangeStash();
  ScrollVault(2);bool scrolled=TopRow==2&&bankRects[0].width==0;
  ScrollVault(0);Check("vault-wheel-row",scrolled&&bankRects[0].width==48);
  var oldOrigin=bankRects[0].center;
  int target=PageSize;while(!FitsStock(0,target))target++;
  Interact(oldOrigin,true,false,false,false);VaultPage(target/PageSize);
  Interact(StockRect(0,target).center,false,false,true,false);
  Check("page-drag",r.cells[0]==target+1&&r.stash[0]==1);
  VaultPage(0);
  r.gear.Receive(58,false,Z.Head);ArrangeStash();r.SaveHome();var savedCells=(int[])r.cells.Clone();
  r=new Raid(0);r.Load(true,vaultKey);ArrangeStash();Check("helm-reload",r.gear.Worn(Z.Head)==58);
  int seen=0;bool stable=true;
  for(stashPage=0;stashPage<pageCount;stashPage++){
   ArrangeStash();
   for(int i=0;i<bankRects.Length;i++){
    var b=bankRects[i];if(b.width==0)continue;
    seen++;stable&=savedCells[i]==r.cells[i]&&r.stash[i]==1+i%4&&b.width*b.height==Loadout.Book[i].Cells*48*48&&VaultGrid.Contains(b.center);
    for(int j=0;j<i;j++)if(bankRects[j].width>0)stable&=!b.Overlaps(bankRects[j]);
   }
   if(show&&stashPage==1)yield return Shot(1331);
  }
  Check("vault-all-pages-reload",stable&&seen==Loadout.Book.Length&&pageCount>1);
  for(int tab=1;tab<=4;tab++){
   TapAt(CategoryTab(tab).center);bool clean=filter==tab;int count=0;
   for(int pg=0;pg<pageCount;pg++){VaultPage(pg);
    for(int id=0;id<bankRects.Length;id++){
     clean&=savedCells[id]==r.cells[id];
     if(bankRects[id].width>0){count++;clean&=Category(id)==tab;}
    }
   }
   Check("vault-filter-"+tab,clean&&count==System.Array.FindAll(Loadout.Book,s=>Category(System.Array.IndexOf(Loadout.Book,s))==tab).Length);
   if(show&&tab==1)yield return Shot(1604);
  }
  TapAt(CategoryTab(5).center);
  bool sorted=filter==0;
  for(int id=0;id<bankRects.Length;id++)sorted&=r.stash[id]==1+id%4&&FitsStock(id,r.cells[id]-1);
  Check("vault-sort",sorted);
  var ordered=(int[])r.cells.Clone();r=new Raid(0);r.Load(true,vaultKey);LayoutVault();
  for(int i=0;i<ordered.Length;i++)sorted&=r.cells[i]==ordered[i]&&r.stash[i]==1+i%4;
  Check("vault-sorted-save",sorted);
  Raid.EraseTest(vaultKey);ResetRun();home=true;Visit(1);
  for(int i=0;i<28;i++){r.stash[i]=1+i%4;r.total+=r.stash[i]*Loadout.Book[i].price;}
  ArrangeStash();bool valid=true;
  for(int i=0;i<28;i++){
   var b=bankRects[i];valid&=b.width*b.height==Loadout.Book[i].Cells*48*48;
   for(int j=0;j<i;j++)valid&=!b.Overlaps(bankRects[j]);
  }
  Check("vault-192",valid&&pageCount==2);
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
  TapAt(SplitButton(2).center);Check("sale-popup-cancel",r.stash[22]==3&&r.dollars==0&&!salePending);
  TapAt(bankRects[22].center);TapAt(Pay.center);Check("sale-popup-button",salePending&&splitMax==3);
  TapAt(SplitButton(1).center);TapAt(SplitButton(3).center);
  Check("counter-quantity",r.stash[22]==1&&r.dollars==2960);
  tradeLock=0;Drag(EquipRect(Z.Weapon).center,Counter.center);TapAt(SplitButton(3).center);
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
  Check("walk-aid",r.heal>0&&r.velocity>0&&r.velocity<=72);
  r.Tick(.02f,new Raid.Keys{cancel=true});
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
