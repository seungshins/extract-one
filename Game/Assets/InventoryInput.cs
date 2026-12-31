using UnityEngine;
using static UnityEngine.Mathf;
using Z=Loadout.Zone;
using Thing=Loadout.Thing;

public partial class Floodline{
 Rect SourceGrid=>new Rect(882,165,5*LootCell,3*LootCell);
 bool ToWorld=>IsLoot&&SourceGrid.Contains(mouse);
 bool DropTarget(out Z z,out int x,out int y,out Rect preview){
  x=y=0;z=Z.Pocket;preview=default;
  if(ToVault){
   ArrangeStash();
   preview=r.Stocked(grab.id)&&chosenBank<0&&bankPages[grab.id]==stashPage?bankRects[grab.id]:VisibleStock(grab.id,VaultDestination());return true;
  }
  bool into=Inside!=null&&InnerGrid.Contains(mouse);
  if(Inside!=null&&InnerPanel.Contains(mouse)&&!into)return false;
  if(!into)foreach(var area in wornSlots)if(EquipRect(area).Contains(mouse)){z=area;preview=EquipRect(area);return true;}
  if(into||PackRect.Contains(mouse))z=Z.Pack;
  else if(PouchRect.Contains(mouse))z=Z.Pouch;
  else if(!ToWorld&&!PocketRect.Contains(mouse))return false;
  var b=ToWorld?SourceGrid:into?InnerGrid:Grid(z);
  int w=rot?grab.Info.h:grab.Info.w,h=rot?grab.Info.w:grab.Info.h;
  int u=ToWorld?LootCell:Unit;
  x=Max(0,FloorToInt((mouse.x-b.x)/u)-Min(w-1,(int)offset.x));
  y=Max(0,FloorToInt((mouse.y-b.y)/u)-Min(h-1,(int)offset.y));
  preview=new Rect(b.x+x*u,b.y+y*u,w*u,h*u);
  return true;
 }
 // Both exchange directions use the same validation before either store commits.
 bool SwapExternal(Loadout bag,Thing outgoing,int slot,bool vault,Z zone,int x,int y,bool turn,bool preview,bool taking){
  if(outgoing==null||outgoing.Loaded||!bag.items.Contains(outgoing))return false;
  int id=vault?slot:r.active.items[slot];
  if(id<0||id==outgoing.id)return false;
  var incoming=new Thing(id,!vault&&(r.active.issued||r.active.free[slot]));
  if(vault){
   if(!r.AtCamp||!r.Stocked(id)||outgoing.issued)return false;
   int dest=taking?r.cells[id]-1:VaultDestination();
   bool pin=!r.Stocked(outgoing.id);
   if(pin&&!FitsStock(outgoing.id,dest,id))return false;
   if(!bag.Replace(outgoing,incoming,zone,x,y,turn,preview))return false;
   if(!preview){
    r.stash[id]--;r.stash[outgoing.id]+=outgoing.qty;
    r.total+=outgoing.qty*outgoing.Info.price-incoming.Info.price;
    if(pin){
     if(r.stash[id]>0)r.cells[id]=0;
     r.cells[outgoing.id]=dest+1;
    }
    LayoutVault();r.SaveHome();
   }
   return true;
  }
  var c=r.active;
  if(!c.opened||outgoing.qty!=1||c.issued)return false;
  var b=c.cells[slot];bool flip=taking?outgoing.turned:rot;
  var box=new RectInt(taking?b.x:dropX,taking?b.y:dropY,flip?outgoing.Info.h:outgoing.Info.w,flip?outgoing.Info.w:outgoing.Info.h);
  if(!c.Fits(box,slot))return false;
  incoming.reversed=taking?inverted:c.reversed[slot];
  if(!bag.Replace(outgoing,incoming,zone,x,y,turn,preview))return false;
  if(!preview){
   c.items[slot]=outgoing.id;c.mine[slot]=true;c.free[slot]=outgoing.issued;
   c.cells[slot]=box;c.turned[slot]=flip;c.reversed[slot]=taking?outgoing.reversed:inverted;
  }
  return true;
 }
 int dropX,dropY;
 bool Transfer(Z area,int x,int y,bool preview,bool equip=false){
  dropX=x;dropY=y;
  if(!r.CanEdit||grab==null)return false;
  if(!equip&&ToVault){
   foreach(var entry in sparePacks)if(VisibleStock(entry.id,entry.cell).Contains(mouse))return false;
   int dest=VaultDestination();
   if(chosenBank>=0)return MoveStock(chosenBank,dest,preview);
   int other=StockUnder();
   if(other>=0&&other!=grab.id)return SwapExternal(Nested(grab)?Inside:r.gear,grab,other,true,grab.zone,grab.x,grab.y,false,preview,false);
   if(StorageIssue(grab)!=null)return false;
   bool pin=!r.Stocked(grab.id);
   if(pin&&!FitsStock(grab.id,dest))return false;
   if(!pin)for(int i=0;i<bankRects.Length;i++)
    if(i!=grab.id&&bankRects[i].Contains(mouse))return false;
   var source=Nested(grab)?Inside:r.gear;
   if(preview)return source.items.Contains(grab);
   if(!r.ReturnToCamp(grab,source))return false;
   if(pin){r.cells[grab.id]=dest+1;r.SaveHome();}
   if(filter!=0){filter=Category(grab.id);stashPage=0;LayoutVault();}
   if(filter==0&&!pin&&bankRects[grab.id].width==0){stashPage=bankPages[grab.id];rowOffset=0;LayoutVault();}
   Notice(grab.Info.name+"   × "+grab.qty+"   창고 보관 완료");return true;
  }
  if(!equip&&ToWorld){
   if(chosenLoot<0&&chosenBank<0)for(int i=0;i<r.active.items.Length;i++)
    if(r.active.items[i]>=0&&WorldRect(i).Contains(mouse))
     return SwapExternal(Nested(grab)?Inside:r.gear,grab,i,false,grab.zone,grab.x,grab.y,r.active.turned[i],preview,false);
   int slot=System.Array.IndexOf(r.active.items,-1);
   bool stored=chosenLoot<0&&chosenBank<0&&r.Deposit(Nested(grab)?Inside:r.gear,grab,x,y,rot,preview);
   if(stored&&!preview)r.active.reversed[slot]=inverted;
   return stored;
  }
  var target=Inside!=null&&InnerGrid.Contains(mouse)?Inside:r.gear;

  if(chosenBank>=0||chosenLoot>=0){
   if(chosenBank>=0&&!r.AtCamp)return false;
   var old=target.At(area,x,y);
   if(old!=null&&!old.Accept(grab)&&old.id!=grab.id&&(area<Z.Weapon||!old.issued)){
    if(SwapExternal(target,old,chosenBank>=0?chosenBank:chosenLoot,chosenBank>=0,area,x,y,rot,preview,true))return true;
    if(area<Z.Weapon)return false;
   }
   if(chosenBank>=0&&target!=r.gear)return BankInside(chosenBank,area,x,y,preview);
   if(preview)return target.Receive(grab.id,grab.issued,area,x,y,rot,true);
   bool ok=chosenLoot>=0?r.Pick(chosenLoot,area,x,y,rot,target):r.Withdraw(chosenBank,area,x,y,rot);
   if(ok&&area<Z.Weapon)target.At(area,x,y).reversed=inverted;
   return ok;
  }
  if(r.packed.Contains(innerBag)&&target==Inside&&grab.issued)return false;
  bool shifted=(Nested(grab)?Inside:r.gear).Shift(grab,target,area,x,y,rot,preview);
  if(shifted&&!preview)grab.reversed=area<Z.Weapon&&inverted;
  return shifted;
 }
 void FromSource(int id,bool issued){
  grab=new Thing(id,issued);inverted=rot=false;offset=Vector2.zero;downAt=mouse;
 }
 bool PartDrag=>!results&&!trading&&!depot&&!planning&&!benchOpen&&grab!=null&&Arsenal.PartIndex(grab.id)>=0&&chosenLoot<0&&!grab.issued;
 bool FitsPart(Thing gun)=>gun!=null&&Arsenal.IsGun(gun.id)&&(Arsenal.Model(gun.id)==4)==(grab.id>=Arsenal.Photon);
 Rect WornPartDrop=>new Rect(46,InnerPanel.yMax+5,176,66);
 bool ShowWornDrop=>PartDrag&&Inside!=null&&FitsPart(r.gear.At(Z.Rifle))&&InnerPanel.Overlaps(EquipRect(Z.Rifle));
 Thing PartTarget(){
  if(!PartDrag)return null;
  if(ShowWornDrop&&WornPartDrop.Contains(mouse))return r.gear.At(Z.Rifle);
  var gun=Under(mouse);
  return FitsPart(gun)?gun:null;
 }
 void DrawDrag(){
  if(ShowWornDrop){
   var drop=WornPartDrop;Surface(drop,3,5);Rim(drop,jade,2);
   DrawArt(r.gear.At(Z.Rifle).Info.picture,Inset(drop,6));
  }
  if(PartDrag){
   foreach(var gun in r.gear.items)if(FitsPart(gun)&&(Inside==null||!InnerPanel.Overlaps(ItemRect(gun))))Rim(ItemRect(gun),jade,2);
   if(Inside!=null)foreach(var gun in Inside.items)if(FitsPart(gun))Rim(ItemRect(gun),jade,2);
  }
  if(PartTarget() is Thing target){
   int i=Arsenal.PartIndex(grab.id);
   bool same=Arsenal.Mod(target.id,i/2)==i%2+1;
   Rim(ShowWornDrop&&target.zone==Z.Rifle?WornPartDrop:ItemRect(target),same?gold:jade,2);
   Hint(same?"이미 장착 중":"파츠 장착",mouse.x,Clamp(mouse.y-104,100,610),161);
  }
  else if(Selling&&Counter.Contains(mouse))Rim(Counter,gold,3);
  else if(DropTarget(out Z area,out int x,out int y,out Rect b)){
   bool ok=Transfer(area,x,y,true);
   Fill(b,ok?new Color(.26f,.78f,.51f,.25f):new Color(.86f,.21f,.15f,.31f));
   Rim(b,ok?jade:red,2);
   string msg=ToVault?(ok?(chosenBank>=0?"자리 이동":"창고 보관"):"배치 불가"):ok?(area>=Z.Weapon?"장착":"이동"):(area>=Z.Weapon&&area!=grab.Info.slot?"호환되지 않음":"공간 부족");
   if(ok&&(ToVault&&StockUnder()>=0&&StockUnder()!=grab.id||!ToVault&&!ToWorld&&Under(mouse)!=null&&Under(mouse)!=grab||ToWorld&&System.Array.Exists(r.active.cells,b=>b.Contains(new Vector2Int(x,y)))))msg="교환";
   if(area==Z.Pouch)msg=ok?"사망 보호":grab.Info.Wearable?"장비 보관 불가":"빈칸 필요";
   Hint(msg,mouse.x,Clamp(mouse.y-104,100,610),145);
  }
  int size=ToWorld?LootCell:ToVault&&Wide?48:Unit;
  float w=(rot?grab.Info.h:grab.Info.w)*size,h=(rot?grab.Info.w:grab.Info.h)*size;
  Rect ghost=new Rect(mouse.x-offset.x*size,mouse.y-offset.y*size,w,h);
  if(DropTarget(out var zone,out _,out _,out var tile)&&zone<Z.Weapon&&tile.width>0)ghost=Inset(tile,3);
  DrawArt(grab.Info.picture,ghost,rot,.91f,inverted);
 }
 void Act(int index){
  if(!r.CanEdit){Notice("현재 동작이 끝난 뒤 다시 시도하세요.");return;}
  bool ok=false;
  if(chosenBank>=0&&index==2&&r.AtCamp){
   StartSale();return;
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
    StartSale();return;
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
  if(ok){Unselect();Sound("Place47",.35f);}
  else Notice("연속된 빈칸이 필요합니다. 가방을 벗으려면 짐부터 옮기세요.");
 }
 Thing lastTap,quickGear;
 float quickTime;
 Vector2 quickPoint;
 bool QuickEquip(Thing a,Loadout bag){
  if(!r.CanEdit||a==null||!a.Info.Wearable)return false;
  if(bag==r.gear)return bag.Toggle(a);
  var old=r.gear.At(a.Info.slot);
  if(old==null){
   if(!r.gear.Receive(a.id,a.issued,a.Info.slot))return false;
   bag.items.Remove(a);return true;
  }
  return bag.Shift(a,r.gear,a.Info.slot,0,0,false,false);
 }
 void Equipped(bool ok){
  if(ok){Unselect();r.SaveHome();Sound("Place47",.35f);}
  else Notice("교체할 장비를 놓을 공간이 부족합니다.");
 }

 float tapTime;
 Vector2 tapPoint;
 bool Usable(Thing a)=>a.id>=13&&a.id<=15||a.id==Arsenal.Serum||a.id==Arsenal.Smoke&&r.outdoor;
 void Consume(Thing a){
  if(r.Use(a,Nested(a)?Inside:r.gear))OpenBag(false);
  else Notice("지금은 이 물품을 사용할 필요가 없습니다.");
 }
 void Tap(Thing a){
  if(lastTap==a&&Time.unscaledTime-tapTime<=.36f&&(mouse-tapPoint).sqrMagnitude<144){
   lastTap=null;
   if(a.zone<Z.Weapon&&a.Info.slot==Z.Back)ShowInside(a);
   else if(Usable(a))Consume(a);
   else if(a.Info.Wearable)Equipped(QuickEquip(a,Nested(a)?Inside:r.gear));
   return;
  }
  lastTap=a;tapPoint=mouse;tapTime=Time.unscaledTime;
 }
 int splitMax,splitCount,splitX,splitY;
 Loadout splitBag,splitTarget;
 Raid.Cache splitCache;
 Rect SplitAll=>new Rect(732,339,82,43);
 Z splitArea;
 Rect SplitButton(int n)=>new Rect(464+n*92,442,80,42);
 bool SplitCarried(Z z,int x,int y){
  if(!r.CanEdit||grab.qty<2||z>=Z.Weapon)return false;
  splitBag=Nested(grab)?Inside:r.gear;
  splitTarget=Inside!=null&&InnerGrid.Contains(mouse)?Inside:r.gear;
  splitArea=z;splitX=x;splitY=y;
  if(ToWorld){
   splitCache=r.active;splitTarget=null;
   splitMax=splitCache.RoomFor(grab.id,x,y,rot,grab.qty);
  }else{
   var stack=splitTarget.At(z,x,y);
   if(stack!=null&&(stack==grab||stack.id!=grab.id||stack.issued!=grab.issued))return false;
   if(stack==null&&!splitTarget.Fits(new Thing(grab.id,grab.issued),z,x,y,rot))return false;
   splitMax=Min(grab.qty,grab.Limit-(stack?.qty??0));
  }
  splitCount=splitMax;dragging=floating=false;
  return splitMax>0;
 }
 bool StartSplit(Z z,int x,int y){
  if(!Wide||grab==null||!r.CanEdit)return false;
  splitCache=null;splitTarget=null;
  bool take=chosenBank>=0;
  if(take==ToVault)return false;
  splitBag=take?(Inside!=null&&InnerGrid.Contains(mouse)?Inside:r.gear):(Nested(grab)?Inside:r.gear);
  int n=take?r.stash[chosenBank]:grab.qty;
  if(n<2)return false;
  if(take&&grab.Limit==1){
   n=splitBag.LooseBatch(grab.id,z,x,y,rot,inverted,n,false);
   if(n<1)return false;
  }else if(take){
   var stack=splitBag.At(z,x,y);
   if(stack!=null&&!stack.Accept(grab)||stack==null&&!splitBag.Fits(grab,z,x,y,rot))return false;
   n=Min(n,grab.Limit-(stack?.qty??0));
  }else{
   int other=StockUnder();
   if(StorageIssue(grab)!=null||other>=0&&other!=grab.id||!r.Stocked(grab.id)&&!FitsStock(grab.id,VaultDestination()))return false;
   x=VaultDestination();
  }
  splitMax=n;splitCount=n;splitArea=z;splitX=x;splitY=y;
  dragging=floating=false;return true;
 }
 bool CommitSplit(){
  if(!r.CanEdit||splitCount<1||splitCount>splitMax||grab==null)return false;
  if(splitTarget!=null||splitCache!=null){
   if(!splitBag.items.Contains(grab)||grab.qty<splitCount)return false;
   if(splitCache!=null){
    if(r.active!=splitCache||!splitCache.opened||splitCache.RoomFor(grab.id,splitX,splitY,rot,splitCount)<splitCount)return false;
    for(int i=0;i<splitCount;i++){
     int index=System.Array.IndexOf(splitCache.items,-1);
     splitCache.Put(grab.id,splitX,splitY,rot,grab.issued,i==0,false,true);
     splitCache.reversed[index]=inverted;
    }
   }else{
    var part=new Thing(grab.id,grab.issued){zone=splitArea,x=splitX,y=splitY,qty=splitCount,turned=rot,reversed=inverted};
    var stack=splitTarget.At(splitArea,splitX,splitY);
    if(stack!=null){if(stack==grab||!stack.Accept(part))return false;stack.qty+=splitCount;}
    else if(splitTarget.Fits(part,splitArea,splitX,splitY,rot))splitTarget.items.Add(part);
    else return false;
   }
   if(grab.qty==splitCount)splitBag.items.Remove(grab);else grab.qty-=splitCount;
   r.SaveHome();return true;
  }
  if(!r.AtCamp)return false;
  if(chosenBank>=0){
   if(r.stash[chosenBank]<splitCount)return false;
   var a=new Thing(chosenBank){qty=splitCount,zone=splitArea,x=splitX,y=splitY,turned=rot,reversed=inverted};
   var stack=splitBag.At(splitArea,splitX,splitY);
   if(a.Limit==1){
    if(splitBag.LooseBatch(chosenBank,splitArea,splitX,splitY,rot,inverted,splitCount,true)!=splitCount)return false;
   }else if(stack!=null){if(!stack.Accept(a))return false;stack.qty+=splitCount;}
   else if(splitBag.Fits(a,splitArea,splitX,splitY,rot))splitBag.items.Add(a);
   else return false;
   r.stash[a.id]-=splitCount;r.total-=a.Info.price*splitCount;
  }else{
   if(!splitBag.items.Contains(grab)||grab.qty<splitCount||StorageIssue(grab)!=null)return false;
   if(!r.Stocked(grab.id))r.cells[grab.id]=splitX+1;
   else if(filter==0)stashPage=bankPages[grab.id];
   if(grab.qty==splitCount)splitBag.items.Remove(grab);else grab.qty-=splitCount;
   r.stash[grab.id]+=splitCount;r.total+=grab.Info.price*splitCount;
   if(filter!=0){filter=Category(grab.id);stashPage=0;}
  }
  LayoutVault();r.SaveHome();return true;
 }
 void DrawSplit(){
  Fill(new Rect(0,0,1280,720),new Color(0,0,0,.62f));
  Surface(new Rect(412,206,456,307),3,18);
  Item(grab.id,451,236,74);
  string direction=salePending?"판매":splitCache!=null?"현장 보관":splitTarget!=null?"나누기":chosenBank>=0?"반입":"보관";
  Caption(542,233,290,direction+"    /    "+grab.Info.name,19,ivory);
  string note=salePending?"개당 $ "+SalePrice.ToString("N0"): "이동할 수량을 선택하세요";
  if(salePending&&selectedItem!=null&&selectedItem.zone>=Z.Weapon)note+="   ·   착용 중";
  else if(salePending&&NeedFor(grab.id)!="")note+="   ·   "+NeedFor(grab.id)+" 납품용";
  Caption(542,269,295,note,15,silver);
  Box(453,321,374,1,seam);
  Text(461,345,255,splitCount+"   /   "+splitMax,24,gold);
  Control(SplitAll,"최대",0,splitCount<splitMax);
  Text(446,393,386,salePending?"판매 합계    $ "+(SalePrice*splitCount).ToString("N0"):"선택 수량    "+splitCount+"개",17,salePending?gold:jade);
  Control(SplitButton(0),"−",0,splitCount>1);Control(SplitButton(1),"+",0,splitCount<splitMax);
  Control(SplitButton(2),"취소");Control(SplitButton(3),salePending?"판매":"이동",1);
 }
 bool BankInside(int id,Z? area=null,int x=0,int y=0,bool preview=false){
  if(!Wide||!r.CanEdit||Inside==null||r.stash[id]<1||Loadout.Book[id].slot==Z.Back||
    !Inside.Receive(id,false,area,x,y,area.HasValue&&rot,preview))return false;
  if(!preview){r.stash[id]--;r.total-=Loadout.Book[id].price;r.SaveHome();}
  return true;
 }
 void Interact(Vector2 p,bool leftDown,bool rightDown,bool release,bool rotate,bool leftTurn=false){
  mouse=p;
  if(splitMax>0){
   if(rightDown)Unselect();
   else if(leftDown){
    if(SplitAll.Contains(p))splitCount=splitMax;
    if(SplitButton(0).Contains(p))splitCount=Max(1,splitCount-1);
    if(SplitButton(1).Contains(p))splitCount=Min(splitMax,splitCount+1);
    if(SplitButton(2).Contains(p))Unselect();
    if(SplitButton(3).Contains(p)){if(salePending){ConfirmSale();return;}if(CommitSplit())Sound("Place47",.43f);else Notice("수량 또는 공간이 부족합니다.");Unselect();}
   }
   return;
  }
  if(RefitAccess&&leftDown&&!dragging&&!floating&&grab==null&&RefitButton.Contains(p)){
   pendingGun=-1;
   if(r.GunId>=0)OpenMod(r.GunId,r.gear.At(Z.Rifle));
   else if(r.gear.items.Find(a=>Arsenal.IsGun(a.id)) is Thing carried)OpenMod(carried.id,carried);
   else if(BaseMenu&&home){Unselect();benchOpen=true;recipe=6;}
   else Notice("먼저 총기를 획득하세요.");
   return;
  }
  if(BaseMenu&&home&&!trading&&Inside==null&&leftDown&&ArsenalTab.Contains(p)){Unselect();benchOpen=true;recipe=6;return;}
  if(Wide&&leftDown&&Inside==null){
   for(int i=0;i<categories.Length;i++)if(CategoryTab(i).Contains(mouse)){SetCategory(i);return;}
   if(VaultTrack.Contains(mouse)){SlideVault();return;}
  }
  if(leftDown||rightDown||rotate)pendingGun=-1;
  if(leftDown&&quickGear!=null){
   var item=quickGear;quickGear=null;
   if(Time.unscaledTime-quickTime<=.38f&&(mouse-quickPoint).sqrMagnitude<144&&r.gear.items.Contains(item)){
    if(item.zone<Z.Weapon)Equipped(QuickEquip(item,r.gear));
    return;
   }
  }
  if(rightDown||rotate)quickGear=null;
  if(rightDown||rotate||leftDown&&Under(p)!=lastTap)lastTap=null;
  if(trading){
   if(leftDown&&CloseRect.Contains(mouse)){OpenBag(false);return;}
   for(int tab=0;tab<2;tab++)if(leftDown&&TradeTab(tab).Contains(mouse)){SetSide(tab);return;}
   if(!Selling){if(leftDown)TradeClick();return;}
   if(rightDown&&Under(mouse)?.Info.slot!=Z.Back){Unselect();return;}
   if(leftDown&&Counter.Contains(mouse)){CounterClick();return;}
   if(release&&grab!=null&&Counter.Contains(mouse)){
    dragging=floating=false;grab=null;StartSale();return;
   }
  }
  if(floating){
   if(rightDown||leftDown&&CloseRect.Contains(mouse)){Unselect();return;}
   if(leftDown){
    if(DropTarget(out var z,out int col,out int row,out _)&&Transfer(z,col,row,false)){
     var placed=grab;Unselect();if(Nested(placed)||r.gear.items.Contains(placed))selectedItem=placed;Sound("Place47",.43f);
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
  if(BaseMenu&&leftDown&&PlanTab.Contains(mouse)){
   trading=false;Unselect();innerBag=null;depot=true;planning=routeMenu=!routeMenu;alertUntil=0;
   planZone=routeMenu?r.DepartureZone:r.district;planId=planZone*6+6;confirmUnarmed=false;if(!routeMenu)Workshop();return;
  }
  if(planning&&leftDown&&StationTab.Contains(mouse)){routeMenu=depot=planning=false;return;}
  if(planning){if(leftDown)PlanClick();return;}
  if(BaseMenu&&leftDown&&StationTab.Contains(mouse)){trading=false;planning=false;innerBag=null;Unselect();depot=!depot;if(depot)Workshop();alertUntil=0;return;}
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
    floating=dragging=true;offset=new Vector2(a.W*.5f,a.H*.5f);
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
     Unselect();if(!r.CanEdit||!r.gear.Sort())Notice("기존 배치를 유지했습니다.");else Sound("Place47",.4f);return;
    }
    if(!Selling)for(int i=0;i<3;i++)if(ActionRect(i).Contains(mouse)){Act(i);return;}
   }
   Unselect();
   if(IsLoot){
    for(int i=0;i<r.active.items.Length;i++)if(WorldRect(i).Contains(mouse)&&r.active.items[i]>=0){chosenLoot=i;if(leftDown&&r.CanEdit){FromSource(r.active.items[i],r.active.issued||r.active.free[i]);rot=r.active.turned[i];inverted=r.active.reversed[i];offset=(mouse-WorldRect(i).position)/LootCell;}return;}
   }else if(Wide){
    ArrangeStash();
    if(!Selling&&r.CanEdit&&VaultGrid.Contains(mouse)){
     foreach(var pack in sparePacks)if(VisibleStock(pack.id,pack.cell).Contains(mouse)){
      innerBag=pack.bag??r.ReservePack(pack.id);lastExternal=pendingGun=-1;return;
     }
     int stock=StockUnder();
     if(stock>=0&&rightDown&&Loadout.Book[stock].slot==Z.Back){
      innerBag=r.ReservePack(stock);lastExternal=pendingGun=-1;return;
     }
     if(stock>=0&&leftDown&&Inside!=null&&Loadout.Book[stock].slot!=Z.Back&&
       stock==lastExternal&&Time.unscaledTime-quickTime<=.38f&&(mouse-quickPoint).sqrMagnitude<144){
      lastExternal=pendingGun=-1;if(!BankInside(stock))Notice("열린 배낭에 빈칸이 부족합니다.");return;
     }
    }
    for(int id=0;id<r.stash.Length;id++)if(r.stash[id]>0&&bankRects[id].Contains(mouse)){chosenBank=id;if(leftDown&&r.CanEdit&&r.AtCamp){FromSource(id,false);
     if(id==lastExternal&&grab.Info.Wearable&&Time.unscaledTime-quickTime<=.38f&&(mouse-quickPoint).sqrMagnitude<144){
      ExternalTap(true);grab=null;return;
     }offset=(mouse-bankRects[id].position)/(Wide?48:56);}return;}
   }
   selectedItem=Under(mouse);
   if(leftDown&&selectedItem!=null&&selectedItem==lastTap&&r.CanEdit&&!Selling&&
      Time.unscaledTime-tapTime<=.38f&&(mouse-tapPoint).sqrMagnitude<144){
    var a=selectedItem;
    if(IsLoot&&r.active.body){
     lastTap=null;pendingGun=-1;bool moved=false;
     for(int turn=0;turn<2&&!moved;turn++)for(int y=0;y<3&&!moved;y++)for(int x=0;x<5&&!moved;x++)
      moved=r.Deposit(Nested(a)?Inside:r.gear,a,x,y,turn==0?a.turned:!a.turned,false);
     if(moved){Unselect();Sound("Place47",.36f);}else Notice("시체에 보관할 수 없습니다.");
     return;
    }
    if(Inside!=null&&a.zone<Z.Weapon&&a.Info.slot!=Z.Back&&(!Nested(a)||r.packed.Contains(innerBag))){
     lastTap=null;pendingGun=-1;
     bool moved=Nested(a)?r.ReturnToCamp(a,Inside):
      (!a.issued||!r.packed.Contains(innerBag))&&Inside.Add(a.id,a.issued)&&r.gear.TakeOne(a);
     if(moved){Unselect();r.SaveHome();Sound("Place47",.36f);}else Notice("배낭에 옮길 수 없습니다.");
     return;
    }
   }
   if(rightDown&&selectedItem!=null&&selectedItem.zone<Z.Weapon&&selectedItem.Info.slot==Z.Back){ShowInside(selectedItem);return;}
   if(leftDown&&selectedItem!=null&&selectedItem==lastTap&&r.CanEdit&&!Selling&&
      selectedItem.Info.Wearable&&(selectedItem.Info.slot!=Z.Back||selectedItem.zone>=Z.Weapon)&&
      Time.unscaledTime-tapTime<=.38f&&(mouse-tapPoint).sqrMagnitude<144){
    lastTap=null;
    Equipped(QuickEquip(selectedItem,Nested(selectedItem)?Inside:r.gear));return;
   }
   if(leftDown&&selectedItem!=null&&selectedItem==lastTap&&selectedItem.zone<Z.Weapon&&
      selectedItem.Info.slot==Z.Back&&Time.unscaledTime-tapTime<=.55f){
    lastTap=null;ShowInside(selectedItem);return;
   }
   if(leftDown&&selectedItem!=null&&r.CanEdit){
    grab=selectedItem;rot=grab.turned;inverted=grab.reversed;downAt=mouse;
    var bounds=ItemRect(grab);
    offset=grab.zone>=Z.Weapon?new Vector2((mouse.x-bounds.x)*grab.W/bounds.width,(mouse.y-bounds.y)*grab.H/bounds.height):(mouse-bounds.position)/Unit;
   }
  }
  if(grab==null||floating)return;
  if((mouse-downAt).sqrMagnitude>(grab.Info.slot==Z.Back?144:25))dragging=true;
  if(release){
   if(!dragging&&Inside==null&&!(IsLoot&&r.active.body)&&RefitAccess&&Arsenal.IsGun(grab.id)&&chosenLoot<0&&
      (chosenBank>=0?bankRects[chosenBank].Contains(mouse):Under(mouse)==grab)&&pendingGun<0){
    pendingGun=grab.id;pendingItem=chosenBank>=0?null:grab;pendingUntil=Time.unscaledTime+.38f;
   }else pendingGun=-1;
   if(dragging){
    lastTap=null;
    if(PartTarget() is Thing target){
     int i=Arsenal.PartIndex(grab.id);
     bool same=Arsenal.Mod(target.id,i/2)==i%2+1;
     bool fitted=r.Refit(target.id,target,i/2,i%2+1,chosenBank<0?grab:null);
     Unselect();Notice(fitted?Loadout.Book[Arsenal.SocketPart(target.id,i/2,i%2+1)].name+" 장착 완료":same?"이미 장착한 부품입니다.":"지금은 장착할 수 없습니다.");return;
    }
    if(chosenBank<0&&chosenLoot<0&&grab.qty>1&&!ToVault&&DropTarget(out var dz,out int dx,out int dy,out _)&&SplitCarried(dz,dx,dy))return;
    if(Wide&&(grab.Limit>1||chosenBank>=0&&Under(mouse)==null)&&
       (chosenBank>=0?!ToVault&&r.stash[chosenBank]>1&&(Under(mouse)==null||Under(mouse).id==grab.id):ToVault&&grab.qty>1&&(StockUnder()<0||StockUnder()==grab.id))){
     if(!DropTarget(out var sz,out int sx,out int sy,out _)||sz>=Z.Weapon&&!Transfer(sz,sx,sy,false)||sz<Z.Weapon&&!StartSplit(sz,sx,sy)){
      Unselect();Notice("빈칸이나 같은 물품 위에 놓아 주세요.");
     }else if(sz>=Z.Weapon)Unselect();
     return;
    }
    if(r.CanEdit&&DropTarget(out Z area,out int x,out int y,out _)&&Transfer(area,x,y,false))
     {Unselect();Sound("Place47",.43f);}
    else Notice(ToVault?StorageIssue(grab)??"다른 물품과 겹칩니다. 빈칸에 놓으세요.":"놓을 수 없는 위치입니다. 원래 자리로 돌렸습니다.");
   }
   else if(chosenLoot>=0&&IsLoot&&WorldRect(chosenLoot).Contains(mouse)){
    int id=grab.id;var spec=grab.Info;
    if(Inside!=null&&r.Pick(chosenLoot,to:Inside)){r.full=0;Unselect();}
    else if(r.Pick(chosenLoot)){
     r.full=0;
     if(spec.Wearable&&r.active?.body!=true){
      quickGear=r.gear.items.FindLast(t=>t.id==id);quickPoint=mouse;quickTime=Time.unscaledTime;
     }
     Unselect();
    }else if(!spec.Wearable)Notice("연속된 빈칸이 부족합니다.");
    else ExternalTap(false);
   }
   else if(chosenBank>=0&&(Inside!=null||grab.Info.Wearable||Usable(grab))&&bankRects[chosenBank].Contains(mouse)){
    ExternalTap(true);
   }
   else if(grab==selectedItem&&grab!=null&&Under(mouse)==grab&&(!Selling||grab.Info.slot==Z.Back&&grab.zone<Z.Weapon))Tap(grab);
   dragging=false;grab=null;
  }
 }
 int lastExternal=-1;
 void ExternalTap(bool bank){
  int key=bank?chosenBank:Loadout.Book.Length+chosenLoot;
  if(key==lastExternal&&Time.unscaledTime-quickTime<=.38f&&(mouse-quickPoint).sqrMagnitude<144){
   lastExternal=-1;
   if(bank&&Usable(grab)){
    if(r.Withdraw(chosenBank)){Unselect();Sound("Place47",.36f);}
    else Notice("소지품에 빈칸이 부족합니다.");
    return;
   }
   Equipped(Transfer(grab.Info.slot,0,0,false,true));return;
  }
  lastExternal=key;quickPoint=mouse;quickTime=Time.unscaledTime;
 }
 void ShowInside(Thing a){
  if(r.gear.Interior(a)!=null){innerBag=a;Unselect();}
 }
 void BagInput(){
  if(!Input.GetMouseButton(0))dragTree=false;
  if(planning&&!routeMenu&&splitMax==0){
   if(dragTree){SlideTree();return;}
   float wheel=Input.mouseScrollDelta.y;
   if(wheel!=0){ScrollPlans(wheel<0?1:-1);return;}
  }
  if(splitMax>0&&Input.mouseScrollDelta.y!=0)splitCount=Clamp(splitCount+(Input.mouseScrollDelta.y>0?1:-1),1,splitMax);
  if(Wide&&splitMax==0){
   if(VaultGrid.Contains(mouse)&&Input.mouseScrollDelta.y!=0)ScrollVault(TopRow+(Input.mouseScrollDelta.y<0?2:-2));
   if(Input.GetMouseButton(0)&&VaultTrack.Contains(mouse))SlideVault();
  }
  bool down=Input.GetMouseButtonDown(0),up=Input.GetMouseButtonUp(0);
  var owner=r;
  owner.deferKit=home;
  try{
   Interact(mouse,down,Input.GetMouseButtonDown(1),up,Down(14)||Down(18)||Down(19),Down(18));
   if(home&&(up||down))owner.SaveHome();
  }finally{owner.deferKit=false;}
  if(!inventory)owner.FlushKit();
  if(splitMax==0&&!floating&&!Input.GetMouseButton(0)){grab=null;dragging=false;}
 }
}
