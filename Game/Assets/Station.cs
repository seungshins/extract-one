using UnityEngine;
public sealed partial class Raid {
 public int dollars,tokens,copper,coil;
 public bool inspected,report,powered;
 public float inspection;
 public bool CanCheck=>!plant&&state==State.Clear&&Mathf.Abs(x-2310)<81&&!inspected&&(district==0?!report:!Completed(district));
 public bool CanPower=>AtCamp&&CanEdit&&!powered&&report&&tokens>=3&&copper==2&&coil==1;
 public bool Need(int id)=>id==0?copper<2:id==2&&coil<1;
 public bool Stocked(int id)=>id>=0&&id<stash.Length&&stash[id]>0;
 static readonly string[] events={"dollars","tokens","copper","coil","report","generator"};
 public static void EraseTest(string prefix){
  if(!prefix.StartsWith("qa.grid."))return;
  for(int i=0;i<Loadout.Book.Length;i++)PlayerPrefs.DeleteKey(prefix+i);
  PlayerPrefs.DeleteKey(prefix+"missions");for(int i=2;i<=36;i++)PlayerPrefs.DeleteKey(prefix+"facility."+i);
  foreach(string name in events)PlayerPrefs.DeleteKey(prefix+name);
  PlayerPrefs.Save();
 }
 void ReadBase(){
  Facilities(false);
  int Read(string key)=>PlayerPrefs.GetInt(bankKey+key);
  dollars=Read(events[0]);tokens=Read(events[1]);copper=Read(events[2]);coil=Read(events[3]);
  report=Read(events[4])==1;powered=Read(events[5])==1;
 }
 void SaveBase(){
  Facilities(true);
  int[] values={dollars,tokens,copper,coil,report?1:0,powered?1:0};
  for(int i=0;i<events.Length;i++)PlayerPrefs.SetInt(bankKey+events[i],values[i]);
 }
 public bool Sell(int id){
  if(!AtCamp||!CanEdit||!Stocked(id))return false;
  int amount=Loadout.Book[id].price;
  stash[id]--;total-=amount;dollars+=amount;SaveBank();return true;
 }
 public bool Deliver(int id){
  if(!AtCamp||!CanEdit||!Stocked(id)||!Need(id))return false;
  stash[id]--;total-=Loadout.Book[id].price;
  if(id==0)copper++;else coil++;
  SaveBank();return true;
 }
 public int Cost(int id)=>id<13||id>15?0:Mathf.CeilToInt(Loadout.Book[id].price*(powered?1.10f:1.35f));
 public bool Buy(int id){
  int cost=Cost(id);if(!AtCamp||!CanEdit||cost==0||cost>dollars)return false;
  dollars-=cost;stash[id]++;total+=Loadout.Book[id].price;SaveBank();return true;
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
