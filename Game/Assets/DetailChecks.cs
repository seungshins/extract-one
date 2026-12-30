using UnityEngine;
using System.Collections;
public partial class Floodline{
 IEnumerator DetailChecks(){
  void Assert(string name,bool ok){Debug.Log($"CHECK {name} "+(ok?"PASS":"FAIL"));}
  foreach(int mode in new[]{0,1,2}){
   ResetRun();r.index=mode==0?0:1;r.x=mode==2?580:r.C-138;
   if(mode==2)r.caches.Add(new Raid.Cache(r.x,true,0,1));
   int calls=0,feet=0;float warning=0;
   r.cue=(key,level)=>{
    if(key=="raiderCall"){calls++;warning=r.time;}
    if(key=="foeStep"||key=="foeLeaf")feet++;
    if(key=="raiderCall"||key=="foeStep"||key=="foeLeaf"||key=="chime"||key=="twig"||key=="sword_draw")
     Debug.Log($"CUE {mode} {r.time:F3} {key} {level:F2} {Direction(r.foe-r.x):F2}");
   };
   r.Tick(1f/60,new Raid.Keys{search=true});
   for(int i=0;i<360&&r.hp==100;i++)r.Tick(1f/60,new Raid.Keys{bag=true});
   Debug.Log($"WARNING {mode} start={warning:F2} hit={r.time:F2} lead={r.time-warning:F2} steps={feet}");
   Assert("threat-"+mode,calls==1&&feet>=3&&r.time-warning>2&&r.hp<100);
  }
  ResetRun();r.x=312;mouse=Marker(r.caches[0]).center;
  Assert("marker-click",PointedCache()==r.caches[0]&&Mathf.Abs(mouse.x-r.x)>35);
  r.Tick(.016f,new Raid.Keys{attack=true});
  r.Tick(.016f,new Raid.Keys{block=true});
  Assert("swing-keeps-pose",r.swing>0&&r.link>.4f);
  ResetRun();r.gear.Add(8);OpenBag(true);ShowInside(r.gear.Find(8));
  r.active=new Raid.Cache(140,true,1,2){opened=true};r.Pick(0);
  DismissInventory();Assert("escape-all",!inventory&&!paused&&Inside==null&&r.active==null&&r.left==0);
  if(show){ResetRun();r.x=312;yield return Shot(900);OpenBag(true);depot=true;yield return Shot(901);}
  ResetRun();OpenBag(true);Interact(StationTab.center,true,false,false,false);
  Interact(Bench.center,true,false,false,false);
  Assert("bench-link",planning&&depot);
  foreach(int sign in new[]{1,-1}){
   ResetRun();r.x=620;r.cam=120;r.face=sign;r.state=Raid.State.Clear;r.index=3;
   for(int pass=0;pass<2;pass++){
    r.Tick(1f/60,new Raid.Keys{attack=true});
    Assert("stroke-"+sign+"-"+pass,r.rising==(pass==1));
    for(int i=1;i<=25;i++){
     if(show&&sign==1&&(i==4||i==8||i==10||i==15))yield return Shot(910+pass*20+i);
     r.Tick(1f/60,default);
    }
   }
  }
  ResetRun();
 }
}
