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
  public readonly bool[] free=new bool[15],turned=new bool[15],reversed=new bool[15];
  public Cache(float p,bool b,int a,int c){
   pos=p;body=b;System.Array.Fill(items,-1);
   if(a>=0)Put(a,0,0,false,false);
   if(c>=0)Put(c,0,0,false,false);
  }
  public bool Empty=>System.Array.TrueForAll(items,id=>id<0);
  public bool Accessible=>!ground||!Empty;
  public bool Fits(RectInt box,int ignore=-1){
   if(box.x<0||box.y<0||box.xMax>5||box.yMax>3)return false;
   for(int i=0;i<items.Length;i++)if(i!=ignore&&items[i]>=0&&cells[i].Overlaps(box))return false;
   return true;
  }
  public int RoomFor(int id,int x,int y,bool turn,int max){
   var test=new Cache(pos,body,-1,-1);
   System.Array.Copy(items,test.items,items.Length);System.Array.Copy(cells,test.cells,cells.Length);
   int n=0;while(n<max&&test.Put(id,x,y,turn,false,n==0))n++;
   return n;
  }
  public bool Put(int id,int x,int y,bool rotate,bool starter,bool exact=false,bool preview=false,bool deposited=false){
   var spec=Loadout.Book[id];
   int slot=System.Array.IndexOf(items,-1);if(slot<0)return false;
   for(int j=0;j<(exact?1:15);j++){
    var box=new RectInt(exact?x:j%5,exact?y:j/5,rotate?spec.h:spec.w,rotate?spec.w:spec.h);
    if(!Fits(box))continue;
    if(!preview){mine[slot]=deposited;cells[slot]=box;items[slot]=id;free[slot]=starter;turned[slot]=rotate;reversed[slot]=false;}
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
  return preview||from.TakeOne(a);
 }
 public readonly List<Cache> caches=new();
 public readonly Loadout gear;
 public int[] stash=new int[Loadout.Book.Length];
 public int slots=>gear.Used();
 public int cash=>gear.Value;
 public int total,lost;
 public float searchAge,left,wait,full;
 public Cache active;
 public int weapon=>Arsenal.Original(gear.Worn(Zone.Weapon));
 public int protection=>Max(0,gear.Worn(Zone.Head)-53)+(gear.Worn(Zone.Armor) switch{23=>5,9=>10,24=>14,25=>18,_=>0})+(Built(19)?3:0)+(Built(29)?4:0);
 public static bool Great(int id)=>id==11||id==21||id==22||id==27||id==30||id==32;
 public int Reach=>weapon switch{11=>205,12=>148,20=>166,21=>222,22=>237,26=>181,27=>215,28=>174,29=>191,30=>228,31=>202,32=>245,-1=>111,_=>188};
 public static int DodgeFor(int blade,int part)=>(blade==12?16:Great(blade)?30:24)+(part==1?3:part==2?-5:0);
 public int DodgeCost=>DodgeFor(weapon,BladePart);
 public static int AttackFor(int blade,int part)=>(blade switch{11=>54,12=>34,20=>40,21=>76,22=>94,26=>46,27=>65,28=>49,29=>58,30=>82,31=>75,32=>102,_=>23})+(part==1?7:part==2?-2:0);
 public int damage=>AttackFor(weapon,BladePart)+ExtraDamage;
 public string BladeStats(int id,int preview=-1){
  int blade=Arsenal.Original(id),part=preview<0?Arsenal.Attachment(id):preview;
  int raw=AttackFor(blade,0),after=AttackFor(blade,part);
  string attack=part==0?raw.ToString():raw+" → "+after;
  string cost=part==0?DodgeFor(blade,0).ToString():DodgeFor(blade,0)+" → "+DodgeFor(blade,part);
  return "무기 공격 "+attack+"    ·    회피 기력 "+cost+"    ·    최종 공격 "+(after+ExtraDamage);
 }
 public int counter=>(weapon switch{28=>123,29=>133,30=>148,31=>145,32=>162,12=>104,26=>116,27=>130,20=>112,11=>120,21=>136,22=>152,_=>FirstDuel?36:20})+(Built(14)?15:0)+(Built(33)?20:0);
 public bool AtCamp=>state==State.Waiting&&index==0&&x<218&&!deployed;
 public bool Busy=>inspection>0||usingItem!=null||left>0||swing>0||hit>0||step>0||heal>0;
 public bool CanEdit=>!injured&&!Busy&&!won&&hp>0;
 public bool deployed;
 bool save,settled;
 Loadout medicineBag;
 public Loadout.Thing usingItem;
 public float useTime;
 string bankKey="bank.";
 public void Load(bool persist,string prefix="bank."){
  save=persist;bankKey=prefix;
  if(save)ReadBase();
  if(save)for(int i=0;i<stash.Length;i++){stash[i]=PlayerPrefs.GetInt(bankKey+i);total+=Loadout.Book[i].price*stash[i];}
  energy=MaxEnergy;if(save)ReadKit();
  FillCaches();
 }
 internal bool deferKit;
 float kitDeadline=-1;
 internal void FlushKit(bool force=true){
  if(kitDeadline<0||deferKit||!force&&Time.unscaledTime<kitDeadline)return;
  kitDeadline=-1;SaveHome();
 }
 void SaveBank(){
  if(!save)return;
  if(deferKit&&AtCamp&&!inField&&hp>0&&!won){kitDeadline=Time.unscaledTime+.48f;return;}
  kitDeadline=-1;
  for(int i=0;i<stash.Length;i++)PlayerPrefs.SetInt(bankKey+i,stash[i]);
  SaveKit();SaveBase();PlayerPrefs.Save();
 }
 public bool Withdraw(int id,Zone? area=null,int px=0,int py=0,bool rotate=false){
  if(!AtCamp||!CanEdit||id<0||id>=stash.Length||stash[id]<=0||!gear.Receive(id,false,area,px,py,rotate))return false;
  stash[id]--;total-=Loadout.Book[id].price;SaveBank();return true;
 }
 public bool ReturnToCamp(Loadout.Thing a,Loadout source=null){
  source??=gear;
  if(!AtCamp||!CanEdit||a.issued||(source!=gear&&!gear.items.Exists(b=>b.inner==source)&&!packed.Exists(b=>b.inner==source))||!source.Remove(a))return false;
  stash[a.id]+=a.qty;total+=a.Info.price*a.qty;SaveBank();return true;
 }
 public bool Leave(Loadout.Thing a){
  if(!CanEdit||!gear.TakeOne(a))return false;
  Cancel();
  var pile=new Cache(x,false,a.id,-1){issued=a.issued,opened=true,ground=true};
  pile.free[0]=a.issued;pile.mine[0]=true;pile.issued=false;
  caches.Insert(0,pile);return true;
 }
 void Drop(float at){
  if(plant&&Captain)bounty=true;
  bool blade=(route+index)%2==0;
  int a=hunter?15:Captain?11:index==0?9:index==1?11:5;
  int b=Captain?9:index==0?3:index==1?4:2;
  if(!hunter&&index==0&&district<=1&&!plant)a=blade?20:23;
  if(!hunter&&district>0&&index==1)a=blade?27:26;
  if(Captain&&district>=3&&(Deep||roll<22)){
   a=blade?21:24;
   if(district==5)b=blade?25:22;
   else b=blade?9:11;
  }
  if(!plant&&!hunter&&district==0){
   if(index==0){a=12;b=15;}
   if(index==1){a=roll>=8&&roll<20?11:route%3==0?26:route%3==1?20:23;b=14;}
  }
  var body=new Cache(at,true,a,b);
  if(district>0&&!hunter){
   if(index==0||Captain)body.Put(32+district,0,0,false,false);
   if(Captain||index==1&&roll<20)body.Put(27+district,0,0,false,false);
  }
  if(Deep&&Captain){
   int prize=district switch{2=>46,3=>49,4=>52,_=>53};
   if(!body.Put(prize,0,0,false,false))caches.Add(new Cache(at+50,false,prize,-1));
  }
  if(Hall&&Captain)body.Put(9,0,0,false,false);
  if(!hunter&&(roll+index*37+route*13)%100<(Captain?35:12)){
   int helm=53+Max(1,district);
   if(!body.Put(helm,0,0,false,false))caches.Add(new Cache(at-45,false,helm,-1));
  }
  if(!hunter&&((index==0&&roll%3==0)||(index==1&&roll%3==1)||Captain))
   body.Put(Arsenal.Serum+1+district,0,0,false,false);
  caches.Add(body);
 }
 public Cache Near(){
  Cache best=null;float dist=79;
  foreach(var c in caches)if(c.Accessible&&Abs(c.pos-x)<dist){best=c;dist=Abs(c.pos-x);}
  return best;
 }
 public void Cancel(){active=null;searchAge=left=wait=0;usingItem=null;useTime=0;}
 public bool injured;
 public int rescued;
 int freeCareUsed;
 public int FreeCare=>3-freeCareUsed;
 static readonly int[] CareFees={40,60,80,100,140,200};
 public int Fee{
  get{
   if(FreeCare>0)return 0;
   int stage=CareFees.Length-1;
   while(stage>0&&!Unlocked(stage))stage--;
   int price=CareFees[stage];
   return Built(4)?price*3/4:price;
  }
 }
 public int ExpandCost=>2*(gear.pouchSize-3);
 public bool ExpandPouch(){
  if(!AtCamp||!CanEdit||gear.pouchSize>=8||tokens<ExpandCost)return false;
  tokens-=ExpandCost;gear.pouchSize++;SaveHome();return true;
 }
 public bool Recover(bool paid){
  if(!AtCamp||!injured||hp<=0||paid&&dollars<Fee)return false;
  if(paid&&retryGuide&&FreeCare>0&&!WarnUnarmed)dollars=Max(dollars,5);
  if(paid){dollars-=Fee;if(FreeCare>0)freeCareUsed++;}
  hp=paid?100:30;injured=false;rescued=lost=0;SaveHome();return true;
 }
 public bool retryGuide;
 public string defeatCause="";
 public int parryAttempts,impacts,headHits;
 public string CombatRecord=>"처치 "+kills+"   ·   방어 "+blocks+"   ·   발사 "+rounds+"   ·   명중 "+impacts+"   ·   헤드샷 "+headHits;
 public string DefeatReport=>defeatCause+(parryAttempts>0?"   ·   패링 성공 "+parries+"/"+parryAttempts:"");
 void Lose(string cause){
  if(settled)return;
  defeatCause=cause;
  retryGuide=tutorialRun&&district==0;
  ResolveOperation(false);settled=true;inField=deployed=true;lost=cash;rescued=0;
  foreach(var a in gear.items)if(a.zone==Zone.Pouch){
   stash[a.id]+=a.qty;rescued+=a.qty;
   int value=a.Info.price*a.qty;total+=value;lost-=value;
  }
  gear.items.Clear();Cancel();injured=true;SaveBank();
 }
 public int tokenGain,dollarGain;
 void Bank(){
  if(settled||hp<=0)return;
  retryGuide=false;
  settled=true;int priorTokens=tokens,priorDollars=dollars;Rewards();
  if(district==0&&inspected&&!report){report=true;tokens+=3;}
  tokenGain=tokens-priorTokens;dollarGain=dollars-priorDollars;
  void Store(Loadout bag){
   foreach(var a in bag.items){
    if(!a.issued){stash[a.id]+=a.qty;total+=a.Info.price*a.qty;}
    if(a.Loaded)Store(a.inner);
   }
  }
  Store(gear);
  SaveBank();Cancel();
 }
 public float recovery;
 public bool Use(Loadout.Thing a,Loadout source=null){
  source??=gear;
  if(!CanEdit||!source.items.Contains(a)||(source!=gear&&!gear.items.Exists(t=>t.inner==source)))return false;
  if(a.id==Arsenal.Smoke)return DeploySmoke(a,source);
  if(a.id==13&&energy<MaxEnergy){energy=Min(MaxEnergy,energy+45);source.TakeOne(a);return true;}
  if((a.id==Arsenal.Serum&&hp<100&&recovery<=0)||(a.id==14&&hp<100)||(a.id==15&&bleed)){
   Cancel();medicineBag=source;usingItem=a;useTime=a.id==Arsenal.Serum?1:a.id==14?Healing:Treatment;return true;
  }
  return false;
 }
 void Treat(float d,Keys k){
  if(usingItem==null)return;
  if(k.attack||k.block||k.low||k.evade||k.cancel||hit>0){Cancel();return;}
  useTime-=d;
  if(useTime>0)return;
  if(medicineBag.TakeOne(usingItem)){
   if(usingItem.id==Arsenal.Serum)recovery=6;else if(usingItem.id==14)hp=Min(100,hp+(Built(11)?65:50));else bleed=false;
   Sound("cloth",.48f);
  }
  usingItem=null;
 }
 public bool Pick(int i,Zone? area=null,int px=0,int py=0,bool rotate=false,Loadout to=null){
  if(active==null||!active.opened||!CanEdit||i<0||i>=active.items.Length)return false;
  int id=active.items[i];if(id<0)return false;
  if(to!=null&&to!=gear&&!gear.items.Exists(a=>a.inner==to))return false;
  var spec=Loadout.Book[id];
  if(!area.HasValue&&(to==null||to==gear)&&spec.Wearable&&gear.Worn(spec.slot)<0&&!active.mine[i])area=spec.slot;
  if(!(to??gear).Receive(id,active.issued||active.free[i],area,px,py,rotate)){full=1.3f;return false;}
  active.items[i]=-1;active.mine[i]=false;
  if(active.Empty&&active.ground)Cancel();
  Sound(id==14||id==15?"itemTurn":"itemClink",.16f);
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
   active=k.target!=null&&caches.Contains(k.target)&&k.target.Accessible&&Abs(x-k.target.pos)<79?k.target:Near();if(active!=null){left=wait=SearchSeconds(active);Sound(active.opened?"itemTurn":"pocketOpen",active.opened?.16f:.36f);}
  }
  if(active==null)return;
  searchAge+=d;
  if(left>0){
   left=Max(0,left-d);if(left>0)return;wait=0;
   active.opened=true;Sound("itemClink",.19f);
   return;
  }
  if(k.pick>0)Pick(k.pick-1);
 }
}
