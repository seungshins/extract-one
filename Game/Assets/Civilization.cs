using UnityEngine;
using System;
public sealed partial class Raid {
 public sealed class Facility {
  public readonly string name,requires,benefit;
  public readonly int price,part,count;
  public Facility(string n,string pre,int cost,int item,int amount,string effect){
   name=n;requires=pre;price=cost;part=item;count=amount;benefit=effect;
  }
 }
 public static readonly Facility[] Plans={null,
  new("발전기","-",3,0,2,"보급 비용 감소"),
  new("배전반","1",2,6,2,"귀환 보상 +1 토큰"),
  new("수동공방","1",2,16,2,"근접 공격력 +4"),
  new("의무실","1",2,1,1,"치료 시간 1초 단축"),
  new("재봉대","4",2,6,1,"지혈 시간 0.5초 단축"),
  new("중계소","3|4",4,0,2,"구도심 출격"),
  new("폐품분해기","6",3,6,3,"귀환 시 고철 1개"),
  new("축전지","6+2",4,1,2,"최대 기력 +10 · 회복 +2"),
  new("총몸선반","7+3",4,16,2,"근접 공격력 +4"),
  new("정찰안테나","6",3,3,1,"수색 시간 15% 단축"),
  new("약제실","6+4",4,1,2,"치료량 +15"),
  new("정차신호기","9|10|11",6,2,2,"환승선 출격"),
  new("정밀공방","12",5,3,2,"근접 공격력 +5"),
  new("훈련장","12",4,6,3,"반격 피해 +15"),
  new("채굴기","12+8",6,1,2,"동쪽 반출 시 코인 1개"),
  new("외골격틀","12",6,4,1,"달리기 소모 감소"),
  new("교란실","12",6,3,2,"수색 시간 10% 단축"),
  new("화물선로","13|16|17",8,4,2,"자동 공단 출격"),
  new("제련로","18",7,6,5,"피해 감소 +3"),
  new("이식실","18",7,4,2,"근접 공격력 +7"),
  new("냉각탑","18",7,17,2,"최대 기력 +10 · 회복 +2"),
  new("동력가방","19",8,1,3,"수색 시간 20% 단축"),
  new("자동수술대","20",8,3,2,"출혈 지속 20초 → 10초"),
  new("동력로","21",10,2,3,"상층 출격"),
  new("광학병기대","24",9,18,2,"근접 공격력 +8"),
  new("망막공방","24",9,18,1,"패링 허용 +0.04초"),
  new("전력분배기","24",9,17,3,"귀환 보상 +2 토큰"),
  new("위장막","24",10,59,2,"순찰 감지 거리 감소"),
  new("기계정비소","24",10,4,3,"피해 감소 +4"),
  new("공중선착장","25|26|27|28|29",12,1,4,"중심부 출격"),
  new("위상가공대","30",12,19,1,"근접 공격력 +10"),
  new("군집제어기","30",13,19,2,"수색 시간 15% 단축"),
  new("신경동기화실","30",13,60,3,"반격 피해 +20"),
  new("열회수기","30",14,17,4,"최대 기력 +10 · 회복 +3"),
  new("도시관제실","31",15,3,4,"탈출 시간 1초 단축"),
  new("광역송전망","35",18,19,3,"귀환 보상 +5 토큰")
 };
 public static readonly string[] Areas={"침수림","구도심","환승선","자동 공단","상층","중심부"};
 public static readonly string[] Missions={"인증 칩 반출","정차 신호 정렬","선로 차단 해제","전력핵 회수","선착장 인증","송전선 점검"};
 public static readonly string[] Chiefs={"랜달","징수관 강태욱","선로장 제드","직장장 칼렌","감찰관 이오","집합지성 아르카"};
 public static readonly string[,] Rooms={
  {"숲길","침수 둑","수문","수문"},{"시장 골목","주거동","환승 광장","신호탑"},
  {"대합실","폐승강장","정비선","화물선로"},{"용접동","조립선","제련실","동력로"},
  {"공중 정원","연결 교량","관제동","선착장"},{"서버 회랑","제어실","중앙 코어","송전탑"}};
 public static readonly int[,] Finds={
  {0,6,1,8,2,0},{16,6,1,2,3,5},{4,6,3,1,4,2},{17,6,4,17,2,1},{18,59,17,4,18,1},{19,60,3,17,19,5}};
 public int district,missions;
 public readonly int[] paid=new int[37];
 readonly bool[] made=new bool[37];
 public int MaxEnergy=>100+(Built(8)?10:0)+(Built(21)?10:0)+(Built(34)?10:0);
 public int RegenBonus=>(Built(8)?2:0)+(Built(21)?2:0)+(Built(34)?3:0);
 public bool Built(int i)=>i==1?powered:made[i];
 public bool Unlocked(int z)=>z>=0&&z<6&&(z==0||Built(6*z));
 public bool Completed(int z)=>(missions&(1<<z))!=0;
 public int BuildCount {get{int count=0;for(int i=1;i<=36;i++)if(Built(i))count++;return count;}}
 public int Level {get{int z=0;while(z<5&&Unlocked(z+1))z++;return z+1;}}
 public bool Ready(int id){
  if(id<2||id>36||Built(id)||!Unlocked((id-1)/6))return false;
  foreach(string choice in Plans[id].requires.Split('|')){
   bool ok=true;
   foreach(string term in choice.Split('+'))ok&=Built(int.Parse(term));
   if(ok)return true;
  }
  return false;
 }
 public string Wanted(int item){
  for(int i=2;i<Plans.Length;i++)if(Plans[i].part==item&&paid[i]<Plans[i].count&&Ready(i))return Plans[i].name;
  return "";
 }
 public bool Invest(int id){
  if(!AtCamp||!CanEdit||!Ready(id))return false;
  var p=Plans[id];
  int qty=Math.Min(stash[p.part],p.count-paid[id]);
  if(qty<=0)return false;
  stash[p.part]-=qty;total-=qty*Loadout.Book[p.part].price;paid[id]+=qty;SaveBank();return true;
 }
 // Six workshops share the yard. All 36 independent recipes retain their IDs and effects.
 public static readonly string[] Wings={"발전소","의료동","제작소","통신소","물류동","연구동"};
 static readonly int[] wing={-1,0,0,2,1,1,3,2,0,2,3,1,4,2,4,5,4,3,4,2,1,0,4,1,0,5,5,0,5,2,4,5,3,1,5,3,3};
 public static int Wing(int id)=>wing[id];
 public static readonly Vector2[] Layout={new(1140,412),new(140,412),new(870,412),new(410,412),new(978,568),new(302,568)};
 public int reversed;
 public readonly Vector2[] yard=(Vector2[])Layout.Clone();
 public int WingCount(int group){
  int n=0;for(int i=1;i<=36;i++)if(wing[i]==group&&Built(i))n++;
  return n;
 }
 // An axis-aligned exclusion can only push the nearest point to a yard edge
 // or to one of the four edges of an existing building's footprint.
 public Vector2 SnapSite(int id,Vector2 cursor){
  Vector2 best=new(Mathf.Round(cursor.x),Mathf.Round(cursor.y));
  if(Available(id,best))return best;
  var xs=new System.Collections.Generic.List<float>{best.x,109,288,510,770,1171};
  var ys=new System.Collections.Generic.List<float>{best.y,405,448,597};
  for(int g=0;g<6;g++)if(g!=Wing(id)&&WingCount(g)>0){
   xs.Add(yard[g].x-183);xs.Add(yard[g].x+183);
   ys.Add(yard[g].y-99);ys.Add(yard[g].y+99);
  }
  float nearest=float.PositiveInfinity;
  foreach(float px in xs)foreach(float py in ys){
   var point=new Vector2(px,py);
   float d=(point-cursor).sqrMagnitude;
   if(d>=nearest||!Available(id,point))continue;
   nearest=d;best=point;
  }
  return best;
 }
 public bool Available(int id,Vector2 foot){
  if(foot.y<405||foot.y>597||foot.x<109||foot.x>1171||foot.x>510&&foot.x<770||foot.x<288&&foot.y>448)return false;
  for(int g=0;g<6;g++){
   if(g==wing[id]||WingCount(g)==0)continue;
   Vector2 d=foot-yard[g];
   if(Mathf.Abs(d.x)<183&&Mathf.Abs(d.y)<99)return false;
  }
  return true;
 }
 void ReadSites(){
  reversed=PlayerPrefs.GetInt(bankKey+"flipped");
  for(int g=0;g<6;g++){
   int packed=PlayerPrefs.GetInt(bankKey+"yard."+g);
   if(packed>0)yard[g]=new Vector2(packed/1000,packed%1000);
  }
 }
 public void ArrangeYard(){
  if(!AtCamp||!CanEdit)return;
  Array.Copy(Layout,yard,6);SaveBank();
 }
 public static int Labor(int id){
  if(id==1)return 0;
  int rate=((id-1)/6) switch{0=>20,1=>25,2=>30,3=>40,4=>50,_=>60};
  return Plans[id].price*rate;
 }
 public bool CanInstall(int id){
  if(!AtCamp||!CanEdit||id<1||id>36)return false;
  if(Built(id))return true;
  if(id==1)return CanPower;
  return Ready(id)&&paid[id]>=Plans[id].count&&tokens>=Plans[id].price&&dollars>=Labor(id)&&(id%6!=0||Completed(id/6-1));
 }
 public bool Install(int id,Vector2 tile,bool arrange=false){
  if(!CanInstall(id))return false;
  var old=arrange?(Vector2[])yard.Clone():null;
  if(arrange){Array.Copy(Layout,yard,6);tile=Layout[wing[id]];}
  if(!Available(id,tile)){if(arrange)Array.Copy(old,yard,6);return false;}
  yard[wing[id]]=new Vector2(Mathf.Round(tile.x),Mathf.Round(tile.y));
  if(Built(id)){SaveBank();return true;}
  return id==1?RestorePower():Construct(id);
 }
 public bool Construct(int id){
  if(!AtCamp||!CanEdit||!Ready(id))return false;
  var p=Plans[id];
  if(paid[id]<p.count||tokens<p.price||dollars<Labor(id)||id%6==0&&!Completed(id/6-1))return false;
  dollars-=Labor(id);tokens-=p.price;int previousMax=MaxEnergy;made[id]=true;energy+=MaxEnergy-previousMax;if(id==15&&implant>0&&Capacity<3)minerOff=true;SaveBank();Sound("sword_clash",.28f);return true;
 }
 void Facilities(bool write){
  string key=bankKey+"missions";
  if(write)PlayerPrefs.SetInt(key,missions);else missions=PlayerPrefs.GetInt(key);
  for(int id=2;id<=36;id++){
   key=bankKey+"facility."+id;
   if(write)PlayerPrefs.SetInt(key,Built(id)?-1:paid[id]);
   else{
    int val=PlayerPrefs.GetInt(key);made[id]=val==-1;
    paid[id]=made[id]?Plans[id].count:Mathf.Clamp(val,0,Plans[id].count);
   }
  }
 }
 public bool Choose(int z){
  if(!AtCamp||!CanEdit||!Unlocked(z)||active!=null||caches.Exists(c=>c.ground))return false;
  district=z;FillCaches();return true;
 }
 // Bonus rolls run after mission contents. Never move or replace quest materials.
 static readonly int[][] packPool={
  new[]{38,7,7,7,39,39,8},new[]{38,7,39,39,8,8,40},
  new[]{7,39,39,8,8,40,40},new[]{39,8,8,40,40,40,41},
  new[]{8,8,40,40,40,41,41},new[]{8,40,40,40,41,41,41}};
 static readonly int[][] kitPool={
  new[]{12,20,23,10},new[]{12,20,23,26,28,9},new[]{23,26,9,11,29,27},
  new[]{9,27,30,21,24},new[]{27,24,31,21,25},new[]{24,21,22,25,32}};
 void StockRoute(){
  int tier=Mathf.Min(5,district+(plant?1:0));
  var random=new System.Random(12345+roll*613+route*73+district*47+(plant?11027:0));
  int bag=random.Next(3);
  for(int i=0;i<3;i++){
   var c=caches[i];
   if(((district>0||plant)&&i==bag)||(i!=bag&&random.Next(100)<15)){
    var pool=packPool[tier];c.Put(pool[random.Next(pool.Length)],0,0,false,false);
   }
   if(random.Next(100)<24){
    var pool=kitPool[tier];c.Put(pool[random.Next(pool.Length)],0,0,false,false);
   }
   if(random.Next(100)<(district<2?30+tier*5:plant?41:24)){
    int id=42+random.Next(Mathf.Max(0,2*tier-(plant?2:4)),Mathf.Min(12,2*tier+(plant?4:1)));
    c.Put(id,0,0,false,false);
   }
  }
  if(district>0||plant){
   var extra=caches[(route+district)%3];
   if(roll%4==0){
    int model=district>=2&&roll%12==0&&roll%24==12?2:district>=4&&roll%12==0?4:district>=3?1:roll%12==0?3:roll%8==0?2:0;
    extra.Put(district>=2&&roll%12==0?Arsenal.Salvaged(model):Arsenal.Gun(model),0,0,false,false);
   }
   if(roll%3!=1)caches[(route+district+1)%3].Put(61+(route+roll+district)%6,0,0,false,false);
  }
 }
 void FillCaches(){
  caches.Clear();
  for(int i=0;i<3;i++){
   cover[i]=450+720*i+(district==0?0:(district*23+i*51)%95);
   int b=Finds[district,i*2+1];
   if(district==0&&i==0)b=roll>=20&&roll<30?4:15;
   if(district==0&&i==1)b=roll<8?8:7;
   var box=new Cache(cover[i]-138,false,Finds[district,i*2],b);
   // Retain the previous optical drops alongside the new specialist boards.
   if(i==0&&district>=4)box.Put(district==4?3:18,0,0,false,false);
   if(district==0)box.Put(i==0?6:i==1?16:5,0,0,false,false);
   caches.Add(box);
  }
  StockRoute();
 }
 public float ExitSeconds=>Built(35)?2:3;
 public int coins,implant,training,xp,jobs;
 public bool minerOff,bounty;
 public int Capacity=>(powered?1:0)+(Built(8)?1:0)+(Built(24)?1:0)+(Built(27)?1:0);
 public bool Mining=>Built(15)&&!minerOff&&Capacity>=(implant>0?3:2);
 public int DrawPower=>(Mining?2:0)+(implant>0?1:0);
 public int Skill=>Mathf.Min(5,xp/5);
 public bool Configure(int id,int option){
  if(!AtCamp||!CanEdit||!Built(id)||option<0||option>(id==14&&Skill>=5?4:2))return false;
  if(id==15&&option==0){
   if(!Mining&&DrawPower+2>Capacity)return false;
   minerOff=Mining;
  }else if(id==15&&option==1&&coins>0){
   dollars+=90*coins;coins=0;
  }else if(id==20){
   if(option>0&&implant==0&&DrawPower>=Capacity)return false;
   implant=option;
  }else if(id==14&&Skill>0)training=option;
  else return false;
  SaveBank();return true;
 }
 public bool FirstDuel=>tutorialRun&&district==0&&!outdoor&&!sideRoom&&!plant&&index==0&&!hunter;
 public float Timing=>(FirstDuel?.55f:Captain&&district<2?.35f-district*.03f:Window)+(Arena&&district>=2&&weapon==12?1f/60:0)+(implant==1?.025f:0)+(Built(26)?.04f:0);
 public int SearchBonus=>(Built(10)?15:0)+(Built(17)?10:0)+(Built(32)?15:0)+(Built(22)?20:0);
 public float SearchSeconds(Cache c)=>c.opened?0:(outdoor?1.1f:c.body?1.65f:2.1f)*(100-SearchBonus)/100f;
 public float BleedDuration=>Built(23)?10:20;
 public float Treatment=>Built(5)?1.5f:2;
 public float Healing=>Built(4)?4:5;
 public int ExtraDamage=>(training is 1 or 3?Skill*2:0)+(Built(3)?4:0)+(Built(9)?4:0)+(Built(13)?5:0)+(Built(20)?7:0)+(Built(25)?8:0)+(Built(31)?10:0);
 void Rewards(){
  bool deep=state==State.Clear&&x>=Exit-60;
  if(district==0&&gear.items.Exists(a=>a.id==5||a.inner?.Find(5)!=null))missions|=1;
  if(district>0&&inspected)missions|=1<<district;
  xp=Mathf.Min(25,xp+Mathf.Min(5,kills+passes));
  if(bounty){
   bool first=(jobs&(1<<district))==0;
   jobs|=1<<district;dollars+=first?150+district*35:60+district*15;
   if(first)tokens+=2;
  }
  if(!deep)return;
  bonus=(plant?DeepPay[district]:district>0?district+3:powered?2:0)+(Built(2)?1:0)+(Built(27)?2:0)+(Built(36)?5:0);
  tokens+=bonus;
  if(Built(7)){stash[6]++;total+=Loadout.Book[6].price;}
  if(Mining)coins++;
 }
}
