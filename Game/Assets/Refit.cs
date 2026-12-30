using UnityEngine;
using V=UnityEngine.Vector2;
using B=Loadout;
public partial class Floodline {
 int modGun=-1,pendingGun=-1,partDrag=-1;
 B.Thing modItem,pendingItem;
 float pendingUntil;
 string modNote="";
 Rect ModClose=>new Rect(1073,81,44,40);
 Rect Socket(int s)=>new Rect(907-s*319,337,96,96);
 Rect Supply(int i)=>new Rect(836-i/2*319+i%2*140,488,139,112);
 void OpenMod(int id,B.Thing item){
  Unselect();modGun=id;modItem=item;partDrag=-1;modNote="";
 }
 void ChangeMod(int s,int n){
  int old=Arsenal.Mod(modGun,s);
  if(!r.Refit(modGun,modItem,s,n)){modNote="보유 수량과 장착 상태를 확인하세요.";return;}
  modGun+=(n-old)*(s==0?1:s==1?3:9);
  modNote=n==0?"분리한 부품을 창고에 넣었습니다.":B.Book[Arsenal.Part(s,n)].name+" 장착 완료";
 }
 void ModInput(bool down,bool up){
  if(down){
   for(int s=0;s<3;s++)if(Socket(s).Contains(mouse)){if(Arsenal.Mod(modGun,s)>0)ChangeMod(s,0);return;}
   for(int i=0;i<6;i++)if(Supply(i).Contains(mouse)){
    if(r.Stocked(61+i))partDrag=i;else modNote="창고에 해당 부품이 없습니다.";
    return;
   }
  }
  if(up&&partDrag>=0){
   int i=partDrag;partDrag=-1;
   if(Socket(i/2).Contains(mouse)||Supply(i).Contains(mouse))ChangeMod(i/2,i%2+1);
   else modNote="같은 종류의 슬롯에 놓아 주세요.";
  }
 }
 void DrawMod(){
  Box(0,0,1280,720,new Color(0,0,0,.8f));
  Surface(new Rect(140,62,1000,602),3,16);
  Caption(183,84,528,B.Book[modGun].name+"    /    "+(modItem==null?"폐역 창고":"소지 장비"),22,gold);
  Caption(669,85,395,"위력 "+r.ShotDamage(modGun)+"     발사 간격 "+r.ShotCycle(modGun).ToString("0.00")+"초     반동 "+r.ShotKick(modGun).ToString("0.0"),16,ivory);
  ButtonSkin(ModClose,"×");
  DrawArt(B.Book[modGun].picture,new Rect(271,145,738,158));
  Text(173,303,930,"사거리 "+r.ShotRange(modGun)+"    ·    시설 보정 포함    ·    탄 퍼짐 −"+(r.Built(13)?20:0)+"%",14,paper);
  for(int s=0;s<3;s++){
   Rect b=Socket(s);int n=Arsenal.Mod(modGun,s);
   bool match=partDrag>=0&&partDrag/2==s;
   Streak(new V(b.center.x,303),new V(b.center.x,339),2,match?jade:brass);
   Badge(match?5:n>0?4:6,b);
   if(n>0)DrawArt(B.Book[Arsenal.Part(s,n)].picture,Inset(b,13));
   else Text(b.x,b.y+28,96,"기본",15,silver);
   Text(b.x-92,436,280,new[]{"총열","조준기","견착대"}[s]+(n==0?"":"   ·   "+B.Book[Arsenal.Part(s,n)].name),17,n>0?jade:paper);
  }
  string tip=modNote;
  for(int i=0;i<6;i++){
   Rect b=Supply(i);int id=61+i;
   Badge(r.Stocked(id)?4:6,new Rect(b.x+29,b.y,81,81));
   DrawArt(B.Book[id].picture,new Rect(b.x+37,b.y+10,65,61));
   Text(b.x,b.y+78,b.width,B.Book[id].name+" ×"+r.stash[id],15,r.Stocked(id)?ivory:silver);
   if(b.Contains(mouse))tip=Arsenal.effects[i];
  }
  Text(161,612,958,tip==""?"창고 부품을 위 슬롯에 끌어 놓기    ·    장착한 부품 클릭 시 분리":tip,16,gold);
  if(partDrag>=0)DrawArt(B.Book[61+partDrag].picture,new Rect(mouse.x-55,mouse.y-35,110,70));
 }
}
