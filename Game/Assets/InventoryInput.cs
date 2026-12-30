using UnityEngine;
using static UnityEngine.Mathf;
using Z=Loadout.Zone;
using Thing=Loadout.Thing;

public partial class Floodline{
 Rect SourceGrid=>new Rect(882,165,5*Unit,3*Unit);
 bool ToWorld=>IsLoot&&SourceGrid.Contains(mouse);
 bool DropTarget(out Z z,out int x,out int y,out Rect preview){
  x=y=0;z=Z.Pocket;preview=default;
  if(ToVault){
   ArrangeStash();
   preview=r.Stocked(grab.id)&&chosenBank<0?bankRects[grab.id]:StockRect(grab.id,VaultDestination());return true;
  }
  bool into=Inside!=null&&InnerGrid.Contains(mouse);
  if(Inside!=null&&InnerPanel.Contains(mouse)&&!into)return false;
  if(!into)foreach(var area in wornSlots)if(EquipRect(area).Contains(mouse)){z=area;preview=EquipRect(area);return true;}
  if(into||PackRect.Contains(mouse))z=Z.Pack;
  else if(PouchRect.Contains(mouse))z=Z.Pouch;
  else if(!ToWorld&&!PocketRect.Contains(mouse))return false;
  var b=ToWorld?SourceGrid:into?InnerGrid:Grid(z);
  int w=rot?grab.Info.h:grab.Info.w,h=rot?grab.Info.w:grab.Info.h;
  int u=ToWorld?Unit:CellSize(z);
  x=Max(0,FloorToInt((mouse.x-b.x)/u)-Min(w-1,(int)offset.x));
  y=Max(0,FloorToInt((mouse.y-b.y)/u)-Min(h-1,(int)offset.y));
  preview=new Rect(b.x+x*u,b.y+y*u,w*u,h*u);
  return true;
 }
 bool Transfer(Z area,int x,int y,bool preview){
  if(!r.CanEdit||grab==null)return false;
  if(ToVault){
   int dest=VaultDestination();
   if(chosenBank>=0)return MoveStock(chosenBank,dest,preview);
   if(StorageIssue(grab)!=null)return false;
   bool pin=!r.Stocked(grab.id);
   if(pin&&!FitsStock(grab.id,dest))return false;
   if(!pin)for(int i=0;i<bankRects.Length;i++)
    if(i!=grab.id&&bankRects[i].Contains(mouse))return false;
   var source=Nested(grab)?Inside:r.gear;
   if(preview)return source.items.Contains(grab);
   if(!r.ReturnToCamp(grab,source))return false;
   if(pin){r.cells[grab.id]=dest+1;r.SaveHome();}
   Notice(grab.Info.name+"   × "+grab.qty+"   창고 보관 완료");return true;
  }
  if(ToWorld){
   int slot=System.Array.IndexOf(r.active.items,-1);
   bool stored=chosenLoot<0&&chosenBank<0&&r.Deposit(Nested(grab)?Inside:r.gear,grab,x,y,rot,preview);
   if(stored&&!preview)r.active.reversed[slot]=inverted;
   return stored;
  }
  var target=Inside!=null&&InnerGrid.Contains(mouse)?Inside:r.gear;
  if(chosenBank>=0&&target!=r.gear)return false;
  if(chosenBank>=0||chosenLoot>=0){
   if(chosenBank>=0&&!r.AtCamp)return false;
   if(preview)return target.Receive(grab.id,grab.issued,area,x,y,rot,true);
   bool ok=chosenLoot>=0?r.Pick(chosenLoot,area,x,y,rot,target):r.Withdraw(chosenBank,area,x,y,rot);
   if(ok&&area<Z.Weapon)target.At(area,x,y).reversed=inverted;
   return ok;
  }
  bool shifted=(Nested(grab)?Inside:r.gear).Shift(grab,target,area,x,y,rot,preview);
  if(shifted&&!preview)grab.reversed=area<Z.Weapon&&inverted;
  return shifted;
 }
 void FromSource(int id,bool issued){
  grab=new Thing(id,issued);inverted=rot=false;offset=Vector2.zero;downAt=mouse;
 }
 void DrawDrag(){
  if(Selling&&Counter.Contains(mouse))Rim(Counter,gold,3);
  else if(DropTarget(out Z area,out int x,out int y,out Rect b)){
   bool ok=Transfer(area,x,y,true);
   Fill(b,ok?new Color(.26f,.78f,.51f,.25f):new Color(.86f,.21f,.15f,.31f));
   Rim(b,ok?jade:red,2);
   string msg=ToVault?(ok?(chosenBank>=0?"자리 이동":"창고 보관"):"배치 불가"):ok?(area>=Z.Weapon?"장착":"이동"):(area>=Z.Weapon&&area!=grab.Info.slot?"호환되지 않음":"공간 부족");
   if(area==Z.Pouch)msg=ok?"사망 보호":grab.Info.Wearable?"장비 보관 불가":"빈칸 필요";
   Hint(msg,mouse.x,Clamp(mouse.y-104,100,610),145);
  }
  int size=PouchRect.Contains(mouse)||PocketRect.Contains(mouse)?SmallCell:Unit;
  float w=(rot?grab.Info.h:grab.Info.w)*size,h=(rot?grab.Info.w:grab.Info.h)*size;
  DrawArt(grab.Info.picture,new Rect(mouse.x-w/2,mouse.y-h/2,w,h),rot,.91f,inverted);
 }
 void Act(int index){
  if(!r.CanEdit){Notice("현재 동작이 끝난 뒤 다시 시도하세요.");return;}
  bool ok=false;
  if(chosenBank>=0&&index==2&&r.AtCamp){
   if(confirm!=chosenBank){
    confirm=chosenBank;string need=r.Need(chosenBank)?"발전기":r.Wanted(chosenBank);
    Notice((need!=""?need+" 납품 재료   ·   ":"")+"한 번 더 누르면 1개를 판매합니다.");return;
   }
   ok=r.Sell(chosenBank);if(ok)Notice("판매 완료    + $ "+Loadout.Book[chosenBank].price);
  }else if(chosenBank>=0&&index<=1){
   if(!r.AtCamp){Notice("입구에서만 반입할 수 있습니다.");return;}
   if(index==1&&!Loadout.Book[chosenBank].Wearable)return;
   ok=r.Withdraw(chosenBank,index==1?Loadout.Book[chosenBank].slot:(Z?)null);
  }else if(chosenLoot>=0&&index<=1&&IsLoot){
   var data=Loadout.Book[r.active.items[chosenLoot]];if(index==1&&!data.Wearable)return;
   ok=r.Pick(chosenLoot,index==1?data.slot:(Z?)null);
  }else if(selectedItem!=null){
   var a=selectedItem;
   if(Wide&&index==2){
    string issue=SaleIssue(a);if(issue!=null){Notice(issue);return;}
    if(confirm!=a.id){confirm=a.id;Notice(a.Info.name+"   × "+a.qty+"   $ "+(a.qty*Raid.Resale(a))+"   판매할까요?");return;}
    ok=r.SellCarried(a,Nested(a)?Inside:r.gear,a.qty);
    if(ok)Notice("판매 완료    + $ "+a.qty*Raid.Resale(a));
   }else if(Wide&&index==1&&!a.issued)ok=r.ReturnToCamp(a,Nested(a)?Inside:r.gear);
   else if(Nested(a)&&index==1&&Usable(a)){Consume(a);return;}
   else if(Nested(a)){
    if(index!=0)return;
    if(r.gear.Add(a.id,a.issued))ok=Inside.TakeOne(a);
   }else if(a.Loaded){Notice("먼저 안쪽 가방을 비워 주세요.");return;}
   else if(index==0){
    if(a.Info.Wearable)ok=r.gear.Toggle(a);
    else if(Usable(a)){Consume(a);return;}else return;
   }else if(index==1&&!a.issued&&r.AtCamp)ok=r.ReturnToCamp(a);
   else if(index==2&&!home){if(a.zone==Z.Back&&r.gear.Used(Z.Pack)>0){Notice("배낭 속 물품을 모두 옮긴 후 내려놓으세요.");return;}ok=r.Leave(a);}
   else return;
  }else return;
  if(ok){Unselect();Sound("cloth",.35f);}
  else Notice("연속된 빈칸이 필요합니다. 가방을 벗으려면 짐부터 옮기세요.");
 }
 Thing lastTap;
 float tapTime;
 Vector2 tapPoint;
 bool Usable(Thing a)=>a.id>=13&&a.id<=15;
 void Consume(Thing a){
  if(r.Use(a,Nested(a)?Inside:r.gear))OpenBag(false);
  else Notice("지금은 이 물품을 사용할 필요가 없습니다.");
 }
 void Tap(Thing a){
  if(lastTap==a&&Time.unscaledTime-tapTime<=.36f&&(mouse-tapPoint).sqrMagnitude<144){
   lastTap=null;
   if(a.zone<Z.Weapon&&a.Info.slot==Z.Back)ShowInside(a);
   else if(Usable(a))Consume(a);
   else if(a.Info.Wearable&&!Nested(a))Act(0);
   return;
  }
  lastTap=a;tapPoint=mouse;tapTime=Time.unscaledTime;
 }
 void Interact(Vector2 p,bool leftDown,bool rightDown,bool release,bool rotate,bool leftTurn=false){
  mouse=p;
  if(rightDown||rotate||leftDown&&Under(p)!=lastTap)lastTap=null;
  if(trading){
   if(leftDown&&CloseRect.Contains(mouse)){OpenBag(false);return;}
   for(int tab=0;tab<2;tab++)if(leftDown&&TradeTab(tab).Contains(mouse)){SetSide(tab);return;}
   if(!Selling){if(leftDown)TradeClick();return;}
   if(rightDown&&Under(mouse)?.Info.slot!=Z.Back){Unselect();return;}
   if(leftDown&&Counter.Contains(mouse)){CounterClick();return;}
   if(release&&grab!=null&&Counter.Contains(mouse)){
    dragging=floating=false;grab=null;lastTap=null;amount=1;salePending=false;return;
   }
  }
  if(floating){
   if(rightDown||leftDown&&CloseRect.Contains(mouse)){Unselect();return;}
   if(leftDown){
    if(DropTarget(out var z,out int col,out int row,out _)&&Transfer(z,col,row,false)){
     var placed=grab;Unselect();if(Nested(placed)||r.gear.items.Contains(placed))selectedItem=placed;Sound("cloth",.43f);
    }else Notice(ToVault?StorageIssue(grab)??"다른 물품과 겹칩니다. 빈칸에 놓으세요.":"빈칸에 놓거나 우클릭으로 취소하세요.");
    return;
   }
  }
  if(grab!=null&&rightDown){rotate=true;rightDown=false;}
  if(leftDown&&Inside!=null&&InnerClose.Contains(mouse)){innerBag=null;Unselect();return;}
  if(!Selling&&leftDown&&selectedItem!=null&&selectedItem.zone<Z.Weapon&&selectedItem.Info.slot==Z.Back&&InnerOpen.Contains(mouse)){
   ShowInside(selectedItem);return;
  }
  if(leftDown&&CloseRect.Contains(mouse)){OpenBag(false);return;}
  if(leftDown&&PlanTab.Contains(mouse)){
   trading=false;Unselect();innerBag=null;depot=true;planning=routeMenu=!routeMenu;alertUntil=0;
   planZone=r.district;planId=planZone*6+6;RevealPlan();return;
  }
  if(planning&&leftDown&&StationTab.Contains(mouse)){routeMenu=depot=planning=false;return;}
  if(planning){if(leftDown)PlanClick();return;}
  if(leftDown&&StationTab.Contains(mouse)){trading=false;planning=false;innerBag=null;Unselect();depot=!depot;alertUntil=0;return;}
  if(depot&&!Selling){if(leftDown)DepotClick();return;}
  if(home&&!Selling&&leftDown&&grab==null&&r.gear.pouchSize<8&&ExpandRect.Contains(mouse)&&!(Inside!=null&&InnerPanel.Contains(mouse))){
   Notice(r.ExpandPouch()?"파우치 확장 완료    "+r.gear.pouchSize+" / 8":"토큰이 부족하거나 작업 중입니다.");return;
  }
  if(selectedItem!=null&&!Nested(selectedItem)&&!r.gear.items.Contains(selectedItem)||chosenLoot>=0&&(!IsLoot||r.active.items[chosenLoot]<0))Unselect();
  if(!Selling&&leftDown&&CanTurn(selectedItem)&&TurnButton.Contains(mouse)){rotate=true;leftDown=false;lastTap=null;}
  if(Selling)rotate=false;
  if(rotate&&grab==null&&r.CanEdit){
   var a=selectedItem??Under(mouse);
   if(CanTurn(a)){
    Unselect();selectedItem=grab=a;rot=a.turned;inverted=a.reversed;
    floating=dragging=true;offset=new Vector2((a.W-1)/2,(a.H-1)/2);
   }
  }
  if(rotate){
   if(grab!=null){
    if(grab.Info.w!=grab.Info.h||Usable(grab)){inverted^=rot!=leftTurn;rot=!rot;dragging=true;offset=new Vector2(offset.y,offset.x);}
   }
  }
  if(leftDown||rightDown){
   if(!results&&leftDown&&((chosenBank>=0||chosenLoot>=0||selectedItem!=null)||SortRect.Contains(mouse))){
    if(SortRect.Contains(mouse)){
     Unselect();if(!r.CanEdit||!r.gear.Sort())Notice("기존 배치를 유지했습니다.");else Sound("cloth",.4f);return;
    }
    if(!Selling)for(int i=0;i<3;i++)if(ActionRect(i).Contains(mouse)){Act(i);return;}
   }
   Unselect();
   if(IsLoot){
    for(int i=0;i<r.active.items.Length;i++)if(WorldRect(i).Contains(mouse)&&r.active.items[i]>=0){chosenLoot=i;if(leftDown&&r.CanEdit){FromSource(r.active.items[i],r.active.issued||r.active.free[i]);rot=r.active.turned[i];inverted=r.active.reversed[i];offset=(mouse-WorldRect(i).position)/Unit;}return;}
   }else if(r.active==null){
    ArrangeStash();if(pageCount>1&&leftDown&&PageButton.Contains(mouse)){stashPage=(stashPage+1)%pageCount;return;}
    for(int id=0;id<r.stash.Length;id++)if(r.stash[id]>0&&bankRects[id].Contains(mouse)){chosenBank=id;if(leftDown&&r.CanEdit&&r.AtCamp){FromSource(id,false);offset=(mouse-bankRects[id].position)/(Wide?48:56);}return;}
   }
   selectedItem=Under(mouse);
   if(rightDown&&selectedItem!=null&&selectedItem.zone<Z.Weapon&&selectedItem.Info.slot==Z.Back){ShowInside(selectedItem);return;}
   if(leftDown&&selectedItem!=null&&selectedItem==lastTap&&selectedItem.zone<Z.Weapon&&
      selectedItem.Info.slot==Z.Back&&Time.unscaledTime-tapTime<=.55f){
    lastTap=null;ShowInside(selectedItem);return;
   }
   if(leftDown&&selectedItem!=null&&r.CanEdit){
    grab=selectedItem;rot=grab.turned;inverted=grab.reversed;downAt=mouse;
    offset=grab.zone>=Z.Weapon?Vector2.zero:(mouse-ItemRect(grab).position)/CellSize(grab.zone);
   }
  }
  if(grab==null||floating)return;
  if((mouse-downAt).sqrMagnitude>(grab.Info.slot==Z.Back?144:25))dragging=true;
  if(release){
   if(dragging){
    lastTap=null;
    if(r.CanEdit&&DropTarget(out Z area,out int x,out int y,out _)&&Transfer(area,x,y,false))
     {Unselect();Sound("cloth",.43f);}
    else Notice(ToVault?StorageIssue(grab)??"다른 물품과 겹칩니다. 빈칸에 놓으세요.":"놓을 수 없는 위치입니다. 원래 자리로 돌렸습니다.");
   }
   else if(chosenLoot>=0&&IsLoot&&WorldRect(chosenLoot).Contains(mouse)){
    if(r.Pick(chosenLoot))Unselect();else Notice("연속된 빈칸이 부족합니다.");
   }
   else if(grab==selectedItem&&grab!=null&&Under(mouse)==grab&&(!Selling||grab.Info.slot==Z.Back&&grab.zone<Z.Weapon))Tap(grab);
   dragging=false;grab=null;
  }
 }
 void ShowInside(Thing a){
  if(r.gear.Interior(a)!=null){innerBag=a;Unselect();}
 }
 void BagInput(){
  if(!Input.GetMouseButton(0)||!planning||routeMenu)scrollingPlans=false;
  if(scrollingPlans){firstPlan=1+Mathf.RoundToInt(31*Mathf.InverseLerp(222,575,mouse.y));return;}
  if(planning&&!routeMenu&&Input.mouseScrollDelta.y!=0)ScrollPlans(Input.mouseScrollDelta.y>0?-1:1);
  Interact(mouse,Input.GetMouseButtonDown(0),Input.GetMouseButtonDown(1),Input.GetMouseButtonUp(0),Down(14)||Down(18)||Down(19),Down(18));
  if(home&&(Input.GetMouseButtonUp(0)||Input.GetMouseButtonDown(0)))r.SaveHome();
  if(!floating&&!Input.GetMouseButton(0)){grab=null;dragging=false;}
 }
}
