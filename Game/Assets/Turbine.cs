using UnityEngine;
public sealed partial class Raid {
 public bool plant;
 public float crossing;
 public int bonus;
 public bool Hall=>district==1&&plant;
 public static readonly string[] DeepNames={"폐수력발전소","옛 국세청","야간 차고지","용광로 심부","비공정 부두","중추 심장부"};
 public static readonly int[] DeepPay={2,8,10,12,14,16};
 public bool Deep=>plant&&district>=2;
 public bool Gate=>!outdoor&&!plant&&state==State.Clear&&x>=Exit-60;
 public bool WestOpen=>plant?index>0:cash>0;
 public bool Captain=>(plant||district>0)&&index==2&&!hunter;
 public bool CoreBoss=>Captain&&Deep&&district==5;
 public float MaxLife=>CoreBoss?660:Captain?(Deep?200+district*43:Hall?350:155+district*26):98+district*16;
 public string Sector=>outdoor?YardNames[district]:Deep?DeepNames[district]:Hall?index switch{0=>"옛 국세청 입구",1=>"통행 금고",2=>"징수관 집무실",_=>"비상 통로"}:district>0?Rooms[district,index]:!plant?"침수림":index==0?"취수구":index==1?"터빈 홀":index==2?"송전실":"방류 수문";
 public bool returning;
 public bool ChooseRoad(int choice){
  if(!Gate||!CanEdit||active!=null||returning||choice<1||choice>3)return false;
  evac=velocity=0;
  if(choice==1)EnterYard();
  else if(choice==2)EnterPlant();
  else returning=true;
  return true;
 }
 void EnterPlant(){
  Cancel();plant=deployed=true;crossing=cam=0;x=140;face=1;
  index=turn=0;life=98;hunter=hunted=called=follow=hidden=false;
  cover[0]=540;cover[1]=1230;cover[2]=1990;
  caches.Clear();
  if(Deep){
   int shift=(district-3)*52;
   cover[0]=492+shift;cover[1]=1235-shift;cover[2]=1960+shift;
   caches.Add(new Cache(cover[0]-138,false,15,14));
   caches.Add(new Cache(cover[1]-138,false,Finds[district,0],5));
   caches.Add(new Cache(cover[2]-138,false,Finds[district,2],Finds[district,4]));
  }else if(Hall){
   cover[0]=478;cover[1]=1310;cover[2]=2020;
   caches.Add(new Cache(340,false,15,14));
   caches.Add(new Cache(1172,false,33,5));
   caches.Add(new Cache(1882,false,2,3));
  }else{
  caches.Add(new Cache(cover[0]-138,false,15,14));
  caches.Add(new Cache(cover[1]-138,false,4,3));
  caches.Add(new Cache(cover[2]-138,false,5,2));
  }
  StockRoute();
  To(State.Waiting,0);Sound("train_horn",.38f);
 }
}
