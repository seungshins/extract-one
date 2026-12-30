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

  LoadBindings();ResetRun();if(qa)StartCoroutine(Test());
 }
 void ResetRun(){
  r=new Raid(qa?0:Random.Range(0,600),qa);r.Load(!qa);broadcast.Stop();r.taunt=Speak;r.cue=Sound;r.effect=Impact;r.damaged=DismissInventory;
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
