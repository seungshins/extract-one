using UnityEngine;
using static UnityEngine.Mathf;
public partial class Floodline{
 readonly Color brass=new(.69f,.5f,.28f),paper=new(1,.91f,.73f),night=new(.039f,.075f,.074f,.97f);
 void Stud(float x,float y,float size,Color c){
  var old=GUI.matrix;GUIUtility.RotateAroundPivot(45,new Vector2(x,y));Box(x-size/2,y-size/2,size,size,c);GUI.matrix=old;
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
 void Item(int id,float x,float y,float size)=>Pic("Salvage"+id,x,y,size,size);
 void Icon(int id,float x,float y,float size)=>Pic("Relic"+id,x,y,size,size);
 void Bar(float x,float y,float w,float h,float n,Color c){
  Box(x-3,y-3,w+6,h+6,Color.black);Box(x-2,y-2,w+4,h+4,brass);
  Box(x-1,y-1,w+2,h+2,night);Box(x,y,w*Clamp01(n),h,c);
  Box(x,y,w*Clamp01(n),2,new Color(1,.91f,.72f,.42f));
  Box(x,y+h-3,w*Clamp01(n),3,new Color(0,0,0,.21f));Stud(x+w+1,y+h/2,h*.68f,brass);
 }
 void Hint(string s,float x,float y,float w){
  x=Clamp(x,w/2+10,1270-w/2);Frame(x-w/2,y,w,36);Text(x-w/2,y+2,w,s,16,paper);
 }
 void Hud(){
  Bar(73,35,218,18,r.hp/100,new Color(.68f,.115f,.08f));
  Bar(73,63,176,7,r.energy/100,new Color(.18f,.72f,.59f));
  Icon(0,19,17,74);
  Text(88,27,163,CeilToInt(Max(0,r.hp))+"  /  100",15,paper,TextAnchor.MiddleLeft);
  if(r.bleed){Icon(4,31,99,35);Text(76,99,215,Key(9)+"   지혈",17,paper,TextAnchor.MiddleLeft);}
  if(r.heal>0)Bar(76,138,120,6,r.heal/2,gold);
  if(r.hidden)Hint("은폐 중",r.x-r.cam,Ground-206,115);
  if(r.blocking)Icon(3,25,151,38);
  Frame(1091,32,99,35);Icon(1,1055,16,67);Text(1113,33,73,r.slots+" / 16",16,paper);
  Icon(5,1208,23,48);
  if(Gear.Contains(mouse)&&!paused)Hint("키 설정",1208,87,105);
  if(Bag.Contains(mouse)&&!paused&&!inventory)Hint(Key(13)+"   가방",1112,87,155);
  if(muted)Text(1180,90,86,"무음",14,paper);
  Box(543,41,194,4,night);Box(543,42,194,1,brass);
  for(int i=0;i<4;i++)Stud(543+i*64.7f,43,8,i<=r.index?gold:night);
  Icon(2,523+194*Clamp01(r.x/Raid.Exit),20,41);
  if(r.evac>0){Hint("반출 중   "+(3-r.evac).ToString("0.0"),640,112,196);Bar(548,153,184,5,r.evac/3,mint);}
  else if(r.cash>0&&r.x<390)Hint("←  입구 탈출",110,318,156);
  else if(r.x>2210)Hint("수문 탈출   →",1100,271,172);
  if(r.active!=null){
   Frame(463,106,354,161);
   if(r.left>0){
    if(r.selected<0)Icon(1,611,113,58);else Item(r.active.items[r.selected],611,113,58);
    Text(470,169,340,r.selected<0?"내용 확인 중":"가방에 넣는 중",17,paper);
    Bar(505,209,270,7,1-r.left/r.wait,gold);Text(470,223,340,"노출 중    ·    이동 시 취소",14,red);
   }else{
    Text(465,111,350,Key(10)+"  닫기",15,paper);
    for(int i=0;i<2;i++){
     int id=r.active.items[i];if(id<0)continue;float y=148+i*55;
     Item(id,486,y,47);Text(540,y+6,250,Key(i+11)+"    "+r.names[id]+"    "+r.size[id]+"칸     $"+r.value[id],16,paper,TextAnchor.MiddleLeft);
    }
   }
  }else if(!r.hidden&&(!r.Live||r.Range>220)){
   var nearby=r.Near();
   if(nearby!=null)Hint(Key(10)+(nearby.body?"   시체 조사":"   가방 조사"),nearby.pos-r.cam,Ground-232,175);
   else if(r.index==0&&Abs(r.x-r.C)<72)Hint(Key(3)+"   숨기",r.x-r.cam,Ground-229,147);
  }
  if(r.full>0)Hint("빈칸 부족",640,272,145);
  if(inventory||r.won||r.hp<=0)DrawBag();
  if(r.won||r.hp<=0){
   Frame(430,248,420,196);
   Text(430,267,420,r.won?"반출 성공":"출격 실패",33,gold);
   Text(430,327,420,r.won?"반출 가치   $ "+r.cash:"전리품 손실   $ "+r.lost,20,paper);
   Text(430,385,420,Key(16)+"   다시 출격",16,mint);
  }
  if(paused)Controls();
 }
 void DrawBag(){
  Frame(905,116,336,521);
  Icon(1,928,131,46);Item(7,1158,132,43);
  Text(965,140,188,"휴대       /       창고",17,paper);
  for(int i=0;i<7;i++){
   float y=186+i*52;Item(i,926,y,43);
   Text(980,y+5,96,r.names[i],16,paper,TextAnchor.MiddleLeft);
   Text(1070,y+5,60,r.bag[i].ToString(),17,mint);Text(1150,y+5,60,r.stash[i].ToString(),17,gold);
  }
  for(int i=0;i<16;i++)Box(930+i*18,558,14,9,i<r.slots?gold:new Color(.21f,.29f,.26f));
  Text(920,581,306,"휴대  $"+r.cash+"       창고  $"+r.total,16,paper);
 }
 void Controls(){
  Box(0,0,1280,720,new Color(0,0,0,.57f));Frame(218,45,844,638);
  Icon(5,263,69,59);Text(342,69,550,"조작 설정",27,paper);
  Text(310,113,660,edit<0?"항목 선택 후 새 키 입력   ·   중복 키는 서로 교환   ·   Esc 닫기":"새 키를 누르세요     /     Esc 취소",15,gold);
  for(int i=0;i<keys.Length;i++){
   Rect row=Row(i);bool focus=row.Contains(mouse)||edit==i;
   if(focus)Box(row.x,row.y,row.width,row.height,new Color(.26f,.29f,.22f));
   Text(row.x+16,row.y+3,187,actions[i],16,paper,TextAnchor.MiddleLeft);
   Box(row.x+208,row.y+4,149,32,new Color(.11f,.16f,.15f));Box(row.x+208,row.y+35,149,1,focus?gold:brass);Text(row.x+208,row.y+4,149,edit==i?"…":Key(i),15,focus?gold:mint);
  }
  Text(236,562,808,"재시작하면 반출하지 않은 물품을 잃습니다.",14,paper);
  for(int i=0;i<3;i++){
   Rect b=Button(i);Frame(b.x,b.y,b.width,b.height);
   Text(b.x,b.y+6,b.width,i==0?"기본값 복원":i==1?"계속하기":"게임 종료",18,b.Contains(mouse)?gold:paper);
  }
 }
}

