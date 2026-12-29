using UnityEngine;
using System.Collections.Generic;
using static UnityEngine.Mathf;
public sealed partial class Raid {
 public class Cache {
  public float pos;public bool body,opened;
  public int[] items;
  public Cache(float p,bool b,int a,int c){pos=p;body=b;items=new[]{a,c};}
  public bool Empty=>items[0]<0&&items[1]<0;
 }
 public readonly List<Cache> caches=new();
 public readonly string[] names={"구리선","배터리","코일","광학계","구동기","인증 칩","고철"};
 public readonly int[] size={1,2,3,2,3,1,1},value={45,180,130,340,480,260,25};
 public int[] bag=new int[7],stash=new int[7];
 public int slots,cash,total,lost,selected=-1;
 public float searchAge,left,wait,full;
 public Cache active;
 bool save;
 public void Load(bool persist){
  save=persist;
  if(save)for(int i=0;i<stash.Length;i++){stash[i]=PlayerPrefs.GetInt("bank."+i);total+=value[i]*stash[i];}
  for(int i=0;i<3;i++)caches.Add(new Cache(cover[i]-138,false,i,6-(i+route)%3));
 }
 void Drop(float at)=>caches.Add(new Cache(at,true,3+(index+route)%3,index));
 public Cache Near(){
  Cache best=null;float dist=79;
  foreach(var c in caches)if(!c.Empty&&Abs(c.pos-x)<dist){best=c;dist=Abs(c.pos-x);}
  return best;
 }
 public void Cancel(){active=null;selected=-1;searchAge=left=wait=0;}
 void Lose(){lost=cash;cash=slots=0;System.Array.Clear(bag,0,bag.Length);Cancel();}
 void Bank(){
  total+=cash;
  for(int i=0;i<bag.Length;i++){stash[i]+=bag[i];if(save)PlayerPrefs.SetInt("bank."+i,stash[i]);}
  if(save)PlayerPrefs.Save();
 }
 void Search(float d,Keys k){
  full-=d;
  if(k.dir!=0||k.cancel||k.attack||k.block||k.evade||k.aid||hit>0||step>0||swing>0||k.low){
   Cancel();return;
  }
  if(k.search){
   if(active!=null){Cancel();return;}
   active=Near();if(active!=null){left=wait=active.opened?0:active.body?1.65f:2.1f;Sound("cloth",.5f);}
  }
  if(active==null)return;
  searchAge+=d;
  if(left>0){
   left-=d;if(left>0)return;
   active.opened=true;Sound("cloth",.37f);
   if(selected>=0){
    int id=active.items[selected];active.items[selected]=-1;
    slots+=size[id];cash+=value[id];bag[id]++;selected=-1;
    if(active.Empty)Cancel();
   }
   return;
  }
  if(k.pick>0&&k.pick<=2){
   int id=active.items[k.pick-1];if(id<0)return;
   if(slots+size[id]>16){full=1;return;}
   selected=k.pick-1;left=wait=.32f+.21f*size[id];Sound("cloth",.3f);
  }
 }
}
