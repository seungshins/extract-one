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
 Font font;AudioSource ambient;
 AudioSource[] voices=new AudioSource[12];int voice;
 Raid r;bool muted,paused,qa,show,inventory;
 float fx,fxX,shake,flash,duck;string effect;
 void Start(){
  Application.runInBackground=true;Application.targetFrameRate=120;QualitySettings.vSyncCount=0;
  var camera=new GameObject("Field").AddComponent<Camera>();camera.clearFlags=CameraClearFlags.SolidColor;camera.backgroundColor=Color.black;
  font=Font.CreateDynamicFontFromOSFont(new[]{"Malgun Gothic","맑은 고딕","Arial"},28);
  foreach(var a in Resources.LoadAll<Texture2D>(""))art[a.name]=a;
  foreach(var a in Resources.LoadAll<AudioClip>(""))clips[a.name]=a;
  for(int i=0;i<voices.Length;i++)voices[i]=gameObject.AddComponent<AudioSource>();
  ambient=gameObject.AddComponent<AudioSource>();ambient.clip=clips["forest_dawn"];ambient.volume=.15f;ambient.loop=true;ambient.Play();
  qa=System.Array.IndexOf(System.Environment.GetCommandLineArgs(),"-raidQA")>=0;
  show=System.Array.IndexOf(System.Environment.GetCommandLineArgs(),"-play")>=0;
  if(qa&&System.Array.IndexOf(System.Environment.GetCommandLineArgs(),"-capture")>=0)show=true;
  if(StorageProbe())return;
  if(!qa)RestoreDisplay();
  LoadBindings();ResetRun();if(qa)StartCoroutine(Test());
 }
 void ResetRun(){
  r=new Raid(qa?0:Random.Range(0,6));r.Load(!qa);r.cue=Sound;r.effect=Impact;
  paused=false;OpenBag(false);fx=shake=flash=duck=0;
 }
 static float Direction(float delta)=>Sign(delta)*Lerp(.45f,.78f,Clamp01(Abs(delta)/430));
 void Sound(string id,float gain){
  if(qa)return;
  var v=voices[voice++%voices.Length];v.pitch=Random.Range(.94f,1.06f);
  bool step=id=="foeStep"||id=="foeLeaf";
  bool threat=step||id=="raiderCall"||id=="twig"||id=="sword_draw"||id=="bush_rustle"||id=="chime";
  v.panStereo=threat?Direction(r.foe-r.x):0;
  if(threat&&inventory)gain*=1.19f;
  if(id=="raiderCall")duck=.65f;
  if(step){v.pitch*=.83f;id=id=="foeStep"?"stepB":"steps_leaves";}
  v.PlayOneShot(clips[id],gain);
  if(id=="chime"||id=="twig")duck=.44f;
 }
 void Impact(string id,float pos,float stop){
  if(id=="hurt")OpenBag(false);
  attachHit=id=="cut"||id=="riposte";sparkLeft=(attachHit?r.face:r.enemyFace)<0;impactY=attachHit?Ground-110:Ground-108;
  fx=.43f;effect=id;fxX=pos;shake=stop*106;duck=.4f;if(id=="hurt")flash=.37f;
 }
 void Fade(float d){if(r.freeze<=0){fx-=d;shake=Max(0,shake-d*48);flash-=d;}}
 void Update(){
  if(qa)return;
  if(MenuInput()||r.won||r.hp<=0)return;
  float d=Min(.05f,Time.deltaTime);duck-=d;
  ambient.volume=MoveTowards(ambient.volume,duck>0?.045f:inventory||r.plant?.075f:.16f,d*.85f);
  Fade(d);
  if(inventory){
   r.Tick(d,new Raid.Keys());
   if(r.won||r.hp<=0)OpenBag(false);
   return;
  }
  var clicked=Input.GetMouseButtonDown(0)?PointedCache():null;
  r.Tick(d,new Raid.Keys{
   enter=Held(10),target=clicked,dir=(Held(1)?1:0)-(Held(0)?1:0),low=Held(3),run=Held(2),
   attack=clicked==null&&(Down(4)||Down(5)),block=Held(6)||Held(7),press=Down(6)||Down(7),
   evade=Down(8),aid=Held(9),search=clicked!=null||Down(10),pick=Down(11)?1:Down(12)?2:0});
  if(r.active!=null)OpenBag(true);
 }
 Raid.Cache PointedCache(){
  Raid.Cache best=null;float dist=999;
  foreach(var c in r.caches){
   if(!c.Accessible||Abs(c.pos-r.x)>=79)continue;
   float px=c.pos-r.cam;
   if(!new Rect(px-(c.body?95:30),Ground-55,c.body?194:60,66).Contains(mouse)&&
     !new Rect(px-13,Ground-(c.body?82:59),26,26).Contains(mouse))continue;
   if(new Rect(px-12,Ground-(c.body?81:58),24,24).Contains(mouse))return c;
   float delta=Abs(mouse.x-px);
   if(delta<dist){best=c;dist=delta;}
  }
  return best;
 }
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

 IEnumerator Shot(int i){
  yield return new WaitForEndOfFrame();
  var snap=new Texture2D(Screen.width,Screen.height,TextureFormat.RGB24,false);
  snap.ReadPixels(new Rect(0,0,Screen.width,Screen.height),0,0);snap.Apply();
  File.WriteAllBytes(Path.Combine(Application.dataPath,"..","raid"+i+".png"),snap.EncodeToPNG());Destroy(snap);
 }

}
