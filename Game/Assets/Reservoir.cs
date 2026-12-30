using UnityEngine;
using static UnityEngine.Mathf;
using V=UnityEngine.Vector2;
using System.Collections.Generic;

public sealed partial class Raid {
 public class Watch {
  public V pos,anchor,last,line,end;
  public float hp=84,cool=.6f,warn,flash,alert,hurt,walk;
  public bool moving;
  public Watch(float x,float y){pos=anchor=new V(x,y);}
 }
 public static readonly Rect[] walls={new(340,290,126,65),new(480,618,155,63),new(714,435,123,72),new(900,213,166,62),new(1070,685,129,65),new(1282,393,153,67),new(1510,632,140,70),new(1665,240,126,64),new(275,158,240,115),new(664,664,278,148),new(1190,152,251,142),new(1580,702,283,144)};
 public bool outdoor,signalOff;
 public Watch[] watchers;
 public V foot,aim,trace,origin,move,dash;
 public const int extent=1960,depth=1000;
 public float cd,shine,bloom,confirm,markHit,entry,travel,enemyPan;
 public int rounds;
 public bool blockedShot;
 public int marks;
 public readonly Dictionary<Cache,V> sites=new();
 public static readonly V plantDoor=new(1850,510),boat=new(120,810),tower=new(1020,347);
 public const float YardZoom=1.19f, SightHeight=60;
 public V YardCam=>foot-V.up*SightHeight-new V(640,360)/YardZoom;
 public V YardScreen(V world)=>(world-YardCam)*YardZoom;
 public V YardWorld(V screen)=>YardCam+screen/YardZoom;
 public void Scatter(V at,int a,int b,bool body=false){
  var c=new Cache(at.x,body,a,b);sites[c]=at;caches.Add(c);
 }
 public void EnterYard(){
  outdoor=true;deployed=true;entry=.55f;foot=new V(145,460);aim=V.right;velocity=evac=crossing=buffer=swing=guard=step=0;
  caches.Clear();sites.Clear();Cancel();watchers=new[]{new Watch(683,339),new Watch(1150,548),new Watch(1620,416)};
  Scatter(new V(185,478),Arsenal.Gun(0),63);
  Scatter(new V(245,585),Arsenal.Gun(2),1);
  Scatter(new V(845,556),Arsenal.Gun(3),64);
  Scatter(new V(563,210),61+roll%6,16);
  Scatter(new V(1230,794),65,3);
  Scatter(new V(1750,582),Arsenal.Gun(1),66);
  Sound("train_horn",.35f);
 }
 public Cache YardCache(V p,float reach=94){
  Cache found=null;foreach(var c in caches){
   if(!sites.TryGetValue(c,out V spot)){spot=foot;sites[c]=spot;}
   float d=V.Distance(spot,p);if(!c.Empty&&d<reach){reach=d;found=c;}
  }return found;
 }
 public static bool ClearSpot(V p){
  foreach(var b in walls)if(p.x>b.x-17&&p.x<b.xMax+17&&p.y>b.y-12&&p.y<b.yMax+12)return false;
  return true;
 }
 static V Slide(V p,V delta){
  V q=p+delta;if(ClearSpot(new V(q.x,p.y)))p.x=q.x;if(ClearSpot(new V(p.x,q.y)))p.y=q.y;
  return new V(Clamp(p.x,60,extent-60),Clamp(p.y,136,depth-135));
 }
 public static float RayStop(V start,V dir,float max){
  foreach(var b in walls){
   float dx=Abs(dir.x)<.0001f?.0001f:dir.x,dy=Abs(dir.y)<.0001f?.0001f:dir.y;
   float x1=(b.x-start.x)/dx,x2=(b.xMax-start.x)/dx,y1=(b.y-start.y)/dy,y2=(b.yMax-start.y)/dy;
   float a=Max(Min(x1,x2),Min(y1,y2)),end=Min(Max(x1,x2),Max(y1,y2));
   if(end>=a&&a>=0&&a<max)max=a;
  }return max;
 }
 void Shoot(bool focus){
  int id=GunId;if(id<0||cd>0)return;
  rounds++;cd=Arsenal.Cycle(id);shine=.105f;
  float spread=Arsenal.Spread(id,move.sqrMagnitude>0,focus)+bloom*(focus?.52f:1);
  float rad=Sin(rounds*74.21f+time*17)*spread*Deg2Rad;
  V dir=new V(aim.x*Cos(rad)-aim.y*Sin(rad),aim.x*Sin(rad)+aim.y*Cos(rad));
  bloom=Min(7,bloom+Arsenal.Kick(id)*1.7f);origin=foot;
  float range=Arsenal.Range(id),dist=RayStop(origin,dir,range);blockedShot=dist<range;Watch victim=null;
  foreach(var e in watchers){
   if(e.hp<=0)continue;var rel=e.pos-origin;float along=V.Dot(rel,dir);
   if(rel.magnitude<630){e.alert=5;e.last=foot;}
   if(along>0&&along<dist&&(rel-dir*along).sqrMagnitude<27*27){victim=e;dist=along;}
  }
  trace=origin+dir*dist;
  Sound(Arsenal.Model(id) switch{0=>"yardCrack",2=>"yardSide",3=>"yardHunt",4=>"yardPulse",_=>"yardBurst"},.8f);
  if(victim!=null){
   victim.hp-=Arsenal.Damage(id);victim.hurt=.14f;markHit=.16f;blockedShot=false;
   Sound("yardHit",.7f);
   if(victim.hp<=0){kills++;marks++;Scatter(victim.pos,61+(roll+marks)%6,marks==2?Arsenal.Gun(1):1,true);Sound("collapse",.4f);}
  }else if(blockedShot)Sound("yardPing",.44f);
 }
 void PatrolYard(float dt,Watch e,int i){
  e.hurt-=dt;e.flash-=dt;e.alert-=dt;e.cool-=dt;
  V rel=foot-e.pos;float dist=rel.magnitude;
  bool see=dist<(e.alert>0?565:370)&&RayStop(e.pos,rel.normalized,dist)>=dist;
  if(see){
   if(e.alert<=0)Sound("foeStep",.7f);
   e.last=foot;e.alert=4;
   if(!signalOff)foreach(var ally in watchers)if(ally!=e&&ally.alert<=0&&V.Distance(ally.pos,e.pos)<630){ally.alert=3;ally.last=foot;}
  }
  e.moving=false;
  if(e.warn>0){
   e.warn-=dt;if(e.warn>0)return;
   e.flash=.14f;e.cool=1.5f+i*.16f;
   var dir=(e.line-e.pos).normalized;
   float len=RayStop(e.pos,dir,605);e.end=e.pos+dir*len;
   float d=V.Dot(dir,rel);enemyPan=Clamp((e.pos.x-foot.x)/480,-.94f,.94f);Sound("yardEnemy",.49f);
   if(d>=0&&d<len&&(rel-dir*d).magnitude<22&&step<=0){
    hp-=Max(6,23-protection*.6f);hit=.18f;Cancel();damaged?.Invoke();Sound("cutBody",.6f);
    if(hp<=0)Lose();
   }
  }else if(see&&e.cool<=0&&entry<=0){
   e.warn=.82f;e.line=foot;Sound("forgeClick",.4f);
  }else if(!see||dist>320){
   V target=e.alert>0?e.last:e.anchor+new V(Sin(time*.63f+i)*84,Cos(time*.7f+i)*41);
   V next=Slide(e.pos,V.ClampMagnitude(target-e.pos,(e.alert>0?88:41)*dt));
   e.moving=V.Distance(next,e.pos)>.15f;e.walk+=V.Distance(next,e.pos);e.pos=next;
  }
 }
 void YardTick(float dt,Keys k){
  entry-=dt;cd-=dt;shine-=dt;bloom=Max(0,bloom-dt*4);markHit-=dt;buffer=0;
  if(k.cursor.sqrMagnitude>0)aim=(k.cursor-foot+V.up*SightHeight).normalized;
  V input=V.ClampMagnitude(new V(k.dir,k.vertical),1);
  if(input.sqrMagnitude>0){k.dir=1;Cancel();}
  if(usingItem!=null)Treat(dt,k);
  if(k.aid&&bleed&&gear.Find(15)!=null)Use(gear.Find(15));
  if(k.evade&&stepCD<=0&&energy>=20&&hit<=0){dash=input==V.zero?aim:input;step=.22f;stepCD=.8f;energy-=20;Cancel();Sound("air",.45f);}
  bool sprint=k.run&&input!=V.zero&&energy>1&&!k.attack&&!k.block;
  energy=Clamp(energy+dt*(sprint?-19:12),0,100);
  move=hit>0?V.zero:step>0?dash*495:input*(sprint?269:k.block?110:181)*Arsenal.Mobility(GunId);
  V old=foot;foot=Slide(foot,move*dt);travel+=V.Distance(old,foot);
  if(GunId<0){
   float walked=V.Distance(old,foot);
   if(Abs(move.x)>1)face=move.x>0?1:-1;
   pace=MoveTowards(pace,walked>.001f?1:0,dt*10);
   run=MoveTowards(run,sprint?1:0,dt*8);
   stride+=walked/Lerp(89,120,run);
  }
  if((int)(travel/54)!=(int)((travel-V.Distance(old,foot))/54))Sound("stepB",.18f);
  if(entry<=0&&!k.bag&&hit<=0&&step<=0&&usingItem==null){
   if(k.search&&V.Distance(foot,tower)<80&&!signalOff){signalOff=true;Sound("chime",.45f);}
   else if(k.search){active=k.target??YardCache(foot);if(active!=null){left=wait=active.opened?0:1.1f;Sound("cloth",.37f);}}
   else if(k.attack&&active==null)Shoot(k.block);
  }
  if(active!=null&&left>0){left=Max(0,left-dt);if(left==0){active.opened=true;Sound("cloth",.32f);}}
  for(int i=0;i<watchers.Length;i++){if(watchers[i].hp>0)PatrolYard(dt,watchers[i],i);if(hp<=0)return;}
  bool east=V.Distance(foot,plantDoor)<82,west=V.Distance(foot,boat)<79;
  confirm=(east||west)&&k.enter&&entry<=0&&active==null&&CanEdit&&!k.attack&&!k.bag?confirm+dt:0;
  if(confirm<(east?.75f:2))return;
  if(west){won=true;Bank();Sound("train_horn",.48f);return;}
  outdoor=false;sites.Clear();EnterPlant();buffer=0;lockout=.32f;
  if(signalOff)life=60;
 }
}
