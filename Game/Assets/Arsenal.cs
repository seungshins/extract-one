using UnityEngine;
using System;
using B=Loadout;
using Z=Loadout.Zone;
using static UnityEngine.Mathf;

public static class Arsenal {
 public const int BasicKnife=477,BasicSaber=478,VaultStart=479;
 public static int VaultTokens(int id)=>id>=VaultStart&&id<VaultStart+6?1+(id-VaultStart)/2:0;
 public static bool Basic(int id)=>id==BasicKnife||id==BasicSaber;
 public const int Base=67,BladeStart=391,Serum=415,Smoke=422,Revolver=423;
 public static readonly int[] blades={11,12,20,21,22,26,27,28,29,30,31,32};
 public static int Original(int id)=>id==BasicKnife?12:id==BasicSaber?20:id<BladeStart||id>=Serum?id:blades[(id-BladeStart)/2];
 public static int Attachment(int id)=>id<BladeStart||id>=Serum?0:1+(id-BladeStart)%2;
 public static bool IsGun(int id)=>id>=Base&&id<BladeStart||id>=Revolver&&id<Revolver+54;
 public static readonly string[] names={"연장 총열","경량 총열","반사 조준기","망원 조준기","경량 견착대","완충 견착대","경비 카빈","돌격소총","순찰 권총","사냥 소총","레이저 소총","상아 석궁","황동 리볼버","연막탄"};
 public static readonly int[] parts={6,16,3,18,6,17,6,4,6,6,18,6,16,6}, secondary={16,0,0,3,0,16,0,2,0,3,1,0,6,0};
 public static readonly int[] facilities={9,3,3,13,3,9,1,9,1,3,25,3,3,1};
 public static readonly int[] costs={2,1,1,3,1,2,1,3,1,2,8,2,3,1};
 public static readonly string[] effects={"위력 +24% · 발사 간격 +32%","위력 −21% · 발사 간격 −24%","우클릭 1.3배 조준 · 사거리 +25% · 분산 −35%","우클릭 2배 조준 · 사거리 +75% · 조준 분산 −77%","이동 속도 +16%","반동 −48% · 이동 속도 −7%"};
 public static readonly int[] prices={205,120,265,485,105,270};
 public static int Gun(int model,int barrel=0,int optic=0,int stock=0)=> (model==6?Revolver:model==5?337:Base+model*27)+barrel+optic*3+stock*9;
 public const int FieldBase=Base+27*5;
 public static bool Elite(int id)=>id>=FieldBase&&id<337||id>=364&&id<BladeStart||id>=Revolver+27&&id<Revolver+54;
 public static int Model(int id)=>id<Base?-1:id>=Revolver?6:id>=337?5:((id-Base)/27)%5;
 public static string Trait(int id){
  if(!IsGun(id)||!Elite(id))return "";
  return "    ·    "+(Model(id) switch{
   0 or 1=>"안정기  반동 −15%",2 or 6=>"속사  발사 간격 −10%",
   3 or 5=>"장거리  사거리 +15%",_=>"집광  분산 −15%"});
 }
 public static int Salvaged(int model)=>model==6?Revolver+27:model==5?364:FieldBase+model*27;
 public static int Mod(int id,int slot)=>id<Base?0:((id-(id>=Revolver?Revolver:Base))/(slot==0?1:slot==1?3:9))%3;
 public static int Part(int slot,int n)=>60+slot*2+n;
 public static int Output(int i)=>i==13?Smoke:i<6?61+i:Gun(i-6);
 public const int Photon=485,Models=7;
 static readonly string[] photonNames={"집광 코일","펄스 코일","광점 렌즈","위상 렌즈","경량 전지","방열 전지"};
 static readonly string[] photonEffects={"집광 위력 +32% · 간격 +32%","펄스 간격 −30% · 위력 −21%","1.3배 광점 · 분산 −35%","2배 위상 줌 · 정밀 분산 −77%","이동 속도 +16%","반동 −48% · 충전 시간 −20%"};
 public static int SocketPart(int gun,int slot,int n)=>Model(gun)==4?Photon+slot*2+n-1:Part(slot,n);
 public static int PartIndex(int id)=>id>=Photon&&id<Photon+6?id-Photon:id>=61&&id<=66?id-61:-1;
 public static int Optic(int id)=>IsGun(id)?Mod(id,1):0;
 public static float Magnification(int id)=>Optic(id) switch{1=>1.3f,2=>2f,_=>1};

