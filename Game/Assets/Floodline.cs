using UnityEngine;
using System.Collections.Generic;
using System.IO;
using System.Collections;
public class Floodline:MonoBehaviour{
 const float Ground=594, Exit=2480;
 readonly float[] covers={440,1160,1880};
 readonly Dictionary<string,Texture2D> art=new();
 readonly Dictionary<string,AudioClip> clips=new();
 readonly Color gold=new(1,.81f,.46f),mint=new(.48f,1,.84f),red=new(1,.32f,.22f),ink=new(.018f,.055f,.064f,.87f);
 Font font;AudioSource sound,ambient;
 enum Phase{Quiet,Scout,Warn,Stunned,Recover,Clear}
 Phase phase;
 float x,foe,t,span,cam,freeze,shake,flash,guard,cd,slash,fx,fxX,step,elapsed,exitTime,hp,bleed,heal,noteTime;
 int index,deflected,escaped,face,kills;
 bool queued,hidden,moving,paused,win,qa,muted,impact;
 string note;
 float Home=>720+index*720;
 float Distance=>Mathf.Abs(x-foe);
 void Start(){
  Application.targetFrameRate=120; QualitySettings.vSyncCount=0;
  var camera=new GameObject("Field").AddComponent<Camera>();camera.clearFlags=CameraClearFlags.SolidColor;camera.backgroundColor=Color.black;
  font=Font.CreateDynamicFontFromOSFont(new[]{"Malgun Gothic","맑은 고딕","Arial"},28);
  foreach(string id in "forest Idle Crimson parry hit-spark sword-slash box crate gen gate".Split(' '))art[id]=Resources.Load<Texture2D>(id);
  foreach(string id in "parry_ting sword_clash sword_draw sword_swing mace_hit bush_rustle forest_dawn steps_leaves train_horn".Split(' '))clips[id]=Resources.Load<AudioClip>(id);
  sound=gameObject.AddComponent<AudioSource>();ambient=gameObject.AddComponent<AudioSource>();ambient.clip=clips["forest_dawn"];ambient.volume=.17f;ambient.loop=true;ambient.Play();
  ResetRun();qa=System.Array.IndexOf(System.Environment.GetCommandLineArgs(),"-raidQA")>=0;
  if(qa)StartCoroutine(Test());
 }
 void ResetRun(){
  x=135;face=1;index=deflected=escaped=kills=0;hp=100;foe=Home;phase=Phase.Quiet;
  cam=t=freeze=shake=flash=guard=cd=slash=fx=step=elapsed=exitTime=bleed=heal=noteTime=0;
  queued=win=paused=moving=hidden=false;note="";
 }
 void S(string id,float v=1){sound.pitch=Random.Range(.94f,1.04f);sound.PlayOneShot(clips[id],v);}
 void Say(string s){note=s;noteTime=1.2f;}
 void Set(Phase p,float duration){phase=p;t=span=duration;}
 void Next(bool sneak){
  if(sneak){escaped++;Say("은폐 성공  ·  순찰 통과");}else{kills++;Say("반격 성공  ·  제압");}
  index++;foe=Home;Set(index==3?Phase.Clear:Phase.Quiet,0);
 }
 void Blow(bool success){
  impact=success;fx=.46f;fxX=(x+foe)/2;freeze=success?.095f:.065f;shake=success?9:14;
  if(success){S("sword_clash",.88f);S("parry_ting",.65f);deflected++;Set(Phase.Stunned,1.45f);Say("패링  /  J 로 반격");}
  else{hp-=38;bleed=1;flash=.38f;S("mace_hit");Set(Phase.Recover,1.6f);Say("출혈  ·  H 길게 눌러 지혈");}
 }
 void Update(){
  if(Input.GetKeyDown(KeyCode.Escape))Application.Quit();
  if(qa)return;
  if(Input.GetKeyDown(KeyCode.R)){ResetRun();return;}
  if(Input.GetKeyDown(KeyCode.M)){muted=!muted;AudioListener.volume=muted?0:1;}
  if(Input.GetKeyDown(KeyCode.P))paused=!paused;
  if(paused||win||hp<=0)return;
  Tick(Mathf.Min(.05f,Time.deltaTime),Input.GetAxisRaw("Horizontal"),Input.GetKey(KeyCode.S)||Input.GetKey(KeyCode.DownArrow),
  Input.GetKeyDown(KeyCode.Space)||Input.GetMouseButtonDown(1),Input.GetKeyDown(KeyCode.J)||Input.GetMouseButtonDown(0),Input.GetKey(KeyCode.H));
 }
 void Tick(float d,float dir,bool crouch,bool block,bool attack,bool aid){
  if(freeze>0){freeze-=d;if(attack&&phase==Phase.Stunned)queued=true;return;} attack|=queued;queued=false;
  elapsed+=d;step-=d;fx-=d;flash-=d;guard-=d;cd-=d;slash-=d;noteTime-=d;shake=Mathf.Max(0,shake-d*46);
  if(bleed>0){hp-=2*d;if(hp<=0)return;}
  if(aid&&bleed>0&&dir==0&&!attack&&!block){heal+=d;if(heal>=2){bleed=heal=0;Say("지혈 완료");}}else heal=0;
  moving=dir!=0;if(moving){face=dir>0?1:-1;x=Mathf.Clamp(x+dir*d*(crouch?105:250),60,Mathf.Min(Exit+30,Home+145));}
  hidden=false;foreach(float c in covers)if(Mathf.Abs(c-x)<64&&crouch&&phase<=Phase.Scout)hidden=true;
  if(moving&&step<=0){step=crouch?.48f:.30f;S("steps_leaves",crouch?.08f:.32f);}
  cam=Mathf.Lerp(cam,Mathf.Clamp(x-485,0,1360),1-Mathf.Exp(-d*6));
  if(block&&cd<=0&&!hidden){guard=.18f;cd=.52f;face=foe>x?1:-1;S("sword_swing",.45f);}
  if(block&&guard>0&&phase==Phase.Warn&&t>guard)Say("너무 빨라요  ·  노란 구간을 기다리세요");
  if(attack&&slash<=0&&!hidden&&guard<=0){
   slash=.39f;S("sword_swing",.65f);
   if(phase==Phase.Stunned&&Distance<185){face=foe>x?1:-1;S("mace_hit",.8f);fxX=foe;fx=.4f;impact=false;freeze=.065f;shake=8;Next(false);}
   else Say(phase==Phase.Stunned?"더 가까이 접근":"공격을 패링한 뒤 반격");
  }
  t-=d;
  switch(phase){
   case Phase.Quiet:
    if(x>Home-340){Set(Phase.Scout,1.55f);S("bush_rustle",.8f);}break;
   case Phase.Scout:
    foe=Home-(1-t/span)*185;
    if(t<=0){if(hidden)Next(true);else Warn();}break;
   case Phase.Warn:
    face=foe>x?1:-1;
    foe=Mathf.MoveTowards(foe,x+(foe>x?102:-102),d*720);
    if(t<=0){if(Distance<165)Blow(guard>0);else{Set(Phase.Recover,.65f);Say("회피");}}break;
   case Phase.Stunned:case Phase.Recover:if(t<=0)Warn();break;
  }
  if(phase==Phase.Clear&&x>=Exit-60){exitTime+=d;if(exitTime>=3){win=true;S("train_horn",.55f);}}else exitTime=0;
 }
 void Warn(){Set(Phase.Warn,new[]{1.05f,.84f,.69f}[index]);S("sword_draw",.64f);}
 void Box(float a,float b,float w,float h,Color c){GUI.color=c;GUI.DrawTexture(new Rect(a,b,w,h),Texture2D.whiteTexture);GUI.color=Color.white;}
 void Label(float a,float b,float w,string s,int size,Color c,TextAnchor align=TextAnchor.MiddleCenter){
  var style=new GUIStyle{font=font,fontSize=size,alignment=align,fontStyle=FontStyle.Bold};style.normal.textColor=c;
  GUI.Label(new Rect(a,b,w,size+15),s,style);
 }
 void Pic(string name,float a,float b,float w,float h,int cols=1,int rows=1,int frame=0,bool flip=false,Color? tint=null){
  GUI.color=tint??Color.white;
  GUI.DrawTextureWithTexCoords(new Rect(a,b,w,h),art[name],new Rect((frame%cols+(flip?1:0))/(float)cols,1-(1+frame/cols)/(float)rows,(flip?-1f:1)/cols,1f/rows));
  GUI.color=Color.white;
 }
 void Actor(float q,bool enemy){
  bool left=enemy?foe>x:face<0;
  float bob=!enemy&&moving?Mathf.Abs(Mathf.Sin(elapsed*11))*7:Mathf.Sin(elapsed*3)*2;
  float h=enemy?(phase==Phase.Stunned?138:184):(hidden?116:180);
  Color tint=enemy?new Color(1,.49f,.34f):hidden?new Color(.4f,1,.92f,.48f):Color.white;
  Box(q-46,Ground-3,92,6,new Color(0,0,0,.35f));
  int f=enemy?(phase==Phase.Warn?(t>.2f?2:3):phase==Phase.Recover?5:-1):(slash>0?(int)((.39f-slash)*20):guard>0?2:-1);
  if(f>=0)Pic("Crimson",q-h*.5f,Ground-h,h,h,4,2,f,left,tint);
  else Pic("Idle",q-90,Ground-h-bob+4,180,h,2,2,(int)(elapsed*(moving?10:3))%4,left,tint);
 }
 void OnGUI(){
  if(Event.current.type!=EventType.Repaint||font==null)return;
  float scale=Mathf.Min(Screen.width/1280f,Screen.height/720f);
  var origin=new Vector3((Screen.width-1280*scale)/2,(Screen.height-720*scale)/2);
  var basis=Matrix4x4.TRS(origin,Quaternion.identity,Vector3.one*scale);
  GUI.matrix=basis*Matrix4x4.Translate(new Vector3(Mathf.Sin(elapsed*198)*shake,Mathf.Cos(elapsed*127)*shake*.48f));
  Pic("forest",-15-cam*.27f,-8,1690,736);
  for(int i=0;i<50;i++){float px=(i*137+elapsed*12+1440-cam*.5f)%1440;Box(px,220+(i*77)%360+12*Mathf.Sin(i+elapsed),3,3,new Color(1,.82f,.34f,.55f));}
  Pic("gate",Exit-cam-104,Ground-221,238,238,1,1,0,false,new Color(.58f,.72f,.67f));
  Box(Exit-cam-80,315,160,44,ink);Label(Exit-cam-80,318,160,"수문   /   03",20,mint);
  for(int i=0;i<3;i++){
   float q=covers[i]-cam;
   Pic("gen",q-53,Ground-115,132,132,1,1,0,false,new Color(.43f,.62f,.59f));
   Pic("crate",q-61,Ground-111,126,126,1,1,0,false,new Color(.59f,.72f,.68f));
   Pic("box",q-122,Ground-86,92,92,1,1,0,false,new Color(.76f,.69f,.55f));
   if(index==i&&phase<=Phase.Scout){Box(q-94,340,188,36,ink);Label(q-94,341,188,hidden?"은폐 중": "S 유지  ·  은폐",17,hidden?mint:gold);}
  }
  float p=x-cam,e=foe-cam;
  Actor(p,false);
  if(phase!=Phase.Quiet&&phase!=Phase.Clear){
   Actor(e,true);
   float mid=Mathf.Clamp(e,125,1155);
   Box(mid-112,255,224,61,ink);
   bool ready=phase==Phase.Warn&&t<=.18f;
   Label(mid-112,258,224,phase==Phase.Scout?"순찰  /  은폐 가능":phase==Phase.Warn?(ready?"지금 !  SPACE":"급습  ·  준비"):phase==Phase.Stunned?"J   반격":"재정비",20,ready?gold:phase==Phase.Stunned?mint:red);
   Box(mid-98,301,196,6,Color.gray);if(phase==Phase.Warn)Box(mid+98-196*.18f/span,297,196*.18f/span,14,gold);
   Box(mid-98,301,196*Mathf.Clamp01(1-t/span),6,Color.white);
  }
  if(cd>0&&guard<=0){Box(p-36,Ground+8,72,4,ink);Box(p-36,Ground+8,72*(1-cd/.34f),4,gold);}if(slash>0)Pic("sword-slash",p-152+face*55,Ground-228,305,232,5,5,(int)((.39f-slash)*60),face<0);
  if(fx>0){
   int f=(int)((.46f-fx)*40);
   if(impact)Pic("parry",fxX-cam-205,Ground-222,410,230,5,7,f);
   else if(f<16)Pic("hit-spark",fxX-cam-104,Ground-215,320,190,4,4,f);
  }
  GUI.matrix=basis;
  if(flash>0)Box(0,0,1280,720,new Color(.87f,.04f,0,flash*.7f));
  Box(30,28,338,96,ink);
  Label(49,35,290,"EXTRACT  /  ONE     +     침수림",17,gold,TextAnchor.MiddleLeft);
  Label(49,66,290,"HP   "+Mathf.Max(0,Mathf.CeilToInt(hp))+(bleed>0?"    출혈  ·  H 지혈":hidden?"    은폐":""),17,bleed>0?red:mint,TextAnchor.MiddleLeft);
  Box(49,102,292,6,Color.gray);Box(49,102,292*Mathf.Clamp01(hp/100),6,bleed>0?red:mint);
  if(heal>0)Box(49,113,146*heal,4,gold);
  Box(924,28,326,83,ink);Label(924,36,326,phase==Phase.Clear?"동쪽 수문에서 3초 대기":"동쪽 수문까지   /   "+index+" of 3",19,Color.white);
  Box(948,83,278,4,Color.gray);Box(948,83,278*Mathf.Min(1,x/Exit),4,gold);
  if(noteTime>0||exitTime>0){Box(455,133,370,48,ink);Label(455,138,370,exitTime>0?"탈출 중   "+(3-exitTime).ToString("0.0"):note,21,gold);}
  Box(0,635,1280,85,ink);
  Label(0,643,1280,"A D   이동       S   상자에서 은폐       SPACE   패링       J   반격       H   지혈",19,Color.white);
  Label(0,678,1280,"노란 구간에서 패링     /     R  재도전      P  일시정지      M  "+(muted?"소리 켜기":"음소거")+"      ESC  종료",15,gold);
  if(paused||win||hp<=0){
   Box(0,0,1280,720,new Color(.01f,.05f,.065f,.83f));
   Label(0,249,1280,win?"수문 탈출 성공":hp<=0?"작전 실패":"일시 정지",44,win?mint:gold);
   Label(0,335,1280,"은폐 통과 "+escaped+"     /     패링 "+deflected+"     /     제압 "+kills,22,Color.white);
   Label(0,403,1280,paused?"P   계속":"R   다시 출격",20,gold);
  }
 }
 IEnumerator Shot(int i){
  yield return new WaitForEndOfFrame();
  var snap=new Texture2D(Screen.width,Screen.height,TextureFormat.RGB24,false);
  snap.ReadPixels(new Rect(0,0,Screen.width,Screen.height),0,0);snap.Apply();
  File.WriteAllBytes(Path.Combine(Application.dataPath,"..","raid"+i+".png"),snap.EncodeToPNG());Destroy(snap);
 }
 IEnumerator Test(){
  yield return new WaitForSecondsRealtime(.6f);
  for(int i=0;i<600;i++){
   float dir=x<435||index>0&&phase!=Phase.Warn&&phase!=Phase.Stunned?1:0;
   Tick(.016f,dir,index==0&&x>=435,phase==Phase.Warn&&t<.13f&&guard<=0,phase==Phase.Stunned,false);
   if(i==119||i==398||i==435||i==456||i==470||i==478){if(System.Array.IndexOf(System.Environment.GetCommandLineArgs(),"-play")>=0)yield return Shot(i);}
  }
  for(int i=0;i<700&&!win;i++)Tick(.016f,phase==Phase.Warn||phase==Phase.Stunned?0:1,false,phase==Phase.Warn&&t<.13f&&guard<=0,phase==Phase.Stunned,false);
  Debug.Log($"RAID QA win={win} hidden={escaped} kills={kills} hp={hp} phase={phase} x={x} foe={foe}");
  ResetRun();for(int i=0;i<300;i++)Tick(.016f,i<100?1:0,false,false,false,false);
  Debug.Log($"RAID QA fail hp={hp} bleeding={bleed}");
    ResetRun();
  for(int i=0;i<600&&bleed==0;i++)Tick(.016f,i<100?1:0,false,false,false,false);
  for(int i=0;i<134;i++)Tick(.016f,0,false,false,false,true);
  Debug.Log($"RAID QA heal={bleed==0&&hp>50} hp={hp}");
  for(int i=0;i<800&&hp>0;i++)Tick(.016f,0,false,false,false,false);
  Debug.Log($"RAID QA dead={hp<=0}");
  ResetRun();Debug.Log($"RAID QA reset={hp==100&&bleed==0&&index==0}");
  if(System.Array.IndexOf(System.Environment.GetCommandLineArgs(),"-play")>=0){qa=false;sound.Stop();yield break;} Application.Quit();
 }
}



