using UnityEngine;
using System.Collections.Generic;
public partial class Floodline{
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
 void RestoreDisplay(){
  uiScale=Mathf.Clamp(PlayerPrefs.GetInt("video.ui",100),80,100)/100f;
  if(!PlayerPrefs.HasKey("video.w"))return;
  int w=PlayerPrefs.GetInt("video.w"),h=PlayerPrefs.GetInt("video.h");
  if(w>0&&h>0&&w<=Display.main.systemWidth&&h<=Display.main.systemHeight)
   Screen.SetResolution(w,h,PlayerPrefs.GetInt("video.full")==1?FullScreenMode.FullScreenWindow:FullScreenMode.Windowed);
 }
 void BeginDisplay(){
  sizes.Clear();
  int w=Display.main.systemWidth,h=Display.main.systemHeight;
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
  if(!qa){
  PlayerPrefs.SetInt("video.w",sz.x);PlayerPrefs.SetInt("video.h",sz.y);
  PlayerPrefs.SetInt("video.full",fullscreen?1:0);PlayerPrefs.SetInt("video.ui",percent);
  PlayerPrefs.Save();}
  displayMenu=false;uiScale=percent/100f;
  Screen.SetResolution(sz.x,sz.y,fullscreen?FullScreenMode.FullScreenWindow:FullScreenMode.Windowed);
 }
 void DrawDisplay(){
  Caption(312,89,500,"화면 설정",28,ivory);
  var sz=sizes[resolution];
  for(int i=0;i<3;i++){
   int y=187+i*96;
   Caption(312,y,234,i==0?"해상도":i==1?"화면 모드":"UI 크기",18,silver);
   Text(614,y,296,i==0?sz.x+" × "+sz.y:i==1?fullscreen?"전체 화면":"창 모드":percent+" %",19,ivory);
   ButtonSkin(Arrow(i,-1),"‹");ButtonSkin(Arrow(i,1),"›");
  }
  Caption(312,460,674,"해상도에 맞춰 자동으로 조절된 크기를 100%로 표시합니다.",15,silver);
  ButtonSkin(VideoButton(0),"취소");ButtonSkin(VideoButton(1),"적용 및 저장");
 }
}
