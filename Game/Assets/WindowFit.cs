using UnityEngine;
using System.Collections;
using System.Runtime.InteropServices;
using V2=UnityEngine.Vector2Int;
using static UnityEngine.Mathf;
public partial class Floodline{
 static V2 FitArea(V2 requested,int w,int h){
  float ratio=Min(1f,Min(Max(1,w)/(float)Max(1,requested.x),Max(1,h)/(float)Max(1,requested.y)));
  return new V2(Max(1,FloorToInt(requested.x*ratio)),Max(1,FloorToInt(requested.y*ratio)));
 }
 static V2 Fitted(V2 request,bool full){
  var display=Screen.mainWindowDisplayInfo;
  int w=display.width>0?display.width:Display.main.systemWidth;
  int h=display.height>0?display.height:Display.main.systemHeight;
  if(full)return FitArea(request,w,h);
  RectInt area=display.workArea;
  return FitArea(request,(area.width>0?area.width:w)-48,(area.height>0?area.height:h)-96);
 }
 Coroutine fitting;
 void ApplyScreen(V2 request,bool full){
  if(fitting!=null){StopCoroutine(fitting);fitting=null;}
  var sz=Fitted(request,full);
  Screen.SetResolution(sz.x,sz.y,full?FullScreenMode.FullScreenWindow:FullScreenMode.Windowed);
  if(!full)fitting=StartCoroutine(PlaceWindow());
 }
 IEnumerator PlaceWindow(){
  for(int i=0;i<3;i++)yield return null;
  if(Screen.fullScreen)yield break;
  var info=Screen.mainWindowDisplayInfo;
  var area=info.workArea;
  if(area.width<=0||area.height<=0)area=new RectInt(0,0,info.width,info.height);
  var fit=Fitted(new V2(Screen.width,Screen.height),false);
  if(fit.x<Screen.width||fit.y<Screen.height){
   Screen.SetResolution(fit.x,fit.y,FullScreenMode.Windowed);
   for(int i=0;i<3;i++)yield return null;
  }
  if(Screen.fullScreen)yield break;
#if UNITY_STANDALONE_WIN && !UNITY_EDITOR
  if(CenterNative()){fitting=null;yield break;}
#endif
  var pos=new V2(area.x+(area.width-Screen.width)/2,area.y+(area.height-Screen.height)/2);
  yield return Screen.MoveMainWindowTo(in info,pos);
  fitting=null;
 }
#if UNITY_STANDALONE_WIN && !UNITY_EDITOR
 [StructLayout(LayoutKind.Sequential)] struct BoundsPx{public int left,top,right,bottom;}
 [StructLayout(LayoutKind.Sequential)] struct MonitorPx{public int size;public BoundsPx monitor,work;public int flags;}
 [DllImport("user32.dll")] static extern bool GetWindowRect(System.IntPtr hwnd,out BoundsPx rect);
 [DllImport("user32.dll")] static extern System.IntPtr MonitorFromWindow(System.IntPtr hwnd,int flags);
 [DllImport("user32.dll",EntryPoint="GetMonitorInfoW")] static extern bool MonitorWork(System.IntPtr monitor,ref MonitorPx info);
 [DllImport("user32.dll")] static extern bool SetWindowPos(System.IntPtr hwnd,System.IntPtr after,int x,int y,int width,int height,int flags);
 static bool CenterNative(){
  using var process=System.Diagnostics.Process.GetCurrentProcess();
  var hwnd=process.MainWindowHandle;
  var m=new MonitorPx{size=Marshal.SizeOf<MonitorPx>()};
  if(hwnd==System.IntPtr.Zero||!GetWindowRect(hwnd,out var b)||!MonitorWork(MonitorFromWindow(hwnd,2),ref m))return false;
  var a=m.work;
  int w=b.right-b.left,h=b.bottom-b.top;
  int frameX=Max(0,w-Screen.width),frameY=Max(0,h-Screen.height);
  var client=FitArea(new V2(Screen.width,Screen.height),a.right-a.left-frameX,a.bottom-a.top-frameY);
  w=client.x+frameX;h=client.y+frameY;
  int x=a.left+(a.right-a.left-w)/2,y=a.top+(a.bottom-a.top-h)/2;
  return SetWindowPos(hwnd,System.IntPtr.Zero,x,y,w,h,0x14);
 }
#endif
}
