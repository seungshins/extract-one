using UnityEngine;
using static UnityEngine.Mathf;
using State=Raid.State;
public partial class Floodline{
 void OnGUI(){
  if(Event.current.type!=EventType.Repaint||font==null)return;
  float scale=Min(Screen.width/1280f,Screen.height/720f);
  var origin=new Vector3((Screen.width-1280*scale)/2,(Screen.height-720*scale)/2);
  var basis=Matrix4x4.TRS(origin,Quaternion.identity,Vector3.one*scale);
  GUI.matrix=basis*Matrix4x4.Translate(new Vector3(Sin(r.time*194)*shake,Cos(r.time*133)*shake*.48f));
  Pic("forest",-15-r.cam*.27f,-8,1690,736);
  for(int i=0;i<46;i++){float px=(i*137+r.time*12+1440-r.cam*.5f)%1440;Box(px,222+(i*77)%360+10*Sin(i+r.time),2,2,gold);}
  Pic("Ruins3",Raid.Exit-r.cam-111,Ground-209,245,214);
  if(Abs(r.x-907)>=66||r.crouch<=.23f)Pic("Ruins1",800-r.cam,Ground-194,215,200);
  
  for(int i=0;i<3;i++){
   float c=r.cover[i]-r.cam;
   bool front=Abs(r.x-r.cover[i])<78&&r.crouch>.23f;
   if(front)continue;
   Cover(i,c);
  }
  foreach(var c in r.caches){
   float p=c.pos-r.cam;
   if(c.body)Corpse(p);
   if(!c.Empty){Pic("Ruins2",p-23,Ground-29,48,32);Box(p-2,Ground-44,5,5,gold);}
  }
  Actor(false);if(Abs(r.x-907)<66&&r.crouch>.23f)Pic("Ruins1",800-r.cam,Ground-194,215,200);
  for(int i=0;i<3;i++)if(Abs(r.x-r.cover[i])<78&&r.crouch>.23f)Cover(i,r.cover[i]-r.cam);
  if(r.Enemy){
   Actor(true);
   if(r.state==State.Ambush&&r.pattern==2&&r.P<.38f)Cover(r.index,r.C-r.cam);
   if(r.Live&&r.life<90&&r.state!=State.Wind){Box(r.foe-r.cam-36,Ground-220-r.y,72,5,ink);Box(r.foe-r.cam-36,Ground-220-r.y,r.life*.8f,5,red);}
  }
  if(r.swing>.01f&&r.swing<.31f)Pic("sword-slash",r.x-r.cam-120+r.face*67,Ground-209,240,188,5,5,(int)((.31f-r.swing)*73),r.face<0);
  if(fx>0){
   int f=(int)((.43f-fx)*45);float q=fxX-r.cam;
   if(effect=="parry")Pic("parry",q-195,Ground-239,390,216,5,7,f);
   else if(f<16)Pic("hit-spark",q-91,Ground-190,270,152,4,4,f);
   for(int i=0;i<16;i++){
    float a=i*9.5f,dt=.43f-fx,dist=(80+i*29)*dt;
    Box(q+Cos(a)*dist,Ground-110+Sin(a)*dist+dt*dt*380,4,2,new Color(1,.72f,.26f,fx*2));
   }
  }
  GUI.matrix=basis;
  if(flash>0)Box(0,0,1280,720,new Color(.87f,.04f,0,flash*.7f));
  if(r.state==State.Waiting&&r.index==0&&r.x<273){Box(329,325,222,36,ink);Label(329,325,222,"바위 뒤   /   S 유지",16,mint);} if(r.cash>0&&r.x<440){Box(30,465,145,42,ink);Label(30,468,145,"← 입구 탈출",16,mint);} Box(26,24,291,102,ink);Label(43,31,255,"침수림    /    "+(r.bleed?"출혈  ·  H 지혈":r.hidden?"은폐 중":r.blocking?"방어 중":"HP   "+CeilToInt(Max(0,r.hp))),19,r.bleed?red:mint,TextAnchor.MiddleLeft);
  Box(45,77,251,8,Color.gray);Box(45,77,251*Clamp01(r.hp/100),8,r.bleed?red:mint);
  Box(45,96,251*Clamp01(r.energy/100),4,gold);if(r.heal>0)Box(45,110,125*r.heal,5,Color.white);
  Box(940,24,315,102,ink);
  Label(940,31,315,"가방   "+r.slots+" / 16       $ "+r.cash,19,gold);
  Label(940,67,315,(r.cash>0?"← 입구     ":"")+"수문  "+r.index+" / 3   →",17,Color.white);
  Box(962,109,270*Clamp01(r.x/Raid.Exit),3,mint);
  float player=r.x-r.cam;
  if(r.active!=null){
   Box(451,98,378,142,ink);
   Label(451,106,378,r.left>0?(r.selected<0?"내용 확인 중":"가방에 넣는 중"):"전리품 선택    /    F 닫기",18,gold);
   if(r.left>0){Box(481,165,318,5,Color.gray);Box(481,165,318*(1-r.left/r.wait),5,mint);Label(451,182,378,"노출 중    ·    이동하면 취소",16,red);}
   else for(int i=0;i<2;i++){
    int id=r.active.items[i];if(id>=0)Label(451,145+i*35,378,(i+1)+"    "+r.names[id]+"    "+r.size[id]+"칸     $"+r.value[id],17,Color.white);
   }
  }else if(r.Near()!=null&&!r.hidden&&(!r.Live||r.Range>215)){
   Box(player-79,Ground-256,158,33,ink);Label(player-79,Ground-256,158,r.Near().body?"F   시체 조사":"F   가방 조사",16,gold);
  }
  if(r.full>0)Label(440,246,400,"빈칸 부족",18,red);
  if(r.evac>0){Box(506,148,268,46,ink);Label(506,152,268,"반출 중    "+(3-r.evac).ToString("0.0"),20,mint);}
  Box(0,633,1280,87,ink);
  Label(0,640,1280,"A D  이동     Shift  달리기     S  숨기     J / 좌클릭  베기     Space / 우클릭  방어·패링     K  회피",18,Color.white);
  Label(0,676,1280,"F  조사     1 · 2  줍기     Tab  가방     H  지혈     G  외형     P  정지     M  소리     R  재시작     Esc  종료",15,gold);
  if(inventory||r.won||r.hp<=0){
   Box(35,149,319,378,ink);Label(35,160,319,"물품       /       휴대     창고",18,gold);
   for(int i=0;i<7;i++)Label(35,204+35*i,319,r.names[i]+"            "+r.bag[i]+"        "+r.stash[i],17,Color.white);
   Label(35,462,319,"창고 가치     $ "+r.total,17,mint);
  }
  if(paused||r.won||r.hp<=0){
   Box(396,236,548,230,ink);
   Label(396,265,548,r.won?"반출 성공":r.hp<=0?"출격 실패":"일시 정지",36,r.won?mint:gold);
   Label(396,343,548,r.hp<=0?"전리품 손실    $ "+r.lost:"제압 "+r.kills+"     패링 "+r.parries+"     휴대품 $ "+r.cash,20,Color.white);
   Label(396,401,548,paused?"P   계속":"R   다시 출격",17,gold);
  }
 }
 void Corpse(float px){
  rig="Warden";root=GUI.matrix;var old=root;
  root=old*Matrix4x4.Translate(new Vector3(px,Ground-10));
  Piece(9,new Vector2(62,-8),20,48,-77,.55f);
  Piece(10,new Vector2(85,-6),28,19,-60,.55f);
  Piece(8,new Vector2(22,-13),26,48,-110,.62f);
  Piece(2,new Vector2(0,-5),29,25,0,.6f);
  Piece(1,new Vector2(-29,-7),39,60,-87,.6f);
  Piece(0,new Vector2(-68,-6),34,36,-72,.65f);
  Piece(7,new Vector2(-46,-12),25,25,0,.75f);
  Piece(5,new Vector2(-27,-2),18,39,-75,.7f);
  GUI.matrix=old;
 }
 void Cover(int i,float c){
  if(i==1)Pic("Grove0",c-165,Ground-427,315,437);
  else if(i==0)Pic("Grove1",c-144,Ground-142,288,150);
  else Pic("Ruins0",c-120,Ground-152,240,157);
 }
}





