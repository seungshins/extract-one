using UnityEngine;
using static UnityEngine.Mathf;
using V=UnityEngine.Vector2;
using State=Raid.State;
public partial class Floodline{
 Matrix4x4 root;
 string rig;
 void Piece(int id,V p,float w,float h,float angle=0,float shade=1){
  GUI.matrix=root*Matrix4x4.TRS(p,Quaternion.Euler(0,0,angle),Vector3.one);
  Pic(rig+id,-w/2,-h/2,w,h,1,1,0,false,new Color(shade,shade,shade));
 }
 // Analytic two-bone IK. Opposite bends keep elbows behind hands and knees in front.
 V Joint(V a,V b,float length,float side){
  V line=b-a;return (a+b)*.5f+side*new V(-line.y,line.x).normalized*Sqrt(Max(0,length*length-line.sqrMagnitude*.25f));
 }
 void Bone(int id,V a,V b,float w,float shade){
  V z=b-a;Piece(id,(a+b)*.5f,w,z.magnitude+9,Atan2(-z.x,z.y)*Rad2Deg,shade);
 }
 void Actor(bool enemy){
  var old=GUI.matrix;
  rig=enemy?"Warden":"Rook";
  int sign=enemy?r.enemyFace:r.face;
  float px=(enemy?r.foe:r.x)-r.cam;
  bool falling=enemy&&r.state==State.Down;
  float drop=falling?SmoothStep(0,1,r.P):!enemy&&(r.hp<=0||r.injured)?1:0;
  float z=enemy?r.y:0;
  float scale=enemy?(r.Captain?1.13f:1.06f):1;
  root=old*Matrix4x4.TRS(new Vector3(px,Ground-z),Quaternion.Euler(0,0,-sign*drop*84),new Vector3(sign*scale,scale,1));
  float stride=enemy?r.enemyStride:r.stride;
  float pace=enemy?r.enemyPace:r.pace;
  float run=enemy?(r.state==State.Chase?1:0):r.run;
  float low=enemy?(r.state==State.Open?.47f:0):SmoothStep(0,1,r.crouch);
  if(enemy&&r.state==State.Ambush&&r.pattern==2)low=1-SmoothStep(0,1,r.P);
  float guard=enemy?0:Max(r.brace,r.state==State.Open?Clamp01(1-r.P*6):0);
  bool wind=enemy&&r.state==State.Wind;
  float hurt=enemy?Clamp01(r.flinch*6):Clamp01(r.hit*4);
  float jump=Clamp01(z/135);
  float dodge=!enemy&&r.step>0?Sin(r.step/.26f*PI):0;
  float phase=stride*2*PI;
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
  lean-=r.rising&&!dagger?cut*11:0;
  if(dagger){hip.x+=11*cut;lean+=7*cut;}
  if(great){hip.y+=4*guard;lean-=5*guard;}
  V up=new V(Sin(lean*Deg2Rad),-Cos(lean*Deg2Rad));
  V shoulder=hip+up*49;
  if(!enemy)shoulder.y+=1.1f*Sin(r.time*3.1f)*(1-pace)*(1-guard)*(1-extend);
  bool armor=enemy||r.protection>0;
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
  if(enemy||r.gear.Worn(Loadout.Zone.Back)==7)Piece(13,hip+up*31+new V(-25,-1),34,48,lean);
  else if(r.gear.Worn(Loadout.Zone.Back)==8){
   GUI.matrix=root*Matrix4x4.TRS(hip+up*31+new V(-32,-1),Quaternion.Euler(0,0,lean),Vector3.one);
   Pic("Kit1",-23,-31,46,62);
  }
  // Left shoulder follows the opposite heel. Wrist lags the shoulder during weight transfer.
  bool farLeft=!enemy&&sign>0;
  float gait=enemy?0:pace*(1-guard)*(1-hurt)*(1-dodge)*(1-extend);
  float cycle=phase+(farLeft?PI:0);
  float twist=Cos(cycle-.12f)*gait;
  V left=shoulder+new V(4*twist,-1.2f*twist);
  V right=shoulder-new V(4*twist,-1.2f*twist);
  void Torso(){
   Piece(2,hip,37,30,lean*.35f);
   Piece(1,hip+up*30,39,59,lean);
   if(!enemy&&r.gear.Worn(Loadout.Zone.Armor)>=23){
    GUI.matrix=root*Matrix4x4.TRS(hip+up*30+new V(3,0),Quaternion.Euler(0,0,lean),Vector3.one);
    GradeArt(r.gear.Worn(Loadout.Zone.Armor)-20,new Rect(-22,-29,44,58),1);
   }else if(armor)Piece(14,hip+up*33+new V(6,0),38,50,lean);
   if(enemy)Piece(3,shoulder,51,33,lean);
   Piece(15,shoulder+new V(-32,2+Sin(r.time*6)*3),63,21,pace*15-10);
   Piece(0,shoulder-new V(0,gait*bob*1.5f)+up*21+new V(4,0),enemy?39:34,41,lean*.42f-5);
  }
  V support=V.zero;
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
   if(great)wrist=support;
   if(dagger)wrist=V.Lerp(wrist,right+new V(23,11),guard);
   V joint=Joint(right,wrist,29,1);
   float shade=farLeft?1:.68f;
   Bone(4,right,joint,21,shade);Bone(5,joint,wrist,17,shade);
   if(!great)Piece(6,wrist,16,14,Atan2(wrist.y-joint.y,wrist.x-joint.x)*Rad2Deg,shade);
   if(farLeft&&armor)Piece(7,right,30,30,lean);
  }

