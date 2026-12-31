using UnityEngine;
using static UnityEngine.Mathf;
using V=UnityEngine.Vector2;
using State=Raid.State;
public partial class Floodline{
 void Scarf(V collar,float gait,float twist){
  float angle=-8+gait*12+Sin(r.time*6)*4+twist*8;
  V tail=new V(Cos(angle*Deg2Rad),Sin(angle*Deg2Rad));
  Piece(15,collar-tail*26+new V(0,-3),63,21,angle);
 }
 static readonly Rect[,] kitRects={
  {new(0,23,255,255),new(280,0,224,278),new(510,96,378,108),new(895,25,226,253)},
  {new(0,295,256,264),new(280,283,224,274),new(507,358,389,131),new(899,286,221,265)},
  {new(0,575,255,255),new(268,560,244,271),new(514,624,378,154),new(894,590,228,207)},
  {new(0,836,263,265),new(285,834,222,267),new(509,909,384,114),new(895,844,222,245)},
  {new(0,1109,259,282),new(263,1104,241,286),new(505,1182,409,137),new(916,1112,205,259)}};
 static Rect KitCrop(int zone,int part)=>kitRects[zone-1,part];
 void DistrictSprite(int zone,int part,Rect dest,float shade,float alpha=1){
  var src=KitCrop(zone,part);var old=GUI.color;GUI.color=new Color(shade,shade,shade,alpha);
  GUI.DrawTextureWithTexCoords(dest,art["DistrictKit"],new Rect(src.x/1122,1-src.yMax/1402,src.width/1122,src.height/1402));GUI.color=old;
 }
 Matrix4x4 root;
 static readonly Rect[] trimUV={
  new(.027f,.05f,.53f,.144f),new(.65f,.002f,.32f,.195f),
  new(.035f,.248f,.524f,.148f),new(.648f,.20f,.33f,.197f),
  new(.035f,.444f,.525f,.154f),new(.648f,.401f,.33f,.196f),
  new(.036f,.643f,.527f,.153f),new(.648f,.601f,.33f,.196f),
  new(.036f,.844f,.528f,.153f),new(.648f,.8f,.33f,.20f)
 };
 int tryOn=-1;
 int HelmStyle=>(tryOn>=0&&Loadout.Book[tryOn].slot==Loadout.Zone.Head?tryOn:r.gear.Worn(Loadout.Zone.Head))-53;
 int SuitStyle=>(tryOn>=0&&Loadout.Book[tryOn].slot==Loadout.Zone.Armor?tryOn:r.gear.Worn(Loadout.Zone.Armor)) switch{9=>2,10=>1,23=>3,24=>5,25=>4,_=>0};
 static readonly Color[] weave={
  Color.white,new(.96f,.79f,.68f),new(.75f,.84f,1.12f),new(.89f,.96f,.74f),new(1.48f,1.37f,1.17f),new(.73f,.69f,1.05f)
 };
 void FittedVest(V center,float tilt){
  if(SuitStyle==0)return;
  GUI.matrix=root*Matrix4x4.TRS(center,Quaternion.Euler(0,0,tilt),Vector3.one);
  DistrictSprite(SuitStyle,1,new Rect(-23,-30,46,60),1);
 }
 void Trim(V at,float tilt,bool cap){
  int style=HelmStyle>0?HelmStyle:SuitStyle;
  if(style<=0)return;
  GUI.matrix=root*Matrix4x4.TRS(at,Quaternion.Euler(0,0,tilt),Vector3.one);
  Rect uv=trimUV[(style-1)*2+(cap?1:0)];
  float w=cap?(SuitStyle>0?32:24):44,h=cap?w*.83f:18;
  Slice("SuitTrim",uv,new Rect(-w/2,-h/2,w,h),Color.white);
  if(cap&&style>=4){
   float glow=.36f+.16f*Sin(r.time*3);
   LightPool(new V(0,-1),29,13,style==5?new Color(.73f,.21f,1,glow):new Color(1,.62f,.13f,glow));
  }
 }
 void PreviewSuit(V foot,float scale){
  var before=GUI.matrix;
  rig="Rook";root=before*Matrix4x4.TRS(foot,Quaternion.identity,new Vector3(scale,scale,1));
  for(int j=-1;j<=1;j+=2){
   var hip=new V(j*7,-89);var knee=new V(j*15+6,-48);var toe=new V(j*23,-8);
   Bone(8,hip,knee,27,j==1?.76f:1);Bone(9,knee,toe,21,1);
   if(SuitStyle>0)Piece(11,knee,21,21);
   Piece(10,toe+new V(4,0),29,19);
  }
  if(r.gear.Worn(Loadout.Zone.Back)>=0)Piece(13,new V(-24,-121),39,60);
  Bone(4,new V(10,-141),new V(24,-113),21,.77f);
  Bone(5,new V(24,-113),new V(33,-84),18,.77f);Piece(6,new V(33,-84),17,16);
  Piece(2,new V(0,-88),39,32);Piece(1,new V(0,-118),44,61);
  FittedVest(new V(2,-119),0);
  Trim(new V(2,-144),0,false);
  Piece(0,new V(4,-162),35,42);
  Bone(4,new V(-12,-138),new V(-21,-109),21,1);
  Bone(5,new V(-21,-109),new V(-19,-80),18,1);Piece(6,new V(-19,-80),17,16);
  Trim(new V(-12,-137),-7,true);
  GUI.matrix=before;
 }
 string rig;
 void Piece(int id,V p,float w,float h,float angle=0,float shade=1){
  GUI.matrix=root*Matrix4x4.TRS(p,Quaternion.Euler(0,0,angle),Vector3.one);
  if(rig=="Rook"&&id==0&&HelmStyle>0){
   DistrictSprite(HelmStyle,0,new Rect(-22,-23,44,45),shade);return;
  }
  if(rig=="Warden"&&(r.CoreBoss||r.Hall&&r.Captain)&&(id==0||id==1)){
   float width=w*(id==0?1.19f:r.CoreBoss?1.51f:1.12f);
   Pic("Boss49",-width/2,-h*.55f,width,h*1.1f,2,2,(r.CoreBoss?2:0)+id,false,new Color(shade,shade,shade));
   return;
  }
  if(rig=="Warden"&&r.district>0&&(id==0||id==1)){
   if(id==1&&(r.Collaborator||r.Sentinel)){
    Pic("Boss49",-w*.56f,-h*.54f,w*1.12f,h*1.08f,2,2,r.Sentinel?3:1,false,new Color(shade,shade,shade));
    return;
   }
   DistrictSprite(r.district,id,new Rect(-w*.57f,-h*.53f,w*1.14f,h*1.06f),shade);return;
  }
  Color tint=rig!="Warden"?Color.white:r.district switch{
   2=>new Color(.65f,.84f,1),3=>new Color(1,.75f,.49f),4=>new Color(1,.97f,.82f),5=>new Color(.64f,.58f,.92f),_=>Color.white};
  if(rig=="Rook"&&SuitStyle>0&&id is 2 or 4 or 5 or 8 or 9 or 11)tint=weave[SuitStyle];
  Pic(rig+id,-w/2,-h/2,w,h,1,1,0,false,tint*new Color(shade,shade,shade));
 }
 // Analytic two-bone IK. Opposite bends keep elbows behind hands and knees in front.
 V Joint(V a,V b,float length,float side){
  V line=b-a;return (a+b)*.5f+side*new V(-line.y,line.x).normalized*Sqrt(Max(0,length*length-line.sqrMagnitude*.25f));
 }
 void Bone(int id,V a,V b,float w,float shade){
  V z=b-a;Piece(id,(a+b)*.5f,w,z.magnitude+9,Atan2(-z.x,z.y)*Rad2Deg,shade);
 }
 void Actor(bool enemy,float escape=-1){
  var old=GUI.matrix;
  rig=enemy?"Warden":"Rook";
  int sign=enemy?r.enemyFace:r.face;
  float px=(enemy?r.foe:r.x)-r.cam;
  if(escape>=0){px=265+escape*365;sign=1;}
  bool falling=enemy&&r.state==State.Down;
  float drop=falling?SmoothStep(0,1,r.P):!enemy&&(r.hp<=0||r.injured)?1:0;
  float z=enemy?r.y:0;
  float scale=enemy?(r.CoreBoss?1.44f:r.Captain?1.13f:r.Crusher?1.11f:r.Skirmisher?.96f:1.06f):1;
  root=old*Matrix4x4.TRS(new Vector3(px,Ground-z),Quaternion.Euler(0,0,-sign*drop*84),new Vector3(sign*scale,scale,1));
  if(!enemy&&inspectGrip)root=old*Matrix4x4.TRS(new Vector3(565,740),Quaternion.identity,new Vector3(sign*4,4,1));
  float stride=enemy?r.enemyStride:r.stride;
  float pace=enemy?r.enemyPace:r.pace;
  float run=enemy?(r.state==State.Chase?1:0):r.run;
  float low=enemy?(r.state==State.Open?.47f:0):SmoothStep(0,1,r.crouch);
  if(enemy&&r.state==State.Ambush&&r.pattern==2)low=1-SmoothStep(0,1,r.P);
  if(escape>=0){pace=run=1;stride=escape*365/184;low=0;}
  if(!enemy&&journey>0){stride=passage*2.5f;pace=run=1;}
  if(!enemy&&RailRun){
   if(ducked)low=SmoothStep(0,1,(passage-1)*4)*SmoothStep(0,1,(2.2f-passage)*4);
   if(boarded)pace=run=Clamp01(1-(passage-boardAt)/.7f);
  }
  float guard=enemy?0:Max(r.brace,r.state==State.Open?Clamp01(1-r.P*6):0);
  bool wind=enemy&&r.state==State.Wind;
  float hurt=enemy?Clamp01(r.flinch*6):Clamp01(r.hit*4);
  float jump=!enemy&&journey>0&&!Climb?SmoothStep(0,1,(passage-.62f)*6):Clamp01(z/135);
  float dodge=!enemy&&r.step>0?Sin(r.step/.26f*PI):0;
  float phase=stride*2*PI;
  if(!enemy&&RailRun)jump=boarded?Sin(PI*Clamp01((passage-boardAt)/.69f)):0;
  float swing=enemy?(wind?Clamp01((.17f-r.t)/.17f):r.state==State.Rest?1:-1):r.swing>0?Clamp01((.42f-r.swing)/.18f):-1;
  float hold=wind?SmoothStep(0,1,r.P*2.8f):0;
  if(wind&&r.feint)hold-=.4f*Exp(-Pow((r.P-.52f)*11,2));
  float release=enemy&&r.state==State.Rest?Clamp01(1-r.P*2.3f):!enemy&&r.swing>0?Clamp01(r.swing/.21f):1;
  float extend=swing<0?0:SmoothStep(0,1,swing)*release;
  float elapsed=.42f-r.swing;
  float cut=!enemy&&r.swing>0?Sin(PI*Clamp01((elapsed-.04f)/.29f)):0;
  bool dagger=!enemy&&r.weapon==12;
  bool great=!enemy&&TwoHanded(r.weapon);
  if(dagger)cut=swing<0?0:SmoothStep(0,1,(elapsed-.05f)/.11f)*SmoothStep(0,1,(.35f-elapsed)/.16f);
  if(!enemy)extend=cut;
  float walk=pace*(1-run)*(1-low)*(1-guard)*(1-hurt)*(1-dodge)*(1-extend);
  float bob=Cos(phase*2);
  V hip=new V(-10*low,-92+39*low+pace*(3+(2+run*2)*bob)-walk*(7-1.2f*bob)+hurt*8+18*dodge);
  if(!enemy){
   hip.y+=walk*(2.4f-1.4f*bob)-pace*run*1.5f;
   hip.x+=1.6f*walk*Sin(phase*2);
  }
  float lean=7-7*walk+pace*(5+13*run)+low*29+extend*17-33*hurt+16*dodge-hold*11;
  hip+=new V(7*cut,cut*(r.rising?-2:6));
  lean+=pace*4*Sin(phase)+cut*(great?11:6);
  lean-=r.rising&&!dagger?cut*11:0;
  if(dagger){hip.x+=11*cut;lean+=7*cut;}
  if(great){hip.y+=4*guard;lean-=5*guard;}
  V up=new V(Sin(lean*Deg2Rad),-Cos(lean*Deg2Rad));
  V shoulder=hip+up*49;
  if(!enemy)shoulder.y+=1.1f*Sin(r.time*3.1f)*(1-pace)*(1-guard)*(1-extend);
  bool armor=enemy||r.gear.Worn(Loadout.Zone.Armor)>=0;
  for(int i=0;i<2;i++){
   float side=i==0?-1:1,shade=i==0?.63f:1;
   float f=Repeat(stride+i*.5f,1);
   float reach=Lerp(Lerp(34.25f,46,run),23.5f,low);
   // Shorten ground contact at speed, keeping planted feet stationary.
   if(!enemy){
    float contact=.5f-.1f*run*(1-low);
    reach*=2*contact;
    f=f<contact?.5f*f/contact:.5f+.5f*(f-contact)/(1-contact);
   }
   float strideT=2*(f-.5f);
   float dx=f<.5f?1-4*f:-1+2*SmoothStep(0,1,strideT)-Sin(strideT*2*PI)*.24f;
   float lift=Max(0,-Sin(f*PI*2));lift*=lift;
   V foot=new V(Lerp(side*(23+low*8),dx*reach,pace),-8-lift*(15-5*walk+run*23-low*8)*pace);
   foot.x+=side*9*cut;
   foot+=new V(side*16,-(i==0?8:41))*jump;
   V knee=Joint(hip,foot,46,-1);
   Bone(8,hip,knee,26,shade);Bone(9,knee,foot,20,shade);
   if(armor)Piece(11,knee,20,21,0,shade);
   Piece(10,foot+new V(5,-1),28,19,lift*pace*22-walk*Max(0,Cos(phase+i*PI))*9,shade);
  }
  if(enemy?r.district<3:r.gear.Worn(Loadout.Zone.Back)==7)Piece(13,hip+up*31+new V(-25,-1),34,48,lean);
  else if(!enemy&&r.gear.Worn(Loadout.Zone.Back)>=38){
   int bag=r.gear.Worn(Loadout.Zone.Back);
   float size=bag==38?36:bag==39?49:56;
   GUI.matrix=root*Matrix4x4.TRS(hip+up*(bag==38?17:30)+new V(-27,0),Quaternion.Euler(0,0,lean),Vector3.one);
   Pic("RelicPacks",-size/2,-size/2,size,size,4,4,bag-38);
  }
  else if(!enemy&&r.gear.Worn(Loadout.Zone.Back)==8){
   GUI.matrix=root*Matrix4x4.TRS(hip+up*31+new V(-32,-1),Quaternion.Euler(0,0,lean),Vector3.one);
   Pic("Kit1",-23,-31,46,62);
  }
  // Left shoulder follows the opposite heel. Wrist lags the shoulder during weight transfer.
  float swap=!enemy&&journey==1?SmoothStep(0,1,(passage-(RailRun?3.47f:.16f))/1.08f):0;
  bool drawn=swap>=.5f;
  bool farLeft=!enemy&&sign>0&&r.weapon<0&&swap==0;
  float gait=enemy?0:pace*(1-guard)*(1-hurt)*(1-dodge)*(1-extend);
  float cycle=phase+(farLeft?PI:0);
  float twist=Cos(cycle-.12f)*gait;
  V left=shoulder+new V(4*twist,-1.2f*twist);
  V right=shoulder-new V(4*twist,-1.2f*twist);
  void Torso(){
   Piece(2,hip,37,30,lean*.35f);
   Piece(1,hip+up*30,39,59,lean);
   if(!enemy)FittedVest(hip+up*30+new V(3,0),lean);
   else if(r.district==0)Piece(14,hip+up*33+new V(6,0),38,50,lean);
   if(enemy&&r.district==0)Piece(3,shoulder,51,33,lean);
   if(!enemy)Trim(shoulder,lean,false);
   if(enemy?r.district==0:HelmStyle<3&&SuitStyle<4)Scarf(shoulder,pace,cut);
   Piece(0,shoulder-new V(0,gait*bob*1.5f)+up*21+new V(4,0),enemy?39:34,41,lean*.42f-5);
  }
  V support=V.zero,supportJoint=V.zero;
  V hand=hip+new V(35,-16);
  void FreeArm(){
   float drive=-Cos(cycle-.28f);
   V wrist=right+new V(16,41);
   if(enemy)wrist=hip+new V(30-20*walk-Cos(phase-.18f)*22*pace,-18+16*walk-run*11);
   else{
    float upper=(-19+drive*(22+27*run))*Deg2Rad;
    float lower=(10+run*41-Cos(cycle-.48f)*19)*Deg2Rad;
    V reach=29*new V(Sin(upper)+Sin(lower),Cos(upper)+Cos(lower));
    wrist=V.Lerp(wrist,right+reach,gait);
    wrist=V.Lerp(wrist,right+new V(29,17),guard);
   }
   if(!enemy&&r.weapon<0)wrist=V.Lerp(wrist,right+new V(20,12),1-gait);
   wrist=V.Lerp(wrist,hip+new V(-29,-5),cut);
   if(great||drawn)wrist=great&&!drawn?hand:support;
   else if(swap>0)wrist=V.Lerp(wrist,hip+new V(5,1),SmoothStep(0,1,swap*2));
   if(dagger)wrist=V.Lerp(wrist,right+new V(23,11),guard);
   V joint=Joint(right,wrist,29,1);
   supportJoint=joint;
   float shade=farLeft?1:.68f;
   Bone(4,right,joint,21,shade);Bone(5,joint,wrist,17,shade);
   if(!great&&!drawn)Piece(6,wrist,16,14,Atan2(wrist.y-joint.y,wrist.x-joint.x)*Rad2Deg,shade);
   if(farLeft)Trim(right,lean,true);
  }

  float angle=106;
  if(!enemy){
   float drive=Cos(cycle-.32f);
   float upper=(-2+drive*(12+7*run))*Deg2Rad;
   float lower=(15-run*20-Cos(cycle-.51f)*10)*Deg2Rad;
   V reach=30*new V(Sin(upper)+Cos(lower),Cos(upper)+Sin(lower));
   hand=V.Lerp(hand,left+reach,gait);
   angle+=gait*(12-7*run-9*Cos(cycle-.57f)+2*Sin(2*cycle-.4f));
  }
  if(!enemy&&!great&&!dagger&&r.weapon>=0&&swap==0){
   hand=shoulder+new V(36+3*twist,24+gait*bob*2);
   angle=22+3*twist+run*8;
  }
  if(great){
   hand=shoulder+new V(42+3*twist,23+2*gait*bob);
   angle=74+6*twist+6*run;
  }
  hand=V.Lerp(hand,shoulder+(dagger?new V(43,20):new V(39,17)),guard);
  angle=Lerp(angle,dagger?29:14,guard);
  hand=V.Lerp(hand,shoulder+(r.Crusher?new V(7,-47):r.Skirmisher?new V(14,17):new V(18,-40)),hold);
  angle=Lerp(angle,r.Crusher?-92:r.Skirmisher?69:-59,hold);

  if(enemy){hand=V.Lerp(hand,shoulder+new V(60,11),extend);angle=Lerp(angle,102,extend);}
  else if(r.weapon<0){
   float jab=swing<0?0:SmoothStep(0,1,elapsed/.16f)*SmoothStep(0,1,r.swing/.26f);
   V fist=V.Lerp(shoulder+new V(30,2),left+new V(7+25*Cos(cycle-.3f),47-12*run-9*Cos(cycle-.3f)),gait);
   hand=V.Lerp(fist,shoulder+new V(60,1),jab);
   angle=90;
  }
  else if(swing>=0||r.link>0){
   float weight=(r.linked?1:SmoothStep(0,1,elapsed/.065f))*SmoothStep(0,1,r.link/.19f);
   var pose=ComboPose(shoulder,elapsed);
   if(r.linked&&elapsed<.072f){
    float blend=SmoothStep(0,1,elapsed/.072f);
    var prev=r.combo==1||r.combo==2?CutPose(shoulder,.42f,r.combo==2)
     :(shoulder+new V(12,r.combo==3?13:-10),r.combo==3?112f:68f);
    pose=(V.Lerp(prev.Item1,pose.grip,blend),Lerp(prev.Item2,pose.angle,blend));
   }
   hand=V.Lerp(hand,pose.grip,weight);angle=Lerp(angle,pose.angle,weight);
  }
  hand=V.Lerp(hand,hip+new V(14,0),hurt);angle=Lerp(angle,151,hurt);
  if(enemy&&r.state==State.Open){float recover=SmoothStep(0,1,r.P*5);angle=Lerp(44,147,recover);hand=V.Lerp(shoulder+new V(27,21),hip+new V(24,0),recover);}
  if(!enemy&&swing<0&&r.state==State.Open&&r.P<.17f){angle=32;hand=shoulder+new V(24,20);}
  if(enemy&&r.bossBrace){hand=shoulder+new V(37,19);angle=15;}
  if(enemy&&r.backstep>0){hand=shoulder+new V(35,9);angle=41;}
  if(swap>0){
   float lower=SmoothStep(0,1,swap*2),raise=SmoothStep(0,1,swap*2-1);
   hand=V.Lerp(hand,hip+new V(5,1),lower);
   hand=V.Lerp(hand,shoulder+new V(19,10),raise);
   angle=drawn?Lerp(157,87,raise):Lerp(angle,176,lower);
  }
  V blade=new V(Sin(angle*Deg2Rad),-Cos(angle*Deg2Rad));
  support=hand-blade*16;
  if(great&&!drawn)support=V.Lerp(support,hand,SmoothStep(0,1,swap*2));
  int model=drawn&&r.GunId>=0?Arsenal.Model(r.GunId):-1;
  bool sidearm=model==2||model==6;
  if(drawn)support=hand+blade*Lerp(0,sidearm?8:model==5?20:model==3?36:30,SmoothStep(0,1,(swap-.5f)*2));
  if(!farLeft){FreeArm();Torso();}
  V nearHand=great&&!drawn?support:hand;
  V elbow=Joint(left,nearHand,30,1);
  Bone(4,left,elbow,22,farLeft?.84f:1);Bone(5,elbow,V.LerpUnclamped(elbow,nearHand,1.07f),19,1);

  if(!enemy)Trim(left,lean,true);else if(r.district==0)Piece(7,left,30,30,lean);
  if(!enemy&&r.weapon>=0&&swing>=0){
   float reach=BladeLength(r.weapon);
   if(attachHit&&fx>0){
    V point=dagger?hand+blade*reach:Contact(hand,blade,reach,(fxX-r.x)*sign);
    fxX=r.x+sign*point.x;impactY=Ground+point.y;attachHit=false;
   }
   DrawSteel(shoulder,hand,blade,reach,.42f-r.swing);
  }
  if(drawn){
   int id=r.GunId;
   V mount=hand-blade*(id<0?-7:sidearm?9:7)-new V(-blade.y,blade.x)*(id<0?0:9);
   GUI.matrix=root*Matrix4x4.TRS(mount,Quaternion.Euler(0,0,angle-90),Vector3.one*(sidearm?1.18f:1.46f));
   if(id<0)Pic("FieldBow",-14,-40,75,80);
   else GunArt("Gun"+id,Arsenal.Model(id)==5?new Rect(-9,-26,46,46):model==3?new Rect(-23,-10,81,24):new Rect(-14,-10,61,20),false,1,false);
  }
  else if(enemy?r.district>0||r.Style!=0:r.weapon>=28){
   int zone=enemy?(r.Crusher?3:r.Skirmisher?2:r.district):r.weapon-27;
   float grip=zone==3?.17f:.14f;
   float span=(enemy?(r.Crusher?136:r.Skirmisher?91:115):BladeLength(r.weapon))/(1-grip);
   float thick=span*KitCrop(zone,2).height/KitCrop(zone,2).width;
   float edge=enemy?1:1-2*(r.rising?SmoothStep(0,1,elapsed/.057f):r.linked?1-SmoothStep(0,1,elapsed/.057f):0)*SmoothStep(0,1,r.link/.17f);
   GUI.matrix=root*Matrix4x4.TRS(hand,Quaternion.Euler(0,0,angle-90),new Vector3(1,edge,1));
   DistrictSprite(zone,2,new Rect(-grip*span,-thick*.5f,span,thick),1);
  }
  else if(enemy)Piece(12,hand+blade*47,29,138,angle);
  else if(r.weapon>=0){
   float length=BladeLength(r.weapon)/.81f;
   float width=great?25:dagger?16:19;
   float turnEdge=SmoothStep(0,1,elapsed/.057f);
   float roll=dagger?1:1-2*(r.rising?turnEdge:r.linked?1-turnEdge:0)*SmoothStep(0,1,r.link/.17f);
   GUI.matrix=root*Matrix4x4.TRS(hand,Quaternion.Euler(0,0,angle),Vector3.one);
   if(great)GUI.DrawTextureWithTexCoords(new Rect(-6,1,12,27),art["Rook12"],new Rect(0,0,1,.27f));
   if(dagger||r.weapon==26||r.weapon==27){
    int kind=dagger?0:r.weapon==26?1:2;
    var src=weaponCrops[kind];float grip=dagger?.26f:kind==1?.13f:.225f;
    float widthPx=BladeLength(r.weapon)/(1-grip),h=widthPx*src.height/src.width;
    GUI.matrix=root*Matrix4x4.TRS(hand,Quaternion.Euler(0,0,angle-90),new Vector3(1,roll<0?-1:1,1));
    BladeSprite(src,new Rect(-widthPx*grip,-h/2,widthPx,h));
   }else if(r.weapon>=20){
    GUI.matrix=root*Matrix4x4.TRS(hand,Quaternion.Euler(0,0,angle-90),new Vector3(1,roll<0?-1:1,1));
    float size=BladeLength(r.weapon)/(r.weapon==20?.74f:.82f),height=size*(r.weapon==20?.161f:.235f)*Max(.32f,Abs(roll));
    GradeArt(r.weapon-20,new Rect(BladeLength(r.weapon)-size,-height*.5f,size,height),1);
   }else Pic("Rook12",-width*Max(.32f,Abs(roll))/2,-length*.81f,width*Max(.32f,Abs(roll)),length,1,1,0,roll<0);
  }
  float wristAngle=Atan2(hand.y-elbow.y,hand.x-elbow.x)*Rad2Deg;
  if(enemy||r.weapon<0&&!drawn)Piece(6,hand,18,16,enemy?angle:wristAngle);
  else if(great&&!drawn){
   Grip(hand,supportJoint,angle,true);
   Bone(5,elbow,support,19,1);
   Grip(support,elbow,angle,false);
  }else Grip(hand,elbow,drawn?angle-78:angle,false);
  if(farLeft){Torso();FreeArm();}
  if(drawn)Grip(support,supportJoint,drawn?angle-18:angle,true);
  if(wind&&r.lit){
   V tip=hand+blade*115;
   float pulse=Clamp01(r.t/r.Timing);
   GUI.matrix=root*Matrix4x4.TRS(hand,Quaternion.Euler(0,0,angle),Vector3.one);
   Box(-4,-112,8,80,new Color(1,.56f,.12f,.4f*pulse));
   Box(0,-112,3,80,new Color(1,.98f,.78f,.85f*pulse));
   GUI.matrix=root;
   Pic("parry",tip.x-127,tip.y-72,254,144,5,7,(int)((1-pulse)*13));
   float flashSize=14+40*pulse*pulse;
   for(int i=0;i<4;i++){
    GUI.matrix=root*Matrix4x4.TRS(tip,Quaternion.Euler(0,0,i*45+4),Vector3.one);
    float len=flashSize*(i%2==0?1:.46f);
    Box(-len,-3,len*2,6,new Color(1,.56f,.06f,.65f));Box(-len,-.85f,len*2,1.7f,Color.white);
   }
  }
  GUI.matrix=old;
 }
}
