using UnityEngine;
using static UnityEngine.Mathf;
using B=Loadout;
using V=UnityEngine.Vector2;
public partial class Floodline{
 bool benchOpen;
 int recipe=6;
 Rect ArsenalTab=>new Rect(638,39,206,43);
 Rect RecipeCard(int i)=>new Rect(51+i%2*209,150+i/2*55,201,52);
 Rect Fabricate=>new Rect(53,590,403,48);
 void Slice(string name,Rect uv,Rect box,Color tint){
  GUI.color=tint;
  GUI.DrawTextureWithTexCoords(box,art[name],new Rect(uv.x,1-uv.yMax,uv.width,uv.height));
  GUI.color=Color.white;
 }
 void Badge(int index,Rect b){
  float x=(index%4)*.244f+.008f;
  Slice("FieldMetal",new Rect(x,index<4?.421f:.685f,.238f,.236f),b,Color.white);
 }
 void Banner(Rect b,bool wings=false)=>Slice("FieldMetal",wings?new Rect(0,.233f,.98f,.17f):new Rect(0,.056f,.98f,.135f),b,Color.white);
 static Rect Fitting(int i)=>new Rect(i%2*.5f+.004f,i/2/3f+.006f,.492f,1f/3-.012f);
 Rect RefitButton=>new Rect(EquipRect(B.Zone.Rifle).xMax-83,EquipRect(B.Zone.Rifle).y-31,83,29);
 bool RefitAccess=>!results&&!trading&&!depot&&!planning&&!benchOpen&&Inside==null;
 void GunArt(string key,Rect box,bool turn,float opacity,bool reverse){
  bool gun=key.StartsWith("Gun"),laser=key.StartsWith("Photon");
  int id=int.Parse(key.Substring(laser?6:3));
  if(!gun){
   Rect source=id switch{
    0=>new Rect(.794f,.319f,.203f,.085f),1=>new Rect(.889f,.319f,.108f,.085f),
    2 or 3=>new Rect(.291f,.042f,.19f,.246f),_=>new Rect(0,.28f,.214f,.36f)};
   float ratioPart=id switch{0=>4.4f,1=>2.9f,2=>1.65f,3=>2.5f,_=>1.65f};
   float span=Min(turn?box.height:box.width,(turn?box.width:box.height)*ratioPart);
   var before=GUI.matrix;
   GUI.matrix=before*Matrix4x4.TRS(box.center,Quaternion.Euler(0,0,(turn?90:0)+(reverse?180:0)),Vector3.one);
   var tone=laser?new Color(.57f,1.85f,2.1f,opacity):id%2==0?new Color(1.16f,1.2f,1.24f,opacity):new Color(1.54f,1.29f,1.05f,opacity);
   Slice("Carbine",source,new Rect(-span/2,-span/ratioPart/2,span,span/ratioPart),tone);
   GUI.matrix=before;return;
  }
  int model=gun?Arsenal.Model(id):-1;
  bool service=model==1||model==4;
  string asset=!gun?"Fittings":service?"ServiceRifle":"Carbine";
  Rect uv=gun?(service?new Rect(.022f,.18f,.967f,.69f):new Rect(0,.046f,1,.89f)):Fitting(id);
  if(model==2){asset="Sidearm";uv=new Rect(.973f,.05f,-.94f,.95f);}
  if(model==6){asset="BrassSix";uv=new Rect(0,0,1,1);}
  if(model==3){asset="Hunting";uv=new Rect(.02f,.038f,.96f,.385f);}
  if(model==5){asset="IvoryBow";uv=new Rect(0,0,1,1);}
  if(model==0)uv=new Rect(0,.276f,1,.66f);
  var tex=art[asset];float ratio=tex.width*Abs(uv.width)/(tex.height*uv.height);
  float w=Min(turn?box.height:box.width,(turn?box.width:box.height)*ratio),h=w/ratio;
  if(model==0&&Arsenal.Mod(id,1)!=0){w*=.81f;h*=.81f;}
  var save=GUI.matrix;
  GUI.matrix=save*Matrix4x4.TRS(box.center,Quaternion.Euler(0,0,(turn?90:0)+(reverse?180:0)+(model==5?43:0)),Vector3.one);
  Rect dst=new Rect(-w/2,-h/2,w,h);
  Slice(asset,uv,new Rect(dst.x+1,dst.y+2,w,h),new Color(0,0,0,.84f*opacity));
  Slice(asset,uv,dst,model==4?new Color(.68f,1.57f,1.85f,opacity):new Color(1.3f,1.15f,.97f,opacity));
  if(gun){
   // Sample the original material under the same transform as the receiver.
   bool bow=model==5,shortGun=model==2||model==6;
   if(bow)GUI.matrix=save*Matrix4x4.TRS(box.center,Quaternion.Euler(0,0,(turn?90:0)+(reverse?180:0)),Vector3.one);
   var metal=model==4?new Color(.6f,1.48f,1.72f,opacity):new Color(1.18f,1.1f,1,opacity);
   int optic=Arsenal.Mod(id,1),barrel=Arsenal.Mod(id,0),stock=Arsenal.Mod(id,2);
   if(barrel!=0){
    float axis=bow?-.015f*w:h*(model switch{0=>-.366f,1 or 4=>-.23f,2=>-.332f,3=>-.22f,_=>-.21f});
    float len=w*(barrel==1?.17f:.106f);
    float height=w*(shortGun?.077f:bow?.04f:.032f);
    Slice("Carbine",new Rect(.807f,.32f,.19f,.081f),new Rect(w*(bow?.325f:shortGun?.396f:.444f),axis-height*.5f,len,height),metal);
   }
   if(optic!=0){
    float rail=h*(model switch{0=>-.45f,1 or 4=>-.406f,2=>-.47f,3=>-.243f,5=>-.032f,_=>-.342f});
    float width=w*(optic==2?.202f:.129f)*(shortGun?1.14f:1);
    float height=width*(optic==2?.39f:.55f);
    Slice("Carbine",new Rect(.291f,.042f,.19f,.246f),new Rect(w*(shortGun?-.21f:-.087f)-width*.5f,rail-height*.9f,width,height),metal);
   }
   if(stock!=0&&!bow){
    // Keep the original silhouette. The stock finish follows its own UVs.
    float end=shortGun?.23f:.205f;
    Slice(asset,new Rect(uv.x,uv.y,uv.width*end,uv.height),new Rect(dst.x,dst.y,w*end,h),stock==1?new Color(.98f,1.07f,1.12f,opacity):metal);
   }
  }
  GUI.matrix=save;
 }
 string benchNote="";
 void BenchClick(){
  for(int i=0;i<Arsenal.names.Length;i++)if(RecipeCard(i).Contains(mouse)){recipe=i;benchNote="";return;}
  if(Fabricate.Contains(mouse)){benchNote=r.Make(recipe)?"제작 완료  ·  폐역 창고에 보관했습니다.":"시설과 창고 재료, 토큰을 확인하세요.";return;}
  if(r.GunId>=0&&new Rect(505,173,710,152).Contains(mouse)){OpenMod(r.GunId,r.gear.At(B.Zone.Rifle));return;}
  for(int i=shelfRow*3;i<Min(shelf.Count,shelfRow*3+6);i++)if(ShelfTile(i).Contains(mouse)){OpenMod(shelf[i],null);return;}
 }
 readonly System.Collections.Generic.List<int> shelf=new();
 int shelfRow;
 Rect ShelfTile(int i)=>new Rect(507+i%3*237,389+(i/3-shelfRow)*116,226,107);
 void DrawBench(){
  int id=r.GunId;
  Caption(54,115,405,"제작   /   보급형",21,paper);Caption(508,115,641,"개조   /   장착 중인 원거리 무기",21,paper);
  for(int i=0;i<Arsenal.names.Length;i++){
   var b=RecipeCard(i);Surface(b,3,10);int output=Arsenal.Output(i);
   DrawArt(B.Book[output].picture,new Rect(b.x+8,b.y+3,76,45));
   Text(b.x+78,b.y+13,121,Arsenal.names[i]+" ×"+r.stash[output],14,r.Built(Arsenal.facilities[i])?paper:silver);
   if(recipe==i||b.Contains(mouse))Rim(Inset(b,1),recipe==i?gold:ivory);
  }
  int f=Arsenal.facilities[recipe],a=Arsenal.parts[recipe],b2=Arsenal.secondary[recipe];
  Caption(55,539,415,B.Book[a].name+" "+r.stash[a]+"/1   +   "+B.Book[b2].name+" "+r.stash[b2]+"/1",16,ivory);
  Control(Fabricate,r.Built(f)?"제작    ·    "+Arsenal.costs[recipe]+" 토큰":Raid.Plans[f].name+" 가동 필요",1,r.Built(f)&&r.Stocked(a)&&r.Stocked(b2)&&r.tokens>=Arsenal.costs[recipe]);
  Surface(new Rect(505,173,710,152),3);
  if(id<0)Text(526,225,670,"아래 창고에서 개조할 총을 한 번 클릭하세요.",19,ivory);
  else{
   DrawArt(B.Book[id].picture,new Rect(529,198,321,99));
   Caption(873,187,330,B.Book[id].name,20,gold);
   Caption(873,230,333,"위력 "+r.ShotDamage(id)+"    /    발사 간격 "+r.ShotCycle(id).ToString("0.00")+"초",16,paper);
   Caption(873,265,336,"기동 "+RoundToInt(Arsenal.Mobility(id)*100)+"%    /    반동 "+r.ShotKick(id).ToString("0.0"),16,silver);
  }
  Caption(508,335,660,"폐역 창고    /    개조할 총기 선택",19,paper);
  shelf.Clear();
  for(int j=Arsenal.Base;j<B.Book.Length;j++)if(Arsenal.IsGun(j)&&r.Stocked(j))shelf.Add(j);
  shelfRow=Clamp(shelfRow,0,Max(0,(shelf.Count+2)/3-2));
  for(int j=shelfRow*3;j<Min(shelf.Count,shelfRow*3+6);j++){
   Rect tile=ShelfTile(j);int gun=shelf[j];
   Surface(tile,3,8);DrawArt(B.Book[gun].picture,new Rect(tile.x+12,tile.y+6,201,65));
   Text(tile.x,tile.y+67,tile.width,B.Book[gun].name+" ×"+r.stash[gun],15,ivory);
   if(tile.Contains(mouse))Rim(tile,gold);
  }
  if(shelf.Count==0)Text(510,461,700,"보관 중인 총기가 없습니다.",17,silver);
  Caption(509,610,435,"시설   ·   원거리 +"+r.RangedPower+"%   반동 −"+(r.Built(3)?12:0)+"%   탄 퍼짐 −"+(r.Built(13)?20:0)+"%",14,jade);
  if(shelf.Count>6)Text(955,609,260,"휠로 더 보기   "+(shelfRow+1)+" / "+((shelf.Count+2)/3-1),15,silver);
  Caption(53,665,1180,benchNote==""?(recipe<6?Arsenal.effects[recipe]:"정예 총기는 현장 획득 전용   ·   총기 클릭으로 개조"):benchNote,17,gold);
 }
}
