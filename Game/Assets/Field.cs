using UnityEngine;
using static UnityEngine.Mathf;
using State=Raid.State;
public partial class Floodline{
 void OnGUI(){
  if(Event.current.type!=EventType.Repaint||font==null)return;
  float scale=Min(Screen.width/1280f,Screen.height/720f);
  var origin=new Vector3((Screen.width-1280*scale)/2,(Screen.height-720*scale)/2);
  var basis=Matrix4x4.TRS(origin,Quaternion.identity,Vector3.one*scale);
  GUI.matrix=basis*Matrix4x4.Translate(new Vector3(Sin(r.time*194)*shake,Cos(r.time*133)*shake*.48f));
  Pic("forest",-15-r.cam*.27f,-8,1690,736);
  for(int i=0;i<46;i++){float px=(i*137+r.time*12+1440-r.cam*.5f)%1440;Box(px,222+(i*77)%360+10*Sin(i+r.time),2,2,gold);}
  Pic("Ruins3",Raid.Exit-r.cam-111,Ground-209,245,214);
  Pic("Grove1",2145-r.cam,Ground-77,170,84,1,1,0,true);
  Pic("Ruins1",2248-r.cam,Ground-126,141,130,1,1,0,false,new Color(.68f,.76f,.65f));
  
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
   if(c.Accessible){
    float sy=Ground-(c.body?69:46);
    Color mark=c.Empty?silver:c.Stored?mint:c.opened?jade:gold;
    Box(p-10,sy-10,20,20,ink);Rim(new Rect(p-10,sy-10,20,20),mark);
    if(c.opened&&!c.Empty&&!c.Stored){
     for(int n=0;n<4;n++)Box(p-6+n,sy+n,3,3,mark);
     for(int n=0;n<8;n++)Box(p-3+n,sy+3-n,3,3,mark);
    }else Text(p-10,sy-14,20,c.Empty?"–":c.Stored?"+":"?",14,mark);
   }
  }
  Actor(false);
  for(int i=0;i<3;i++)if(Abs(r.x-r.cover[i])<78&&r.crouch>.23f)Cover(i,r.cover[i]-r.cam);
  if(r.Enemy){
   Actor(true);
   if(r.state==State.Ambush&&r.pattern==2&&r.P<.38f)Cover(r.index,r.C-r.cam);
   if(r.Live&&r.life<90&&r.state!=State.Wind){Box(r.foe-r.cam-36,Ground-220-r.y,72,5,ink);Box(r.foe-r.cam-36,Ground-220-r.y,r.life*.8f,5,red);}
  }
  if(r.weapon>=0&&r.swing>.01f&&r.swing<.31f)Pic("sword-slash",r.x-r.cam-120+r.face*67,Ground-209,240,188,5,5,(int)((.31f-r.swing)*73),r.face<0);
  if(fx>0){
   int f=(int)((.43f-fx)*45);float q=fxX-r.cam;
   if(effect=="parry")Pic("parry",q-195,Ground-239,390,216,5,7,f);
   else if(f<16)Pic("hit-spark",q-91,Ground-190,270,152,4,4,f);
   for(int i=0;i<16;i++){
    float a=i*9.5f,dt=.43f-fx,dist=(80+i*29)*dt;
    Box(q+Cos(a)*dist,Ground-110+Sin(a)*dist+dt*dt*380,4,2,new Color(1,.72f,.26f,fx*2));
   }
  }
  GUI.matrix=basis;
  if(flash>0)Box(0,0,1280,720,new Color(.87f,.04f,0,flash*.7f));
  GUI.matrix=basis*Matrix4x4.TRS(new Vector3(640,360)*(1-uiScale),Quaternion.identity,Vector3.one*uiScale);
  Hud();if(askLeave)ExitPrompt();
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
  if(i==1)Pic("Grove0",c-165,Ground-427,315,437);
  else if(i==0)Pic("Grove1",c-144,Ground-142,288,150);
  else Pic("Ruins0",c-120,Ground-152,240,157);
 }
}
