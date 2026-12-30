using UnityEngine;
public partial class Floodline {
 bool depot;
 int confirm=-1;
 Rect StationTab=>new Rect(315,39,139,43);
 Rect Delivery(int idx)=>new Rect(1096,260+idx*85,108,42);
 Rect StartPower=>new Rect(883,493,321,52);
 void DepotClick(){
  if(trading){TradeClick();return;}
  if(Bench.Contains(mouse)){planning=true;routeMenu=false;SelectZone(r.district);return;}
  if(!r.AtCamp||results)return;
  if(!trading&&StartPower.Contains(mouse)){
   if(r.RestorePower())Notice("발전기 가동  ·  보급품 구매 비용이 내려갔습니다.");
   else Notice("차단기 조사 후 반출하고 부품과 토큰을 준비하세요.");
  }
  for(int i=0;i<2&&!trading;i++)if(Delivery(i).Contains(mouse)){
   int id=i==0?0:2;
   if(r.Deliver(id))Notice(Loadout.Book[id].name+" 1개 납품 완료");
   else Notice(r.Need(id)?"창고에서 납품할 수 있는 부품이 없습니다.":"납품을 마쳤습니다.");
  }
 }
 void DrawStation(){
  if(trading){DrawTrade();return;}
  Pic("Workshop",44,115,784,517);
  Box(44,115,784,517,new Color(.01f,.03f,.04f,.45f));
  Pic("Randall",112,156,647,431,2,2,r.powered?3:2);
  Surface(new Rect(69,140,203,45),2);Label(69,147,203,r.powered?"전력 공급":"비상 전원",17,night);
  Caption(882,125,330,"폐역 발전기",25,ivory);
  Signal(5,new Rect(876,166,331,18));
  Caption(882,196,303,"수문 차단기 조사",16,silver);
  Caption(1030,196,160,r.report?"보고 완료":r.inspected&&r.district==0?"귀환 필요":"미조사",16,r.report?jade:gold,TextAnchor.MiddleRight);
  for(int i=0;i<2;i++){
   int id=i==0?0:2;Rect b=Delivery(i);
   Item(id,878,b.y-13,65);
   Caption(950,b.y-10,150,Loadout.Book[id].name,16,ivory);
   Caption(950,b.y+16,148,(i==0?r.copper+" / 2":r.coil+" / 1")+"   보유 "+r.stash[id],14,silver);
   Plate(b,r.Need(id)?"납품":"완료",r.AtCamp&&!results&&r.Need(id)&&r.Stocked(id));
  }
  Signal(9,new Rect(884,429,34,34));
  Caption(928,429,273,r.powered?"가동 중   ·   보급품 할인 적용":"복구 비용    3 토큰",17,amber);
  Plate(StartPower,r.powered?"복구 완료":"발전기 복구",r.CanPower);
  Caption(883,565,350,!r.AtCamp?"입구에서 시설을 관리할 수 있습니다.":r.powered?"작업대에서 시설을 확장하세요.":r.report?"부품을 납품해 전력을 복구하세요.":"침수림 수문 옆 차단기를 조사하세요.",15,ivory);
  Caption(883,599,350,r.report?"납품한 재료는 사망해도 유지됩니다.":"기록을 반출하면 3토큰을 받습니다.",15,silver);
  Control(Bench,"시설 관리    "+r.BuildCount+" / 36",1);
 }
 Rect Bench=>new Rect(277,558,315,57);
}
