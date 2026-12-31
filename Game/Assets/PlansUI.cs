using UnityEngine;
public partial class Floodline {
 bool planning,routeMenu,confirmUnarmed;
 Rect CheckKit=>new Rect(826,554,186,62);
 Rect GoBare=>new Rect(1024,554,192,62);
 void SelectZone(int z){
  planZone=z;planId=z*6+1;treeLeft=Mathf.Clamp(firstColumn[z]-1,0,LastScroll);
  for(int priority=0;priority<2;priority++)for(int i=z*6+1;i<=z*6+6;i++){
   if(r.Built(i))continue;
   if(priority==0&&(i==1?!r.Stocked(0)&&!r.Stocked(2):!r.Ready(i)||!r.Stocked(Raid.Plans[i].part)))continue;
   planId=i;return;
  }
 }
 void Workshop(){
  routeMenu=confirmUnarmed=false;planning=r.powered;
  if(planning)SelectZone(r.DepartureZone);
 }
 static readonly Vector2[] landmarks={new(155,502),new(260,359),new(206,210),new(469,423),new(687,331),new(617,170)};
 static readonly string[] tactics={"검끝이 빛날 때 패링","후퇴 후 검기 발사","빠른 3연격을 끊으세요","강타는 회피하거나 패링","후퇴 직후 돌진에 주의","검기 · 돌진 · 강타 · 최대 4연격"};
 void Badge(int status,float x,float y,float size){
  GUI.DrawTextureWithTexCoords(new Rect(x,y,size,size),art["PlantBadges"],new Rect(.25f*status+.008f,.15f,.234f,.70f));
 }
 void RailLink(Vector2 a,Vector2 b,Color ink){
  var delta=b-a;var saved=GUI.matrix;
  GUI.matrix=saved*Matrix4x4.TRS(a,Quaternion.Euler(0,0,Mathf.Atan2(delta.y,delta.x)*Mathf.Rad2Deg),Vector3.one);
  Box(0,-3,delta.magnitude,6,new Color(.05f,.045f,.025f,.92f));
  Box(0,-1.35f,delta.magnitude,2.7f,ink);
  GUI.matrix=saved;
 }
 void Timetable(){
  int z=planZone;bool open=r.Unlocked(z);
  Surface(new Rect(39,110,765,522),3,15);Pic("RouteAtlas",47,118,749,506);
  for(int i=1;i<landmarks.Length;i++){
   var a=landmarks[i-1]+Vector2.up*44;var b=landmarks[i]+Vector2.up*44;
   var ink=r.Unlocked(i)?new Color(1,.76f,.36f):new Color(.65f,.67f,.64f);
   RailLink(a,b,ink);
  }
  for(int i=0;i<6;i++){
   var pos=landmarks[i];bool chosen=z==i,hot=ZoneButton(i).Contains(mouse),locked=!r.Unlocked(i);
   var tag=new Rect(pos.x-79,pos.y+24,158,41);
   if(chosen||hot)LightPool(pos,117,70,new Color(1,.69f,.24f,.48f));
   GUI.DrawTextureWithTexCoords(tag,art["TreePlates"],new Rect(.01f,1-(chosen||hot?.976f:locked?.329f:.647f),.98f,.303f));
   if(locked)Badge(3,tag.x+10,tag.y+10,21);
   else Signal(6,new Rect(tag.x+9,tag.y+9,22,22));
   Text(tag.x+30,tag.y+4,47,"ACT "+(i+1),14,locked?silver:gold);
   Text(tag.x+75,tag.y+4,79,Raid.Areas[i],15,chosen?gold:locked?silver:ivory);
  }
  Emblem(9,821,115,51);Caption(883,121,330,"ACT "+(z+1)+"    "+Raid.Areas[z],24,ivory);
  Caption(826,166,390,Raid.Rooms[z,0]+"   →   "+Raid.Rooms[z,1]+"   →   "+Raid.Rooms[z,2],15,silver);
  Box(826,207,390,1,seam);
  bool repeat=(r.jobs&(1<<z))!=0;
  Caption(826,218,390,"심부 토벌 후 반출   "+(repeat?"재의뢰  $"+(60+z*15):"첫 의뢰  $"+(150+z*35)+" + 2 토큰"),15,gold);
  for(int i=0;i<6;i++){
   int item=z>0&&i>=4?(i==4?27:32)+z:Raid.Finds[z,i];
   Rect b=new Rect(826+i*66,258,57,53);Surface(b,3,4);Item(item,b.x+4,b.y+2,49);
   if(b.Contains(mouse))Hint(Loadout.Book[item].name,b.center.x,214,176);
  }
  Caption(826,322,390,"추가 경로    "+Raid.DeepNames[z]+"    /    기본 "+Raid.DeepPay[z]+" 토큰",17,gold);
  Caption(826,359,395,Raid.Chiefs[z]+"    ·    "+tactics[z],15,paper);
  Box(826,404,390,1,seam);
  Caption(826,414,390,"공격 "+r.damage+"     방어 "+r.protection+"     수납 "+r.slots+" / "+r.gear.Capacity,16,paper);
  Caption(826,450,390,"구급 키트 "+r.gear.Count(14)+"     붕대 "+r.gear.Count(15)+"     수통 "+r.gear.Count(13),15,silver);
  if(open&&confirmUnarmed&&r.WarnUnarmed){
   Caption(827,489,394,"창고에 무기가 있습니다. 맨손으로 나갈까요?",16,gold);
   Control(CheckKit,"장비 확인",1,true,18);
   Control(GoBare,"맨손 출격",0,true,18);return;
  }
  int record=z is 3 or 4?(r.operationLog>>((z-3)*4))&15:0;
  string history=record==0?"야외  ·  2기 처치 후 중계기에서 구조 요청":"지난 작전   ·   "+((record&3)==1?"제압":"엄호")+(record>=4?" 성공":" 실패");
  if(z==2&&r.operationLog>>8!=0)history=(r.operationLog>>8) switch{3=>"지난 열차   ·   화물 확보",2=>"지난 열차   ·   탑승",_=>"지난 열차   ·   도보 진입"};
  Caption(827,489,394,open?history:Raid.Plans[z*6].name+" 건설 필요",16,open?silver:gold);
  Control(Dispatch,open?Raid.Areas[z]+" 출격":"공방에서 해금 조건 보기",1,r.AtCamp&&!results,19);
 }
 int planZone,planId;
 Rect PlanTab=>new Rect(468,39,148,43);
 Rect ZoneButton(int z)=>new Rect(landmarks[z].x-79,landmarks[z].y-39,158,105);
 // Positions are column and row on a five-track switching diagram.
 static readonly int[,] tracks={
  {2,10,21,13,24,32},{10,11,20,12,14,32},{10,11,12,13,14,22},
  {10,12,14,20,22,34},{10,11,12,13,14,22},{10,11,12,13,20,30}};
 static readonly int[] firstColumn={0,4,7,9,12,14};
 const int LastScroll=13;
 int treeLeft;
 bool dragTree;
 Rect TreeRail=>new Rect(92,610,670,38);
 int Column(int id){
  int z=(id-1)/6;
  return firstColumn[z]+tracks[z,(id-1)%6]/10-(z==0?0:1);
 }
 Rect TreeNode(int id)=>new Rect(47+196*(Column(id)-treeLeft),184+85*(tracks[(id-1)/6,(id-1)%6]%10),172,76);
 void FocusPlan(int id){
  planId=id;planZone=(id-1)/6;treeLeft=Mathf.Clamp(Column(id)-1,0,LastScroll);alertUntil=0;
 }
 void ScrollPlans(int delta)=>treeLeft=Mathf.Clamp(treeLeft+delta,0,LastScroll);
 void SlideTree()=>treeLeft=Mathf.RoundToInt(LastScroll*Mathf.InverseLerp(TreeRail.x+78,TreeRail.xMax-78,mouse.x));
 int StageIcon(int id)=>r.Built(id)?0:r.CanInstall(id)?1:
  id==1||r.Ready(id)&&(id%6!=0||r.Completed(id/6-1))?2:3;
 string NodeStatus(int id){
  if(r.Built(id))return "가동 중";
  if(r.CanInstall(id))return "설치 가능";
  if(id==1)return r.copper<2||r.coil<1?"납품 필요":"토큰 부족";
  if(!r.Ready(id))return "선행 필요";
  if(id%6==0&&!r.Completed(id/6-1))return "임무 필요";
  var p=Raid.Plans[id];
  int need=p.count-r.paid[id];
  if(need>0)return r.stash[p.part]>=need?"납품 가능":r.Stocked(p.part)?"일부 납품":"재료 부족";
  bool cash=r.dollars<Raid.Labor(id);
  return r.tokens<p.price?(cash?"비용 부족":"토큰 부족"):cash?"시공비 부족":"설치 대기";
 }
 void Node(int id,Rect b){
  int icon=StageIcon(id);bool selected=id==planId;
  int state=selected||b.Contains(mouse)?2:icon==0?1:0;
  GUI.DrawTextureWithTexCoords(b,art["TreePlates"],new Rect(.01f,1-(state==0?.329f:state==1?.647f:.976f),.98f,.303f));
  Structure(id,new Vector2(b.x+34,b.y+43),48,icon==3?.53f:1);
  Caption(b.x+61,b.y+11,105,Raid.Plans[id].name,14,selected?gold:ivory);
  Badge(icon,b.x+58,b.y+40,26);
  Caption(b.x+88,b.y+36,80,NodeStatus(id),13,icon==0?jade:icon==1?gold:icon==2?amber:silver);
 }
 void Tree(){
  void Horizontal(float a,float b,float y,Color ink){
   a=Mathf.Max(41,a);b=Mathf.Min(809,b);
   if(a<b)Box(a,y-1,b-a,2,ink);
  }
  void Vertical(float x,float a,float b,Color ink){
   if(x>=41&&x<=809)Box(x-1,Mathf.Min(a,b)-1,2,Mathf.Abs(b-a)+2,ink);
  }
  for(int col=0;col<4;col++){
   int z=5;while(firstColumn[z]>treeLeft+col)z--;
   if(col>0&&treeLeft+col!=firstColumn[z])continue;
   int width=Mathf.Min(4-col,(z==5?17:firstColumn[z+1])-treeLeft-col)*196-24;
   Text(47+col*196,115,width,"ACT "+(z+1)+"    "+Raid.Areas[z],16,gold);
   Box(47+col*196,149,width,1,brass);
  }
  for(int pass=0;pass<2;pass++)for(int id=2;id<=36;id++){
   if((id==planId)!=(pass==1))continue;
   var dst=TreeNode(id);
   foreach(var term in Raid.Plans[id].requires.Split('+','|')){
    int from=int.Parse(term);var src=TreeNode(from);
    if(src.x>808||dst.xMax<42)continue;
    Color ink=pass==1?gold:r.Built(from)?jade:new Color(.33f,.4f,.38f);
    bool far=Column(id)-Column(from)>1;
    // Long cross-ACT edges stay in the inspector until selected.
    if(far&&pass==0)continue;
    float a=src.xMax+12,b=dst.x-12;
    float lane=far?167:dst.center.y;
    Horizontal(src.xMax-3,a+1,src.center.y,ink);
    Vertical(a,src.center.y,lane,ink);
    Horizontal(a,far?b:dst.x+3,lane,ink);
    if(far){Vertical(b,lane,dst.center.y,ink);Horizontal(b,dst.x+3,dst.center.y,ink);}
   }
  }
  for(int id=1;id<=36;id++)if(Column(id)>=treeLeft&&Column(id)<treeLeft+4)Node(id,TreeNode(id));
  Control(new Rect(44,610,43,38),"‹",0,treeLeft>0);
  Control(new Rect(767,610,43,38),"›",0,treeLeft<LastScroll);
  Surface(TreeRail,3);
  Control(new Rect(92+514f*treeLeft/LastScroll,611,156,36),"휠  ↔  "+(treeLeft+1)+"–"+(treeLeft+4)+" / 17",2,true,14);
 }
 Rect NeedRect(int count,int i)=>new Rect(826+i*(390f/count),284,390f/count-4,45);
 Rect Dispatch=>new Rect(826,554,390,62);
 Rect Donate=>new Rect(826,578,178,48);
 Rect BuildButton=>new Rect(1016,578,196,48);
 Rect Circuit(int i)=>i>=3?new Rect(826+(i-3)*195,529,189,44):new Rect(826+i*130,480,123,48);
 void PlanClick(){
  if(!routeMenu&&planId==3&&r.Built(3)){
   for(int i=0;i<3;i++)if(Circuit(i).Contains(mouse)){
    if(!r.FitBlade(i))Notice("장착한 칼과 창고 재료를 확인하세요.");
    return;
   }
  }
  if(!routeMenu&&r.Built(planId)&&(planId==14||planId==15||planId==20)){
   for(int i=0;i<(planId==15?2:planId==14?5:3);i++)if(Circuit(i).Contains(mouse)){
    if(!r.Configure(planId,i))Notice(planId==14?(i>=3?"숙련 5단계 필요":"숙련도 5 필요"):planId==15&&i==1?"환금할 코인이 없습니다.":"채굴기나 이식실에서 전력을 확보하세요.");
    return;
   }
  }
  if(routeMenu)for(int z=0;z<6;z++)if(ZoneButton(z).Contains(mouse)){
   confirmUnarmed=false;SelectZone(z);alertUntil=0;return;
  }
  if(routeMenu){
   if(!Dispatch.Contains(mouse)||!r.AtCamp||results)return;
   if(!r.Unlocked(planZone)){routeMenu=false;FocusPlan(planZone*6);return;}
   if(r.WarnUnarmed){
    if(!confirmUnarmed){confirmUnarmed=true;return;}
    if(CheckKit.Contains(mouse)){OpenBag(true);return;}
    if(!GoBare.Contains(mouse))return;
   }
   if(r.Choose(planZone)){r.BeginRaid();room=-1;home=false;r.pace=r.stride=0;r.face=1;OpenBag(false);StartArrival();}else Notice("바닥 물품을 회수하고 진행 중인 동작을 마치세요.");
   return;
  }
  if(TreeRail.Contains(mouse)){dragTree=true;SlideTree();return;}
  if(new Rect(44,610,43,38).Contains(mouse)){ScrollPlans(-1);return;}
  if(new Rect(767,610,43,38).Contains(mouse)){ScrollPlans(1);return;}
  for(int n=1;n<=36;n++)if(Column(n)>=treeLeft&&Column(n)<treeLeft+4&&TreeNode(n).Contains(mouse)){
   planId=n;planZone=(n-1)/6;alertUntil=0;return;
  }
  if(planId>1){

   var terms=Raid.Plans[planId].requires.Split('+','|');

   for(int i=0;i<terms.Length;i++)if(NeedRect(terms.Length,i).Contains(mouse)){
    FocusPlan(int.Parse(terms[i]));return;
   }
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
 void DrawPlans(){
  if(routeMenu){Timetable();return;}
  int z=planZone,id=planId;
  bool home=r.AtCamp&&!results,open=r.Unlocked(z),built=r.Built(id),ready=r.Ready(id);
  var p=Raid.Plans[id];
  Caption(826,118,385,"ACT "+(z+1)+"  "+Raid.Areas[z]+"       가동  "+r.BuildCount+" / 36",16,gold);
  Tree();
  int wingId=Raid.Wing(id),level=r.WingCount(wingId);
  var matrix=GUI.matrix;
  GUI.matrix=matrix*Matrix4x4.TRS(new Vector2(1144,268),Quaternion.identity,new Vector3(.46f,.46f,1));
  DrawWing(wingId,Vector2.zero,level+(built?0:1),false,true,id);
  GUI.matrix=matrix;
  Caption(826,176,250,p.name,22,ivory);
  Caption(826,210,250,p.benefit.Replace("귀환","동쪽 탈출"),16,jade);
  string ranged=id switch{
   3=>"총기 반동 −12%",9=>"원거리 위력 +8%",13=>"탄 퍼짐 −20%",
   21=>"발사 간격 −10%",25=>"총기 사거리 +15%",31=>"원거리 위력 +10%",_=>null};
  if(ranged!=null)Caption(826,232,250,ranged,15,built?jade:gold);
  else Caption(826,236,245,Raid.Wings[wingId]+"    "+level+" / 6",14,silver);
  Box(826,275,385,1,seam);
  if(id==1){
   Caption(826,300,390,"발전기 복구에 필요한 물자",17,ivory);
   Caption(826,355,390,"구리선 2개   ·   코일 1개   ·   3 토큰",16,silver);
   Caption(826,398,390,"부족    구리선 "+Mathf.Max(0,2-r.copper-r.stash[0])+"    코일 "+Mathf.Max(0,1-r.coil-r.stash[2]),16,amber);
   Control(BuildButton,built?"위치 변경":"발전기 관리",1);return;
  }
  var terms=p.requires.Split('+','|');
  for(int i=0;i<terms.Length;i++){
   int parent=int.Parse(terms[i]);Rect slot=NeedRect(terms.Length,i);
   bool cross=(parent-1)/6!=z;
   if(cross||slot.Contains(mouse))Surface(slot,3);
   float w=terms.Length>3?17:25;
   Badge(r.Built(parent)?0:3,slot.x,slot.y+10,w);
   Caption(slot.x+w+3,slot.y+5,slot.width-w,(cross?"ACT "+((parent-1)/6+1)+"  ":"")+Raid.Plans[parent].name+(cross?" ›":""),terms.Length>3?11:cross?13:15,r.Built(parent)?jade:amber);
  }
  Caption(826,253,250,built||ready?"선행 조건 충족":p.requires.Contains("|")?"선행 시설 중 하나 필요":"선행 시설 가동 필요",13,built||ready?jade:silver);
  if(id%6!=0&&!built){
   int missing=0;
   if(!ready)foreach(string s in terms)if(!r.Built(int.Parse(s))){missing=int.Parse(s);break;}
   string reason=missing>0?"ACT "+((missing-1)/6+1)+"  "+Raid.Areas[(missing-1)/6]+" "+Raid.Plans[missing].name+" "+(r.paid[missing]>=Raid.Plans[missing].count?"납품 완료 · 설치 필요":"가동 필요"):
    r.paid[id]<p.count?(r.stash[p.part]>=p.count-r.paid[id]?"재료 확보  ·  납품 가능":NodeStatus(id)):r.CanInstall(id)?"재료 납품 완료  ·  설치 가능":"재료 납품 완료  ·  "+NodeStatus(id);
   Caption(826,334,390,reason,15,r.CanInstall(id)?jade:gold);
  }
  if(id%6==0)Caption(826,334,390,Raid.Missions[z]+(r.Completed(z)?"    완료":z==0?"   ·   세 번째 가방":"   ·   동쪽 단말기 조사 후 반출"),15,r.Completed(z)?jade:gold);
  Box(826,384,385,1,seam);
  if(built&&id==3){
   int blade=r.gear.Worn(Loadout.Zone.Weapon);
   if(blade>=0)Item(blade,827,391,59);
   Caption(892,395,316,blade<0?"근접 무기를 장착하세요":Loadout.Book[blade].name,16,ivory);
   Caption(827,444,390,"강화날  판스프링 "+r.stash[16]+"/1     손잡이  구리선 "+r.stash[0]+"/1",15,silver);
   for(int i=0;i<3;i++){
    var button=Circuit(i);
    Control(button,"",i==r.BladePart?2:0);
    Pic("ForgeParts",button.x+6,button.y+6,37,37,3,1,i);
    Text(button.x+41,button.y+8,80,new[]{"분리","강화날","경량 손잡이"}[i],13,i==r.BladePart?night:ivory);
   }
   int preview=r.BladePart;
   for(int i=0;i<3;i++)if(Circuit(i).Contains(mouse))preview=i;
   if(blade>=0){
    Caption(827,534,385,r.BladeStats(blade,preview),14,jade);
    Caption(827,565,184,"시설·훈련 보너스  +"+r.ExtraDamage,13,silver);
   }
   Plate(BuildButton,"건물 이동",home);return;
  }
  if(built&&(id==14||id==15||id==20)){
   bool mine=id==15,train=id==14;
   Emblem(mine?7:8,826,399,40);
   Caption(877,393,332,train?"숙련 "+r.Skill+"단계   "+r.xp+" / 25": "전력 사용   "+r.DrawPower+" / "+r.Capacity,18,ivory);
   if(!train)Caption(827,439,385,mine?"채굴 전력 2   ·   "+r.coins+" 코인   ·   $"+r.coins*90:"전력 1   ·   패링 +0.025초 또는 원거리 +8%",14,jade);
   string[] labels=mine?new[]{r.Mining?"채굴 중지":"채굴 시작","전량 환금"}:train?new[]{"해제","근접","사격"}:new[]{"탈착","반사 신경","탄도 보정"};
   if(train){
    labels=new[]{"해제","근접 · 응수","사격 · 속장","근접 · 연격","사격 · 초탄"};
    Control(Circuit(3),labels[3],r.training==3?2:0);
    Control(Circuit(4),labels[4],r.training==4?2:0);
    int view=r.training;
    for(int j=0;j<5;j++)if(Circuit(j).Contains(mouse))view=j;
    string detail=view switch{
     1=>"3단 공격 기력 −2    5단 패링 기력 +8",
     2=>"3단 조준 분산 −20%    5단 장전 시간 −12%",
     3=>"5단   공격 기력 −2   ·   연속 3타 피해 +35%",
     4=>"5단   조준 분산 −20%   ·   정조준 초탄 피해 +30%",
     _=>"반출 처치·잠입 5회당 근접 +2 또는 사격 +2%"
    };
    Caption(827,439,385,detail,14,jade);
   }
   for(int i=0;i<Mathf.Min(3,labels.Length);i++)Control(Circuit(i),labels[i],!mine&&i==(train?r.training:r.implant)?2:0);
   Plate(BuildButton,"건물 이동",home);return;
  }
  Item(p.part,827,402,69);
  Caption(915,404,293,Loadout.Book[p.part].name+"   납품  "+r.paid[id]+" / "+p.count,18,ivory);
  int shortage=Mathf.Max(0,p.count-r.paid[id]-r.stash[p.part]);
  Caption(915,441,293,"창고 "+r.stash[p.part]+"개   ·   "+(shortage>0?shortage+"개 부족":r.paid[id]>=p.count?"납품 완료":"수량 충족"),15,shortage>0?amber:jade);
  string sources="";
  for(int a=0;a<6;a++)for(int j=0;j<6;j++)if(Raid.Finds[a,j]==p.part||j==0&&(a==4&&p.part==3||a==5&&p.part==18)||a==0&&(p.part==16||p.part==5)){
   sources+=(sources==""?"":" · ")+Raid.Areas[a];break;
  }
  Caption(826,482,395,"수급   /   "+sources,14,silver);
  if(built)Caption(826,526,380,"가동 중   ·   이동 무료",17,jade);
  else{
   int cost=Raid.Labor(id);
   Emblem(8,825,524,32);Emblem(7,1012,520,42);
   Caption(864,520,147,r.tokens+" / "+p.price,16,r.tokens>=p.price?jade:amber);
   Caption(1056,520,166,r.dollars.ToString("N0")+" / "+cost.ToString("N0"),16,r.dollars>=cost?jade:amber);
   Caption(864,543,147,r.tokens>=p.price?"토큰 충족":"토큰 "+(p.price-r.tokens)+"개 부족",13,r.tokens>=p.price?jade:amber);
   Caption(1056,543,166,r.dollars>=cost?"시공비 충족":"시공비 $"+(cost-r.dollars)+" 부족",13,r.dollars>=cost?jade:amber);
  }
  Plate(Donate,r.paid[id]>=p.count?"납품 완료":"재료 납품",home&&ready&&r.paid[id]<p.count&&r.Stocked(p.part));
  Plate(BuildButton,built?"건물 이동":r.WingCount(wingId)>0?"구역 업그레이드":"건물 설치",home&&r.CanInstall(id));
 }
}
