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
 Raid r;bool muted,paused,qa,show,inventory;int kit=1;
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
  ResetRun();if(qa)StartCoroutine(Test());
 }
 void ResetRun(){
  r=new Raid(qa?0:Random.Range(0,6));r.Load(!qa);r.cue=Sound;r.effect=Impact;
  paused=inventory=false;fx=shake=flash=duck=0;
 }
 void Sound(string id,float gain){
  if(qa)return;
  var v=voices[voice++%voices.Length];v.pitch=Random.Range(.94f,1.06f);
  v.panStereo=(id=="twig"||id=="sword_draw"||id=="bush_rustle")?Clamp((r.foe-r.x)/460,-.72f,.72f):0;
  v.PlayOneShot(clips[id],gain);
  if(id=="chime"||id=="twig")duck=.44f;
 }
 void Impact(string id,float pos,float stop){
  fx=.43f;effect=id;fxX=pos;shake=stop*106;duck=.4f;if(id=="hurt")flash=.37f;
 }
 void Fade(float d){if(r.freeze<=0){fx-=d;shake=Max(0,shake-d*48);flash-=d;}}
 void Update(){
  if(qa)return;
  if(Input.GetKeyDown(KeyCode.Escape))Application.Quit();
  if(Input.GetKeyDown(KeyCode.R)){ResetRun();return;}
  if(Input.GetKeyDown(KeyCode.P))paused=!paused;
  if(Input.GetKeyDown(KeyCode.M)){muted=!muted;AudioListener.volume=muted?0:1;}
  if(Input.GetKeyDown(KeyCode.Tab))inventory=!inventory;
  if(Input.GetKeyDown(KeyCode.G))kit=(kit+1)%3;
  if(paused||r.won||r.hp<=0)return;
  float d=Min(.05f,Time.deltaTime);duck-=d;
  ambient.volume=MoveTowards(ambient.volume,duck>0?.045f:.16f,d*.85f);
  Fade(d);
  r.Tick(d,new Raid.Keys{
   dir=Input.GetAxisRaw("Horizontal"),low=Input.GetKey(KeyCode.S)||Input.GetKey(KeyCode.DownArrow),
   run=Input.GetKey(KeyCode.LeftShift),attack=Input.GetKeyDown(KeyCode.J)||Input.GetMouseButtonDown(0),
   block=Input.GetKey(KeyCode.Space)||Input.GetMouseButton(1),press=Input.GetKeyDown(KeyCode.Space)||Input.GetMouseButtonDown(1),
   evade=Input.GetKeyDown(KeyCode.K),aid=Input.GetKey(KeyCode.H),search=Input.GetKeyDown(KeyCode.F),
   pick=Input.GetKeyDown(KeyCode.Alpha1)?1:Input.GetKeyDown(KeyCode.Alpha2)?2:0});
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