  V hand=hip+new V(35,-16);
  float angle=106;
  if(!enemy){
   float drive=Cos(cycle-.32f);
   float upper=(-2+drive*(12+7*run))*Deg2Rad;
   float lower=(15-run*20-Cos(cycle-.51f)*10)*Deg2Rad;
   V reach=30*new V(Sin(upper)+Cos(lower),Cos(upper)+Sin(lower));
   hand=V.Lerp(hand,left+reach,gait);
   angle+=gait*(12-7*run-9*Cos(cycle-.57f)+2*Sin(2*cycle-.4f));
  }
  if(great){
   hand=shoulder+new V(42+3*twist,23+2*gait*bob);
   angle=74+6*twist+6*run;
  }
  hand=V.Lerp(hand,shoulder+(dagger?new V(43,20):new V(39,17)),guard);
  angle=Lerp(angle,dagger?29:14,guard);
  hand=V.Lerp(hand,shoulder+new V(18,-40),hold);angle=Lerp(angle,-59,hold);

  if(enemy){hand=V.Lerp(hand,shoulder+new V(60,11),extend);angle=Lerp(angle,102,extend);}
  else if(r.weapon<0){
   float jab=swing<0?0:SmoothStep(0,1,elapsed/.16f)*SmoothStep(0,1,r.swing/.26f);
   V fist=V.Lerp(shoulder+new V(30,2),left+new V(7+25*Cos(cycle-.3f),47-12*run-9*Cos(cycle-.3f)),gait);
   hand=V.Lerp(fist,shoulder+new V(60,1),jab);
   angle=90;
  }
  else if(swing>=0||r.link>0){
   float weight=(r.linked?1:SmoothStep(0,1,elapsed/.065f))*SmoothStep(0,1,r.link/.19f);
   var pose=StrikePose(r.weapon,shoulder,elapsed,r.rising);
   hand=V.Lerp(hand,pose.grip,weight);angle=Lerp(angle,pose.angle,weight);
  }
  hand=V.Lerp(hand,hip+new V(14,0),hurt);angle=Lerp(angle,151,hurt);
  if(enemy&&r.state==State.Open){float recover=SmoothStep(0,1,r.P*5);angle=Lerp(44,147,recover);hand=V.Lerp(shoulder+new V(27,21),hip+new V(24,0),recover);}
  if(!enemy&&swing<0&&r.state==State.Open&&r.P<.17f){angle=32;hand=shoulder+new V(24,20);}
  V blade=new V(Sin(angle*Deg2Rad),-Cos(angle*Deg2Rad));
  support=hand-blade*20;
  if(!farLeft){FreeArm();Torso();}
  V elbow=Joint(left,hand,30,1);
  Bone(4,left,elbow,22,farLeft?.84f:1);Bone(5,elbow,hand,18,1);
  if(armor)Piece(7,left,30,30,lean);
  if(!enemy&&r.weapon>=0&&swing>=0){
   float reach=BladeLength(r.weapon);
   if(attachHit&&fx>0){
    V point=dagger?hand+blade*reach:Contact(hand,blade,reach,(fxX-r.x)*sign);
    fxX=r.x+sign*point.x;impactY=Ground+point.y;attachHit=false;
   }
   DrawSteel(shoulder,hand,blade,reach,.42f-r.swing);
  }
  if(enemy)Piece(12,hand+blade*47,29,138,angle);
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
    float size=BladeLength(r.weapon)/(r.weapon==20?.74f:.82f),height=size*.235f*Max(.32f,Abs(roll));
    GradeArt(r.weapon-20,new Rect(BladeLength(r.weapon)-size,-height*.5f,size,height),1);
   }else Pic("Rook12",-width*Max(.32f,Abs(roll))/2,-length*.81f,width*Max(.32f,Abs(roll)),length,1,1,0,roll<0);
  }
  float wristAngle=Atan2(hand.y-elbow.y,hand.x-elbow.x)*Rad2Deg;
  if(enemy||r.weapon<0)Piece(6,hand,18,16,enemy?angle:wristAngle);
  else Grip(hand,angle,false);
  if(farLeft){Torso();FreeArm();}
  if(great)Grip(support,angle,true);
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
