using UnityEngine;
using V=UnityEngine.Vector2;
using static UnityEngine.Mathf;

public partial class Floodline {
 string StripName=>SkyDock||r.Hall?null:r.district==0?r.plant?"DeepStrip":null:r.Deep?r.district==5?"HighStrip":"DeepStrip":r.district<=3?"EastStrip":"HighStrip";
 void Strip(float scroll){
  int panel=r.district==0?2:r.Deep?r.district==5?2:r.district-2:r.district<=3?r.district-1:r.district-4;
  var tex=art[StripName];
  float v=panel==0?0:panel==1?.334f:.667f;
  float bottom=panel==0?.329f:panel==1?.659f:.996f;
  if(StripName=="DeepStrip"){v=panel==0?0:panel==1?.33f:.666f;bottom=panel==0?.323f:panel==1?.658f:.996f;}
  v+=.008f;bottom-=.009f;
  float h=760,w=h*tex.width/(tex.height*(bottom-v));
  GUI.DrawTextureWithTexCoords(new Rect(-Clamp(scroll,10,w-1292),-23,w,h),tex,new Rect(.003f,1-bottom,.994f,bottom-v));
  if(r.won)return;
  float unit=w*.8f;
  for(int i=0;i<3;i++){
   float x=i*unit-r.cam/WorldSpan;
   if(x>1280||x+unit<0)continue;
   GUI.DrawTextureWithTexCoords(new Rect(x,599,unit,138),tex,new Rect(i%2==0?.1f:.9f,1-bottom,i%2==0?.8f:-.8f,138/h*(bottom-v)));
  }
 }
 void Streak(V a,V b,float size,Color c){
  V d=b-a;var old=GUI.matrix;
  GUI.matrix=old*Matrix4x4.TRS(a,Quaternion.Euler(0,0,Atan2(d.y,d.x)*Rad2Deg),Vector3.one);
  Box(0,-size*.5f,d.magnitude,size,c);GUI.matrix=old;
 }
 void Rifleman(V p,V dir,bool player,bool moving,float distance,float flash,float pain){
  if(dir.sqrMagnitude<.1f)dir=V.right;
  var old=GUI.matrix;
  float face=dir.x<0?-1:1;
  float phase=distance*.067f;
  float bob=moving?Abs(Sin(phase))*4:0;
  LightPool(p,78,22,new Color(0,0,0,.72f));
  rig=player?"Rook":"Warden";
  root=old*Matrix4x4.TRS(p,Quaternion.identity,new Vector3(face*.62f,.51f,1));
  Vector2 ToRig(V world)=>new V(world.x*face/.62f,world.y/.51f);
  V hip=new V(0,-61-bob);
  V dirMove=player?r.move.normalized:dir;
  for(int i=0;i<2;i++){
   float side=i==0?-1:1;
   V stride=ToRig(dirMove*Sin(phase)*side*18);
   V shoe=new V(13*side,-6)+(moving?stride+new V(0,-Max(0,side*Cos(phase))*17):new V(6*side,-3));
   V knee=Joint(hip,shoe,39,-1);
   Bone(8,hip,knee,29,1);Bone(9,knee,shoe,23,1);Piece(10,shoe,28,19);
  }
  V shoulder=hip+new V(3,-45);
  if(!player||r.gear.Worn(Loadout.Zone.Back)>=0)Piece(13,hip+new V(-21,-30),38,57,-8);
  Piece(2,hip,42,29);Piece(1,hip+new V(1,-26),47,60,5);
  if(!player||r.gear.Worn(Loadout.Zone.Armor)>=0)Piece(14,hip+new V(3,-27),44,56);
  if(player)Piece(15,shoulder+new V(-29,3),66,22,moving?-10:0);
  else Piece(3,shoulder,52,35);
  float angle=Atan2(dir.y,Abs(dir.x))*Rad2Deg;
  V joint=p+new V(3*face,-42-bob*.5f)-dir*Max(0,flash)*28;
  V tip=joint+dir*(player&&Arsenal.Model(r.GunId)==2?20:45);
  int gunId=player?r.GunId:94;
  void Head()=>Piece(0,shoulder+new V(5,-21),44,47,angle*.32f,pain>0?.45f:1);
  if(dir.y>=0)Head();
  for(int i=0;i<2;i++){
   V a=shoulder+new V(i==0?8:-11,0);
   V hand=ToRig(joint-p+dir*(i==0?22:6)+new V(0,3));
   V elbow=Joint(a,hand,31,1);
   Bone(4,a,elbow,22,1);Bone(5,elbow,hand,19,1);Piece(6,hand,18,16);
  }
  GUI.matrix=old*Matrix4x4.TRS(joint,Quaternion.Euler(0,0,angle*face),new Vector3(face,1,1));
  GunArt("Gun"+gunId,new Rect(-14,-8,61,20),false,1,false);
  if(dir.y<0)Head();
  GUI.matrix=old;
  if(flash>0){
   bool laser=Arsenal.Model(gunId)==4;
   int frame=Clamp((int)((1-flash/(player?.105f:.14f))*16),0,15);
   LightPool(tip,66,36,laser?new Color(.12f,.93f,1,.75f):new Color(1,.6f,.17f,.7f));
   GUI.matrix=old*Matrix4x4.TRS(tip,Quaternion.Euler(0,0,Atan2(dir.y,dir.x)*Rad2Deg),Vector3.one);
   Pic("Flare1_"+frame,-10,-23,64,46,1,1,0,false,laser?new Color(.3f,1,2,.9f):new Color(1.3f,.94f,.69f,.9f));
   GUI.matrix=old;
  }
 }
 void YardView(Matrix4x4 basis){
  V cam=r.YardCam;
  V kick=r.shine>0?-r.aim*(r.shine*48):V.zero;
  GUI.matrix=basis*Matrix4x4.Translate(kick-cam);
  Pic("Canopy",-670,-410,3300,1800,1,1,0,false,new Color(.65f,.7f,.7f));
  Pic("Sluice",-9,-10,Raid.extent+18,Raid.depth+35);
  for(int j=0;j<14;j++){
   float tx=j*148;
   Pic("Marsh",tx-38,-96+Sin(j*8)*32,218,237,2,2,3);
   Pic("Marsh",tx-29,871+Cos(j*4)*31,210,226,2,2,3);
  }
  for(int j=-1;j<7;j++){
   Pic("Marsh",-122,95+j*133,177,199,2,2,3);
   Pic("Marsh",1890,54+j*149,184,218,2,2,3);
  }
  Pic("EvacGate",1777,344,146,178);
  Pic("StationProps",46,679,146,143,3,3,1);
  Pic("Shelters",976,255,86,95,3,2,3);
  Text(900,223,240,r.signalOff?"중계기 차단":"경보 중계기",15,r.signalOff?jade:amber);
  Text(1740,303,215,"발전소  ›",18,gold);Text(28,652,189,"정비선  ·  반출",16,mint);
  foreach(var c in r.caches){
   if(c.Empty||!r.sites.TryGetValue(c,out var pt))continue;
   LightPool(pt,78,24,new Color(0,0,0,.65f));
   if(c.body)DrawArt("Kit0",new Rect(pt.x-24,pt.y-37,48,42));else Pic("Ruins2",pt.x-31,pt.y-36,62,44);
   if(!c.opened)Emblem(1,pt.x-14,pt.y-70,28);
  }
  V up=new V(0,-42);
  void People(float lo,float hi){
   foreach(var e in r.watchers){
    if(e.hp<=0||e.pos.y<lo||e.pos.y>=hi)continue;
    V dir=((e.warn>0?e.line:e.alert>0?e.last:e.anchor)-e.pos).normalized;
    Rifleman(e.pos,dir,false,e.moving,e.walk,e.flash,e.hurt);
    if(e.alert>0||e.hp<84)Bar(e.pos.x-31,e.pos.y-108,62,4,e.hp/84,red);
    if(e.warn>0)Streak(e.pos+up,e.line+up,1.7f,new Color(1,.21f,.09f,.45f+.4f*Sin(e.warn*30)));
    if(e.flash>0)Streak(e.pos+up,e.end+up,2,amber);
   }
   if(r.foot.y>=lo&&r.foot.y<hi){
    if(r.GunId<0){
     var save=GUI.matrix;GUI.matrix=save*Matrix4x4.TRS(r.foot,Quaternion.identity,new Vector3(.52f,.52f,1))*Matrix4x4.Translate(new V(r.cam-r.x,-Ground));
     Actor(false);GUI.matrix=save;
    }else Rifleman(r.foot,r.aim,true,r.move.magnitude>0,r.travel,r.shine,r.hit);
   }
  }
  float from=0;
  foreach(int i in wallOrder){
   var b=Raid.walls[i];People(from,b.yMax);from=b.yMax;
   LightPool(new V(b.center.x,b.yMax),b.width+42,44,new Color(0,0,0,.78f));
   if(i>=8){
    bool fade=r.foot.x>b.x-35&&r.foot.x<b.xMax+35&&r.foot.y>b.y-101&&r.foot.y<b.yMax;
    LightPool(new V(b.center.x+33,b.yMax-20),b.width+106,110,new Color(0,0,0,.8f));
    Pic("PumpHouses",b.x-11,b.y-112,b.width+22,b.height+135,2,2,i-8,false,new Color(1,1,1,fade?.32f:1));
    continue;
   }
   int piece=i%3;
   Pic("Marsh",b.x-5,b.y-(piece==0?51:39),b.width+10,b.height+(piece==0?68:49),2,2,piece,i%2==1);
   if(i==7||i==2||i==1)Pic("Marsh",b.x-12,b.y-140,b.width+25,202,2,2,3,false,new Color(1,1,1,V.Distance(r.foot,b.center)<140?.42f:1));
  }
  People(from,1200);
  if(r.shine>0){
   V a=r.origin+up+r.aim*(r.GunId>=0&&Arsenal.Model(r.GunId)==2?18:39);
   bool laser=r.GunId>=0&&Arsenal.Model(r.GunId)==4;
   if(laser)Streak(a,r.trace+up,10,new Color(.04f,.79f,1,r.shine*3));
   Streak(a,r.trace+up,2,laser?Color.cyan:new Color(1,.84f,.42f,r.shine*9));
   if(r.markHit>0||r.blockedShot)for(int i=0;i<9;i++){
    V d=new V(Cos(i*2.4f),Sin(i*2.4f));
    Streak(r.trace+up+d*(1-r.shine*8)*22,r.trace+up+d*28,2,r.blockedShot?gold:ivory);
   }
  }
  if(r.cd>0&&r.GunId>=0&&Arsenal.Model(r.GunId)!=4){
   float elapsed=Arsenal.Cycle(r.GunId)-r.cd;
   if(elapsed<.3f){V brassAt=r.origin+up+new V(-elapsed*148,950*elapsed*elapsed-174*elapsed);Streak(brassAt,brassAt+new V(5,3),3,gold);}
  }
  GUI.matrix=basis;
  if(r.hit>0)Box(0,0,1280,720,new Color(.77f,.06f,.02f,r.hit));
  Banner(new Rect(28,631,291,64));
  Badge(0,new Rect(12,634,55,55));
  Bar(72,648,181,11,r.hp/100,red);Bar(72,668,181,6,r.energy/100,jade);
  Text(252,642,53,CeilToInt(Max(0,r.hp)).ToString(),18,ivory);
  Banner(new Rect(913,626,340,71));
  Badge(3,new Rect(1213,635,53,53));
  if(r.GunId>=0){
   DrawArt(Loadout.Book[r.GunId].picture,new Rect(930,632,122,56));
   Caption(1057,634,156,Arsenal.names[6+Arsenal.Model(r.GunId)],16,ivory);
   Bar(1058,675,135,4,1-r.cd/Arsenal.Cycle(r.GunId),gold);
  }else Text(925,643,284,"보급함에서 총기 획득",17,gold);
  Banner(new Rect(443,12,394,58),true);
  Text(516,22,248,r.signalOff?"중계기 차단":"저수지 마당",18,ivory);
  void Guide(V goal,string label,Color tone){
   V d=goal-r.foot;
   if(Abs(d.x)<540&&d.y<320&&d.y> -315)return;
   V v=new V(640,360)+d/Max(Abs(d.x)/565,Abs(d.y)/232);
   Badge(2,new Rect(v.x-19,v.y-19,38,38));
   Text(v.x-68,v.y+14,136,label,16,tone);
  }
  Guide(Raid.boat,"정비선",mint);Guide(Raid.plantDoor,"발전소",gold);
  string tip=V.Distance(r.foot,Raid.plantDoor)<82?"발전소 진입":V.Distance(r.foot,Raid.boat)<79?"정비선 반출":V.Distance(r.foot,Raid.tower)<80&&!r.signalOff?"경보 차단":r.YardCache(r.foot)!=null?"수색":"";
  if(tip!="")Hint(Key(10)+(tip.Contains("진입")||tip.Contains("반출")?" 길게   ":"   ")+tip,640,601,232);
  if(r.confirm>0)Bar(552,645,176,6,r.confirm/(tip.Contains("진입")?.75f:2),gold);
  if(r.usingItem!=null)Hint(r.usingItem.Info.name+" "+r.useTime.ToString("0.0"),640,142,216);
  V m=CursorInField(Input.mousePosition,Screen.width,Screen.height);
  float gap=6+r.bloom*2+(Held(20)?0:4);
  for(int i=0;i<4;i++){
   float a=i*PI/2+(r.markHit>0?.785f:0);V d=new V(Cos(a),Sin(a));
   Streak(m+d*gap,m+d*(gap+10),4,night);Streak(m+d*gap,m+d*(gap+10),2,r.markHit>0?amber:ivory);
  }
  if(r.entry>0)Box(0,0,1280,720,new Color(0,0,0,r.entry*1.8f));
  GUI.matrix=basis*Matrix4x4.TRS(new V(640,360)*(1-uiScale),Quaternion.identity,Vector3.one*uiScale);
  if(inventory)DrawBag();
  if(r.hp<=0)Hint("부상  ·  폐역으로 귀환 중",640,300,310);
  if(paused)Controls();if(askLeave)ExitPrompt();
 }
 readonly int[] wallOrder={8,3,10,7,0,5,2,1,6,4,9,11};
}
