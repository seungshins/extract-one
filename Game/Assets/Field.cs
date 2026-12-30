using UnityEngine;
using static UnityEngine.Mathf;
using State=Raid.State;
public partial class Floodline{
 bool SkyDock=>r.Deep&&r.district>=4;
 void DrawDock(float scroll,float floorScroll){
  string panorama=r.district==5?"CoreHall":"SkyDock";var tex=art[panorama];
  const float height=742,top=-14;
  float width=height*tex.width/tex.height;
  float left=-Mathf.Clamp(scroll,0,Mathf.Max(0,width-1280));
  Pic(panorama,left,top,width,height);
  // Split on the brass floor inlay. The foreground moves at foot speed.
  if(floorScroll<0)return;
  const float split=604;
  float section=width*.86f;
  for(int i=0;i<3;i++){
   float x=i*section-floorScroll-23;
   if(x>1280||x+section<0)continue;
   GUI.DrawTextureWithTexCoords(new Rect(x,split,section,top+height-split),tex,
    new Rect(i%2==0?.07f:.93f,0,i%2==0?.86f:-.86f,(top+height-split)/height));
  }
 }
 void GroundStrip(float span){
  bool zone=r.district>0&&!r.Hall,turbine=r.district==0&&r.plant;
  int cols=zone?2:1,rows=zone?3:1,frame=zone?r.district-1:0;
  float height=turbine?795:zone?750:736;
  float top=zone?(r.district==4?-30:-17):-8;
  var atlas=SceneArt(r.Hall?"TollHall":zone?"Districts":turbine?"Turbine":"forest");
  if(r.Deep){atlas=art["DeepZones"];frame=r.district-2;rows=2;top=r.district<4?-36:-6;height=r.district<4?760:808;}
  // Mirror a safe interior crop. The world-space contact line stays at Ground at every zoom.
  const float w=1450;
  for(int i=0;i<3;i++){
   float x=i*w-r.cam;
   if(x+w<0||x>1280*span)continue;
   for(int j=0;j<=6;j++){
    float y=Ground-10+j*2,h=j==6?126*span-2:2;
    float srcH=j==6?124:2;
    GUI.color=new Color(1,1,1,(j+1)/7f);
    float u=(frame%cols+.07f+(i%2)*.86f)/cols;
    float v=1-(frame/cols+(y-top+srcH)/height)/rows;
    GUI.DrawTextureWithTexCoords(new Rect(x,y,w,h),atlas,new Rect(u,v,(i%2==0?1:-1)*.86f/cols,srcH/height/rows));
   }
  }
  GUI.color=Color.white;
 }
 bool combatSheet;
 bool suitSheet,gaitSheet;
 void OnGUI(){
  if(Event.current.type!=EventType.Repaint||font==null)return;
  float scale=Min(Screen.width/1280f,Screen.height/720f);
  var origin=new Vector3((Screen.width-1280*scale)/2,(Screen.height-720*scale)/2);
  var basis=Matrix4x4.TRS(origin,Quaternion.identity,Vector3.one*scale);
  GUI.matrix=basis*Matrix4x4.Translate(new Vector3(Sin(r.time*194)*shake,Cos(r.time*133)*shake*.48f));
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
  if(StripName!=null)Strip(15+r.cam*.27f);
  else if(SkyDock)DrawDock(15+r.cam*.27f,r.cam/span);
  else if(r.Deep)Pic("DeepZones",-15-r.cam*.27f,r.district<4?-36:-6,1690,r.district<4?760:808,2,2,r.district-2);
  else if(r.Hall)Pic("TollHall",-15-r.cam*.27f,-8,1690,736);
  else if(r.district>0)Pic("Districts",-15-r.cam*.27f,r.district==4?-30:-17,1690,750,2,3,r.district-1);
  else if(r.plant)Pic("Turbine",-15-r.cam*.28f,-8,1710,795);
  else Pic("forest",-15-r.cam*.27f,-8,1690,736);
  GUI.matrix=GUI.matrix*Matrix4x4.TRS(new Vector3(0,Ground*(1-1/span)),Quaternion.identity,Vector3.one/span);
  if(!SkyDock&&StripName==null)GroundStrip(span);
  if(r.district>0){
   float gx=Raid.Exit-r.cam;
   Pic("EvacGate",gx-92,Ground-205,184,211);
   if(!r.plant){Pic("Shelters",2250-r.cam,Ground-109,120,120,3,2,5);Box(2284-r.cam,Ground-79,26,12,r.CanCheck?gold:jade);}
  }else Pic("Ruins3",Raid.Exit-r.cam-111,Ground-209,245,214);
  if(!r.plant&&r.district==0)Pic("Grove1",2145-r.cam,Ground-77,170,84,1,1,0,true);
  if(!r.plant&&r.district==0)Pic("Ruins1",2248-r.cam,Ground-126,141,130,1,1,0,false,new Color(.68f,.76f,.65f));
  
  for(int i=0;i<3;i++){
   float c=r.cover[i]-r.cam;
   bool front=Abs(r.x-r.cover[i])<78&&r.crouch>.23f;
   if(front)continue;
   Cover(i,c);
  }
  foreach(var c in r.caches){
   float p=c.pos-r.cam;
   if(c.body)Corpse(p);
   if(c.Accessible&&!c.body)Pic("Ruins2",p-23,Ground-29,48,32);
  }
  Actor(false);
  for(int i=0;i<3;i++)if(Abs(r.x-r.cover[i])<78&&r.crouch>.23f)Cover(i,r.cover[i]-r.cam);
  if(r.Enemy){
   Actor(true);
   if(r.RepairActive&&r.Live){
    float tech=r.foe-r.cam+109;
    Pic("SentryDrone",tech-41,Ground-285+5*Sin(r.time*4),82,69,1,1,0,true);
    if(r.state!=State.Open&&r.state!=State.Rest)Streak(new Vector2(tech-19,Ground-240),new Vector2(tech-103,Ground-126),2,jade);
   }
   if(r.state==State.Ambush&&r.pattern==2&&r.P<.38f)Cover(r.index,r.C-r.cam);
   if(r.Live&&(r.Captain||r.life<r.MaxLife)){FoeMeter(r.foe-r.cam,Ground-220-r.y,r.life/r.MaxLife,r.Captain);if(r.Captain)Text(r.foe-r.cam-100,Ground-262-r.y,200,r.plant?Raid.Chiefs[r.district]:r.district==1?"광장 경비대장":Raid.Areas[r.district]+" 경비대장",15,gold);}
  }
  if(r.Live&&r.state==State.Wind&&(r.slam||r.lunge)){
   float w=r.slam?196:Mathf.Min(340,r.Range+48);
   float x0=r.foe-r.cam-(r.enemyFace<0?w:0);
   Box(x0,Ground-6,w,5,new Color(1,.52f,.2f,.25f));
   Box(x0+(r.enemyFace<0?w*(1-r.P):0),Ground-6,w*r.P,4,r.slam?amber:jade);
  }
  if(r.charging||r.Wave){
   float side=r.charging?r.enemyFace:r.waveDir;
   float center=(r.charging?r.foe+side*48:r.waveX)-r.cam;
   float radius=r.charging?18+48*r.P:76;
   var saved=GUI.matrix;
   for(int i=-12;i<=12;i++){
    float angle=i*.089f;
    var point=new Vector2(center+side*radius*(Cos(angle)-1),Ground-96+radius*Sin(angle));
    GUI.matrix=saved*Matrix4x4.TRS(point,Quaternion.Euler(0,0,side*angle),Vector3.one);
    float tail=(1-Abs(i)/13f)*(r.Wave?49:14);
    Box(side>0?-tail:0,-5,tail,10,new Color(1,.24f,.04f,.4f));
    Box(-3,-4,6,8,new Color(1,.85f,.42f,.95f));
   }
   GUI.matrix=saved;
  }
  if(!inventory)foreach(var c in r.caches){
   if(!c.Accessible)continue;
   var marker=Marker(c);
   Signal(c.Empty?3:c.Stored?2:c.opened?1:0,marker);
  }
  if(fx>0){
   int f=(int)((.43f-fx)*45);float q=fxX-r.cam;
   if(effect=="parry")Pic("parry",q-195,Ground-239,390,216,5,7,f);
   else if(f<16){
    // Spark origin is (45,43) within the 136 x 80 atlas tile.
    float anchor=270*45f/136;
    Pic("hit-spark",q-(sparkLeft?270-anchor:anchor),impactY-152*43f/80,270,152,4,4,f,sparkLeft);
   }
   for(int i=0;i<16;i++){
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
