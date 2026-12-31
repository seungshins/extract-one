using UnityEngine;
using static UnityEngine.Mathf;
using V=UnityEngine.Vector2;
using System.Collections.Generic;

public sealed partial class Raid {
 public class Watch {
  public V pos,anchor,last,line,end;
  public float hp=92,cool=.6f,warn,flash,alert,hurt,walk;
  public bool moving,seeing,drone;
  public int volley;
  public float refill;
  public V shelter;
  public float down;public V push;
  public float Fall=>down>0?SmoothStep(0,1,(.72f-down)/.29f)*(hp<=0?1:SmoothStep(0,1,down/.28f)):0;
  public float Tilt=>(push.x>=0?1:-1)*(Fall*83+Max(0,hurt)*45);
  public Watch(float x,float y){pos=anchor=new V(x,y);}
 }
 public static readonly string[] YardNames={"저수지 마당","시장 뒷골목","화물 조차장","주조 야적장","공중 정원뜰","중앙 연산광장"};
 public static readonly string[] YardExits={"정비선","골목 지하도","정비 열차","운반 리프트","귀환정","비상 전송기"};
 public Rect[] walls;
 public int[] wallOrder;
 public int WatchLife=>92+district*15;
 static readonly Rect[] reservoirWalls={new(340,290,126,65),new(480,618,155,63),new(714,435,123,72),new(900,213,166,62),new(1070,685,129,65),new(1282,393,153,67),new(1510,632,140,70),new(1665,240,126,64),new(275,158,240,115),new(664,664,278,148),new(1190,152,251,142),new(1580,702,283,144)};
 public bool outdoor,signalOff,bell;
 // ACT 4/5: protect the transport or neutralize the emplacement.
 public const int CommandLife=108;
 public Watch command;
 public float CuePan(V source)=>Clamp((source.x-foot.x)/480,-.94f,.94f);
 void SpatialCue(string id,V source,float volume){
  enemyPan=CuePan(source);
  Sound(id,volume*Lerp(1,.62f,InverseLerp(190,780,V.Distance(source,foot))));
 }
 public V convoy;
 public float missionClock,escortTime,missionToast;
 public int assignment,missionResult,operationLog;
 public void StartOperation(int task){
  if(!outdoor||district<3||district>4||assignment!=0||task<1||task>2)return;
  assignment=task;missionClock=16;
  watchers[0].pos=watchers[0].anchor=new V(755,545);
  command=new Watch(618,463){hp=CommandLife,cool=2.1f};
  System.Array.Resize(ref watchers,watchers.Length+1);
  watchers[watchers.Length-1]=command;
  convoy=new V(258,461);
 }
 public void RecordTrain(bool boarded,bool ducked){
  if(!outdoor||district!=2)return;
  operationLog=(operationLog&255)|((boarded?ducked?3:2:1)<<8);
  if(save){PlayerPrefs.SetInt(bankKey+"operations",operationLog);PlayerPrefs.Save();}
 }
 void ResolveOperation(bool success){
  if(assignment==0||missionResult!=0)return;
  missionResult=success?1:-1;missionToast=3;
  int shift=(district-3)*4;
  operationLog=(operationLog&~(15<<shift))|((assignment+(success?4:0))<<shift);
  if(save){PlayerPrefs.SetInt(bankKey+"operations",operationLog);PlayerPrefs.Save();}
  if(success){
   if(assignment==1){signalOff=true;salvo=0;}
   else Scatter(convoy,district==3?17:18,Arsenal.Serum);
  }
  Sound(success?"chime":"collapse",.5f);
 }
 void Operation(float dt){
  missionToast=Max(0,missionToast-dt);
  if(assignment==0||missionResult!=0||entry>0)return;
  missionClock-=dt;
  if(assignment==1){
   if(command.hp<=0){ResolveOperation(true);return;}
  }else if(V.Distance(foot,convoy)<149){
   escortTime+=dt;
   convoy.x=258+Min(1,escortTime/7)*278;
   if(escortTime>=7){ResolveOperation(true);return;}
  }
  if(missionClock<=0)ResolveOperation(false);
 }
 public Watch[] watchers;
 public V foot,aim,trace,origin,move,dash;
 public const int extent=5880,depth=1000;
 public float headFlash;
 public float cd,shine,bloom,confirm,markHit,entry,travel,enemyPan;
 public int rounds;
 public bool blockedShot;
 public int marks;
 public readonly Dictionary<Cache,V> sites=new();
 public static readonly V plantDoor=new(extent-110,510),boat=new(120,810),tower=new(1020,347);
 public const float YardZoom=.93f, SightHeight=60;
 V sightOffset;
 public float ScopeBlend=>Arsenal.Optic(GunId)>0?SmoothStep(0,1,focusAmount):0;
 public float ViewZoom=>YardZoom*Lerp(1,Arsenal.Magnification(GunId),ScopeBlend);
 public V YardCam{
  get{
   float z=ViewZoom;
   V p=foot+sightOffset*ScopeBlend;
   return new V(Clamp(p.x-640/z,8,extent-1280/z-8),
    Clamp(p.y-SightHeight-360/z,8,depth-720/z-8+Max(0,foot.y-810)*.95f));
  }
 }
 public V YardScreen(V world)=>(world-YardCam)*ViewZoom;
 public V YardWorld(V screen)=>YardCam+screen/ViewZoom;
 public void Scatter(V at,int a,int b,bool body=false){
  var c=new Cache(at.x,body,a,b);sites[c]=at;caches.Add(c);
 }
 void YardLayout(){
  // Keep the relay, spawn, supply points and both exits on open ground.
  walls=(Rect[])reservoirWalls.Clone();
  void Place(int i,float x,float y,float width,float height)=>walls[i]=new Rect(x,y,width,height);
  switch(district){
   case 1:
    Place(0,344,389,166,63);Place(1,427,575,180,68);Place(2,754,302,161,73);
    Place(5,1192,468,172,65);Place(8,265,146,253,174);Place(10,1240,145,280,172);break;
   case 2:
    Place(0,407,313,120,62);Place(2,737,610,133,65);Place(3,852,195,138,61);
    Place(5,1310,294,150,65);Place(6,1495,588,167,66);
    Place(9,454,706,492,105);Place(10,1120,148,454,106);break;
   case 3:
    Place(0,351,498,167,82);Place(1,581,604,172,66);Place(2,750,376,169,75);
    Place(5,1233,480,190,77);Place(6,1437,264,180,77);Place(10,1155,139,239,184);break;
   case 4:
    Place(0,314,324,144,71);Place(1,352,640,144,71);Place(2,761,273,144,71);
    Place(3,850,624,144,71);Place(5,1343,306,144,71);Place(9,594,722,246,129);
    Place(10,1077,157,245,113);break;
   case 5:
    Place(0,356,382,142,87);Place(1,550,528,132,83);Place(2,768,348,145,95);
    Place(4,1037,638,135,92);Place(5,1274,473,148,94);Place(6,1446,550,139,86);
    Place(10,1198,190,234,159);Place(11,1501,696,284,155);break;
  }
  // Two uninterrupted stretches beyond the original entry yard.
  // Rail cars flank the firing lane in the freight district.
  System.Array.Resize(ref walls,32);
  float shift=(district%3-1)*46,car=district==2?450:264;
  Place(12,2030,320+shift,152,65);Place(13,2340,582,145,75);
  Place(14,2560,264,161,72);Place(15,2780,466,146,78);
  Place(16,3070,655,157,65);Place(17,3340,362+shift,136,76);
  Place(18,2130,690,car,140);Place(19,2730,148,car,125);
  Place(20,3440,690,car,140);Place(21,3750,166,car,119);
  Place(22,3890,570,154,69);Place(23,4220,346,135,68);
  Place(24,4500,612+shift,135,68);Place(25,4780,413,153,78);
  Place(26,5100,596,149,64);Place(27,5440,325+shift,156,67);
  Place(28,4140,709,car,130);Place(29,4460,149,car,128);
  Place(30,4920,730,car,119);Place(31,5230,146,car,116);
  wallOrder=new int[walls.Length];
  for(int i=0;i<walls.Length;i++)wallOrder[i]=i;
  System.Array.Sort(wallOrder,(a,b)=>walls[a].yMax.CompareTo(walls[b].yMax));
 }
 // Keep each area's containers by identity, including partial searches and dropped loot.
 Cache[] yardLoot,insideLoot;
 int insideIndex;
 float insideLife;
 bool insideHunted;
 public bool BackDoor=>plant&&yardLoot!=null&&x<205&&(state==State.Waiting||state==State.Clear)&&CanEdit&&active==null;
 void BackOutside(){
  insideLoot=caches.ToArray();insideIndex=index;insideLife=life;insideHunted=hunted;
  caches.Clear();caches.AddRange(yardLoot);yardLoot=null;
  plant=false;outdoor=true;state=State.Clear;index=3;foot=plantDoor-V.right*64;
  Cancel();entry=.6f;confirm=velocity=evac=step=guard=swing=buffer=0;
  Sound("cloth",.35f);
 }
 public float doorAlert;
 void FromOutside(){
  doorAlert=0;
  if(!signalOff)foreach(var e in watchers)
   if(e.hp>0&&e.alert>0&&V.Distance(e.pos,foot)<410){doorAlert=6;break;}
  mist=0;ResolveOperation(false);yardLoot=caches.ToArray();outdoor=false;shots.Clear();contacts.Clear();confirm=salvo=blast=0;
  if(insideLoot==null){
   EnterPlant();
   if(signalOff)life=60;
  }else{
   Cancel();plant=true;x=140;cam=0;face=1;velocity=evac=step=guard=swing=0;
   index=insideIndex;life=insideLife;hunted=insideHunted;
   caches.Clear();caches.AddRange(insideLoot);insideLoot=null;
   To(index==3?State.Clear:State.Waiting,0);
  }
  if(doorAlert>0&&index<3)Sound("twig",.4f);
  buffer=0;lockout=.32f;
 }
 // Vary the patrol before the player arrives. No spawns on search or inventory events.
 void DeployPatrol(){
  // Retain the authored route as one of the hundred layouts.
  if(roll==0)return;
  var random=new System.Random(roll*439+district*739+route*31);
  for(int i=0;i<watchers.Length;i++){
   var guard=watchers[i];
   if(guard.alert>0)continue;
   for(int attempt=0;attempt<14;attempt++){
    V p=guard.anchor+new V(random.Next(-97,126),random.Next(-143,144));
    if(p.y<185||p.y>807||V.Distance(p,foot)<(district==0?535:478)||!ClearSpot(p))continue;
    if(V.Distance(p,tower)<98||V.Distance(p,plantDoor)<140)continue;
    bool busy=false;
    foreach(var other in watchers)if(other!=guard&&V.Distance(other.pos,p)<113){busy=true;break;}
    if(busy)continue;
    guard.pos=guard.anchor=p;
    guard.cool=.58f+random.Next(0,32)*.01f;
    break;
   }
  }
 }
 public void EnterYard(){
  headFlash=reload=mist=dragShot=focusAmount=0;loading=null;passDelay=0;YardLayout();shots.Clear();contacts.Clear();lockTime=salvo=blast=heat=0;signalOff=venting=false;
  outdoor=true;deployed=true;entry=.55f;foot=new V(145,460);aim=V.right;velocity=evac=crossing=buffer=swing=guard=step=0;
  caches.Clear();sites.Clear();Cancel();watchers=new[]{new Watch(683,339),new Watch(1150,548),new Watch(1620,416),new Watch(2410,423),new Watch(3180,482),new Watch(4050,385),new Watch(4650,535),new Watch(5330,478)};
  if(district>0){
   var list=new List<Watch>{new(635,393),new(1130,511),new(1620,416)};
   if(district>=2)list.Add(new Watch(1340,695));
   if(district>=3)list.Add(new Watch(965,486){drone=true});
   if(bell)list.Add(new Watch(538,510){alert=5,last=foot,cool=2});
   if(district==1&&(bell||radioStopped))radioNotice=3;
   list.AddRange(new[]{new Watch(2380,429),new Watch(3170,481),new Watch(4050,385),
    new Watch(4650,535){drone=district>=3},new Watch(5330,478)});
   watchers=list.ToArray();
   foreach(var e in watchers)e.hp=WatchLife;
   DeployPatrol();
   Scatter(new V(185,478),Arsenal.Gun(district==1?2:0),15);
   Scatter(new V(563,210),61+(roll+district)%6,Finds[district,0]);
   Scatter(new V(845,556),Finds[district,2],district==2?Arsenal.Gun(3):roll%5==1?Arsenal.Salvaged(5):64);
   Scatter(new V(2920,657),Finds[district,4],65);
   Scatter(new V(5550,582),district>=4&&roll%3==0?Arsenal.Salvaged(4):roll%4==0?Arsenal.Salvaged(district==1?0:1):Arsenal.Gun(district==1?0:1),66);
   TrailSupplies();Sound("train_horn",.35f);return;
  }
  DeployPatrol();
  Scatter(new V(185,478),Arsenal.Gun(0),63);
  Scatter(new V(245,585),Arsenal.Gun(roll%4==1?5:2),1);
  Scatter(new V(845,556),Arsenal.Gun(3),64);
  Scatter(new V(563,210),61+roll%6,16);
  Scatter(new V(2920,657),65,3);
  Scatter(new V(5550,582),Arsenal.Gun(1),66);TrailSupplies();
  Sound("train_horn",.35f);
 }
 public Cache YardCache(V p,float reach=94){
  Cache found=null;foreach(var c in caches){
   if(!sites.TryGetValue(c,out V spot)){spot=foot;sites[c]=spot;}
   float d=V.Distance(spot,p);if(!c.Empty&&d<reach){reach=d;found=c;}
  }return found;
 }
 public bool ClearSpot(V p){
  foreach(var b in walls)if(p.x>b.x-17&&p.x<b.xMax+17&&p.y>b.y-12&&p.y<b.yMax+12)return false;
  return true;
 }
 V Slide(V p,V delta){
  V q=p+delta;if(ClearSpot(new V(q.x,p.y)))p.x=q.x;if(ClearSpot(new V(p.x,q.y)))p.y=q.y;
  return new V(Clamp(p.x,60,extent-60),Clamp(p.y,136,depth-135));
 }
 static readonly Dictionary<string,Texture2D> coverArt=new();
 static readonly float[] propCuts={0,.212f,.381f,.59f,.793f,1};
 public static void CacheCover(Dictionary<string,Texture2D> textures){
  foreach(string key in new[]{"Marsh","PumpHouses","YardProps"})coverArt[key]=textures[key];
 }
 public (string name,Rect uv,Rect box) CoverSprite(int i){
  Rect b=walls[i];
  bool big=i>=8&&i<12||i>=18&&i<=21||i>=28;
  if(district==0){
   int f=big?i%4:i%3;bool flip=!big&&i%2==1;
   var crop=new Rect((f%2+(flip?1:0))*.5f,f/2*.5f,flip?-.5f:.5f,.5f);
   return (big?"PumpHouses":"Marsh",crop,big?new Rect(b.x-11,b.y-112,b.width+22,b.height+135):
    new Rect(b.x-5,b.y-(f==0?51:39),b.width+10,b.height+(f==0?68:49)));
  }
  int row=district-1;
  float trim=big?(row==3?.10f:.012f):(row==4?.12f:.023f);
  var uv=new Rect((big?.5f:0)+trim,propCuts[row],.5f-2*trim,propCuts[row+1]-propCuts[row]);
  var tex=coverArt["YardProps"];
  float h=(b.width+14)*uv.height*tex.height/(uv.width*tex.width);
  return ("YardProps",uv,new Rect(b.x-7,b.yMax+5-h,b.width+14,h));
 }
 public bool SolidPixel(int i,V point){
  var sprite=CoverSprite(i);Rect b=sprite.box,u=sprite.uv;
  if(!b.Contains(point))return false;
  return coverArt[sprite.name].GetPixelBilinear(u.x+u.width*(point.x-b.x)/b.width,1-u.y-u.height*(point.y-b.y)/b.height).a>=.52f;
 }
 public float RayStop(V start,V dir,float max)=>RayStop(start,dir,max,out _);
 float RayStop(V start,V dir,float max,out int cover){
  cover=-1;
  for(int i=0;i<walls.Length;i++){
   Rect b=walls[i];
   float dx=Abs(dir.x)<.0001f?.0001f:dir.x,dy=Abs(dir.y)<.0001f?.0001f:dir.y;
   float x1=(b.x-start.x)/dx,x2=(b.xMax-start.x)/dx,y1=(b.y-start.y)/dy,y2=(b.yMax-start.y)/dy;
   float a=Max(Min(x1,x2),Min(y1,y2)),end=Min(Max(x1,x2),Max(y1,y2));
   a=Max(0,a);if(end<a||a>=max)continue;
   for(float d=a;d<=end&&d<max;d+=.75f){
    if(SolidPixel(i,start+dir*d-V.up*SightHeight)){max=d;cover=i;break;}
   }
  }return max;
 }
 public sealed class Shot {
  public V p,dir;
  public int model,damage;
  public bool hostile,passed;
  public Watch pierced;
  public float left,flown;
  public Shot(V from,V direction,int kind,int power,float reach,bool enemy=false){
   p=from;dir=direction;model=kind;damage=power;left=reach;hostile=enemy;
  }
 }
 public readonly List<Shot> shots=new();
 public float impactTime,heat;
 float passDelay;
 public enum SurfaceKind { Body,Metal,Stone,Timber }
 public SurfaceKind SurfaceAt(int i){
  bool building=i>=8&&i<12||i>=18&&i<=21||i>=28;
  if(district==0&&!building)return i%3==1?SurfaceKind.Metal:SurfaceKind.Stone;
  if(district==1&&!building)return SurfaceKind.Timber;
  if(district==4)return building?SurfaceKind.Timber:SurfaceKind.Stone;
  return SurfaceKind.Metal;
 }
 public readonly List<(V at,SurfaceKind kind,float age)> contacts=new();
 void Contact(V at,SurfaceKind kind){
  if(contacts.Count>=24)contacts.RemoveAt(0);
  contacts.Add((at,kind,0));
 }
 public bool venting;
 void TrailSupplies(){
  Scatter(new V(239,738),Arsenal.Smoke,roll%4==0?Arsenal.Gun(6):6);
  Scatter(new V(1152,1090),district>=3?Arsenal.Salvaged(6):Arsenal.Gun(6),Arsenal.Smoke);
 }
 // A narrow service walk with two ramps. Normal ground still ends at 865.
 public static bool Ramp(float x)=>Abs(x-324)<63||Abs(x-1900)<63;
 public bool Creek=>foot.y>925;
 V WalkRoute(V delta){
  if(foot.y<=865&&(!Ramp(foot.x)||foot.y+delta.y<=865))return Slide(foot,delta);
  V p=foot;
  if(p.y>=1030)p.x=Clamp(p.x+delta.x,268,1956);
  else if(Ramp(p.x+delta.x))p.x+=delta.x;
  p.y=Clamp(p.y+delta.y,Ramp(p.x)?830:1030,1124);
  return p;
 }
 public float mist,reload,dragShot;
 public V mistAt;
 Loadout.Thing loading;
 public bool DeploySmoke(Loadout.Thing can,Loadout bag){
  if(!outdoor||mist>0||!CanEdit||can==null||can.id!=Arsenal.Smoke||!bag.TakeOne(can))return false;
  mist=6;mistAt=foot;Sound("air",.55f);return true;
 }
 public bool Obscured(V from,V to){
  if(mist<=0)return false;
  var ray=to-from;
  return V.Distance(from+ray*Clamp01(V.Dot(mistAt-from,ray)/Max(1,ray.sqrMagnitude)),mistAt)<146*Clamp01((6-mist)*3);
 }
 static readonly int[] magazines={18,30,12,2,10,1,6};
 static readonly float[] reloadTimes={1.45f,2.05f,1.12f,2.65f,1.74f,.64f,1.92f};
 public static int CapacityFor(int gun)=>gun<0?0:magazines[Arsenal.Model(gun)];
 public float ReloadTime{
  get{
   if(GunId<0)return 0;
   int model=Arsenal.Model(GunId);
   // Keep the opening and closing motions, skip seats already occupied.
   float perRound=model==3?.85f:model==6?.18f:0;
   return (model==4&&Arsenal.Mod(GunId,2)==2?.8f:1)*(reloadTimes[model]-perRound*Min(Ammo,CapacityFor(GunId)-1))*(training==2&&Skill>=5?.88f:1);
  }
 }
 public int Ammo=>gear.At(Loadout.Zone.Rifle) is Loadout.Thing a&&a.loaded>=0?a.loaded:CapacityFor(GunId);
 public float ReloadProgress=>reload>0&&GunId>=0?Clamp01(1-reload/ReloadTime):0;
 public int ReloadSteps=>Arsenal.Model(GunId) switch{3=>2-Ammo,6=>6-Ammo,_=>1};
 public float SeatPoint(int index)=>ReloadSteps<=1?.61f:.28f+.42f*index/(ReloadSteps-1);
 // Preview seated rounds without committing ammunition before the action locks.
 public int DisplayAmmo{
  get{
   int count=Ammo;
   if(reload<=0||GunId<0)return count;
   for(int i=0;i<ReloadSteps;i++)if(ReloadProgress>=SeatPoint(i))
    count=ReloadSteps==1?CapacityFor(GunId):count+1;
   return count;
  }
 }
 void ReloadGun(){
  if(GunId<0||reload>0||Ammo>=CapacityFor(GunId))return;
  loading=gear.At(Loadout.Zone.Rifle);reload=ReloadTime;
  venting=Arsenal.Model(GunId)==4;
 }
 void CycleGun(float dt,Keys k){
  mist=Max(0,mist-dt);dragShot=Max(0,dragShot-dt*4.4f);
  if(reload>0){
   if(loading!=gear.At(Loadout.Zone.Rifle)){reload=0;venting=false;heat=0;}
   else{
    float before=ReloadProgress;
    reload=Max(0,reload-dt);
    float after=reload==0?1:ReloadProgress;
    bool Cross(float t)=>before<t&&after>=t;
    int m=Arsenal.Model(GunId);
    if(Cross(.14f))Sound(m==5?"cloth":m==4?"air":"MagCatch",.38f);
    for(int j=0;j<ReloadSteps;j++)
     if(Cross(SeatPoint(j))){
      if(m==3||m==6)Sound(m==3?"ShellInsert":"RoundInsert",m==3?.62f:.49f);
      else Sound("MagSeat",.48f);
     }
    if(Cross(.81f))Sound(m==5?"MagCatch":m==4?"chime":"MagRack",m==4?.17f:.47f);
    if(reload==0){loading.loaded=CapacityFor(GunId);heat=0;venting=false;}
   }
  }
  if(GunId>=0&&(Ammo==0||k.reload&&!k.bag&&CanEdit))ReloadGun();
  if(k.smoke&&!k.bag)DeploySmoke(gear.Find(Arsenal.Smoke),gear);
 }
 public float focusAmount;
 public float AimCone{
  get{
   bool moving=move.sqrMagnitude>0;
   float hip=ShotSpread(GunId,moving,false)*(moving?1.12f:1.7f)+bloom;
   float steady=ShotSpread(GunId,moving,true)+bloom*.38f;
   return Lerp(hip,steady,focusAmount);
  }
 }
 // One field trophy per sortie. Later districts add an optic and then a stock.
 public int FieldTrophy{
  get{
   int choice=(roll+route)%3;
   int model=district switch{
    0=>choice==0?0:choice==1?2:6,
    1=>choice==0?6:choice==1?3:0,
    2=>choice==0?5:choice==1?3:1,
    3=>choice==0?1:choice==1?0:3,
    4=>choice==0?4:choice==1?5:1,
    _=>choice==0?1:4
   };
   int barrel=1+(roll+district)%2,optic=district>=2?1+route%2:0,stock=district>=4?1+(roll/2)%2:0;
   return Arsenal.Salvaged(model)+barrel+3*optic+9*stock;
  }
 }
 void Shoot(float overrun){
  int id=GunId;if(cd>0||aim.sqrMagnitude<.1f)return;
  if(reload>0)return;
  bool opening=training==4&&Skill>=5&&id>=0&&Ammo==CapacityFor(id)&&focusAmount>=.9f;
  if(id>=0){
   var a=gear.At(Loadout.Zone.Rifle);
   a.loaded=Ammo-1;
   if(Arsenal.Model(id)==4)heat=1-a.loaded/10f;
   dragShot=Clamp(.26f+ShotKick(id)*.25f,.15f,1);
   if(a.loaded==0)ReloadGun();
  }
  rounds++;cd=ShotCycle(id)-overrun;shine=.105f;
  float spread=AimCone;
  float rad=Sin(rounds*74.21f+time*17)*spread*Deg2Rad;
  V dir=new V(aim.x*Cos(rad)-aim.y*Sin(rad),aim.x*Sin(rad)+aim.y*Cos(rad));
  bloom=Min(7,bloom+ShotKick(id)*1.7f);origin=trace=foot;
  shots.Add(new Shot(foot-V.up*17,dir,Arsenal.Model(id),opening?RoundToInt(ShotDamage(id)*1.3f):ShotDamage(id),ShotRange(id)));
  foreach(var e in watchers)if(V.Distance(e.pos,foot)<(id<0?135:Arsenal.Model(id)==5?190:630)){e.alert=5;e.last=foot;}
  Sound(Arsenal.Model(id) switch{-1=>"air",5=>"air",0=>"yardCrack",2 or 6=>"yardSide",3=>"yardHunt",4=>"yardPulse",_=>"yardBurst"},.8f);
 }
 void Fly(float dt){
  impactTime-=dt;passDelay-=dt;
  for(int i=contacts.Count-1;i>=0;i--){
   var c=contacts[i];c.age+=dt;
   if(c.age>=.32f)contacts.RemoveAt(i);else contacts[i]=c;
  }
  for(int i=shots.Count-1;i>=0;i--){
   var s=shots[i];float travel=Min(s.left,dt*(s.hostile?860:s.model<0?650:s.model==5?910:s.model==4?1590:1000));
   float dist=RayStop(s.p,s.dir,travel,out int coverId);
   bool wall=dist<travel;
   // Intersect the entire swept segment, including point-blank hits.
   bool Hit(V point,float radius){
    V d=point-s.p;float along=V.Dot(d,s.dir);
    float inside=radius*radius-(d-s.dir*along).sqrMagnitude;
    if(inside<0||along+Sqrt(inside)<0)return false;
    float near=Max(0,along-Sqrt(inside));
    if(near>=dist)return false;
    dist=near;return true;
   }
   Watch target=null;bool head=false;
   if(!s.hostile)foreach(var e in watchers){
    if(e==s.pierced||e.hp<=0||(e.pos-s.p).sqrMagnitude>(travel+155)*(travel+155))continue;
    if(e.drone||e==command){
     if(Hit(e.pos+V.up*(e.drone&&signalOff?56:5),e.drone?25:41)){target=e;head=false;}
     continue;
    }
    var turn=Quaternion.Euler(0,0,e.Tilt);
    V At(float x,float y)=>e.pos+V.up*SightHeight+(V)(turn*new V(x,y));
    float hip=-50+25*e.Fall;
    bool struck=false;
    struck|=Hit(At(0,hip-26),16);
    struck|=Hit(At(0,hip-10),16);
    struck|=Hit(At(0,hip),13);
    float phase=e.walk*.056f;
    V heading=((e.warn>0?e.line:e.alert>0?e.last:e.anchor)-e.pos).normalized;
    if(heading.sqrMagnitude<.1f)heading=V.right;
    for(int leg=-1;leg<=1;leg+=2){
     float x=leg*(e.moving?6.8f+heading.x*Sin(phase)*17:11)+leg*9*e.Fall;
     float y=e.moving?-3.4f+leg*heading.y*Sin(phase)*6-Max(0,leg*Cos(phase))*11:-5;
     struck|=Hit(At(x,y),8);
     struck|=Hit(At(x*.83f,Lerp(y,hip,.32f)),9);
     struck|=Hit(At(x*.58f,Lerp(y,hip,.65f)),10);
    }
    if(struck){target=e;head=false;}
    float nod=e.moving?Abs(Sin(phase))*2.72f:0;
    float offset=(8-6*e.Fall-8*Clamp01(e.flash/.14f))*.68f;
    if(Hit(At(heading.x<0?-offset:offset,hip-45-nod),14)){target=e;head=true;}
   }
   bool player=s.hostile&&step<=0&&Hit(foot,22);
   // Trigger once at the closest point on the actual flight segment, before any wall.
   if(s.hostile&&!player&&!s.passed){
    float along=V.Dot(foot-s.p,s.dir);
    if(along>=0&&along<=dist){
     s.passed=true;
     float gap=V.Distance(foot,s.p+s.dir*along);
     if(gap<68&&passDelay<=0){
      enemyPan=s.dir.x*.64f;
      Sound("NearMiss",Lerp(.53f,.16f,gap/68));
      passDelay=.23f;
     }
    }
   }
   s.p+=s.dir*dist;s.left-=dist;s.flown+=dist;
   if(target==null&&!player&&!wall&&s.left>.01f)continue;
   shots.RemoveAt(i);
   bool machine=target!=null&&(target.drone||target==command);
   var surface=machine?SurfaceKind.Metal:player||target!=null?SurfaceKind.Body:SurfaceAt(coverId);
   if(player||target!=null||wall)Contact(s.p,surface);
   if(player){
    hp-=Max(6,s.damage-protection*.6f);hit=.18f;Cancel();damaged?.Invoke();Sound("cutBody",.6f);
    foot=WalkRoute(s.dir*8);
    if(hp<=0){Lose("적탄");return;}
   }else if(target!=null){
    if(s.model==5&&s.pierced==null&&s.left>0){
     s.pierced=target;shots.Add(s);
    }
    int dealt=s.damage*(head?2:1);
    impacts++;if(head)headHits++;
    target.hp-=dealt;
    if(head){headFlash=.42f;SpatialCue("yardPing",s.p,.43f);}
    if(s.model==5)s.damage=Max(1,s.damage/2);
    target.hurt=.16f;target.push=s.dir;target.alert=4;target.last=foot;
    if(target!=command)target.pos=Slide(target.pos,s.dir*Min(18,s.damage*.24f));
    if((dealt>=70&&target!=command)||target.hp<=0){target.down=.72f;target.warn=0;}
    trace=s.p;impactTime=.12f;markHit=.16f;blockedShot=false;SpatialCue(machine?"yardPing":"yardHit",s.p,machine?.72f:.7f);
    if(target.hp<=0){
     kills++;marks++;
     int drop=marks==4?FieldTrophy:marks==2?(district>0&&roll%3==0?Arsenal.Salvaged(district>=4?4:1):Arsenal.Gun(1)):1;
     Scatter(target.pos,target.drone?Arsenal.Serum:(district>=3&&marks%2==1?Arsenal.Photon:61)+(roll+marks)%6,drop,true);SpatialCue("collapse",target.pos,.4f);
    }
   }else if(wall){
    trace=s.p;blockedShot=true;impactTime=.1f;SpatialCue(surface==SurfaceKind.Stone?"StoneChip":surface==SurfaceKind.Timber?"TimberChip":"yardPing",s.p,.44f);
   }
  }
 }
 V FindShelter(Watch e,V fallback){
  float nearest=225;V best=fallback;
  foreach(var wall in walls){
   V away=(wall.center-foot).normalized;
   V spot=wall.center+away*(Abs(away.x)*wall.width*.5f+Abs(away.y)*wall.height*.5f+36);
   float distance=V.Distance(spot,e.pos);
   if(distance>=nearest||!ClearSpot(spot))continue;
   V ray=spot-foot;
   if(RayStop(foot,ray.normalized,ray.magnitude)>=ray.magnitude)continue;
   best=spot;nearest=distance;
  }
  return best;
 }
 void PatrolYard(float dt,Watch e,int i){
  e.hurt-=dt;e.flash-=dt;e.alert-=dt;e.cool-=dt;
  e.seeing=false;
  if(e.down>0||e.drone&&signalOff){e.warn=0;e.moving=false;return;}
  V rel=foot-e.pos;float dist=rel.magnitude;
  bool see=!Creek&&!Obscured(e.pos,foot)&&dist<(e.alert>0?(district==0?640:760):460+district*21)&&RayStop(e.pos,rel.normalized,dist)>=dist;
  e.seeing=see;
  if(see){
   if(e.alert<=0)SpatialCue("foeStep",e.pos,.7f);
   e.last=foot;e.alert=4;
   if(!signalOff)foreach(var ally in watchers)if(ally!=e&&ally.alert<=0&&V.Distance(ally.pos,e.pos)<(district==0?480:735)){ally.alert=3;ally.last=foot;}
  }
  e.moving=false;
  void Approach(V point,float speed){
   V next=Slide(e.pos,V.ClampMagnitude(point-e.pos,speed*dt));
   float travel=V.Distance(next,e.pos);
   e.moving=travel>.15f;e.walk+=travel;e.pos=next;
  }
  if(e.refill>0){
   e.refill=Max(0,e.refill-dt);
   Approach(e.shelter,148);
   return;
  }
  if(e.warn>0){
   // Lead only while the shooter still has sight. Leave the final tell committed.
   if(see&&e.warn>.24f&&step<=0){
    float ahead=(dist/860f+.20f)*(.66f+district*.05f);
    e.line=foot+V.ClampMagnitude(move*ahead,116);
   }
   e.warn-=dt;if(e.warn>0)return;
   e.flash=.14f;e.cool=1.08f+i%4*.11f-district*.055f;
   var dir=(e.line-e.pos).normalized;
   SpatialCue("yardEnemy",e.pos,.49f);
   shots.Add(new Shot(e.pos,dir,district>=4?4:1,23+district*2,790,true));
   if(e!=command&&!e.drone&&++e.volley>=(district<2?3:4)){
    e.volley=0;e.refill=district<2?2.15f:1.76f;
    e.shelter=FindShelter(e,e.pos-dir*92);
   }
  }else if(see&&e.cool<=0&&entry<=0){
   e.warn=.68f-district*.04f;e.line=foot;SpatialCue("aimLatch",e.pos,.4f);
  }else if(see&&e!=command&&!e.drone&&e.volley>0&&dist<470){
   V side=new V(-rel.y,rel.x);
   Approach(e.pos+side.normalized*((i+e.volley)%2==0?84:-84),district<2?62:92);
  }else if(e!=command&&(!see||dist>320)){
   V target=e.alert>0?e.last:e.anchor+new V(Sin(time*.63f+i)*84,Cos(time*.7f+i)*41);
   if(e.alert>0&&dist>300&&i%3!=0)target+=new V(0,i%3==1?105:-105);
   Approach(target,e.alert>0?117:41);
  }
 }
 // A live spotter must track a target before requesting a strike.
 public V strike;
 public float salvo,blast;
 public bool rescueCall;
 float lockTime;
 public const float Danger=106;
 public const float Notice=1.85f;
 void Battery(float dt){
  blast=Max(0,blast-dt);
  if(signalOff||district<3||Creek){salvo=lockTime=0;return;}
  if(salvo>0){
   salvo=Max(0,salvo-dt);
   if(salvo>0)return;
   blast=.45f;lockTime=-5;SpatialCue("SalvoBoom",strike,.86f);
   var offset=foot-strike;
   if(step<=0&&offset.magnitude<Danger&&RayStop(strike,offset.normalized,offset.magnitude)>=offset.magnitude){
    hp-=Max(9,28-protection*.6f);hit=.23f;Cancel();damaged?.Invoke();Sound("cutBody",.6f);
    if(hp<=0)Lose("포격");
   }
   return;
  }
  bool tracking=false;
  foreach(var e in watchers)if(e.hp>0&&e.down<=0&&e.seeing){tracking=true;break;}
  lockTime=tracking||lockTime<0?lockTime+dt:Max(0,lockTime-2*dt);
  if(lockTime>=2.4f){strike=foot;salvo=Notice;Sound("salvoAlarm",.31f);}
 }
 void YardTick(float dt,Keys k){
  // Carry only the fraction of this frame left after the shot timer expired.
  float overrun=cd>0&&reload<=0?Max(0,dt-cd):0;
  CycleGun(dt,k);
  V screenTarget=YardScreen(k.cursor);
  bool steady=k.block&&!k.bag&&active==null&&reload<=0&&step<=0&&!k.evade&&hit<=0&&!Creek;
  focusAmount=MoveTowards(focusAmount,steady?1:0,dt/(steady?.18f:.09f));
  entry-=dt;cd-=dt;shine-=dt;bloom=Max(0,bloom-dt*4);headFlash-=dt;markHit-=dt;buffer=0;
  if(steady&&k.cursor.sqrMagnitude>0&&Arsenal.Optic(GunId)>0){
   V offset=screenTarget-new V(640,360);
   float reach=Min(ShotRange(GunId),Arsenal.Optic(GunId)==2?1480:990);
   sightOffset=V.ClampMagnitude(offset/530,1)*Max(0,reach-530/ViewZoom);
  }
  if(focusAmount<=0)sightOffset=V.zero;
  if(k.cursor.sqrMagnitude>0)aim=(k.cursor-foot+V.up*(SightHeight+17)).normalized;
  V input=V.ClampMagnitude(new V(k.dir,k.vertical),1);
  if(input.sqrMagnitude>0){k.dir=1;if(usingItem==null)Cancel();}
  if(usingItem!=null)Treat(dt,k);
  if(k.aid&&bleed&&gear.Find(15)!=null)Use(gear.Find(15));
  if(k.evade&&stepCD<=0&&energy>=20&&hit<=0){dash=input==V.zero?aim:input;step=.22f;stepCD=.8f;energy-=20;delay=.65f;Cancel();Sound("air",.45f);}
  bool sprint=usingItem==null&&k.run&&input!=V.zero&&energy>1&&!k.attack&&!k.block;
  if(sprint)delay=Max(delay,.55f);
  energy=Clamp(energy+dt*(sprint?-19:delay>0?0:k.attack?3:10+RegenBonus),0,MaxEnergy);
  move=hit>0?V.zero:step>0?dash*495:input*(usingItem!=null?72:sprint?269:k.block?110:181)*Arsenal.Mobility(GunId);
  if(step<=0)move*=Creek?.72f:(1-.52f*dragShot)*(reload>0?.79f:1);
  V old=foot;foot=WalkRoute(move*dt);travel+=V.Distance(old,foot);
  if(k.cursor.sqrMagnitude>0)aim=(YardWorld(screenTarget)-foot+V.up*(SightHeight+17)).normalized;
  if(GunId<0){
   float walked=V.Distance(old,foot);
   if(Abs(move.x)>1)face=move.x>0?1:-1;
   pace=MoveTowards(pace,walked>.001f?1:0,dt*10);
   run=MoveTowards(run,sprint?1:0,dt*8);
   stride+=walked/Lerp(89,120,run);
  }
  if((int)(travel/54)!=(int)((travel-V.Distance(old,foot))/54)){
   Sound("stepB",sprint?.34f:.18f);
   if(sprint)foreach(var e in watchers)if(e.hp>0&&V.Distance(foot,e.pos)<295){
    e.alert=Max(e.alert,2);e.last=foot;
   }
  }
  if(entry<=0&&!k.bag&&hit<=0&&step<=0&&usingItem==null){
   if(k.search&&k.target==null&&V.Distance(foot,tower)<80){
    if(!signalOff){signalOff=true;Sound("chime",.45f);}
    else if(marks>=2){rescueCall=!rescueCall;confirm=0;Sound("forgeClick",.4f);}
   }
   else if((k.search||input.x>0&&!k.attack&&V.Distance(foot,plantDoor)<56)&&k.target==null&&V.Distance(foot,plantDoor)<82&&active==null&&CanEdit){FromOutside();return;}
   else if(k.search){active=k.target??YardCache(foot);if(active!=null){left=wait=SearchSeconds(active);Sound(active.opened?"itemTurn":"pocketOpen",active.opened?.16f:.34f);}}
   else if(k.attack&&!Creek&&active==null)Shoot(overrun);
  }
  if(active!=null&&left>0){left=Max(0,left-dt);if(left==0){active.opened=true;Sound("itemClink",.19f);}}
  Fly(dt);if(hp<=0)return;
  foreach(var e in watchers)e.down=Max(0,e.down-dt);
  for(int i=0;i<watchers.Length;i++){if(watchers[i].hp>0)PatrolYard(dt,watchers[i],i);if(hp<=0)return;}
  Operation(dt);Battery(dt);if(hp<=0)return;
  if(V.Distance(foot,tower)>=80||k.attack||k.bag||hit>0)rescueCall=false;
  bool west=V.Distance(foot,boat)<79;
  confirm=(rescueCall||west&&k.enter)&&entry<=0&&active==null&&CanEdit&&!k.attack&&!k.bag?confirm+dt:0;
  if(confirm<(rescueCall?1.5f:2))return;
  ResolveOperation(false);won=true;Bank();Sound("train_horn",.48f);
 }
}
