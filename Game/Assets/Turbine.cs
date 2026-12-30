using UnityEngine;
public sealed partial class Raid {
 public bool plant;
 public float crossing;
 public int bonus;
 public bool Hall=>district==1&&plant;
 public bool Gate=>district<=1&&!plant&&state==State.Clear&&x>=Exit-60;
 public bool WestOpen=>plant?index>0:cash>0;
 public bool Captain=>(plant||district>0)&&index==2&&!hunter;
 public float MaxLife=>Captain?(Hall?214:135+district*12):90+district*4;
 public string Sector=>Hall?index switch{0=>"징수청 입구",1=>"통행 금고",2=>"징수관 집무실",_=>"비상 통로"}:district>0?Rooms[district,index]:!plant?"침수림":index==0?"취수구":index==1?"터빈 홀":index==2?"송전실":"방류 수문";
 bool PassGate(float dt,Keys k){
  if(!Gate||!k.enter||!CanEdit||active!=null||k.attack||k.block||k.evade||k.aid||k.dir<0){
   crossing=0;return false;
  }
  evac=velocity=0;crossing+=dt;
  if(crossing<.75f)return true;
  Cancel();plant=deployed=true;crossing=cam=0;x=140;face=1;
  index=turn=0;life=90;hunter=hunted=called=follow=hidden=false;
  cover[0]=540;cover[1]=1230;cover[2]=1990;
  caches.Clear();
  if(Hall){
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
  return true;
 }
}
