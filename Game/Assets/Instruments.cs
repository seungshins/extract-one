using UnityEngine;
using static UnityEngine.Mathf;
public partial class Floodline{
 void Emblem(int i,float x,float y,float size){
  if(i==7||i==8)Pic("Currency",x,y,size,size,2,1,i==8?0:1);
  else Pic("StationIcons",x,y,size,size,4,4,i);
 }
 void Wallet(){
  Emblem(8,873,38,43);Caption(920,43,72,r.tokens.ToString("N0"),17,paper);
  Emblem(7,997,34,51);Caption(1054,43,130,r.dollars.ToString("N0"),17,gold);
 }
 void Surface(Rect b,int tile,float edge=10,float light=1){
  edge=Min(edge,Min(b.width,b.height)*.36f);
  float U(int i)=>i==0?.002f:i==1?.12f:i==2?.88f:.998f;
  float Cut(int i,float len)=>i==0?0:i==1?edge:i==2?len-edge:len;
  GUI.color=new Color(light,light,light);
  for(int j=0;j<3;j++)for(int i=0;i<3;i++){
   float x=Cut(i,b.width),y=Cut(j,b.height);
   GUI.DrawTextureWithTexCoords(new Rect(b.x+x,b.y+y,Cut(i+1,b.width)-x,Cut(j+1,b.height)-y),art["Enamel"],
    new Rect((tile%2+U(i))*.5f,1-(tile/2+U(j+1))*.5f,(U(i+1)-U(i))*.5f,(U(j+1)-U(j))*.5f));
  }
  GUI.color=Color.white;
 }
 void Control(Rect b,string label,int tile=0,bool enabled=true,int size=16){
  bool hot=enabled&&b.Contains(mouse);
  bool down=hot&&Input.GetMouseButton(0);
  if(down)b.y+=2;
  Surface(b,enabled?tile:3,10,!enabled?.61f:down?.81f:hot?1.17f:1);
  if(hot)Rim(Inset(b,2),gold);
  Label(b.x,b.center.y-(size+15)/2f,b.width,label,size,!enabled?silver*.83f:tile==1||tile==2?night:hot?gold:ivory);
 }
 bool wiping;
 bool resetPage;
 Rect KeyTab=>new Rect(258,68,211,45);
 Rect ResetTab=>new Rect(815,68,207,45);
 Rect ResetAction=>new Rect(652,474,260,52);
 Rect ResetBack=>new Rect(368,474,260,52);
 void ResetPrompt(){
  Surface(new Rect(325,201,630,309),0,23);
  Emblem(11,360,235,60);Text(435,240,447,"게임 진행을 초기화할까요?",25,gold);
  Text(345,312,590,"현재 출격, 창고, 재화, 임무와 시설 기록이 모두 삭제됩니다.",17,paper);
  Text(345,355,590,"키·화면·소리 설정은 유지됩니다. 삭제 후 복구할 수 없습니다.",16,silver);
  Control(KeepRun,"취소",2);Control(LeaveRun,"진행 기록 삭제",1);
 }
 void ResetInput(bool click,bool cancel){
  if(cancel||click&&KeepRun.Contains(mouse)){wiping=false;return;}
  if(click&&LeaveRun.Contains(mouse)){wiping=resetPage=false;r.ResetProgress();ResetRun();}
 }
}
