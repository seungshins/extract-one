using UnityEngine;
using System.Collections;
using State=Raid.State;
public partial class Floodline{
 bool inspectGrip;
 IEnumerator Test(){
  if(show&&System.Array.IndexOf(System.Environment.GetCommandLineArgs(),"-review74")>=0){
   home=true;r=new Raid(0);r.Load(false);Visit(1);OpenBag(true);benchOpen=true;
   yield return new WaitForSecondsRealtime(.6f);
   for(int i=0;i<7;i++){
    OpenMod(Arsenal.Salvaged(i)+25,null);mouse=Vector2.zero;
    yield return Shot(7400+i);
   }
   modGun=-1;benchOpen=false;OpenBag(false);OpenBag(true);
   int axe=Arsenal.BladeStart+1;r.gear.Receive(axe,false,Loadout.Zone.Weapon);
   selectedItem=r.gear.At(Loadout.Zone.Weapon);yield return Shot(7410);
   var key="qa.skills."+System.Guid.NewGuid()+".";
   PlayerPrefs.SetInt(key+"facility.14",-1);r=new Raid(0);r.Load(true,key);
   planning=true;planId=14;planZone=2;r.xp=25;r.training=3;
   yield return Shot(7411);Raid.EraseTest(key);
   OpenBag(false);home=false;r=new Raid(0);r.EnterYard();r.entry=0;
   r.gear.Receive(Arsenal.Gun(1,0,2),false,Loadout.Zone.Rifle);
   r.foot=new Vector2(1220,490);reelAim=new Vector2(967,365);
   for(int f=0;f<14;f++)r.Tick(1f/60,new Raid.Keys{block=true,cursor=r.YardWorld(reelAim.Value)});
   yield return Shot(7412);reelAim=null;
   home=true;r=new Raid(0);r.Load(false);OpenBag(true);
   r.stash[7]=3;r.stash[15]=4;r.stash[11]=1;LayoutVault();
   Interact(bankRects[7].center,false,true,false,false);BankInside(15);BankInside(11);
   mouse=Vector2.zero;yield return Shot(7413);
   r.gear.Receive(67,false,Loadout.Zone.Rifle);Inside.Add(63);
   Interact(ItemRect(Inside.Find(63)).center,true,false,false,false);
   Interact(WornPartDrop.center,false,false,false,false);yield return Shot(7414);
   Unselect();OpenBag(false);home=false;
   for(int n=0;n<3;n++){
    r=new Raid(n){state=Raid.State.Chase,x=400,foe=510};
    r.Tick(.016f,new Raid.Keys());r.t=.35f;
    yield return Shot(7415+n);
   }
   inspectGrip=true;int shot=7420;
   foreach(int id in new[]{11,20,12,30}){
    r=new Raid(0);r.gear.Receive(id,false,Loadout.Zone.Weapon);r.gear.Receive(54,false,Loadout.Zone.Head);
    foreach(int sign in new[]{-1,1}){
     r.face=sign;r.swing=0;yield return Shot(shot++);
     r.swing=.26f;yield return Shot(shot++);
    }
   }
   inspectGrip=false;
   foreach(int model in new[]{1,3}){
    r=new Raid(0);r.EnterYard();r.entry=0;r.foot=new Vector2(900,505);
    r.gear.Receive(Arsenal.Gun(model),false,Loadout.Zone.Rifle);reelAim=new Vector2(1090,360);
    yield return Shot(7440+model);
   }
   Application.Quit(0);yield break;
  }
  if(show&&System.Array.IndexOf(System.Environment.GetCommandLineArgs(),"-review72")>=0){
   home=false;r=new Raid(0);r.gear.Receive(12,false,Loadout.Zone.Weapon);
   r.gear.Receive(Arsenal.Gun(1),false,Loadout.Zone.Rifle);
   journey=1;yield return new WaitForSecondsRealtime(.55f);
   for(int i=0;i<16;i++){passage=.1f*i+.04f;yield return Shot(7200+i);}
   journey=0;r.plant=true;r.index=2;r.x=1780;r.cam=1320;r.foe=1940;r.life=r.MaxLife;r.state=Raid.State.Chase;
   yield return Shot(7216);Application.Quit(0);yield break;
  }
  if(show&&System.Array.IndexOf(System.Environment.GetCommandLineArgs(),"-resize70")>=0){
   home=true;r=new Raid(0);r.Load(false);Visit(0);lot=4;
   yield return new WaitForSecondsRealtime(1.5f);
   int index=7100;
   foreach(var sz in new[]{new Vector2Int(1280,720),new Vector2Int(1600,900),new Vector2Int(1280,720)}){
    if(sz.x!=Screen.width||sz.y!=Screen.height)ApplyScreen(sz,false);
    yield return new WaitForSecondsRealtime(1.2f);
    Debug.Log($"RESIZE70 {Screen.width}x{Screen.height}");
    if(Screen.width!=sz.x||Screen.height!=sz.y)Debug.LogError("CHECK window-size FAIL");
    yield return Shot(index++);
   }
   Application.Quit(0);yield break;
  }
  if(show&&System.Array.IndexOf(System.Environment.GetCommandLineArgs(),"-arm70")>=0){
   home=false;inspectGrip=true;int frame=7000;
   foreach(int weapon in new[]{12,11,30,26}){
    r=new Raid(0);r.gear.Receive(weapon,false,Loadout.Zone.Weapon);
    foreach(float swing in new[]{0f,.32f,.26f,.13f}){
     r.swing=swing;r.link=swing>0?.5f:0;yield return Shot(frame++);
    }
   }
   inspectGrip=false;
   foreach(int model in new[]{5,1,2,6,3,4,0,-1}){
    r=new Raid(0);r.EnterYard();r.entry=0;r.foot=new Vector2(900,505);
    if(model>=0)r.gear.Receive(Arsenal.Gun(model),false,Loadout.Zone.Rifle);
    reelAim=new Vector2(1090,520);
    for(int i=0;i<14;i++)r.Tick(1f/60,new Raid.Keys{cursor=r.YardWorld(reelAim.Value)});
    yield return Shot(frame++);
    for(int i=0;i<14;i++)r.Tick(1f/60,new Raid.Keys{block=true,cursor=r.YardWorld(reelAim.Value)});
    yield return Shot(frame++);
    if(model>=0){
     r.Tick(1f/60,new Raid.Keys{attack=true,cursor=r.YardWorld(reelAim.Value)});
     r.Tick(1f/60,new Raid.Keys{reload=true});
     for(int i=0;i<r.ReloadTime*22;i++)r.Tick(1f/60,default);
     yield return Shot(frame++);
    }
   }
   reelAim=null;home=true;r=new Raid(0);r.Load(false);
   yield return Shot(7039);
   r.dollars=5;Visit(0);lot=4;yield return Shot(7040);
   Application.Quit(0);yield break;
  }
  if(System.Array.IndexOf(System.Environment.GetCommandLineArgs(),"-review70")>=0){
   Study70();Application.Quit(0);yield break;
  }
  if(show)yield return new WaitForSecondsRealtime(.46f);
  if(show&&System.Array.IndexOf(System.Environment.GetCommandLineArgs(),"-retry69")>=0){
   yield return Retry69(true);Application.Quit(0);yield break;
  }
  if(show&&System.Array.IndexOf(System.Environment.GetCommandLineArgs(),"-trailer67")>=0){
   yield return RecordTrailer();Application.Quit(0);yield break;
  }
  if(show&&System.Array.IndexOf(System.Environment.GetCommandLineArgs(),"-review64")>=0){
   r=new Raid(2);combatSheet=true;yield return new WaitForSecondsRealtime(.4f);yield return Shot(6400);combatSheet=false;
   r.EnterYard();r.entry=0;r.foot=new Vector2(324,885);r.gear.Receive(Arsenal.Gun(6),false,Loadout.Zone.Rifle);
   yield return new WaitForSecondsRealtime(.4f);yield return Shot(6401);
   r.foot=new Vector2(1152,1070);r.mistAt=r.foot;r.mist=4;r.gear.At(Loadout.Zone.Rifle).loaded=0;r.reload=1;
   yield return Shot(6402);
   r=new Raid(2){district=3,combo=2,swing=.26f,link=.6f,linked=true};
   r.gear.Receive(30,false,Loadout.Zone.Weapon);r.x=470;
   yield return Shot(6403);
   Application.Quit(0);yield break;
  }
  if(System.Array.IndexOf(System.Environment.GetCommandLineArgs(),"-chapterReel")>=0){
   Screen.SetResolution(960,540,FullScreenMode.FullScreenWindow);
   yield return new WaitForSecondsRealtime(1);
   Screen.SetResolution(1920,1080,FullScreenMode.FullScreenWindow);
   yield return new WaitForSecondsRealtime(1);
   var path=System.IO.Path.Combine(Application.temporaryCachePath,"ExtractOneReel");
   System.IO.Directory.CreateDirectory(path);
   Debug.Log("REEL "+path);
   var frame=new Texture2D(Screen.width,Screen.height,TextureFormat.RGB24,false);
   for(int z=0;z<6;z++){
    ResetRun();r.district=z;
    for(int i=0;i<192;i++){
     actTime=i/24f;yield return new WaitForEndOfFrame();
     frame.ReadPixels(new Rect(0,0,Screen.width,Screen.height),0,0,false);
     if(i==30&&frame.GetPixel(0,0)==frame.GetPixel(Screen.width/2,Screen.height/2)&&frame.GetPixel(0,0)==frame.GetPixel(Screen.width/4,Screen.height/2)){
      Debug.LogError("REEL blank");Application.Quit(2);yield break;
     }
     System.IO.File.WriteAllBytes(System.IO.Path.Combine(path,(z*192+i).ToString("D4")+".jpg"),frame.EncodeToJPG(93));
    }
   }
   Destroy(frame);Debug.Log("REEL complete");Application.Quit();yield break;
  }
  var k=new Raid.Keys();
  void Step(int count=1){for(int i=0;i<count;i++){Fade(.016f);r.Tick(.016f,k);}}
  void Check(string name,bool ok){Debug.Log("CHECK "+name+" "+(ok?"PASS":"FAIL"));}
  string videoKey="qa.video."+System.Guid.NewGuid()+".";
  BeginDisplay();
  mouse=MixTrack(1).center;ScreenInput(true);
  Check("mix-preview",mix[1]==50);
  CancelDisplay();Check("mix-cancel",mix[1]==baseMix[1]);
  for(int i=0;i<5;i++)mix[i]=i*20;
  SaveMix(videoKey);baseMix.CopyTo(mix,0);ReadMix(videoKey);
  Check("mix-restore",mix[0]==0&&mix[1]==20&&mix[2]==40&&mix[3]==60&&mix[4]==80);
  for(int i=0;i<5;i++)PlayerPrefs.DeleteKey(videoKey+i);
  BeginDisplay();mouse=MixDefault.center;ScreenInput(true);
  Check("mix-defaults",mix[0]==100&&mix[1]==80&&mix[4]==100);
  var beforeSize=new Vector2Int(Screen.width,Screen.height);
  mouse=VideoButton(1).center;ScreenInput(true);
  Check("mix-size",beforeSize==new Vector2Int(Screen.width,Screen.height)&&!displayMenu);
  baseMix.CopyTo(mix,0);ApplyMaster();
  var fresh=ReadVideo(videoKey);
  Check("video-default",!fresh.full&&fresh.size==new Vector2Int(1920,1080)&&fresh.scale==100);
  SaveVideo(videoKey,new Vector2Int(2560,1440),true,85);
  var restored=ReadVideo(videoKey);
  Check("video-restore",restored.full&&restored.size==new Vector2Int(2560,1440)&&restored.scale==85);
  foreach(string key in new[]{"w","h","full","ui"})PlayerPrefs.DeleteKey(videoKey+key);
  PlayerPrefs.Save();
  if(Application.isBatchMode)Check("silent-batch",AudioListener.pause);
  else if(!show){
   ApplyScreen(fresh.size,false);
   yield return new WaitForSecondsRealtime(.8f);
   var work=Screen.mainWindowDisplayInfo.workArea;
   Check("video-window",!Screen.fullScreen&&Screen.width<=1920&&Screen.height<=1080&&Screen.width<=work.width&&Screen.height<=work.height);
  }
  foreach(string key in new[]{"forest","TollHall","EastStrip","DeepStrip","HighStrip","Sluice","Platform"}){
   var image=SceneArt(key);
   Check("detail-"+key,image.width>=2560&&image.height>=1440);
  }
  // A hidden Unity player may not have a drawable back buffer until the first mode switch.
  if(show){
   if(System.Array.IndexOf(System.Environment.GetCommandLineArgs(),"-testDisplay")>=0){
    BeginDisplay();
    var initial=sizes[resolution];bool originalFull=fullscreen;
    resolution=sizes.IndexOf(new Vector2Int(960,540));fullscreen=true;percent=90;
    mouse=VideoButton(1).center;ScreenInput(true);
    yield return new WaitForSecondsRealtime(1);
    Check("display-full",Screen.fullScreen&&Screen.width==960&&Screen.height==540&&Mathf.Approximately(uiScale,.9f));
    BeginDisplay();if(!sizes.Contains(initial))sizes.Add(initial);resolution=sizes.IndexOf(initial);fullscreen=originalFull;percent=100;
    ScreenInput(true);yield return new WaitForSecondsRealtime(1);
    var actual=Fitted(initial,originalFull);
    Check("display-back",Screen.fullScreen==originalFull&&Screen.width==actual.x&&Screen.height==actual.y&&uiScale==1);
    Debug.Log($"WINDOW work={Screen.mainWindowDisplayInfo.workArea} pos={Screen.mainWindowPosition} size={Screen.width}x{Screen.height}");
    displayMenu=false;
   }
  }
  yield return YardChecks();
  k.dir=1;Step(62);k.dir=0;k.search=true;Step();k.search=false;Step(60);
  Check("search-exposes",r.active!=null&&!r.hidden&&r.Enemy&&r.cash==0);
  if(show)yield return Shot(301);
  Step(30);k.dir=-1;Step();Check("cancel-search",r.cash==0&&r.active==null&&!r.caches[0].opened);
  ResetRun();r.x=312;k=new Raid.Keys{search=true};Step();k.search=false;Step(132);k.pick=1;Step();k.pick=0;Step(35);
  Check("take",r.cash==45&&r.gear.Count(0)==1);
  k.dir=-1;k.run=true;Step(90);k.dir=0;Step(200);Debug.Log($"END exit={r.evac} x={r.x} hp={r.hp} stash={r.total}");
  Check("extract",r.won&&r.stash[0]==1&&r.total==45);
  ResetRun();r.x=312;r.stash[1]=2;r.total=360;k=new Raid.Keys{search=true};Step();k.search=false;Step(132);k.pick=1;Step();k.pick=0;Step(35);
  Step(680);Check("death-loss",r.hp<=0&&r.lost==45&&r.slots==0&&r.stash[1]==2);
  ResetRun();k=new Raid.Keys{dir=1};Step(104);k.dir=0;k.low=true;Step(108);
  if(show)yield return Shot(302);
  Step(120);Check("cover",r.passes==1);
  k=new Raid.Keys{dir=1,run=true};bool air=false,wind=false,parry=false,stun=false;
  for(int i=0;i<1500&&!r.won&&r.hp>0;i++){
   if(r.Gate&&!r.returning)r.ChooseRoad(3);
   k.dir=r.Live&&r.Range<135?0:1;k.run=true;
   k.press=k.block=r.state==State.Wind&&r.t<.133f&&r.guard<=0;
   k.attack=r.state==State.Open;
   Step();
   if(show){
    if(!air&&r.y>155){yield return Shot(303);air=true;}
    if(!wind&&r.lit&&r.state==State.Wind){yield return Shot(304);wind=true;}
    if(!parry&&r.state==State.Open){yield return Shot(305);parry=true;}
    if(!stun&&r.state==State.Down){yield return Shot(306);stun=true;}
   }
  }
  Debug.Log($"END x={r.x} hp={r.hp} state={r.state} p={r.parries} kills={r.kills}");
  Check("counter",r.won&&r.parries==2&&r.kills==2);
  ResetRun();k=new Raid.Keys();
  for(int i=0;i<540&&r.kills==0;i++){
   k.dir=r.Live&&r.Range<122?0:1;k.attack=i%27==0&&r.Range<144;Step();
  }
  Check("normal",r.normalHits>=3&&r.kills==1&&r.parries==0);
  Check("corpse",r.caches.Count==4&&r.caches[3].body);if(show)yield return Shot(308);
  ResetRun();r.x=450;k=new Raid.Keys{block=true};Step(200);Check("hold",r.blocks>0&&r.hp==100&&r.parries==0);
  ResetRun();r.x=450;k=new Raid.Keys();Step(180);Check("hit",r.bleed&&r.hp<63);
  k.aid=true;for(int i=0;i<160&&r.bleed;i++)Step();Debug.Log($"END heal={r.heal} hp={r.hp}");Check("heal",!r.bleed&&r.hp>0);
    Step(110);Check("reinjury",r.bleed&&r.hp<30);
  ResetRun();r.index=1;r.x=580;r.caches.Add(new Raid.Cache(580,true,0,1));k=new Raid.Keys{search=true};Step();k.search=false;Step(118);
  Check("pursuit",r.hunter&&r.foe>r.x&&r.active!=null);
  Step(240);Check("interrupted",r.active==null&&r.bleed&&r.cash==0);
  ResetRun();k=new Raid.Keys{dir=1,run=true};Step(5);Check("acceleration",r.velocity>140&&r.velocity<150&&r.x<150);Step(31);Debug.Log($"END sprint x={r.x} speed={r.velocity}");Check("sprint",r.x>299&&r.x<304&&r.velocity==326&&r.energy<100);
  k=new Raid.Keys{low=true};Step(18);Check("kneel",r.crouch>.99f);
  if(show)yield return Shot(307);
  ResetRun();r.index=2;r.x=1810;k=new Raid.Keys();Step(12);Check("ambush",r.pattern==2&&r.state==State.Ambush);
  ResetRun();r.x=450;k=new Raid.Keys();
  for(int i=0;i<300&&r.state!=State.Rest;i++){k.evade=r.state==State.Wind&&r.t<.12f;Step();}
  Check("evade",r.hp==100&&r.state==State.Rest&&r.energy<100);
  ResetRun();r.index=3;r.state=State.Clear;r.x=2500;r.gear.Add(1);r.ChooseRoad(3);k=new Raid.Keys();Step(96);
  k.dir=-1;Step(29);Check("leave-exit",r.evac==0&&!r.won&&r.total==0);
  k.dir=1;Step(90);Check("reselect",!r.won&&r.ChooseRoad(3));Step(210);Check("bank-once",r.won&&r.total==180&&r.stash[1]==1);
  ResetRun();k=new Raid.Keys{dir=1,run=true};Step(22);
  if(show)yield return Shot(314);
  k.block=k.press=true;Step();Check("sprint-vulnerable",r.exposed>0&&!r.blocking&&r.guard<=0);
  k.dir=0;k.press=false;Step(11);Check("brake",r.velocity==0&&r.blocking);
  ResetRun();r.x=450;k=new Raid.Keys();
  for(int i=0;i<300&&!r.lit;i++)Step();
  Check("glint",r.lit&&r.t<=Raid.Window&&r.t>Raid.Window-.02f);
  k.press=true;Step();k.press=false;Step(20);Check("glint-parry",r.parryAttempts==1&&r.parries==1&&r.hp==100);
  foreach(int rate in new[]{30,60,120}){
   ResetRun();r.x=450;k=new Raid.Keys();
   for(int i=0;i<rate*5&&!r.lit;i++)r.Tick(1f/rate,k);
   for(int i=0;i<rate*.19f;i++)r.Tick(1f/rate,k);
   r.Tick(1f/rate,new Raid.Keys{press=true});
   for(int i=0;i<rate*.15f;i++)r.Tick(1f/rate,k);
   Check("reaction-"+rate,r.parries==1&&r.hp==100);
  }
  ResetRun();keys=(KeyCode[])defaults.Clone();
  foreach(int blade in new[]{-1,12,20,26,11,21,22,27,28,29,30,31,32}){
   ResetRun();r.gear.items.Clear();
   if(blade>=0)r.gear.Receive(blade,false,Loadout.Zone.Weapon);
   r.x=450;k=new Raid.Keys();
   for(int i=0;i<300&&!r.lit;i++)Step();
   WeaponDefense(ref k,r.weapon,true,true);Step();
   bool dodge=blade==12;
   bool routed=dodge?r.step>0&&!k.press:!k.evade&&r.step<=0&&k.press;
   k=default;WeaponDefense(ref k,r.weapon,true,false);Step(20);
   Check("weapon-defense-"+blade,routed&&!k.press&&!k.evade&&(dodge||k.block&&r.parries==1&&r.hp==100));
  }
  ResetRun();
  Check("evade-defaults",keys[8]==KeyCode.Space&&keys[20]==KeyCode.Mouse1&&keys[6]==KeyCode.K&&Row(20).yMax<Row(9).y+1);
  keys[6]=KeyCode.Mouse1;keys[7]=KeyCode.Space;keys[8]=KeyCode.K;SaveBindings();PlayerPrefs.DeleteKey(ControlPrefix+20);
  LoadBindings();Check("evade-migrate",keys[6]==KeyCode.K&&keys[8]==KeyCode.Space&&keys[20]==KeyCode.Mouse1);
  keys[6]=KeyCode.Mouse1;keys[7]=KeyCode.Space;keys[8]=KeyCode.X;SaveBindings();PlayerPrefs.DeleteKey(ControlPrefix+20);
  LoadBindings();Check("evade-custom",keys[6]==KeyCode.Mouse1&&keys[7]==KeyCode.Space&&keys[8]==KeyCode.X&&keys[20]!=KeyCode.Mouse1);
  keys=(KeyCode[])defaults.Clone();Bind(0,KeyCode.D);Check("swap-controls",keys[0]==KeyCode.D&&keys[1]==KeyCode.A);
  keys=null;LoadBindings();Check("reload-controls",keys[0]==KeyCode.D&&keys[1]==KeyCode.A);
  Bind(0,KeyCode.A);Check("restore-controls",keys[0]==KeyCode.A&&keys[1]==KeyCode.D);
  if(show){
   yield return Shot(311);
   paused=true;yield return Shot(312);paused=false;
   inventory=true;r.gear.Add(0);r.gear.Add(1);yield return Shot(313);inventory=false;
  }
  for(int i=0;i<keys.Length;i++)PlayerPrefs.DeleteKey(ControlPrefix+i);PlayerPrefs.Save();
  ResetRun();
  int calls=0,footfalls=0;float near=0,far=1;
  r.cue=(id,vol)=>{
   if(id=="raiderCall")calls++;
   if(id=="foeLeaf"||id=="foeStep"){footfalls++;near=Mathf.Max(near,vol);far=Mathf.Min(far,vol);}
  };
  r.state=State.Chase;r.foe=r.x+490;
  k=new Raid.Keys();Step(96);
  Check("approach-once",calls==1&&clips.ContainsKey("raiderCall"));
  Check("footstep-distance",footfalls>=3&&near>far&&Direction(-240)<0&&Direction(240)>0);
  ResetRun();r.x=580;r.foe=710;r.state=State.Wind;r.span=.87f;r.t=.17f;
  r.active=new Raid.Cache(580,true,0,1){opened=true};OpenBag(true);r.Pick(0);
  OpenBag(false);k=new Raid.Keys{press=true,block=true};Step();k.press=false;Step(12);
  Check("loot-break-parry",r.active==null&&r.cash==45&&r.parries==1&&r.hp==100);
  foreach(int weapon in new[]{12,11}){
   ResetRun();r.x=560;r.cam=50;r.foe=695;r.state=State.Rest;r.t=r.span=1;
   if(weapon==11)r.gear.Receive(11,false,Loadout.Zone.Weapon);
   k=new Raid.Keys{attack=true};Step();k.attack=false;Step(6);
   if(show)yield return Shot(weapon==12?601:603);
   if(weapon==11)Check("great-windup",r.normalHits==0);
   Step(weapon==11?9:4);
   if(show)yield return Shot(weapon==12?602:604);
   var pose=StrikePose(weapon,Vector2.zero,.16f,false);float rad=pose.angle*Mathf.Deg2Rad;
   Vector2 axis=new Vector2(Mathf.Sin(rad),-Mathf.Cos(rad));
   var point=Contact(pose.grip,axis,BladeLength(weapon),135);
   Check("steel-"+weapon,r.normalHits==1&&Vector2.Distance(point,pose.grip)<=BladeLength(weapon)+.01f&&Mathf.Abs(Vector2.Dot(point-pose.grip,Vector2.Perpendicular(axis)))<.001f);
  }
  if(show){
   ResetRun();r.x=675;r.cam=50;r.foe=540;r.face=-1;r.enemyFace=1;r.state=State.Rest;r.t=r.span=1;
   k=new Raid.Keys{attack=true};Step();k.attack=false;Step(10);yield return Shot(605);
  }
  for(int z=1;z<=5;z++){
   ResetRun();r.district=z;r.x=560;r.cam=50;r.foe=807;r.enemyFace=-1;r.state=State.Chase;
   r.gear.Receive(27+z,false,Loadout.Zone.Weapon);
   Check("district-kit-"+z,r.weapon==27+z&&r.damage>40&&r.gear.Add(32+z)&&r.gear.Valid());
   if(show)yield return Shot(1310+z);
  }
  yield return InventoryTests();yield return StationTests();ResetRun();r.index=3;r.state=State.Clear;r.x=2500;r.cam=1390;
  k=new Raid.Keys{enter=true};Step(15);k.enter=false;Step();
  Check("gate-release",r.Gate&&!r.returning&&r.evac==0);
  if(show){
   forkOpen=true;yield return Shot(701);forkOpen=false;
   journey=1;passage=1.04f;yield return Shot(1820);
   journey=2;yield return Shot(1821);journey=0;passage=0;
  }
  r.bleed=true;r.hp=32;r.inspected=true;r.gear.Add(1);r.ChooseRoad(2);Step(48);
  Check("plant-bleed",r.plant&&r.bleed&&r.hp<32&&r.cash==180&&!r.WestOpen&&r.stash[1]==0);
  r.hp=.001f;Step();
  Check("plant-loss",r.hp<=0&&r.lost==180&&!r.report&&r.tokens==0);
  ResetRun();r.index=3;r.state=State.Clear;r.x=2500;r.ChooseRoad(2);Step(48);
  if(show){
   k=new Raid.Keys{dir=1};Step(85);yield return Shot(702);
   r.x=1950;r.cam=1390;r.index=2;r.state=State.Waiting;k=default;Step(38);yield return Shot(703);
  }
  ResetRun();r.district=1;r.index=3;r.state=State.Clear;r.x=2495;r.inspected=true;r.gear.Add(5);
  r.ChooseRoad(2);Step(50);k=default;
  Check("hall-transition",r.Hall&&r.inspected&&r.gear.Count(5)==1&&r.index==0&&r.caches.Count==3);
  r.index=2;r.state=State.Chase;r.x=1780;r.foe=1905;r.cam=1270;r.life=r.MaxLife;
  Step();Check("chief-brace",r.bossBrace&&r.chainLeft==1);
  k.attack=true;Step();k=default;Step(13);Check("chief-block",r.life==r.MaxLife);
  for(int i=0;i<350&&!r.charging;i++){k.block=true;Step();}
  Check("chief-retreat",r.charging&&r.backstep>0);k=default;
  for(int i=0;i<100&&!r.Wave;i++)Step();
  Check("chief-wave",r.Wave&&r.Range>190);
  for(int i=0;i<60&&r.Wave&&Mathf.Abs(r.waveX-r.x)>92;i++)Step();
  float priorLife=r.life;
  k.press=true;Step();k=default;
  for(int i=0;i<20&&!r.Rebound;i++)Step();
  Check("chief-return",r.Rebound&&r.parries==1&&r.life==priorLife);
  float remaining=Mathf.Abs(r.waveX-r.foe);bool closing=true;
  for(int i=0;i<64&&r.Rebound;i++){
   Step();float now=Mathf.Abs(r.waveX-r.foe);closing&=now<=remaining+.01f;remaining=now;
  }
  Check("chief-reflect",closing&&!r.Rebound&&remaining<=18&&r.parries==1&&r.life==priorLife-32&&r.state==State.Open);
  r.life=80;r.state=State.Chase;r.foe=r.x+120;r.freeze=0;Step();
  Check("chief-triple",r.chainLeft==2);
  r.state=State.Clear;r.index=3;r.x=2490;Step(240);
  if(show){arrival=.55f;yield return Shot(1600);arrival=2.35f;yield return Shot(1601);}
  Check("hall-return",r.won&&r.Completed(1)&&r.bonus>=8);
  ResetRun();for(int i=0;i<10;i++)RouteTest(i,30<<(i%3));yield return CampaignTests();yield return DetailChecks();yield return GradeChecks();yield return DepotChecks();if(show){
   for(int z=1;z<=5;z++){
    ResetRun();r.district=z;r.plant=z==1;r.x=520;r.cam=50;r.foe=815;r.enemyFace=-1;r.state=State.Chase;
    r.gear.Receive(27+z,false,Loadout.Zone.Weapon);
    yield return Shot(1320+z);
    if(z>=2){
     r.plant=true;r.index=2;r.x=1810;r.foe=1935;r.cam=1310;r.life=r.MaxLife;k=default;Step(23);
     yield return Shot(1410+z);
     if(z==4){
      Check("sky-dock-native",art["SkyDock"].width>1800&&art["SkyDock"].height<900&&SkyDock);
      r.cam=0;r.x=285;yield return Shot(1610);
      r.cam=1390;r.x=2440;yield return Shot(1611);
     }
    }
   }
   ResetRun();home=true;Visit(1);r.gear.items.Clear();
   r.gear.Receive(41,false,Loadout.Zone.Back);
   for(int n=38;n<=53;n++)r.stash[n]=1;
   for(int n=0;n<25;n++)r.gear.Add(6);
   yield return Shot(1330);
   ResetRun();paused=true;yield return Shot(997);paused=false;}Debug.Log("CHECK done");
  if(show&&System.Array.IndexOf(System.Environment.GetCommandLineArgs(),"-play")>=0){qa=false;LoadBindings();ResetRun();yield break;}Application.Quit();
 }
}
