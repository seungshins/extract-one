using UnityEngine;
public sealed partial class Raid {
 public int dollars,tokens,copper,coil;
 public bool inspected,report,powered;
 public float inspection;
 public bool CanCheck=>!plant&&state==State.Clear&&Mathf.Abs(x-2310)<81&&!inspected&&district>0&&!Completed(district);
 public bool CanPower=>AtCamp&&CanEdit&&!powered&&tokens>=3&&copper==2&&coil==1;
 public bool Need(int id)=>id==0?copper<2:id==2&&coil<1;
 public bool Stocked(int id)=>id>=0&&id<stash.Length&&stash[id]>0;
 static readonly string[] events={"dollars","tokens","copper","coil","report","generator","pouch","injured","rescued","loss","departed","coins","implant","training","xp","minerOff","jobs","freeCareUsed","retryGuide"};
 public static void EraseTest(string prefix){
  if(!prefix.StartsWith("qa.grid."))return;
  ClearSave(prefix);
 }
 int introductions;
 public bool TraitorDown=>(introductions&256)!=0;
 void RecordTraitor(){
  introductions|=256;
  if(save){PlayerPrefs.SetInt(bankKey+"introductions",introductions);PlayerPrefs.Save();}
 }
 public bool FirstArrival=>(introductions&(1<<district))==0;
 public void FinishArrival(){
  introductions|=1<<district;
  if(save){PlayerPrefs.SetInt(bankKey+"introductions",introductions);PlayerPrefs.Save();}
 }
 public void ResetProgress(){if(save)ClearSave(bankKey);}
 static void ClearSave(string prefix){
  for(int id=1;id<=36;id++)PlayerPrefs.DeleteKey(prefix+"site."+id);
  PlayerPrefs.DeleteKey(prefix+"flipped");PlayerPrefs.DeleteKey(prefix+"refinement");
  for(int g=0;g<6;g++)PlayerPrefs.DeleteKey(prefix+"yard."+g);
  PlayerPrefs.DeleteKey(prefix+"introductions");PlayerPrefs.DeleteKey(prefix+"packs");PlayerPrefs.DeleteKey(prefix+"kit");PlayerPrefs.DeleteKey(prefix+"lastDistrict");
  for(int i=0;i<Loadout.Book.Length;i++){PlayerPrefs.DeleteKey(prefix+i);PlayerPrefs.DeleteKey(prefix+"cell."+i);}
  PlayerPrefs.DeleteKey(prefix+"operations");PlayerPrefs.DeleteKey(prefix+"missions");for(int i=2;i<=36;i++)PlayerPrefs.DeleteKey(prefix+"facility."+i);
  foreach(string name in events)PlayerPrefs.DeleteKey(prefix+name);
  PlayerPrefs.Save();
 }
 void ReadBase(){
  Facilities(false);refinement=PlayerPrefs.GetInt(bankKey+"refinement");
  int Read(string key)=>PlayerPrefs.GetInt(bankKey+key);
  dollars=Read(events[0]);tokens=Read(events[1]);copper=Read(events[2]);coil=Read(events[3]);
  gear.pouchSize=Mathf.Clamp(Read("pouch"),4,8);
  retryGuide=Read("retryGuide")==1; tutorialRun=retryGuide;
  freeCareUsed=Mathf.Clamp(Read("freeCareUsed"),0,3);injured=Read("injured")==1;rescued=Read("rescued");lost=Read("loss");
  coins=Read("coins");implant=Read("implant");training=Read("training");xp=Read("xp");minerOff=Read("minerOff")==1;jobs=Read("jobs");
  introductions=Read("introductions");operationLog=Read("operations");lastDistrict=Read("lastDistrict");
  hasDeparted=Read("departed")!=0||rescued>0||lost>0||Read("missions")!=0;
  report=Read(events[4])==1;powered=Read(events[5])==1;ReadSites();
 }
 void SaveBase(){
  Facilities(true);PlayerPrefs.SetInt(bankKey+"refinement",refinement);
  PlayerPrefs.SetInt(bankKey+"flipped",reversed);
  for(int g=0;g<6;g++)PlayerPrefs.SetInt(bankKey+"yard."+g,(int)yard[g].x*1000+(int)yard[g].y);
  int[] values={dollars,tokens,copper,coil,report?1:0,powered?1:0,gear.pouchSize,injured?1:0,rescued,lost,hasDeparted?1:0,coins,implant,training,xp,minerOff?1:0,jobs,freeCareUsed,retryGuide?1:0};
  for(int i=0;i<events.Length;i++)PlayerPrefs.SetInt(bankKey+events[i],values[i]);
 }
 public static int Resale(Loadout.Thing a)=>a.issued?Mathf.Max(1,a.Info.price/20):a.Info.price;
 public bool SellCarried(Loadout.Thing a,Loadout source,int count){
  if(!AtCamp||!CanEdit||source==null||a==null||a.Loaded||count<=0||a.qty<count||
    (source!=gear&&!gear.items.Exists(t=>t.inner==source))||!source.items.Contains(a))return false;
  if(count==a.qty){if(!source.Remove(a))return false;}else a.qty-=count;
  tokens+=count*Arsenal.VaultTokens(a.id);
  dollars+=count*Resale(a);SaveBank();return true;
 }
 public bool Sell(int id,int count=1){
  if(!AtCamp||!CanEdit||!Stocked(id)||count<1||count>stash[id])return false;
  int amount=Loadout.Book[id].price*count;
  tokens+=count*Arsenal.VaultTokens(id);
  stash[id]-=count;total-=amount;dollars+=amount;SaveBank();return true;
 }
 public bool Deliver(int id){
  if(!AtCamp||!CanEdit||!Stocked(id)||!Need(id))return false;
  stash[id]--;total-=Loadout.Book[id].price;
  if(id==0)copper++;else coil++;
  SaveBank();return true;
 }
 public int Cost(int id)=>Arsenal.Basic(id)?5:(id<13||id>15)&&id!=Arsenal.Serum?0:Mathf.CeilToInt(Loadout.Book[id].price*(powered?1.10f:1.35f));
 public bool Buy(int id,int count=1){
  int cost=Cost(id);if(!AtCamp||!CanEdit||cost==0||count<1||count>dollars/cost)return false;
  dollars-=cost*count;stash[id]+=count;total+=Loadout.Book[id].price*count;SaveBank();return true;
 }
 public bool RestorePower(){
  if(!CanPower)return false;
  powered=true;tokens-=3;Sound("sword_clash",.25f);SaveBank();return true;
 }
 bool Inspect(float d, Keys k){
  if(!CanCheck||k.dir!=0||k.cancel||k.attack||k.evade||k.block||k.low||k.aid||active!=null||usingItem!=null){
   inspection=0;return false;
  }
  if(k.search&&inspection>0){inspection=0;return true;}
  if(k.search&&CanEdit){inspection=1.6f;Sound("cloth",.45f);}
  if(inspection<=0)return false;
  inspection-=d;
  if(inspection<=0){inspected=true;Sound("parry_ting",.39f);}
  return true;
 }
}
