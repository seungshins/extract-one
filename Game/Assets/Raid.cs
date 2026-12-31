using UnityEngine;
using System;
using static UnityEngine.Mathf;

public sealed partial class Raid {
 public enum State { Waiting, Patrol, Ambush, Chase, Wind, Open, Rest, Down, Clear }
 public struct Keys {
  public Cache target;
  public float dir,vertical;public Vector2 cursor;
  public bool reload,smoke,bag,enter,low,run,attack,block,press,aid,evade,search,cancel; public int pick;
 }
 public State state;
 public float bleedLeft=20,viewWidth=1280;
 float aidBuffer;
 public float x=140,y,foe,cam,time,hp=100,life=98,energy=100,heal,evac;
 public const float Window=.27f;
 public float velocity,exposed; public bool sprinting;
 public float stride,enemyStride,pace,enemyPace,crouch,brace,run;
 public int combo;
 public bool thrust;
 public bool Cleave=>district>=3&&combo==2&&Great(weapon)&&!heavy;
 public int StrikeRange=>Reach+(Cleave?57:thrust?33:0);
 public bool Arena=>plant&&!outdoor&&!sideRoom&&Captain&&Live;
 public bool Enraged=>Arena&&life<MaxLife*(CoreBoss?.68f:.55f);
 public int Fracture{get;private set;}
 public int SwingCost=>weapon<0?6:(Great(weapon)?21:weapon==12?8:12)-((training is 1 or 3)&&Skill>=3?2:0);
 void Pressure(int amount){
  if(!Arena)return;
  Fracture=Min(4,Fracture+amount);
  if(Fracture<4)return;
  chain=0;follow=charging=slam=lunge=false;backstep=waveDir=y=0;Rebound=false;
  To(State.Open,1.65f);Sound("mace_hit",.53f);Sound("WaveBreak",.58f);FX("fracture",foe,.115f);
 }
 public float SwingDuration=>Great(weapon)?.62f:weapon==12?.32f:weapon==20||weapon==28?.38f:.44f;
 public bool rising,linked;public float link;
 public float t,span,hit,flinch,swing,guard,lockout,freeze,step,stepCD;
 public bool hunter,hunted; public bool hidden,bleed,won,blocking,heavy,lit,feint;
 public int index,parries,kills,passes,blocks,normalHits,face=1,enemyFace=-1,pattern,turn;
 public readonly float[] cover={450,1170,1890};
 public const float Exit=2510;
 public float C=>sideRoom?600:cover[Min(2,index)];
 public float Range=>Abs(x-foe);
 public float P=>Clamp01(1-t/Max(span,.001f));
 public bool Enemy=>state!=State.Waiting&&state!=State.Clear;
 public bool Live=>Enemy&&state!=State.Down;
 public Action damaged;
 public Action<string,float> cue;
 public Action<string,float,float> effect;
 float start,end,buffer,delay,stepDir;
 bool follow;
 int chain,sequence;
 public int chainLeft=>chain;
 public bool Collaborator=>!Captain&&!hunter&&!sideRoom&&!outdoor&&(district==1||district==3&&index==1);
 public bool Sentinel=>!Captain&&!hunter&&!sideRoom&&!outdoor&&district==5;
 public bool RepairActive=>Deep&&district==3&&Captain&&!signalOff&&
   (watchers==null||System.Array.Exists(watchers,e=>e.drone&&e.hp>0));
 public bool bossBrace=>Captain&&state==State.Wind&&!charging&&t>Timing+.15f&&sequence%3==1&&chain>0;
 public bool charging,slam,lunge;
 public float waveX,waveDir,backstep;
 public bool Wave=>waveDir!=0;
 public bool Rebound{get;private set;}
 void BossPlan(bool fast,ref float wind){
  if(!Captain)return;
  slam=lunge=false;
  if(fast){chain=Max(0,chain-1);follow=chain>0;return;}
  sequence++;
  charging=(Hall||district>=3)&&sequence%3==2;
  chain=charging?0:(life<MaxLife*.6f||sequence%2==0?2:1);
  if(Deep){
   charging=false;
   switch(district){
    case 2:chain=2;wind=sequence%2==0?.92f:.68f;break;
    case 3:slam=true;chain=0;wind=1.32f;break;
    case 4:lunge=true;backstep=.29f;chain=life<MaxLife/2?1:0;wind=.87f;Sound("air",.5f);break;
    case 5:charging=sequence%2==1;chain=charging?0:2;wind=.76f;break;
   }
  }
  if(life<MaxLife*.55f&&!charging){
   // Punish backing away with a stepping thrust, close pressure with a delayed finisher.
   if(Range>140||sequence%4==0){
    slam=false;lunge=true;backstep=.19f;wind=.81f;chain=1;Sound("air",.46f);
   }else if(sequence%2==0){
    chain=2;wind=.68f;slam=false;feint=false;
   }
  }
  // Every second late-phase exchange has a district-specific tell.
  if(Enraged&&!CoreBoss&&sequence%2==0){
   charging=slam=lunge=feint=false;backstep=0;chain=0;
   switch(district){
    case 0:slam=true;wind=1.21f;break;
    case 1:feint=lunge=true;wind=1.32f;backstep=.23f;break;
    case 2:chain=3;wind=.83f;break;
    case 3:slam=true;wind=1.42f;chain=1;break;
    case 4:charging=true;break;
   }
  }
  if(CoreBoss&&life<MaxLife*.68f){
   int phase=sequence%4;
   charging=phase==0;slam=phase==2;lunge=phase==1;
   chain=phase==3?(life<MaxLife*.32f?3:2):phase==1?1:0;
   feint=false;backstep=lunge?.25f:0;wind=slam?1.18f:lunge?.79f:.72f;
   if(lunge)Sound("air",.55f);
  }
  follow=chain>0;
  if(charging){
   wind=1.08f;feint=false;backstep=.31f;Sound("air",.54f);
  }
 }
 void MoveWave(float d){
  if(Rebound){
   if(!Live||!Captain){Rebound=false;return;}
   waveX=MoveTowards(waveX,foe,1250*d);
   if(Abs(waveX-foe)>18)return;
   Rebound=false;life-=32;Sound("WaveBreak",.66f);FX("riposte",foe,.048f);
   if(life<=0){To(State.Down,.56f);Sound("collapse",.54f);}
   else To(State.Open,1.45f);
   return;
  }
  if(!Wave)return;
  if(!Live||!Captain){waveDir=0;return;}
  float before=(x-waveX)*waveDir;
  float speed=CoreBoss&&life<MaxLife*.32f?665:520;
  waveX+=waveDir*speed*d;
  if(before>18+speed*d&&waveX>0&&waveX<2660)return;
  waveDir=0;
  if(before< -45||step>.055f||waveX<0||waveX>2660)return;
  if(guard>0&&exposed<=0){
   parries++;guard=lockout=0;delay=.72f;
   Sound("parry_ting",.77f);FX("parry",x,.07f);
   Rebound=true;waveX=x;follow=false;chain=0;
   To(State.Rest,.25f+Range/1250);
  }else if(blocking&&energy>=18){
   energy-=18;blocks++;Sound("guardWood",.58f);FX("block",x,.04f);
  }else{
   Cancel();hp-=Max(8,26-protection);hit=.28f;swing=guard=buffer=0;
   Sound("mace_hit",.7f);damaged?.Invoke();FX("hurt",x,.05f);if(hp<=0)Lose("장풍");
  }
 }
 int route;
 readonly int roll;
 public Raid(int seed,bool equipped=false){gear=new Loadout(equipped);route=seed%6;roll=seed/6%100;foe=785;}
 void Sound(string key,float volume)=>cue?.Invoke(key,volume);
 void FX(string id,float position,float stop){freeze=stop;effect?.Invoke(id,position,stop);}
 void To(State s,float duration){state=s;t=span=duration;}
 public Action<int> taunt;
 int previousLine=-1;
 void Announce(){
  if(taunt==null||active!=null&&district<3&&!plant)return;
  int line=Captain?5+district%2:pattern==0?(route+index+district)%2:2+(route+index+district)%3;
  if(line==previousLine)line=Captain?11-line:(line+1)%5;
  previousLine=line;called=true;taunt(line);
 }
 bool called,wasBusy;
 public bool Approaching=>Live&&(state==State.Patrol||state==State.Chase||state==State.Ambush||state==State.Wind);
 void WarnSearch(bool busy){
  if(busy&&Approaching&&!wasBusy&&Range<630){
   if(!called&&state!=State.Wind){called=true;Sound("raiderCall",.86f);}
   else Sound("foeStep",.76f);
  }
  wasBusy=busy&&Approaching;
 }
 void Approach(float previous){
  if(!Live||Range>620)return;
  if(!called&&(state==State.Chase||state==State.Ambush||state==State.Wind&&!lit&&t>.68f)){
   called=true;Sound("raiderCall",Lerp(.64f,.8f,InverseLerp(580,115,Range)));
  }
  if((state==State.Chase||state==State.Patrol)&&Floor(previous*2)!=Floor(enemyStride*2))
   Sound((int)Floor(enemyStride*2)%2==0?"foeStep":"foeLeaf",Lerp(.35f,.68f,InverseLerp(610,115,Range)));
 }
 public bool victoryPending;
 void Advance(bool quiet){
  if(!quiet&&!sideRoom&&Hall&&Captain)RecordTraitor();
  if(!quiet&&!sideRoom&&district==5&&Deep&&Captain)victoryPending=true;
  if(sideRoom){
   kills++;guardDown=true;hunter=false;chain=0;follow=false;flinch=y=0;
   caches.Add(new Cache(foe,true,15,Finds[district,0]));To(State.Clear,0);return;
  }
  called=false;
  if(quiet)passes++;else {kills++; Drop(foe);}
  if(hunter)hunter=false;else index++;life=MaxLife;flinch=turn=0;follow=false;enemyPace=0;y=0;hidden=false;
  if(index==3&&!plant&&district==0&&!report&&!powered)inspected=true;
  To(index==3?State.Clear:State.Waiting,0);
 }
 int Encounter=> (roll*17+route*23+index*31+district*7+(plant?41:0))%100;
 int NextPattern=>!Captain&&roll>0?Encounter%3:district>0?(index==2?2:(district+index+route)%3):
  plant?(index==0?1:index==1?0:2):index==0?0:1+(index-1+route)%2;
 void Trigger(){
  Fracture=0;
  sequence=chain=0;charging=slam=lunge=false;waveDir=backstep=0;Rebound=false;pattern=NextPattern;
  foe=C+(pattern==0?335:pattern==1?185:15);enemyFace=-1;
  life=plant&&index==0&&signalOff?60:MaxLife;
  if(active!=null&&pattern!=0){
   foe=Clamp(x+(Encounter%2==1&&x>650?-540:540),65,Exit);Announce();Sound("twig",.42f);To(State.Chase,0);return;
  }
  Announce();
  if(pattern==0){To(State.Patrol,4);Sound("bush_rustle",.6f);}
  else{
   start=foe;end=x+113;To(State.Ambush,pattern==1?.78f:.53f);
   Sound(pattern==1?"air":"twig",.74f);
  }
 }
 // Stable for one encounter. Preserve the scripted first lesson and district specialists.
 public int Style=>Captain||FirstDuel||Collaborator||Sentinel||outdoor?0:(roll+route+index+(sideRoom?1:0)+district)%3;
 public bool Crusher=>Style==1;
 public bool Skirmisher=>Style==2;
 public int ContactPower=>Crusher?44:Skirmisher?26:slam?46:38;
 void Prepare(bool fast=false){
  enemyFace=x<foe?-1:1;turn++;lit=false;
  feint=!fast&&(turn+route+index)%3==0;
  follow=!fast&&pattern==2&&turn%2==1;
  float wind=feint?1.16f:pattern==1?.72f:.87f;
  switch(district){
   case 1:feint= !fast&&turn%2==0;wind=feint?1.24f:.83f;break;
   case 2:follow=!fast&&turn%2==1;wind=.76f;break;
   case 3:follow=false;feint=false;wind=1.13f;break;
   case 4:wind=feint?1.04f:.63f;break;
   case 5:follow=!fast;wind=feint?1.08f:.72f;break;
  }
  if(!fast&&Collaborator){
   // Collection officers feint before stepping in. The red uniform also appears in the foundry.
   feint=turn%2==0;lunge=feint;wind=feint?1.16f:.87f;follow=false;
  }else if(!fast&&Sentinel){
   // A patrol previews the core's delayed heavy strike without its full combo.
   slam=turn%3==0;feint=false;follow=!slam;wind=slam?1.13f:.78f;
  }
  if(Crusher){
   slam=true;lunge=feint=follow=false;wind=1.26f;Sound("air",.38f);
  }else if(Skirmisher){
   slam=feint=false;lunge=!fast;follow=!fast&&turn%2==0;
   wind=district==0?.74f:.65f;
  }
  BossPlan(fast,ref wind);
  if(Captain&&fast&&chain==0&&life<MaxLife*.55f){
   slam=true;lunge=false;feint=false;Sound("air",.44f);To(State.Wind,.89f);
  }else To(State.Wind,fast?(Deep&&district==2?.40f:.48f):wind);
  Sound("sword_draw",fast?.23f:.39f);
 }
 // The old-town captain can call one extra rifleman. Resolve the call once per raid.
 public float radioLeft,radioNotice,radioSentAt=-1;
 public bool radioStopped;
 void CallRifleman(){
  if(!Captain||plant||sideRoom||district!=1||bell||radioStopped||radioLeft>0)return;
  radioLeft=1.8f;Sound("aimLatch",.56f);
 }
 void StopCall(){
  if(radioLeft<=0)return;
  radioLeft=0;radioStopped=true;radioNotice=2.2f;Sound("chime",.48f);
 }
 void Strike(){
  if(charging){
   charging=false;waveDir=enemyFace;waveX=foe+enemyFace*45;
   Sound("WaveThrow",.73f);To(State.Rest,1.24f);return;
  }
  To(State.Rest,follow?(Deep&&district==2?.18f:.26f):slam?1.65f:district==3?1.22f:.89f);
  if(Range>(slam?196:district==3?177:158)||step>.055f||(x-foe)*enemyFace<0){Sound("sword_swing",.42f);return;}
  float mid=(x+foe)/2;
  if(guard>0&&exposed<=0){
   StopCall();parries++;chain=0;follow=false;delay=.72f;guard=0;lockout=0;
   Sound("sword_clash",.77f);Sound("parry_ting",.61f);
   if(training==1&&Skill>=5)energy=Min(MaxEnergy,energy+8);
   To(State.Open,1.18f);FX("parry",mid,.092f);Pressure(2);
  }else if(blocking&&energy>=(slam?44:22)){
   CallRifleman();
   energy-=slam?44:22;delay=.64f;blocks++;x=Max(55,x+enemyFace*17);
   Sound("guardWood",.61f);FX("block",mid,.041f);
  }else{
   CallRifleman();
   if(FirstDuel)follow=false;
   if(!follow)To(State.Rest,FirstDuel?3.15f:Crusher?2.48f:Skirmisher?1.65f:2.15f);
   Cancel();hp-=Max(4,ContactPower-protection);bleed=true;bleedLeft=BleedDuration;aidBuffer=heal=0;hit=.36f;buffer=swing=guard=0;
   x=Max(55,x+enemyFace*23);Sound("mace_hit",.83f);Sound("cutBody",.48f);
   damaged?.Invoke();FX("hurt",x,.063f);if(hp<=0)Lose(slam?"내려찍기":"근접 공격");
  }
 }
 void Land(){
  if(!Live||y>88||Range>StrikeRange||(foe-x)*face<0)return;
  // Freeze on the exact blade contact pose even when a slow frame crossed it.
  swing=.26f;
  bool critical=heavy&&state==State.Open;
  if(!critical&&bossBrace){
   Sound("sword_clash",.72f);FX("block",(x+foe)/2,.055f);return;
  }
  if(Captain&&backstep>0)return;
  bool vent=Captain&&Deep&&district==3&&slam&&state==State.Rest;
  float blow=(critical?counter:RoundToInt(damage*(Cleave?1.4f:thrust?1.25f:1f)))+(vent?24:0);
  StopCall();
  if(training==3&&Skill>=5&&combo==2&&!critical&&weapon>=0){
   blow*=1.35f;Sound("sword_clash",.44f);
  }
  bool broken=Arena&&Fracture==4&&state==State.Open;
  if(broken){blow*=1.5f;Fracture=0;}
  life-=Captain?Min(blow,MaxLife*(broken?.50f:critical?.40f:.26f)):blow;
  if(!critical)normalHits++;
  flinch=.2f;Sound("cutBody",.77f);if(weapon>=0)Sound(critical?"mace_hit":"sword_clash",critical?.59f:.22f);
  FX(broken?"shatter":weapon<0?"block":critical?"riposte":"cut",foe,critical?.092f:.041f);
  if(life<=0){waveDir=0;Rebound=charging=false;y=0;To(State.Down,.56f);Sound("collapse",.54f);follow=false;}
  else if(Arena&&!broken&&!critical&&Fracture==3){Pressure(1);}
  else if(Captain&&state!=State.Wind&&state!=State.Ambush){
   follow=false;guard=0;
   if(critical||state==State.Rest){Prepare();if(!charging){backstep=.24f;lunge=true;}}
   else To(State.Rest,.28f);
  }
  else if(state!=State.Wind&&state!=State.Ambush){foe+=face*11;To(State.Rest,.37f);}
  if(Arena&&!critical&&!broken&&Fracture<3)Pressure(1);
 }
 public void Tick(float d,Keys k){
  if(hp<=0||won)return;
  if(k.aid&&bleed)aidBuffer=.55f;
  // A second click near the end of a slow swing should survive hit stop.
  if(k.attack)buffer=swing>0&&Great(weapon)?.24f:.17f;
  if(freeze>0){freeze-=d;return;}
  link-=d;if(hit>0||step>0||swing<=0&&(k.block||k.low||k.evade||k.bag||k.search))link=0;
  time+=d;hit-=d;flinch-=d;guard-=d;lockout-=d;step-=d;stepCD-=d;delay-=d;buffer-=d;
  if(recovery>0){hp=Min(100,hp+Min(d,recovery)*4);recovery=Max(0,recovery-d);}
  if(bleed){
   hp-=Min(d,bleedLeft)*.6f;bleedLeft-=d;
   if(hp<=0){Lose("출혈");return;}
   if(bleedLeft<=0){bleed=false;heal=aidBuffer=0;if(usingItem?.id==15)Cancel();}
  }
  radioNotice=Max(0,radioNotice-d);
  if(outdoor){YardTick(d,k);return;}
  if(radioLeft>0){
   radioLeft=Max(0,radioLeft-d);
   if(radioLeft<=0){bell=true;radioSentAt=time;radioNotice=2.2f;Sound("salvoAlarm",.34f);}
  }
  if(AnnexInput(k))return;
  if(BackDoor&&k.search&&k.target==null&&!k.bag){BackOutside();return;}
  if(!Gate||k.dir<0)returning=false;
  if(RepairActive&&Live&&state!=State.Open&&state!=State.Rest&&life>0&&life<MaxLife)life=Min(MaxLife,life+d*4);
  Search(d,k);
  if(k.attack||k.block||k.evade||k.cancel||k.search||k.bag||!bleed){aidBuffer=heal=0;}
  if((aidBuffer>0||heal>0)&&gear.Find(15)!=null&&usingItem==null&&bleed&&hit<=0&&step<=0&&swing<=0){
   aidBuffer=0;
   heal+=d;if(heal>=Treatment){gear.TakeOne(gear.Find(15));heal=0;bleed=false;Sound("cloth",.6f);}
  }else {heal=0;aidBuffer-=d;}
  if(k.evade&&stepCD<=0&&energy>=DodgeCost&&hit<=0&&swing<=0){
   stepDir=k.dir!=0?k.dir:-face;step=.26f;stepCD=weapon==12?.48f:Great(weapon)?.82f:.69f;energy-=DodgeCost;delay=.54f;Sound("air",.39f);
  }
  bool free=hit<=0&&step<=0&&swing<=0&&heal==0&&usingItem==null;
    bool burst=k.run&&k.dir!=0&&!k.low&&free&&energy>2&&(!k.block||sprinting);
  exposed=burst?.115f:Max(0,exposed-d);
  if(burst)guard=0;
  if(k.press&&free&&exposed<=0&&lockout<=0&&energy>=10){parryAttempts++;energy-=10;delay=.65f;guard=Timing;lockout=.43f;Sound("cloth",.33f);}
  blocking=k.block&&weapon>=0&&free&&exposed<=0;
  int cost=SwingCost;
  if(buffer>0&&free&&guard<=0&&energy>=cost){
   energy-=cost;delay=.68f;
   heavy=state==State.Open&&Range<=Reach;
   linked=!heavy&&weapon>=0&&link>0;
   thrust=weapon==12&&stepCD>0&&!heavy;
   combo=linked&&!thrust?(combo+1)%4:0;
   rising=combo==1;
   link=SwingDuration+.33f;swing=.42f;buffer=0;blocking=false;
   if(weapon<0)Sound("air",.32f);else Sound(heavy?"cutHeavy":"sword_swing",heavy?.78f:.48f);
  }
  if(swing>0){var old=swing;swing-=d*.42f/SwingDuration;if(old>.26f&&swing<=.26f)Land();}
  MoveWave(d);if(hp<=0)return;
  bool sneak=active==null&&k.low&&free&&!blocking;
  bool sprint=burst&&!blocking&&swing<=0;sprinting=sprint;
  if(sprint){energy-=d*(Built(16)?10:15);delay=.36f;}
  else if(delay<=0)energy=Min(MaxEnergy,energy+d*((blocking?3:13)+RegenBonus));
  crouch=MoveTowards(crouch,sneak?1:0,d*6);
  brace=MoveTowards(brace,blocking||guard>0?1:0,d*14);
  run=MoveTowards(run,sprint?1:0,d*6);
  float oldX=x;
  float target=k.dir*(hit>0?0:heal>0||usingItem!=null?72:sneak?78:sprint?326:blocking?94:swing>0?76:182);
  float accel=target*velocity<0||target==0?2650:sprint?1840:1570;
  velocity=MoveTowards(velocity,target,accel*d);
  if(hit>0||active!=null||step>0)velocity=0;
  float v=step>0?stepDir*535:velocity;
  x=Clamp(x+v*d,55,state==State.Clear?Exit+50:C+348);
  if(Live&&state!=State.Patrol&&state!=State.Ambush&&Range<99&&step<=0)x=foe+(oldX<foe?-99:99);
  if(Arena){
   x=Clamp(x,C-510,C+348);
   foe=Clamp(foe,C-510,C+348);
   if(Fracture==4&&state!=State.Open)Fracture=0;
  }
  x=Clamp(x,55,sideRoom?viewWidth-55:Exit+50);if(x>=218)deployed=true;
  if(Live&&Range<360&&state!=State.Patrol&&!sprint)face=x<foe?1:-1;
  else if(Abs(v)>18&&step<=0)face=v>0?1:-1;
  float oldStride=stride;
  float travel=x-oldX;
  stride+=travel*face/Lerp(Lerp(137,184,run),94,crouch);
  pace=MoveTowards(pace,Abs(travel)>d*10&&step<=0?1:0,8*d);
  if(Floor(oldStride*2)!=Floor(stride*2)&&step<=0)Sound(Floor(stride*2)%2==0?"stepB":"steps_leaves",sneak?.065f:sprint?.37f:.21f);
  cam=sideRoom?0:Lerp(cam,Clamp(x-viewWidth*.390625f,0,2670-viewWidth),1-Exp(-7*d));
  hidden=sneak&&crouch>.74f&&Abs(x-C)<69&&(state==State.Patrol||state==State.Waiting);
  float last=foe;t-=d;
    bool west=!sideRoom&&x<=85&&WestOpen,east=(plant||returning)&&state==State.Clear&&x>=Exit-60;
  if((west||east)&&active==null&&usingItem==null){
   evac+=d;
   if(evac>=ExitSeconds){won=true;Bank();Sound("train_horn",.48f);return;}
  }else evac=0;
  switch(state){
   case State.Waiting:
    if(plant&&doorAlert>0){
     doorAlert=Max(0,doorAlert-d);
     if(x>=C-230){doorAlert=0;Trigger();break;}
    }
    // A noisy corpse search can draw one scavenger from the cleared side.
    if(!hunted&&Encounter<44&&active!=null&&active.body&&searchAge>.62f+Encounter*.041f){
     hunter=hunted=true;life=MaxLife;pattern=2;foe=Clamp(x+(Encounter%2==0&&x>555?-505:500),60,Exit);enemyFace=1;Announce();
     Sound("twig",.44f);To(State.Chase,0);break;
    }
    if(FirstDuel&&x<395)break;
    if(x>=C-(NextPattern==0?170:88)-(roll==0||Captain?0:Encounter%131-35)||active!=null&&!active.ground&&Abs(active.pos-C)<225&&Encounter<57&&searchAge>.65f+Encounter*.018f)Trigger();break;
   case State.Patrol:
    foe-=155*d;
    if(!hidden&&(Range<(district==0&&!plant&&Abs(x-C)<108?(sprint?295:sneak?67:135):sprint?254:sneak?94:174)*(Built(28)?.72f:1)||k.attack)){To(State.Chase,0);}
    else if(foe<C-172&&hidden)Advance(true);
    else if(t<=0)To(State.Chase,0);
    break;
   case State.Ambush:
    y=pattern==1?Sin(P*PI)*197:0;
    foe=Lerp(start,end,SmoothStep(0,1,P));
    if(t<=0){y=0;Sound("ground",.45f);if(Range<177)Prepare();else To(State.Chase,0);}break;
   case State.Chase:
    enemyFace=x<foe?-1:1;
    if(Range>131)foe=MoveTowards(foe,x,(Crusher?238:Skirmisher?368:Sentinel?345:Collaborator?282:district==3?236:district==4?375:302)*d);else Prepare();break;
   case State.Wind:
    if(backstep>0){
     foe=Clamp(foe-enemyFace*Min(d,backstep)*440,85,Exit-60);backstep-=d;
    }
    if(!lit&&t<=Timing){lit=true;Sound("chime",.68f);Sound("sword_swing",.27f);}
    if(t>(Crusher?.48f:Timing))enemyFace=x<foe?-1:1;
    if(lunge&&t<.21f&&Range>100)foe+=enemyFace*Min(Range-100,980*d);
    else if(!charging&&!slam&&t<.18f&&Range>100)foe+=enemyFace*d*188;
    if(t<=0)Strike();break;
   case State.Rest:case State.Open:
    if(t<=0){if(follow&&Range<180)Prepare(true);else To(State.Chase,0);}break;
   case State.Down:if(t<=0)Advance(false);break;
   case State.Clear:
    break;
  }
  float previous=enemyStride;
  enemyStride+=Abs(foe-last)/(state==State.Chase?195:145);
  WarnSearch(k.bag||active!=null);
  Approach(previous);
  enemyPace=MoveTowards(enemyPace,state==State.Chase||state==State.Patrol?1:0,d*10);
 }
}
