using UnityEngine;
public partial class Floodline {
 bool depot;
 int confirm=-1;
 Rect StationTab=>new Rect(315,39,139,43);
 Rect Delivery(int idx)=>new Rect(1096,260+idx*85,108,42);
 Rect StartPower=>new Rect(883,493,321,52);
 Rect Supply(int idx)=>new Rect(200+idx*264,588,92,43);
 void DepotClick(){
  if(trading&&mouse.x>850){
   ArrangeStash();
   if(pageCount>1&&PageButton.Contains(mouse)){Unselect();stashPage=(stashPage+1)%pageCount;return;}
   if(chosenBank>=0)for(int i=0;i<3;i++)if(ActionRect(i).Contains(mouse)){Act(i);return;}
   Unselect();
   for(int i=0;i<bankRects.Length;i++)if(bankRects[i].Contains(mouse)){chosenBank=i;return;}
   return;
  }
  if(!trading&&Bench.Contains(mouse)){planning=true;planZone=r.district;planId=6*(planZone+1);return;}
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
  for(int i=0;i<3;i++)if(Supply(i).Contains(mouse)){
   if(r.Buy(i+13))Notice(Loadout.Book[i+13].name+" 1개를 창고에 보관했습니다.");
   else Notice("보유 달러가 부족합니다.");
  }
 }
 void DrawStation(){
  bool home=r.AtCamp&&!results;
  Pic("Workshop",44,114,786,442,1,1,0,false,r.powered?Color.white:new Color(.65f,.75f,.86f));
  Signal(4,new Rect(62,132,195,46));
  Signal(r.powered?6:7,new Rect(83,141,25,27));
  Text(109,139,127,r.powered?"전력 공급":"비상 전원",16,ivory);
  Signal(4,new Rect(634,132,176,46));Text(638,139,166,"시설   "+r.BuildCount+" / 36",16,paper);
  for(int i=0;i<3;i++){
   Rect b=Supply(i);int id=13+i;
   DrawArt(Loadout.Book[id].picture,new Rect(b.x-152,576,57,66));
   Caption(b.x-93,577,99,i==0?"수통":i==1?"구급 키트":"붕대",15,ivory);
   Caption(b.x-93,605,96,"창고 "+r.stash[id],14,silver);
   Plate(b,"$ "+r.Cost(id),home&&r.dollars>=r.Cost(id));
  }
  if(trading){
   DrawRight();Box(65,438,740,101,ink);
   Text(85,448,690,"보급관 랜달    /    폐역 교역소",20,gold);
   Text(85,490,690,"“회수품은 오른쪽에서 골라. 다음 출격에 쓸 약은 아래에 있어.”",17,paper);return;
  }
  Caption(882,125,330,"폐역 발전기",25,ivory);
  Signal(5,new Rect(876,166,331,18));
  Caption(882,196,303,"수문 차단기 조사",16,silver);
  Caption(1030,196,160,r.report?"보고 완료":r.inspected&&r.district==0?"귀환 필요":"미조사",16,r.report?jade:gold,TextAnchor.MiddleRight);
  for(int i=0;i<2;i++){
   int id=i==0?0:2;Rect b=Delivery(i);
   Item(id,878,b.y-13,65);
   Caption(950,b.y-10,150,Loadout.Book[id].name,16,ivory);
   Caption(950,b.y+16,148,(i==0?r.copper+" / 2":r.coil+" / 1")+"   보유 "+r.stash[id],14,silver);
   Plate(b,r.Need(id)?"납품":"완료",home&&r.Need(id)&&r.Stocked(id));
  }
  Signal(9,new Rect(884,429,34,34));
  Caption(928,429,273,r.powered?"가동 중   ·   보급품 할인 적용":"복구 비용    3 토큰",17,amber);
  Plate(StartPower,r.powered?"복구 완료":"발전기 복구",r.CanPower);
  Caption(883,565,350,!home?"입구에서 시설을 관리할 수 있습니다.":r.powered?"작업대에서 시설을 확장하세요.":r.report?"부품을 납품해 전력을 복구하세요.":"침수림 수문 옆 차단기를 조사하세요.",15,ivory);
  Caption(883,599,350,r.report?"납품한 재료는 사망해도 유지됩니다.":"기록을 반출하면 3토큰을 받습니다.",15,silver);
  Plate(Bench,"작업대   ·   시설 관리",true,true);
 }
 Rect Bench=>new Rect(318,485,229,47);
}
