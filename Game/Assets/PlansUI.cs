using UnityEngine;
public partial class Floodline {
 bool planning,routeMenu,confirmUnarmed;
 Rect CheckKit=>new Rect(826,554,186,62);
 Rect GoBare=>new Rect(1024,554,192,62);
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
  if(open&&confirmUnarmed&&r.WarnUnarmed){
   Caption(827,489,394,"창고에 무기가 있습니다. 맨손으로 나갈까요?",16,gold);
   Control(CheckKit,"장비 확인",1,true,18);
   Control(GoBare,"맨손 출격",0,true,18);return;
  }
  Caption(827,489,394,open?"반출에 실패하면 휴대품을 잃습니다.":Raid.Plans[z*6].name+" 건설 필요",16,open?silver:gold);
  Control(Dispatch,open?Raid.Areas[z]+" 출격":"공방에서 해금 조건 보기",1,r.AtCamp&&!results,19);
 }
 int planZone,planId;
 Rect PlanTab=>new Rect(468,39,148,43);
 Rect ZoneButton(int z)=>new Rect(49+z*198,116,183,47);
 int firstPlan=1;bool scrollingPlans;
 Rect FacilityButton(int i)=>new Rect(48,181+i*90,404,87);
 Rect UpPlans=>new Rect(454,181,34,37);
 Rect DownPlans=>new Rect(454,579,34,48);
 void ScrollPlans(int lines){firstPlan=Mathf.Clamp(firstPlan+lines,1,32);}
 void RevealPlan(){firstPlan=Mathf.Clamp(planId-1,1,32);}
 string StatusOf(int id)=>r.Built(id)?"가동 중":r.CanInstall(id)?"설치 가능":id==1||r.Ready(id)?"준비 중":"잠김";
 Rect Dispatch=>new Rect(826,554,390,62);
 Rect Donate=>new Rect(826,578,178,48);
 Rect BuildButton=>new Rect(1016,578,196,48);
 void PlanClick(){
  for(int z=0;z<6;z++)if(ZoneButton(z).Contains(mouse)){
   confirmUnarmed=false;SelectZone(z);firstPlan=Mathf.Min(32,6*z+1);alertUntil=0;return;
  }
  if(routeMenu){
   if(!Dispatch.Contains(mouse)||!r.AtCamp||results)return;
   if(!r.Unlocked(planZone)){routeMenu=false;planId=planZone*6;planZone--;RevealPlan();return;}
   if(r.WarnUnarmed){
    if(!confirmUnarmed){confirmUnarmed=true;return;}
    if(CheckKit.Contains(mouse)){OpenBag(true);return;}
    if(!GoBare.Contains(mouse))return;
   }
   if(r.Choose(planZone)){r.BeginRaid();home=false;r.pace=r.stride=0;r.face=1;OpenBag(false);}else Notice("바닥 물품을 회수하고 진행 중인 동작을 마치세요.");
   return;
  }
  if(UpPlans.Contains(mouse)){ScrollPlans(-4);return;}
  if(DownPlans.Contains(mouse)){ScrollPlans(4);return;}
  if(new Rect(454,222,34,353).Contains(mouse)){scrollingPlans=true;firstPlan=1+Mathf.RoundToInt(31*Mathf.InverseLerp(222,575,mouse.y));return;}
  for(int i=0;i<5;i++)if(FacilityButton(i).Contains(mouse)){
   planId=firstPlan+i;planZone=(planId-1)/6;alertUntil=0;return;
  }
  if(planId==1&&BuildButton.Contains(mouse)){if(r.powered)StartPlacement(1);else planning=false;return;}
  if(planId==1)return;
  if(!r.AtCamp||results){Notice("출격 전 폐역 입구에서만 변경할 수 있습니다.");return;}
  if(Donate.Contains(mouse)){
   Notice(r.Invest(planId)?"보유 재료를 필요한 수량만큼 납품했습니다.":"선행 시설과 창고의 재료를 확인하세요.");
  }else if(BuildButton.Contains(mouse)){
   StartPlacement(planId);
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
  for(int row=0;row<5;row++){
   int n=firstPlan+row;Rect card=FacilityButton(row);
   bool selected=n==id;
   if(selected||card.Contains(mouse))Surface(card,3,9);
   if(selected)Box(card.x,card.y+4,3,card.height-8,gold);
   Box(card.x,card.yMax,card.width,1,seam);
   int group=Raid.Wing(n);
   if(n==1||n==3||n==4||n==6||n==12||n==15||n==19||n==20||n==24||n==30||n==31||n==36)
    DistrictArt(group,n>=17,new Rect(card.x+5,card.y+4,103,77),Color.white);
   else Structure(n,new Vector2(card.x+58,card.y+44),76,1);
   Caption(card.x+121,card.y+9,190,Raid.Plans[n].name,18,selected?gold:paper);
   Caption(card.x+121,card.y+44,235,Raid.Areas[(n-1)/6]+"   /   "+Raid.Wings[group],14,silver);
   Caption(card.x+294,card.y+10,98,StatusOf(n),14,r.Built(n)?jade:r.CanInstall(n)?gold:silver,TextAnchor.MiddleRight);
  }
  ButtonSkin(UpPlans,"▲");ButtonSkin(DownPlans,"▼");
  Box(470,223,3,349,seam);Box(468,223+(firstPlan-1)*300f/31,7,49,brass);
  int wingId=Raid.Wing(id),level=r.WingCount(wingId);
  Caption(514,181,289,Raid.Wings[wingId]+"    "+level+" / 6",20,gold,TextAnchor.MiddleCenter);
  DrawWing(wingId,new Vector2(654,466),level+(built?0:1),false,true,id);
  Caption(501,514,315,built?"현재 모습":level==0?"신규 건물":level==3?"증축 후 모습":"업그레이드 미리보기",16,gold,TextAnchor.MiddleCenter);
  Caption(501,565,315,"가동 시설    "+r.BuildCount+" / 36",14,silver,TextAnchor.MiddleCenter);
  Caption(826,181,390,p.name,22,ivory);
  Caption(826,230,390,p.benefit.Replace("귀환","동쪽 탈출"),17,jade);
  Box(826,275,385,1,seam);
  if(id==1){
   Caption(826,300,390,"침수림 차단기 조사 후 반출",17,ivory);
   Caption(826,355,390,"구리선 2개   ·   코일 1개   ·   3 토큰",16,silver);
   Caption(826,398,390,"부족    구리선 "+Mathf.Max(0,2-r.copper-r.stash[0])+"    코일 "+Mathf.Max(0,1-r.coil-r.stash[2]),16,amber);
   Control(BuildButton,built?"위치 변경":"발전기 관리",1);return;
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
  Caption(826,526,380,built?"가동 중   ·   이동 무료":"건설 비용   "+p.price+" 토큰",17,built||r.tokens>=p.price?jade:gold);
  Plate(Donate,r.paid[id]>=p.count?"납품 완료":"재료 납품",home&&ready&&r.paid[id]<p.count&&r.Stocked(p.part));
  Plate(BuildButton,built?"건물 이동":r.WingCount(wingId)>0?"구역 업그레이드":"건물 설치",home&&r.CanInstall(id));
 }
}
