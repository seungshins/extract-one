using UnityEngine;
using V=UnityEngine.Vector2;
using Z=Loadout.Zone;
public partial class Floodline{
 void Study70(){
  void Test70(string key,bool ok)=>Debug.Log("CHECK study-"+key+(ok?" PASS":" FAIL"));
  foreach(int id in new[]{Arsenal.BasicKnife,Arsenal.BasicSaber}){
   string key="qa.grid."+System.Guid.NewGuid()+".";
   var buyer=new Raid(0);buyer.Load(true,key);buyer.dollars=0;buyer.injured=buyer.retryGuide=true;
   bool ok=!buyer.Buy(id)&&buyer.Recover(true)&&buyer.dollars==5&&buyer.Buy(id)&&buyer.dollars==0;
   var check=new Raid(0);check.Load(true,key);
   ok&=check.Withdraw(id,Z.Weapon)&&check.weapon==Arsenal.Original(id)&&check.SellCarried(check.gear.At(Z.Weapon),check.gear,1)&&check.dollars==1&&!check.Buy(id);
   Test70("basic-"+id,ok);Raid.EraseTest(key);
  }
  foreach(var dim in new[]{new V(1280,720),new V(1920,1080),new V(2560,1440),new V(1440,2560),new V(3440,1440)}){
   float s=Mathf.Min(dim.x/1280,dim.y/720);
   bool fit=true;
   foreach(var anchor in new[]{new V(640,360),new V(1208,45),new V(52,680)}){
    var px=dim*.5f+new V(anchor.x-640,360-anchor.y)*s;
    fit&=V.Distance(CursorInField(px,dim.x,dim.y),anchor)<.01f;
   }
   Test70("pointer-"+dim.x,fit);
  }
  for(int m=-1;m<7;m++){
   float hip=0;bool inside=true;
   foreach(bool ads in new[]{false,true}){
    var range=new Raid(0);range.EnterYard();range.entry=0;range.watchers=System.Array.Empty<Raid.Watch>();
    if(m>=0)range.gear.Receive(Arsenal.Gun(m),false,Z.Rifle);
    var k=new Raid.Keys{block=ads,cursor=range.foot+V.right*400-V.up*(Raid.SightHeight+17)};
    for(int f=0;f<12;f++)range.Tick(1f/60,k);
    if(!ads)hip=range.AimCone;else inside&=range.AimCone<hip*.5f;
    float bound=range.AimCone;
    k.attack=true;range.Tick(1f/60,k);
    inside&=range.shots.Count==1&&V.Angle(V.right,range.shots[0].dir)<=bound+.01f;
    for(int f=0;f<7;f++)range.Tick(1f/60,default);
    inside&=range.focusAmount==0;
   }
   Test70("sight-"+(m+1),inside);
  }
  for(int z=0;z<6;z++){
   int helm=0,armed=0,via=0,net=0,bestGreat=0;
   int[] fees={40,60,80,100,140,200};
   var harm=new int[2];var wins=new int[6];
   for(int seed=0;seed<100;seed++){
    var sim=new Raid(seed*37%600){district=z};sim.Load(false);
    int start=sim.caches.Count;
    for(int n=0;n<3;n++){
     sim.state=Raid.State.Down;sim.foe=sim.C;sim.t=0;sim.Tick(1f/60,default);
    }
    bool head=false,blade=false;
    for(int j=start;j<sim.caches.Count;j++)foreach(int id in sim.caches[j].items)if(id>=0){
     head|=Loadout.Book[id].slot==Z.Head;blade|=Loadout.Book[id].slot==Z.Weapon;
    }
    if(head)helm++;if(blade)armed++;
    int best=-1;
    foreach(var c in sim.caches){
     sim.active=c;c.opened=true;
     for(int j=0;j<c.items.Length;j++){
      int id=c.items[j];if(id<0)continue;
      if(Loadout.Book[id].slot==Z.Weapon&&(best<0||Loadout.Book[id].price>Loadout.Book[best].price))best=id;
      sim.Pick(j);
     }
     sim.Cancel();
    }
    if(best>=0&&Raid.Great(best))bestGreat++;
    // Stress assumption: every third expedition loses its kit and pays full care.
    net+=seed%3==0?-fees[z]-Loadout.Book[12].price:sim.cash;
    if(seed>=6)continue;
    for(int mode=0;mode<3;mode++){
     var run=new Raid(seed*6){district=z};run.EnterYard();run.entry=0;
     if(mode==2){
      run.foot=new V(324,830);
      for(int f=0;f<1140&&run.hp>0;f++)
       run.Tick(1f/60,f<120?new Raid.Keys{vertical=1}:f<1020?new Raid.Keys{dir=1}:new Raid.Keys{vertical=-1});
      if(run.hp>0&&run.foot.x>1850&&!run.Creek)via++;
     }else{
      run.gear.Add(Arsenal.Smoke);
      bool seen=false;
      for(int f=0;f<420&&run.hp>0;f++){
       bool warn=System.Array.Exists(run.watchers,e=>e.warn>0);
       run.Tick(1f/60,new Raid.Keys{dir=seen?0:1,run=true,smoke=mode==1&&!seen&&warn});
       seen|=warn;
      }
      harm[mode]+=100-Mathf.Max(0,Mathf.RoundToInt(run.hp));
     }
    }
    for(int mode=0;mode<6;mode++){
     var boss=new Raid(seed*6){district=z,plant=true,index=2,x=1800};
     boss.gear.Receive(mode%2==0?12:30,false,Z.Weapon);
     int reaction=0,open=0,attempt=0;
     for(int f=0;f<2700&&boss.hp>0&&boss.index==2;f++){
      reaction=boss.state==Raid.State.Wind&&boss.lit?reaction+1:0;
      if(reaction==1)attempt++;
      open=boss.state==Raid.State.Open?open+1:0;
      boss.Tick(1f/60,new Raid.Keys{press=reaction==(mode<2?12:mode<4?18:11+(seed+attempt*3)%10),attack=open==10,dir=!boss.Live?1:boss.Range>139?Mathf.Sign(boss.foe-boss.x):0});
     }
     if(boss.index==3)wins[mode]++;
    }
   }
   Debug.Log($"STUDY act={z+1} helm={helm} weapon={armed} net={net} priciestGreat={bestGreat} bypass={via} harm={harm[0]}/{harm[1]} wins={string.Join(",",wins)}");
   Test70("ledger-"+z,net>0);
   Test70("boss-"+z,wins[0]>0&&wins[1]>0&&(z>=2||wins[2]>0&&wins[3]>0));
   Test70("drops-"+z,helm>0&&armed>0);
   Test70("mist-"+z,harm[1]<harm[0]);
   Test70("creek-"+z,via==6);
  }
 }
}
