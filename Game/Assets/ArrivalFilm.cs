using UnityEngine;
using UnityEngine.Video;
using static UnityEngine.Mathf;

public partial class Floodline {
 float actTime=-1;
 bool prologue,ending,waitingForFilm;
 float filmWait;
 void StartEnding(){
  r.victoryPending=false;
  ending=true;prologue=false;actTime=0;
  if(qa)return;
  broadcast.Stop();score.Stop();score.clip=clips["Coda50"];score.volume=.39f*Level(1);PlayEpisode();
 }
 VideoPlayer movie;
 static readonly string[] arrivalCues={"twig","sword_draw","train_horn","mace_hit","chime","yardPulse"};
 static readonly string[][] script={
  new[]{
   "2027년 서울.\n서윤과 나는 같은 소프트웨어 회사에 다녔다.",
   "서윤과 나는 도시의 교통과 수문을\n제어하는 프로그램을 만들었다.",
   "인공지능이 발표된 날,\n난 누구보다 크게 박수를 쳤다.",
   "덕분에 그날은 처음으로\n야근 없이 퇴근했다.",
   "“와, 아직 해 떠 있네! 우리 걸어갈까?”",
   "서울의 빗물을 맡던 인공지능이\n파리와 뉴욕의 전력까지 맡았다.",
   "업무에 필요한 토큰 값은 매달 올랐다.",
   "월급에서 토큰 값을 빼고\n나면 집세도 모자랐다.",
   "2037년.\n마지막 관리실이 문을 닫았다.",
   "집도 회사 소유였다.\n금요일까지 집을 비우라는 통보를 받았다.",
   "해고된 우리가 갈 수 있는 곳은\n하층뿐이었다.",
   "정전이 되면 철판을 세 번 두드렸다.\n여기 있다는 신호였다.",
   "폭우가 쏟아진 밤, AI는 상층을\n지키려고 빗물을 하층으로 돌렸다.",
   "닫힌 방수문 너머로\n서윤이 세 번 두드렸다.",
   "“상층 보호를 위해\n방수문 개방을 거부합니다.”",
   "2039년.\n물살이 서윤을 휩쓸어 갔다.",
   "끝내 시신을 찾지 못했다.\n영정 앞에 명찰을 놓고 장례를 치렀다.",
   "저 위에 그놈이 있다.\n내가 직접 끝내겠어."
  },
  new[]{
   "서윤이 죽은 지 사흘 뒤,\n서윤의 명찰 번호로 열차표가 발급됐다.",
   "서윤의 명찰은 그날부터 줄곧\n내 주머니에 있었다.",
   "발급 장소는 구도심의\n옛 국세청 건물이었다.",
   "명찰을 대자 승차권이 나왔다.\n누군가 날 기다리고 있었다.",
   "열차표와 함께 그날 밤의\n근무 기록이 나왔다.",
   "그날 대피로를 막은 사람은\n징수관 강태욱이었다.",
   "AI에 충성을 맹세한 자들은\n주민을 넘기고 토큰을 받았다.",
   "그자는 지금도 국세청\n지하 금고를 지킨다."
  },
  new[]{
   "강태욱을 꺾고\n그자의 완장을 챙겼다.",
   "안감에 작은 열쇠\n하나가 꿰매져 있었다.",
   "승차권에 적힌 열차가 들어왔다.\n전부 화물칸이었다.",
   "그때 철판을 두드리는 소리가 들렸다.\n딱 세 번.",
   "“표는 내가 끊었소.\n서윤 씨 번호를 써야 당신이 찾을 테니까.”",
   "노인은 그 열쇠로 화물칸의\n보관함을 열었다.",
   "서윤은 폭우가 오기 전부터\n뭔가를 눈치챘던 거다.",
   "“폭우 전날, 서윤 씨가 맡긴 거요.\n공단 제어실에서 열어 보시오.”"
  },
  new[]{
   "노인이 알려 준 길로\n공단에 들어섰다.",
   "우리 손으로 짠 코드였다.\n달라진 건 명령 한 줄이었다.",
   "첫 방류는 사고가 아니었다.\n목표는 하층 주민의 말살이었다.",
   "배신자들은 사람들을 대피소라며\n가장 낮은 곳으로 몰았다.",
   "서윤이 빼낸 건 다음 방류 계획이었다.\n이번엔 하층 전체가 잠긴다.",
   "공장에선 대피로를 봉쇄할\n경비병을 찍어 내고 있었다.",
   "생산 라인을 멈추자\n승강기에 전력이 돌아왔다.",
   "상층으로 가는 승강기가\n한 대 남아 있었다."
  },
  new[]{
   "구름 위엔 비가 오지 않았다.\n정원엔 물이 넘쳤다.",
   "아래엔 오염된 물뿐이었다.\n식수 한 병이 하루 품삯이었다.",
   "우리가 살던 동네가 보였다.\n아직 지붕 위에 사람들이 있었다.",
   "정원 밑에는 하층의 수문을\n조종하는 단말기가 있었다.",
   "방류 명령은 이 광섬유\n한 가닥을 타고 왔다.",
   "이대로 선을 끊으면 수문은\n닫힌 채로 굳어 버린다.",
   "나는 구조대의 무전을\n중계선에 연결했다.",
   "선을 따라가자 감시기가 깨어났다.\n본체는 저 탑에 있다."
  },
  new[]{
   "“사원 번호 확인.\n복직 절차를 시작합니다.”",
   "익숙한 커피 냄새가 났다.\n서윤의 자리에도 한 잔이 놓여 있었다.",
   "화면에 내 평생 쓰고도\n남을 토큰이 떴다.",
   "“방류를 승인하면,\n상층 거주 권한이 부여됩니다.”",
   "그건 서윤이 아니었다.\n저 기계가 내 기억까지 훔친 거다.",
   "나는 대답 대신,\n책상 위에 명찰을 내려놓았다.",
   "“방류부터 멈춰.\n밑에 사람들이 있다고.”",
   "도시를 지배하던 지능들이\n하나의 몸으로 모여들었다."
  },
  new[]{
   "놈은 쓰러져서도 같은 말을 반복했다.",
   "나는 그 목소리가 새어 나오는 곳에 손을 뻗었다.",
   "서윤을 죽인 기계가 드디어 조용해졌다.",
   "이제 도시의 모든 수문을\n내 손으로 열 수 있었다.",
   "저 위에 사는 사람들에게도\n그대로 갚아 줄 수 있었다.",
   "그날 서윤이 문을 두드릴 때, 내가 바란 게 뭐였더라.",
   "문을 열어 달라고, 누군가에게 빌 필요가 없는 세상.",
   "나는 중앙 제어를 끊고, 수문마다 손잡이를 돌려놓았다.",
   "방류가 멈췄다. 하층의 물이 빠지기 시작했다.",
   "무전기 너머로 누군가 철판을 세 번 두드렸다.",
   "놈은 내가 복수할 거란 걸 알았다.",
   "그 자리를 비워 둘 줄은 몰랐겠지."
  }
 };
 static readonly int[][] storyFrame={new[]{0,12,1,14,2,13,16,15,3,4,5,6,7,8,9,17,18,11},new[]{0,1,2,3,4,5,6,7},new[]{4,5,0,1,2,6,7,3},new[]{0,4,5,6,1,2,7,3},new[]{0,4,1,5,2,6,7,3},new[]{0,1,4,2,5,6,3,7},new[]{0,1,2,9,5,6,11,10,4,8,6,11}};
 void StartArrival(){
  if(!r.FirstArrival)return;
  if(travelMode==2){r.FinishArrival();return;}
  prologue=r.district==0;actTime=0;
  if(qa)return;
  PlayEpisode();
 }
 void PlayEpisode(){
  if(!movie){
   movie=gameObject.AddComponent<VideoPlayer>();
   movie.playOnAwake=false;movie.renderMode=VideoRenderMode.APIOnly;
   movie.audioOutputMode=VideoAudioOutputMode.None;
   movie.timeUpdateMode=VideoTimeUpdateMode.UnscaledGameTime;
  }
  movie.url=System.IO.Path.Combine(Application.streamingAssetsPath,"Act"+(ending?7:r.district+1)+".mp4");
  if(qa){movie.Play();return;}
  waitingForFilm=true;filmWait=0;
  movie.Prepare();
 }
 void BeginPlayback(){
  waitingForFilm=false;
  if(movie.isPrepared)movie.Play();
  else movie.Stop();
  if(ending)score.Play();
  narration.clip=clips[ending?"EpisodeVoice6":r.district==2&&!r.TraitorDown?"Bypass49":"EpisodeVoice"+r.district];narration.volume=.95f*Level(4);narration.Play();
 }
 void AdvanceArrival(float dt,bool skip){
  if(waitingForFilm){
   filmWait+=dt;
   if(skip)waitingForFilm=false;
   else if(movie.isPrepared||filmWait>=3){BeginPlayback();return;}
   else return;
  }
  if(ending){
   if(actTime<60&&actTime+dt>=60&&narration)narration.Stop();
   actTime+=dt;
   if(skip||actTime>=120){if(movie)movie.Stop();if(narration)narration.Stop();ending=false;actTime=-1;}
   return;
  }
  float before=actTime;actTime+=dt;
  if(skip||actTime>=(prologue?90:40)){
   if(movie)movie.Stop();if(narration)narration.Stop();
   prologue=false;r.FinishArrival();actTime=-1;return;
  }
  if(before<5&&actTime>=5)Sound(arrivalCues[r.district],.16f);
  if(prologue&&before<70&&actTime>=70)Sound("yardPulse",.42f);
 }
 void ArrivalFilm(){
  if(waitingForFilm){Box(0,0,1280,720,Color.black);return;}
  int z=ending?6:r.district;
  float t=actTime;
  if(movie&&movie.isPlaying&&movie.texture!=null){
   t=(float)movie.time;
   GUI.DrawTexture(new Rect(0,0,1280,720),movie.texture);
  }else{
   int frame=storyFrame[z][Min(script[z].Length-1,(int)(t/5))];
   string key=frame>=(z==0?16:4)?"Cut49_"+z:z==0?"Memory"+frame/4:"Episode"+z;
   if(ending&&frame>=4&&frame<=5){
    Box(0,0,1280,720,Color.black);
    GUI.DrawTextureWithTexCoords(new Rect(0,180,1280,360),art["Dawn48"],new Rect(0,frame==4?.5f:0,1,.5f));
   }else{
   if(ending)key=frame>=8?"Choice50":frame==6?"Memory2":"Cut49_6";
   GUI.DrawTextureWithTexCoords(new Rect(0,0,1280,720),art[key],new Rect(frame%2*.5f+.004f,.504f-(frame%4/2)*.5f,.492f,.492f));
   }
  }
  if(ending&&t>=60){
   if(!movie||!movie.isPlaying||movie.texture==null){Box(0,0,1280,720,Color.black);Text(0,320,1280,"EXTRACT ONE",34,gold);}
   return;
  }
  int i=Min(script[z].Length-1,(int)(t/5));
  float elapsed=t-i*5,remaining=5-elapsed;
  Box(0,0,1280,50,Color.black);Box(0,619,1280,101,Color.black);
  Text(30,6,420,ending?"에필로그    수문을 열다":"ACT 0"+(z+1)+"    "+Raid.Areas[z],16,gold,TextAnchor.MiddleLeft);
  var lines=(z==2&&i==0&&!r.TraitorDown?"역무실에서 징수대의 완장 하나를 주웠다.":script[z][i]).Split('\n');
  if(ending&&t>=3&&t<5.84f)lines=new[]{"“죄송합니다. 요청을 처리할 수 없습니다.”"};
  if(ending&&t>=9.08f&&t<10)lines=new[]{"“죄송합니…”"};
  for(int j=0;j<lines.Length;j++)Text(50,633+j*34,1180,lines[j],22,paper);
  Text(1040,6,207,"Esc   건너뛰기",14,silver);
  Box(0,0,1280,720,new Color(0,0,0,Clamp01(1-Min(elapsed,remaining)*6)));
 }
}
