using UnityEngine;
using static UnityEngine.Mathf;
using State=Raid.State;
public partial class Floodline{
 bool SkyDock=>r.district==4||r.Deep&&r.district==5;
 void DrawDock(float scroll,float floorScroll){
  string panorama=r.district==4?(r.Deep?"SkyDock":"SkyGarden"):r.district==5&&r.Deep?"CoreHall":"Horizon"+(r.district==5?8:r.district*2+(r.plant?1:0));var tex=art[panorama];
  const float height=742,top=-14;
  float width=height*tex.width/tex.height;
  float left=-Mathf.Clamp(scroll,0,Mathf.Max(0,width-1280));
  if(floorScroll<0){Pic(panorama,left,top,width,height);return;}
  // Source seam at the base of the wall, independent of camera resolution.
  float seam=r.district switch{
   0=>r.plant?545:566,
   1=>r.plant?599:560,
   2=>r.plant?530:522,
   3=>r.plant?544:534,
   4=>r.Deep?582:581,
   _=>r.Deep?494:536
  };
  float split=Min(seam,558);
  float floorUV=(top+height-seam)/height;
  GUI.DrawTextureWithTexCoords(new Rect(left,top,width,split-top),SceneArt(panorama),new Rect(0,floorUV,1,1-floorUV));
  if(r.district==3&&!r.plant){
   var prior=GUI.matrix;
   for(int j=0;j<2;j++){
    float fan=left+207+j*72;
    GUIUtility.RotateAroundPivot(r.time*(j==0?139:-127),new Vector2(fan,204));
    Pic("TurbineFan",fan-24,180,48,48,1,1,0,false,new Color(.67f,.64f,.77f,.96f));
    GUI.matrix=prior;
   }
   LightPool(new Vector2(left+705,437),219,192,new Color(1,.52f,.09f,.18f+.065f*Sin(r.time*8)));
  }
  float section=width*.86f;
  for(int i=0;i<3;i++){
   float x=i*section-floorScroll-23;
   if(x>1280||x+section<0)continue;
   GUI.DrawTextureWithTexCoords(new Rect(x,split,section,top+height-split),tex,
    new Rect(i%2==0?.07f:.93f,0,i%2==0?.86f:-.86f,floorUV));
  }
 }
 bool combatSheet;
 bool suitSheet,gaitSheet;
 void OnGUI(){
  if(Event.current.type!=EventType.Repaint||font==null)return;
  float scale=Min(Screen.width/1280f,Screen.height/720f);
  var origin=new Vector3((Screen.width-1280*scale)/2,(Screen.height-720*scale)/2);
  var basis=Matrix4x4.TRS(origin,Quaternion.identity,Vector3.one*scale);
  GUI.matrix=basis*Matrix4x4.Translate(new Vector3(Sin(r.time*194)*shake,Cos(r.time*133)*shake*.48f));
  if(actTime>=0){GUI.matrix=basis;ArrivalFilm();GUI.matrix=Matrix4x4.identity;return;}
  if(suitSheet){
   Box(0,0,1280,720,new Color(.12f,.15f,.16f));
   int[] suits={10,9,23,25,24};
   for(int i=0;i<5;i++){
    r.gear.items.Clear();
    r.gear.Receive(54+i,false,Loadout.Zone.Head);
    r.gear.Receive(suits[i],false,Loadout.Zone.Armor);
    PreviewSuit(new Vector2(128+i*256,404),2);
    r.gear.At(Loadout.Zone.Armor).id=suits[(i+2)%5];
    GUI.matrix=basis*Matrix4x4.Translate(new Vector3(112+i*256-r.x,655-Ground));
    Actor(false);GUI.matrix=basis;
   }
   GUI.matrix=Matrix4x4.identity;return;
  }
  if(combatSheet){
   Box(0,0,1280,720,new Color(.44f,.49f,.48f));
   for(int j=0;j<3;j++){
    int weapon=j==0?12:j==1?26:27;
    r.gear.items.Clear();r.gear.Receive(weapon,false,Loadout.Zone.Weapon);
    for(int i=0;i<5;i++){
     r.face=1;r.brace=i==1?1:0;r.swing=i<2?0:i==2?.35f:i==3?.26f:.15f;r.link=i<2?0:.4f;
     GUI.matrix=basis*Matrix4x4.Translate(new Vector3(62+i*256-(r.x-r.cam)*.82f,231+j*240-Ground*.82f))*Matrix4x4.Scale(Vector3.one*.82f);
     Actor(false);

    }
   }
   GUI.matrix=Matrix4x4.identity;return;
  }
  if(gaitSheet){
   Box(0,0,1280,720,new Color(.44f,.49f,.48f));
   for(int j=0;j<3;j++)for(int i=0;i<6;i++){
    r.face=j==1?-1:1;r.run=j==2?1:0;r.pace=1;r.stride=i/6f;
    GUI.matrix=basis*Matrix4x4.Translate(new Vector3(80+i*211+(j==1?55:0)-r.x+r.cam,224+j*240-Ground));
    Actor(false);
   }
   GUI.matrix=Matrix4x4.identity;return;
  }
  if(home){
   GUI.matrix=basis;DrawHome();
   GUI.matrix=basis*Matrix4x4.TRS(new Vector3(640,360)*(1-uiScale),Quaternion.identity,Vector3.one*uiScale);
   if(inventory)DrawBag();
   if(paused)Controls();
   if(askLeave)ExitPrompt();
   GUI.matrix=Matrix4x4.identity;return;
  }
  if(r.won){DepartureFilm(basis);GUI.matrix=Matrix4x4.identity;return;}
  if(journey>0){
   GUI.matrix=basis;
   ApproachFilm();
   GUI.matrix=Matrix4x4.identity;return;
  }
  float span=WorldSpan;
  if(r.outdoor){
   YardView(basis);GUI.matrix=Matrix4x4.identity;
   if(origin.x>0){Box(0,0,origin.x,Screen.height,Color.black);Box(Screen.width-origin.x,0,origin.x,Screen.height,Color.black);}
   if(origin.y>0){Box(0,0,Screen.width,origin.y,Color.black);Box(0,Screen.height-origin.y,Screen.width,origin.y,Color.black);}
   return;
  }
  if(r.sideRoom)Pic("VaultRooms",0,0,1280,720,2,3,r.district);
  else {
   DrawDock(15+r.cam*.27f,r.cam/span);
   if(r.Arena){
    Box(0,0,1280,720,new Color(.035f,.015f,.05f,.26f));
    for(int i=0;i<2;i++){
     float gate=(r.C+(i==0?-564:402)-r.cam)/span;
     Pic("EvacGate",gate-92,Ground-205,184,211,1,1,0,i==0);
    }
   }
   if(r.district==0||r.district==2||r.district==4){
    for(int j=0;j<44;j++){
     float a=j*.68f+r.time*1.7f;
     float y=(r.district==2?495:533)+Sin(j*74)*18;
     LightPool(new Vector2((j*317+1280+r.time*22-r.cam*.27f)%1280,y),34+12*Sin(a),3,new Color(.82f,.94f,1,.19f*Max(0,Sin(a))));
    }
   }else{
    for(int j=0;j<26;j++){
     float a=(j*.618f+r.time*.17f)%1;
     LightPool(new Vector2((j*217+1280-r.cam*.27f+18*Sin(a*7))%1280,Ground-80-a*345),6,10,new Color(1,.57f,.24f,.52f*Sin(PI*a)));
    }
   }
  }
  GUI.matrix=GUI.matrix*Matrix4x4.TRS(new Vector3(0,Ground*(1-1/span)),Quaternion.identity,Vector3.one/span);

  if(!r.sideRoom){
  if(r.district>0){
   float gx=Raid.Exit-r.cam;
   Pic("EvacGate",gx-92,Ground-205,184,211);
   if(!r.plant&&r.district>0&&!r.inspected&&!r.Completed(r.district)){Pic("Shelters",2250-r.cam,Ground-109,120,120,3,2,5);Box(2284-r.cam,Ground-79,26,12,r.CanCheck?gold:jade);}
  }else Pic("Ruins3",Raid.Exit-r.cam-111,Ground-209,245,214);
  if(!r.plant&&r.district==0)Pic("Grove1",2145-r.cam,Ground-77,170,84,1,1,0,true);
  if(!r.plant&&r.district==0)Pic("Ruins1",2248-r.cam,Ground-126,141,130,1,1,0,false,new Color(.68f,.76f,.65f));
  
  for(int i=0;i<3;i++){
   float c=r.cover[i]-r.cam;
   bool front=Abs(r.x-r.cover[i])<78&&r.crouch>.23f;
   if(front)continue;
   Cover(i,c);
  }
  }
  if(r.sideRoom){
   Pic("StationIcons",r.safeX-29,Ground-191,58,58,4,4,r.unsealed?6:4);
  }else if(!r.plant&&r.state==State.Clear){
   Pic("StationIcons",Raid.AnnexX-r.cam-26,Ground-175,52,52,4,4,4);
  }
  foreach(var c in r.caches){
   float p=c.pos-r.cam;
   if(c.body)Corpse(p);
   if(c.Accessible&&!c.body&&c!=r.strongbox)Pic("Ruins2",p-23,Ground-29,48,32);
  }
  Actor(false);
  if(r.Cleave&&r.swing>0){
   float phase=(.42f-r.swing)/.42f;
   float alpha=Clamp01((phase-.19f)*6)*Clamp01((.85f-phase)*3);
   float edge=r.x-r.cam+r.face*(r.StrikeRange-55+115*(phase-.38f));
   Pic("SolarCrescent",edge-62,Ground-219,124,219,1,1,0,r.face<0,new Color(.55f,1.45f,2,alpha));
  }
  for(int i=0;!r.sideRoom&&i<3;i++)if(Abs(r.x-r.cover[i])<78&&r.crouch>.23f)Cover(i,r.cover[i]-r.cam);
  if(r.Enemy){
   Actor(true);
   if(r.RepairActive&&r.Live){
    float tech=r.foe-r.cam+109;
    Pic("SentryDrone",tech-41,Ground-285+5*Sin(r.time*4),82,69,1,1,0,true);
    if(r.state!=State.Open&&r.state!=State.Rest)Streak(new Vector2(tech-19,Ground-240),new Vector2(tech-103,Ground-126),2,jade);
   }
   if(r.state==State.Ambush&&r.pattern==2&&r.P<.38f)Cover(r.index,r.C-r.cam);
   if(r.Arena)Text(r.foe-r.cam-115,Ground-(r.CoreBoss?353:287)-r.y,230,r.Fracture==4?"장갑 파괴   ·   반격":(r.Enraged?"격화    ":"")+"균열   "+r.Fracture+" / 4",15,r.Fracture==4?gold:ivory);
   if(r.Live&&(r.Captain||r.life<r.MaxLife)){FoeMeter(r.foe-r.cam,Ground-(r.CoreBoss?286:220)-r.y,r.life/r.MaxLife,r.Captain);if(r.Captain)Text(r.foe-r.cam-100,Ground-(r.CoreBoss?328:262)-r.y,200,r.plant?Raid.Chiefs[r.district]:r.district==1?"광장 경비대장":Raid.Areas[r.district]+" 경비대장",15,gold);}
  }
  if(r.Live&&r.state==State.Wind&&(r.slam||r.lunge)){
   float w=r.slam?196:Mathf.Min(340,r.Range+48);
   float x0=r.foe-r.cam-(r.enemyFace<0?w:0);
   Box(x0,Ground-6,w,5,new Color(1,.52f,.2f,.25f));
   Box(x0+(r.enemyFace<0?w*(1-r.P):0),Ground-6,w*r.P,4,r.slam?amber:jade);
  }
  if(r.charging||r.Wave||r.Rebound){
   float side=r.Rebound?Sign(r.foe-r.waveX):r.charging?r.enemyFace:r.waveDir;
   float center=(r.charging?r.foe+side*48:r.waveX)-r.cam;
   float h=r.charging?36+110*r.P:150+4*Sin(r.time*36);
   float w=h*1.5f;
   if(r.Rebound)LightPool(new Vector2(center,Ground-96),134,108,new Color(.23f,.91f,1,.61f));
   Pic("SolarCrescent",center-w*(side>0?.86f:.14f),Ground-96-h*.5f,w,h,1,1,0,side<0,r.Rebound?new Color(.52f,1.6f,2,1):Color.white);
  }
  if(!inventory)foreach(var c in r.caches){
   if(!c.Accessible)continue;
   var marker=Marker(c);
   Signal(c.Empty?3:c.Stored?2:c.opened?1:0,marker);
  }
  if(fx>0){
   int f=(int)((.43f-fx)*45);float q=fxX-r.cam;
   if(effect=="fracture"||effect=="shatter"){
    float burstSize=effect=="fracture"?1:1.25f;
    Pic("parry",q-209*burstSize,Ground-111-116*burstSize,418*burstSize,232*burstSize,5,7,f);
    if(f<16)Pic("hit-spark",q-115,Ground-221,348,197,4,4,f);
    LightPool(new Vector2(q,Ground-106),167,148,new Color(1,.65f,.23f,fx));
   }
   else if(effect=="parry")Pic("parry",q-195,Ground-239,390,216,5,7,f);
   else if(f<16){
    // Spark origin is (45,43) within the 136 x 80 atlas tile.
    float anchor=270*45f/136;
    Pic("hit-spark",q-(sparkLeft?270-anchor:anchor),impactY-152*43f/80,270,152,4,4,f,sparkLeft);
   }
   if(effect!="fracture"&&effect!="shatter")for(int i=0;i<16;i++){
    float a=i*9.5f,dt=.43f-fx,dist=(80+i*29)*dt;
    Box(q+Cos(a)*dist,impactY+Sin(a)*dist+dt*dt*380,4,2,new Color(1,.72f,.26f,fx*2));
   }
  }
  GUI.matrix=basis;
  if(flash>0)Box(0,0,1280,720,new Color(.87f,.04f,0,flash*.7f));
  GUI.matrix=basis*Matrix4x4.TRS(new Vector3(640,360)*(1-uiScale),Quaternion.identity,Vector3.one*uiScale);
  if(forkOpen){GUI.matrix=basis;RoutePanel();GUI.matrix=Matrix4x4.identity;return;}
  Hud();
  if(broadcast.isPlaying&&!paused&&!askLeave){
   float sy=inventory?662:607;
   Box(400,sy,480,35,ink);Text(400,sy,480,"관제 AI     "+lines[lineIndex],17,paper);
  }
  if(askLeave)ExitPrompt();
  GUI.matrix=Matrix4x4.identity;
  if(origin.x>0){Box(0,0,origin.x,Screen.height,Color.black);Box(Screen.width-origin.x,0,origin.x,Screen.height,Color.black);}
  if(origin.y>0){Box(0,0,Screen.width,origin.y,Color.black);Box(0,Screen.height-origin.y,Screen.width,origin.y,Color.black);}
 }
 void Corpse(float px){
  rig="Warden";root=GUI.matrix;var old=root;
  root=old*Matrix4x4.Translate(new Vector3(px,Ground-10));
  Piece(9,new Vector2(62,-8),20,48,-77,.55f);
  Piece(10,new Vector2(85,-6),28,19,-60,.55f);
  Piece(8,new Vector2(22,-13),26,48,-110,.62f);
  Piece(2,new Vector2(0,-5),29,25,0,.6f);
  Piece(1,new Vector2(-29,-7),39,60,-87,.6f);
  Piece(0,new Vector2(-68,-6),34,36,-72,.65f);
  Piece(7,new Vector2(-46,-12),25,25,0,.75f);
  Piece(5,new Vector2(-27,-2),18,39,-75,.7f);
  GUI.matrix=old;
 }
 void Cover(int i,float c){
  if(i==2&&r.Arena&&r.state!=State.Ambush)return;
  if(r.district>0){
   int frame=r.district switch{
    1=>r.Hall?(i==1?4:5):i==1?0:4,2=>i==1?5:0,3=>i==1?5:1,4=>i==1?3:2,_=>i==1?5:3
   };
   float size=frame==0?223:frame==3?207:frame==2?190:178;
   Box(c-size*.34f,Ground-2,size*.68f,6,new Color(0,0,0,.34f));
   Pic("Shelters",c-size/2,Ground-size*.91f,size,size,3,2,frame,i==2);
   return;
  }
  if(r.plant){
   if(i==1)Pic("Ruins3",c-117,Ground-194,230,199,1,1,0,true,new Color(.72f,.8f,.88f));
   else Pic("Ruins1",c-100,Ground-175,202,179,1,1,0,i==2,new Color(.79f,.89f,.96f));
   return;
  }
  if(i==1)Pic("Grove0",c-165,Ground-427,315,437);
  else if(i==0)Pic("Grove1",c-144,Ground-142,288,150);
  else Pic("Ruins0",c-120,Ground-152,240,157);
 }
}
