using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using static UnityEngine.Mathf;
using V=UnityEngine.Vector2;
using State=Raid.State;

public partial class Floodline:MonoBehaviour {
 const float Ground=594;
 readonly Dictionary<string,Texture2D> art=new();
 readonly Dictionary<string,AudioClip> clips=new();
 readonly Color gold=new(1,.81f,.46f),mint=new(.48f,1,.84f),red=new(1,.37f,.25f),ink=new(.018f,.055f,.064f,.91f);
 Font font;AudioSource ambient,broadcast;
 readonly string[] lines={"아직도 살아 있었나, 인간.","네놈의 시대는 끝났다.","숨을 죽여 봐라. 심장은 들린다.","그 무딘 칼로 신을 베겠다고?","인류의 마지막 기록은, 비명뿐이더군.","인간.","심장은 들린다."};
 int lineIndex;
 void Speak(int i){
  if(qa||muted)return;
  lineIndex=i;broadcast.clip=clips["Overseer"+i];
  broadcast.panStereo=Direction(r.foe-r.x)*.64f;
  broadcast.volume=.82f;broadcast.Play();
 }
 void LateUpdate(){
  if(qa)return;
  if(r.won||r.hp<=0||muted){broadcast.Stop();return;}
  if(paused){broadcast.Pause();return;}
  broadcast.UnPause();
  bool quiet=r.state==State.Wind&&r.t<.45f||fx>0;
  broadcast.volume=MoveTowards(broadcast.volume,quiet?.14f:.82f,Time.deltaTime*7);
 }
 AudioSource[] voices=new AudioSource[12];int voice;
 Raid r;bool muted,paused,qa,show,inventory;
 float fx,fxX,shake,flash,duck;string effect;
 void Awake(){
  if(System.Array.IndexOf(System.Environment.GetCommandLineArgs(),"-raidQA")<0)RestoreDisplay();
 }
 void Start(){
  Application.runInBackground=true;Application.targetFrameRate=120;QualitySettings.vSyncCount=0;
  var camera=new GameObject("Field").AddComponent<Camera>();camera.clearFlags=CameraClearFlags.SolidColor;camera.backgroundColor=Color.black;
  font=Resources.Load<Font>("NanumGothic-Bold");
  if(!font||!font.HasCharacter('한')){
   Debug.LogError("Korean UI font missing");
   font=Font.CreateDynamicFontFromOSFont(new[]{"Apple SD Gothic Neo","Malgun Gothic","Arial"},28);
  }
  foreach(var a in Resources.LoadAll<Texture2D>(""))art[a.name]=a;
  foreach(var a in Resources.LoadAll<AudioClip>(""))clips[a.name]=a;
  for(int i=0;i<voices.Length;i++)voices[i]=gameObject.AddComponent<AudioSource>();
  broadcast=gameObject.AddComponent<AudioSource>();broadcast.priority=32;
  ambient=gameObject.AddComponent<AudioSource>();ambient.clip=clips["forest_dawn"];ambient.volume=.15f;ambient.loop=true;ambient.Play();
  qa=System.Array.IndexOf(System.Environment.GetCommandLineArgs(),"-raidQA")>=0;
  show=System.Array.IndexOf(System.Environment.GetCommandLineArgs(),"-play")>=0;
  if(qa&&System.Array.IndexOf(System.Environment.GetCommandLineArgs(),"-capture")>=0)show=true;
  if(StorageProbe())return;

  travelMode=qa?0:Clamp(PlayerPrefs.GetInt(TravelKey),0,2);
  LoadBindings();ResetRun();if(qa)StartCoroutine(Test());
 }
 void ResetRun(){
  r=new Raid(qa?0:Random.Range(0,600),qa);r.Load(!qa);broadcast.Stop();r.taunt=Speak;r.cue=Sound;r.effect=Impact;r.damaged=DismissInventory;
  forkOpen=sideFork=false;contract=0;journey=0;passage=0;
  unarmedTip=arrivalTag=0;suggestLayout=false;placing=placed=0;home=!qa;arrival=0;walkTo=-1;position=new V(640,459);
  paused=false;OpenBag(false);fx=shake=flash=duck=0;
 }
 static float Direction(float delta)=>Sign(delta)*Lerp(.45f,.78f,Clamp01(Abs(delta)/430));
 void Sound(string id,float gain){
  if(qa)return;
  var v=voices[voice++%voices.Length];v.pitch=Random.Range(.94f,1.06f);
  bool step=id=="foeStep"||id=="foeLeaf";
  bool threat=step||id=="raiderCall"||id=="twig"||id=="sword_draw"||id=="bush_rustle"||id=="chime";
  v.panStereo=id=="yardEnemy"?r.enemyPan:threat?Direction(r.foe-r.x):0;
  if(threat&&inventory)gain=Min(.98f,gain*(step?1.28f:1.12f));
  if(inventory&&id=="cloth")gain*=.35f;
  if(id=="raiderCall")duck=.65f;
  if(step){v.pitch*=.9f;duck=Max(duck,.34f);}
  v.PlayOneShot(clips[id],gain);
  if(id=="chime"||id=="twig")duck=.44f;
 }
 void Impact(string id,float pos,float stop){
  attachHit=id=="cut"||id=="riposte";sparkLeft=(attachHit?r.face:r.enemyFace)<0;impactY=attachHit?Ground-110:Ground-108;
  fx=.43f;effect=id;fxX=pos;shake=stop*106;duck=.4f;if(id=="hurt")flash=.37f;
 }
 void Fade(float d){if(r.freeze<=0){fx-=d;shake=Max(0,shake-d*48);flash-=d;}}
 float unarmedTip;
 bool sideFork;
 int travelMode;
 Rect TravelButton=>new Rect(778,588,227,45);
 string TravelKey=>qa?"qa.travelMode":"settings.travelMode";
 int forkIndex,journey,contract;
 float passage;
 bool forkOpen;
 Rect RouteCard(int i)=>new Rect(171+i*320,132-(forkIndex==i?12:0),298,396);
 bool RailRun=>journey==1&&r.district==2;
 bool ducked,boarded;
 float boardAt;
 void TrainInput(float previous,bool low,bool leap){
  if(previous<.35f&&passage>=.35f)Sound("train_horn",.34f);
  if(passage>=1.05f&&passage<1.83f&&low)ducked=true;
  if(!boarded&&passage>=2.42f&&passage<=3.58f&&leap){
   boarded=true;boardAt=passage;Sound("air",.66f);
  }
  if(!boarded&&(int)(previous*5)!=(int)(passage*5))Sound("stepB",.34f);
  if(passage<4.84f)return;
  if(r.ChooseRoad(1)){
   r.RecordTrain(boarded,ducked);
   if(boarded){
    r.foot=new V(326,460);
    r.Scatter(r.foot+V.right*48,ducked?64:16,15);
   }
   r.entry=.85f;
  }
  journey=0;passage=0;
 }
 void TrainFilm(){
  float t=passage;
  float q=boarded?Clamp01((t-boardAt)/.69f):0;
  float door=700-t*70+Max(t-3.45f,0)*Max(t-3.45f,0)*260;
  float strideX=225+64*Min(t,3.6f);
  float player=Lerp(strideX,door,SmoothStep(0,1,q));
  Pic("Districts",-94*t,-24,1820,760,2,3,1);
  Box(0,0,1280,720,new Color(.01f,.03f,.04f,.4f));
  Pic("TransferTrain",door-130,151,1342,438);
  LightPool(new V(door,414),246,361,new Color(1,.61f,.15f,.33f));
  for(int j=0;j<4;j++)Slice("Approach",new Rect(0,.66f,1,.34f),new Rect(j*572-Repeat(t*460,572),564,600,210),Color.white);
  float beam=1240-532*t;
  if(t<2.4f){
   Pic("Shelters",beam-84,161,160,298,3,2,3);
   LightPool(new V(beam,453),154,46,new Color(1,.24f,.08f,.9f));
  }
  var old=GUI.matrix;
  GUI.matrix=old*Matrix4x4.Translate(new Vector3(player-265,-q*63-338*q*(1-q)));
  Actor(false,0);GUI.matrix=old;
  Box(0,0,1280,54,Color.black);Box(0,666,1280,54,Color.black);
  if(t<1.83f)Hint(ducked?"통과":Key(3)+"   몸 낮추기",640,90,214);
  else if(!boarded&&t<3.58f)Hint(t<2.42f?"승차 준비":Key(8)+"   뛰어오르기",640,90,230);
  else if(t>3.6f)Hint(boarded?ducked?"화물 확보 · 열차 탑승":"열차 탑승":"도보로 조차장 진입",640,90,258);
  Box(0,0,1280,720,new Color(0,0,0,Clamp01(Max(1-t*5,(t-4.42f)*2.5f))));
 }
 bool Crossroads(){
  if(journey>0){
   float old=passage;
   if(travelMode==2||Input.GetKeyDown(KeyCode.Escape)){
    if(RailRun){passage=5;TrainInput(5,false,false);}
    else{if(r.ChooseRoad(journey)&&journey==1)r.StartOperation(contract);journey=0;passage=0;}
    contract=0;return true;
   }
   passage+=Min(.05f,Time.deltaTime)*(RailRun&&travelMode==1?.6f:1);
   if(RailRun){TrainInput(old,Held(3),Down(8));return true;}
   if((int)(old*5)!=(int)(passage*5)&&passage<(Climb?1.3f:.68f))Sound("stepB",.32f);
   if(!Climb&&old<.68f&&passage>=.68f)Sound("air",.42f);
   if(passage>=1.58f){if(r.ChooseRoad(journey)&&journey==1)r.StartOperation(contract);contract=0;journey=0;passage=0;}
   return true;
  }
  if(!r.Gate||r.returning||inventory||paused||askLeave||!r.CanEdit||r.active!=null){forkOpen=false;return false;}
  if(!forkOpen){forkIndex=0;forkOpen=true;r.evac=0;return true;}
  if(Input.GetKeyDown(KeyCode.Escape)||Input.GetMouseButtonDown(1)||Input.GetMouseButtonDown(0)&&new Rect(551,588,178,45).Contains(CursorInField(Input.mousePosition,Screen.width,Screen.height))){
   if(sideFork){sideFork=false;forkIndex=0;return true;}
   forkOpen=false;r.x=Raid.Exit-96;r.velocity=0;return true;
  }
  if(Input.GetKeyDown(KeyCode.LeftArrow)||Down(0))forkIndex=(forkIndex+2)%3;
  if(Input.GetKeyDown(KeyCode.RightArrow)||Down(1))forkIndex=(forkIndex+1)%3;
  var pointer=CursorInField(Input.mousePosition,Screen.width,Screen.height);
  if(Input.GetMouseButtonDown(0)&&TravelButton.Contains(pointer)){
   travelMode=(travelMode+1)%3;
   PlayerPrefs.SetInt(TravelKey,travelMode);PlayerPrefs.Save();return true;
  }
  bool commit=Input.GetKeyDown(KeyCode.Return);
  for(int i=0;i<3;i++)if(RouteCard(i).Contains(pointer)){
   if(Input.GetMouseButtonDown(0)){forkIndex=i;commit=true;}
   else if(Input.GetAxisRaw("Mouse X")!=0||Input.GetAxisRaw("Mouse Y")!=0)forkIndex=i;
  }
  if(commit){
   Sound("forgeClick",.5f);
   if(sideFork){
    sideFork=false;contract=forkIndex==2?0:forkIndex+1;forkIndex=0;
   }else if(forkIndex==0&&r.district is 3 or 4){sideFork=true;return true;}
   forkOpen=false;
   if(forkIndex==2)r.ChooseRoad(3);
   else{journey=forkIndex+1;passage=0;ducked=boarded=false;boardAt=0;}
  }
  return true;
 }
 bool Climb=>(r.district%2==1)==(journey==1);
 void MissionArt(bool hostile,Rect dst){
  bool air=r.district==4;
  Slice("Operations",hostile?new Rect(.548f,air?.46f:0,.45f,.44f):new Rect(0,air?.465f:.03f,air?.51f:.542f,.41f),dst,Color.white);
 }
 void RoutePanel(){
  Box(0,0,1280,720,new Color(.01f,.025f,.032f,.71f));
  for(int i=0;i<3;i++){
   Rect c=RouteCard(i);
   if(sideFork){
    Surface(c,3,14);
    if(i<2)MissionArt(i==0,new Rect(c.x+34,c.y+47,230,200));
    else Pic("RouteAtlas",c.x+17,c.y+59,264,178);
    var name=i==0?r.district==3?"자동 포대 제압":"지휘기 격추":i==1?r.district==3?"수송차 엄호":"구조정 엄호":"작전 없이 진입";
    Text(c.x,c.y+259,c.width,name,21,i==forkIndex?gold:ivory);
    Text(c.x,c.y+299,c.width,i==0?"16초 안에 파괴":i==1?"7초간 호위 범위 유지":"기본 전장",16,paper);
    Text(c.x,c.y+336,c.width,i==0?"포격 중지":i==1?"보급 화물 회수":Raid.YardNames[r.district],15,jade);
    if(i==forkIndex){Rim(Inset(c,3),gold,2);Signal(6,new Rect(c.center.x-13,c.yMax+8,26,26));}
    continue;
   }
   Slice("ForkCards",new Rect((i+.006f)/3,0,.329f,1),c,i==forkIndex?Color.white:new Color(.69f,.71f,.74f));
   if(i==forkIndex)Signal(6,new Rect(c.center.x-13,c.yMax+8,26,26));
   Text(c.x,c.y+288,c.width,i==0?Raid.YardNames[r.district]:i==1?Raid.DeepNames[r.district]:"폐역 귀환",22,i==forkIndex?gold:ivory);
   Text(c.x,c.y+333,c.width,i==0?r.bell?"경보 발령   ·   지원 사수":r.district==2?"열차 추격   ·   원거리":"야외 교전   ·   원거리":i==1?r.district==3?"수리기 가동   ·   근접":"심부 직행   ·   근접":"현재 전리품 반출",16,silver);
  }
  Control(new Rect(551,588,178,45),"Esc    돌아가기",0);
  Control(TravelButton,travelMode==2?"연출 생략 · 열차 도보":travelMode==1?"열차 입력 시간 연장":"이동 연출   ·   기본",travelMode==0?0:2);
 }
 void ApproachFilm(){
  if(RailRun){TrainFilm();return;}
  float t=passage/1.58f;
  float x=212+720*t;
  float air=Clamp01((passage-.68f)/.82f);
  float rise=Climb?Clamp01((x-354)/446)*206:112+300*air-524*air*air;
  if(r.district==0)Pic("forest",-130*t,-40,1550,785);
  else Pic("Districts",-130*t,-40,1550,785,2,3,r.district-1);
  Box(0,0,1280,720,new Color(.03f,.04f,.05f,.35f));
  if(Climb){
   Slice("Approach",new Rect(0,.66f,1,.34f),new Rect(-92,Ground-29,520,175),Color.white);
   Slice("Approach",new Rect(0,0,1,.58f),new Rect(324,Ground-294,533,320),Color.white);
   Slice("Approach",new Rect(0,.66f,1,.34f),new Rect(802,Ground-237,540,185),Color.white);
  }else Slice("Approach",new Rect(0,.66f,1,.34f),new Rect(-89,Ground-145,634,240),Color.white);
  var old=GUI.matrix;
  GUI.matrix=old*Matrix4x4.Translate(new Vector3(x-265,-rise));
  Actor(false,0);
  GUI.matrix=old;
  Box(0,0,1280,54,Color.black);Box(0,666,1280,54,Color.black);
  Box(0,0,1280,720,new Color(0,0,0,Clamp01(Max(1-t*8,(t-.81f)*5.3f))));
 }
 void FoeMeter(float x,float y,float ratio,bool boss){
  float width=boss?159:96,height=boss?19:12;
  float row=boss?.494f:r.district>=4?.805f:.195f;
  Slice("FoeFrames",new Rect(0,row-.063f,1,.126f),new Rect(x-width/2,y-height/2,width,height),Color.white);
  float w=width*.882f*Clamp01(ratio),left=x-width*.441f;
  Box(left,y-height*.153f,w,height*.306f,red);
  Box(left,y-height*.153f,w,1,new Color(1,.64f,.34f,.87f));
 }
 void Update(){
  if(qa)return;
  if(home&&placing!=0){PlacementInput();return;}
  if(home&&r.injured){RecoveryInput();return;}
  if(results&&!paused){
   arrival+=Time.deltaTime;
   if(arrival>(r.won?3.25f:1.65f)||Input.GetKeyDown(KeyCode.Return)||Down(16)){
    returnTokens=r.tokenGain;returnDollars=r.dollarGain;returnValue=r.cash;
    arrivalLabel=r.won?null:"출격 실패    $ "+r.lost+" 상당 물품 손실";
    ResetRun();arrivalTag=Time.unscaledTime+4;return;
   }
  }
  r.viewWidth=1280*WorldSpan;
  if(r.won&&!paused)return;
  if(!home&&!results&&Crossroads())return;
  bool inMenu=MenuInput();
  if(home){
   if(!inMenu&&!inventory)WalkHome();
   else if(inventory&&r.usingItem!=null)r.Tick(Time.deltaTime,new Raid.Keys{bag=true});
   return;
  }
  if(inMenu||results)return;
  float d=Min(.05f,Time.deltaTime);duck-=d;
  ambient.volume=MoveTowards(ambient.volume,duck>0?.025f:inventory?.042f:r.plant?.075f:.16f,d*.85f);
  Fade(d);
  if(inventory){
   r.Tick(d,new Raid.Keys{bag=true});
   if(r.won||r.hp<=0)OpenBag(false);
   return;
  }
  if(r.outdoor){
   var cursor=r.YardWorld(CursorInField(Input.mousePosition,Screen.width,Screen.height));
   var near=r.YardCache(cursor,46);
   bool interact=near!=null&&Vector2.Distance(r.foot,r.sites[near])<94&&Input.GetMouseButtonDown(0);
   r.Tick(d,new Raid.Keys{target=interact?near:null,dir=(Held(1)?1:0)-(Held(0)?1:0),vertical=(Held(3)?1:0)-(Held(21)?1:0),
    cursor=cursor,attack=!interact&&(Held(4)||Held(5)),block=Held(20),run=Held(2),evade=Down(8),aid=Down(9),
    enter=Held(10),search=interact||Down(10)});
   if(r.active!=null)OpenBag(true);
   return;
  }
  if(r.weapon<0&&(Down(6)||Down(7)))unarmedTip=Time.unscaledTime+2;
  var clicked=Input.GetMouseButtonDown(0)?PointedCache():null;
  var combat=new Raid.Keys{
   enter=Held(10),target=clicked,dir=(Held(1)?1:0)-(Held(0)?1:0),low=Held(3),run=Held(2),
   attack=clicked==null&&(Down(4)||Down(5)),block=Held(6)||Held(7),press=Down(6)||Down(7),
   evade=Down(8),aid=Down(9),search=clicked!=null||Down(10),pick=Down(11)?1:Down(12)?2:0};
  WeaponDefense(ref combat,r.weapon,Held(20),Down(20));
  r.Tick(d,combat);
  if(r.active!=null)OpenBag(true);
 }
 Raid.Cache PointedCache(){
  var point=WorldPointer(mouse);
  Raid.Cache best=null;float dist=999;
  foreach(var c in r.caches){
   if(!c.Accessible||Abs(c.pos-r.x)>=79)continue;
   float px=c.pos-r.cam;
   if(Marker(c).Contains(point))return c;
   if(!new Rect(px-(c.body?95:30),Ground-55,c.body?194:60,66).Contains(point))continue;
   float delta=Abs(point.x-px);
   if(delta<dist){best=c;dist=delta;}
  }
  return best;
 }
 void Box(float a,float b,float w,float h,Color c){GUI.color=c;GUI.DrawTexture(new Rect(a,b,w,h),Texture2D.whiteTexture);GUI.color=Color.white;}
 void Label(float a,float b,float w,string s,int size,Color c,TextAnchor align=TextAnchor.MiddleCenter){
  var before=GUI.matrix;
  float scale=before.m00;
  var p=before.MultiplyPoint3x4(new Vector3(a,b));
  GUI.matrix=Matrix4x4.identity;
  var style=new GUIStyle{font=font,fontSize=RoundToInt(size*scale),alignment=align,fontStyle=FontStyle.Normal};style.normal.textColor=c;
  GUI.Label(new Rect(Round(p.x),Round(p.y),Ceil(w*scale),Ceil((size+15)*scale)),s,style);GUI.matrix=before;
 }
 void Pic(string name,float a,float b,float w,float h,int cols=1,int rows=1,int frame=0,bool flip=false,Color? tint=null){
  GUI.color=tint??Color.white;
  GUI.DrawTextureWithTexCoords(new Rect(a,b,w,h),SceneArt(name),new Rect((frame%cols+(flip?1:0))/(float)cols,1-(1+frame/cols)/(float)rows,(flip?-1f:1)/cols,1f/rows));
  GUI.color=Color.white;
 }

 IEnumerator Shot(int i){
  if(!show)yield break;
  yield return new WaitForEndOfFrame();
  var snap=new Texture2D(Screen.width,Screen.height,TextureFormat.RGB24,false);
  snap.ReadPixels(new Rect(0,0,Screen.width,Screen.height),0,0);snap.Apply();
  var first=snap.GetPixel(0,0);bool varied=false;
  for(int y=8;!varied&&y<snap.height;y+=32)for(int x=8;x<snap.width;x+=32)
   if(snap.GetPixel(x,y)!=first){varied=true;break;}
  if(!varied)Debug.LogError("CHECK empty-capture-"+i+" FAIL");
  File.WriteAllBytes(Path.Combine(Application.dataPath,"..","raid"+i+".png"),snap.EncodeToPNG());Destroy(snap);
 }

}
