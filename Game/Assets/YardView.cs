using UnityEngine;
using V=UnityEngine.Vector2;
using static UnityEngine.Mathf;

public partial class Floodline {
 string StripName=>SkyDock||r.Hall?null:r.district==0?r.plant?"DeepStrip":null:r.Deep?r.district==5?"HighStrip":"DeepStrip":r.district<=3?"EastStrip":"HighStrip";
 void Strip(float scroll){
  int panel=r.district==0?2:r.Deep?r.district==5?2:r.district-2:r.district<=3?r.district-1:r.district-4;
  var tex=SceneArt(StripName);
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
 void Rifleman(V p,V dir,bool player,bool moving,float distance,float flash,float pain,float collapse=0){
  if(dir.sqrMagnitude<.1f)dir=V.right;
  var old=GUI.matrix;
  float face=dir.x<0?-1:1;
  int gunId=player?r.GunId:r.district>=4?Arsenal.Gun(4):94;
  float recoil=Clamp01(flash/(player?.105f:.14f))*Min(1.8f,r.ShotKick(gunId));
  dir=Quaternion.Euler(0,0,-face*recoil*7)*dir;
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
  V shoulder=hip+new V(3-recoil*8,-45);
  if(!player||r.gear.Worn(Loadout.Zone.Back)>=0)Piece(13,hip+new V(-21,-30),38,57,-8);
  Piece(2,hip,42,29);Piece(1,hip+new V(1-recoil*4,-26),47,60,5-recoil*9);
  if(player){FittedVest(hip+new V(1-recoil*4,-26),5-recoil*9);Trim(shoulder,5-recoil*9,false);}
  else Piece(14,hip+new V(3,-27),44,56);
  if(player&&HelmStyle<3&&SuitStyle<4)Piece(15,shoulder+new V(-29,3),66,22,moving?-10:0);
  else if(!player)Piece(3,shoulder,52,35);
  float angle=Atan2(dir.y,Abs(dir.x))*Rad2Deg;
  V joint=p+new V(3*face,-Raid.SightHeight-(player?17:0)-bob*bodyScale+collapse*39)-dir*recoil*6;
  V tip=joint+dir*(player&&Arsenal.Model(r.GunId)==2?20:45);

  void Head()=>Piece(0,shoulder+new V(5,-21),44,47,angle*.32f,pain>0?.45f:1);
  if(dir.y>=0)Head();
  for(int i=0;i<2;i++){
   V a=shoulder+new V(i==0?8:-11,0);
   V hand=ToRig(joint-p+dir*(i==0?22:6)+new V(0,3));
   V elbow=Joint(a,hand,31,1);
   Bone(4,a,elbow,22,1);Bone(5,elbow,hand,19,1);Piece(6,hand,18,16);
  }
  if(player)Trim(shoulder+new V(-8,2),angle*.18f,true);
  GUI.matrix=old*Matrix4x4.TRS(joint,Quaternion.Euler(0,0,angle*face),new Vector3(face,1,1));
  if(gunId<0){
   Pic("FieldBow",-14,-40,75,80,1,1,0,false,new Color(1.3f,1.1f,.88f));
  }else if(Arsenal.Model(gunId)==5)GunArt("Gun"+gunId,new Rect(-9,-23,46,46),false,1,false);
  else GunArt("Gun"+gunId,new Rect(-14,-8,61,20),false,1,false);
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
  V kick=r.shine>0?-r.aim*(r.shine*48):V.zero;
  GUI.matrix=basis*Matrix4x4.TRS(kick-cam*Raid.YardZoom,Quaternion.identity,new Vector3(Raid.YardZoom,Raid.YardZoom,1));
  if(r.district==0){
  Pic("Canopy",-800,-560,Raid.extent+1600,2110,1,1,0,false,new Color(.65f,.7f,.7f));
  for(int strip=0;strip<3;strip++)Pic("Sluice",strip*1960,-10,1960,Raid.depth+35,1,1,0,strip==1);
  for(int j=0;j<41;j++){
   float tx=j*148;
   Pic("Marsh",tx-38,-96+Sin(j*8)*32,218,237,2,2,3);
   Pic("Marsh",tx-29,871+Cos(j*4)*31,210,226,2,2,3);
  }
  for(int j=-1;j<7;j++){
   Pic("Marsh",-122,95+j*133,177,199,2,2,3);
   Pic("Marsh",Raid.extent-70,54+j*149,184,218,2,2,3);
  }
  }else{
   YardFloor(new Rect(-800,-560,Raid.extent+1600,2110));
   Box(-800,-560,Raid.extent+1600,2110,new Color(0,0,0,.63f));
   for(int side=0;side<2;side++){
    float border=side==0?-492:Raid.extent+116;
    for(int j=-2;j<8;j++){
     YardProp((j+side+r.district)%3!=0,new Rect(border+Sin(j*7)*29,j*197-71,322,246),.78f);
    }
   }
   Box(-800,-560,Raid.extent+1600,2110,new Color(.025f,.038f,.045f,.41f));
   YardFloor(new Rect(0,70,Raid.extent,850));
   for(int j=-1;j<8;j++){
    float y=j*151+18;
    YardProp(j%3==1,new Rect(-202+Cos(j*3)*13,y-44,226,190),1);
    YardProp(j%3==2,new Rect(Raid.extent-15,y-49,231,199),1);
   }
   for(int j=0;j<30;j++){
    YardProp((j+r.district)%3==0,new Rect(j*208-43,-54+Sin(j*4)*16,204,185),1);
    YardProp(false,new Rect(j*208-43,897,205,99),1);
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
    float fall=e.down>0?SmoothStep(0,1,(.72f-e.down)/.29f)*(e.hp<=0?1:SmoothStep(0,1,e.down/.28f)):0;
    float tilt=(e.push.x>=0?1:-1)*(fall*83+Max(0,e.hurt)*45);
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
    if(e==r.command)FoeMeter(e.pos.x,e.pos.y-132,e.hp/98,true);
    else if(e.alert>0||e.hp<r.WatchLife)FoeMeter(e.pos.x,e.pos.y-132,e.hp/r.WatchLife,false);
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
   LightPool(new V(b.center.x,b.yMax),b.width+42,44,new Color(0,0,0,.78f));
   bool building=i>=8&&i<12||i>=18&&i<=21||i>=28;
   if(r.district>0){
    float height=building?b.height+79:b.height+26;
    bool behind=r.foot.x>b.x-25&&r.foot.x<b.xMax+25&&r.foot.y>b.yMax-height&&r.foot.y<b.yMax;
    YardProp(building,new Rect(b.x-7,b.yMax-height+5,b.width+14,height),behind?.34f:1);
    continue;
   }
   if(building){
    bool fade=r.foot.x>b.x-35&&r.foot.x<b.xMax+35&&r.foot.y>b.y-101&&r.foot.y<b.yMax;
    LightPool(new V(b.center.x+33,b.yMax-20),b.width+106,110,new Color(0,0,0,.8f));
    Pic("PumpHouses",b.x-11,b.y-112,b.width+22,b.height+135,2,2,i%4,false,new Color(1,1,1,fade?.32f:1));
    continue;
   }
   int piece=i%3;
   Pic("Marsh",b.x-5,b.y-(piece==0?51:39),b.width+10,b.height+(piece==0?68:49),2,2,piece,i%2==1);
   if(i==7||i==2||i==1)Pic("Marsh",b.x-12,b.y-140,b.width+25,202,2,2,3,false,new Color(1,1,1,V.Distance(r.foot,b.center)<140?.42f:1));
  }
  People(from,1200);
  foreach(var shot in r.shots)DrawProjectile(shot,up);
  if(r.blast>0)Pic("Detonation",r.strike.x-155,r.strike.y-247,310,310,4,4,Clamp((int)((1-r.blast/.45f)*16),0,15));
  foreach(var c in r.contacts){
   V at=c.at+up;
   float size=c.wall?102:84;
   Pic("ContactFX",at.x-size*.5f,at.y-size*.8f,size,size,4,4,(c.wall?0:8)+Min(7,(int)(c.age*25)));
  }
  if(r.cd>0&&r.GunId>=0&&Arsenal.Model(r.GunId)<4){
   float elapsed=r.ShotCycle(r.GunId)-r.cd;
   if(elapsed<.3f){V brassAt=r.origin+up+new V(-elapsed*148,950*elapsed*elapsed-174*elapsed);Streak(brassAt,brassAt+new V(5,3),3,gold);}
  }
  GUI.matrix=basis;
  if(r.hit>0)Box(0,0,1280,720,new Color(.77f,.06f,.02f,r.hit));
  Vitals(16,0);
  Banner(new Rect(913,626,340,71));
  Badge(3,new Rect(1213,635,53,53));
  if(r.GunId>=0){
   DrawArt(Loadout.Book[r.GunId].picture,new Rect(930,632,122,56));
   Caption(1057,634,156,r.venting&&Arsenal.Model(r.GunId)==4?"과열 · 냉각 중":(Arsenal.Elite(r.GunId)?"정예 ":"")+Arsenal.names[6+Arsenal.Model(r.GunId)],15,Arsenal.Elite(r.GunId)?gold:ivory);
   if(Arsenal.Model(r.GunId)==4)Bar(1058,675,135,5,r.heat,Color.Lerp(jade,Color.red,r.heat));
   else Bar(1058,675,135,4,1-r.cd/r.ShotCycle(r.GunId),gold);
  }else{
   Pic("FieldBow",955,630,65,60);
   Caption(1030,634,180,"기본 활",17,ivory);
   Bar(1031,675,156,4,1-r.cd/r.ShotCycle(-1),gold);
  }
  Banner(new Rect(443,12,394,58),true);
  string header=r.signalOff?"중계기 차단":r.Sector;
  if(r.assignment>0&&r.missionResult==0)header=(r.assignment==1?"표적 제압":"수송 엄호")+"   "+CeilToInt(r.missionClock)+"초";
  else if(r.missionToast>0)header=r.missionResult<0?"작전 실패":r.assignment==1?"포격 차단":"화물 도착";
  Text(516,22,248,header,18,ivory);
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
  if(r.salvo>0)Hint("포격 경보   "+r.salvo.ToString("0.0"),640,91,207);
  if(paused)Controls();if(askLeave)ExitPrompt();
 }
 void YardFloor(Rect dst){
  if(r.district==0){Pic("Sluice",dst.x,dst.y,dst.width,dst.height);return;}
  int i=r.district-1;
  var tex=SceneArt("YardTiles");
  // Reflect adjacent panels so the pavement retains its native aspect and density.
  float span=r.district==4?.275f:.305f;
  float w=dst.width/(dst.width>Raid.extent?11:9),h=w*tex.height*span/(tex.width*.488f);
  for(int y=0;y*h<dst.height;y++)for(int x=0;x*w<dst.width-.01f;x++){
   float cut=Min(1,(dst.height-y*h)/h);
   float u=i%2*.5f+.006f,v=1-(1+i/2)/3f+.014f+(.305f-span)/2;
   GUI.DrawTextureWithTexCoords(new Rect(dst.x+x*w,dst.y+y*h,w,h*cut),tex,
    new Rect(u+(x%2)*.488f,v+(y%2==0?1-cut:cut)*span,x%2==0?.488f:-.488f,(y%2==0?span:-span)*cut));
  }
 }
 static readonly float[] propCuts={0,.212f,.381f,.59f,.793f,1};
 void YardProp(bool big,Rect box,float opacity){
  int row=r.district-1;
  float trim=big?(row==3?.10f:.012f):(row==4?.12f:.023f);
  var uv=new Rect((big?.5f:0)+trim,propCuts[row],.5f-2*trim,propCuts[row+1]-propCuts[row]);
  var tex=art["YardProps"];
  float h=box.width*uv.height*tex.height/(uv.width*tex.width);
  box.y=box.yMax-h;box.height=h;
  Slice("YardProps",uv,box,new Color(1,1,1,opacity));
 }
 Texture2D copperShot;
 void DrawProjectile(Raid.Shot s,V up){
  var before=GUI.matrix;
  GUI.matrix=before*Matrix4x4.TRS(s.p+up-(s.hostile?V.zero:V.up*17*Clamp01(1-s.flown/135)),Quaternion.Euler(0,0,Atan2(s.dir.y,s.dir.x)*Rad2Deg),Vector3.one);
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
