using UnityEngine;
public partial class Floodline {
 bool depot;
 int confirm=-1;
 Rect StationTab=>new Rect(315,39,139,43);
 Rect Delivery(int idx)=>new Rect(724,278+idx*91,94,40);
 Rect StartPower=>new Rect(490,576,328,49);
 Rect Supply(int idx)=>new Rect(1112,267+idx*100,100,43);
 void DepotClick(){
  if(!r.AtCamp||results)return;
  if(StartPower.Contains(mouse)){
   if(r.RestorePower())Notice("발전기 가동  ·  보급품 구매 비용이 내려갔습니다.");
   else Notice("차단기 조사 후 반출하고 부품과 토큰을 준비하세요.");
  }
  for(int i=0;i<2;i++)if(Delivery(i).Contains(mouse)){
   int id=i==0?0:2;
   if(r.Deliver(id))Notice(Loadout.Book[id].name+" 1개 납품 완료");
   else Notice(r.Need(id)?"창고에서 납품할 수 있는 부품이 없습니다.":"납품을 마쳤습니다.");
  }
  for(int i=0;i<3;i++)if(Supply(i).Contains(mouse)){
   if(r.Buy(i+13))Notice(Loadout.Book[i+13].name+" 1개를 창고에 보관했습니다.");
   else Notice("보유 달러가 부족합니다.");
  }
 }
 void DrawStation(){
  bool home=r.AtCamp&&!results;
  Caption(50,130,395,"01    폐역 발전기",22,ivory);
  Pic("Districts",50,187,391,237,2,3,5,false,r.powered?Color.white:new Color(.54f,.65f,.75f));
  Caption(50,452,392,(r.powered?"전력 공급":"전력 차단")+"    /    시설 "+r.BuildCount+" · 36",18,r.powered?jade:amber);
  Caption(50,515,404,r.powered?"전력 공급으로 보급품 가격이 낮아졌습니다.":r.report?"차단기 기록을 받았습니다. 부품을 납품하세요.":"수문 옆 차단기를 조사하고 살아서 돌아오세요.",15,ivory);
  Caption(50,557,404,"창고에 보관한 재료는 한 개씩 납품할 수 있습니다.",15,silver);
  Caption(50,591,404,"납품한 재료는 다음 출격에도 유지됩니다.",15,silver);
  Caption(490,130,330,"복구 임무",22,ivory);
  Caption(490,188,323,"차단기 조사",17,silver);
  Caption(635,188,183,r.report?"보고 완료":r.inspected?"귀환 필요":"미조사",17,r.report?jade:gold,TextAnchor.MiddleRight);
  Box(490,235,328,1,seam);
  for(int i=0;i<2;i++){
   int id=i==0?0:2;Rect b=Delivery(i);
   DrawArt(Loadout.Book[id].picture,new Rect(491,b.y-9,54,54));
   Caption(558,b.y-9,157,Loadout.Book[id].name,16,ivory);
   Caption(558,b.y+17,163,(i==0?r.copper+" / 2":r.coil+" / 1")+"    보유 "+r.stash[id],14,silver);
   ButtonSkin(b,r.Need(id)?"납품":"완료",home&&r.Need(id)&&r.Stocked(id));
  }
  Box(490,456,328,1,seam);
  Caption(490,473,328,"보고 보상     3 토큰",16,amber);
  Caption(490,516,328,home?"조립 비용     3 토큰":"입구에서만 조립할 수 있습니다.",15,silver);
  ButtonSkin(StartPower,r.powered?"복구 완료":"발전기 복구",r.CanPower);
  Caption(882,130,332,"역무실 보급",22,ivory);
  Caption(882,186,341,"$ "+r.dollars.ToString("N0")+"       "+r.tokens+" 토큰",18,amber);
  Box(882,235,332,1,seam);
  for(int i=0;i<3;i++){
   int id=i+13;var spec=Loadout.Book[id];var b=Supply(i);
   DrawArt(spec.picture,new Rect(882,b.y-8,58,58));
   Caption(957,b.y-11,154,spec.name,16,ivory);
   Caption(957,b.y+16,154,"창고 "+r.stash[id],14,silver);
   ButtonSkin(b,"$ "+r.Cost(id),home&&r.dollars>=r.Cost(id));
  }
  Caption(882,567,350,"구매한 물품은 창고에 보관됩니다.",15,silver);
  Caption(882,596,350,"장비창에서 반입하면 휴대할 수 있습니다.",15,silver);
 }
}
