using System;
using System.Collections.Generic;

// A thing keeps its identity during a drag. A change commits only after all cells validate.
public sealed class Loadout {
 public enum Zone { Pouch=-1,Pocket=0,Pack,Weapon,Armor,Back }
 public sealed class Spec {
  public readonly string name,picture,detail,type;
  public readonly int w,h,price;
  public readonly Zone slot;
  public Spec(string n,string pic,int width,int height,int dollars,string category,string use,Zone where=Zone.Pocket){
   name=n;picture=pic;w=width;h=height;price=dollars;type=category;detail=use;slot=where;
  }
  // Values are final sale amounts. Bands also apply to older saved item IDs.
  public int Rank=>price>=950?4:price>=600?3:price>=300?2:price>=100?1:0;
  public string Grade=>Rank switch{4=>"전설",3=>"영웅",2=>"희귀",1=>"고급",_=>"일반"};
  public int Cells=>w*h;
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
  new Spec("폐철도 벌목도","Kit4",3,1,375,"대검","공격 46 · 리치 188 · 회피 기력 30",Zone.Weapon),
  new Spec("정찰 단검","Blade0",2,1,80,"단검","공격 34 · 리치 148 · 회피 기력 16",Zone.Weapon),
  new Spec("야전 수통","Kit6",1,2,65,"소모품","한 번 사용하면 기력 45 회복."),
  new Spec("응급 처치 키트","Kit7",2,1,125,"의약품","정지 상태로 5초 치료. 체력 50 회복."),
  new Spec("압박 붕대","Relic4",1,1,30,"의약품","정지 상태로 2초 동안 출혈을 막는다."),
  new Spec("판스프링","Part0",1,1,75,"공방 부품","수동공방과 총몸선반의 소재다."),
  new Spec("냉각판","Part1",2,1,520,"산업 부품","냉각탑과 전력분배기에 쓰인다."),
  new Spec("렌즈","Part2",2,1,720,"광학 부품","상층 광학 장비의 핵심 소재다."),
  new Spec("위상핵","Part3",3,1,950,"도시 동력","중심부 송전망의 전원이다."),
  new Spec("경비용 군도","Grade0",2,1,210,"군도","공격 40 · 리치 166 · 회피 기력 24",Zone.Weapon),
  new Spec("자광 절단검","Grade1",3,1,810,"대검","공격 54 · 리치 188 · 회피 기력 30",Zone.Weapon),
  new Spec("여명 집행검","Grade2",3,1,1480,"대검","공격 62 · 리치 188 · 회피 기력 30",Zone.Weapon),
  new Spec("경비용 조끼","Grade3",2,2,235,"몸통","검격 피해를 5 줄인다.",Zone.Armor),
  new Spec("자광 복합갑","Grade4",2,2,865,"몸통","검격 피해를 14 줄인다.",Zone.Armor),
  new Spec("여명 외골갑","Grade5",2,2,1560,"몸통","검격 피해를 18 줄인다.",Zone.Armor),
  new Spec("철도 장검","Blade1",3,1,250,"장검","공격 43 · 리치 176 · 회피 기력 24",Zone.Weapon),
  new Spec("철갑 대검","Blade2",3,1,510,"대검","공격 51 · 리치 198 · 회피 기력 30",Zone.Weapon)
 };
 public sealed class Thing {
  public readonly int id;
  public readonly bool issued;
  public int qty=1;
  public int Limit=>id switch{0 or 5=>10,15=>5,13=>2,_=>1};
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
 public int Width(Zone z)=>z==Zone.Pouch?4:z==Zone.Pocket?(bagId==0?4:0):z==Zone.Pack?(Worn(Zone.Back)==8?5:Worn(Zone.Back)==7?4:0):1;
 public int Height(Zone z)=>z==Zone.Pouch?2:z==Zone.Pocket?(bagId==0?2:0):z==Zone.Pack?(Worn(Zone.Back)==8?4:Worn(Zone.Back)==7?4:0):1;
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