 static readonly int[] damage={36,25,22,108,16,54,53},values={170,240,95,215,285,180,245},range={820,660,328,980,540,590,615};
 static readonly float[] cycle={.43f,.19f,.265f, .72f,.108f,.28f,.48f},kick={1.5f,1,.76f,2.8f,.22f,.43f,1.95f},speed={1,.95f,1.21f,.85f,.92f,1.04f,1.1f};
 public static int Range(int id)=>range[Model(id)];
 public static int Damage(int id)=>RoundToInt(damage[Model(id)]*(Elite(id)?1.32f:1)*(Mod(id,0)==1?(Model(id)==4?1.32f:1.24f):Mod(id,0)==2?.79f:1));
 public static float Cycle(int id)=>cycle[Model(id)]*(Mod(id,0)==1?1.32f:Mod(id,0)==2?(Model(id)==4?.70f:.76f):1);
 public static float Mobility(int id)=>id<Base?1:speed[Model(id)]*(Mod(id,2)==1?1.16f:Mod(id,2)==2&&Model(id)!=4?.93f:1);
 public static float Kick(int id)=>kick[Model(id)]*(Mod(id,2)==2?.52f:1);
 public static float Spread(int id,bool moving,bool scope)=>(Model(id)==3?(moving?1.65f:.32f):Model(id)==4?.55f:1)*((moving?4.6f:1.35f)*(scope?.43f:1))*(Mod(id,1)==1?.65f:Mod(id,1)==2&&scope?.23f:1);
 public static B.Spec[] Extend(B.Spec[] legacy){
  if(legacy.Length!=61)throw new Exception("Check saved inventory IDs");
  Array.Resize(ref legacy,Photon+6);
  for(int i=0;i<6;i++)legacy[Photon+i]=new B.Spec(photonNames[i],"Photon"+i,i<2?2:1,1,prices[i],"광학 부품",photonEffects[i],grade:i%2+1);
  for(int i=0;i<6;i++)legacy[61+i]=new B.Spec(names[i],"Mod"+i,i<2?2:1,1,prices[i],"총기 파츠",effects[i],grade:i==0||i==3||i==5?2:1);
  for(int id=Base;id<legacy.Length;id++){
   if(!IsGun(id))continue;
   int m=Model(id),price=values[m]+(Elite(id)?395+m*120:0);
   string suffix="";
   for(int j=0;j<3;j++){int n=Mod(id,j);if(n>0){price+=prices[Part(j,n)-61];suffix+=" "+legacy[SocketPart(id,j,n)].name;}}
   legacy[id]=new B.Spec((Elite(id)?"정예 ":"")+names[m+6]+(suffix==""?"":" · 개조"),"Gun"+id,m==2||m==6?2:3,1,price,Elite(id)?"정예 총기":"보급 총기","위력 "+Damage(id)+" · "+Cycle(id).ToString("0.00")+"초"+suffix,Z.Rifle,Elite(id)?(m==4?4:3):(m==2?0:1));
  }
  legacy[Smoke]=new B.Spec("연막탄","MistCan",1,1,65,"소모품","야외에서 6초 동안 시야를 차단한다. 탄환은 통과한다.");
  for(int k=0;k<6;k++)legacy[Serum+1+k]=new B.Spec(Raid.AnnexNames[k]+" 열쇠","Access"+k,1,1,95+25*k,"소모품",Raid.Areas[k]+" 첫 복도 끝의 "+Raid.AnnexNames[k]+"에서 금고 개방 시 1회 소모.");
  legacy[Serum]=new B.Spec("재생 앰플","Serum",1,1,60,"의약품","1초 투여 후 6초 동안 체력 24 회복");
  for(int i=0;i<blades.Length;i++)for(int j=0;j<2;j++){
   var b=legacy[blades[i]];
   legacy[BladeStart+2*i+j]=new B.Spec(b.name+(j==0?" · 강화날":" · 경량 손잡이"),b.picture,b.w,b.h,b.price+legacy[j==0?16:0].price,b.type,j==0?"강화날   공격 +7 · 회피 비용 +3":"경량 손잡이   회피 비용 −5 · 공격 −2",Z.Weapon,b.Rank);
  }
  legacy[BasicKnife]=new B.Spec("보급 단검","Blade0",2,1,1,"단검","공격 34 · 리치 148 · 개조 불가",Z.Weapon);
  string[] rare={"수문장의 금시계","구도심 중앙금고 인장","무기명 운송 금괴","군수국 궤도 조준기","상층 의결권 다이아","중앙 원본 기억체"};
  int[] icons={8,11,10,13,14,12};
  for(int k=0;k<6;k++){
   int id=VaultStart+k;
   legacy[id]=new B.Spec(rare[k],"Pawn"+icons[k],1,1,480+k*220,"환금 · 금고 한정",Raid.AnnexNames[k]+" 한정   ·   판매 시 "+VaultTokens(id)+" 토큰 추가",grade:k<3?3:4);
  }
  legacy[BasicSaber]=new B.Spec("보급 군도","Grade0",2,1,1,"군도","공격 40 · 리치 166 · 개조 불가",Z.Weapon);
  return legacy;
 }
}
public sealed partial class Raid {
 public int RangedPower=>(training is 2 or 4?Skill*2:0)+(implant==2?8:0)+(Built(9)?8:0)+(Built(31)?10:0);
 public int ShotDamage(int id)=>id<0?18:RoundToInt(Arsenal.Damage(id)*(100+RangedPower+8*Bonus(id,0))/100f);
 public float ShotCycle(int id)=>id<0?.82f:Arsenal.Cycle(id)*(Arsenal.Elite(id)&&Arsenal.Model(id) is 2 or 6?.90f:1)*(Built(21)?.9f:1);
 public float ShotKick(int id)=>id<0?.2f:Arsenal.Kick(id)*(1-.1f*Bonus(id,2))*(Arsenal.Elite(id)&&Arsenal.Model(id)<=1?.85f:1)*(Built(3)?.88f:1);
 public float ShotSpread(int id,bool moving,bool focus)=>id<0?(focus?.8f:3):Arsenal.Spread(id,moving,focus)*(1-.12f*Bonus(id,1))*(Arsenal.Elite(id)&&Arsenal.Model(id)==4?.85f:1)*(Built(13)?.8f:1)*((training is 2 or 4)&&Skill>=3&&focus?.8f:1);
 public int ShotRange(int id)=>id<0?400:RoundToInt(Arsenal.Range(id)*(Arsenal.Optic(id) switch{1=>1.25f,2=>1.75f,_=>1})*(Arsenal.Elite(id)&&Arsenal.Model(id) is 3 or 5?1.15f:1)*(Built(25)?1.15f:1));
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
 public int BladePart=>Arsenal.Attachment(gear.Worn(Z.Weapon));
 public bool FitBlade(int part){
  var a=gear.At(Z.Weapon);
  if(!AtCamp||!CanEdit||!Built(3)||a==null||a.issued||Arsenal.Basic(a.id)||part<0||part>2||part==BladePart)return false;
  int basis=System.Array.IndexOf(Arsenal.blades,weapon);
  int material=part==1?16:0;
  if(basis<0||part>0&&!Stocked(material))return false;
  int old=BladePart;
  if(part>0){stash[material]--;total-=B.Book[material].price;}
  if(old>0){int refund=old==1?16:0;stash[refund]++;total+=B.Book[refund].price;}
  a.id=part==0?weapon:Arsenal.BladeStart+basis*2+part-1;
  SaveBank();return true;
 }
 public int refinement;
 public int Tier(int id){
  int index=Arsenal.PartIndex(id);
  if(index<0)return 0;
  if(id>=Arsenal.Photon)index+=6;
  return Min(3,B.Book[id].Rank+((refinement>>(2*index))&3));
 }
 public bool Refine(int id){
  int index=Arsenal.PartIndex(id);
  if(index<0||!AtCamp||!CanEdit||Tier(id)>=3||stash[id]<2)return false;
  if(id>=Arsenal.Photon)index+=6;
  stash[id]-=2;total-=2*B.Book[id].price;refinement+=1<<(index*2);
  SaveHome();Sound("forgeClick",.53f);return true;
 }
 int Bonus(int id,int slot){
  int n=Arsenal.Mod(id,slot);if(n==0)return 0;
  int part=Arsenal.SocketPart(id,slot,n);
  return Tier(part)-B.Book[part].Rank;
 }
 public int PartCount(int id)=>gear.Count(id)+(AtCamp?stash[id]:0);
 public bool FitPart(int slot,int n)=>Refit(GunId,gear.At(Z.Rifle),slot,n);
 public bool Refit(int source,B.Thing item,int slot,int n,B.Thing carried=null){
  if(!CanEdit||slot<0||slot>2||n<0||n>2||!Arsenal.IsGun(source))return false;
  B Owner(B.Thing a){
   if(a==null)return null;
   if(gear.items.Contains(a))return gear;
   return gear.items.Find(b=>b.inner!=null&&b.inner.items.Contains(a))?.inner
    ??(AtCamp?packed.Find(b=>b.inner.items.Contains(a))?.inner:null);
  }
  if(item==null?!AtCamp||!Stocked(source):item.id!=source||Owner(item)==null)return false;
  int old=Arsenal.Mod(source,slot),next=Arsenal.SocketPart(source,slot,n);
  if(old==n||n!=0&&carried==null&&PartCount(next)==0)return false;
  int id=source+(n-old)*(slot==0?1:slot==1?3:9);
  if(carried!=null||!AtCamp||n!=0&&!Stocked(next)){
   // Both variants of a slot have identical footprints. Reuse the exact cell, even in a full bag.
   if(n!=0){
    var part=carried??gear.Find(next);
    if(part==null||part.id!=next||Owner(part)==null||part.issued)return false;
    if(old>0)part.id=Arsenal.SocketPart(source,slot,old);
    else if(!Owner(part).TakeOne(part))return false;
   }else if(!gear.Add(Arsenal.SocketPart(source,slot,old)))return false;
  }else{
   if(n!=0){stash[next]--;total-=B.Book[next].price;}
   if(old>0){int previous=Arsenal.SocketPart(source,slot,old);stash[previous]++;total+=B.Book[previous].price;}
  }
  if(item!=null)item.id=id;
  else{stash[source]--;stash[id]++;total+=B.Book[id].price-B.Book[source].price;}SaveHome();Sound("forgeClick",.61f);return true;
 }
}
