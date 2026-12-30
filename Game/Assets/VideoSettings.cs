using UnityEngine;
using System.Collections.Generic;
public partial class Floodline{
 // Keep logical layout units separate from physical glyph size and corridor visibility.
 static float Span(float w,float h)=>Mathf.Lerp(1,1.2f,Mathf.InverseLerp(1,4f/3,Mathf.Min(w/1920,h/1080)));
 float WorldSpan=>Span(Screen.width,Screen.height);
 Vector2 WorldPointer(Vector2 point){
  var raw=ScalePointer(point,1/uiScale);
  return new Vector2(raw.x*WorldSpan,Ground+(raw.y-Ground)*WorldSpan);
 }
 float uiScale=1;
 bool displayMenu,fullscreen;
 int resolution,percent;
 readonly List<Vector2Int> sizes=new();
 Rect DisplayTab=>new Rect(481,68,322,45);
 Rect VideoButton(int i)=>new Rect(514+i%2*260,598,246,50);
 Rect Arrow(int row,int dir)=>new Rect(dir<0?275:522,226+row*115,53,44);
 static Vector2 ScalePointer(Vector2 p,float zoom){
  var mid=new Vector2(640,360);return mid+(p-mid)/zoom;
 }
 static (Vector2Int size,bool full,int scale) ReadVideo(string prefix){
  var size=new Vector2Int(PlayerPrefs.GetInt(prefix+"w",1920),PlayerPrefs.GetInt(prefix+"h",1080));
  if(size.x<640||size.y<360)size=new Vector2Int(1920,1080);
  return (size,PlayerPrefs.GetInt(prefix+"full",0)==1,Mathf.Clamp(PlayerPrefs.GetInt(prefix+"ui",100),80,100));
 }
 static void SaveVideo(string prefix,Vector2Int size,bool full,int scale){
  PlayerPrefs.SetInt(prefix+"w",size.x);PlayerPrefs.SetInt(prefix+"h",size.y);
  PlayerPrefs.SetInt(prefix+"full",full?1:0);PlayerPrefs.SetInt(prefix+"ui",scale);
  PlayerPrefs.Save();
 }
 void RestoreDisplay(){
  var saved=ReadVideo("video.");
  uiScale=saved.scale/100f;
  ApplyScreen(saved.size,saved.full);
 }
 static readonly int[] baseMix={100,80,100,100,100};
 static readonly string[] channels={"전체","배경음악","효과음","환경음","대사"};
 readonly int[] mix=(int[])baseMix.Clone(),savedMix=new int[5];
 int draggingLevel=-1;
 int initialResolution;
 bool initialFull;
 float Level(int i)=>mix[i]*.01f;
 void ApplyMaster()=>AudioListener.volume=muted?0:Level(0);
 void ReadMix(string prefix){
  for(int i=0;i<mix.Length;i++)mix[i]=Mathf.Clamp(PlayerPrefs.GetInt(prefix+i,baseMix[i]),0,100);
  ApplyMaster();
 }
 void SaveMix(string prefix){
  for(int i=0;i<mix.Length;i++)PlayerPrefs.SetInt(prefix+i,mix[i]);
  PlayerPrefs.Save();
 }
 Rect MixTrack(int i)=>new Rect(644,214+i*73,340,34);
 Rect MixDefault=>new Rect(260,598,240,50);
 void CancelDisplay(){
  savedMix.CopyTo(mix,0);ApplyMaster();displayMenu=false;draggingLevel=-1;
 }
 void BeginDisplay(){
  mix.CopyTo(savedMix,0);draggingLevel=-1;
  sizes.Clear();
  var monitor=Screen.mainWindowDisplayInfo;int w=monitor.width,h=monitor.height;
  void Add(int x,int y){
   var pair=new Vector2Int(x,y);
   if(x>=960&&y>=540&&x<=w&&y<=h&&!sizes.Contains(pair))sizes.Add(pair);
  }
  foreach(int width in new[]{960,1152,1280,1360,1600,1920,2560,3200,3840})Add(width,width*9/16);
  foreach(var mode in Screen.resolutions)Add(mode.width,mode.height);
  Add(w,h);var now=new Vector2Int(Screen.width,Screen.height);
  if(!sizes.Contains(now))sizes.Add(now);
  sizes.Sort((a,b)=>a.x==b.x?a.y.CompareTo(b.y):a.x.CompareTo(b.x));
  resolution=sizes.IndexOf(now);fullscreen=Screen.fullScreen;
  initialResolution=resolution;initialFull=fullscreen;percent=Mathf.RoundToInt(uiScale*100);displayMenu=true;
 }
 void ScreenInput(bool click){
  if(Input.GetKeyDown(KeyCode.Escape)||click&&VideoButton(0).Contains(mouse)){CancelDisplay();return;}
  if(click&&MixDefault.Contains(mouse)){baseMix.CopyTo(mix,0);ApplyMaster();return;}
  for(int i=0;i<mix.Length;i++)if(MixTrack(i).Contains(mouse)){
   if(click)draggingLevel=i;
   float wheel=Input.mouseScrollDelta.y;
   if(wheel!=0){mix[i]=Mathf.Clamp(mix[i]+(wheel>0?5:-5),0,100);ApplyMaster();}
  }
  if(draggingLevel>=0){
   var track=MixTrack(draggingLevel);
   mix[draggingLevel]=Mathf.RoundToInt(100*Mathf.InverseLerp(track.x,track.xMax,mouse.x));
   ApplyMaster();
   if(!click&&!Input.GetMouseButton(0)){
    if(draggingLevel==2)Sound("forgeClick",.55f);
    if(draggingLevel==4&&!qa)voices[0].PlayOneShot(clips["Overseer0"],.82f*Level(4));
    draggingLevel=-1;
   }
   return;
  }
  if(!click)return;
  for(int dir=-1;dir<=1;dir+=2){
   if(Arrow(0,dir).Contains(mouse))resolution=(resolution+dir+sizes.Count)%sizes.Count;
   if(Arrow(1,dir).Contains(mouse))fullscreen=!fullscreen;
   if(Arrow(2,dir).Contains(mouse))percent=Mathf.Clamp(percent+dir*5,80,100);
  }
  if(!VideoButton(1).Contains(mouse))return;
  var sz=sizes[resolution];
  bool resize=initialResolution!=resolution||initialFull!=fullscreen;
  if(!qa){
   SaveMix("sound.");
   if(resize)SaveVideo("video.",sz,fullscreen,percent);
   else if(percent!=Mathf.RoundToInt(uiScale*100)){PlayerPrefs.SetInt("video.ui",percent);PlayerPrefs.Save();}
  }
  displayMenu=false;uiScale=percent/100f;
  if(resize)ApplyScreen(sz,fullscreen);
 }
 void DrawDisplay(){
  Emblem(12,273,140,38);Caption(322,142,220,"디스플레이",20,gold);
  Caption(642,142,340,muted?"사운드    ·    음소거 중":"사운드",20,gold);
  var sz=sizes[resolution];
  for(int i=0;i<3;i++){
   int y=185+i*115;
   Caption(275,y,275,i==0?"해상도":i==1?"화면 모드":"UI 크기",17,silver);
   Surface(new Rect(332,y+41,186,44),3);
   Text(332,y+46,186,i==0?sz.x+" × "+sz.y:i==1?fullscreen?"전체 화면":"창 모드":percent+" %",18,ivory);
   ButtonSkin(Arrow(i,-1),"‹");ButtonSkin(Arrow(i,1),"›");
  }
  for(int i=0;i<mix.Length;i++){
   Rect b=MixTrack(i);
   Caption(b.x,b.y-29,200,channels[i],17,paper);
   Caption(b.x+223,b.y-29,117,mix[i]+" %",17,gold,TextAnchor.MiddleRight);
   Bar(b.x,b.y+11,b.width,12,Level(i),i==1?gold:jade);
   Signal(6,new Rect(b.x+b.width*Level(i)-12,b.y+5,24,24));
  }
  var actual=Fitted(sz,fullscreen);
  Text(260,547,760,actual!=sz?"작업 영역에 맞춰 "+actual.x+" × "+actual.y+" 적용":"음량은 드래그 또는 휠로 조절합니다.",15,silver);
  Control(MixDefault,"음량 기본값");ButtonSkin(VideoButton(0),"취소");Control(VideoButton(1),"적용 및 저장",1);
 }
}
