using UnityEngine;
using V=UnityEngine.Vector2;
public partial class Floodline{
 bool home,trading;float arrivalTag;string arrivalLabel;
 float arrival;
 int walkTo=-1;
 V position;
 readonly V[] stops={new(332,364),new(640,352),new(986,359),new(640,566)};
 readonly string[] stationNames={"보급관 랜달","창고","공방","출격"};
 void Visit(int i){
  walkTo=-1;OpenBag(true);routeMenu=i==3;ResetTrade();trading=i==0;depot=i!=1;planning=i==3;
  planZone=r.district;planId=6*(planZone+1);
 }
 void WalkHome(){
  float dt=Mathf.Min(.05f,Time.deltaTime);
  r.time+=dt;
  if(r.usingItem!=null){r.Tick(dt,default);if(r.usingItem==null)r.SaveHome();}
  V dir=new V((Held(1)?1:0)-(Held(0)?1:0),(Held(3)?1:0)-(Input.GetKey(KeyCode.W)?1:0)).normalized;
  if(dir!=V.zero)walkTo=-1;
  var cursor=CursorInField(Input.mousePosition,Screen.width,Screen.height);
  int tile=SiteAt(cursor);
  if(tile>0&&Input.GetMouseButtonDown(0)){
   int id=System.Array.IndexOf(r.site,tile);
   if(id>0){StartPlacement(id);return;}
  }
  for(int i=0;i<4;i++){
   if(Input.GetMouseButtonDown(0)&&Mathf.Abs(cursor.x-stops[i].x)<145&&
     (i==3?cursor.y>535:cursor.y>115&&cursor.y<395))walkTo=i;
   if(Down(10)&&V.Distance(position,stops[i])<95){Visit(i);return;}
  }
  if(walkTo>=0){
   V goal=stops[walkTo];
   if(r.BuildCount>0&&walkTo==3&&Mathf.Abs(position.x-640)>46)goal=new V(640,363);
   if(r.BuildCount>0&&walkTo!=3&&position.y>372)goal=new V(640,363);
   var gap=goal-position;
   if(gap.magnitude<12&&goal==stops[walkTo]){Visit(walkTo);return;}
   dir=gap.normalized;
  }
  if(dir.x!=0)r.face=dir.x>0?1:-1;
  r.pace=Mathf.MoveTowards(r.pace,dir.magnitude,dt*10);
  var delta=dir*dt*(Held(2)?370:244);delta.y*=.79f;
  V previous=position;position+=delta;position.x=Mathf.Clamp(position.x,217,1130);position.y=Mathf.Clamp(position.y,343,584);
  if(walkTo>=0&&r.BuildCount>0&&position.y>372){
   if(position.y-delta.y<=372&&Mathf.Abs(position.x-640)>60)position.y=372;
   else position.x=Mathf.Clamp(position.x,580,700);
  }
  if(walkTo<0&&r.BuildCount>0){
   var next=position;position=previous;
   bool Occupied(V q){int n=SiteAt(q);return n!=0&&System.Array.IndexOf(r.site,n)>0;}
   if(!Occupied(new V(next.x,position.y)))position.x=next.x;
   if(!Occupied(new V(position.x,next.y)))position.y=next.y;
  }
  delta=position-previous;
  float before=r.stride;r.run=Mathf.MoveTowards(r.run,Held(2)&&dir!=V.zero?1:0,dt*8);r.stride+=delta.magnitude/Mathf.Lerp(88,118,r.run);
  if((int)(before*2)!=(int)(r.stride*2))Sound("cloth",.15f);
 }
 void Resident(V feet,bool npc){
  var old=GUI.matrix;
  float s=.52f+feet.y*.00018f;
  GUI.matrix=old*Matrix4x4.TRS(feet,Quaternion.identity,new Vector3(s,s,1))*Matrix4x4.Translate(new Vector3(r.cam-(npc?r.foe:r.x),-Ground));
  Actor(npc);GUI.matrix=old;
 }
 int placing,placed;
 float placedAt;
 static int Stage(Raid game)=>game.Built(31)||game.Built(25)?4:game.Built(13)?3:game.Built(3)?2:game.powered?1:0;
 static Rect SiteRect(int site){
  int n=site-1;
  return new Rect((n%10<5?215:725)+n%5*68,377+n/10*51,68,51);
 }
 static int SiteAt(V p){
  for(int i=1;i<=Raid.Sites;i++)if(SiteRect(i).Contains(p))return i;
  return 0;
 }
 void StartPlacement(int id){
  if(!r.CanInstall(id)){Notice("선행 조건과 납품 수량, 토큰을 확인하세요.");return;}
  home=true;OpenBag(false);walkTo=-1;placing=id;arrivalTag=0;position=new V(640,363);r.pace=r.run=0;
 }
 void ConfirmSite(int tile){
  if(placing==0||!r.Install(placing,tile))return;
  placed=placing;placing=0;placedAt=Time.unscaledTime;arrivalTag=placedAt+2;
  arrivalLabel=Raid.Plans[placed].name+" 배치 완료";Sound("cloth",.45f);
 }
 void PlacementInput(){
  if(Input.GetKeyDown(KeyCode.Escape)||Input.GetMouseButtonDown(1)){
   int id=placing;placing=0;Visit(2);planning=id!=1;planZone=(id-1)/6;planId=id;return;
  }
  if(Input.GetMouseButtonDown(0))ConfirmSite(SiteAt(CursorInField(Input.mousePosition,Screen.width,Screen.height)));
 }
 // Negative values are workshop sprites, 0..8 station props, 10..25 industrial props.
 static readonly int[] propArt={0,-1,6,-2,0,10,8,11,7,12,1,3,13,-3,14,2,15,16,17,18,19,5,20,4,21,-4,22,6,23,11,24,-4,16,19,5,8,25};
 void Structure(int id,V center,float size,float alpha){
  int frame=propArt[id],cols=frame<0?2:frame<10?3:4;
  string atlas=frame<0?"BenchStages":frame<10?"StationProps":"YardMachines";
  var color=id>26?new Color(.74f,.91f,1,alpha):new Color(1,1,1,alpha);
  Pic(atlas,center.x-size/2,center.y-size/2,size,size,cols,cols,frame<0?-frame-1:frame>=10?frame-10:frame,false,color);
 }
 void DrawSites(){
  V p=CursorInField(Input.mousePosition,Screen.width,Screen.height);
  if(qa&&placing!=0)p=SiteRect(38).center;
  int hover=SiteAt(p),focus=0;
  for(int i=1;i<=Raid.Sites;i++){
   Rect tile=SiteRect(i);int id=System.Array.IndexOf(r.site,i);
   bool empty=id<0||id==placing;
   if(placing>0){
    var tint=empty?jade:red;
    Fill(Inset(tile,2),new Color(tint.r,tint.g,tint.b,i==hover?.52f:.17f));
    Rim(Inset(tile,2),tint,i==hover?3:1);
   }
   if(empty)continue;
   float t=id==placed?Mathf.Clamp01((Time.unscaledTime-placedAt)/.42f):1;
   Box(tile.x+5,tile.yMax-9,60,7,new Color(.02f,.04f,.035f,.39f));
   Structure(id,tile.center+new V(0,-4-26*(1-t)*(1-t)),59,t);
   if(hover==i)focus=id;
  }
  if(placing!=0){
   bool valid=r.Available(placing,hover);
   Structure(placing,hover==0?p:SiteRect(hover).center-new V(0,4),59,valid?.92f:.62f);
   Surface(new Rect(310,24,660,52),0);
   Text(310,34,660,Raid.Plans[placing].name+"   /   "+(hover==0?"녹색 타일을 선택하세요":valid?"클릭하여 배치":"사용 중인 타일")+"    ·    우클릭 취소",18,valid?jade:paper);
  }else if(focus>0&&!inventory&&arrivalTag<=Time.unscaledTime){
   var info=Raid.Plans[focus];Surface(new Rect(310,24,660,52),0);
   Text(310,34,660,info.name+"   ·   "+info.benefit+"    /    클릭하여 이동",17,paper);
  }
 }
 Rect FullCare=>new Rect(418,578,216,47);
 Rect FieldCare=>new Rect(646,578,216,47);
 void RecoveryInput(){
  if(!Input.GetMouseButtonDown(0))return;
  var p=CursorInField(Input.mousePosition,Screen.width,Screen.height);
  bool paid=FullCare.Contains(p);
  if((paid||FieldCare.Contains(p))&&r.Recover(paid)){
   arrivalTag=Time.unscaledTime+3;
   arrivalLabel=paid?"치료 완료    ·    체력 100":"응급 처치    ·    체력 30";
  }
 }
 void RecoveryPanel(){
  Box(0,0,1280,720,new Color(.015f,.022f,.02f,.42f));
  Surface(new Rect(407,173,466,119),0,16);
  Text(407,189,466,"구조 완료    /    중상",24,gold);
  Text(407,237,466,"손실  $ "+r.lost.ToString("N0")+"     ·     파우치 "+r.rescued+"개 창고 회수",16,paper);
  Resident(new V(702,421),false);
  Surface(new Rect(385,466,510,184),0,16);
  Text(385,481,510,"보유  $ "+r.dollars.ToString("N0")+(r.Built(4)?"    ·    의무실 할인":""),18,gold);
  Text(385,526,510,r.dollars<r.Fee?"치료비가 부족합니다. 무료 응급 처치를 받으세요.":"완전 치료  100 HP      /      응급 처치  30 HP",16,paper);
  ButtonSkin(FullCare,"완전 치료   $ "+r.Fee,r.dollars>=r.Fee);
  ButtonSkin(FieldCare,"무료 응급 처치   30 HP");
 }
 void DrawHome(){
  Pic("Platform",0,0,1280,720);
  Pic("Randall",142,221,211,141,2,2,1);
  if(!r.injured)DrawSites();
  if(r.injured){RecoveryPanel();return;}
  Resident(position,false);
  if(inventory||placing!=0)return;
  Surface(new Rect(36,25,247,48),2);Label(37,33,244,"폐역 기지    /    T"+r.Level,19,night);
  Surface(new Rect(897,22,294,53),0);Emblem(8,911,31,33);Emblem(7,1017,31,36);
  Text(949,33,64,r.tokens.ToString(),17,paper);Text(1055,33,128,"$ "+r.dollars.ToString("N0"),17,gold);
  Control(Gear,"");Emblem(5,1214,29,36);
  var cursor=CursorInField(Input.mousePosition,Screen.width,Screen.height);
  for(int i=0;i<4;i++){
   bool near=V.Distance(position,stops[i])<95;
   float x=i==0?270:stops[i].x,y=i==3?635:142;
   bool hot=Mathf.Abs(cursor.x-stops[i].x)<145&&(i==3?cursor.y>535:cursor.y>115&&cursor.y<395);
   var sign=new Rect(x-97,y,194,51);
   Surface(sign,near||hot?2:0);Emblem(i,x-87,y+5,40);
   Label(x-47,y+9,140,i==2&&Stage(r)>=2?new[]{"","","수동공방","정밀공방","자동 가공대"}[Stage(r)]:stationNames[i],17,near||hot?night:paper);
   if(near){Surface(new Rect(x-80,y-39,160,38),3);Text(x-80,y-36,160,Key(10)+"   "+new[]{"거래하기","창고 열기","정비하기","노선 보기"}[i],15,gold);}
   if(walkTo==i)Emblem(10,stops[i].x-17,stops[i].y-34,34);
  }
  if(arrivalTag>Time.unscaledTime){Surface(new Rect(409,28,462,51),3);Emblem(9,419,30,45);Text(470,36,387,arrivalLabel,17,paper);}
  Box(30,658,405,39,ink);Text(30,662,405,"WASD  이동    ·    시설 클릭    ·    "+Key(13)+"  가방",15,paper);
 }
}
