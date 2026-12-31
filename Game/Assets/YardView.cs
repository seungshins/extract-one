using UnityEngine;
using V=UnityEngine.Vector2;
using static UnityEngine.Mathf;

public partial class Floodline {
 readonly System.Collections.Generic.Dictionary<(string,Rect),float[]> contactFeet=new();
 void Streak(V a,V b,float size,Color c){
  V d=b-a;var old=GUI.matrix;
  GUI.matrix=old*Matrix4x4.TRS(a,Quaternion.Euler(0,0,Atan2(d.y,d.x)*Rad2Deg),Vector3.one);
  Box(0,-size*.5f,d.magnitude,size,c);GUI.matrix=old;
 }
 void Rifleman(V p,V dir,bool player,bool moving,float distance,float flash,float pain,float collapse=0){
  if(dir.sqrMagnitude<.1f)dir=V.right;
  var old=GUI.matrix;
  float face=dir.x<0?-1:1;
  int gunId=player?r.GunId:r.district>=4?Arsenal.Gun(4):94;
  float recoil=Clamp01(flash/(player?.105f:.14f))*Min(1.8f,r.ShotKick(gunId));
  int model=Arsenal.Model(gunId);
  float progress=player?r.ReloadProgress:0;
  float Motion(float start,float end)=>SmoothStep(0,1,(progress-start)/(end-start));
  float hold=Motion(0,.2f)*(1-Motion(.81f,1));
  float seat=0;
  if(hold>0)for(int j=0;j<r.ReloadSteps;j++){
   float contact=r.SeatPoint(j),width=Min(.22f,.225f/r.ReloadSteps);
   seat=Max(seat,Motion(contact-width,contact)*(1-Motion(contact,contact+width)));
  }
  float rack=Motion(.70f,.81f)*(1-Motion(.81f,.93f));
  float tilt=model switch{3=>35,5=>8,6=>-19,2=>-23,_=>-11};
  float aimAngle=Lerp(Atan2(dir.y,Abs(dir.x))*Rad2Deg,tilt,hold)-recoil*7-rack*7;
  dir=new V(face*Cos(aimAngle*Deg2Rad),Sin(aimAngle*Deg2Rad));
  float bodyScale=player?.88f:.68f;
  float phase=distance*.056f;
  float bob=moving?Abs(Sin(phase))*4:0;
  LightPool(p,78,22,new Color(0,0,0,.72f));
  rig=player?"Rook":"Warden";
  root=old*Matrix4x4.TRS(p,Quaternion.identity,new Vector3(face*bodyScale,bodyScale,1));
  Vector2 ToRig(V world)=>new V(world.x*face/bodyScale,world.y/bodyScale);
  V hip=new V(-15*collapse,-74-bob+37*collapse);
  V dirMove=player?r.move.normalized:dir;
  for(int i=0;i<2;i++){
   float side=i==0?-1:1;
   V stride=ToRig(new V(dirMove.x,dirMove.y*.36f)*Sin(phase)*side*17);
   V shoe=new V(10*side,-5)+(moving?stride+new V(0,-Max(0,side*Cos(phase))*11):new V(6*side,-3));
   shoe.x+=side*collapse*14;
   V knee=Joint(hip,shoe,36.5f,-1);
   Bone(8,hip,knee,29,1);Bone(9,knee,shoe,23,1);Piece(10,shoe,28,19);
  }
  V shoulder=hip+new V(3-recoil*8+hold*4,-45+hold*3);
  if(!player||r.gear.Worn(Loadout.Zone.Back)>=0)Piece(13,hip+new V(-21,-30),38,57,-8);
  Piece(2,hip,42,29);Piece(1,hip+new V(1-recoil*4,-26),47,60,5-recoil*9);
  if(player){FittedVest(hip+new V(1-recoil*4,-26),5-recoil*9);Trim(shoulder,5-recoil*9,false);}
  else Piece(14,hip+new V(3,-27),44,56);
  if(player&&HelmStyle<3&&SuitStyle<4)Scarf(shoulder,moving?1:0,recoil);
  else if(!player)Piece(3,shoulder,52,35);
  float angle=Atan2(dir.y,Abs(dir.x))*Rad2Deg;
  V joint=p+new V(3*face,-Raid.SightHeight-(player?17:0)-bob*bodyScale+collapse*39)-dir*recoil*6;
  joint+=new V(face*(hold*5-rack*4),hold*4-seat*3);
  V tip=joint+dir*(Arsenal.Model(gunId)==3?58+ (Arsenal.Mod(gunId,0)==1?9:Arsenal.Mod(gunId,0)==2?4:0):player&&(Arsenal.Model(r.GunId)==2||Arsenal.Model(r.GunId)==6)?20:45);

  void Head()=>Piece(0,shoulder+new V(5,-21),44,47,angle*.32f,pain>0?.45f:1);
  if(dir.y>=0)Head();
  V rear=V.zero,front=V.zero,rearElbow=V.zero,frontElbow=V.zero;
  V under=new V(-face*dir.y,face*dir.x);
  bool pistol=model==2||model==6;
  for(int i=0;i<2;i++){
   V a=shoulder+new V(i==0?8:-11,0);
   // Weapon-local contact points turn with the stock, including left-facing shots.
   float along=i==0?(pistol?11:model==3?30:model==5?20:model<0?19:25):(pistol?7:model<0?-7:5);
   float below=i==0?(pistol?9:5):(model<0?0:model==5?5:7);
   V hand=ToRig(joint-p+dir*along+under*below);
   if(i==0&&hold>0){
    V socket=ToRig(joint-p+dir*(model==2||model==6?11:17));
    V belt=hip+new V(9,4);
    V grip=socket+new V(0,model==3||model==6?-2:7);
    V service=V.Lerp(belt,grip,seat);
    if(model==6)service=grip+new V(10,15)*(1-seat);
    if(model==5)service=socket+new V(17-25*Motion(.19f,.61f),-3);
    service=V.Lerp(service,socket+new V(-8*rack,-6),Motion(.69f,.78f));
    hand=V.Lerp(hand,service,hold);
   }
   V elbow=Joint(a,hand,31,1);
   Bone(4,a,elbow,22,1);Bone(5,elbow,hand,19,1);
   if(i==0&&progress>.21f&&progress<.71f&&model!=5){
    GUI.matrix=root*Matrix4x4.TRS(hand,Quaternion.Euler(0,0,angle*.45f),Vector3.one);
    int frame=model switch{3=>1,6=>1,4=>2,_=>0};
    Pic("ReloadKit",-6,-18,12,23,3,1,frame,false,new Color(1,1,1,hold));
   }
   if(i==0){front=hand;frontElbow=elbow;}
   else{rear=hand;rearElbow=elbow;}
  }
  if(player)Trim(shoulder+new V(-8,2),angle*.18f,true);
  GUI.matrix=old*Matrix4x4.TRS(joint,Quaternion.Euler(0,0,angle*face),new Vector3(face,1,1));
  if(gunId<0){
   Pic("FieldBow",-14,-40,75,80,1,1,0,false,new Color(1.3f,1.1f,.88f));
  }else if(Arsenal.Model(gunId)==5)GunArt("Gun"+gunId,new Rect(-9,-26,46,46),false,1,false);
  else GunArt("Gun"+gunId,model==3?new Rect(-23,-10,81,24):new Rect(-14,-10,61,20),false,1,false);
  // The receiver sits behind the knuckles. The support hand follows the reload IK.
  Grip(front,frontElbow,angle+Lerp(model<0?0:pistol?20:72,0,hold),true,.82f);
  Grip(rear,rearElbow,angle+(model<0?0:12),false,.86f);
  if(dir.y<0)Head();
  GUI.matrix=old;
  if(flash>0&&gunId>=0&&Arsenal.Model(gunId)!=5){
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
  V kick=r.shine>0?-r.aim*(r.shine*34*Clamp(r.ShotKick(r.GunId),.25f,2)):V.zero;
  GUI.matrix=basis*Matrix4x4.TRS(kick-cam*r.ViewZoom,Quaternion.identity,new Vector3(r.ViewZoom,r.ViewZoom,1));
  if(r.district==0){
  Pic("Canopy",-800,-560,Raid.extent+1600,2110,1,1,0,false,new Color(.65f,.7f,.7f));
  for(int strip=0;strip<3;strip++)Pic("Sluice",strip*1960,-10,1960,Raid.depth+35,1,1,0,strip==1);
  for(int j=0;j<41;j++){
   float tx=j*148;
   Pic("Marsh",tx-38,-96+Sin(j*8)*32,218,237,2,2,3);
   Pic("Marsh",tx-29,871+Cos(j*4)*31,210,226,2,2,3);
  }
  }else{
   YardFloor(new Rect(0,0,Raid.extent,Raid.depth));
  }
  if(cam.x<2060&&cam.y+720/r.ViewZoom>820){
   for(int j=-1;j<5;j++)Pic("CreekWater",j*512+r.time*26%512,982,513,360);
   for(int j=0;j<9;j++)Pic("CreekDeck",238+j*192,990,193,180);
   for(int ramp=0;ramp<2;ramp++){
    float gate=ramp==0?324:1900;
    Pic("CreekDeck",gate-70,824,140,210);

   }
  }
  Pic("EvacGate",Raid.plantDoor.x-73,344,146,178);
  Pic("StationProps",46,679,146,143,3,3,1);
  Pic("Shelters",976,255,86,95,3,2,3);
  Text(900,223,240,r.signalOff?"중계기 차단":"경보 중계기",15,r.signalOff?jade:amber);

  foreach(var c in r.caches){
   if(c.Empty||!r.sites.TryGetValue(c,out var pt))continue;
   LightPool(pt,78,24,new Color(0,0,0,.65f));
   if(c.body)DrawArt("Kit0",new Rect(pt.x-24,pt.y-37,48,42));else Pic("Ruins2",pt.x-31,pt.y-36,62,44);
   if(!c.opened)Emblem(1,pt.x-14,pt.y-70,28);
  }
  if(r.salvo>0||r.blast>0){
   V center=r.strike;
   float phase=r.salvo/Raid.Notice;
   LightPool(center,256,256,new Color(1,.12f,.02f,.45f+.25f*Cos(25*phase)));
   for(int i=0;i<48;i++){
    float a=i*PI/24,b=a+.112f;
    V u=new V(Cos(a),Sin(a))*Raid.Danger,v=new V(Cos(b),Sin(b))*Raid.Danger;
    if(phase>0){
     Streak(center+u,center+v,3,new Color(1,.25f,.11f));
     Streak(center+u*phase,center+v*phase,2,gold);
    }
   }
   if(r.blast>0)LightPool(center,325,285,new Color(1,.85f,.44f,r.blast*2));
  }
  V up=new V(0,-Raid.SightHeight);
  if(r.assignment==2&&r.missionResult>=0){
   V c=r.convoy;
   if(r.missionResult==0){
    for(int j=0;j<48;j++){
     float a=j*PI/24;
     Streak(c+new V(Cos(a),Sin(a))*149,c+new V(Cos(a+.088f),Sin(a+.088f))*149,2,jade);
    }
    Bar(c.x-58,c.y-126,116,6,r.escortTime/7,jade);
   }
   LightPool(c,150,45,new Color(0,0,0,.58f));
   MissionArt(false,new Rect(c.x-66,c.y-102+(r.district==4?Sin(r.time*3)*5:0),132,106));
  }
  void People(float lo,float hi){
   foreach(var e in r.watchers){
    if(e.pos.y<lo||e.pos.y>=hi||e.hp<=0&&e.down<=0)continue;
    var saved=GUI.matrix;
    float fall=e.Fall;
    float tilt=e.Tilt;
    GUI.matrix=saved*Matrix4x4.TRS(e.pos,Quaternion.Euler(0,0,tilt),Vector3.one)*Matrix4x4.Translate(-e.pos);
    V dir=((e.warn>0?e.line:e.alert>0?e.last:e.anchor)-e.pos).normalized;
    if(e==r.command){
     LightPool(e.pos,114,34,new Color(0,0,0,.72f));
     MissionArt(true,new Rect(e.pos.x-55,e.pos.y-110+(r.district==4?4*Sin(r.time*4):0),110,110));
    }else if(e.drone){
     float y=e.pos.y-(r.signalOff?52:101+5*Sin(r.time*4));
     LightPool(e.pos,85,23,new Color(0,0,0,.67f));
     Pic("SentryDrone",e.pos.x-58,y,116,96,1,1,0,dir.x<0,r.signalOff?Color.gray:Color.white);
     if(!r.signalOff)LightPool(new V(e.pos.x,y+47),40,29,new Color(1,.15f,.01f,.7f));
    }else Rifleman(e.pos,dir,false,e.moving,e.walk,e.flash,e.hurt,fall);
    GUI.matrix=saved;
    if(e.hp<=0)continue;
    if(e==r.command)FoeMeter(e.pos.x,e.pos.y-132,e.hp/Raid.CommandLife,true);
    else if(e.alert>0||e.hp<r.WatchLife)FoeMeter(e.pos.x,e.pos.y-132,e.hp/r.WatchLife,false);
    if(e.refill>0)Pic("ReloadKit",e.pos.x-10,e.pos.y-167,20,30,3,1,0);
    if(e.warn>0){
     V delta=e.line-e.pos;
     float stop=r.RayStop(e.pos,delta.normalized,delta.magnitude);
     for(float t=40;t<stop;t+=24)Streak(e.pos+up+delta.normalized*t,e.pos+up+delta.normalized*Min(t+9,stop),1.6f,new Color(1,.21f,.09f,.56f+.3f*Sin(e.warn*30)));
    }

   }
   if(r.foot.y>=lo&&r.foot.y<hi){
    Rifleman(r.foot,r.aim,true,r.move.magnitude>0,r.travel,r.shine,r.hit);
   }
  }
  float from=0;
  foreach(int i in r.wallOrder){
   var b=r.walls[i];People(from,b.yMax);from=b.yMax;
   // Find the painted base once per atlas region. Transparent padding differs by prop.
   var shape=r.CoverSprite(i);
   var box=shape.box;
   bool behind=r.foot.x>box.xMin-15&&r.foot.x<box.xMax+15&&r.foot.y>box.y&&r.foot.y<b.yMax;
   var key=(shape.name,shape.uv);
   if(!contactFeet.TryGetValue(key,out var feet)){
    feet=new float[9];
    for(int k=0;k<feet.Length;k++){
     float px=box.x+box.width*(k+.5f)/feet.Length;
     for(int j=1;j<160;j++){
      float f=1-j/160f;
      if(!r.SolidPixel(i,new V(px,box.y+f*box.height)))continue;
      feet[k]=f;break;
     }
    }
    contactFeet[key]=feet;
   }
   float stride=box.width/feet.Length;
   for(int k=0;k<feet.Length;k++){
    if(feet[k]<.68f)continue;
    var foot=new V(box.x+(k+.5f)*stride,box.y+feet[k]*box.height);
    LightPool(foot-V.up*2,stride*2.8f,14,new Color(.09f,.065f,.04f,behind?.12f:.38f));
   }
   Slice(shape.name,shape.uv,box,new Color(1,1,1,behind?.32f:1));
   if(r.district==0&&(i==7||i==2||i==1))Pic("Marsh",b.x-12,b.y-140,b.width+25,202,2,2,3,false,new Color(1,1,1,V.Distance(r.foot,b.center)<140?.42f:1));
  }
  People(from,1200);
  foreach(var shot in r.shots)DrawProjectile(shot,up);
  if(r.blast>0)Pic("Detonation",r.strike.x-155,r.strike.y-247,310,310,4,4,Clamp((int)((1-r.blast/.45f)*16),0,15));
  foreach(var c in r.contacts){
   V at=c.at+up;
   bool hard=c.kind!=Raid.SurfaceKind.Body;
   bool metal=c.kind==Raid.SurfaceKind.Metal;
   float size=metal?112:hard?96:84;
   var shade=c.kind switch{
    Raid.SurfaceKind.Metal=>new Color(.85f,1.18f,1.75f),
    Raid.SurfaceKind.Timber=>new Color(1.12f,.78f,.44f),
    Raid.SurfaceKind.Stone=>new Color(.8f,.84f,.91f),
    _=>Color.white};
   float hot=Clamp01(1-c.age/.085f);
   if(hot>0)LightPool(at,85*hot,54*hot,hard?new Color(1,.67f,.23f,.55f*hot):new Color(1,.23f,.05f,.38f*hot));
   Pic("ContactFX",at.x-size*.5f,at.y-size*.8f,size,size,4,4,(hard?0:8)+Min(7,(int)(c.age*25)),false,shade);
  }
  if(r.cd>0&&r.GunId>=0&&Arsenal.Model(r.GunId)<4){
   float elapsed=r.ShotCycle(r.GunId)-r.cd;
   if(elapsed<.3f){V brassAt=r.origin+up+new V(-elapsed*148,950*elapsed*elapsed-174*elapsed);Streak(brassAt,brassAt+new V(5,3),3,gold);}
  }
  if(r.mist>0){
   float age=6-r.mist;
   for(int j=0;j<8;j++){
    float angle=j*2.4f+age*.17f;
    float size=(210+35*Sin(j+age))*Clamp01(age*3);
    V center=r.mistAt+new V(Cos(angle)*74,Sin(angle)*46-26-age*5);
    Pic("SmokeRoll",center.x-size*.5f,center.y-size*.5f,size,size,2,2,j%4,j>3,new Color(.8f,.87f,.93f,.63f*Clamp01(r.mist)*Lerp(.34f,1,Clamp01(V.Distance(r.foot,r.mistAt)/162))));
   }
  }
  GUI.matrix=basis;
  if(r.hit>0)Box(0,0,1280,720,new Color(.77f,.06f,.02f,r.hit));
  if(r.ScopeBlend>.001f&&!inventory)ScopeMask(reelAim??CursorInField(Input.mousePosition,Screen.width,Screen.height));
  Vitals(16,0);AidPrompt();
  if(r.gear.Count(Arsenal.Smoke)>0||r.mist>0){
   Pic("MistCan",930,578,33,43);
   Hint(r.mist>0?"연막 "+r.mist.ToString("0.0")+"초":Key(14)+" 연막 ×"+r.gear.Count(Arsenal.Smoke),1040,581,126);
  }
  if(!r.Creek&&r.foot.x<2330){
   float gate=r.foot.x<1112?324:1900;
   V sign=r.YardScreen(new V(gate,810));
   if(sign.x>35&&sign.x<1245&&sign.y<810)
    Hint(Key(3)+"  우회로",sign.x+(Abs(gate-r.foot.x)<90?136:0),Min(sign.y,560),140);
  }
  if(r.Creek)Hint(Raid.Ramp(r.foot.x)?Key(21)+"  전장 복귀":"우회로   ·   양쪽 경사로에서 복귀",640,102,323);
  Banner(new Rect(913,626,340,71));
  Badge(3,new Rect(1213,635,53,53));
  if(r.GunId>=0){
   DrawArt(Loadout.Book[r.GunId].picture,new Rect(930,632,122,56));
   Caption(1057,634,156,r.venting&&Arsenal.Model(r.GunId)==4?"과열 · 냉각 중":(Arsenal.Elite(r.GunId)?"정예 ":"")+Arsenal.names[6+Arsenal.Model(r.GunId)],15,Arsenal.Elite(r.GunId)?gold:ivory);
   int capacity=Raid.CapacityFor(r.GunId);
   bool busy=r.reload>0;
   int shown=r.DisplayAmmo;
   Caption(1057,652,78,shown+" / "+capacity,18,shown==0?amber:ivory);
   Caption(1133,652,68,busy?(r.venting?"냉각 ":"장전 ")+(Ceil(r.reload*10)/10).ToString("0.0")+"초":Key(16)+" 장전",13,busy?gold:silver,TextAnchor.MiddleRight);
   Bar(1058,681,135,4,r.reload>0?r.ReloadProgress:(float)r.Ammo/capacity,r.reload>0?gold:jade);
  }else{
   Pic("FieldBow",955,630,65,60);
   Caption(1030,634,180,"기본 활",17,ivory);
   Bar(1031,675,156,4,1-r.cd/r.ShotCycle(-1),gold);
  }
  Banner(new Rect(443,12,394,58),true);
  if(r.headFlash>0)Hint("헤드샷   ×2",640,148,175);
  string header=r.signalOff?"중계기 차단":r.Sector;
  if(r.assignment>0&&r.missionResult==0)header=(r.assignment==1?"표적 제압":"수송 엄호")+"   "+CeilToInt(r.missionClock)+"초";
  else if(r.missionToast>0)header=r.missionResult<0?"작전 실패":r.assignment==1?"포격 차단":"화물 도착";
  Text(516,22,248,header,18,ivory);
  if(r.radioNotice>0&&r.salvo<=0)Hint(r.bell?"전령의 무전   ·   입구 사수 1명 증원":"무전 차단   ·   증원 없음",640,91,340);
  void Guide(V goal,string label,Color tone){
   if(V.Distance(goal,r.foot)<82)return;
   V d=r.YardScreen(goal)-new V(640,360);
   V v=new V(640,360)+d/Max(1,Max(Abs(d.x)/565,Abs(d.y)/228));
   if(Abs(v.x-640)<162)v.y=Min(v.y,527);
   Badge(2,new Rect(v.x-19,v.y-19,38,38));
   Text(v.x-68,v.y+14,136,label,16,tone);
  }
  foreach(var e in r.watchers){
   if(e.hp<=0||e.warn<=0)continue;
   V d=r.YardScreen(e.pos+up)-new V(640,360);
   if(Abs(d.x)<610&&Abs(d.y)<327)continue;
   V pos=new V(640,360)+d/Max(Abs(d.x)/604,Abs(d.y)/274);
   V n=d.normalized,side=new V(n.y,-n.x);
   for(int j=-1;j<=1;j+=2)Streak(pos,pos-n*16+side*j*10,4,new Color(1,.22f,.09f,.8f+.2f*Sin(e.warn*30)));
  }
  Guide(Raid.boat,Raid.YardExits[r.district],mint);Guide(Raid.plantDoor,Raid.DeepNames[r.district],gold);
  string tip=V.Distance(r.foot,Raid.plantDoor)<82?Raid.DeepNames[r.district]+" 진입":V.Distance(r.foot,Raid.boat)<79?Raid.YardExits[r.district]+" 반출":V.Distance(r.foot,Raid.tower)<80?(!r.signalOff?"경보 차단":r.rescueCall?"구조 취소":r.marks>=2?"구조 요청":"구조 조건  "+r.marks+" / 2 처치"):r.YardCache(r.foot)!=null?"수색":"";
  if(tip!="")Hint(tip.EndsWith("진입")?tip+" →":tip.StartsWith("구조 조건")?tip:Key(10)+(tip.Contains("반출")?" 길게   ":"   ")+tip,640,601,232);
  if(r.confirm>0)Bar(552,645,176,6,r.confirm/(r.rescueCall?1.5f:2),gold);
  if(r.usingItem!=null)Hint(r.usingItem.Info.name+" "+r.useTime.ToString("0.0"),640,142,216);
  V m=reelAim??CursorInField(Input.mousePosition,Screen.width,Screen.height);
  V muzzle=r.YardScreen(r.foot-V.up*(Raid.SightHeight+17));
  float gap=Max(4,V.Distance(muzzle,m)*Tan(r.AimCone*Deg2Rad));
  Color sight=Color.Lerp(ivory,jade,r.focusAmount);
  for(int i=0;i<4;i++){
   float a=i*PI/2+(r.markHit>0?.785f:0);V d=new V(Cos(a),Sin(a));
   Streak(m+d*gap,m+d*(gap+10),4,night);Streak(m+d*gap,m+d*(gap+10),2,r.headFlash>0?new Color(1,.27f,.14f):r.markHit>0?amber:sight);
  }
  if(r.entry>0)Box(0,0,1280,720,new Color(0,0,0,r.entry*1.8f));
  GUI.matrix=basis*Matrix4x4.TRS(new V(640,360)*(1-uiScale),Quaternion.identity,Vector3.one*uiScale);
  if(inventory)DrawBag();
  if(r.hp<=0){
   Frame(400,246,480,158);
   Text(400,264,480,r.DefeatReport,19,gold);
   Text(400,305,480,r.CombatRecord,16,ivory);
   Text(400,345,480,"손실  $ "+r.lost+"    ·    폐역으로 귀환 중",16,mint);
  }
  if(r.salvo>0)Hint("포격 경보   "+r.salvo.ToString("0.0"),640,91,207);
  if(paused)Controls();if(askLeave)ExitPrompt();
 }
 Texture2D scopeLens;
 void ScopeMask(V center){
  if(scopeLens==null){
   const int size=512;
   scopeLens=new Texture2D(size,size,TextureFormat.RGBA32,false){wrapMode=TextureWrapMode.Clamp};
   var pixels=new Color32[size*size];
   for(int y=0;y<size;y++)for(int x=0;x<size;x++){
    float d=new V(x-255.5f,y-255.5f).magnitude/255.5f;
    float edge=SmoothStep(0,1,InverseLerp(.72f,.98f,d));
    float rim=Max(0,1-Abs(d-.89f)*160);
    pixels[y*size+x]=new Color(.018f+rim*.32f,.022f+rim*.28f,.024f+rim*.2f,Max(edge,rim));
   }
   scopeLens.SetPixels32(pixels);scopeLens.Apply(false,true);
  }
  bool scope=Arsenal.Optic(r.GunId)==2;
  float radius=scope?285:410;
  var old=GUI.color;GUI.color=new Color(1,1,1,r.ScopeBlend*(scope?.92f:.63f));
  GUI.DrawTextureWithTexCoords(new Rect(0,0,1280,720),scopeLens,
   new Rect(.5f-center.x/(2*radius),.5f-(720-center.y)/(2*radius),640/radius,360/radius));
  GUI.color=old;
  LightPool(center,9,9,new Color(1,.12f,.04f,r.ScopeBlend));
  Text(550,655,180,Arsenal.Magnification(r.GunId).ToString("0.0")+"×    "+r.ShotRange(r.GunId)+" m",15,ivory);
 }
 void YardFloor(Rect dst){
  if(r.district==0){Pic("Sluice",dst.x,dst.y,dst.width,dst.height);return;}
  int i=r.district-1;
  var tex=SceneArt("YardTiles");
  // Reflect adjacent panels so the pavement retains its native aspect and density.
  float span=r.district==4?.275f:.305f;
  float w=dst.width/9,h=w*tex.height*span/(tex.width*.488f);
  for(int y=0;y*h<dst.height;y++)for(int x=0;x*w<dst.width-.01f;x++){
   float cut=Min(1,(dst.height-y*h)/h);
   float u=i%2*.5f+.006f,v=1-(1+i/2)/3f+.014f+(.305f-span)/2;
   GUI.DrawTextureWithTexCoords(new Rect(dst.x+x*w,dst.y+y*h,w+.6f,h*cut+.6f),tex,
    new Rect(u+(x%2)*.488f,v+(y%2==0?1-cut:cut)*span,x%2==0?.488f:-.488f,(y%2==0?span:-span)*cut));
  }
 }
 Texture2D copperShot;
 void DrawProjectile(Raid.Shot s,V up){
  var before=GUI.matrix;
  GUI.matrix=before*Matrix4x4.TRS(s.p+up,Quaternion.Euler(0,0,Atan2(s.dir.y,s.dir.x)*Rad2Deg),Vector3.one);
  if(s.model<0||s.model==5){
   GUI.matrix*=Matrix4x4.Rotate(Quaternion.Euler(0,0,-135));
   Pic("ArrowFlight",-24,-24,48,48);
  }else if(s.model==4)Pic("PlasmaFlight",-55,-33,110,66);
  else{
   if(!copperShot){
    copperShot=new Texture2D(64,20,TextureFormat.RGBA32,false);
    for(int x=0;x<64;x++)for(int y=0;y<20;y++){
     float f=Abs(y-9.5f)/9,limit=x<37?1:Sqrt(Max(0,1-Pow((x-37)/26f,2)));
     Color tint=Color.Lerp(new Color(.48f,.16f,.03f),new Color(1,.8f,.36f),1-f);
     if(y==13||y==14)tint=ivory;
     if(x<4||x==10||f>limit-.16f)tint=new Color(.24f,.09f,.03f);
     copperShot.SetPixel(x,y,f>limit?Color.clear:tint);
    }
    copperShot.Apply(false,true);
   }
   LightPool(V.zero,47,20,s.hostile?new Color(1,.12f,.02f,.95f):new Color(1,.75f,.22f,.8f));
   GUI.DrawTexture(new Rect(-13,-4,26,8),copperShot);
  }
  GUI.matrix=before;
 }
}
