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
  Caption(827,278,389,z==0?"주요 반출품":"주요 반출품   /   "+Raid.Plans[6*z].name+" 경유",17,silver);
  if(z>0){
   DistrictSprite(z,0,new Rect(602,236,58,63),1);
   Item(27+z,678,240,79);Item(32+z,698,323,47);
   Surface(new Rect(81,412,490,49),3);
   Caption(99,420,454,new[]{"","통행 징수대","철도 경비대","제련 진압기","공중 감찰대","중앙 집행체"}[z]+"    ·    "+Loadout.Book[27+z].name+"    /    "+Loadout.Book[32+z].name,16,ivory);
  }
  for(int i=0;i<6;i++)Item(Raid.Finds[z,i],825+i*64,317,54);
  if(z==1)Caption(80,480,680,"동쪽에서 반출 또는 징수청 진입    ·    징수청 동쪽 반출 기본 8 토큰",16,gold);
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
 // Positions are column and row on a five-track switching diagram.
 static readonly int[,] tracks={
  {2,10,21,13,24,32},{10,11,20,12,14,32},{10,11,12,13,14,32},
  {10,12,14,20,22,34},{10,11,12,13,14,32},{10,11,12,13,20,30}};
 Rect TreeNode(int id){
  int n=id==planZone*6?2:tracks[planZone,(id-1)%6];
  return new Rect(47+196*(n/10),183+89*(n%10),172,80);
 }
 Rect ParentLink=>new Rect(826,279,390,51);
 int OtherParent(){
  if(planId==1)return 0;
  foreach(var term in Raid.Plans[planId].requires.Split('+','|')){
   int n=int.Parse(term);if(n<6*planZone)return n;
  }
  return 0;
 }
 void Tree(){
  int start=planZone*6;
  for(int id=start+1;id<=start+6;id++){
   if(id==1)continue;
   var dst=TreeNode(id);
   foreach(var term in Raid.Plans[id].requires.Split('+','|')){
    int from=int.Parse(term);if(from<start)continue;
    var src=TreeNode(from);
    Color c=planId==id?gold:r.Built(from)?jade:new Color(.34f,.4f,.39f);
    float joint=src.xMax+12;
    Box(src.xMax-4,src.center.y-1,joint-src.xMax+5,2,c);
    Box(joint-1,Mathf.Min(src.center.y,dst.center.y)-1,2,Mathf.Abs(src.y-dst.y)+2,c);
    Box(joint,dst.center.y-1,dst.x-joint+5,2,c);
   }
  }
  for(int id=Mathf.Max(1,start);id<=start+6;id++){
   var b=TreeNode(id);bool selected=id==planId;
   int state=selected||b.Contains(mouse)?2:r.Built(id)?1:0;
   GUI.DrawTextureWithTexCoords(b,art["TreePlates"],new Rect(.01f,1-(state==0?.329f:state==1?.647f:.976f),.98f,.303f));
   Structure(id,new Vector2(b.x+37,b.y+44),51,r.Built(id)||selected?1:.74f);
   Caption(b.x+65,b.y+13,99,Raid.Plans[id].name,14,selected?gold:ivory);
   Caption(b.x+65,b.y+39,99,id==start?"← 이전 구역":StatusOf(id),13,r.Built(id)?jade:r.CanInstall(id)?gold:silver);
  }
  Caption(49,619,755,"시설 선택    ·    녹색은 가동 중    ·    금색은 선택 경로                         가동 시설   "+r.BuildCount+" / 36",14,silver);
 }
 string StatusOf(int id)=>r.Built(id)?"가동 중":r.CanInstall(id)?"설치 가능":id==1||r.Ready(id)?"준비 중":"잠김";
 Rect Dispatch=>new Rect(826,554,390,62);
 Rect Donate=>new Rect(826,578,178,48);
 Rect BuildButton=>new Rect(1016,578,196,48);
 void PlanClick(){
  for(int z=0;z<6;z++)if(ZoneButton(z).Contains(mouse)){
   confirmUnarmed=false;SelectZone(z);alertUntil=0;return;
  }
  if(routeMenu){
   if(!Dispatch.Contains(mouse)||!r.AtCamp||results)return;
   if(!r.Unlocked(planZone)){routeMenu=false;planId=planZone*6;planZone--;return;}
   if(r.WarnUnarmed){
    if(!confirmUnarmed){confirmUnarmed=true;return;}
    if(CheckKit.Contains(mouse)){OpenBag(true);return;}
    if(!GoBare.Contains(mouse))return;
   }
   if(r.Choose(planZone)){r.BeginRaid();home=false;r.pace=r.stride=0;r.face=1;OpenBag(false);}else Notice("바닥 물품을 회수하고 진행 중인 동작을 마치세요.");
   return;
  }
  for(int n=Mathf.Max(1,planZone*6);n<=planZone*6+6;n++)if(TreeNode(n).Contains(mouse)){
   planId=n;planZone=(n-1)/6;alertUntil=0;return;
  }
  int other=OtherParent();
  if(other>0&&ParentLink.Contains(mouse)){planId=other;planZone=(other-1)/6;return;}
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
  Tree();
  int wingId=Raid.Wing(id),level=r.WingCount(wingId);
  var matrix=GUI.matrix;
  GUI.matrix=matrix*Matrix4x4.TRS(new Vector2(1144,268),Quaternion.identity,new Vector3(.46f,.46f,1));
  DrawWing(wingId,Vector2.zero,level+(built?0:1),false,true,id);
  GUI.matrix=matrix;
  Caption(826,176,250,p.name,22,ivory);
  Caption(826,210,250,p.benefit.Replace("귀환","동쪽 탈출"),16,jade);
  Caption(826,239,250,Raid.Wings[wingId]+"    "+level+" / 6",14,silver);
  Box(826,275,385,1,seam);
  if(id==1){
   Caption(826,300,390,"침수림 차단기 조사 후 반출",17,ivory);
   Caption(826,355,390,"구리선 2개   ·   코일 1개   ·   3 토큰",16,silver);
   Caption(826,398,390,"부족    구리선 "+Mathf.Max(0,2-r.copper-r.stash[0])+"    코일 "+Mathf.Max(0,1-r.coil-r.stash[2]),16,amber);
   Control(BuildButton,built?"위치 변경":"발전기 관리",1);return;
  }
  string req=Requirements();
  if(OtherParent()>0)req+="  ↗";
  if(OtherParent()>0&&ParentLink.Contains(mouse))Surface(ParentLink,3);
  if(id==30)req="상층 시설 5개 중 하나";
  Caption(826,292,390,"선행   /   "+req,15,built||ready?jade:amber);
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
  if(built)Caption(826,526,380,"가동 중   ·   이동 무료",17,jade);
  else{
   int cost=Raid.Labor(id);
   Caption(826,526,165,"해금   "+p.price+" 토큰",16,r.tokens>=p.price?jade:amber);
   Caption(990,526,229,"시공   $ "+cost.ToString("N0")+(r.dollars<cost?"   (부족 "+(cost-r.dollars)+")":""),16,r.dollars>=cost?jade:amber);
  }
  Plate(Donate,r.paid[id]>=p.count?"납품 완료":"재료 납품",home&&ready&&r.paid[id]<p.count&&r.Stocked(p.part));
  Plate(BuildButton,built?"건물 이동":r.WingCount(wingId)>0?"구역 업그레이드":"건물 설치",home&&r.CanInstall(id));
 }
}
