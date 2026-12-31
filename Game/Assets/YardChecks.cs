using UnityEngine;
using System.Collections;
using V=UnityEngine.Vector2;
using Z=Loadout.Zone;
public partial class Floodline {
 IEnumerator Retry69(bool capture){
  string key="qa.grid.retry."+System.Guid.NewGuid()+".";
  var prior=r;bool priorHome=home;
  Raid Fresh(){var a=new Raid(0);a.Load(true,key);return a;}
  r=Fresh();home=false;
  bool ok=r.IssueTutorialKit()&&r.Choose(0);r.BeginRaid();
  for(int i=0;i<2400&&r.hp>0;i++){
   r.Tick(1f/60,new Raid.Keys{dir=r.Live?0:1});
   if(capture&&i==60)yield return Shot(6900);
  }
  ok&=r.hp<=0;
  r=Fresh();home=true;
  if(capture)yield return Shot(6901);
  ok&=r.retryGuide&&r.injured&&r.Recover(true);
  r=Fresh();home=false;
  ok&=!r.IssueTutorialKit()&&r.weapon<0&&r.Choose(0)&&r.FirstDuel;
  r.BeginRaid();
  int reaction=0,opening=0;
  for(int i=0;i<1800&&!r.won&&r.hp>0;i++){
   var k=new Raid.Keys();
   if(r.index>0&&r.cash==0&&!r.Live){
    if(r.x>355)k.dir=-1;
    else if(r.x<308)k.dir=1;
    else if(r.active==null)k.search=true;
    else if(r.active.opened)k.pick=1;
   }else if(r.active!=null)k.cancel=true;
   else if(r.index>0)k.dir=-1;
   else if(!r.Live||r.Range>140)k.dir=1;
   if(r.state==Raid.State.Wind&&r.lit){
    if(++reaction==15){if(capture)yield return Shot(6902); k.press=true;}
   }else reaction=0;
   if(r.state==Raid.State.Open){if(++opening==15)k.attack=true;}else opening=0;
   r.Tick(1f/60,k);
  }
  Debug.Log($"RETRY69 setup={ok} parries={r.parries} hp={r.hp} victory={r.won} x={r.x} state={r.state}");
  ok&=r.parries==3&&r.won&&!Fresh().retryGuide;
  Debug.Log("CHECK retry-learning "+(ok?"PASS":"FAIL"));
  Raid.EraseTest(key);r=prior;home=priorHome;
 }
 IEnumerator YardChecks(){
  Study70();
  yield return Retry69(false);
  foreach(int hz in new[]{30,60,120}){
   for(int m=0;m<7;m++){
    var run=new Raid(1);run.EnterYard();run.entry=0;run.watchers=System.Array.Empty<Raid.Watch>();
    int id=Arsenal.Gun(m),cap=Raid.CapacityFor(id);
    run.gear.Receive(id,false,Z.Rifle);
    int first=-1,empty=-1,back=-1;
    for(int f=0;f<hz*12;f++){
     run.Tick(1f/hz,new Raid.Keys{attack=true,cursor=run.foot+V.right*200});
     if(first<0&&run.rounds==1)first=f;
     if(empty<0&&run.rounds==cap)empty=f;
     if(run.rounds>cap){back=f;break;}
    }
    float burst=(empty-first)/(float)hz,wait=(back-empty)/(float)hz;
    Debug.Log($"BURST69 hz={hz} gun={m} burst={burst:F3} wait={wait:F3}");
    Debug.Log($"CHECK cadence-{hz}-{m} "+(first>=0&&empty>=first&&back>empty&&Mathf.Abs(burst-(cap-1)*run.ShotCycle(id))<1.1f/hz&&Mathf.Abs(wait-new[]{1.45f,2.05f,1.12f,2.65f,1.74f,.64f,1.92f}[m])<1.1f/hz?"PASS":"FAIL"));
   }
  }
  string prefix="qa.grid."+System.Guid.NewGuid()+".";
  void Assert(string name,bool ok)=>Debug.Log("CHECK yard-"+name+(ok?" PASS":" FAIL"));
  {
   var field=new Raid(0);field.EnterYard();field.entry=0;field.foot=new Vector2(190,450);
   var shooter=new Raid.Watch(360,450){warn=.01f,line=field.foot,volley=2};
   field.watchers=new[]{shooter};
   field.Tick(1f/60,default);
   Assert("enemy-reload",shooter.refill>1&&shooter.volley==0);
   for(int f=0;f<65;f++)field.Tick(1f/60,default);
   Assert("enemy-cover",shooter.refill>0&&shooter.warn<=0&&shooter.pos!=new Vector2(360,450));
   for(int m=0;m<7;m++){
    int id=Arsenal.Salvaged(m),plain=Arsenal.Gun(m);
    Assert("trait-"+m,Arsenal.Trait(id)!=""&&Arsenal.Trait(plain)==""&&
     (field.ShotKick(id)<field.ShotKick(plain)||field.ShotCycle(id)<field.ShotCycle(plain)||
      field.ShotRange(id)>field.ShotRange(plain)||field.ShotSpread(id,false,true)<field.ShotSpread(plain,false,true)));
   }
   var a=new Raid(0){xp=25,plant=true,index=2,state=Raid.State.Chase,x=1200,foe=1900,life=150};
   a.gear.Receive(12,false,Loadout.Zone.Weapon);
   a.gear.Receive(Arsenal.Gun(1),false,Loadout.Zone.Rifle);
   float baseReload=a.ReloadTime,cone=a.ShotSpread(a.GunId,true,true);
   int cost=a.SwingCost;a.training=1;a.Tick(1f/60,default);
   Assert("arena-limit",a.Arena&&a.x>=a.C-510&&a.SwingCost==cost-2);
   a.training=2;
   Assert("training-specialize",a.SwingCost==cost&&a.ReloadTime<baseReload&&a.ShotSpread(a.GunId,true,true)<cone);
   a.training=1;a.energy=50;
   for(int n=0;n<2;n++){
    a.state=Raid.State.Wind;a.t=.001f;a.guard=.2f;a.foe=a.x+90;a.enemyFace=-1;a.freeze=0;
    a.Tick(1f/60,default);
   }
   Assert("boss-break",a.Fracture==4&&a.state==Raid.State.Open&&a.energy>=66&&a.t>1.5f);
   a.t=.001f;a.freeze=0;a.Tick(1f/60,default);a.Tick(1f/60,default);
   Assert("boss-recover",a.Fracture==0);
   a.training=2;a.xp=5;
   Assert("training-locked",a.ReloadTime==baseReload&&a.ShotSpread(a.GunId,true,true)==cone);
  }
  void Steps(int n,Raid.Keys k=default){for(int i=0;i<n;i++)r.Tick(1f/60,k);}
  void Reload(){r=new Raid(2);r.Load(true,prefix);}
  {
   var victim=new Raid(2){x=450,hp=.001f,bleed=true,bleedLeft=2};
   victim.Tick(.016f,default);
   Assert("loss-cause",victim.hp<=0&&victim.DefeatReport=="출혈");
   bool safeSwap=true;
   for(int model=0;model<6;model++)for(int slot=0;slot<3;slot++){
    var test=new Raid(2){deployed=true};
    var kit=test.gear;
    int gun=Arsenal.Salvaged(model),part=Arsenal.SocketPart(gun,slot,1);
    test.stash[part]=1;
    safeSwap&=kit.Receive(gun,false,Z.Rifle)&&!test.FitPart(slot,1)&&kit.Add(part)&&test.FitPart(slot,1)&&kit.Add(part+1);
    for(int i=0;i<64&&kit.Add(6);i++){}
    int before=test.cash;
    safeSwap&=!test.FitPart(slot,0)&&test.FitPart(slot,2)&&kit.Valid()&&kit.Count(part)==1&&kit.Count(part+1)==0&&test.cash==before&&test.stash[part]==1&&Arsenal.Elite(test.GunId);
   }
   Assert("field-full-swap",safeSwap);
  }
  {
   string trainingKey=prefix+"intro.";
   var first=new Raid(2);first.Load(true,trainingKey);
   Assert("kit-start",first.IssueTutorialKit()&&first.weapon==12&&first.gear.Count(15)==2&&first.gear.Count(Arsenal.Serum)==1&&first.cash==0);
   var again=new Raid(2);again.Load(true,trainingKey);
   Assert("kit-once",!again.IssueTutorialKit()&&again.weapon==12&&again.gear.Count(15)==2);
   again.BeginRaid();again.hp=44;again.bleed=true;again.bleedLeft=8;
   bool guide=again.TutorialAid==15;
   again.Tick(.016f,new Raid.Keys{aid=true});
   for(int i=0;i<145;i++)again.Tick(.016f,default);
   Assert("kit-bandage",guide&&!again.bleed&&again.gear.Count(15)==1&&again.TutorialAid==Arsenal.Serum);
   bool started=again.Use(again.gear.Find(Arsenal.Serum));
   for(int i=0;i<180;i++)again.Tick(.016f,default);
   Assert("kit-heal",started&&again.hp>44&&again.TutorialAid<0&&again.gear.Count(Arsenal.Serum)==0);
   var next=new Raid(2);next.Load(true,trainingKey);
   Assert("kit-spent",!next.IssueTutorialKit()&&next.gear.items.Count==0);
   next.ResetProgress();var fresh=new Raid(2);fresh.Load(true,trainingKey);
   Assert("kit-reset",fresh.IssueTutorialKit()&&fresh.weapon==12&&fresh.gear.Count(15)==2);
   Raid.EraseTest(trainingKey);
  }
  // React to the visible glint, never to the attack countdown. Start from an empty save.
  foreach(int latency in new[]{12,21,30}){
   int escaped=0,parried=0,looted=0,alive=0,hurt=0;
   for(int seed=0;seed<18;seed++){
    string key=prefix+"novice.";
    Raid.EraseTest(key);
    var trial=new Raid(seed*31);trial.Load(true,key);
    if(!trial.IssueTutorialKit()||!trial.Choose(0))throw new System.Exception("First run setup");
    trial.BeginRaid();
    int reaction=0,open=0;
    for(int frame=0;frame<1500&&!trial.won&&trial.hp>0;frame++){
     var input=new Raid.Keys();
     if(trial.cash==0&&!trial.Live&&trial.x>355)input.dir=-1;
     else if(trial.cash==0&&trial.x<308&&!trial.Live)input.dir=1;
     else if(trial.index>0&&trial.cash>0)input.dir=-1;
     else if(trial.Live){
      if(trial.Range>140)input.dir=1;
      if(trial.state==Raid.State.Wind&&trial.lit){if(++reaction==latency)input.press=true;}
      else reaction=0;
      if(trial.state==Raid.State.Open){if(++open==latency)input.attack=true;}
      else open=0;
     }else if(trial.active==null&&trial.cash==0)input.search=true;
     else if(trial.active!=null&&trial.cash==0){if(trial.active.opened)input.pick=1;}
     else if(trial.active!=null)input.cancel=true;
     else if(trial.index==0)input.dir=1;
     trial.Tick(1f/60,input);
    }

    if(trial.hp>0)alive++;if(trial.hp<100)hurt++;if(trial.parries>0)parried++;
    if(trial.cash>0)looted++;if(trial.won&&trial.total>0)escaped++;
    Raid.EraseTest(key);
   }
   Assert("novice-"+latency,parried==18&&escaped==18&&hurt==0);
   Debug.Log($"NOVICE reaction={latency} loot={looted} parry={parried} hurt={hurt} alive={alive} extract={escaped}/18");
  }
  // Miss the first attack, read the prompt, then press aid once, 0.8 seconds after impact.
  for(int variant=0;variant<3;variant++){
   var hurtRun=new Raid(0){tutorialRun=true,deployed=true,pattern=variant,state=Raid.State.Chase,x=470,foe=593};
   hurtRun.gear.Receive(12,true,Z.Weapon);hurtRun.gear.Add(15,true);
   for(int f=0;f<120&&!hurtRun.bleed;f++)hurtRun.Tick(1f/60,default);
   bool advised=hurtRun.TutorialAid==15;
   for(int f=0;f<182;f++)hurtRun.Tick(1f/60,new Raid.Keys{aid=f==48});
   Assert("first-aid-"+variant,advised&&!hurtRun.bleed&&hurtRun.hp>58&&hurtRun.gear.Count(15)==0);
   hurtRun.index=1;
   Assert("lesson-end-"+variant,!hurtRun.FirstDuel&&hurtRun.Timing==Raid.Window);
  }
  for(int mode=0;mode<2;mode++){
   var call=new Raid(0,true){district=1,index=2,x=1800,foe=1910,state=Raid.State.Wind,t=.01f,span=.8f};
   call.Tick(.016f,default);
   Assert("call-start-"+mode,call.radioLeft>0&&!call.bell);
   for(int f=0;f<121;f++)call.Tick(1f/60,new Raid.Keys{attack=mode==1&&f==32});
   bool received=mode==0;
   bool timing=received?call.radioSentAt>=1.8f&&call.radioSentAt<1.86f:call.radioSentAt<0;
   call.EnterYard();
   Assert("call-end-"+mode,timing&&call.radioStopped!=received&&call.bell==received&&call.watchers.Length==(received?9:8)&&call.radioNotice>0);
  }
  void ReviewPatrol(){
   ResetRun();r.EnterYard();r.watchers=System.Array.Empty<Raid.Watch>();r.energy=100;
   Steps(1,new Raid.Keys{evade=true,dir=1});Steps(36);
   Assert("dash-recovery-delay",Mathf.Approximately(r.energy,80));
   Steps(6);Assert("dash-resume",r.energy>80&&r.energy<81);
   for(int test=0;test<5;test++){
    ResetRun();r.EnterYard();r.watchers=System.Array.Empty<Raid.Watch>();r.foot=new V(215,461);
    int passes=0;float pan=0;
    r.cue=(id,v)=>{if(id=="NearMiss"){pan=r.enemyPan;passes++;}};
    V dir=test==3?V.left:V.right;
    V projectileStart=r.foot-dir*90+V.up*(test==1?0:test==2?87:40);
    r.shots.Add(new Raid.Shot(projectileStart,dir,1,20,300,true));
    if(test==4)r.shots.Add(new Raid.Shot(projectileStart,dir,1,20,300,true));
    Steps(16);
    Assert("flyby-"+test,clips.ContainsKey("NearMiss")&&(test==1?r.hp<100&&passes==0:
     r.hp==100&&(test==2?passes==0:passes==1&&pan*dir.x>0)));
   }
   ResetRun();r.EnterYard();r.watchers=new[]{new Raid.Watch(285,460){drone=true}};
   r.shots.Add(new Raid.Shot(r.foot,V.right,1,20,400));
   Steps(10);
   Assert("machine-hit",r.contacts.Count==1&&r.contacts[0].kind==Raid.SurfaceKind.Metal&&r.watchers[0].hp<92);
   Assert("surface-audio",clips.ContainsKey("StoneChip")&&clips.ContainsKey("TimberChip")&&r.SurfaceAt(0)==Raid.SurfaceKind.Stone&&r.SurfaceAt(1)==Raid.SurfaceKind.Metal);
   // Simulate the first encounter without rendering or touching user saves.
   for(int zone=0;zone<6;zone++){
    var openings=new System.Collections.Generic.HashSet<V>();
    int exposed=0,evaded=0, stationary=0, contacts=0;
    bool safe=true;
    for(int seed=0;seed<100;seed++){
     var probe=new Raid(seed*6){district=zone};probe.EnterYard();
     openings.Add(probe.watchers[0].pos);
     foreach(var e in probe.watchers)safe&=probe.ClearSpot(e.pos)&&V.Distance(probe.foot,e.pos)>350;
     if(seed%10!=0)continue;
     for(int mode=0;mode<2;mode++){
      var run=new Raid(seed*6){district=zone};run.EnterYard();
      bool engaged=false;
      for(int frame=0;frame<540&&run.hp>0;frame++){
       float lane=zone==5?494:zone==1?496:465;
       if(run.foot.x>=646&&run.foot.x<965)lane=zone==5?492:554;
       float dy=lane-run.foot.y;
       var k=new Raid.Keys{dir=engaged?0:1,vertical=engaged?mode:Mathf.Abs(dy)<5?0:Mathf.Sign(dy),run=true};
       run.Tick(1f/60,k);
       if(!engaged&&run.shots.Count>0){engaged=true;contacts++;}
      }
      if(mode==0){if(run.hp<100)exposed++;if(run.hp<=0)stationary++;}
      else if(run.hp<100)evaded++;
     }
    }
    Debug.Log($"REVIEW sector={zone+1} openings={openings.Count} contacts={contacts}/20 idleHits={exposed}/10 idleDeaths={stationary}/10 southHits={evaded}/10");
    Assert("placements-"+zone,safe&&openings.Count>=80&&contacts>0);
   }
  }
  ReviewPatrol();
  ResetRun();Reload();
  for(int z=0;z<6;z++){
   ResetRun();home=false;r.district=z;r.state=Raid.State.Clear;r.index=3;r.x=Raid.AnnexX;
   var use=new Raid.Keys{search=true};Steps(1,use);
   bool entered=r.sideRoom&&r.Live;
   if(show)yield return Shot(1940+z);
   r.state=Raid.State.Down;r.t=0;Steps(2);
   r.x=r.safeX;Steps(1,use);
   bool locked=r.guardDown&&!r.unsealed;
   r.gear.Receive(r.accessKey,false);Steps(1,use);
   Assert("rare-safe-"+z,r.strongbox!=null&&System.Array.IndexOf(r.strongbox.items,Arsenal.VaultStart+z)>=0);
   bool spent=r.unsealed&&r.gear.Count(r.accessKey)==0&&r.active==r.strongbox;
   r.Cancel();r.x=145;Steps(1,use);bool back=!r.sideRoom&&r.AnnexNear;
   Steps(1,use);
   Debug.Log($"annex test {z} {entered} {locked} {spent} {back} {r.sideRoom}");
   Assert("annex-"+z,entered&&locked&&spent&&back&&r.sideRoom&&r.caches.Contains(r.strongbox)&&r.guardDown);
  }
  ResetRun();Reload();
  for(int z=0;z<6;z++){
   r.district=z;StartArrival();bool first=actTime==0;
   Assert("episode-audio-"+z,Mathf.Abs(clips["EpisodeVoice"+z].length-(z==0?90:40))<.1f);
   if(show){
    PlayEpisode();
    float deadline=Time.realtimeSinceStartup+5;
    while((!movie.isPlaying||movie.texture==null||movie.frame<3)&&Time.realtimeSinceStartup<deadline)yield return null;
    Assert("episode-decoder-"+z,movie.texture!=null&&movie.frame>=3);
    movie.Stop();
   }
   Assert("battle-score-"+z,clips["Battle"+z].length>55);
   if(z==0){
    Assert("first-story",prologue&&clips["Overture"].length>59);
    if(show){actTime=13;yield return Shot(1920);}
   }
   if(show){
    actTime=1.3f;yield return Shot(1900+z);
    actTime=z==0?43:8;yield return Shot(1910+z);
   }
   AdvanceArrival(z==0?90:40,z%2==1);
   if(z==0)Assert("story-end",!prologue&&actTime<0);
   Reload();r.district=z;StartArrival();
   Assert("intro-"+z,first&&actTime<0&&!r.FirstArrival);
  }
  Reload();r.district=1;r.plant=true;r.index=0;
  Assert("collector",r.Collaborator&&!r.Sentinel);
  r.district=5;Assert("sentinel",r.Sentinel&&!r.Collaborator);
  r.index=2;Assert("core-form",!r.Sentinel&&r.CoreBoss&&r.MaxLife==660);
  r.district=1;r.plant=true;r.index=2;r.state=Raid.State.Down;r.t=0;Steps(1);
  Reload();Assert("traitor-memory",r.TraitorDown&&clips["Bypass49"].length==40);
  for(int z=4;z<=5;z++){
   ResetRun();r.district=z;r.plant=true;r.index=2;r.state=Raid.State.Down;r.t=0;Steps(1);
   Assert("victory-gate-"+z,r.victoryPending==(z==5));
  }
  travelMode=0;StartEnding();Assert("ending-start",ending&&!r.victoryPending&&clips["EpisodeVoice6"].length==60&&clips["Coda50"].length==120);
  AdvanceArrival(60,false);Assert("credits",ending);AdvanceArrival(60,false);Assert("ending-end",!ending&&actTime<0);
  Reload();r.ResetProgress();Reload();Assert("intro-reset",r.FirstArrival&&!r.TraitorDown);
  for(int step=0;step<=4;step++){
   if(step>0)PlayerPrefs.SetInt(prefix+"facility."+new[]{10,17,22,32}[step-1],-1);
   Reload();int bonus=new[]{0,15,25,45,60}[step];
   var body=new Raid.Cache(5,true,1,2);
   bool ok=r.SearchBonus==bonus&&Mathf.Abs(r.SearchSeconds(body)-1.65f*(100-bonus)/100)<.001f;
   r.EnterYard();r.entry=0;
   Steps(1,new Raid.Keys{search=true,target=r.caches[0]});
   Assert("search-bonus-"+step,ok&&Mathf.Abs(r.wait-1.1f*(100-bonus)/100)<.001f);
  }
  foreach(int n in new[]{4,5,23})PlayerPrefs.SetInt(prefix+"facility."+n,-1);
  Reload();r.bleed=true;r.bleedLeft=r.BleedDuration;float initialHp=r.hp;
  Steps(605);Assert("care-duration",!r.bleed&&Mathf.Abs(initialHp-r.hp-6)<.05f&&r.Treatment==1.5f&&r.Healing==4);
  Raid.EraseTest(prefix);
  for(int zone=0;zone<6;zone++){
   ResetRun();r.district=zone;r.EnterYard();r.entry=0;
   bool clear=Raid.extent*Raid.YardZoom>4*1280;
   foreach(var e in r.watchers){clear&=r.ClearSpot(e.pos);e.hp=0;}
   foreach(var spot in r.sites.Values)clear&=r.ClearSpot(spot);
   // Walk from spawn to the far door without teleporting. Bypass the two cross-lane barricades.
   for(int frame=0;frame<2600&&r.outdoor;frame++){
    float x=r.foot.x;
    float lane=x<646?465:x<965?554:x<1850?(zone==5?442:562):x<2600?489:x<3040?583:x<4560?510:x<5100?536:510;
    if(zone==1&&x<640)lane=496;
    if((zone==3||zone==1)&&x>1050&&x<1450)lane=581;
    if(zone==5&&x<965)lane=492;
    if(show&&zone==2&&frame==1000)yield return Shot(1872);
    float dy=lane-r.foot.y;
    Steps(1,new Raid.Keys{dir=1,vertical=Mathf.Abs(dy)<5?0:dy>0?1:-1});
   }
   Assert("traverse-"+zone,clear&&r.plant);
   if(!r.plant)Debug.Log("Stopped at "+r.foot);
  }
  for(int level=0;level<5;level++){
   ResetRun();r.EnterYard();r.entry=0;
   var man=r.watchers[0];man.pos=man.anchor=new V(294,477);man.cool=10;man.hp=80;
   float height=level==0?94:level==1?23:level==2?4:level==3?-15:69;
   r.shots.Add(new Raid.Shot(man.pos+V.up*(Raid.SightHeight-height)-V.right*105,V.right,1,22,260));
   Steps(9);Assert("limb-"+level,man.hp==(level==3?80:level==0?36:58)&&(r.headFlash>0)==(level==0));
  }
  for(int test=0;test<2;test++){
   ResetRun();r.EnterYard();r.entry=0;
   var dummy=r.watchers[0];dummy.pos=r.foot+V.right*160+V.up*(test==0?0:110);dummy.cool=10;dummy.hp=80;
   Steps(1,new Raid.Keys{attack=true,cursor=r.foot+V.right*160-V.up*Raid.SightHeight});
   dummy.pos=r.foot+V.right*160+V.up*(test==0?110:0);
   Steps(19);Assert("moving-target-"+test,test==0?dummy.hp==80:dummy.hp<80);
  }
  ResetRun();bool beds=EnvironmentClip=="forest_dawn";
  for(int z=1;z<6;z++){r.district=z;beds&=EnvironmentClip!="forest_dawn"&&clips.ContainsKey(EnvironmentClip);}
  Assert("ambience",beds);
  var oldRoom=room;var oldHome=home;home=true;
  var interiors=new System.Collections.Generic.HashSet<string>();
  for(room=0;room<6;room++)beds&=interiors.Add(EnvironmentClip)&&clips.ContainsKey(EnvironmentClip);
  room=oldRoom;home=oldHome;
  Assert("interiors",beds&&clips.ContainsKey("SkyWind")&&clips.ContainsKey("SalvoBoom"));
  if(show){
   r.plant=true;yield return Shot(1870);r.plant=false;r.EnterYard();
   r.entry=0;r.foot=new V(950,550);r.strike=r.foot+V.right*180;r.blast=.27f;
   r.contacts.Add((r.foot-V.right*160,Raid.SurfaceKind.Stone,.09f));yield return Shot(1871);
  }
  for(int mode=0;mode<3;mode++){
   ResetRun();r.BeginRaid();r.EnterYard();r.entry=0;r.foot=Raid.plantDoor-V.right*34;
   var guard=r.watchers[0];guard.pos=r.foot-V.right*120;guard.alert=mode==0?0:3;r.signalOff=mode==2;
   Steps(1,new Raid.Keys{dir=1});
   bool carried=r.plant&&(r.doorAlert>0)==(mode==1);
   Steps(370);Assert("threshold-"+mode,carried&&r.doorAlert==0);
  }
  ResetRun();PlayerPrefs.SetInt(prefix+"generator",1);
  for(int i=2;i<=36;i++)PlayerPrefs.SetInt(prefix+"facility."+i,-1);
  Reload();home=true;
  for(int g=0;g<6;g++){
   EnterRoom(g);bool good=r.WingCount(g)==6&&DoorAt(Door(g).center)==g&&DoorAt(r.yard[g]-V.up*60)!=g;
   WalkRoom(.004f,V.zero,PlazaExit.center,true,false,false);good&=room<0;
   EnterRoom(g);WalkRoom(.004f,V.zero,V.zero,false,true,false);good&=room<0;
   EnterRoom(g);for(int j=0;j<120&&room>=0;j++)WalkRoom(1f/240,V.up,V.zero,false,false,false);
   good&=room<0;EnterRoom(g);
   if(show)yield return Shot(1860+g);
   for(int n=1;n<=36;n++)if(Raid.Wing(n)==g){
    for(int j=0;j<330&&!inventory;j++)WalkRoom(.016f,V.zero,Machine(n)-new V(0,80),j==0,false,false);
    good&=inventory&&planning&&planId==n&&planZone==(n-1)/6;OpenBag(false);
   }
   for(int j=0;j<330&&room>=0;j++)WalkRoom(.016f,V.zero,new V(640,660),j==0,false,false);
   Assert("room-"+g,good&&room<0);
  }
  if(show)yield return Shot(1884);
  Raid.EraseTest(prefix);
  ResetRun();r=new Raid(2);
  foreach(int armor in new[]{9,10,23,24,25})for(int head=54;head<=58;head++){
   r.gear.items.Clear();
   bool fit=r.gear.Receive(armor,false,Z.Armor)&&r.gear.Receive(head,false,Z.Head);
   Assert("suit-"+armor+"-"+head,fit&&SuitStyle>0&&HelmStyle==head-53&&r.gear.Valid());
  }
  if(show){
   suitSheet=true;yield return Shot(1840);suitSheet=false;
   r.gear.At(Z.Armor).id=24;OpenBag(true);mouse=EquipRect(Z.Head).center;yield return Shot(1841);OpenBag(false);
   r.BeginRaid();OpenBag(true);yield return Shot(1843);OpenBag(false);
   r.EnterYard();r.entry=0;yield return Shot(1842);
  }
  ResetRun();
  PlayerPrefs.SetInt(prefix+"generator",1);
  foreach(int n in new[]{3,8,14,15,20})PlayerPrefs.SetInt(prefix+"facility."+n,-1);
  Reload();r.coins=3;r.xp=10;
  Assert("capacity",r.Mining&&r.Capacity==2&&!r.Configure(20,1));
  Assert("reroute",r.Configure(15,0)&&r.Configure(20,2)&&!r.Configure(15,0));
  r.stash[63]=2;r.total+=Loadout.Book[63].price*2;
  float scatter=r.ShotSpread(70,false,true);
  Assert("refine",r.Refine(63)&&r.stash[63]==0&&r.Tier(63)==2&&!r.Refine(63));
  Reload();Assert("refine-save",r.Tier(63)==2&&r.ShotSpread(70,false,true)<scatter);
  var lens=new Raid(0);lens.EnterYard();lens.foot=new V(2600,550);
  lens.gear.Receive(Arsenal.Gun(1,0,2),false,Z.Rifle);
  var pointer=new V(1140,360);
  for(int f=0;f<20;f++)lens.Tick(1f/60,new Raid.Keys{block=true,cursor=lens.YardWorld(pointer)});
  Assert("scope",lens.ViewZoom>1.8f&&lens.YardWorld(pointer).x-lens.foot.x>900&&V.Distance(lens.YardScreen(lens.YardWorld(pointer)),pointer)<.1f);
  for(int f=0;f<15;f++)lens.Tick(1f/60,default);
  Assert("scope-release",lens.ViewZoom==Raid.YardZoom);
  int trophy=Arsenal.VaultStart+1;
  int balance=r.tokens;
  r.stash[trophy]=1;r.total+=Loadout.Book[trophy].price;
  Assert("rare-sell",r.Sell(trophy)&&r.tokens==balance+1&&!r.Sell(trophy));
  Assert("advanced-lock",!r.Configure(14,3)&&!r.Configure(14,4));
  r.xp=25;
  Assert("advanced-choose",r.Configure(14,3)&&r.training==3&&r.Configure(14,4)&&r.training==4);
  Reload();Assert("advanced-save",r.training==4&&r.Skill==5);
  r.xp=10;
  Assert("specialize",r.Configure(14,2)&&r.RangedPower==12);
  r.minerOff=false;Assert("power-cap",!r.Mining&&r.DrawPower<=r.Capacity&&!r.Configure(15,0));r.minerOff=true;
  int money=r.dollars;
  Assert("cash",r.Configure(15,1)&&r.dollars==money+270&&!r.Configure(15,1));
  Reload();Assert("persist",r.implant==2&&r.training==2&&r.minerOff&&r.coins==0&&r.dollars==money+270);
  r.gear.Receive(26,false,Z.Weapon);r.stash[16]=1;r.stash[0]=1;r.total+=120;
  int power=r.damage;Assert("edge",r.FitBlade(1)&&r.damage==power+7&&r.stash[16]==0);
  Reload();Assert("grip",r.weapon==26&&r.BladePart==1&&r.FitBlade(2)&&r.damage==power-2&&r.stash[16]==1);
  Assert("blade-stats",r.BladeStats(r.gear.Worn(Z.Weapon))=="무기 공격 46 → 44    ·    회피 기력 24 → 19    ·    최종 공격 "+r.damage);
  Assert("remove",r.FitBlade(0)&&r.stash[0]==1&&r.damage==power);
  Assert("restore",r.Configure(20,0)&&r.Configure(15,0)&&r.Mining);
  Raid.EraseTest(prefix);
  ResetRun();Reload();r.BeginRaid();r.state=Raid.State.Clear;r.index=3;r.x=2490;r.inspected=true;
  Steps(65,new Raid.Keys{enter=true,run=true});Assert("no-hold",r.Gate&&!r.won&&!r.plant&&!r.outdoor&&r.evac==0);r.ChooseRoad(1);Assert("entry",r.outdoor&&!r.plant&&!r.won);
  if(!r.outdoor){Raid.EraseTest(prefix);yield break;}
  Steps(40);
  for(int m=0;m<Arsenal.Models;m++){
   int id=Arsenal.Gun(m);Assert("model-"+m,Loadout.Book[id].slot==Z.Rifle&&Arsenal.Cycle(id)>0&&Arsenal.Damage(id)>0&&Arsenal.Range(id)>0&&Arsenal.Mobility(id)>0);
  }
  var spawn=r.foot;
  Assert("camera-left",r.YardCam.x==8&&r.YardScreen(spawn).x<220);
  r.foot=new V(2950,520);
  Assert("center",V.Distance(r.YardScreen(r.foot-V.up*Raid.SightHeight),new V(640,360))<.001f);
  Assert("building",!r.ClearSpot(new V(410,200))&&r.RayStop(new V(200,210),V.right,550) is >=75 and <315);
  var pickup=r.sites[r.caches[0]];
  r.foot=Raid.plantDoor;
  Assert("camera-right",r.YardCam.x+1280/Raid.YardZoom<Raid.extent&&r.YardScreen(r.foot).x>1100);
  r.foot=spawn;
  Assert("zoom-pick",r.YardCache(r.YardWorld(r.YardScreen(pickup)),1)==r.caches[0]);
  if(show){
   yield return Shot(1700);
   float hp=r.hp,energy=r.energy;r.hp=23;r.energy=42;yield return Shot(1710);r.hp=hp;r.energy=energy;
  }
  Steps(1,new Raid.Keys{search=true});Steps(76,new Raid.Keys{bag=true});
  Assert("pickup",r.Pick(0)&&r.GunId==67&&r.Pick(1)&&r.gear.Count(63)==1);r.Cancel();
  OpenBag(true);
  Interact(StationTab.center,true,false,false,false);Interact(PlanTab.center,true,false,false,false);
  Assert("field-bag",!BaseMenu&&!Wide&&!depot&&!planning&&chosenBank<0);
  Interact(RefitButton.center,true,false,false,false);
  int fieldCash=r.cash;
  r.hit=.04f;
  bool pausedByMod=MenuInput();
  if(!pausedByMod)Steps(4,new Raid.Keys{bag=true});
  Assert("field-refit-clock",!pausedByMod&&r.hit<=0&&modGun==67);
  Assert("field-refit-open",modGun==67&&modItem==r.gear.At(Z.Rifle)&&!r.AtCamp);
  mouse=Supply(2).center;ModInput(true,false);mouse=Socket(1).center;ModInput(false,true);
  Assert("field-refit-fit",r.GunId==70&&r.gear.Count(63)==0&&r.cash==fieldCash);
  ModInput(true,false);
  Assert("field-refit-return",r.GunId==67&&r.gear.Count(63)==1&&r.cash==fieldCash);
  modGun=-1;
  var opticPoint=ItemRect(r.gear.Find(63)).center;
  Interact(opticPoint,true,false,false,false);
  Interact(EquipRect(Z.Rifle).center,false,false,true,false);
  Assert("field-direct",r.GunId==70&&r.gear.Count(63)==0&&r.cash==fieldCash);
  if(show)yield return Shot(1701);
  OpenBag(false);
  if(show){
   var before=r.foot;var look=r.aim;
   r.foot=new V(459,453);r.aim=V.right;
   yield return Shot(1711);r.foot=before;r.aim=look;
  }
  Assert("edge-clear",r.RayStop(new V(300,320),V.right,390)==390);
  float contact=r.RayStop(new V(300,353),V.right,390);
  Assert("wall",contact is >=40 and <166&&!r.ClearSpot(new V(385,330))&&r.SolidPixel(0,new V(300+contact,353-Raid.SightHeight)));
  var enemy=r.watchers[0];V start=r.foot;
  for(int i=0;i<150&&enemy.hp>0;i++){
   Steps(1,new Raid.Keys{dir=1,vertical=i<28?-1:0,cursor=enemy.pos-V.up*Raid.SightHeight,block=true,attack=true});
   if(i==2&&show)yield return Shot(1702);
  }
  if(show){var at=r.foot;var look=r.aim;r.foot=new V(465,455);r.aim=new V(.67f,-.74f);r.shine=0;yield return Shot(1705);r.foot=at;r.aim=look;}
  Assert("strafe",r.rounds>=2&&enemy.hp<=0&&V.Distance(r.foot,start)>30);
  for(int i=0;i<300&&V.Distance(r.foot,Raid.boat)>35;i++){
   var d=(Raid.boat-r.foot).normalized;Steps(1,new Raid.Keys{dir=d.x,vertical=d.y});
  }
  Steps(136,new Raid.Keys{enter=true});
  Debug.Log($"boat hp={r.hp} loc={r.foot} confirm={r.confirm} won={r.won} hit={r.hit}");
  Assert("extract",r.won&&r.stash[70]==1&&r.stash[63]==0&&r.tokens==3);
  Reload();home=true;
  Assert("withdraw",r.Withdraw(70,Z.Rifle)&&r.FitPart(1,0)&&r.stash[63]==1&&r.FitPart(1,1)&&r.GunId==70&&r.stash[63]==0);
  int t=r.tokens;
  Assert("reject",!r.Make(4)&&r.tokens==t&&!r.FitPart(0,1));
  r.powered=true;r.tokens=16;r.stash[0]=4;r.stash[6]=3;r.stash[16]=2;
  r.total=r.stash[0]*45+r.stash[6]*25+150;
  Assert("facility",r.Invest(3)&&!r.Invest(3));
  r.dollars=400;Assert("workshop",r.Install(3,Raid.Layout[2]));
  Assert("craft",r.Make(4)&&r.Make(6)&&r.stash[65]==1&&r.stash[67]==1&&r.FitPart(2,1)&&r.GunId==79);
  bool wasHome=home;home=true;OpenBag(true);
  Interact(RefitButton.center,true,false,false,false);
  Assert("refit-button",modGun==79&&modItem==r.gear.At(Z.Rifle)&&art["Fittings"].width==2048);
  OpenBag(false);home=wasHome;
  r.stash[67]++;r.stash[62]++;
  OpenMod(67,null);mouse=Supply(1).center;ModInput(true,false);mouse=Socket(1).center;ModInput(false,true);
  Assert("wrong-slot",modGun==67&&r.stash[62]==1);
  mouse=Supply(1).center;ModInput(true,false);mouse=Socket(0).center;ModInput(false,true);
  Assert("drop",modGun==69&&r.stash[67]==1&&r.stash[69]==1&&r.stash[62]==0&&r.GunId==79);
  ModInput(true,false);Assert("detach",modGun==67&&r.stash[67]==2&&r.stash[62]==1);
  modGun=-1;r.stash[67]--;r.stash[62]--;r.SaveHome();
  if(show){Visit(1);benchOpen=true;recipe=4;yield return Shot(1703);OpenMod(r.GunId,r.gear.At(Z.Rifle));mouse=Supply(0).center;yield return Shot(1706);modGun=-1;benchOpen=false;yield return Shot(1704);OpenBag(false);}
  Reload();Assert("save",r.GunId==79&&r.stash[67]==1&&r.FitPart(1,0)&&r.stash[63]==1&&r.FitPart(1,1));
  home=false;r.BeginRaid();r.state=Raid.State.Clear;r.index=3;r.x=2490;r.ChooseRoad(1);
  Assert("redeploy",r.outdoor&&r.GunId==79);
  r.foot=Raid.plantDoor;Steps(40);Steps(1,new Raid.Keys{search=true});
  Assert("plant",r.plant&&!r.outdoor&&r.GunId==79&&r.index==0);
  r.state=Raid.State.Clear;r.index=3;r.x=2500;r.ChooseRoad(3);Steps(230);Reload();
  Assert("variants",r.stash[79]==1&&r.stash[67]==1&&r.Withdraw(79,Z.Rifle));
  r.BeginRaid();r.EnterYard();r.gear.Receive(61,false,Z.Pouch);r.hp=.001f;r.bleed=true;r.bleedLeft=10;Steps(2);
  Reload();Assert("loss",r.injured&&r.stash[61]==1&&r.GunId<0&&r.stash[79]==0&&r.stash[67]==1);
  Raid.EraseTest(prefix);
  foreach(int site in new[]{3,9,13,21,25,31})PlayerPrefs.SetInt(prefix+"facility."+site,-1);
  Reload();
  Assert("upgrades",r.ShotDamage(67)==42&&r.ShotCycle(67)<.39f&&r.ShotKick(67)<1.33f&&r.ShotRange(67)==943&&r.ShotSpread(67,true,false)<3.7f);
  r.EnterYard();r.gear.Receive(67,false,Z.Rifle);Steps(36);
  var target=r.watchers[0];target.pos=r.foot+V.right*170;target.hp=84;
  Steps(1,new Raid.Keys{attack=true,cursor=target.pos-V.up*Raid.SightHeight});
  Assert("in-flight",target.hp==84&&r.shots.Count==1&&Mathf.Approximately(r.cd,r.ShotCycle(67)));
  if(show){Steps(3);yield return Shot(1812);Steps(8);}else Steps(11);
  Assert("upgrade-hit",target.hp==42&&target.hurt>0);
  Assert("field-grade",Loadout.Book[Arsenal.Gun(4,1,2,2)].Rank<2&&Loadout.Book[Arsenal.Salvaged(4)].Rank==4&&Arsenal.Damage(Arsenal.Salvaged(4))>Arsenal.Damage(Arsenal.Gun(4)));
  Raid.EraseTest(prefix);ResetRun();
  for(int m=0;m<Arsenal.Models;m++){
   r=new Raid(2);r.EnterYard();r.gear.Receive(Arsenal.Gun(m),false,Z.Rifle);
   Steps(36);Steps(1,new Raid.Keys{attack=true,cursor=r.foot+new V(510,-Raid.SightHeight)});
   Assert("fire-"+m,r.rounds==1&&r.cd>0&&r.shine>0&&V.Distance(r.trace,r.origin)<=Arsenal.Range(r.GunId)+1);
  }
  ResetRun();
  for(int z=1;z<6;z++){
   bool gun=false,part=false;
   for(int seed=0;seed<60;seed++){
    var map=new Raid(seed){district=z};map.Load(false);
    foreach(var box in map.caches)foreach(int item in box.items){gun|=item>=67;part|=item>=61&&item<67;}
   }
   Assert("stock-"+z,gun&&part);
  }
  for(int zone=1;zone<=5;zone++){
   ResetRun();r.district=zone;r.state=Raid.State.Clear;r.index=3;r.x=2490;r.inspected=true;
   r.ChooseRoad(1);
   bool open=r.outdoor&&r.ClearSpot(Raid.boat)&&r.ClearSpot(Raid.plantDoor)&&r.ClearSpot(Raid.tower);
   foreach(var e in r.watchers)open&=r.ClearSpot(e.pos);
   foreach(var site in r.sites.Values)open&=r.ClearSpot(site);
   Assert("route-"+zone,open&&r.inspected);
   Steps(40);r.foot=new V(465,467);r.aim=V.right;
   if(show){
    yield return Shot(1800+zone);
    if(zone==4){
     r.foot=new V(145,460);yield return Shot(1881);
     r.foot=new V(2980,545);yield return Shot(1882);
     r.foot=new V(5670,510);yield return Shot(1883);
    }
   }
   var outside=r.caches[0];outside.opened=true;
   r.foot=Raid.plantDoor-V.right*35;Steps(1,new Raid.Keys{dir=1});
   Assert("next-"+zone,r.plant&&!r.outdoor&&r.district==zone&&r.inspected);
   var inside=r.caches[0];inside.opened=true;
   Steps(1,new Raid.Keys{search=true});
   Assert("back-"+zone,r.outdoor&&r.caches[0]==outside&&r.caches[0].opened);
   Steps(40);Steps(1,new Raid.Keys{search=true});
   Assert("reenter-"+zone,r.plant&&r.caches[0]==inside&&r.caches[0].opened);
   ResetRun();r.district=zone;r.EnterYard();r.foot=Raid.boat;Steps(165,new Raid.Keys{enter=true});
   Assert("extract-"+zone,r.won);
  }
  for(int task=1;task<=3;task++){
   ResetRun();Reload();r.district=task==1?3:4;r.state=Raid.State.Clear;r.x=2480;r.index=3;
   if(show&&task==1){forkOpen=true;yield return Shot(1850);forkOpen=false;}
   r.ChooseRoad(1);r.StartOperation(task==1?1:2);
   foreach(var e in r.watchers)e.cool=60;
   r.foot=new V(327,466);Steps(45);
   if(show&&task!=3)yield return Shot(1850+task);
   if(task==1){
    r.gear.Receive(Arsenal.Gun(3),false,Z.Rifle);
    Steps(112,new Raid.Keys{attack=true,cursor=r.command.pos-V.up*Raid.SightHeight});
    Assert("operation-strike",r.missionResult==1&&r.signalOff);
   }else if(task==2){
    for(int j=0;j<425;j++){r.foot=r.convoy;Steps(1);}
    Assert("operation-escort",r.missionResult==1&&r.caches.Count==8);
   }else{
    r.foot=Raid.boat;Steps(970);Assert("operation-miss",r.missionResult==-1&&r.caches.Count==7);
   }
   int record=r.operationLog;Reload();Assert("operation-save-"+task,record!=0&&r.operationLog==record);
  }
  Raid.EraseTest(prefix);
  Assert("train-device",RouteDevice(false,false,true)&&RouteDevice(true,false,false)&&!RouteDevice(true,true,false));
  for(int attempt=0;attempt<2;attempt++){
   ResetRun();r.district=2;r.state=Raid.State.Clear;r.index=3;r.x=2490;
   journey=1;ducked=boarded=false;passage=1.4f;TrainInput(1.38f,attempt==1,false);
   passage=2.85f;TrainInput(2.83f,false,attempt==1);passage=3.12f;
   if(show)yield return Shot(1830+attempt);
   passage=4.85f;TrainInput(4.83f,false,false);
   Assert("train-"+attempt,r.outdoor&&r.caches.Count==7+attempt&&r.ClearSpot(r.foot)&&(r.operationLog>>8)==1+attempt*2);
  }
  ResetRun();r=new Raid(1);r.hp=50;r.gear.Add(Arsenal.Serum);
  r.Use(r.gear.Find(Arsenal.Serum));Steps(20);Steps(1,new Raid.Keys{dir=1});
  Assert("cancel-serum",r.gear.Count(Arsenal.Serum)==1&&r.recovery==0);
  r.Use(r.gear.Find(Arsenal.Serum));Steps(64);Assert("serum",r.hp<52&&r.recovery>5&&r.gear.Count(Arsenal.Serum)==0);
  Steps(370);Assert("serum-total",Mathf.Abs(r.hp-74)<.01f);
  ResetRun();r=new Raid(1);r.EnterYard();Steps(36);
  var foe=r.watchers[0];foe.pos=r.foot+V.right*185;foe.hp=18;
  Steps(6,new Raid.Keys{attack=true,cursor=foe.pos-V.up*Raid.SightHeight});
  Assert("bow",r.GunId<0&&r.shots.Count==1&&r.shots[0].model<0&&foe.hp==18);
  if(show)yield return Shot(1810);
  Steps(18);Assert("fall",foe.hp<=0&&foe.down>0&&r.kills==1);
  if(show)yield return Shot(1811);
  ResetRun();r.EnterYard();Steps(38);r.foot=new V(262,320);
  var shielded=r.watchers[0];shielded.pos=new V(539,320);shielded.cool=5;
  Steps(12,new Raid.Keys{attack=true,cursor=shielded.pos-V.up*Raid.SightHeight});
  Steps(19);Assert("projectile-through",!r.blockedShot&&shielded.hp<r.WatchLife);
  ResetRun();r.EnterYard();Steps(38);r.foot=new V(262,354);
  shielded=r.watchers[0];shielded.pos=shielded.anchor=new V(539,354);shielded.cool=5;
  Steps(12,new Raid.Keys{attack=true,cursor=shielded.pos-V.up*Raid.SightHeight});
  Assert("projectile-wall",r.blockedShot&&shielded.hp==r.WatchLife&&r.shots.Count==0);
  for(int m=0;m<Arsenal.Models;m++)foreach(int body in new[]{Arsenal.Gun(m),Arsenal.Salvaged(m)}){
   bool stable=true;
   for(int j=1;j<27;j++)stable&=Loadout.Book[body+j].Rank==Loadout.Book[body].Rank;
   Assert("stable-grade-"+body,stable);
  }
  for(int m=0;m<7;m++){
   r=new Raid(1);r.EnterYard();r.entry=0;r.watchers=System.Array.Empty<Raid.Watch>();
   r.gear.Receive(Arsenal.Gun(m),false,Z.Rifle);
   int cap=new[]{18,30,12,2,10,1,6}[m];
   int seats=0,locks=0;
   r.cue=(id,gain)=>{if(id==(m==3?"ShellInsert":m==6?"RoundInsert":"MagSeat"))seats++;if(id=="MagRack"||id=="chime"||id=="MagCatch"&&m==5)locks++;};
   Steps(1,new Raid.Keys{attack=true,cursor=r.foot+V.right*100});
   Steps(1,new Raid.Keys{reload=true});
   Assert("mag-"+m,r.Ammo==cap-1&&r.reload>0);
   float expected=new[]{1.45f,2.05f,1.12f,1.80f,1.74f,.64f,1.02f}[m];
   Assert("topup-"+m,Mathf.Abs(r.ReloadTime-expected)<.001f);
   Steps(180);Assert("refill-"+m,r.Ammo==cap&&r.reload==0);
   Assert("reload-audio-"+m,seats==1&&locks==1&&clips.ContainsKey("MagSeat")&&clips.ContainsKey("MagRack")&&clips.ContainsKey("MagCatch"));
   r.cue=null;
  }
  var gun64=r.gear.At(Z.Rifle);gun64.loaded=1;
  Steps(1,new Raid.Keys{attack=true,cursor=r.foot+V.right*200});
  Steps(36,new Raid.Keys{attack=true,cursor=r.foot+V.right*200});
  Assert("dry-lock",r.reload>0&&r.Ammo==0&&r.rounds==2);
  Assert("round-clips",clips.ContainsKey("ShellInsert")&&clips.ContainsKey("RoundInsert"));
  for(int z=0;z<6;z++){
   bool valid=true;
   for(int seed=0;seed<600;seed++){
    int prizeId=new Raid(seed){district=z}.FieldTrophy;
    valid&=Arsenal.Elite(prizeId)&&Arsenal.Mod(prizeId,0)>0&&(Arsenal.Mod(prizeId,1)>0)==(z>=2)&&(Arsenal.Mod(prizeId,2)>0)==(z>=4);
    var cache=new Raid.Cache(0,true,61,prizeId);valid&=cache.items[1]==prizeId;
   }
   Assert("trophy-"+z,valid);
  }
  int clicks=0;r.cue=(id,gain)=>{if(id=="RoundInsert")clicks++;};
  // Start just before the second shell. The first round is already in the cylinder.
  int initial=r.DisplayAmmo;
  Steps(21);Assert("cylinder-count",initial==1&&r.DisplayAmmo==3&&r.Ammo==0);
  Steps(99);Assert("dry-full",r.Ammo==6&&initial+clicks==6);
  r.cue=null;
  r.gear.Add(Arsenal.Smoke);Steps(1,new Raid.Keys{smoke=true});Steps(25);
  Assert("mist",r.Obscured(r.foot-V.right*200,r.foot+V.right*200)&&r.gear.Count(Arsenal.Smoke)==0);
  r.foot=new V(324,830);Steps(120,new Raid.Keys{vertical=1});Steps(900,new Raid.Keys{dir=1});
  Assert("bypass",r.Creek&&r.foot.x>=1890&&r.mist==0);
  Steps(115,new Raid.Keys{vertical=-1});Assert("rejoin",!r.Creek);
  for(int z64=0;z64<6;z64++){
   r=new Raid(3){district=z64};r.EnterYard();r.entry=0;r.watchers=System.Array.Empty<Raid.Watch>();
   r.foot=new V(1900,830);Steps(110,new Raid.Keys{vertical=1});
   Steps(810,new Raid.Keys{dir=-1});bool crossed=r.Creek&&r.foot.x<386;
   Steps(124,new Raid.Keys{vertical=-1});
   Assert("return-ramp-"+z64,crossed&&r.foot.y<=865&&r.ClearSpot(r.foot));
  }
  ResetRun();r=new Raid(1);r.EnterYard();r.gear.Receive(Arsenal.Gun(4),false,Z.Rifle);
  foreach(var guard in r.watchers){guard.cool=30;guard.warn=0;}
  Steps(40);var laser=new Raid.Keys{attack=true,cursor=r.foot+V.left*150};
  Steps(75,laser);int fired=r.rounds;Steps(18,laser);
  Assert("heat-lock",r.venting&&r.rounds==fired);
  Steps(105);Steps(1,laser);Assert("heat-recover",!r.venting&&r.rounds==fired+1);
  ResetRun();r.district=3;r.EnterYard();Steps(40);
  var listener=r.watchers[0];listener.pos=new V(387,460);listener.cool=30;
  Steps(1,new Raid.Keys{run=true,vertical=1});
  r.travel=53;Steps(1,new Raid.Keys{run=true,vertical=1});
  Assert("sprint-noise",listener.alert>0&&listener.last==r.foot);
  for(int side=-1;side<=1;side+=2){
   ResetRun();r.EnterYard();r.entry=0;r.foot=new V(320,460);
   r.watchers=new[]{new Raid.Watch(320+side*125,460){cool=0}};
   int heard=0;bool spatial=true;
   r.cue=(id,gain)=>{
    if(id=="foeStep"||id=="aimLatch"||id=="yardEnemy"){spatial&=side*r.enemyPan>0;heard++;}
   };
   Steps(47);Assert("direction-"+side,spatial&&heard==3);
  }
  for(int mode=0;mode<3;mode++){
   ResetRun();r.district=3;r.EnterYard();Steps(40);
   foreach(var guard in r.watchers){guard.cool=30;guard.warn=0;}
   int booms=0,alarms=0;
   r.cue=(id,gain)=>{if(id=="SalvoBoom")booms++;if(id=="salvoAlarm")alarms++;};
   r.watchers[0].pos=r.foot+V.right*100;Steps(150);
   Assert("spotter-"+mode,r.salvo>0);
   if(show&&mode==0)yield return Shot(1813);
   if(mode==1)r.foot=Raid.boat;
   if(mode==2){r.foot=Raid.tower;Steps(1,new Raid.Keys{search=true});}
   Steps(113);Assert("salvo-audio-"+mode,alarms==1&&booms==(mode==2?0:1));
   Assert("battery-"+mode,mode==0?r.hp<100:r.hp==100&&(mode==1||r.signalOff&&r.salvo==0));
  }
  ResetRun();r.EnterYard();r.foot=Raid.tower;Steps(40);Steps(1,new Raid.Keys{search=true});
  Assert("radio",r.signalOff);
  r.foot=Raid.plantDoor;Steps(1,new Raid.Keys{search=true});
  Assert("quiet-entry",r.plant&&r.life==60);
  r.x=r.cover[0];Steps(2);Assert("quiet-trigger",r.life==60&&r.Enemy);
  ResetRun();r.district=3;r.EnterYard();r.foot=Raid.plantDoor;Steps(40);Steps(1,new Raid.Keys{search=true});
  r.index=2;r.state=Raid.State.Chase;r.foe=r.x+260;r.life=100;Steps(5);
  Assert("repair",r.RepairActive&&r.life>100);r.signalOff=true;
  Assert("disable-repair",!r.RepairActive);
  ResetRun();r.EnterYard();r.foot=Raid.tower;foreach(var g in r.watchers)g.cool=40;Steps(40);
  var interact=new Raid.Keys{search=true};
  Steps(2,interact);Assert("rescue-locked",r.signalOff&&!r.rescueCall);
  r.marks=2;Steps(1,interact);Steps(20);Steps(1,interact);Assert("rescue-cancel",!r.won&&!r.rescueCall);
  Steps(1,interact);Steps(93);Assert("rescue-exit",r.won);
  ResetRun();r.district=1;r.bell=true;r.EnterYard();Assert("bell",r.watchers.Length==9);
  ResetRun();r.EnterYard();Steps(40);r.gear.Receive(Arsenal.Gun(5),false,Z.Rifle);
  r.watchers[0].pos=r.foot+V.right*92;r.watchers[1].pos=r.foot+V.right*169;
  Steps(1,new Raid.Keys{attack=true,cursor=r.foot+V.right*250-V.up*Raid.SightHeight});Steps(15);
  Assert("piercing",r.watchers[0].hp==r.WatchLife-54&&r.watchers[1].hp==r.WatchLife-27);ResetRun();
 }
}
