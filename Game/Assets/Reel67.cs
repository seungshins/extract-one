using UnityEngine;
using System.Collections;
using System.IO;
using V=UnityEngine.Vector2;
using State=Raid.State;
using Z=Loadout.Zone;
public partial class Floodline{
 V? reelAim;
 IEnumerator RecordTrailer(){
  var path=Path.GetFullPath(Path.Combine(Application.dataPath,"../../Film67"));
  Directory.CreateDirectory(path);
  var image=new Texture2D(Screen.width,Screen.height,TextureFormat.RGB24,false);
  Debug.Log("FILM "+path+" "+Screen.width+"x"+Screen.height);
  var end=new WaitForEndOfFrame();
  for(int scene=System.Array.IndexOf(System.Environment.GetCommandLineArgs(),"-pickup67")>=0?10:0;scene<14;scene++){
   ResetRun();reelAim=null;r.gear.items.Clear();
   r.district=new[]{0,1,3,0,4,5,2,4,0,0,0,3,5,4}[scene];
   r.gear.Receive(scene==1?12:scene==2||scene==11?30:scene==5||scene>=12?32:26,false,Z.Weapon);
   r.gear.Receive(7,false,Z.Back);
   if(scene==2||scene==4||scene==5||scene>=10){r.gear.Receive(57,false,Z.Head);r.gear.Receive(24,false,Z.Armor);}
   r.x=420;r.foe=scene==1?677:570;r.enemyFace=-1;
   if(scene==10){
    r.EnterYard();r.entry=0;r.foot=new V(185,478);
    r.gear.Receive(15,false);r.gear.Receive(Arsenal.Serum,false);
    for(int i=0;i<4;i++)r.gear.Add(61+i);
   }
   if(scene==11||scene==12){
    r.plant=true;r.index=2;r.state=scene==11?State.Rest:State.Wind;
    r.x=1170;r.cam=670;r.foe=1325;r.t=r.span=scene==11?2.4f:.85f;r.life=r.MaxLife;
   }
   if(scene==13){r.x=570;r.cam=70;r.state=State.Clear;}
   if(scene==0){r.x=100;r.state=State.Clear;}
   if(scene==1||scene==2||scene==5){
    r.index=scene==1?0:2;r.plant=scene==5;r.state=scene==2?State.Rest:State.Wind;r.life=r.MaxLife;
    r.t=r.span=scene==2?1.7f:.86f;r.lunge=scene==1;
   }
   if(scene==3||scene==4||scene==6){
    r.gear.Receive(Arsenal.Gun(scene==3?1:scene==4?4:3),false,Z.Rifle);
    r.EnterYard();r.entry=0;r.foot=new V(200,447);
    if(scene==6)r.gear.Add(Arsenal.Smoke);
   }
   if(scene==7){r.x=1080;r.state=State.Clear;}
   if(scene==8||scene==9){
    home=true;r.powered=true;
    if(scene==9){
     r.gear.Receive(Arsenal.Gun(1),false,Z.Rifle);
     for(int j=61;j<=66;j++)r.gear.Add(j);
     Visit(1);OpenMod(r.GunId,r.gear.At(Z.Rifle));
    }
   }
   using(var cues=new StreamWriter(Path.Combine(path,scene+".txt"))){
    int frame=0;r.cue=(id,gain)=>cues.WriteLine(frame+" "+id+" "+gain.ToString(System.Globalization.CultureInfo.InvariantCulture));
    for(;frame<240;frame++){
     float dt=1f/60;Fade(dt);
     var k=new Raid.Keys();
     if(scene==0||scene==7){k.dir=1;k.run=true;k.evade=frame==115;}
     if(scene==1){k.dir=frame<39?1:0;k.evade=frame==39;k.attack=frame>=54&&frame%22==10;}
     if(scene==2||scene==5){
      k.dir=r.Range>180?1:0;k.press=r.state==State.Wind&&r.t<.18f&&r.guard<=0;
      k.attack=r.Live&&r.Range<220&&r.state!=State.Wind&&r.swing<=0;
     }
     if(scene==13){k.dir=1;k.run=true;k.evade=frame==84;}
     if(scene==11||scene==12){
      k.dir=r.Range>174?1:0;k.press=r.state==State.Wind&&r.t<.16f&&r.guard<=0;
      k.attack=r.Live&&r.Range<221&&r.state!=State.Wind&&r.swing<=0;
     }
     if(scene==10){
      reelAim=new V(230,390);k.search=frame==12;k.bag=inventory;
      if(frame==13)OpenBag(true);
      if(frame==126)r.Pick(0);
      if(frame==174)r.Pick(1);
      if(frame==200){r.Cancel();OpenBag(false);}
     }else if(r.outdoor){
      k.dir=1;k.vertical=frame<60?-.35f:frame<142?.5f:-.1f;
      float nearest=99999;
      foreach(var e in r.watchers)if(e.hp>0){
       float dist=V.Distance(e.pos,r.foot);
       if(dist<nearest){nearest=dist;k.cursor=e.pos-V.up*(e.drone?58:85);}
      }
      reelAim=r.YardScreen(k.cursor);k.attack=frame>14;k.smoke=scene==6&&frame==78;
      k.evade=frame==120;
     }
     if(home){
      r.time+=dt;
      if(scene==8){position=new V(345+frame*2,500);r.pace=1;r.stride+=.024f;r.face=1;}
      else {mouse=Supply(frame<80?0:frame<160?2:5).center;if(frame==44)ChangeMod(0,1);if(frame==110)ChangeMod(1,1);if(frame==190)ChangeMod(2,2);}
     }else r.Tick(dt,k);
     yield return end;
     image.ReadPixels(new Rect(0,0,image.width,image.height),0,0,false);
     File.WriteAllBytes(Path.Combine(path,scene+"_"+frame.ToString("D3")+".jpg"),image.EncodeToJPG(95));
    }
   }
   Debug.Log("FILM scene "+scene);
  }
  Destroy(image);
 }
}
