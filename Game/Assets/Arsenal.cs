using UnityEngine;
using System;
using B=Loadout;
using Z=Loadout.Zone;
using static UnityEngine.Mathf;

public static class Arsenal {
 public const int Base=67;
 public static readonly string[] names={"연장 총열","경량 총열","반사 조준기","망원 조준기","경량 견착대","완충 견착대","경비 카빈","돌격소총","순찰 권총","사냥 소총","레이저 소총"};
 public static readonly int[] parts={6,16,3,18,6,17,6,4,6,6,18}, secondary={16,0,0,3,0,16,0,2,0,3,1};
 public static readonly int[] facilities={9,3,3,13,3,9,1,9,1,3,25};
 public static readonly int[] costs={2,1,1,3,1,2,1,3,1,2,8};
 public static readonly string[] effects={"위력 상승 · 느린 연사","빠른 연사 · 위력 감소","이동 사격 분산 감소","정밀 조준 분산 크게 감소","이동 속도 상승","반동 감소 · 이동 둔화"};
 public static readonly int[] prices={205,120,265,485,105,270};
 public static int Gun(int model,int barrel=0,int optic=0,int stock=0)=>Base+model*27+barrel+optic*3+stock*9;
 public const int FieldBase=Base+27*Models;
 public static int Model(int id)=>id<Base?-1:((id-Base)/27)%Models;
 public static int Salvaged(int model)=>FieldBase+model*27;
 public static int Mod(int id,int slot)=>id<Base?0:((id-Base)/(slot==0?1:slot==1?3:9))%3;
 public static int Part(int slot,int n)=>60+slot*2+n;
 public static int Output(int i)=>i<6?61+i:Gun(i-6);
 public const int Models=5;
 static readonly int[] damage={36,22,20,76,12},values={170,240,95,215,285},range={820,660,328,980,540};
 static readonly float[] cycle={.43f,.19f,.265f,1.09f,.108f},kick={1.5f,1,.76f,2.8f,.22f},speed={1,.95f,1.21f,.85f,.92f};
 public static int Range(int id)=>range[Model(id)];
 public static int Damage(int id)=>RoundToInt(damage[Model(id)]*(id>=FieldBase?1.32f:1)*(Mod(id,0)==1?1.24f:Mod(id,0)==2?.79f:1));
 public static float Cycle(int id)=>cycle[Model(id)]*(Mod(id,0)==1?1.32f:Mod(id,0)==2?.76f:1);
 public static float Mobility(int id)=>id<Base?1:speed[Model(id)]*(Mod(id,2)==1?1.16f:Mod(id,2)==2?.93f:1);
 public static float Kick(int id)=>kick[Model(id)]*(Mod(id,2)==2?.52f:1);
 public static float Spread(int id,bool moving,bool scope)=>(Model(id)==3?(moving?1.65f:.32f):Model(id)==4?.55f:1)*((moving?4.6f:1.35f)*(scope?.43f:1))*(Mod(id,1)==1?.65f:Mod(id,1)==2&&scope?.23f:1);
 public static B.Spec[] Extend(B.Spec[] legacy){
  if(legacy.Length!=61)throw new Exception("Check saved inventory IDs");
  Array.Resize(ref legacy,FieldBase+27*Models);
  for(int i=0;i<6;i++)legacy[61+i]=new B.Spec(names[i],"Mod"+i,i<2?2:1,1,prices[i],"총기 파츠",effects[i]);
  for(int id=Base;id<legacy.Length;id++){
   int m=Model(id),price=values[m]+(id>=FieldBase?395+m*120:0);
   string suffix="";
   for(int j=0;j<3;j++){int n=Mod(id,j);if(n>0){price+=prices[Part(j,n)-61];suffix+=" "+names[Part(j,n)-61];}}
   legacy[id]=new B.Spec((id>=FieldBase?"정예 ":"")+names[m+6]+(suffix==""?"":" · 개조"),"Gun"+id,m==2?2:3,1,price,id>=FieldBase?"정예 총기":"보급 총기","위력 "+Damage(id)+" · "+Cycle(id).ToString("0.00")+"초"+suffix,Z.Rifle,id>=FieldBase?(m==4?4:3):(m==2?0:1));
  }
  return legacy;
 }
}
public sealed partial class Raid {
 public int RangedPower=>(Built(9)?8:0)+(Built(31)?10:0);
 public int ShotDamage(int id)=>id<0?18:RoundToInt(Arsenal.Damage(id)*(100+RangedPower)/100f);
 public float ShotCycle(int id)=>id<0?.82f:Arsenal.Cycle(id)*(Built(21)?.9f:1);
 public float ShotKick(int id)=>id<0?.2f:Arsenal.Kick(id)*(Built(3)?.88f:1);
 public float ShotSpread(int id,bool moving,bool focus)=>id<0?(focus?.8f:3):Arsenal.Spread(id,moving,focus)*(Built(13)?.8f:1);
 public int ShotRange(int id)=>id<0?400:RoundToInt(Arsenal.Range(id)*(Built(25)?1.15f:1));
 public string WeaponSummary(int id)=>"위력 "+ShotDamage(id)+" · "+ShotCycle(id).ToString("0.00")+"초 · 사거리 "+ShotRange(id);
 public int GunId=>gear.Worn(Z.Rifle);
 public bool Make(int i){
  if(i<0||i>=Arsenal.names.Length||!AtCamp||!CanEdit||!Built(Arsenal.facilities[i]))return false;
  int a=Arsenal.parts[i],b=Arsenal.secondary[i],c=Arsenal.costs[i],outId=Arsenal.Output(i);
  if(stash[a]<1||stash[b]<1||tokens<c)return false;
  stash[a]--;stash[b]--;tokens-=c;stash[outId]++;
  total+=B.Book[outId].price-B.Book[a].price-B.Book[b].price;
  SaveHome();Sound("forgeClick",.63f);return true;
 }
 public bool FitPart(int slot,int n)=>Refit(GunId,gear.At(Z.Rifle),slot,n);
 public bool Refit(int source,B.Thing item,int slot,int n){
  if(!AtCamp||!CanEdit||slot<0||slot>2||n<0||n>2||source<Arsenal.Base||source>=B.Book.Length)return false;
  if(item==null?!Stocked(source):item.id!=source||!gear.items.Contains(item))return false;
  int old=Arsenal.Mod(source,slot),next=Arsenal.Part(slot,n);
  if(old==n||n!=0&&!Stocked(next))return false;
  int id=source+(n-old)*(slot==0?1:slot==1?3:9);
  if(n!=0){stash[next]--;total-=B.Book[next].price;}
  if(old>0){int previous=Arsenal.Part(slot,old);stash[previous]++;total+=B.Book[previous].price;}
  if(item!=null)item.id=id;
  else{stash[source]--;stash[id]++;total+=B.Book[id].price-B.Book[source].price;}SaveHome();Sound("forgeClick",.61f);return true;
 }
}
