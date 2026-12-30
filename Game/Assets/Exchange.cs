using UnityEngine;
using System.Collections.Generic;
using static UnityEngine.Mathf;
using T=Loadout.Thing;
using B=Loadout;
public partial class Floodline{
 struct Lot{
  public int id,count;
  public T item;
  public B bag;
  public string origin;
  public Lot(int id,int qty,string location,T obj=null,B source=null){this.id=id;count=qty;origin=location;item=obj;bag=source;}
 }
 readonly List<Lot> lots=new();
 int side,lot,amount,receipt,sheet;
 bool salePending;
 float tradeLock;
 Rect TradeTab(int i)=>new Rect(444+i*130,123,124,48);
 Rect TradeSlot(int n)=>side==0?new Rect(445+n*131,211,125,150):new Rect(445+n%4*98,193+n/4*96,94,92);
 Rect Pay=>new Rect(894,557,305,60);
 Rect Quantity(int sign)=>new Rect(sign<0?895:1142,453,55,44);
 Rect Collect=>new Rect(449,556,374,55);
 Rect SheetButton=>new Rect(702,488,124,42);
 void ResetTrade(){side=lot=sheet=0;amount=1;receipt=-1;salePending=false;tradeLock=0;}
 void Market(){
  lots.Clear();
  if(side==0)foreach(int id in new[]{14,13,15})lots.Add(new Lot(id,99,"보급품"));
  if(side==1)for(int i=0;i<r.stash.Length;i++)if(r.Stocked(i))lots.Add(new Lot(i,r.stash[i],"창고"));
  if(side==2)foreach(var a in r.gear.items){
   lots.Add(new Lot(a.id,a.qty,a.issued?"지급품":a.zone>=B.Zone.Weapon?"착용 중":"소지품",a,r.gear));
   if(a.Loaded)foreach(var b in a.inner.items)lots.Add(new Lot(b.id,b.qty,"안쪽 가방",b,a.inner));
  }
  if(side==2)lots.Sort((x,y)=>x.item.issued.CompareTo(y.item.issued));
  sheet=Clamp(sheet,0,Max(0,(lots.Count-1)/12));lot=Clamp(lot,sheet*12,Max(sheet*12,lots.Count-1));
 }
 int Quote(int id)=>side==0?r.Cost(id):B.Book[id].price;
 string Warning(Lot l)=>l.item==null?null:StorageIssue(l.item);
 bool Protect(Lot l)=>side!=0&&(r.Need(l.id)||r.Wanted(l.id)!=""||l.item!=null&&l.item.zone>=B.Zone.Weapon);
 void TradeClick(){
  Market();
  for(int i=0;i<3;i++)if(TradeTab(i).Contains(mouse)){
   side=i;lot=sheet=0;amount=1;salePending=false;receipt=-1;alertUntil=0;return;
  }
  if(lots.Count==0)return;
  if(side!=0&&lots.Count>12&&SheetButton.Contains(mouse)){sheet=(sheet+1)%((lots.Count+11)/12);lot=12*sheet;amount=1;salePending=false;return;}
  for(int j=sheet*12;j<Min(lots.Count,12*(sheet+1));j++)if(TradeSlot(j%12).Contains(mouse)){
   lot=j;amount=1;salePending=false;alertUntil=0;return;
  }
  var l=lots[lot];
  if(side==0&&receipt>=0&&Collect.Contains(mouse)){
   if(r.Withdraw(receipt)){Notice("가방에 넣었습니다.   ·   휴대 "+r.gear.Count(receipt)+"개");if(!r.Stocked(receipt))receipt=-1;}
   else Notice("가방에 자리가 없어 창고에 보관했습니다.");return;
  }
  for(int sign=-1;sign<=1;sign+=2)if(Quantity(sign).Contains(mouse)){
   amount=Clamp(amount+sign,1,Min(99,l.count));salePending=false;return;
  }
  if(!Pay.Contains(mouse)||Time.unscaledTime<tradeLock)return;
  if(Warning(l)!=null){Notice(Warning(l));return;}
  if(Protect(l)&&!salePending){salePending=true;Notice("착용 장비 또는 시설 납품 물품입니다. 다시 눌러 판매를 확정하세요.");return;}
  int price=Quote(l.id)*amount;
  bool ok=side==0?r.Buy(l.id,amount):side==1?r.Sell(l.id,amount):r.SellCarried(l.item,l.bag,amount);
  if(!ok){Notice(price>r.dollars&&side==0?"달러가 부족합니다.":"거래할 수 없습니다.");return;}
  tradeLock=Time.unscaledTime+.4f;
  receipt=side==0?l.id:-1;
  Notice(B.Book[l.id].name+" × "+amount+(side==0?"   창고에 보관    − $ ":"   판매 완료    + $ ")+price);
  amount=1;salePending=false;Sound("cloth",.42f);
 }
 void DrawTrade(){
  Market();
  Surface(new Rect(43,115,375,521),0,19);
  Pic("Workshop",51,124,359,500);Box(51,124,359,500,new Color(.04f,.06f,.05f,.43f));
  Pic("Randall",-48,179,549,366,2,2,0);
  Surface(new Rect(53,534,355,90),3);
  Surface(new Rect(84,508,162,43),2);Label(84,514,162,"보급관 랜달",18,night);
  Text(59,566,341,side==0?"“급할 땐 붕대 한 장이 목숨값이지.”":"“제값은 쳐주지. 뭘 가져왔나?”",16,paper);
  for(int i=0;i<3;i++)Control(TradeTab(i),i==0?"구매":i==1?"창고 판매":"장비 판매",side==i?2:0);
  Surface(new Rect(862,116,365,521),3,22);
  if(lots.Count==0){Text(443,320,387,"판매할 물품이 없습니다.",18,silver);return;}
  for(int j=12*sheet;j<Min(lots.Count,12*(sheet+1));j++){
   var entry=lots[j];var b=TradeSlot(j%12);
   Surface(b,3);DrawArt(B.Book[entry.id].picture,Inset(b,14));
   Fill(new Rect(b.x+3,b.yMax-24,b.width-6,21),ink);
   Text(b.x,b.yMax-29,b.width,side==0?"$ "+Quote(entry.id):entry.origin+(entry.count>1?" ×"+entry.count:""),13,ivory);
   if(j==lot||b.Contains(mouse))Rim(Inset(b,2),j==lot?gold:ivory,2);
  }
  if(lots.Count>12)Control(SheetButton,(sheet+1)+" / "+((lots.Count+11)/12)+"  ›");
  if(side==0&&receipt>=0){Emblem(11,448,415,50);Caption(510,427,320,B.Book[receipt].name+"   창고 "+r.stash[receipt]+"개",16,paper);Control(Collect,"가방에 넣기   ·   1개",2);}
  var l=lots[lot];var info=B.Book[l.id];int price=amount*Quote(l.id);
  DrawArt(info.picture,new Rect(918,144,251,128));
  Text(875,286,340,info.name,23,paper);
  Text(870,332,350,info.detail,15,silver);
  Text(875,372,340,"창고 "+r.stash[l.id]+"    /    휴대 "+r.gear.Count(l.id)+"    /    개당 $ "+Quote(l.id),15,gold);
  string wanted=r.Need(l.id)?"발전기":r.Wanted(l.id);
  Text(875,406,340,Warning(l)??(wanted!=""?wanted+" 납품 재료":l.origin),14,Warning(l)!=null?red:mint);
  Control(Quantity(-1),"−",0,amount>1);Text(958,458,176,amount.ToString(),21,paper);Control(Quantity(1),"+",0,amount<Min(99,l.count));
  int after=r.dollars+(side==0?-price:price);
  Text(875,512,340,after<0?"$ "+(-after)+" 부족":"거래 후 잔액   $ "+after,16,after<0?red:ivory);
  Control(Pay,Warning(l)!=null?"판매 불가":(side==0?"구매":salePending?"판매 확정":"판매")+"    $ "+price,1,after>=0&&Warning(l)==null&&Time.unscaledTime>=tradeLock,20);
 }
}
