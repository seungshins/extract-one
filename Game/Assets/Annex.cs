using static UnityEngine.Mathf;
public sealed partial class Raid {
 public static readonly string[] AnnexNames={"댐 창고","구도심 은행","화물 보관소","공단 무기고","상층 사무실","중앙 기록실"};
 public string Annex=>AnnexNames[district];
 public const float AnnexX=2110;
 public bool sideRoom,guardDown,unsealed;
 public int accessKey=>Arsenal.Serum+1+district;
 public bool AnnexNear=>!sideRoom&&!plant&&!outdoor&&state==State.Clear&&Abs(x-AnnexX)<90;
 public float safeX=>viewWidth*.84f;
 public Cache strongbox;
 Cache[] hallItems,roomItems;
 float hallX,hallCam;
 bool AnnexInput(Keys k){
  if(sideRoom&&strongbox!=null)strongbox.pos=safeX;
  if(!k.search||k.target!=null||k.bag||!CanEdit||active!=null||usingItem!=null)return false;
  if(AnnexNear){
   hallX=x;hallCam=cam;hallItems=caches.ToArray();caches.Clear();
   if(roomItems!=null)caches.AddRange(roomItems);
   sideRoom=true;cam=velocity=evac=0;x=145;face=1;
   if(!guardDown){
    life=MaxLife;foe=831;enemyFace=-1;pattern=1;chain=turn=0;follow=called=false;
    To(State.Chase,0);Announce();
   }
   Sound("forgeClick",.5f);return true;
  }
  if(!sideRoom)return false;
  if(x<230&&state!=State.Down){
   roomItems=caches.ToArray();caches.Clear();caches.AddRange(hallItems);
   x=hallX;cam=hallCam;sideRoom=false;velocity=y=enemyPace=0;To(State.Clear,0);return true;
  }
  if(!guardDown||unsealed||Abs(x-safeX)>85)return false;
  var key=gear.Find(accessKey);
  if(key==null||!gear.TakeOne(key)){Sound("forgeClick",.2f);return true;}
  unsealed=true;
  strongbox=new Cache(safeX,false,Arsenal.VaultStart+district,Finds[district,2]);
  // Reserve a row for a pre-fitted field weapon before packing ordinary supplies.
  if((roll*37+district*11)%100<25){
   int model=district switch{0=>5,1=>6,2=>3,3=>1,4=>0,_=>4};
   strongbox.Put(Arsenal.Salvaged(model)+1+3*(1+roll%2),0,0,false,false);
  }
  strongbox.Put(38+district*3,0,0,false,false);
  if(district>=3)strongbox.Put(Arsenal.Photon+(roll+district)%6,0,0,false,false);
  strongbox.Put(61+(roll+district)%6,0,0,false,false);
  caches.Add(strongbox);active=strongbox;left=wait=SearchSeconds(active);
  Sound("itemClink",.52f);return true;
 }
}
