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
 Rect DisplayTab=>new Rect(866,72,148,40);
 Rect VideoButton(int i)=>new Rect(312+i%2*345,538,308,50);
 Rect Arrow(int row,int dir)=>new Rect(dir<0?559:914,183+row*96,53,44);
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
 void BeginDisplay(){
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
  percent=Mathf.RoundToInt(uiScale*100);displayMenu=true;
 }
 void ScreenInput(bool click){
  if(Input.GetKeyDown(KeyCode.Escape)||click&&VideoButton(0).Contains(mouse)){displayMenu=false;return;}
  if(!click)return;
  for(int dir=-1;dir<=1;dir+=2){
   if(Arrow(0,dir).Contains(mouse))resolution=(resolution+dir+sizes.Count)%sizes.Count;
   if(Arrow(1,dir).Contains(mouse))fullscreen=!fullscreen;
   if(Arrow(2,dir).Contains(mouse))percent=Mathf.Clamp(percent+dir*5,80,100);
  }
  if(!VideoButton(1).Contains(mouse))return;
  var sz=sizes[resolution];
  if(!qa)SaveVideo("video.",sz,fullscreen,percent);
  displayMenu=false;uiScale=percent/100f;
  ApplyScreen(sz,fullscreen);
 }
 void DrawDisplay(){
  Emblem(12,256,81,45);
  Caption(312,89,500,"화면 설정",28,ivory);
  var sz=sizes[resolution];
  for(int i=0;i<3;i++){
   int y=187+i*96;
   Caption(312,y,234,i==0?"해상도":i==1?"화면 모드":"UI 크기",18,silver);
   Surface(new Rect(614,y-4,296,44),3);
   Text(614,y,296,i==0?sz.x+" × "+sz.y:i==1?fullscreen?"전체 화면":"창 모드":percent+" %",19,ivory);
   ButtonSkin(Arrow(i,-1),"‹");ButtonSkin(Arrow(i,1),"›");
  }
  var actual=Fitted(sz,fullscreen);
  Caption(312,460,674,actual!=sz?"창 테두리와 작업 영역에 맞춰 "+actual.x+" × "+actual.y+" 적용":"해상도에 따라 UI 자동 조정   ·   다음 실행에도 설정 유지",15,actual!=sz?gold:silver);
  ButtonSkin(VideoButton(0),"취소");Control(VideoButton(1),"적용 및 저장",1);
 }
}
