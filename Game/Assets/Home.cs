using UnityEngine;
using V=UnityEngine.Vector2;
public partial class Floodline{
 bool home,trading;float arrivalTag;string arrivalLabel;
 int returnTokens,returnDollars,returnValue;
 float arrival;
 int walkTo=-1;
 V position;
 readonly V[] stops={new(332,364),new(640,352),new(986,359),new(640,566)};
 readonly string[] stationNames={"보급관 랜달","창고","공방","출격"};
 void Visit(int i){
  walkTo=-1;OpenBag(true);routeMenu=i==3;ResetTrade();trading=i==0;depot=i!=1;planning=i==3;
  planZone=routeMenu?r.DepartureZone:r.district;planId=6*(planZone+1);if(i==2)Workshop();
 }
 int room=-1,roomGoal;
 V roomFeet,roomCursor;
 Rect PlazaExit=>new Rect(518,634,244,58);
 // StationIcons atlas, except the first-aid kit from the inventory artwork.
 static readonly int[] wingEmblems={15,-1,2,13,6,14};
 Rect Door(int g)=>new Rect(Mathf.Clamp(r.yard[g].x-60,8,1152),r.yard[g].y-19,120,39);
 void DoorSign(int g,bool hot){
  var b=Door(g);
  Control(b,"",hot?2:0);
  if(hot&&Input.GetMouseButton(0))b.y+=2;
  float x=b.x+13,y=b.center.y-14;
  if(wingEmblems[g]<0)Item(14,x,y,28);
  else Emblem(wingEmblems[g],x,y,28);
  Label(b.x+45,b.center.y-15,60,Raid.Wings[g],15,hot?night:ivory);
 }
 int DoorAt(V p){
  for(int g=0;g<6;g++)if(r.WingCount(g)>0&&Door(g).Contains(p))return g;
  return -1;
 }
 bool ByStairs=>roomFeet.y>=555&&Mathf.Abs(roomFeet.x-640)<115;
 void EnterRoom(int wing){
  room=wing;roomGoal=0;walkTo=-1;roomFeet=new V(640,580);r.pace=r.run=0;
 }
 void ExitRoom(){room=-1;roomGoal=0;r.pace=r.run=0;}
 V Machine(int id){
  int slot=0;
  for(int n=1;n<id;n++)if(Raid.Wing(n)==room)slot++;
  return new V(215+170*slot,374);
 }
 int RoomFocus(V cursor,bool near){
  for(int n=1;n<=36;n++)if(Raid.Wing(n)==room&&r.Built(n)){
   V d=cursor-Machine(n);
   if(near?d.magnitude<84:Mathf.Abs(d.x)<76&&d.y>=-155&&d.y<=0)return n;
  }
  return 0;
 }
 void WalkRoom(float dt,V dir,V cursor,bool click,bool use,bool sprint){
  roomCursor=cursor;
  if(click&&(PlazaExit.Contains(cursor)||cursor.y>=610&&Mathf.Abs(cursor.x-640)<105)||use&&ByStairs){
   ExitRoom();return;
  }
  if(click)roomGoal=RoomFocus(cursor,false);
  if(dir!=V.zero)roomGoal=0;
  int id=RoomFocus(roomFeet,true);
  if(use&&id>0)roomGoal=id;
  if(roomGoal!=0){
   V gap=Machine(roomGoal)+new V(0,46)-roomFeet;
   if(gap.magnitude<16){
    Visit(2);planning=true;FocusPlan(roomGoal);roomGoal=0;r.pace=r.run=0;return;
   }
   dir=gap.normalized;
  }
  V old=roomFeet;
  roomFeet+=dir*dt*(sprint?380:250);
  if(dir.y>0&&roomFeet.y>=625&&Mathf.Abs(roomFeet.x-640)<105){ExitRoom();return;}
  roomFeet.x=Mathf.Clamp(roomFeet.x,135,1145);roomFeet.y=Mathf.Clamp(roomFeet.y,395,632);
  if(dir.x!=0)r.face=dir.x>0?1:-1;
  r.pace=Mathf.MoveTowards(r.pace,dir.magnitude,dt*10);
  r.run=Mathf.MoveTowards(r.run,sprint&&dir!=V.zero?1:0,dt*8);
  float prior=r.stride;r.stride+=V.Distance(old,roomFeet)/Mathf.Lerp(88,118,r.run);
  if((int)(prior*2)!=(int)(r.stride*2))Sound("stepB",.19f);
 }
 void DrawRoom(){
  Pic("Rooms"+room/2,0,0,1280,720,1,2,room%2);
  int hot=RoomFocus(roomCursor,false),near=RoomFocus(roomFeet,true);
  for(int n=1;n<=36;n++)if(Raid.Wing(n)==room&&r.Built(n)){
   V p=Machine(n);
   Structure(n,p-new V(0,74),hot==n?160:151,1);
   if(room==0&&n==1){
    var matrix=GUI.matrix;
    GUIUtility.RotateAroundPivot(r.time*108,p-new V(0,76));
    Pic("TurbineFan",p.x-21,p.y-97,42,42);GUI.matrix=matrix;
   }
   if(n==3){
    float u=r.time%1.8f;
    float lift=1-Mathf.SmoothStep(0,1,u/.29f)+Mathf.SmoothStep(0,1,(u-.48f)/.86f);
    Pic("Press64",p.x+15,p.y-88,75,88);
    Pic("Ram64",p.x+45,p.y-80-20*lift,27,42);
    if(u>=.29f&&u<.56f)Pic("hit-spark",p.x-22,p.y-85,154,87,4,4,(int)((u-.29f)*56));
   }
   if(n==12){
    Pic("Freight64",p.x-41,p.y-84,82,84);
    float closed=Mathf.SmoothStep(0,1,Mathf.Clamp01(.55f+1.4f*Mathf.Cos(r.time*.81f)));
    for(int slat=0;slat<9;slat++){
     float height=Mathf.Clamp(72*closed-8*slat,0,8);
     if(height>0)Pic("Shutter64",p.x-33,p.y-76+8*slat,66,height);
    }
   }
   float pulse=Mathf.Pow(.5f+.5f*Mathf.Sin(r.time*(room==2?6:3)+n),4);
   LightPool(p-new V(0,62),88,67,new Color(1,.64f,.21f,.08f+pulse*.36f));
  }
  Resident(roomFeet,false);
  if(inventory)return;
  Banner(new Rect(448,18,384,58),true);
  Text(464,31,352,Raid.Wings[room]+"    "+r.WingCount(room)+" / 6",19,paper);
  int focus=hot>0?hot:near;
  if(focus>0)Hint((focus==near?Key(10)+"   ":"")+Raid.Plans[focus].name,Machine(focus).x,183,185);
  Control(PlazaExit,(ByStairs?Key(10)+"    ":"")+"폐역 광장으로  ↓",PlazaExit.Contains(roomCursor)?2:0,true,18);
 }
 void WalkHome(){
  float dt=Mathf.Min(.05f,Time.deltaTime);
  r.time+=dt;
  if(r.usingItem!=null){r.Tick(dt,default);if(r.usingItem==null)r.SaveHome();}
  V dir=new V((Held(1)?1:0)-(Held(0)?1:0),(Held(3)?1:0)-(Input.GetKey(KeyCode.W)?1:0)).normalized;
  if(dir!=V.zero)walkTo=-1;
  var cursor=CursorInField(Input.mousePosition,Screen.width,Screen.height);
  if(room>=0){WalkRoom(dt,dir,cursor,Input.GetMouseButtonDown(0),Down(10),Held(2));return;}
  int wing=WingAt(cursor);
  int door=DoorAt(cursor);
  if(Input.GetMouseButtonDown(0)){
   if(door>=0){EnterRoom(door);return;}
   if(wing>=0){walkTo=-1;return;}
  }
  if(door>=0)wing=door;
  if(wing>=0&&Input.GetMouseButtonDown(1)){
   for(int id=36;id>0;id--)if(r.Built(id)&&Raid.Wing(id)==wing){StartPlacement(id);return;}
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
   bool Occupied(V q){
    for(int g=0;g<6;g++){
     var d=q-r.yard[g];
     if(Mathf.Abs(d.x)<82&&d.y>=-29&&d.y<=4&&r.WingCount(g)>0)return true;
    }
    return false;
   }
   if(!Occupied(new V(next.x,position.y)))position.x=next.x;
   if(!Occupied(new V(position.x,next.y)))position.y=next.y;
  }
  delta=position-previous;
  float before=r.stride;r.run=Mathf.MoveTowards(r.run,Held(2)&&dir!=V.zero?1:0,dt*8);r.stride+=delta.magnitude/Mathf.Lerp(88,118,r.run);
  if((int)(before*2)!=(int)(r.stride*2))Sound("stepB",.19f);
 }
 void Resident(V feet,bool npc){
  var old=GUI.matrix;
  float s=.52f+feet.y*.00018f;
  GUI.matrix=old*Matrix4x4.TRS(feet,Quaternion.identity,new Vector3(s,s,1))*Matrix4x4.Translate(new Vector3(r.cam-(npc?r.foe:r.x),-Ground));
  Actor(npc);GUI.matrix=old;
 }
 int placing,placed;
 bool suggestLayout,flipPreview,returnTree;
 float placedAt;
 static int Stage(Raid game)=>game.Built(31)||game.Built(25)?4:game.Built(13)?3:game.Built(3)?2:game.powered?1:0;
 static float SpanAt(V foot,int count)=>Mathf.Lerp(180,203,(foot.y-405)/164)*(count>=4?.99f:.76f)+5*(count%4);
 int WingAt(V p){
  int found=-1;float depth=0;
  for(int g=0;g<6;g++){
   V q=r.yard[g];int count=r.WingCount(g);
   float w=SpanAt(q,count);
   if(count>0&&q.y>depth&&new Rect(q.x-w*.44f,q.y-w*.64f,w*.88f,w*.65f).Contains(p)){found=g;depth=q.y;}
  }
  return found;
 }
 V PreviewFoot(V cursor){
  var anchor=r.yard[Raid.Wing(placing)];
  if(suggestLayout)return Raid.Layout[Raid.Wing(placing)];
  var foot=qa?anchor:cursor+new V(0,32);
  if(!qa&&(cursor.y<300||cursor.y>625))return foot;
  return r.SnapSite(placing,V.Distance(foot,anchor)<18?anchor:foot);
 }
 void StartPlacement(int id){
  ExitRoom();
  if(!r.CanInstall(id)){Notice(r.dollars<Raid.Labor(id)?"시공비가 $ "+(Raid.Labor(id)-r.dollars)+" 부족합니다. 보급관에게 환금품을 판매하세요.":"선행 조건과 납품 수량, 토큰을 확인하세요.");return;}
  returnTree=!r.Built(id);flipPreview=false;suggestLayout=returnTree&&r.WingCount(Raid.Wing(id))==0;home=true;OpenBag(false);walkTo=-1;placing=id;arrivalTag=0;r.pace=r.run=0;
 }
 void ConfirmSite(V tile){
  if(placing==0||!r.CanInstall(placing))return;
  int oldFlip=r.reversed;
  if(flipPreview)r.reversed^=1<<Raid.Wing(placing);
  if(!r.Install(placing,tile,suggestLayout)){r.reversed=oldFlip;arrivalLabel="배치 공간이 부족합니다. R로 추천 배치를 확인하세요.";arrivalTag=Time.unscaledTime+2;return;}
  suggestLayout=false;
  placed=placing;placing=0;flipPreview=false;
  if(returnTree){Visit(2);planning=true;FocusPlan(placed);}
  placedAt=Time.unscaledTime;arrivalTag=placedAt+2;
  arrivalLabel=Raid.Plans[placed].name+" 배치 완료";Sound("cloth",.45f);
 }
 void PlacementInput(){
  if(Input.GetKeyDown(KeyCode.Escape)||Input.GetMouseButtonDown(1)){
   int id=placing;placing=0;suggestLayout=false;Visit(2);planning=id!=1||r.powered;FocusPlan(id);return;
  }
  if(Input.GetKeyDown(KeyCode.F)){flipPreview=!flipPreview;return;}
  if(Input.GetKeyDown(KeyCode.Return)){ConfirmSite(suggestLayout?Raid.Layout[Raid.Wing(placing)]:r.SnapSite(placing,r.yard[Raid.Wing(placing)]));return;}
  if(Input.GetKeyDown(KeyCode.R)){suggestLayout=!suggestLayout;return;}
  if(Input.GetMouseButtonDown(0))ConfirmSite(PreviewFoot(CursorInField(Input.mousePosition,Screen.width,Screen.height)));
 }
 // Negative values are workshop sprites, 0..8 station props, 10..25 industrial props.
 static readonly int[] propArt={0,-1,6,-2,0,10,8,11,7,12,1,3,13,-3,14,2,15,16,17,18,19,5,20,4,21,-4,22,6,23,11,24,-4,16,19,5,8,25};
 void Structure(int id,V center,float size,float alpha){
  int frame=propArt[id],cols=frame<0?2:frame<10?3:4;
  string atlas=frame<0?"BenchStages":frame<10?"StationProps":"YardMachines";
  var color=id>26?new Color(.74f,.91f,1,alpha):new Color(1,1,1,alpha);
  Pic(atlas,center.x-size/2,center.y-size/2,size,size,cols,cols,frame<0?-frame-1:frame>=10?frame-10:frame,false,color);
 }
 // Tight UV bounds preserve each building's contact line.
 static readonly Rect[] districtArt={
  new(1,1,499,490),new(508,1,508,490),new(1021,1,514,490),
  new(1,493,500,530),new(506,520,508,503),new(1018,520,517,503),
  new(1,1,509,500),new(513,1,510,500),new(1025,1,510,500),
  new(1,505,506,518),new(508,505,514,518),new(1024,505,511,518)
 };
 void DistrictArt(int g,bool high,Rect box,Color color){
  Rect src=districtArt[g+(high?6:0)];
  float scale=Mathf.Min(box.width/src.width,box.height/src.height);
  var dst=new Rect(box.center.x-src.width*scale/2,box.yMax-src.height*scale,src.width*scale,src.height*scale);
  GUI.color=new Color(.035f,.028f,.017f,.67f*color.a);
  for(int n=0;n<4;n++){
   var edge=dst;edge.position+=new V(n==0?-1:n==1?1:0,n==2?-1:n==3?1.5f:0);
   GUI.DrawTextureWithTexCoords(edge,art[high?"YardHigh":"YardLow"],new Rect(src.x/1536,1-src.yMax/1024,src.width/1536,src.height/1024));
  }
  GUI.color=color;
  GUI.DrawTextureWithTexCoords(dst,art[high?"YardHigh":"YardLow"],new Rect(src.x/1536,1-src.yMax/1024,src.width/1536,src.height/1024));
  GUI.color=Color.white;
 }
 Texture2D pool;
 void LightPool(V center,float w,float h,Color tint){
  if(!pool){
   pool=new Texture2D(96,48,TextureFormat.RGBA32,false);pool.wrapMode=TextureWrapMode.Clamp;
   for(int y=0;y<48;y++)for(int x=0;x<96;x++){
    float a=Mathf.Clamp01(1-new V((x-47.5f)/47,(y-23.5f)/23).sqrMagnitude);
    pool.SetPixel(x,y,new Color(1,1,1,a*a*(3-2*a)));
   }
   pool.Apply(false,true);
  }
  GUI.color=tint;GUI.DrawTexture(new Rect(center.x-w/2,center.y-h/2,w,h),pool);GUI.color=Color.white;
 }
 void DrawWing(int g,V foot,int count,bool ghost,bool valid,int previewId=0){
  float w=previewId!=0?262:SpanAt(foot,count),h=w*.82f;
  float fade=ghost?.8f:1;
  if(previewId==0&&!ghost&&placed>0&&Raid.Wing(placed)==g)fade=Mathf.Clamp01(.5f+2*(Time.unscaledTime-placedAt));
  LightPool(foot-new V(13,18),w*1.23f,w*.28f,new Color(.02f,.04f,.03f,.49f*fade));
  LightPool(foot-new V(0,10),w*1.06f,w*.15f,new Color(.03f,.02f,.01f,.56f*fade));
  if(ghost)LightPool(foot,w*1.25f,50,valid?new Color(.39f,1,.68f,.57f):new Color(1,.23f,.09f,.66f));
  var prior=GUI.matrix;
  bool mirror=(foot.x<640)^((r.reversed&(1<<g))!=0)^(ghost&&flipPreview);
  if(mirror)GUIUtility.ScaleAroundPivot(new V(-1,1),foot);
  DistrictArt(g,count>=4,new Rect(foot.x-w/2,foot.y-h,w,h),valid?new Color(1,1,1,fade):new Color(1,.52f,.43f,fade));
  GUI.matrix=prior;
  int next=0;
  for(int id=1;id<=36;id++)if(Raid.Wing(id)==g&&(r.Built(id)||ghost&&id==placing||id==previewId)){
   next++;
   if(next==2||next==5){
    float side=next==2?-1:1;
    var pos=foot+new V(side*w*.375f,next==2?4:-2);
    LightPool(pos,w*.46f,20,new Color(0,.02f,.01f,.57f*fade));
    Structure(id,pos-new V(0,w*.12f),w*.28f,fade);
   }
  }
  if(!ghost&&count>0)LightPool(foot-new V(0,w*.29f),w*.38f,w*.32f,new Color(1,.69f,.26f,fade*(.19f+.09f*Mathf.Sin(r.time*4+foot.x))));
  if(count>=3)LightPool(foot+new V(0,-8),w*.55f,w*.15f,new Color(1,.62f,.18f,(count==6?.21f:.13f)*fade));
 }
 readonly int[] depthOrder=new int[6];
 void DrawSites(){
  var cursor=CursorInField(Input.mousePosition,Screen.width,Screen.height);
  int held=placing>0?Raid.Wing(placing):-1;
  var preview=held<0?V.zero:PreviewFoot(cursor);
  bool valid=held>=0&&(suggestLayout||r.Available(placing,preview));
  V Feet(int g)=>g==held?preview:suggestLayout?Raid.Layout[g]:r.yard[g];
  for(int g=0;g<6;g++){
   int j=g;
   while(j>0&&Feet(depthOrder[j-1]).y>Feet(g).y){depthOrder[j]=depthOrder[j-1];j--;}
   depthOrder[j]=g;
  }
  bool player=false;
  foreach(int g in depthOrder){
   int count=r.WingCount(g)+(held==g&&!r.Built(placing)?1:0);
   if(count==0)continue;
   if(!player&&position.y<Feet(g).y){Resident(position,false);player=true;}
   DrawWing(g,Feet(g),count,g==held,g!=held||valid);
  }
  if(!player)Resident(position,false);
  if(inventory)return;
  if(held>=0){
   var anchor=r.yard[held];
   if(!suggestLayout&&preview!=anchor)LightPool(anchor,130,29,new Color(1,.78f,.38f,.6f));
   Surface(new Rect(259,24,762,52),0);
   Text(259,34,762,suggestLayout?"자동 배치    ·    F 좌우 반전    ·    R 수동    ·    클릭 확정    ·    우클릭 취소":Raid.Wings[held]+"   /   "+(valid?"클릭 배치   ·   Enter 가까운 빈자리":"좌우 마당의 빈 공간 선택")+"    ·    F 반전    ·    R 추천    ·    우클릭 취소",17,valid?jade:paper);
  }else{
   int focus=DoorAt(cursor);
   for(int g=0;g<6;g++)if(r.WingCount(g)>0){
    DoorSign(g,focus==g);
   }
   if(focus<0)focus=WingAt(cursor);
   if(focus>=0&&arrivalTag<=Time.unscaledTime){
    Surface(new Rect(371,24,492,52),0);
    Text(371,34,492,Raid.Wings[focus]+"    "+r.WingCount(focus)+" / 6     ·     명판 클릭 입장  ·  우클릭 이동",17,paper);
   }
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
  Text(385,481,510,"보유  $ "+r.dollars.ToString("N0")+(r.FreeCare>0?"    ·    무료 완전 치료 "+r.FreeCare+"회 남음":r.Built(4)?"    ·    의무실 25% 할인":""),18,gold);
  Text(385,526,510,r.retryGuide&&r.FreeCare>0?"맨손으로도 검끝이 빛날 때 "+Key(20)+" 패링 후 "+Key(4)+" 반격":r.dollars<r.Fee?"치료비가 부족합니다. 무료 응급 처치를 받으세요.":"완전 치료  100 HP      /      응급 처치  30 HP",16,paper);
  if(r.retryGuide&&r.FreeCare>0&&!r.WarnUnarmed)
   Hint(r.dollars<5?"무료 완전 치료 시 잔액 $5까지 지원 · 보급관에서 무기 구매":"보급관 랜달 · 보급 단검과 군도 각 $5",640,435,494);
  ButtonSkin(FullCare,r.FreeCare>0?"무료 완전 치료   100 HP":"완전 치료   $ "+r.Fee,r.dollars>=r.Fee);
  ButtonSkin(FieldCare,"무료 응급 처치   30 HP");
 }
 void DrawHome(){
  if(room>=0){DrawRoom();return;}
  Pic("Platform",0,0,1280,720);
  Pic("Randall",142,221,211,141,2,2,1);
  if(!r.injured)DrawSites();
  if(r.injured){RecoveryPanel();return;}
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
  if(arrivalTag>Time.unscaledTime&&arrivalLabel==null){Surface(new Rect(351,28,532,52),3);RewardIcons(365,35,1,returnTokens,returnDollars,returnValue);}
  else if(arrivalTag>Time.unscaledTime){Surface(new Rect(409,28,462,51),3);Emblem(9,419,30,45);Text(470,36,387,arrivalLabel,17,paper);}

 }
}
