using UnityEngine;
using static UnityEngine.Mathf;
using Z=Loadout.Zone;
using Thing=Loadout.Thing;

public partial class Floodline{
 Rect SourceGrid=>new Rect(882,165,5*Unit,3*Unit);
 bool ToWorld=>IsLoot&&SourceGrid.Contains(mouse);
 bool DropTarget(out Z z,out int x,out int y,out Rect preview){
  x=y=0;z=Z.Pocket;preview=default;
  bool into=Inside!=null&&InnerGrid.Contains(mouse);
  if(Inside!=null&&InnerPanel.Contains(mouse)&&!into)return false;
  if(!into)foreach(var area in wornSlots)if(EquipRect(area).Contains(mouse)){z=area;preview=EquipRect(area);return true;}
  if(into||PackRect.Contains(mouse))z=Z.Pack;
  else if(!ToWorld&&!PocketRect.Contains(mouse))return false;
  var b=ToWorld?SourceGrid:into?InnerGrid:Grid(z);
  int w=rot?grab.Info.h:grab.Info.w,h=rot?grab.Info.w:grab.Info.h;
  x=Max(0,FloorToInt((mouse.x-b.x)/Unit)-Min(w-1,(int)offset.x));
  y=Max(0,FloorToInt((mouse.y-b.y)/Unit)-Min(h-1,(int)offset.y));
  preview=new Rect(b.x+x*Unit,b.y+y*Unit,w*Unit,h*Unit);
  return true;
 }
 bool Transfer(Z area,int x,int y,bool preview){
  if(!r.CanEdit||grab==null)return false;
  if(ToWorld)return chosenLoot<0&&chosenBank<0&&r.Deposit(Nested(grab)?Inside:r.gear,grab,x,y,rot,preview);
  var target=Inside!=null&&InnerGrid.Contains(mouse)?Inside:r.gear;
  if(chosenBank>=0&&target!=r.gear)return false;
  if(chosenBank>=0||chosenLoot>=0){
   if(chosenBank>=0&&!r.AtCamp)return false;
   if(preview)return target.Receive(grab.id,grab.issued,area,x,y,rot,true);
   return chosenLoot>=0?r.Pick(chosenLoot,area,x,y,rot,target):r.Withdraw(chosenBank,area,x,y,rot);
  }
  return (Nested(grab)?Inside:r.gear).Shift(grab,target,area,x,y,rot,preview);
 }
 void FromSource(int id,bool issued){
  grab=new Thing(id,issued);rot=false;offset=Vector2.zero;downAt=mouse;
 }
 void DrawDrag(){
  if(DropTarget(out Z area,out int x,out int y,out Rect b)){
   bool ok=Transfer(area,x,y,true);
   Fill(b,ok?new Color(.26f,.78f,.51f,.25f):new Color(.86f,.21f,.15f,.31f));
   Rim(b,ok?jade:red,2);
   string msg=ok?(area>=Z.Weapon?"장착":"이동"):(area>=Z.Weapon&&area!=grab.Info.slot?"호환되지 않음":"공간 부족");
   Hint(msg,mouse.x,Clamp(mouse.y-104,100,610),145);
  }
  float w=(rot?grab.Info.h:grab.Info.w)*Unit,h=(rot?grab.Info.w:grab.Info.h)*Unit;
  DrawArt(grab.Info.picture,new Rect(mouse.x-w/2,mouse.y-h/2,w,h),rot,.91f);
 }
 void Rotate(Thing a){
  if(a==null||a.zone>=Z.Weapon||a.W==a.H||!r.CanEdit)return;
  if(!(Nested(a)?Inside:r.gear).Move(a,a.zone,a.x,a.y,!a.turned))Notice("회전할 공간이 부족합니다.");
 }
 void Act(int index){
  if(!r.CanEdit){Notice("현재 동작이 끝난 뒤 다시 시도하세요.");return;}
  bool ok=false;
  if(chosenBank>=0&&index==2&&r.AtCamp){
   if(confirm!=chosenBank){confirm=chosenBank;Notice("한 번 더 누르면 1개를 판매합니다.");return;}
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
   if(Nested(a)){
    if(index!=0)return;
    if(r.gear.Add(a.id,a.issued))ok=Inside.Remove(a);
   }else if(a.Loaded){Notice("먼저 안쪽 가방을 비워 주세요.");return;}
   else if(index==0){
    if(a.Info.Wearable)ok=r.gear.Toggle(a);
    else if(a.id>=13&&a.id<=15){
     ok=r.Use(a);
     if(ok)OpenBag(false);else {Notice("지금은 이 물품을 사용할 필요가 없습니다.");return;}
    }else {Rotate(a);return;}
   }else if(index==1&&!a.issued&&r.AtCamp)ok=r.ReturnToCamp(a);
   else if(index==2){if(a.zone==Z.Back&&r.gear.Used(Z.Pack)>0){Notice("배낭 속 물품을 모두 옮긴 후 내려놓으세요.");return;}ok=r.Leave(a);}
   else return;
  }else return;
  if(ok){Unselect();Sound("cloth",.35f);}
  else Notice("연속된 빈칸이 필요합니다. 가방을 벗으려면 짐부터 옮기세요.");
 }
 void Interact(Vector2 p,bool leftDown,bool rightDown,bool release,bool rotate){
  mouse=p;
  if(grab!=null&&rightDown){rotate=true;rightDown=false;}
  if(leftDown&&Inside!=null&&InnerClose.Contains(mouse)){innerBag=null;Unselect();return;}
  if(leftDown&&selectedItem!=null&&selectedItem.zone<Z.Weapon&&selectedItem.Info.slot==Z.Back&&InnerOpen.Contains(mouse)){
   ShowInside(selectedItem);return;
  }
  if(leftDown&&CloseRect.Contains(mouse)){OpenBag(false);return;}
  if(leftDown&&PlanTab.Contains(mouse)){
   Unselect();innerBag=null;depot=true;planning=!planning;alertUntil=0;
   planZone=r.district;planId=planZone*6+6;return;
  }
  if(planning&&leftDown&&StationTab.Contains(mouse)){depot=planning=false;return;}
  if(planning){if(leftDown)PlanClick();return;}
  if(leftDown&&StationTab.Contains(mouse)){planning=false;innerBag=null;Unselect();depot=!depot;alertUntil=0;return;}
  if(depot){if(leftDown)DepotClick();return;}
  if(selectedItem!=null&&!Nested(selectedItem)&&!r.gear.items.Contains(selectedItem)||chosenLoot>=0&&(!IsLoot||r.active.items[chosenLoot]<0))Unselect();
  if(rotate){
   if(grab!=null){rot=!rot;dragging=true;offset=new Vector2(offset.y,offset.x);}
   else Rotate(selectedItem??Under(mouse));
  }
  if(leftDown||rightDown){
   if(!results&&leftDown&&((chosenBank>=0||chosenLoot>=0||selectedItem!=null)||SortRect.Contains(mouse))){
    if(SortRect.Contains(mouse)){
     Unselect();if(!r.CanEdit||!r.gear.Sort())Notice("기존 배치를 유지했습니다.");else Sound("cloth",.4f);return;
    }
    for(int i=0;i<3;i++)if(ActionRect(i).Contains(mouse)){Act(i);return;}
   }
   Unselect();
   if(IsLoot){
    for(int i=0;i<r.active.items.Length;i++)if(WorldRect(i).Contains(mouse)&&r.active.items[i]>=0){chosenLoot=i;if(leftDown&&r.CanEdit){FromSource(r.active.items[i],r.active.issued||r.active.free[i]);rot=r.active.turned[i];offset=(mouse-WorldRect(i).position)/Unit;}return;}
   }else if(r.active==null){
    ArrangeStash();if(pageCount>1&&leftDown&&PageButton.Contains(mouse)){stashPage=(stashPage+1)%pageCount;return;}
    for(int id=0;id<r.stash.Length;id++)if(r.stash[id]>0&&bankRects[id].Contains(mouse)){chosenBank=id;if(leftDown&&r.CanEdit&&r.AtCamp)FromSource(id,false);return;}
   }
   selectedItem=Under(mouse);
   if(rightDown&&selectedItem!=null&&selectedItem.zone<Z.Weapon&&selectedItem.Info.slot==Z.Back){ShowInside(selectedItem);return;}
   if(leftDown&&selectedItem!=null&&r.CanEdit){
    grab=selectedItem;rot=grab.turned;downAt=mouse;
    offset=grab.zone>=Z.Weapon?Vector2.zero:(mouse-ItemRect(grab).position)/Unit;
   }
  }
  if(grab==null)return;
  if((mouse-downAt).sqrMagnitude>25)dragging=true;
  if(release){
   if(dragging){
    if(r.CanEdit&&DropTarget(out Z area,out int x,out int y,out _)&&Transfer(area,x,y,false))
     {Unselect();Sound("cloth",.43f);}
    else Notice("놓을 수 없는 위치입니다. 원래 자리로 돌렸습니다.");
   }
   else if(chosenLoot>=0&&IsLoot&&WorldRect(chosenLoot).Contains(mouse)){
    if(r.Pick(chosenLoot))Unselect();else Notice("연속된 빈칸이 부족합니다.");
   }
   dragging=false;grab=null;
  }
 }
 void ShowInside(Thing a){
  if(r.gear.Interior(a)!=null){innerBag=a;Unselect();}
 }
 void BagInput(){
  Interact(mouse,Input.GetMouseButtonDown(0),Input.GetMouseButtonDown(1),Input.GetMouseButtonUp(0),Down(14));
  if(!Input.GetMouseButton(0)){grab=null;dragging=false;}
 }
}
