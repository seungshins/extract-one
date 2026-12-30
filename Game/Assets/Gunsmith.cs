using UnityEngine;
using static UnityEngine.Mathf;
using B=Loadout;
using V=UnityEngine.Vector2;
public partial class Floodline{
 bool benchOpen;
 int recipe=6;
 Rect ArsenalTab=>new Rect(638,39,206,43);
 Rect RecipeCard(int i)=>new Rect(51+i%2*209,160+i/2*94,201,88);
 Rect Fabricate=>new Rect(53,590,403,48);
 Rect PartButton(int slot,int n)=>new Rect(638+n*194,347+slot*89,187,80);
 void GunArt(string key,Rect box,bool turn,float opacity,bool reverse){
  bool gun=key.StartsWith("Gun");
  int id=int.Parse(key.Substring(3)),part=gun?-1:id;
  var old=GUI.matrix;
  float scale=Min((turn?box.height:box.width)/(gun?180:part<2?74:56f),(turn?box.width:box.height)/(gun?57:46f));
  V center=gun?new V(88,28):part<2?new V(150,23):part<4?new V(82,7):new V(25,25);
  GUI.matrix=old*Matrix4x4.TRS(box.center,Quaternion.Euler(0,0,(turn?90:0)+(reverse?180:0)),new Vector3(scale,scale,1))*Matrix4x4.Translate(-center);
  Color black=new(.045f,.062f,.078f),steel=new(.26f,.32f,.34f),edge=new(.65f,.71f,.69f),wood=new(.52f,.28f,.14f);
  void stroke(float x,float y,float a,float b,float w,Color c){c.a=opacity;Streak(new V(x,y),new V(a,b),w,c);}
  void slab(float x,float y,float w,float h,Color c){
   stroke(x-1,y+h/2,x+w+1,y+h/2,h+2,black);stroke(x,y+h/2,x+w,y+h/2,h,c);stroke(x,y+1,x+w,y+1,1,edge);
  }
  int tube=gun?Arsenal.Mod(id,0):part%2+1,optic=gun?Arsenal.Mod(id,1):part%2+1,stock=gun?Arsenal.Mod(id,2):part%2+1;
  if(gun||part>=4){
   slab(4,18,43,8,steel);slab(3,16,6,25,black);
   stroke(8,38,44,24,6,black);stroke(8,37,44,23,3,steel);
   if(stock!=1){slab(8,21,24,11,stock==2?wood:steel);slab(9,32,10,5,steel);}
  }
  if(gun||part<2){
   int len=tube==1?56:tube==2?29:44;
   slab(116,20,len,6,steel);slab(112+len,18,11,10,black);
   for(int i=0;i<3;i++)slab(126+i*4,19,2,8,steel);
   slab(118+len,19,2,8,brass);
  }
  if(gun){
   bool auto=Arsenal.Model(id)==1;
   stroke(81,24,89,51,15,black);stroke(81,24,89,49,11,auto?steel:wood);
   for(int i=0;i<3;i++)stroke(78,37+i*4,90,34+i*4,1,black);
   stroke(56,27,49,49,12,black);stroke(56,27,49,47,8,wood);
   slab(45,14,48,17,steel);slab(90,16,35,14,auto?black:wood);
   for(int i=0;i<6;i++)slab(93+i*5,19,2,7,steel);
   slab(57,18,18,6,black);slab(61,21,9,2,brass);slab(63,11,28,3,black);
  }
  if((gun&&optic>0)||part==2||part==3){
   slab(73,6,14,6,steel);slab(65,1,optic==1?22:32,7,black);
   slab(65,-1,6,10,steel);slab(optic==1?82:92,-2,8,12,steel);slab(optic==1?87:97,0,3,8,optic==1?red:jade);
  }
  GUI.matrix=old;
 }
 string benchNote="";
 void BenchClick(){
  for(int i=0;i<8;i++)if(RecipeCard(i).Contains(mouse)){recipe=i;benchNote="";return;}
  if(Fabricate.Contains(mouse)){benchNote=r.Make(recipe)?"제작 완료  ·  폐역 창고에 보관했습니다.":"시설과 창고 재료, 토큰을 확인하세요.";return;}
  for(int i=0;i<3;i++)for(int j=0;j<3;j++)if(PartButton(i,j).Contains(mouse)){
   benchNote=r.FitPart(i,j)?"장착 변경 완료  ·  기존 부품은 창고로 반환됩니다.":"장착 중인 총기와 창고 부품을 확인하세요.";return;
  }
 }
 void DrawBench(){
  int id=r.GunId;
  Caption(54,115,405,"제작   /   폐역 창고",21,paper);Caption(508,115,641,"개조   /   장착 중인 원거리 무기",21,paper);
  for(int i=0;i<8;i++){
   var b=RecipeCard(i);Surface(b,3,10);int output=Arsenal.Output(i);
   DrawArt(B.Book[output].picture,new Rect(b.x+26,b.y+12,148,46));
   Text(b.x,b.y+53,b.width,Arsenal.names[i]+"   ×"+r.stash[output],15,r.Built(Arsenal.facilities[i])?paper:silver);
   if(recipe==i||b.Contains(mouse))Rim(Inset(b,1),recipe==i?gold:ivory);
  }
  int f=Arsenal.facilities[recipe],a=Arsenal.parts[recipe],b2=Arsenal.secondary[recipe];
  Caption(55,539,415,B.Book[a].name+" "+r.stash[a]+"/1   +   "+B.Book[b2].name+" "+r.stash[b2]+"/1",16,ivory);
  Control(Fabricate,r.Built(f)?"제작    ·    "+Arsenal.costs[recipe]+" 토큰":Raid.Plans[f].name+" 가동 필요",1,r.Built(f)&&r.Stocked(a)&&r.Stocked(b2)&&r.tokens>=Arsenal.costs[recipe]);
  Surface(new Rect(505,173,710,152),3);
  if(id<0)Text(526,225,670,"창고에서 총을 더블클릭해 장착한 뒤 개조하세요.",19,ivory);
  else{
   DrawArt(B.Book[id].picture,new Rect(529,191,321,109));
   Caption(873,187,330,B.Book[id].name,20,gold);
   Caption(873,230,333,"위력 "+Arsenal.Damage(id)+"    /    발사 간격 "+Arsenal.Cycle(id).ToString("0.00")+"초",16,paper);
   Caption(873,265,336,"기동 "+RoundToInt(Arsenal.Mobility(id)*100)+"%    /    반동 "+Arsenal.Kick(id).ToString("0.0"),16,silver);
  }
  string note=benchNote;
  for(int i=0;i<3;i++){
   Caption(512,368+i*89,113,new[]{"총열","조준기","견착대"}[i],17,paper);
   for(int n=0;n<3;n++){
    var b=PartButton(i,n);int part=Arsenal.Part(i,n);
    Surface(b,3,9);bool fitted=id>=0&&Arsenal.Mod(id,i)==n;
    if(n==0)Text(b.x,b.y+22,b.width,"기본형",16,silver);
    else{
     DrawArt(B.Book[part].picture,new Rect(b.x+48,b.y+5,88,36));
     Text(b.x,b.y+40,b.width,B.Book[part].name+(fitted?"  ✓":"  ×"+r.stash[part]),15,fitted?jade:r.Stocked(part)?ivory:silver);
     if(b.Contains(mouse))note=B.Book[part].detail;
    }
    if(fitted||b.Contains(mouse))Rim(Inset(b,2),fitted?jade:gold);
   }
  }
  Caption(514,612,708,recipe<6?Arsenal.effects[recipe]:"완성한 무기는 장비 탭에서 더블클릭해 장착하세요.",15,silver);
  Caption(53,665,1180,note==""?"창고 부품을 눌러 장착   ·   기본형을 눌러 분리   ·   Esc 돌아가기":note,17,gold);
 }
}
