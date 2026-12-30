using UnityEngine;
using System.Collections.Generic;
using static UnityEngine.Mathf;
using Zone=Loadout.Zone;
public sealed partial class Raid {
 public class Cache {
  public float pos;public bool body,opened,issued,ground;
  public readonly bool[] mine=new bool[15];
  public bool Stored=>System.Array.IndexOf(mine,true)>=0;
  public string Status=>Empty?"비어 있음":!opened?"미수색":Stored?"보관 중":"확인 완료";
  public readonly int[] items=new int[15];
  public readonly RectInt[] cells=new RectInt[15];
  public readonly bool[] free=new bool[15],turned=new bool[15];
  public Cache(float p,bool b,int a,int c){
   pos=p;body=b;System.Array.Fill(items,-1);
   if(a>=0)Put(a,0,0,false,false);
   if(c>=0)Put(c,0,0,false,false);
  }
  public bool Empty=>System.Array.TrueForAll(items,id=>id<0);
  public bool Accessible=>!ground||!Empty;
  public bool Fits(RectInt box){
   if(box.x<0||box.y<0||box.xMax>5||box.yMax>3)return false;
   for(int i=0;i<items.Length;i++)if(items[i]>=0&&cells[i].Overlaps(box))return false;
   return true;
  }
  public bool Put(int id,int x,int y,bool rotate,bool starter,bool exact=false,bool preview=false,bool deposited=false){
   var spec=Loadout.Book[id];
   int slot=System.Array.IndexOf(items,-1);if(slot<0)return false;
   for(int j=0;j<(exact?1:15);j++){
    var box=new RectInt(exact?x:j%5,exact?y:j/5,rotate?spec.h:spec.w,rotate?spec.w:spec.h);
    if(!Fits(box))continue;
    if(!preview){mine[slot]=deposited;cells[slot]=box;items[slot]=id;free[slot]=starter;turned[slot]=rotate;}
    return true;
   }
   return false;
  }
 }
 public bool Deposit(Loadout from,Loadout.Thing a,int x,int y,bool rot,bool preview){
  if(!CanEdit||active==null||!active.opened||!from.items.Contains(a)||a.Loaded||
    (from!=gear&&!gear.items.Exists(t=>t.inner==from))||
    (a.zone==Zone.Back&&gear.Used(Zone.Pack)>0))return false;
  if(!active.Put(a.id,x,y,rot,a.issued,true,preview,true))return false;
  return preview||from.Remove(a);
 }
 public readonly List<Cache> caches=new();
 public readonly Loadout gear=new();
 public int[] stash=new int[Loadout.Book.Length];
 Loadout receiver;Zone? destination;int targetX,targetY;bool targetRot;
 public int slots=>gear.Used();
 public int cash=>gear.Value;
 public int total,lost,selected=-1;
 public float searchAge,left,wait,full;
 public Cache active;
 public int weapon=>gear.Worn(Zone.Weapon);
 public int protection=>(gear.Worn(Zone.Armor)==9?10:0)+(Built(19)?3:0)+(Built(29)?4:0);
 public int damage=>(weapon==11?46:weapon==12?34:12)+ExtraDamage;
 public int counter=>(weapon==11?120:weapon==12?104:20)+(Built(14)?15:0)+(Built(33)?20:0);
 public bool AtCamp=>state==State.Waiting&&index==0&&x<218&&!deployed;
 public bool Busy=>inspection>0||usingItem!=null||left>0||swing>0||hit>0||step>0||heal>0;
 public bool CanEdit=>!Busy&&!won&&hp>0;
 public bool deployed;
 bool save,settled;
 public Loadout.Thing usingItem;
 public float useTime;
 string bankKey="bank.";
 public void Load(bool persist,string prefix="bank."){
  save=persist;bankKey=prefix;
  if(save)ReadBase();
  if(save)for(int i=0;i<stash.Length;i++){stash[i]=PlayerPrefs.GetInt(bankKey+i);total+=Loadout.Book[i].price*stash[i];}
  FillCaches();
 }
 void SaveBank(){
  if(!save)return;
  for(int i=0;i<stash.Length;i++)PlayerPrefs.SetInt(bankKey+i,stash[i]);
  SaveBase();PlayerPrefs.Save();
 }
 public bool Withdraw(int id,Zone? area=null,int px=0,int py=0,bool rotate=false){
  if(!AtCamp||!CanEdit||id<0||id>=stash.Length||stash[id]<=0||!gear.Receive(id,false,area,px,py,rotate))return false;
  stash[id]--;total-=Loadout.Book[id].price;SaveBank();return true;
 }
 public bool ReturnToCamp(Loadout.Thing a){
  if(!AtCamp||!CanEdit||a.issued||!gear.Remove(a))return false;
  stash[a.id]++;total+=a.Info.price;SaveBank();return true;
 }
 public bool Leave(Loadout.Thing a){
  if(!CanEdit||!gear.Remove(a))return false;
  Cancel();
  var pile=new Cache(x,false,a.id,-1){issued=a.issued,opened=true,ground=true};
  pile.free[0]=a.issued;pile.mine[0]=true;pile.issued=false;
  caches.Insert(0,pile);return true;
 }
 void Drop(float at)=>caches.Add(new Cache(at,true,hunter?15:Captain?11:index==0?9:index==1?11:5,Captain?9:index==0?3:index==1?4:2));
 public Cache Near(){
  Cache best=null;float dist=79;
  foreach(var c in caches)if(c.Accessible&&Abs(c.pos-x)<dist){best=c;dist=Abs(c.pos-x);}
  return best;
 }
 public void Cancel(){active=null;selected=-1;searchAge=left=wait=0;usingItem=null;useTime=0;}
 void Lose(){lost=cash;gear.items.Clear();Cancel();}
 void Bank(){
  if(settled||hp<=0)return;
  settled=true;Rewards();
  if(district==0&&inspected&&!report){report=true;tokens+=3;}
  void Store(Loadout bag){
   foreach(var a in bag.items){
    if(!a.issued){stash[a.id]++;total+=a.Info.price;}
    if(a.Loaded)Store(a.inner);
   }
  }
  Store(gear);
  SaveBank();Cancel();
 }
 public bool Use(Loadout.Thing a){
  if(!CanEdit||!gear.items.Contains(a))return false;
  if(a.id==13&&energy<100){energy=Min(100,energy+45);gear.Remove(a);return true;}
  if((a.id==14&&hp<100)||(a.id==15&&bleed)){
   Cancel();usingItem=a;useTime=a.id==14?Healing:Treatment;return true;
  }
  return false;
 }
 void Treat(float d,Keys k){
  if(usingItem==null)return;
  if(k.dir!=0||k.attack||k.block||k.low||k.evade||k.cancel||hit>0){Cancel();return;}
  useTime-=d;
  if(useTime>0)return;
  if(gear.Remove(usingItem)){
   if(usingItem.id==14)hp=Min(100,hp+(Built(11)?65:50));else bleed=false;
   Sound("cloth",.48f);
  }
  usingItem=null;
 }
 public bool Pick(int i,Zone? area=null,int px=0,int py=0,bool rotate=false,Loadout to=null){
  if(active==null||!active.opened||!CanEdit||i<0||i>=active.items.Length)return false;
  int id=active.items[i];if(id<0)return false;
  if(to!=null&&to!=gear&&!gear.items.Exists(a=>a.inner==to))return false;
  receiver=to??gear;
  if(!receiver.Receive(id,active.issued||active.free[i],area,px,py,rotate,true)){full=1.3f;return false;}
  destination=area;targetX=px;targetY=py;targetRot=rotate;
  selected=i;left=wait=(.32f+.21f*Loadout.Book[id].Cells)*(Built(22)?.8f:1);Sound("cloth",.3f);
  return true;
 }
 void Search(float d,Keys k){
  full-=d;if(Inspect(d,k))return;
  if(usingItem!=null){Treat(d,k);return;}
  if(k.dir!=0||k.cancel||k.attack||k.block||k.evade||k.aid||hit>0||step>0||swing>0||k.low){
   Cancel();return;
  }
  if(k.search){
   if(active!=null){Cancel();return;}
   active=k.target!=null&&caches.Contains(k.target)&&k.target.Accessible&&Abs(x-k.target.pos)<79?k.target:Near();if(active!=null){left=wait=active.opened?0:(active.body?1.65f:2.1f)*(1-(Built(10)?.15f:0)-(Built(17)?.1f:0)-(Built(32)?.15f:0));Sound("cloth",.5f);}
  }
  if(active==null)return;
  searchAge+=d;
  if(left>0){
   left-=d;if(left>0)return;
   active.opened=true;Sound("cloth",.37f);
   if(selected>=0){
    int id=active.items[selected];
    if(receiver.Receive(id,active.issued||active.free[selected],destination,targetX,targetY,targetRot)){active.items[selected]=-1;active.mine[selected]=false;}
    else full=1.3f;
    selected=-1;
    if(active.Empty&&active.ground)Cancel();
   }
   return;
  }
  if(k.pick>0)Pick(k.pick-1);
 }
}
