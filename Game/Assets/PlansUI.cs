using UnityEngine;
public partial class Floodline {
 bool planning,routeMenu;
 void SelectZone(int z){
  planZone=z;planId=z*6+1;
  for(int priority=0;priority<2;priority++)for(int i=z*6+1;i<=z*6+6;i++){
   if(r.Built(i))continue;
   if(priority==0&&(i==1?!r.Stocked(0)&&!r.Stocked(2):!r.Ready(i)||!r.Stocked(Raid.Plans[i].part)))continue;
   planId=i;return;
  }
 }
 void Timetable(){
  int z=planZone;
  Surface(new Rect(50,200,730,425),3,18);
  Pic(z==0?"forest":"Districts",62,212,706,269,z==0?1:2,z==0?1:3,z==0?0:z-1);
  Surface(new Rect(80,230,230,54),2);Label(80,239,230,Raid.Areas[z],22,night);
  Box(146,550,538,4,brass);
  for(int i=0;i<3;i++){float x=146+269*i;Emblem(i==2?3:10,x-19,530,38);Text(x-96,577,192,Raid.Rooms[z,i],16,paper);}
  Emblem(9,827,201,57);Caption(900,214,317,"동쪽 탈출    /    "+Raid.Areas[z],20,gold);
  Caption(827,278,389,"주요 반출품",17,silver);
  for(int i=0;i<6;i++)Item(Raid.Finds[z,i],825+i*64,317,54);
  Caption(827,393,390,"공격 "+r.damage+"    방어 "+r.protection+"    가방 "+r.slots+" / "+r.gear.Capacity,17,paper);
  Caption(827,435,390,"구급 키트 "+r.gear.Count(14)+"    붕대 "+r.gear.Count(15)+"    수통 "+r.gear.Count(13),17,paper);
  bool open=r.Unlocked(z);
  Caption(827,489,394,open?"반출에 실패하면 휴대품을 잃습니다.":Raid.Plans[z*6].name+" 건설 필요",16,open?silver:gold);
  Control(Dispatch,open?Raid.Areas[z]+" 출격":"공방에서 해금 조건 보기",1,r.AtCamp&&!results,19);
 }
 int planZone,planId;
 Rect PlanTab=>new Rect(468,39,148,43);
 Rect ZoneButton(int z)=>new Rect(49+z*198,116,183,47);
 Rect FacilityButton(int i)=>new Rect(472,226+i*66,311,56);
 Rect Dispatch=>new Rect(826,554,390,62);
 Rect Donate=>new Rect(826,578,178,48);
 Rect BuildButton=>new Rect(1016,578,196,48);
 void PlanClick(){
  for(int z=0;z<6;z++)if(ZoneButton(z).Contains(mouse)){
   SelectZone(z);alertUntil=0;return;
  }
  if(routeMenu){
   if(!Dispatch.Contains(mouse)||!r.AtCamp||results)return;
   if(!r.Unlocked(planZone)){routeMenu=false;planId=planZone*6;planZone--;return;}
   if(r.Choose(planZone)){r.BeginRaid();home=false;r.pace=r.stride=0;r.face=1;OpenBag(false);}else Notice("바닥 물품을 회수하고 진행 중인 동작을 마치세요.");
   return;
  }
  for(int i=0;i<6;i++)if(FacilityButton(i).Contains(mouse)){
   planId=planZone*6+i+1;alertUntil=0;return;
  }
  if(planId==1&&BuildButton.Contains(mouse)){planning=false;return;}
  if(planId==1)return;
  if(!r.AtCamp||results){Notice("출격 전 폐역 입구에서만 변경할 수 있습니다.");return;}
  if(Donate.Contains(mouse)){
   Notice(r.Invest(planId)?"보유 재료를 필요한 수량만큼 납품했습니다.":"선행 시설과 창고의 재료를 확인하세요.");
  }else if(BuildButton.Contains(mouse)){
   Notice(r.Construct(planId)?Raid.Plans[planId].name+" 가동   ·   "+Raid.Plans[planId].benefit:"선행 조건과 납품 수량, 토큰을 확인하세요.");
  }
 }
 string Requirements(){
  string result="";
  foreach(string term in Raid.Plans[planId].requires.Split('+','|')){
   int n=int.Parse(term);
   if(result!="")result+=Raid.Plans[planId].requires.Contains("|")?" 또는 ":" + ";
   result+=Raid.Plans[n].name;
  }
  return result;
 }
 void DrawPlans(){
  int z=planZone,id=planId;
  bool home=r.AtCamp&&!results,open=r.Unlocked(z),built=r.Built(id),ready=r.Ready(id);
  var p=Raid.Plans[id];
  for(int i=0;i<6;i++){
   Rect b=ZoneButton(i);Control(b,"0"+(i+1)+"   "+Raid.Areas[i],i==z?2:0);if(!r.Unlocked(i))Emblem(4,b.xMax-32,b.y+11,23);
   if(i==z)Signal(6,new Rect(b.x+7,b.y+12,21,23));
  }
  if(routeMenu){Timetable();return;}
  Caption(50,181,400,"시설 구역    /    "+Raid.Areas[z],20,ivory);
  Rect image=new Rect(50,230,388,178);
  Pic(z==0?"forest":"Districts",50,230,388,178,z==0?1:2,z==0?1:3,z==0?0:z-1);Rim(image,seam);
  Caption(50,419,390,Raid.Rooms[z,0]+"   →   "+Raid.Rooms[z,1]+"   →   "+Raid.Rooms[z,2],15,silver);
  Caption(50,464,385,z==0?"주요 반출품   ·   판스프링 / 인증 칩 포함":"주요 반출품",15,silver);
  for(int i=0;i<6;i++)Item(Raid.Finds[z,i],50+i*63,503,52);
  Surface(new Rect(50,577,388,49),3);
  Emblem(8,150,584,34);Text(183,584,155,"보유 토큰    "+r.tokens,16,gold);
  Emblem(new[]{12,13,2,15,14,8}[z],746,178,37);Caption(472,181,261,"아지트 시설     "+r.BuildCount+" / 36",20,ivory);
  for(int i=0;i<6;i++){
   int n=z*6+i+1;Rect b=FacilityButton(i);
   if(n==id||b.Contains(mouse))Fill(b,new Color(.2f,.21f,.15f,.79f));
   Box(b.x,b.yMax,b.width,1,seam);
   Emblem(r.Built(n)?5:n==1||r.Ready(n)?6:4,b.x+6,b.y+13,30);
   Caption(b.x+42,b.y+11,211,n.ToString("00")+"     "+Raid.Plans[n].name,17,n==id?gold:ivory);
   Caption(b.x+180,b.y+12,114,r.Built(n)?"가동":n==1||r.Ready(n)?"준비":"잠김",14,r.Built(n)?jade:silver,TextAnchor.MiddleRight);
  }
  Caption(826,181,390,p.name,22,ivory);
  Caption(826,230,390,p.benefit.Replace("귀환","동쪽 탈출"),17,jade);
  Box(826,275,385,1,seam);
  if(id==1){
   Caption(826,300,390,"침수림 차단기 조사 후 반출",17,ivory);
   Caption(826,355,390,"구리선 2개   ·   코일 1개   ·   3 토큰",16,silver);
   Caption(826,398,390,"부족    구리선 "+Mathf.Max(0,2-r.copper-r.stash[0])+"    코일 "+Mathf.Max(0,1-r.coil-r.stash[2]),16,amber);
   Control(BuildButton,"발전기 관리",1);return;
  }
  Caption(826,292,390,!open?Raid.Plans[z*6].name+" 필요":"선행   /   "+Requirements(),15,built||ready?jade:amber);
  if(id%6==0)Caption(826,334,390,Raid.Missions[z]+(r.Completed(z)?"    완료":z==0?"   ·   세 번째 가방":"   ·   동쪽 단말기 조사 후 반출"),15,r.Completed(z)?jade:gold);
  Box(826,384,385,1,seam);
  Item(p.part,827,402,69);
  Caption(915,404,293,Loadout.Book[p.part].name+"    "+r.paid[id]+" / "+p.count,18,ivory);
  Caption(915,441,293,"창고 "+r.stash[p.part]+"개   ·   부족 "+Mathf.Max(0,p.count-r.paid[id]-r.stash[p.part])+"개",15,silver);
  string sources="";
  for(int a=0;a<6;a++)for(int j=0;j<6;j++)if(Raid.Finds[a,j]==p.part||a==0&&(p.part==16||p.part==5)){
   sources+=(sources==""?"":" · ")+Raid.Areas[a];break;
  }
  Caption(826,482,395,"수급   /   "+sources,14,silver);
  Caption(826,526,380,"건설 비용   "+p.price+" 토큰",17,r.tokens>=p.price?jade:gold);
  Plate(Donate,r.paid[id]>=p.count?"납품 완료":"재료 납품",home&&ready&&r.paid[id]<p.count&&r.Stocked(p.part));
  Plate(BuildButton,built?"가동 중":"건설",home&&ready&&r.paid[id]>=p.count&&r.tokens>=p.price&&(id%6!=0||r.Completed(z)));
 }
}
