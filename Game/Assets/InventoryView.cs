using UnityEngine;
using static UnityEngine.Mathf;
using Z=Loadout.Zone;
using Thing=Loadout.Thing;
using B=Loadout;
using System.Collections.Generic;

public partial class Floodline {
 // All input and paint use the same design-space rectangles.
 const int LootCell=66;
 readonly Color ivory=new(.94f,.91f,.79f),silver=new(.67f,.73f,.69f),seam=new(.36f,.415f,.37f,.58f),
  cell=new(.08f,.113f,.105f,.86f),amber=new(.9f,.70f,.36f),jade=new(.42f,.83f,.69f);
 readonly Z[] wornSlots={Z.Weapon,Z.Rifle,Z.Head,Z.Armor,Z.Back};
 readonly string[] slotTitle={"주머니","배낭","근접 무기","몸통","배낭","투구","원거리 무기"};
 const int Unit=40;

 Rect PocketRect=>new Rect(492-ShiftX,162,4*Unit,2*Unit);
 Rect PouchRect=>new Rect(664-ShiftX,162,4*Unit,2*Unit);
 Rect ExpandRect=>new Rect(664-ShiftX,249,160,36);
 Rect PackRect=>new Rect(492-ShiftX,366,r.gear.Width(Z.Pack)*Unit,r.gear.Height(Z.Pack)*Unit);
 Rect EquipRect(Z z)=>new Rect(276-ShiftX,157+99*System.Array.IndexOf(wornSlots,z),176,66);
 Rect CloseRect=>new Rect(1186,38,52,44);
 Rect SortRect=>new Rect(732-ShiftX,320,90,33);
 Rect TurnButton=>Wide?new Rect(648,608,109,35):new Rect(1110,458,111,38);
 bool CanTurn(Thing a)=>a!=null&&a.zone<Z.Weapon&&(a.W!=a.H||Usable(a))&&!results;
 Rect ActionRect(int i)=>new Rect(882+i*116,589,107,40);
 int stashPage,pageCount=1;
 bool BaseMenu=>r.AtCamp&&!results;
 readonly Rect[] bankRects=new Rect[B.Book.Length];
 readonly int[] bankPages=new int[B.Book.Length];
 // One footprint per type in the base. Duplicates share a count.
 void ArrangeStash(){
  if(Wide)LayoutVault();
  else System.Array.Clear(bankRects,0,bankRects.Length);
 }
 bool Wide=>(!depot||Selling)&&r.active==null&&r.AtCamp&&!results;
 int ShiftX=>Wide?230:0;
 Rect VaultGrid=>Wide?new Rect(646,153,576,384):new Rect(884,166,336,224);
 bool ToVault=>Wide&&VaultGrid.Contains(mouse)&&chosenLoot<0;
 string StorageIssue(Thing a){
  if(a.issued)return "기본 지급품은 창고 보관 대신 판매할 수 있습니다.";
  if(a.Loaded||a.zone==Z.Back&&r.gear.Used(Z.Pack)>0)return "가방 속 물품을 먼저 꺼내세요.";
  return null;
 }
 void Vault(){
  ArrangeStash();
  for(int i=0;i<categories.Length;i++)Control(CategoryTab(i),categories[i],i==filter?2:0,true,15);
  VaultRail();
  for(int y=0;y<8;y++)for(int x=0;x<12;x++)Surface(new Rect(646+x*48,153+y*48,48,48),3,5);
  int hover=-1;
  for(int id=0;id<bankRects.Length;id++){
   Rect b=bankRects[id];if(b.width==0)continue;
   bool over=b.Contains(mouse)&&!dragging;if(over)hover=id;
   QualityFrame(Inset(b,1),id,chosenBank==id);
   DrawArt(B.Book[id].picture,Inset(b,4));
   if(over)Rim(Inset(b,2),ivory);
   if(B.Book[id].slot==Z.Back)Text(b.x+3,b.yMax-26,b.width-6,"우클릭 열기",12,paper);else if(r.stash[id]>1){Fill(new Rect(b.xMax-44,b.yMax-21,42,20),ink);Text(b.xMax-45,b.yMax-27,43,"×"+r.stash[id],13,paper);}
  }
  foreach(var pack in sparePacks){
   var tile=VisibleStock(pack.id,pack.cell);if(tile.width<=0)continue;
   QualityFrame(Inset(tile,1),pack.id,pack.bag!=null&&pack.bag==innerBag);
   DrawArt(B.Book[pack.id].picture,Inset(tile,4));
   Fill(new Rect(tile.x,tile.yMax-21,tile.width,21),ink);
   Text(tile.x+2,tile.yMax-26,tile.width-4,pack.bag==null?"우클릭 열기":"수납 "+pack.bag.inner.Used()+"/"+pack.bag.inner.Capacity,12,pack.bag==null?paper:jade);
  }
  if(Selling){DrawCounter(hover);return;}
  int fitting=Under(mouse)?.id??hover;
  if(fitting>=0&&!dragging&&Inside==null&&splitMax==0&&B.Book[fitting].slot is Z.Armor or Z.Head){
   Surface(new Rect(279,183,276,386),3,18);
   tryOn=fitting;
   try{PreviewSuit(new Vector2(419,528),1.64f);}
   finally{tryOn=-1;}
   Text(285,195,264,B.Book[fitting].name,17,ivory);
  }
  Thing a=selectedItem??Under(mouse);
  int key=chosenBank>=0?chosenBank:a?.id??hover;
  if(key<0){
   Caption(646,552,585,"폐역 창고    "+(filter==0?pageCount*PageSize+"칸":categories[filter])+"     ·     $ "+r.total.ToString("N0"),18,paper);
   return;
  }
  var data=B.Book[key];
  Caption(646,544,354,DisplayGrade(key)+"   "+data.name+"   × "+(a?.qty??r.stash[key]),17,quality[DisplayRank(key)]);
  Caption(1000,544,220,a?.issued==true?"지급품   $ "+Raid.Resale(a):"개당 $ "+data.price,16,gold,TextAnchor.MiddleRight);
  if(data.slot==Z.Weapon)Caption(646,564,567,r.BladeStats(key),15,jade);
  else if(Arsenal.IsGun(key))Caption(646,564,567,r.WeaponSummary(key)+Arsenal.Trait(key),14,jade);
  else Caption(646,574,230,a?.issued==true?"지급품  ·  소액 판매 가능":data.SaleOnly?"환금 전용  ·  시설 납품 없음":Arsenal.IsGun(key)?r.WeaponSummary(key):data.detail,13,silver);
  if(selectedItem!=null){
   if(CanTurn(a))ButtonSkin(TurnButton,"회전 "+Key(18)+"/"+Key(19));
   if(a.zone<Z.Weapon&&a.Info.slot==Z.Back)ButtonSkin(InnerOpen,"가방 열기");
   if(Nested(a))ButtonSkin(ActionRect(0),"꺼내기");
   else if(data.Wearable)ButtonSkin(ActionRect(0),a.zone>=Z.Weapon?"해제":"장착");
   else if(Usable(a))ButtonSkin(ActionRect(0),"사용");
   if(!a.issued)ButtonSkin(ActionRect(1),"보관");ButtonSkin(ActionRect(2),"판매");
  }else if(chosenBank>=0){
   ButtonSkin(ActionRect(0),"반입");if(data.Wearable)ButtonSkin(ActionRect(1),"장착");
   ButtonSkin(ActionRect(2),"판매");
  }
  if(Under(mouse) is Thing other&&other!=a&&!dragging)Hint(other.Info.name,mouse.x,mouse.y-50,180);
  if(hover>=0&&key!=hover)Hint(B.Book[hover].name,mouse.x,mouse.y-50,178);
 }
 Rect WorldRect(int i){
  int id=r.active.items[i];if(id<0)return default;
  var b=r.active.cells[i];return new Rect(882+b.x*LootCell,165+b.y*LootCell,b.width*LootCell,b.height*LootCell);
 }
 bool IsLoot=>r.active!=null&&r.active.opened;
 bool results=>r.won||r.hp<=0;
 Thing grab,selectedItem;
 int chosenBank=-1,chosenLoot=-1;
 bool floating,dragging,rot,inverted;
 Vector2 downAt,offset;
 float alertUntil;
 string alert="";
 void Notice(string text){alert=text;alertUntil=Time.unscaledTime+1.9f;}
 void Unselect(){
  splitMax=0;splitTarget=splitBag=null;splitCache=null;salePending=false;amount=1;selectedItem=grab=null;chosenBank=chosenLoot=-1;floating=dragging=false;
 }
 void OpenBag(bool on){
  if(!on)r?.FlushKit();
  if(!on&&r.active!=null)r.Cancel();
  if(on&&r.hit>0&&!results)return;
  if(on&&!BaseMenu)System.Array.Clear(bankRects,0,bankRects.Length);
  modGun=pendingGun=-1;benchOpen=false;confirmUnarmed=false;quickGear=null;lastExternal=-1;routeMenu=trading=false;lastTap=null;innerBag=null;inventory=on;depot=planning=false;rowOffset=stashPage=filter=0;Unselect();alertUntil=0;
 }
 Thing viewedBag;
 Thing innerBag{
  get=>viewedBag;
  set{if(value!=viewedBag)r?.ReleaseEmpty(viewedBag);viewedBag=value;}
 }
 Loadout Inside=>innerBag!=null&&innerBag.zone<Z.Weapon&&(r.gear.items.Contains(innerBag)||Wide&&r.packed.Contains(innerBag))?innerBag.inner:null;
 Rect InnerGrid=>new Rect(60,227,Inside.Width(Z.Pack)*Unit,Inside.Height(Z.Pack)*Unit);
 Rect InnerPanel=>new Rect(37,157,InnerGrid.width+46,InnerGrid.height+95);
 Rect InnerClose=>new Rect(InnerPanel.xMax-54,171,38,38);
 Rect InnerOpen=>Wide?new Rect(648,608,109,35):new Rect(882,539,107,37);
 bool Nested(Thing a)=>Inside!=null&&Inside.items.Contains(a);
 void DrawInner(){
  var b=InnerPanel;
  Fill(b,new Color(.034f,.057f,.05f,.99f));Rim(b,brass,2);
  Caption(51,174,b.width-70,innerBag.Info.name+"  "+Inside.Used()+"/"+Inside.Capacity,14,ivory);
  ButtonSkin(InnerClose,"×");var grid=InnerGrid;
  for(float y=grid.y;y<grid.yMax;y+=Unit)for(float x=grid.x;x<grid.xMax;x+=Unit){
   var tile=new Rect(x,y,Unit,Unit);Surface(tile,3,6);
  }
  foreach(var a in Inside.items)PaintItem(a);
 }
 Rect Grid(Z z)=>z==Z.Pouch?PouchRect:z==Z.Pack?PackRect:PocketRect;
 Rect ItemRect(Thing a){
  if(a.zone>=Z.Weapon)return EquipRect(a.zone);
  var grid=Nested(a)?InnerGrid:Grid(a.zone);int u=Unit;return new Rect(grid.x+a.x*u,grid.y+a.y*u,u*a.W,u*a.H);
 }
 Thing Under(Vector2 p){
  if(Inside!=null&&InnerPanel.Contains(p)){foreach(var a in Inside.items)if(ItemRect(a).Contains(p))return a;return null;}
  foreach(var a in r.gear.items)if(ItemRect(a).Contains(p))return a;
  return null;
 }
 Rect Inset(Rect rect,float d)=>new Rect(rect.x+d,rect.y+d,rect.width-2*d,rect.height-2*d);
 void Fill(Rect box,Color color)=>Box(box.x,box.y,box.width,box.height,color);
 void Rim(Rect a,Color c,float w=1){
  Box(a.x,a.y,a.width,w,c);Box(a.x,a.yMax-w,a.width,w,c);
  Box(a.x,a.y,w,a.height,c);Box(a.xMax-w,a.y,w,a.height,c);
 }
 void Caption(float x,float y,float w,string msg,int sz,Color tint,TextAnchor align=TextAnchor.MiddleLeft){
  Label(x,y,w,msg,sz,tint,align);
 }
 void ButtonSkin(Rect b,string name,bool enabled=true){
  Control(b,name,0,enabled);
 }
 void DrawArt(string key,Rect box,bool turn=false,float alpha=1,bool reverse=false){
  if(key.StartsWith("Access")){float d=Min(box.width,box.height);Pic("VaultKeys",box.center.x-d/2,box.center.y-d/2,d,d,3,2,key[6]-48,false,new Color(1,1,1,alpha));return;}
  if(key.StartsWith("Gun")||key.StartsWith("Mod")||key.StartsWith("Photon")){GunArt(key,box,turn,alpha,reverse);return;}
  if(key.StartsWith("Pawn")){
   int frame=int.Parse(key.Substring(4));
   float side=Min(box.width,box.height);var matrix=GUI.matrix;
   GUI.matrix=matrix*Matrix4x4.TRS(box.center,Quaternion.Euler(0,0,(turn?90:0)+(reverse?180:0)),Vector3.one);
   Pic("RelicPacks",-side/2,-side/2,side,side,4,4,frame,false,new Color(1,1,1,alpha));
   GUI.matrix=matrix;return;
  }
  if(key.StartsWith("HelmT")||key.StartsWith("Local")||key.StartsWith("Trade")){
   int piece=key[0]=='H'?0:key[0]=='L'?2:3,zone=key[5]-48;var src=KitCrop(zone,piece);
   float zoom=Min((turn?box.height:box.width)/src.width,(turn?box.width:box.height)/src.height);
   var matrix=GUI.matrix;
   GUI.matrix=matrix*Matrix4x4.TRS(box.center,Quaternion.Euler(0,0,(turn?90:0)+(reverse?180:0)),Vector3.one);
   DistrictSprite(zone,piece,new Rect(-src.width*zoom/2,-src.height*zoom/2,src.width*zoom,src.height*zoom),1,alpha);
   GUI.matrix=matrix;return;
  }
  if(key.StartsWith("Blade")){
   var src=weaponCrops[key[5]-48];
   float size=Min((turn?box.height:box.width)/src.width,(turn?box.width:box.height)/src.height);
   var matrix=GUI.matrix;
   GUI.matrix=matrix*Matrix4x4.TRS(box.center,Quaternion.Euler(0,0,(turn?90:0)+(reverse?180:0)),Vector3.one);
   BladeSprite(src,new Rect(-src.width*size/2,-src.height*size/2,src.width*size,src.height*size),alpha);
   GUI.matrix=matrix;return;
  }
  if(key.StartsWith("Grade")){
   int i=key[5]-48;Rect s=gradedSprites[i];
   float scale=Min((turn?box.height:box.width)/s.width,(turn?box.width:box.height)/s.height);
   var basis=GUI.matrix;
   GUI.matrix=basis*Matrix4x4.TRS(box.center,Quaternion.Euler(0,0,(turn?90:0)+(reverse?180:0)),Vector3.one);
   GradeArt(i,new Rect(-s.width*scale/2,-s.height*scale/2,s.width*scale,s.height*scale),alpha);
   GUI.matrix=basis;return;
  }
  int part=key.StartsWith("Part")?key[4]-48:-1;if(part>=0)key="Components";
  if(key.StartsWith("Tech")){part=key[4]-48;key="TechParts";}
  var texture=art[key];float w=texture.width,h=texture.height;
  float factor=Min((turn?box.height:box.width)/w,(turn?box.width:box.height)/h);
  var old=GUI.matrix;
  GUI.matrix=old*Matrix4x4.TRS(box.center,Quaternion.Euler(0,0,(turn?90:0)+(reverse?180:0)),Vector3.one);
  w*=factor;h*=factor;int n=part>=0?2:1;Pic(key,-w/2,-h/2,w,h,n,n,Max(0,part),false,new Color(1,1,1,alpha));
  GUI.matrix=old;
 }
 void DrawGrid(Z z){
  Rect area=Grid(z);
  for(int j=0;j<r.gear.Height(z);j++)for(int i=0;i<r.gear.Width(z);i++){
   int u=Unit;
   var b=new Rect(area.x+i*u,area.y+j*u,u,u);
   if(z==Z.Pouch&&j*4+i>=r.gear.pouchSize){
    Fill(Inset(b,1),ink);Rim(Inset(b,2),seam);Text(b.x,b.y+2,u,"×",14,silver);continue;
   }
   Surface(b,3,6);if(z==Z.Pouch)Rim(Inset(b,1),brass);
   Box(b.x+4,b.y+4,3,1,seam);Box(b.x+5,b.y+3,1,3,seam);
  }
 }
 void PaintItem(Thing a){
  Rect b=Inset(ItemRect(a),2);
  bool hover=b.Contains(mouse)&&!dragging;
  bool picked=selectedItem==a;
  bool ghost=a==grab&&dragging;
  QualityFrame(b,a.id,picked||hover);
  if(a.zone==Z.Pack){
   for(int i=1;i<a.W;i++){Box(b.x+i*Unit-2,b.y,1,5,silver);Box(b.x+i*Unit-2,b.yMax-5,1,5,silver);}
   for(int j=1;j<a.H;j++){Box(b.x,b.y+j*Unit-2,5,1,silver);Box(b.xMax-5,b.y+j*Unit-2,5,1,silver);}
  }
  DrawArt(a.Info.picture,Inset(b,a.zone>=Z.Weapon?6:4),a.turned,ghost?.24f:1,a.zone<Z.Weapon&&a.reversed);
  if(a.Limit>1&&b.width<45){
   Fill(new Rect(b.xMax-18,b.yMax-15,18,15),ink);
   Caption(b.xMax-19,b.yMax-23,19,a.qty.ToString(),12,ivory,TextAnchor.MiddleCenter);
  }else if(a.Limit>1){
   Fill(new Rect(b.xMax-43,b.yMax-23,42,22),ink);
   Caption(b.xMax-44,b.yMax-27,44,a.qty+"/"+a.Limit,13,ivory,TextAnchor.MiddleCenter);
  }
  if(a.Loaded)Caption(b.x+6,b.yMax-30,80,a.inner.Used()+"칸",14,gold);

 }
 void DrawEquipment(){
  if(!Wide){
   if(SuitStyle>0||HelmStyle>0){
    LightPool(new Vector2(143,609),230,42,new Color(0,0,0,.8f));
    PreviewSuit(new Vector2(144,613),2.38f);
   }else DrawArt("Courier",new Rect(12,120,265,522));
  }
  for(int j=0;j<wornSlots.Length;j++){
   Z z=wornSlots[j];Rect b=EquipRect(z);
   bool refit=z==Z.Rifle&&RefitAccess;
   Caption(b.x,b.y-33,refit?92:b.width,slotTitle[(int)z],refit?14:16,silver);
   if(refit)Control(RefitButton,"파츠 개조",0,true,14);
   Surface(b,3,11);
   int emptyIcon=z==Z.Rifle?67:z==Z.Head?54:z==Z.Back?7:z==Z.Armor?10:12;
   if(r.gear.At(z)==null)DrawArt(B.Book[emptyIcon].picture,Inset(b,19),false,.22f);
  }
  Caption(492-ShiftX,123,160,"주머니    "+r.gear.Used(Z.Pocket)+" / 8",16,ivory);
  Caption(664-ShiftX,123,163,"보호 파우치   "+r.gear.Used(Z.Pouch)+" / "+r.gear.pouchSize,16,gold);
  DrawGrid(Z.Pocket);DrawGrid(Z.Pouch);
  Caption(492-ShiftX,248,170,"체력 "+CeilToInt(Max(0,r.hp))+"  ·  기력 "+CeilToInt(Max(0,r.energy))+"/"+r.MaxEnergy,12,ivory);
  Bar(492-ShiftX,282,156,4,Clamp01(r.hp/100),r.bleed?red:jade);
  Caption(492-ShiftX,285,170,"공격 "+r.damage+"    방어 "+r.protection,14,silver);
  if(home&&!Selling&&r.gear.pouchSize<8)ButtonSkin(ExpandRect,"+1칸   "+r.ExpandCost+" 토큰");
  Caption(664-ShiftX,285,163,"사망 시 창고 회수",14,gold);
  var pack=r.gear.At(Z.Back);
  Caption(492-ShiftX,318,236,pack==null?"배낭 미착용":pack.Info.name+"    "+r.gear.Used(Z.Pack)+" / "+(r.gear.Capacity-8),18,ivory);
  ButtonSkin(SortRect,"자동 정리",!results);
  if(pack!=null){
   DrawGrid(Z.Pack);
   float x=PackRect.xMax+12,width=822-ShiftX-x;
   var focus=grab??Under(mouse)??selectedItem??pack;
   DrawArt(focus.Info.picture,new Rect(x,374,width,105),focus.turned,1,focus.reversed);
   Caption(x,486,width,focus.Info.name,width<90?11:14,ivory,TextAnchor.MiddleCenter);
   Box(492-ShiftX,Mathf.Max(549,PackRect.yMax+4),330,1,seam);
   Caption(492-ShiftX,575,330,"일반 수납     "+r.slots+" / "+r.gear.Capacity+"칸",15,silver);
   Caption(492-ShiftX,575,330,"$ "+r.cash.ToString("N0"),16,gold,TextAnchor.MiddleRight);
   Bar(492-ShiftX,617,330,5,(float)r.slots/r.gear.Capacity,jade);
  }
  else{
   DrawArt("Kit0",new Rect(588-ShiftX,393,116,118),false,.29f);
   Caption(492-ShiftX,530,330,"배낭 슬롯에 가방을 장착하세요",16,silver,TextAnchor.MiddleCenter);
  }
  foreach(var a in r.gear.items)PaintItem(a);
 }
 void DrawRight(){
  bool local=r.active!=null;
  int hoverLoot=-1;
  if(local){
   Caption(882,119,275,(r.active.body?"시체":"가방")+"   /   "+r.active.Status,20,ivory);
   Caption(1071,121,139,Key(10)+"  닫기",15,silver,TextAnchor.MiddleRight);
   for(int j=0;j<15;j++){
    Rect tile=new Rect(882+j%5*LootCell,165+j/5*LootCell,LootCell,LootCell);
    Fill(Inset(tile,1),cell);Rim(tile,seam);
   }
   if(IsLoot)for(int i=0;i<r.active.items.Length;i++){
    int id=r.active.items[i];if(id<0)continue;
    var b=Inset(WorldRect(i),2);
    if(b.Contains(mouse))hoverLoot=i;
    QualityFrame(b,id,i==chosenLoot||hoverLoot==i);
    DrawArt(B.Book[id].picture,Inset(b,5),r.active.turned[i],1,r.active.reversed[i]);
    if(r.active.mine[i]){Box(b.x,b.yMax-23,48,23,ink);Caption(b.x+9,b.yMax-26,47,"보관",13,mint);}
   }
   if(r.left>0){
    Caption(882,364,210,r.SearchBonus>0?"물품 확인   −"+r.SearchBonus+"%":"물품 확인 중",15,amber);
    Caption(1080,364,132,r.left.ToString("0.0")+"초",15,silver,TextAnchor.MiddleRight);
    Bar(882,395,330,5,1-r.left/r.wait,amber);
   }else Caption(882,365,336,"클릭 획득  ·  두 번 장착  ·  끌어서 교환",15,silver);
  }else{
   var inspect=selectedItem??Under(mouse);
   if(inspect!=null){
    Caption(882,119,335,"물품 상세",18,silver);
    DrawArt(inspect.Info.picture,new Rect(904,169,294,207));
   }else{
    Caption(882,119,335,r.Sector,20,ivory);
    if(r.GunId>=0){
     DrawArt(B.Book[r.GunId].picture,new Rect(896,175,305,139));
     Caption(882,315,335,B.Book[r.GunId].name,17,gold);
     Caption(882,350,335,r.WeaponSummary(r.GunId),15,paper);
    }else if(r.outdoor){
     Pic("FieldBow",956,152,182,181);Text(881,343,345,"기본 활   ·   빈 슬롯에 자동 사용",16,paper);
    }else{
     Surface(new Rect(883,164,334,222),3);
     Pic("RouteAtlas",890,171,320,208);
     var pin=landmarks[r.district];
     Signal(6,new Rect(890+(pin.x-47)*320/749-12,171+(pin.y-118)*208/506-12,24,24));
    }
   }
  }
  Box(880,405,342,1,seam);
  Thing selection=selectedItem;
  var hover=trading?null:Under(mouse);
  bool pinned=selection!=null||chosenBank>=0||chosenLoot>=0;
  if(!pinned)selection=hover;
  int loot=pinned?chosenLoot:hoverLoot;
  int key=selection?.id??(local&&loot>=0?r.active.items[loot]:-1);
  if(key<0){
   if(!local&&!trading&&!results){
    bool done=r.Completed(r.district)||r.inspected&&r.district>0||r.district==0&&r.gear.Count(5)>0;
    Badge(done?0:2,882,427,33);
    Caption(927,428,297,Raid.Missions[r.district]+(done?"   ·   확보":""),17,done?jade:ivory);
    int rows=0;
    for(int n=2;n<Raid.Plans.Length&&rows<2;n++){
     var plan=Raid.Plans[n];int id=plan.part;
     int need=plan.count-r.paid[n]-r.stash[id];
     if(need<=0||!r.Ready(n))continue;
     int count=r.gear.Count(id);
     foreach(var thing in r.gear.items)if(thing.inner!=null)count+=thing.inner.Count(id);
     float y=488+rows*65;
     Surface(new Rect(882,y,53,52),3);Item(id,886,y+4,44);
     Caption(949,y-2,268,plan.name,14,silver);
     Caption(949,y+19,268,B.Book[id].name+"   "+count+" / "+need,16,count>=need?jade:gold);
     rows++;
    }
    if(rows==0){
     Caption(883,496,335,Raid.Chiefs[r.district]+"   ·   심부 토벌",18,ivory);
     Caption(883,544,335,r.bounty?"토벌 완료   ·   반출 대기":(r.jobs&(1<<r.district))==0?"첫 의뢰   +2 토큰":"재의뢰   $"+(60+r.district*15),16,gold);
    }
    return;
   }
   Caption(881,430,345,trading?"보급관 랜달":"장비와 소지품",19,ivory);
   Caption(881,477,351,"물품을 가리키면 상세 정보가 표시됩니다.",15,silver);
   Caption(881,517,350,trading?"판매할 수량을 선택한 뒤 확정하세요.":"드래그로 이동   ·   우클릭으로 관리",15,silver);
   if(!results)Caption(881,573,345,r.AtCamp?"입구에서 창고 물품을 반입할 수 있습니다.":"가방을 열어도 시간은 흐릅니다.",15,amber);
   return;
  }
  var data=B.Book[key];
  var hue=quality[DisplayRank(key)];
  Caption(881,420,48,DisplayGrade(key),16,hue);
  Caption(928,419,177,data.name,19,ivory);
  Caption(1107,420,112,(selection?.issued==true||local&&loot>=0&&(r.active.free[loot]||r.active.issued))?"지급품":"$ "+data.price,17,amber,TextAnchor.MiddleRight);
  Caption(881,463,223,data.type+"   ·   "+(selection?.W??data.w)+"×"+(selection?.H??data.h)+"   ·   "+data.Cells+"칸",15,jade);
  Caption(1105,463,114,"칸당 $"+data.price/data.Cells,14,gold,TextAnchor.MiddleRight);
  Caption(881,505,350,data.slot==Z.Weapon?r.BladeStats(key):Arsenal.IsGun(key)?r.WeaponSummary(key):data.detail,15,ivory);
  if(Arsenal.IsGun(key)&&Arsenal.Elite(key))Caption(881,540,340,Arsenal.Trait(key).Trim(' ','·'),15,jade);
  if(results)return;
  if(selection!=null&&selection.Info.slot==Z.Back&&selection.zone<Z.Weapon){if(pinned)ButtonSkin(InnerOpen,"가방 열기");}
  else if(selection!=null&&selection.issued)Caption(881,541,341,"기본 지급품은 창고에 쌓이지 않습니다.",14,silver);

  if(!data.Wearable&&selection?.issued!=true){
   for(int n=2;n<Raid.Plans.Length;n++){
    var requirement=Raid.Plans[n];
    if(requirement.part!=key||!r.Ready(n)||r.paid[n]>=requirement.count)continue;
    Caption(881,544,345,requirement.name+"  ·  잔여 "+(requirement.count-r.paid[n])+"개   창고 "+r.stash[key]+"개",14,gold);
    break;
   }
  }
  if(!pinned)return;
  if(CanTurn(selection))ButtonSkin(TurnButton,"회전 "+Key(18)+"/"+Key(19),r.CanEdit);
  if(Nested(selection)){ButtonSkin(ActionRect(0),"꺼내기");if(Usable(selection))ButtonSkin(ActionRect(1),"사용");return;}
  if(loot>=0){ButtonSkin(ActionRect(0),"챙기기");if(data.Wearable)ButtonSkin(ActionRect(1),"바로 장착");}
  else if(selection!=null){
   if(data.Wearable)ButtonSkin(ActionRect(0),selection.zone>=Z.Weapon?"해제":"장착");
   else if(key>=13&&key<=15||key==Arsenal.Serum||key==Arsenal.Smoke&&r.outdoor)ButtonSkin(ActionRect(0),"사용");
   if(!selection.issued&&r.AtCamp)ButtonSkin(ActionRect(1),"창고 복귀");
   if(!home)ButtonSkin(ActionRect(2),selection.qty>1?"1개 놓기":"내려놓기");
  }
 }
 void DrawBag(){
  Fill(new Rect(0,0,1280,720),new Color(.018f,.036f,.038f,.93f));
  Box(46,98,1188,1,seam);Box(46,655,1188,1,seam);
  if(!depot||Selling)Box(468-ShiftX,123,1,511,seam);if(!planning&&!trading)Box(854-ShiftX,123,1,511,seam);
  Emblem(trading?0:routeMenu?3:depot?2:1,45,29,56);
  Caption(114,37,194,trading?"교역소":routeMenu?"승강장":depot?"공방":"장비와 가방",27,ivory);
  if(trading){
   Control(TradeTab(0),"구매",Selling?0:2);Control(TradeTab(1),"판매",Selling?2:0);
  }else if(BaseMenu){
   Plate(StationTab,depot?"장비 · 창고":"공방");
   Plate(PlanTab,routeMenu?"공방":"승강장");
  }
  if(BaseMenu&&home&&!trading)Control(ArsenalTab,"총기 제작 · 개조",benchOpen?2:0);
  else if(!Wide)Caption(642,42,218,depot?"폐역   /   T"+r.Level:r.slots+" / "+r.gear.Capacity+" 칸",18,silver);
  if(depot||Wide)Wallet();else Caption(882,42,284,"반출 가치    $ "+r.cash.ToString("N0"),18,amber);
  ButtonSkin(CloseRect,"×");
  if(benchOpen)DrawBench();
  else if(modGun>=0){DrawMod();return;}
  else if(Selling){DrawEquipment();Vault();if(Inside!=null)DrawInner();}
  else if(planning)DrawPlans();else if(depot)DrawStation();else {DrawEquipment();if(Wide)Vault();else DrawRight();if(Inside!=null)DrawInner();}
  if(benchOpen){if(modGun>=0)DrawMod();return;}
  if(splitMax>0){DrawSplit();return;}
  if(dragging&&grab!=null)DrawDrag();
  if(!depot&&!results&&r.Live&&alertUntil<=Time.unscaledTime){
   Caption(48,667,420,r.outdoor?Key(16)+" 장전    "+Key(14)+" 연막    "+Key(8)+" 회피":
    (r.weapon==12?"회피 직후 공격  ·  찌르기":Raid.Great(r.weapon)&&r.district>=3?"대검 3타  ·  검기":Key(20)+" 패링    "+Key(8)+" 회피")+"    기력 "+r.SwingCost+"   "+r.SwingDuration.ToString("0.00")+"초",15,ivory);
  }
  if(alertUntil>Time.unscaledTime)Caption(48,667,1180,alert,16,gold,TextAnchor.MiddleCenter);
  else if(r.left>0||r.usingItem!=null)Caption(48,667,1180,"진행 중   "+Max(r.useTime,r.left).ToString("0.0")+"초",17,gold,TextAnchor.MiddleCenter);
  else if(r.evac>0&&!results)Caption(48,667,1180,"반출 중    "+(r.ExitSeconds-r.evac).ToString("0.0")+"초",17,mint,TextAnchor.MiddleCenter);
  else if(results)Caption(48,667,1180,"결과 확인   ·   가방을 닫고 "+Key(16)+" 다시 출격",16,paper,TextAnchor.MiddleCenter);
  else{
   if(depot||!r.Live||results)Caption(48,667,388,r.bleed?"출혈 중":r.Live?"교전 중":r.AtCamp?"폐역 입구":r.Sector,16,r.Live||r.bleed?red:jade);
   if(Selling)Caption(340,666,600,"물품을 판매대로 끌거나 클릭해 선택   ·   우클릭으로 취소",15,silver,TextAnchor.MiddleCenter);
   if(!floating&&!dragging&&RefitAccess)
    Caption(454,667,424,r.AtCamp?"총기 클릭  ·  창고 및 소지 파츠 장착":"총기 클릭 또는 파츠를 총 위로 드래그",15,gold,TextAnchor.MiddleCenter);
   if(floating||dragging)Caption(473,667,360,Key(18)+" / "+Key(19)+"  회전   ·   우클릭 취소",15,silver,TextAnchor.MiddleCenter);
   Caption(883,667,340,Key(13)+"  가방 닫기",15,silver,TextAnchor.MiddleRight);
  }
 }
}
