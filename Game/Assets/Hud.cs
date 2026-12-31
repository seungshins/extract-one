using UnityEngine;
using static UnityEngine.Mathf;
public partial class Floodline{
 readonly Color brass=new(.69f,.5f,.28f),paper=new(1,.91f,.73f),night=new(.039f,.075f,.074f,.97f);
 void Stud(float x,float y,float size,Color c){
  var old=GUI.matrix;GUI.matrix=old*Matrix4x4.TRS(new Vector3(x,y),Quaternion.Euler(0,0,45),Vector3.one);Box(-size/2,-size/2,size,size,c);GUI.matrix=old;
 }
 void Frame(float x,float y,float w,float h){
  Box(x-2,y-2,w+4,h+4,new Color(0,0,0,.48f));Box(x,y,w,h,night);
  Box(x,y,w,1,brass);Box(x,y+h-1,w,1,brass);
  foreach(float a in new[]{x,x+w-1}){
   Box(a,y,1,h,brass);
   Stud(a,y,5,gold);Stud(a,y+h,5,gold);
  }
 }
 void Text(float x,float y,float w,string s,int size,Color color,TextAnchor align=TextAnchor.MiddleCenter){
  Label(x+1,y+2,w,s,size,Color.black,align);Label(x,y,w,s,size,color,align);
 }
 void Item(int id,float x,float y,float size)=>DrawArt(Loadout.Book[id].picture,new Rect(x,y,size,size));
 void Icon(int id,float x,float y,float size)=>Pic("Relic"+id,x,y,size,size);
 void Bar(float x,float y,float w,float h,float n,Color c){
  Box(x-3,y-3,w+6,h+6,Color.black);Box(x-2,y-2,w+4,h+4,brass);
  Box(x-1,y-1,w+2,h+2,night);Box(x,y,w*Clamp01(n),h,c);
  Box(x,y,w*Clamp01(n),2,new Color(1,.91f,.72f,.42f));
  Box(x,y+h-3,w*Clamp01(n),3,new Color(0,0,0,.21f));
 }
 void Hint(string s,float x,float y,float w){
  w+=20;x=Clamp(x,w/2+10,1270-w/2);Signal(4,new Rect(x-w/2,y-4,w,45));Text(x-w/2,y+2,w,s,16,paper);
 }
 // Shared frame is authored at 2172 x 724. Insets follow the two recessed channels.
 void Vitals(float startX,float startY){
  var original=GUI.matrix;
  GUI.matrix=original*Matrix4x4.TRS(new Vector2(startX,startY),Quaternion.identity,new Vector3(.84f,.84f,1));
  const float x=0,y=0;
  float hp=Clamp01(r.hp/100),energy=Clamp01(r.energy/100);
  float pulse=.5f+.5f*Sin(Time.unscaledTime*7);
  Pic("VitalFrame",x,y,347.52f,115.84f);
  void Gauge(float top,float h,float n,Color dark,Color light){
   float start=x+85,w=239*n;
   Box(start,top,239,h,new Color(.06f,.047f,.048f));
   if(n>0){
    Box(start,top,w,h,dark);
    Box(start,top,w,h*.66f,Color.Lerp(dark,light,.56f));
    Box(start,top+1,w,h*.29f,light);
    Box(start,top+1,w,1,new Color(1,1,.88f,.48f));
    Box(start+w-Min(2,w),top,Min(2,w),h,new Color(1,.98f,.77f,.7f));
   }
   for(int i=1;i<4;i++){
    float t=start+i*59.75f;
    Box(t,top,1,h,new Color(0,0,0,.44f));Box(t-1,top,3,2,brass);
   }
  }
  Gauge(y+37,23,hp,new Color(.42f,.021f,.035f),new Color(.96f,.21f,.12f));
  Gauge(y+68,10,energy,new Color(.01f,.28f,.25f),new Color(.2f,.94f,.77f));
  if(hp<=.25f&&hp>0)LightPool(new Vector2(x+44,y+54),96,88,new Color(1,.07f,.05f,.58f*pulse));
  Text(x+85,y+33,239,CeilToInt(Clamp(r.hp,0,100))+"  /  100",17,ivory);
  GUI.matrix=original;
  if(r.bleed){Icon(4,startX+17,startY+92,35);Text(startX+58,startY+93,215,(r.gear.Count(15)>0?Key(9)+" 지혈":"붕대 없음")+"  "+CeilToInt(r.bleedLeft)+"초",16,paper,TextAnchor.MiddleLeft);}
  if(r.heal>0){
   Bar(startX+58,startY+130,120,6,r.heal/r.Treatment,gold);
   Text(startX+186,startY+117,76,(r.Treatment-r.heal).ToString("0.0")+"초",14,paper);
  }
 }
 bool AidPrompt(){
  int id=r.TutorialAid;
  if(id<0||paused||inventory)return false;
  bool bandage=id==15;
  Signal(4,new Rect(407,171,466,68));
  DrawArt(Loadout.Book[id].picture,new Rect(429,184,41,41));
  Signal(8,new Rect(479,187,65,36));
  Label(479,189,65,Key(bandage?9:13),15,night);
  Text(546,187,304,bandage?"출혈 중   ·   멈춰서 붕대 사용":"체력 부족   ·   가방에서 재생 앰플 두 번 클릭",bandage?17:14,paper);
  return true;
 }
 void Hud(){
  if(inventory){DrawBag();if(paused)Controls();return;}
  Vitals(16,0);
  if(r.hidden)Hint("은폐 중",(r.x-r.cam)/WorldSpan,Ground-206/WorldSpan,115);
  if(!results&&!paused&&!r.hidden){
   if(r.tutorialRun&&r.district==0&&!r.plant&&!r.sideRoom&&!r.Live&&r.index>0&&r.x<220&&!r.WestOpen&&r.active==null)
    Hint("반출할 물품이 없습니다   ·   오른쪽 가방에서 "+Key(10)+" 수색",640,111,465);
   else if(r.FirstDuel&&r.state==Raid.State.Open&&r.swing<=0)Hint(Key(4)+"   지금 반격",640,111,235);
   else if(r.FirstDuel&&r.Approaching){
    string parryKey=r.weapon==12?Key(6):Key(20);
    bool now=r.state==Raid.State.Wind&&r.lit;
    Hint(now?parryKey+"   지금 패링":(r.weapon<0?"맨손 패링":"패링")+"   ·   검끝이 빛날 때 "+parryKey+" 한 번   /   "+Key(8)+" 회피",640,111,now?210:455);
   }
   else if(r.FirstDuel&&!r.Enemy&&r.active==null&&r.cash==0&&r.x<235)Hint("오른쪽 가방에 다가가 "+Key(10)+" 수색",640,111,340);
   else if(r.FirstDuel&&r.cash>0&&!r.Live&&r.x>=235&&r.x<395&&r.active==null)Hint("왼쪽 입구로 반출   ·   오른쪽으로 전진",640,111,370);
   if(r.active==null&&(!r.FirstDuel||!r.Live||r.state==Raid.State.Rest)&&r.heal<=0)AidPrompt();
   if(r.radioLeft>0)Hint("증원 요청 중   "+r.radioLeft.ToString("0.0")+"초   ·   전령을 공격해 차단",640,109,398);
   else if(r.radioNotice>0&&!r.plant)Hint(r.radioStopped?"무전 차단   ·   시장 뒷골목 증원 없음":"시장 뒷골목에 사수 1명 증원",640,109,361);
  }
  if(r.blocking)Icon(3,25,151,38);
  Signal(4,new Rect(1085,29,115,42));Icon(1,1055,16,67);Text(1113,33,73,r.slots+" / "+r.gear.Capacity,16,paper);
  Icon(5,1208,23,48);
  if(Gear.Contains(mouse)&&!paused)Hint("설정",1208,87,105);
  if(Bag.Contains(mouse)&&!paused&&!inventory)Hint(Key(13)+"   가방",1112,87,155);
  if(muted)Text(1180,90,86,"무음",14,paper);
  Signal(5,new Rect(482,31,316,24));
  for(int i=0;i<4;i++){
   float node=511+i*86;bool lit=i<=r.index;
   Signal(lit?6:7,new Rect(node-9,33,18,20));
  }
  Icon(2,490+258*Clamp01(r.x/Raid.Exit),22,42);
  if(r.district>0)Text(452,57,376,Raid.Areas[r.district]+"   /   "+r.Sector,16,paper);
  else if(r.plant)Text(477,57,326,"폐수력발전소   /   "+r.Sector,16,paper);
  if(r.sideRoom){
   if(r.x<230)Hint(Key(10)+"   복도로 복귀",162,334,242);
   else if(!r.guardDown)Hint(r.Annex+"    ·    경비 제압",640,113,340);
   else if(!r.unsealed)Hint(r.x<r.safeX-100?"금고   →":r.gear.Find(r.accessKey)==null?r.Annex+" 열쇠 필요":Key(10)+"   열쇠 1개 사용",1040,344,334);
  }else if(r.AnnexNear)Hint(Key(10)+"   "+r.Annex+" 입장",640,326,312);
  else if(r.evac>0){Hint("반출 중   "+(r.ExitSeconds-r.evac).ToString("0.0"),640,112,196);Bar(548,153,184,5,r.evac/r.ExitSeconds,mint);}
  else if(r.BackDoor)Hint(Key(10)+"   "+Raid.YardNames[r.district]+" 복귀",190,310,258);
  else if(r.WestOpen&&r.x<390)Hint("←  입구 탈출",110,318,156);
  else if(r.Deep&&r.x>2130)Hint("동쪽 반출   +"+Raid.DeepPay[r.district]+" 토큰  →",1060,271,266);
  else if(r.Hall&&r.x>2130)Hint("비상 통로 탈출   →",1060,271,266);
  else if(r.district>0&&r.x>2130)Hint(r.CanCheck?Key(10)+"   "+Raid.Missions[r.district]+(r.inspection>0?"  "+r.inspection.ToString("0.0"):""):r.inspected?"기록 확보   ·   탈출 →":"야외 전장 →",1010,280,260);
  else if(r.CanCheck)Hint(r.inspection>0?"차단기 조사   "+r.inspection.ToString("0.0"):Key(10)+"   차단기 조사",1010,315,216);
  else if(r.plant&&r.x>2210)Hint("방류 수문 탈출   →",1060,271,266);
  else if(r.plant&&r.x<300&&r.index==0)Hint(r.district>0?"첫 경비 통과 후 입구 탈출 가능":"취수구 통과 후 입구 탈출 가능",310,281,305);
  else if(r.x>2210)Hint(r.inspected&&!r.report?"기록 확보   ·   수문 탈출 →":"야외 전장   →",1070,271,255);
  if(r.active!=null){
   Frame(463,106,354,161);
   if(r.left>0){
    Icon(1,611,113,58);
    Text(470,169,340,"내용 확인 중",17,paper);
    Bar(505,209,270,7,1-r.left/r.wait,gold);Text(470,223,340,"노출 중    ·    이동 시 취소",14,red);
   }else{
    Text(465,111,350,Key(13)+"   가방 관리       "+Key(10)+"   닫기",15,paper);
    for(int i=0;i<2;i++){
     int id=r.active.items[i];if(id<0)continue;float y=148+i*55;
     Item(id,486,y,47);Text(540,y+6,250,Key(i+11)+"    "+Loadout.Book[id].name+"    "+Loadout.Book[id].Cells+"칸     $"+Loadout.Book[id].price,16,paper,TextAnchor.MiddleLeft);
    }
   }
  }else if(!r.hidden&&(!r.Live||r.Range>220)){
   var nearby=r.Near();
   if(nearby!=null)CacheLabel(nearby);
   else if(r.index==0&&Abs(r.x-r.C)<72)Hint(Key(3)+"   숨기",(r.x-r.cam)/WorldSpan,Ground-229/WorldSpan,147);
  }
  if(r.full>0)Hint("빈칸 부족",640,272,145);
  if(r.usingItem!=null)Hint(r.usingItem.Info.name+"    "+r.useTime.ToString("0.0"),640,215,294);
  if(r.hp<=0){
   Frame(430,248,420,196);
   Text(430,267,420,"출격 실패",33,gold);
   Text(430,301,420,r.DefeatReport,16,ivory);
   Text(430,327,420,"전리품 손실   $ "+r.lost,20,paper);
   Text(430,354,420,"파우치   "+r.rescued+"개 창고 회수",15,mint);
   Text(430,385,420,"폐역으로 귀환 중     ·     Enter  건너뛰기",16,mint);
  }
  if(paused)Controls();
 }
 void RewardIcons(float x,float y,float progress,int tokens,int dollars,int value){
  for(int i=0;i<3;i++){
   float p=SmoothStep(0,1,Clamp01(progress*1.4f-i*.2f));
   int amount=i==0?tokens:i==1?dollars:value;
   float size=(i==1?50:40)+Sin(p*PI)*8;
   Emblem(i==0?8:i==1?7:1,x+21-size/2,y+18-size/2,size);
   Caption(x+47,y,119,(i==2?"$ ":amount>0?"+":"")+RoundToInt(amount*p).ToString("N0"),21,i==0?paper:gold);
   x+=166;
  }
 }
 void DepartureFilm(Matrix4x4 basis){
  float t=arrival;
  GUI.matrix=basis;
  float left=-95-74*t;
  if(r.outdoor)YardFloor(new Rect(left,-100,1680,946));
  else DrawDock(-left,-1);
  Box(0,0,1280,720,new Color(.015f,.048f,.05f,.34f));
  float gate=1130-104*t;
  Pic("EvacGate",gate-121,Ground-270,242,277);
  LightPool(new Vector2(gate,Ground-90),178,235,new Color(1,.68f,.27f,.44f+.12f*Sin(t*6)));
  if(t<1.86f)Actor(false,t);
  float flare=Exp(-Pow((t-1.84f)*7,2));
  LightPool(new Vector2(gate,Ground-105),220+flare*400,265+flare*220,new Color(1,.86f,.53f,flare));
  for(int i=0;i<24;i++){
   float p=Repeat(t*.64f+i*.137f,1);
   Box(gate-70+Sin(i*19)*95-p*65,Ground-p*220,3,3,new Color(1,.79f,.38f,Sin(PI*p)*.8f));
  }
  Box(0,0,1280,72,Color.black);Box(0,648,1280,72,Color.black);
  Text(0,17,1280,"ACT "+(r.district+1)+"    "+Raid.Areas[r.district]+"     →     폐역",19,paper);
  float y=141+34*(1-SmoothStep(0,1,t*2));
  Surface(new Rect(341,y,598,132),3,15);
  Text(390,y+7,500,"반출 성공",23,mint);
  RewardIcons(398,y+51,Clamp01((t-.28f)/1.6f),r.tokenGain,r.dollarGain,r.cash);
  Caption(394,y+90,135,r.inspected?"조사 완료":"획득 토큰",13,silver,TextAnchor.MiddleCenter);
  Caption(560,y+90,135,"현금 수익",13,silver,TextAnchor.MiddleCenter);
  Caption(726,y+90,165,"창고 보관 가치",13,silver,TextAnchor.MiddleCenter);
  Text(985,667,235,"Enter    건너뛰기",15,silver);
  Box(0,0,1280,720,new Color(0,0,0,SmoothStep(0,1,(t-2.93f)/.32f)));
  if(paused)Controls();
 }
 void Controls(){
  Box(0,0,1280,720,new Color(0,0,0,.57f));
  if(wiping){ResetPrompt();return;}
  Surface(new Rect(218,45,844,638),0,24);
  Control(KeyTab,"키 변경",!displayMenu&&!resetPage?2:0);
  Control(DisplayTab,"디스플레이 및 사운드",displayMenu?2:0);
  Control(ResetTab,"초기화",resetPage?2:0);
  if(displayMenu){DrawDisplay();return;}
  if(resetPage){
   Emblem(11,600,187,80);
   Text(272,285,736,"게임 진행 초기화",25,gold);
   Text(272,346,736,"출격 기록과 창고, 재화, 임무, 시설을 모두 삭제합니다.",18,paper);
   Text(272,386,736,"키 변경과 디스플레이 및 사운드 설정은 유지됩니다.",16,silver);
   Control(ResetBack,"돌아가기",2);Control(ResetAction,"진행 초기화…");return;
  }
  Text(310,113,660,edit<0?"항목 선택 후 새 키 입력   ·   중복 키는 서로 교환   ·   Esc 닫기":"새 키를 누르세요     /     Esc 취소",15,gold);
  for(int i=0;i<keys.Length;i++){
   Rect row=Row(i);bool focus=row.Contains(mouse)||edit==i;
   if(focus)Box(row.x,row.y,row.width,row.height,new Color(.26f,.29f,.22f));
   Text(row.x+16,row.y+3,187,actions[i],16,paper,TextAnchor.MiddleLeft);
   Control(new Rect(row.x+208,row.y+4,149,32),edit==i?"…":Key(i),edit==i?1:focus?2:3,true,15);
  }
  Text(236,562,808,home?"화면·소리 설정과 키 배정은 진행 초기화 후에도 유지됩니다.":"재시작하면 반출하지 않은 물품을 잃습니다.",14,paper);
  for(int i=0;i<3;i++){
   Rect b=Button(i);
   Control(b,i==0?"키 기본값 복원":i==1?"계속하기":"게임 종료",i==1?1:0);
  }
 }
}
