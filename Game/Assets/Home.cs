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
  for(int i=0;i<4;i++){
   if(Input.GetMouseButtonDown(0)&&Mathf.Abs(cursor.x-stops[i].x)<145&&
     (i==3?cursor.y>535:cursor.y>115&&cursor.y<395))walkTo=i;
   if(Down(10)&&V.Distance(position,stops[i])<95){Visit(i);return;}
  }
  if(walkTo>=0){
   var gap=stops[walkTo]-position;
   if(gap.magnitude<12){Visit(walkTo);return;}
   dir=gap.normalized;
  }
  if(dir.x!=0)r.face=dir.x>0?1:-1;
  r.pace=Mathf.MoveTowards(r.pace,dir.magnitude,dt*10);
  var delta=dir*dt*(Held(2)?370:244);delta.y*=.79f;
  position+=delta;position.x=Mathf.Clamp(position.x,217,1130);position.y=Mathf.Clamp(position.y,343,584);
  float before=r.stride;r.run=Mathf.MoveTowards(r.run,Held(2)&&dir!=V.zero?1:0,dt*8);r.stride+=delta.magnitude/Mathf.Lerp(88,118,r.run);
  if((int)(before*2)!=(int)(r.stride*2))Sound("cloth",.15f);
 }
 void Resident(V feet,bool npc){
  var old=GUI.matrix;
  float s=.52f+feet.y*.00018f;
  GUI.matrix=old*Matrix4x4.TRS(feet,Quaternion.identity,new Vector3(s,s,1))*Matrix4x4.Translate(new Vector3(r.cam-(npc?r.foe:r.x),-Ground));
  Actor(npc);GUI.matrix=old;
 }
 // Atlas index is stable. Each installation follows its own saved facility flag.
 static readonly (int id,float x,float bottom,float size)[] props={
  (4,18,359,160),(10,412,296,178),(15,1139,444,135),
  (11,107,444,105),(23,4,441,110),(21,1120,315,148),
  (2,752,332,97),(8,1143,544,111),(6,416,342,100)
 };
 readonly bool[] mounted=new bool[props.Length];
 readonly float[] mountedAt=new float[props.Length];
 void SyncProps(){
  for(int i=0;i<props.Length;i++){mounted[i]=r.Built(props[i].id);mountedAt[i]=-5;}
 }
 void DrawProps(){
  var mousePos=CursorInField(Input.mousePosition,Screen.width,Screen.height);
  for(int i=0;i<props.Length;i++){
   var (id,x,bottom,size)=props[i];
   if(!r.Built(id))continue;
   if(!inventory&&!mounted[i]){
    mounted[i]=true;mountedAt[i]=Time.unscaledTime;
    arrivalTag=Time.unscaledTime+2.5f;arrivalLabel=Raid.Plans[id].name+" 설치 완료";
   }
   float t=inventory?1:Mathf.Clamp01((Time.unscaledTime-mountedAt[i])/.65f);
   float y=bottom-size-38*(1-t)*(1-t)+6*Mathf.Sin(t*12)*t*(1-t);
   Pic("StationProps",x,y,size,size,3,3,i,false,new Color(1,1,1,Mathf.Min(1,t*3)));
   if(!inventory&&new Rect(x,y,size,size).Contains(mousePos)){
    var info=Raid.Plans[id];
    Surface(new Rect(418,25,444,49),3);
    Text(418,33,444,info.name+"    ·    "+info.benefit,16,paper);
   }
  }
 }
 int shownStage;
 float installedAt;
 static int Stage(Raid game)=>game.Built(31)||game.Built(25)?4:game.Built(13)?3:game.Built(3)?2:game.powered?1:0;
 void Workshop(){
  int stage=Stage(r);
  if(stage==0)return;
  if(!inventory&&stage!=shownStage){
   shownStage=stage;installedAt=Time.unscaledTime;
   arrivalTag=installedAt+2.5f;
   arrivalLabel=new[]{"","발전기","수동공방","정밀공방","자동 가공대"}[stage]+" 설치 완료";
  }
  float p=inventory?1:Mathf.Clamp01((Time.unscaledTime-installedAt)/.65f);
  void Mount(int frame,float x,float width,float bottom,bool fresh){
   float t=fresh?p:1;
   float y=bottom-width-44*(1-t)*(1-t)+Mathf.Sin(t*12)*6*t*(1-t);
   Pic("BenchStages",x,y,width,width,2,2,frame,false,new Color(1,1,1,Mathf.Min(1,t*3)));
  }
  Mount(0,855,92,350,stage==1);
  if(stage>=2)Mount(stage-1,952,149,348,true);
 }
 void DrawHome(){
  Pic("Platform",0,0,1280,720);
  Pic("Randall",142,221,211,141,2,2,1);
  DrawProps();Workshop();
  Resident(position,false);
  if(inventory)return;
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
