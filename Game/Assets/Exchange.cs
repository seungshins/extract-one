using UnityEngine;
using static UnityEngine.Mathf;
using B=Loadout;
using T=Loadout.Thing;
public partial class Floodline{
 static readonly int[] supplies={14,13,15,Arsenal.Serum,Arsenal.BasicKnife,Arsenal.BasicSaber};
 int side,lot,amount=1,receipt=-1;
 bool salePending;
 float tradeLock;
 bool Selling=>trading&&side==1;
 Rect TradeTab(int i)=>i==0?StationTab:PlanTab;
 Rect TradeSlot(int n)=>new Rect(445+n%4*100,177+n/4*149,96,108);
 Rect Pay=>Selling?new Rect(1036,580,177,53):new Rect(894,557,305,60);
 Rect Quantity(int sign)=>Selling?new Rect(sign<0?866:967,590,42,37):new Rect(sign<0?895:1142,453,55,44);
 Rect Collect=>new Rect(449,556,374,55);
 Rect Counter=>new Rect(645,547,579,100);
 void ResetTrade(){tradeLock=0;SetSide(0);}
 void SetSide(int n){Unselect();innerBag=null;lastTap=null;side=n;lot=0;receipt=-1;alertUntil=0;}
 string SaleIssue(T a)=>a!=null&&(a.Loaded||a.zone==B.Zone.Back&&r.gear.Used(B.Zone.Pack)>0)?"먼저 가방을 비워 주세요.":null;
 void TradeClick(){
  for(int i=0;i<2;i++)if(TradeTab(i).Contains(mouse)){SetSide(i);return;}
  if(Selling){CounterClick();return;}
  for(int j=0;j<supplies.Length;j++)if(TradeSlot(j).Contains(mouse)){lot=j;amount=1;alertUntil=0;return;}
  if(receipt>=0&&Collect.Contains(mouse)){
   if(Arsenal.Basic(receipt)&&r.weapon<0&&r.Withdraw(receipt,B.Zone.Weapon)){
    Notice("장착 완료   ·   "+B.Book[receipt].name);if(!r.Stocked(receipt))receipt=-1;
   }else if(r.Withdraw(receipt)){Notice("가방에 넣었습니다.   ·   휴대 "+r.gear.Count(receipt)+"개");if(!r.Stocked(receipt))receipt=-1;}
   else Notice("가방에 자리가 없어 창고에 보관했습니다.");return;
  }
  if(Adjust(99)||!Pay.Contains(mouse)||Time.unscaledTime<tradeLock)return;
  int id=supplies[lot],price=r.Cost(id)*amount;
  if(!r.Buy(id,amount)){Notice("달러가 부족합니다.");return;}
  receipt=id;FinishTransaction(id,-price);
 }
 bool Adjust(int limit){
  for(int sign=-1;sign<=1;sign+=2)if(Quantity(sign).Contains(mouse)){
   amount=Clamp(amount+sign,1,Min(99,limit));salePending=false;return true;
  }
  return false;
 }
 void FinishTransaction(int id,int price){
  tradeLock=Time.unscaledTime+.4f;
  Notice(B.Book[id].name+" × "+amount+(price<0?"   창고에 보관    − $ ":"   판매 완료    + $ ")+Abs(price)+(price>=0&&Arsenal.VaultTokens(id)>0?"   +"+(amount*Arsenal.VaultTokens(id))+" 토큰":""));
  Unselect();Sound("cloth",.42f);
 }
 int SellId=>selectedItem?.id??chosenBank;
 int Available=>selectedItem?.qty??(chosenBank>=0?r.stash[chosenBank]:0);
 string NeedFor(int id)=>r.Need(id)?"발전기":r.Wanted(id);
 void CounterClick(){
  if(Pay.Contains(mouse)&&Time.unscaledTime>=tradeLock)StartSale();
 }
 void StartSale(){
  int id=SellId;
  if(id<0||Available<1||!r.AtCamp||!r.CanEdit)return;
  if(SaleIssue(selectedItem)!=null){Notice(SaleIssue(selectedItem));return;}
  grab=selectedItem??new T(id);dragging=floating=false;lastTap=null;lastExternal=-1;
  salePending=true;splitCount=1;splitMax=Available;
 }
 int SalePrice=>selectedItem==null?B.Book[SellId].price:Raid.Resale(selectedItem);
 void ConfirmSale(){
  int id=SellId;var a=selectedItem;
  int price=SalePrice*splitCount;
  if(splitCount>Available||!r.CanEdit||!r.AtCamp||SaleIssue(a)!=null||
     !(a==null?r.Sell(id,splitCount):r.SellCarried(a,Nested(a)?Inside:r.gear,splitCount))){
   Unselect();Notice("수량과 보유 위치를 다시 확인하세요.");return;
  }
  if(a==innerBag)innerBag=null;
  amount=splitCount;FinishTransaction(id,price);
 }
 void DrawCounter(int hover){
  Surface(Counter,0,12);
  var a=selectedItem??Under(mouse);int id=SellId;
  bool picked=id>=0;
  if(picked)a=selectedItem;else id=a?.id??hover;
  if(id<0){
   Emblem(0,670,560,72);Caption(766,562,428,"랜달의 매입대",20,gold);
   Caption(766,600,443,"장비 · 가방 · 창고에서 판매할 물건을 끌어 놓으세요.",15,paper);return;
  }
  int unit=a==null?B.Book[id].price:Raid.Resale(a);
  DrawArt(B.Book[id].picture,new Rect(660,558,84,35));
  Caption(753,555,221,B.Book[id].name+"  × "+(a?.qty??r.stash[id]),17,ivory);
  string where=a==null?"창고":a.issued?"지급품":Nested(a)?"안쪽 배낭":a.zone>=B.Zone.Weapon?"착용 중":"가방";
  Caption(660,595,200,where+"    개당 $ "+unit,15,silver);
  if(!picked){Caption(871,595,320,"여기로 끌어 놓거나 클릭해 선택",15,paper);return;}
  string need=NeedFor(id);
  Caption(962,546,249,SaleIssue(a)??(need!=""?need+" 납품용":""),13,gold,TextAnchor.MiddleRight);
  Control(Pay,"판매",1,SaleIssue(a)==null&&Time.unscaledTime>=tradeLock);
  int other=Under(mouse)?.id??hover;
  if(other>=0&&other!=id&&!dragging)Hint(B.Book[other].name,mouse.x,mouse.y-55,183);
 }
 void DrawTrade(){
  Surface(new Rect(43,115,375,521),0,19);
  Pic("Workshop",51,124,359,500);Box(51,124,359,500,new Color(.04f,.06f,.05f,.43f));
  Pic("Randall",-48,179,549,366,2,2,0);
  Surface(new Rect(53,534,355,90),3);
  Surface(new Rect(84,508,162,43),2);Label(84,514,162,"보급관 랜달",18,night);
  Text(59,566,341,"“급할 땐 붕대 한 장이 목숨값이지.”",16,paper);
  Caption(445,135,367,"보급품",22,ivory);
  Surface(new Rect(862,116,365,521),3,22);
  for(int j=0;j<supplies.Length;j++){
   var b=TradeSlot(j);int key=supplies[j];
   Surface(b,3);DrawArt(B.Book[key].picture,Inset(b,14));
   Fill(new Rect(b.x+3,b.yMax-24,b.width-6,21),ink);
   Text(b.x,b.yMax-29,b.width,"$ "+r.Cost(key),13,ivory);
   Text(b.x-3,b.yMax+4,b.width+6,B.Book[key].name,14,paper);
   if(j==lot||b.Contains(mouse))Rim(Inset(b,2),j==lot?gold:ivory,2);
  }
  if(receipt>=0){Emblem(11,448,481,50);Caption(510,493,320,B.Book[receipt].name+"   창고 "+r.stash[receipt]+"개",16,paper);Control(Collect,Arsenal.Basic(receipt)&&r.weapon<0?"바로 장착":"가방에 넣기   ·   1개",2);}
  int id=supplies[lot];var info=B.Book[id];int price=amount*r.Cost(id);
  DrawArt(info.picture,new Rect(918,144,251,128));
  Text(875,286,340,info.name,23,paper);Text(870,332,350,info.detail,15,silver);
  Text(875,372,340,"창고 "+r.stash[id]+"    /    휴대 "+r.gear.Count(id)+"    /    개당 $ "+r.Cost(id),15,gold);
  Control(Quantity(-1),"−",0,amount>1);Text(958,458,176,amount.ToString(),21,paper);Control(Quantity(1),"+",0,amount<99);
  int after=r.dollars-price;
  Text(875,512,340,after<0?"$ "+(-after)+" 부족":"거래 후 잔액   $ "+after,16,after<0?red:ivory);
  Control(Pay,"구매    $ "+price,1,after>=0&&Time.unscaledTime>=tradeLock,20);
 }
}
