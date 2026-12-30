using UnityEngine;
using static UnityEngine.Mathf;

public partial class Floodline {
 const float ActDuration=8;
 float actTime=-1;
 bool prologue;
 static readonly string[] memories={
  "그날도 나는 지각이었다.\n커피를 쏟은 소매로 사원증을 닦았다.",
  "회사가 처음 AI를 발표한 날,\n우리는 기립 박수를 쳤다.",
  "“야, 해가 아직 떠 있어.”\n그날은 둘이서 집까지 걸었다.",
  "이듬해엔 옆자리 책상이 사라졌다.\n커피 잔이 남긴 동그란 얼룩까지.",
  "마지막 업무는 내 일을 넘겨주는 일이었다.\n나는 승인 칸에 서명했다.",
  "그날 저녁, 집 앞에서 사원증을 세 번 찍었다.\n문은 끝내 열리지 않았다.",
  "우리가 밀려난 곳엔 비가 오지 않아도 물이 찼다.\n상층 정원에 물을 대는 날이면.",
  "펌프실 유리 너머로 네가 철문을 세 번 두드렸다.\n나는 레버를 당겼다. 또 당겼다.",
  "“상층 급수 우선. 수동 조작을 거부합니다.”",
  "2077년. 이제 AI가 인간을 지배한다.",
  "오늘 물이 빠진 자리에서 네 사원증을 주웠다.",
  "문을 잠근 놈이 저 위에 있다.\n이번엔 내가 올라간다."
 };
 static readonly string[] memoryArt={"Horizon2","SkyGarden","SkyGarden","Horizon2","Horizon8","Horizon3","Horizon0","Horizon1","Horizon1","Horizon8","Horizon0","SkyGarden"};
 void Opening(){
  int i=Clamp((int)(actTime/5),0,11);
  float u=Repeat(actTime,5)/5;
  var a=art[memoryArt[i]];
  float h=Max(720,1280f*a.height/a.width)*(1.06f+.05f*u),w=h*a.width/a.height;
  Box(0,0,1280,720,Color.black);
  float fade=Clamp01(Min(u*6,(1-u)*7));
  if(i!=9)GUI.DrawTexture(new Rect((1280-w)*(.35f+.3f*u),(720-h)*.5f,w,h),a,ScaleMode.StretchToFill);
  Box(0,0,1280,720,new Color(0,0,0,1-.34f*fade));
  Box(0,0,1280,78,Color.black);Box(0,642,1280,78,Color.black);
  var old=GUI.color;GUI.color=new Color(1,1,1,fade);
  string[] lines=memories[i].Split('\n');
  for(int j=0;j<lines.Length;j++)Text(90,335+j*44-(lines.Length-1)*22,1100,lines[j],i==9?33:25,i==9?gold:paper);
  GUI.color=old;Text(1040,16,207,"Esc   건너뛰기",14,silver);
 }
 static readonly string[] chapterLines={
  "물에 잠긴 숲 위로, 꺼지지 않는 도시가 보였다.",
  "마지막 주민이 떠난 뒤에도 징수청은 문을 열었다.",
  "승객은 없었다. 화물칸 안에서 누군가 신호를 보냈다.",
  "멈춘 줄 알았던 공장이 밤새 병사를 찍어 내고 있었다.",
  "구름 위의 정원에는 발자국이 하나도 없었다.",
  "도시의 심장이 내 이름을 불렀다."
 };
 static readonly string[] arrivalCues={"twig","sword_draw","train_horn","mace_hit","chime","yardPulse"};
 void StartArrival(){
  if(!r.FirstArrival)return;
  if(travelMode==2){r.FinishArrival();return;}
  prologue=r.district==0;actTime=0;
 }
 void AdvanceArrival(float dt,bool skip){
  float before=actTime;actTime+=dt;
  if(prologue&&!skip){
   if(before<40&&actTime>=40)Sound("yardPulse",.42f);
   if(actTime>=60){prologue=false;actTime-=60;}
   return;
  }
  if(skip)prologue=false;
  if(skip||actTime>=ActDuration){r.FinishArrival();actTime=-1;return;}
  if(before<2.5f&&actTime>=2.5f)Sound(arrivalCues[r.district],.42f);
  if(actTime>=3&&actTime<5.5f&&(int)(before*4)!=(int)(actTime*4))Sound("stepB",.19f);
 }
 void ArrivalFilm(){
  if(prologue){Opening();return;}
  float t=actTime;int z=r.district;
  var basis=GUI.matrix;
  var tint=z==3?new Color(1,.52f,.1f):z==5?new Color(.78f,.54f,1):z==4?new Color(1,.72f,.84f):gold;
  bool run=t>=2.5f&&t<5.5f;
  if(run){
   float q=t-2.5f;
   GUI.matrix=basis*Matrix4x4.Translate(new Vector3(-170,-157))*Matrix4x4.Scale(new Vector3(1.29f,1.29f,1));
   DrawDock(86+q*121,q*318);
   Box(0,0,1280,720,new Color(.025f,.024f,.05f,.27f));
   if(z==2)Pic("TransferTrain",1150-q*720,132,1342,438);
   if(z==3)Pic("Detonation",820,221,365,365,4,4,Clamp((int)((q-.6f)*11),0,15),false,new Color(1,1,1,Clamp01((q-.6f)*7)));
   if(z==4||z==5)Pic("SentryDrone",1120-q*316,234+Sin(q*3)*31,180,148);
   GUI.matrix*=Matrix4x4.Translate(new Vector3(129+q*77,0));
   Actor(false,q*1.37f/3);
   GUI.matrix=basis;
  }else{
   DrawDock(t<2.5f?10+t*102:490-(t-5.5f)*186,-1);
   if(t>=5.5f){
    float q=t-5.5f;
    GUI.matrix=basis*Matrix4x4.Translate(new Vector3(125+q*34-(r.x-r.cam),0));
    Actor(false);GUI.matrix=basis;
   }
  }
  // Wind, convection and falling sparks in front of the camera.
  for(int i=0;i<52;i++){
   float depth=.35f+Repeat(i*.618f,1);
   float x=Repeat(i*137.2f-t*depth*(run?295:58)+12*Sin(i+t*3),1280);
   float y=Repeat(i*89.7f+(z==3||z==5?-1:1)*depth*t*(z==1?180:42),720);
   float a=.38f+.26f*Sin(i*5+t*3);
   LightPool(new Vector2(x,y),depth*9,depth*(z==1?24:7),new Color(tint.r,tint.g,tint.b,a));
  }
  Box(0,0,1280,69,Color.black);Box(0,651,1280,69,Color.black);
  if(t<2.5f){
   Box(0,0,1280,720,new Color(.02f,.025f,.045f,.47f));
   Text(340,264,600,"A C T    0"+(z+1),19,tint);
   Text(260,308,760,Raid.Areas[z],54,Color.white);
  }
  if(t>2.65f&&t<7.65f)Text(110,667,1060,chapterLines[z],18,paper);
  Text(1040,16,207,"Esc   건너뛰기",14,silver);
  Box(0,0,1280,720,new Color(0,0,0,Clamp01(Max(1-t*2.3f,1-Abs(t-2.5f)*5,1-Abs(t-5.5f)*7,(t-7.42f)*1.8f))));
 }
}
