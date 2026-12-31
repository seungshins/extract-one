using System;
using System.Collections.Generic;

// A thing keeps its identity during a drag. A change commits only after all cells validate.
public sealed class Loadout {
 public enum Zone { Pouch=-1,Pocket=0,Pack,Weapon,Armor,Back,Head,Rifle }
 public sealed class Spec {
  public readonly string name,picture,detail,type;
  public readonly int w,h,price,bodyRank;
  public readonly Zone slot;
  public Spec(string n,string pic,int width,int height,int dollars,string category,string use,Zone where=Zone.Pocket,int grade=-1){
   bodyRank=grade;
   name=n;picture=pic;w=width;h=height;price=dollars;type=category;detail=use;slot=where;
  }
  // Values are final sale amounts. Bands also apply to older saved item IDs.
  public int Rank=>bodyRank>=0?bodyRank:price>=950?4:price>=600?3:price>=300?2:price>=100?1:0;
  public string Grade=>Rank switch{4=>"전설",3=>"영웅",2=>"희귀",1=>"고급",_=>"일반"};
  public int Cells=>w*h;
  public bool SaleOnly=>type.StartsWith("환금");
  public bool Wearable=>slot>=Zone.Weapon;
 }
 public static readonly Spec[] Book={
  new Spec("구리선","Salvage0",1,1,45,"전기 부품","발전기 배선과 감지기 수리에 쓰인다."),
  new Spec("배터리","Salvage1",2,1,180,"전기 부품","축전지와 광학 장치의 전원이다."),
  new Spec("발전기 코일","Salvage2",1,2,130,"전기 부품","폐역 발전기에 필요한 구리 권선이다."),
  new Spec("광학계","Salvage3",2,1,340,"광학 부품","정밀 조준기 제작에 쓰인다."),
  new Spec("구동기","Salvage4",3,1,480,"기계 부품","외골격 관절을 움직이는 동력 장치다."),
  new Spec("인증 칩","Salvage5",1,1,260,"도시 인증","위임대에서 회수한 보안 부품이다."),
  new Spec("고철","Salvage6",1,1,25,"제작 재료","녹을 벗기면 칼날로 쓸 수 있다."),
  new Spec("정찰 배낭","Kit0",2,2,90,"배낭","가방 4 × 4   ·   수납 16칸",Zone.Back),
  new Spec("원정 배낭","Kit1",2,2,560,"배낭","가방 5 × 4   ·   수납 20칸",Zone.Back),
  new Spec("위임대 방호복","Kit2",2,2,420,"몸통","검격 피해를 38에서 28로 줄인다.",Zone.Armor),
  new Spec("가죽 장구","Kit3",2,2,60,"몸통","가벼운 기본 장구. 방어 보정 없음.",Zone.Armor),
  new Spec("폐철도 벌목도","Kit4",3,1,375,"대검","공격 54 · 리치 205 · 회피 기력 30",Zone.Weapon),
  new Spec("정찰 단검","Blade0",2,1,80,"단검","공격 34 · 리치 148 · 회피 기력 16",Zone.Weapon),
  new Spec("야전 수통","Kit6",1,2,65,"소모품","한 번 사용하면 기력 45 회복."),
  new Spec("응급 처치 키트","Kit7",2,1,125,"의약품","정지 상태로 5초 치료. 체력 50 회복."),
  new Spec("압박 붕대","Relic4",1,1,30,"의약품","정지 상태로 2초 동안 출혈을 막는다."),
  new Spec("판스프링","Part0",1,1,75,"공방 부품","수동공방과 총몸선반의 소재다."),
  new Spec("냉각판","Part1",2,1,520,"산업 부품","냉각탑과 전력분배기에 쓰인다."),
  new Spec("정밀 렌즈","Tech0",2,1,720,"광학 부품","광학병기대와 망막공방에 납품한다."),
  new Spec("위상핵","Tech1",3,1,950,"도시 동력","중심부 송전망의 전원이다."),
  new Spec("경비용 군도","Grade0",2,1,210,"군도","공격 40 · 리치 166 · 회피 기력 24",Zone.Weapon),
  new Spec("자광 절단검","Grade1",3,1,810,"대검","공격 76 · 리치 222 · 회피 기력 30",Zone.Weapon),
  new Spec("여명 집행검","Grade2",3,1,1480,"대검","공격 94 · 리치 237 · 회피 기력 30",Zone.Weapon),
  new Spec("경비용 조끼","Grade3",2,2,235,"몸통","검격 피해를 5 줄인다.",Zone.Armor),
  new Spec("자광 복합갑","Grade4",2,2,865,"몸통","검격 피해를 14 줄인다.",Zone.Armor),
  new Spec("여명 외골갑","Grade5",2,2,1560,"몸통","검격 피해를 18 줄인다.",Zone.Armor),
  new Spec("철도 장검","Blade1",3,1,250,"장검","공격 46 · 리치 181 · 회피 기력 24",Zone.Weapon),
  new Spec("철갑 대검","Blade2",3,1,510,"대검","공격 65 · 리치 215 · 회피 기력 30",Zone.Weapon),
  new Spec("징수대 톱날도","Local1",2,1,285,"군도","공격 49 · 리치 174 · 회피 기력 24",Zone.Weapon),
  new Spec("청광 신호검","Local2",3,1,440,"장검","공격 58 · 리치 191 · 회피 기력 24",Zone.Weapon),
  new Spec("제련 절단도","Local3",3,1,665,"대검","공격 82 · 리치 228 · 회피 기력 30",Zone.Weapon),
  new Spec("일광 의장검","Local4",3,1,885,"장검","공격 75 · 리치 202 · 회피 기력 24",Zone.Weapon),
  new Spec("영점 집행검","Local5",3,1,1450,"대검","공격 102 · 리치 245 · 회피 기력 30",Zone.Weapon),
  new Spec("황동 통행계","Trade1",1,1,110,"환금품","구도심 징수대가 통행료를 기록한 계수기."),
  new Spec("신호 계전기","Trade2",1,1,185,"환금품","폐선의 신호를 수신하는 청색 회로."),
  new Spec("고열 모터","Trade3",2,1,365,"환금품","용광로 옆에서도 멈추지 않는 구동 모터."),
  new Spec("항법 자이로","Trade4",1,1,475,"환금품","공중선의 수평을 유지하는 정밀 장치."),
  new Spec("신경 결정","Trade5",1,1,760,"환금품","집행체의 전투 기록을 담은 결정."),
  new Spec("배달 가방","Pawn0",2,2,65,"배낭","4 × 3   ·   수납 12칸",Zone.Back),
  new Spec("야영 배낭","Pawn1",2,2,190,"배낭","6 × 3   ·   수납 18칸",Zone.Back),
  new Spec("기동 배낭","Pawn2",2,2,545,"배낭","6 × 4   ·   수납 24칸",Zone.Back),
  new Spec("상층 탐사낭","Pawn3",2,2,980,"배낭","6 × 5   ·   수납 30칸",Zone.Back),
  new Spec("멈춘 회중시계","Pawn4",1,1,65,"환금 전용","침수 직전의 시각에서 멈췄다."),
  new Spec("필름 카메라","Pawn5",2,1,135,"환금 전용","마지막 한 장이 남아 있다."),
  new Spec("황동 라이터","Pawn6",1,1,90,"환금 전용","손때가 묻은 황동 케이스."),
  new Spec("비취 물고기","Pawn7",1,1,210,"환금 전용","구도심 상인들의 행운 부적."),
  new Spec("순금 손목시계","Pawn8",1,1,340,"환금 전용","일련번호가 지워진 금시계."),
  new Spec("금이음 청화병","Pawn9",1,2,485,"환금 전용","금으로 수선한 옛 도자기."),
  new Spec("은행 금괴","Pawn10",2,1,680,"환금 전용","폐쇄된 금고의 지급 준비금."),
  new Spec("루비 휘장","Pawn11",1,1,790,"환금 전용","상층 거주자의 신분을 증명했다."),
  new Spec("기억 정육면체","Pawn12",1,1,930,"환금 전용","누군가의 마지막 하루가 담겼다."),
  new Spec("금빛 궤도계","Pawn13",2,2,1380,"환금 전용","공중 도시의 궤도를 재현한다."),
  new Spec("분홍 다이아","Pawn14",1,1,1650,"환금 전용","재현되지 않는 천연 결정."),
  new Spec("기계 심장","Pawn15",2,2,2450,"환금 전용","망각된 중앙 연산체의 수집품."),
  new Spec("징수대 방독면","HelmT1",2,2,85,"투구","장착 시 피해 감소 +1.",Zone.Head),
  new Spec("환승선 경비모","HelmT2",2,2,165,"투구","장착 시 피해 감소 +2.",Zone.Head),
  new Spec("제련공 방호면","HelmT3",2,2,340,"투구","장착 시 피해 감소 +3.",Zone.Head),
  new Spec("백익 전투모","HelmT4",2,2,650,"투구","장착 시 피해 감소 +4.",Zone.Head),
  new Spec("중추 감시관 투구","HelmT5",2,2,970,"투구","장착 시 피해 감소 +5.",Zone.Head),
  new Spec("광학 위장 모듈","Tech2",2,1,440,"광학 부품","상층 위장막에 납품하는 광학 방출기."),
  new Spec("신경 처리판","Tech3",1,1,530,"전자 부품","중심부 신경동기화실에 납품하는 처리 기판.")
 };
 static Loadout(){Book=Arsenal.Extend(Book);}
 public sealed class Thing {
  public int id {get;internal set;}
  public readonly bool issued;
  public int qty=1,loaded=-1;
  public int Limit=>id switch{0 or 5=>10,15=>5,Arsenal.Serum or Arsenal.Smoke=>3,13=>2,_=>1};
  public bool Accept(Thing other)=>this!=other&&id==other.id&&issued==other.issued&&qty+other.qty<=Limit;
  public Zone zone;public int x,y;public bool turned,reversed;
  public Loadout inner;
  public bool Loaded=>inner!=null&&inner.items.Count>0;
  public Thing(int item,bool free=false){id=item;issued=free;}
  public Spec Info=>Book[id];
  public int W=>turned?Info.h:Info.w;
  public int H=>turned?Info.w:Info.h;
 }
 public readonly List<Thing> items=new();
 public Thing At(Zone area,int x=0,int y=0,Thing except=null){
  foreach(var a in items)if(a!=except&&a.zone==area&&(area>=Zone.Weapon||
   (x>=a.x&&x<a.x+a.W&&y>=a.y&&y<a.y+a.H)))return a;
  return null;
 }
 int bagId;
 public static Loadout InteriorFor(int id)=>new Loadout(false){bagId=id};
 public Loadout EmptyCopy()=>new Loadout(false){bagId=bagId,pouchSize=pouchSize};
 public int pouchSize=4;
 public Loadout Interior(Thing a){
  if(bagId!=0||!items.Contains(a)||a.zone>=Zone.Weapon||a.Info.slot!=Zone.Back)return null;
  return a.inner??=new Loadout(false){bagId=a.id};
 }
 public bool Shift(Thing a,Loadout target,Zone z,int x,int y,bool flip,bool preview){
  if(!items.Contains(a))return false;
  var stack=target.At(z,x,y);
  if(stack!=null&&stack.Accept(a)){
   if(!preview){stack.qty+=a.qty;items.Remove(a);}
   return true;
  }
  if(stack!=null&&stack!=a&&(z<Zone.Weapon||target!=this)){
   var sa=new Slot(a);var sb=new Slot(stack);
   int i=items.IndexOf(a),j=target.items.IndexOf(stack);
   items[i]=stack;target.items[j]=a;
   Place(stack,a.zone,a.x,a.y,stack.turned);
   Place(a,z,x,y,flip);
   bool ok=Valid()&&(target==this||target.Valid());
   if(preview||!ok){items[i]=a;target.items[j]=stack;sa.Restore();sb.Restore();}
   return ok;
  }
  if(target==this)return Move(a,z,x,y,flip,preview);
  if(!items.Contains(a)||a.zone>=Zone.Weapon||z>=Zone.Weapon||!target.Fits(a,z,x,y,flip))return false;
  if(!preview){items.Remove(a);Place(a,z,x,y,flip);target.items.Add(a);}
  return true;
 }
 // Exchange with one external slot. Keep list order and identity during previews.
 public bool Replace(Thing old,Thing next,Zone z,int x,int y,bool turn,bool preview){
  int i=items.IndexOf(old);
  if(i<0||old.Loaded)return false;
  Place(next,z,x,y,turn);
  items[i]=next;
  bool ok=Valid();
  if(!ok||preview)items[i]=old;
  return ok;
 }
 public int Worn(Zone z)=>bagId!=0&&z==Zone.Back?bagId:At(z)?.id??-1;
 public int Width(Zone z)=>z==Zone.Pouch?4:z==Zone.Pocket?(bagId==0?4:0):z==Zone.Pack?(Worn(Zone.Back) switch{7 or 38=>4,8=>5,39 or 40 or 41=>6,_=>0}):1;
 public int Height(Zone z)=>z==Zone.Pouch?2:z==Zone.Pocket?(bagId==0?2:0):z==Zone.Pack?(Worn(Zone.Back) switch{38 or 39=>3,7 or 8 or 40=>4,41=>5,_=>0}):1;
 public int Capacity=>(bagId==0?8:0)+Width(Zone.Pack)*Height(Zone.Pack);
 public int Used(Zone? z=null){
  int n=0;foreach(var a in items)if(a.zone<Zone.Weapon&&(z.HasValue?z==a.zone:a.zone!=Zone.Pouch))n+=a.Info.Cells;return n;
 }
 public int Value{get{int v=0;foreach(var a in items){if(!a.issued)v+=a.Info.price*a.qty;v+=a.inner?.Value??0;}return v;}}
 public int Count(int id){int n=0;foreach(var a in items)if(a.id==id)n+=a.qty;return n;}
 public Thing Find(int id)=>items.Find(t=>t.id==id);
 public Loadout(bool starter=true){
  if(!starter)return;
  foreach(int id in new[]{7,10,12})items.Add(new Thing(id,true){zone=Book[id].slot});
  // The base supplies have no resale value and are never banked.
  items.Add(new Thing(15,true){zone=Zone.Pocket});
  items.Add(new Thing(13,true){zone=Zone.Pack,x=0,y=0});
  items.Add(new Thing(14,true){zone=Zone.Pack,x=1,y=0});
 }
 public bool Fits(Thing a,Zone z,int x,int y,bool turn){
  if(bagId!=0&&(a.Info.slot==Zone.Back||z!=Zone.Pack))return false;
  if(z>=Zone.Weapon)return !a.Loaded&&z==a.Info.slot&&At(z,0,0,a)==null;
  int w=turn?a.Info.h:a.Info.w,h=turn?a.Info.w:a.Info.h;
  if(x<0||y<0||x+w>Width(z)||y+h>Height(z))return false;
  if(z==Zone.Pouch&&(a.Info.Wearable||a.issued||(y+h-1)*4+x+w>pouchSize))return false;
  for(int j=y;j<y+h;j++)for(int i=x;i<x+w;i++)if(At(z,i,j,a)!=null)return false;
  return true;
 }
 static void Place(Thing a,Zone z,int x,int y,bool flip){
  a.zone=z;a.x=x;a.y=y;a.turned=flip;
 }
 bool First(Thing a,Zone z){
  for(int rotation=0;rotation<2;rotation++)
   for(int y=0;y<Height(z);y++)for(int x=0;x<Width(z);x++)
    if(Fits(a,z,x,y,rotation!=0)){Place(a,z,x,y,rotation!=0);return true;}
  return false;
 }
 bool Stow(Thing a)=>a.Info.Cells==1?(First(a,Zone.Pocket)||First(a,Zone.Pack)):(First(a,Zone.Pack)||First(a,Zone.Pocket));
 public bool Add(int id,bool issued=false){
  var a=new Thing(id,issued);
  var stack=items.Find(t=>t.zone!=Zone.Pouch&&t.Accept(a));
  if(stack!=null){stack.qty++;return true;}
  if(!Stow(a))return false;
  items.Add(a);return true;
 }
 // Reserve individual footprints in the requested grid, then commit as a group.
 public int LooseBatch(int id,Zone z,int x,int y,bool flip,bool reverse,int requested,bool apply){
  if(z>=Zone.Weapon||requested<=0||new Thing(id).Limit!=1)return 0;
  int first=items.Count;
  for(int n=0;n<requested;n++){
   var a=new Thing(id){reversed=reverse};
   if(n==0){
    if(!Fits(a,z,x,y,flip))break;
    Place(a,z,x,y,flip);
   }else if(!First(a,z))break;
   items.Add(a);
  }
  int fit=items.Count-first;
  if(!apply||fit!=requested)items.RemoveRange(first,fit);
  return fit;
 }
 public bool CanAdd(int id,bool issued=false){var a=new Thing(id,issued);return items.Exists(t=>t.zone!=Zone.Pouch&&t.Accept(a))||Stow(a);}
 struct Slot{
  Thing item;Zone zone;int x,y;bool turn;
  public Slot(Thing a){item=a;zone=a.zone;x=a.x;y=a.y;turn=a.turned;}
  public void Restore()=>Place(item,zone,x,y,turn);
 }
 bool Trial(Func<bool> change,bool preview){
  var saved=items.ConvertAll(a=>new Slot(a));
  bool ok=change()&&Valid();
  if(!ok||preview)foreach(var entry in saved)entry.Restore();
  return ok;
 }
 public bool Valid(){
  foreach(var a in items)if(a.qty<1||a.qty>a.Limit||!Fits(a,a.zone,a.x,a.y,a.turned))return false;
  return true;
 }
 bool Repack(){
  var list=items.FindAll(a=>a.zone!=Zone.Pouch&&a.zone<Zone.Weapon);
  list.Sort((a,b)=>b.Info.Cells.CompareTo(a.Info.Cells));
  foreach(var a in list)a.x=-100;
  foreach(var a in list)if(!Stow(a))return false;
  return true;
 }
 public bool Sort()=>Trial(Repack,false);
 public bool Move(Thing a,Zone z,int x=0,int y=0,bool flip=false,bool preview=false){
  if(!items.Contains(a))return false;
  return Trial(()=>{
   var prev=a.zone;
   if(z>=Zone.Weapon){
    if(z!=a.Info.slot||a.Loaded||bagId!=0)return false;
    var old=At(z);
    if(old==a)return true;
    int sx=a.x,sy=a.y;bool rot=a.turned;
    Place(a,z,0,0,false);
    if(old!=null){
     Place(old,prev,sx,sy,rot);
     if(!Valid()&&!Stow(old)&&z!=Zone.Back)return false;
    }
    return Valid()||(z==Zone.Back&&Repack());
   }
   if(!Fits(a,z,x,y,flip))return false;
   Place(a,z,x,y,flip);return true;
  },preview);
 }
 // An incoming item has no footprint until the whole transfer is legal.
 public bool Receive(int id,bool issued,Zone? area=null,int x=0,int y=0,bool rotate=false,bool preview=false){
  if(!area.HasValue)return preview?CanAdd(id,issued):Add(id,issued);
  var incoming=new Thing(id,issued){zone=Zone.Pocket,x=-100,y=-100};
  var stack=At(area.Value,x,y);
  if(stack!=null&&stack.Accept(incoming)){if(!preview)stack.qty++;return true;}
  items.Add(incoming);
  bool ok=Move(incoming,area.Value,x,y,rotate,preview);
  if(preview||!ok)items.Remove(incoming);
  return ok;
 }
 public bool Toggle(Thing a){
  if(!items.Contains(a)||!a.Info.Wearable)return false;
  if(a.zone<Zone.Weapon)return Move(a,a.Info.slot);
  if(a.zone==Zone.Back)return Move(a,Zone.Pocket);
  return Trial(()=>Stow(a),false);
 }
 public bool TakeOne(Thing a){
  if(!items.Contains(a))return false;
  if(a.qty==1)return Remove(a);
  a.qty--;return true;
 }
 public bool Remove(Thing a){
  if(!items.Contains(a))return false;
  if(a.Loaded)return false;
  if(a.zone==Zone.Back&&Used(Zone.Pack)>0)return false;
  return items.Remove(a);
 }
}
