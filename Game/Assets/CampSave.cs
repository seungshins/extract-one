using System;
using System.Collections.Generic;
using UnityEngine;
using B=Loadout;

public sealed partial class Raid{
 // The warehouse stores counts by ID. Pin each occupied footprint independently of collection order.
 public readonly int[] cells=new int[B.Book.Length]; // 1-based, row major across pages
 [Serializable] sealed class PackState{
  public List<Entry> entries=new();
  public float hp,energy;
  public void Capture(B bag,int parent=-1){
   foreach(var a in bag.items){
    int index=entries.Count;
    entries.Add(new Entry{id=a.id,issued=a.issued,qty=a.qty,x=a.x,y=a.y,z=a.zone,turn=a.turned,reverse=a.reversed,parent=parent});
    if(a.Loaded)Capture(a.inner,index);
   }
  }
  public bool Restore(B target){
   if(entries==null||entries.Count>320)return false;
   var temp=new B(false){pouchSize=target.pouchSize};var all=new List<B.Thing>();
   foreach(var e in entries){
    if(e==null||e.id<0||e.id>=B.Book.Length||e.parent>=all.Count||e.parent< -1||e.z<B.Zone.Pouch||e.z>B.Zone.Rifle)return false;
    var bag=e.parent<0?temp:temp.Interior(all[e.parent]);
    if(bag==null)return false;
    var a=new B.Thing(e.id,e.issued){qty=e.qty,zone=e.z,x=e.x,y=e.y,turned=e.turn,reversed=e.reverse};
    bag.items.Add(a);all.Add(a);
   }
   if(!temp.Valid()||temp.items.Exists(t=>t.Loaded&&!t.inner.Valid()))return false;
   target.items.Clear();target.items.AddRange(temp.items);return true;
  }
 }
 [Serializable] sealed class Entry{
  public int id,x,y,qty,parent;
  public B.Zone z;
  public bool issued,turn,reverse;
 }
 bool inField;
 public int lastDistrict;
 public int DepartureZone=>Unlocked(lastDistrict)?lastDistrict:0;
 public bool hasDeparted;
 public bool WarnUnarmed{
  get{
   if(!hasDeparted||weapon>=0)return false;
   for(int id=0;id<stash.Length;id++)if(Stocked(id)&&B.Book[id].slot==B.Zone.Weapon)return true;
   return false;
  }
 }
 public bool tutorialRun;
 public bool IssueTutorialKit(){
  if(!save||hasDeparted||injured||district!=0||!AtCamp)return false;
  tutorialRun=true;
  if(PlayerPrefs.HasKey(bankKey+"kit")||gear.items.Count!=0||total>0||report||jobs>0)return false;
  if(!gear.Receive(12,true,B.Zone.Weapon)||!gear.Add(15,true)||!gear.Add(15,true)||!gear.Add(Arsenal.Serum,true)){
   gear.items.Clear();return false;
  }
  SaveHome();return true;
 }
 public int TutorialAid=>!tutorialRun||hp<=0||won||usingItem!=null?-1:
  bleed&&gear.Find(15)!=null?15:hp<=50&&recovery<=0&&gear.Find(Arsenal.Serum)!=null?Arsenal.Serum:-1;
 public void BeginRaid(){
  lastDistrict=district;
  if(save)PlayerPrefs.SetInt(bankKey+"lastDistrict",district);
  hasDeparted=true;
  if(save)PlayerPrefs.SetInt(bankKey+"departed",1);
  inField=deployed=true;
  if(save){PlayerPrefs.DeleteKey(bankKey+"kit");PlayerPrefs.Save();}
 }
 public void SaveHome(){
  if(save&&!inField&&AtCamp&&!won&&hp>0)SaveBank();
 }
 void SaveKit(){
  for(int i=0;i<cells.Length;i++){
   if(!Stocked(i))cells[i]=0;
   PlayerPrefs.SetInt(bankKey+"cell."+i,cells[i]);
  }
  if(inField||won||hp<=0){PlayerPrefs.DeleteKey(bankKey+"kit");return;}
  if(!AtCamp)return;
  var kit=new PackState{hp=hp,energy=energy};kit.Capture(gear);
  PlayerPrefs.SetString(bankKey+"kit",JsonUtility.ToJson(kit));
 }
 void ReadKit(){
  for(int i=0;i<cells.Length;i++)if(Stocked(i))cells[i]=PlayerPrefs.GetInt(bankKey+"cell."+i);
  string json=PlayerPrefs.GetString(bankKey+"kit","");
  if(json.Length==0)return;
  try{
   var kit=JsonUtility.FromJson<PackState>(json);
   if(kit!=null&&kit.Restore(gear)){hp=Mathf.Clamp(kit.hp,1,100);energy=Mathf.Clamp(kit.energy,0,100);}
   else Debug.LogWarning("Invalid home loadout");
  }catch(ArgumentException){Debug.LogWarning("Unreadable home loadout");}
 }
}
