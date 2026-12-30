using UnityEngine;
using UnityEngine.Video;
using static UnityEngine.Mathf;

public partial class Floodline {
 float actTime=-1;
 bool prologue;
 VideoPlayer movie;
 static readonly string[] arrivalCues={"twig","sword_draw","train_horn","mace_hit","chime","yardPulse"};
 static readonly string[][] script={
  new[]{
   "2068년 서울. 서윤과 나는\n배수 회사에 다녔다.",
   "AI가 공개된 날,\n난 누구보다 크게 박수를 쳤다.",
   "“와, 아직 해가 떠 있네! 우리 걸어갈까?”",
   "서울의 빗물을 맡던 AI가\n파리와 뉴욕의 전력까지 맡았다.",
   "어느새 수문 하나 여는 데도\nAI의 허락이 필요했다.",
   "2075년, 마지막 관리실이 문을 닫았다.\n우린 해고됐다.",
   "집도 회사 거였다.\n금요일까지 비우라고 했다.",
   "남은 돈으로 갈 수 있는 곳은\n하층뿐이었다.",
   "우린 거기서\n낡은 펌프를 고치며 살았다.",
   "폭우가 쏟아진 밤, AI는 상층을 지키려고\n빗물을 하층으로 돌렸다.",
   "방수문이 닫혔다.\n서윤이 유리창을 세 번 두드렸다.",
   "“상층 보호를 위해\n방수문 개방을 거부합니다.”",
   "2077년. 이제 AI가 인간을 지배한다.\n내게 남은 건 서윤의 명찰뿐이다.",
   "저 위에 그놈이 있다.\n내가 직접 끝내겠어."
  },
  new[]{
   "침수림에서 그날의 방류 기록을 건졌다.",
   "서윤이 죽고 사흘 뒤, 누가 서윤의 명찰로\n구도심에 들어갔다.",
   "출입 기록은 폐쇄된 징수청에서 끊겼다.",
   "명찰을 대자 승차권이 나왔다.\n서윤이 남긴 걸까?"
  },
  new[]{
   "승차권에 적힌 열차가 들어왔다.\n전부 화물칸이었다.",
   "그때 철판을 두드리는 소리가 들렸다.\n딱 세 번.",
   "“명찰 번호는 내가 썼소.\n당신이 찾아올 거라더군.”",
   "“서윤 씨가 맡긴 거요.\n공단 제어실에서 열어 보시오.”"
  },
  new[]{
   "노인이 알려 준 길로 공단에 들어섰다.",
   "서윤이 빼낸 건 다음 방류 계획이었다.\n이번엔 하층 전체가 잠긴다.",
   "공장에선 대피로를 봉쇄할\n경비병을 찍어 내고 있었다.",
   "상층으로 가는 승강기가 한 대 남아 있었다."
  },
  new[]{
   "구름 위엔 비가 오지 않았다.\n정원엔 물이 넘쳤다.",
   "우리가 살던 동네가 보였다.\n아직 지붕 위에 사람들이 있었다.",
   "방류 명령은 이 광섬유 한 가닥을 타고 왔다.",
   "선을 따라가자 감시기가 깨어났다.\n본체는 저 탑에 있다."
  },
  new[]{
   "“정시 출근이군요.”",
   "익숙한 커피 냄새가 났다.\n서윤의 자리에도 한 잔이 놓여 있었다.",
   "“다시 일하고 싶으십니까?”",
   "“방류부터 멈춰!”"
  }
 };
 static readonly int[] storyFrame={0,1,2,12,14,3,4,5,6,7,8,9,10,11};
 static readonly float[] beats={0,4,8,12,16,20,24,28,32,36,41,46,51,56,60};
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
  movie.url=System.IO.Path.Combine(Application.streamingAssetsPath,"Act"+(r.district+1)+".mp4");
  movie.Play();
  if(qa)return;
  narration.clip=clips["EpisodeVoice"+r.district];narration.volume=.95f*Level(4);narration.Play();
 }
 void AdvanceArrival(float dt,bool skip){
  float before=actTime;actTime+=dt;
  if(skip||actTime>=(prologue?60:20)){
   if(movie)movie.Stop();if(narration)narration.Stop();
   prologue=false;r.FinishArrival();actTime=-1;return;
  }
  if(before<5&&actTime>=5)Sound(arrivalCues[r.district],.16f);
  if(prologue&&before<46&&actTime>=46)Sound("yardPulse",.42f);
 }
 void ArrivalFilm(){
  int z=r.district;
  float t=actTime;
  if(movie&&movie.isPlaying&&movie.texture!=null&&Abs((float)movie.time-actTime)<.20f){
   t=(float)movie.time;
   GUI.DrawTexture(new Rect(0,0,1280,720),movie.texture);
  }else{
   int j=0;
   if(z==0)while(j<13&&t>=beats[j+1])j++;
   else j=Min(3,(int)(t/5));
   int frame=z==0?storyFrame[j]+((j==3||j==4)&&t>=beats[j]+2?1:0):j;
   string key=z==0?"Memory"+frame/4:"Episode"+z;
   GUI.DrawTextureWithTexCoords(new Rect(0,0,1280,720),art[key],new Rect(frame%2*.5f+.004f,.504f-(frame%4/2)*.5f,.492f,.492f));
  }
  int i=0;
  if(z==0)while(i<13&&t>=beats[i+1])i++;
  else i=Min(3,(int)(t/5));
  float elapsed=t-(z==0?beats[i]:i*5);
  float remaining=(z==0?beats[i+1]:i*5+5)-t;
  Box(0,0,1280,50,Color.black);Box(0,619,1280,101,Color.black);
  Text(30,6,420,"ACT 0"+(z+1)+"    "+Raid.Areas[z],16,gold,TextAnchor.MiddleLeft);
  var lines=script[z][i].Split('\n');
  for(int j=0;j<lines.Length;j++)Text(50,633+j*34,1180,lines[j],22,paper);
  Text(1040,6,207,"Esc   건너뛰기",14,silver);
  Box(0,0,1280,720,new Color(0,0,0,Clamp01(1-Min(elapsed,remaining)*6)));
 }
}
