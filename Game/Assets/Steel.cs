using UnityEngine;
using static UnityEngine.Mathf;
using V=UnityEngine.Vector2;
public partial class Floodline {
 bool attachHit,sparkLeft;
 float impactY;
 static bool TwoHanded(int id)=>Raid.Great(id);
 static readonly Rect[] weaponCrops={new(110,58,1030,177),new(14,295,1227,247),new(0,572,1254,279)};
 void BladeSprite(Rect src,Rect dest,float opacity=1){
  GUI.color=new Color(1,1,1,opacity);
  GUI.DrawTextureWithTexCoords(dest,art["BladeRig"],new Rect(src.x/1254,1-src.yMax/1254,src.width/1254,src.height/1254));
  GUI.color=Color.white;
 }
 // Cuff belongs to the forearm. Only the knuckles rotate with the hilt.
 void Grip(V at,V elbow,float angle,bool lower,float size=1){
  float axis=Atan2(at.y-elbow.y,at.x-elbow.x)*Rad2Deg;
  GUI.matrix=root*Matrix4x4.TRS(at,Quaternion.Euler(0,0,axis),Vector3.one);
  BladeSprite(new Rect(lower?738:138,984,148,179),new Rect(-17,-6.6f,15,13.2f));
  GUI.matrix=root*Matrix4x4.TRS(at,Quaternion.Euler(0,0,angle),Vector3.one);
  BladeSprite(new Rect(lower?831:231,949,228,215),new Rect(-10*size,-8*size,17*size,16*size));
 }
 static float BladeLength(int id)=>id switch{11=>124,21=>141,22=>156,26=>100,27=>134,28=>93,29=>110,30=>147,31=>121,32=>164,12=>58,_=>85};
 static (V grip,float angle) StrikePose(int id,V shoulder,float elapsed,bool rising){
  if(id!=12)return CutPose(shoulder,elapsed,rising);
  float reach=SmoothStep(0,1,(elapsed-.06f)/.1f)*SmoothStep(0,1,(.335f-elapsed)/.15f);
  return (shoulder+new V(15+44*reach,Lerp(24,rising?1:10,reach)),Lerp(77,rising?83:94,reach));
 }
 static (V grip,float angle) CutPose(V shoulder,float elapsed,bool rising=false){
  // Ease to full extension at the damage frame. The two endpoints are shared by both cuts.
  float u=Clamp01((elapsed-.065f)/.19f);
  float t=SmoothStep(0,1,u);
  if(rising)t=1-t;
  float arc=Lerp(-1.03f,1.06f,t);
  float reach=47+12*Sin(t*PI);
  float angle=t<.5f?Lerp(-27,89,t*2):Lerp(89,142,t*2-1);
  return (shoulder+new V(Cos(arc),Sin(arc))*reach,angle);
 }
 (V grip,float angle) ComboPose(V shoulder,float elapsed){
  if(r.thrust)return StrikePose(12,shoulder,elapsed,false);
  if(r.combo<2)return CutPose(shoulder,elapsed,r.rising);
  float t=SmoothStep(0,1,(elapsed-.06f)/.20f);
  if(r.combo==3)t=1-t;
  return (shoulder+new V(12+47*Sin(t*PI),Lerp(-10,13,t)),Lerp(68,112,t));
 }
 static V Contact(V grip,V axis,float length,float offset){
  float along=axis.x>.1f?(offset-grip.x)/axis.x:length;
  return grip+axis*Clamp(along,length*.28f,length);
 }
 void DrawSteel(V shoulder,V hand,V blade,float reach,float elapsed){
  if(elapsed<.072f||elapsed>.298f||r.thrust&&elapsed>.19f)return;
  if(r.thrust){
   // A narrow glint follows the point, with no fan-shaped slash on withdrawal.
   float strength=Clamp01((elapsed-.08f)/.06f)*Clamp01((.19f-elapsed)/.03f);
   GUI.matrix=root*Matrix4x4.TRS(hand+blade*reach,Quaternion.Euler(0,0,Atan2(blade.y,blade.x)*Rad2Deg),Vector3.one);
   Box(-32,-2,36,4,new Color(.52f,.89f,1,.46f*strength));
   Box(-23,-.75f,29,1.5f,new Color(.95f,1,1,strength));
   GUI.matrix=root;return;
  }
  float fade=Clamp01((.298f-elapsed)/.065f);
  // Tapered ribbons from the cutting edge, preserving the last 72 ms of travel.
  for(int band=0;band<4;band++){
   float radius=reach*(.977f-.055f*band);
   V a=hand+blade*radius;
   for(int i=1;i<=24;i++){
    float t=elapsed-i*.003f;if(t<.065f)break;
    var pose=ComboPose(shoulder,t);float rad=pose.angle*Deg2Rad;
    V b=pose.grip+new V(Sin(rad),-Cos(rad))*radius;
    V line=b-a;float strength=(1-i/25f)*fade;
    if(line.sqrMagnitude>.015f){
     GUI.matrix=root*Matrix4x4.TRS(a,Quaternion.Euler(0,0,Atan2(line.y,line.x)*Rad2Deg),Vector3.one);
     float w=(band==0?3:band==3?1.4f:8)*Sqrt(strength);
     Color glow=r.heavy?new Color(1,.72f,.28f):new Color(.78f,.95f,1);
     glow.a=strength*(band==0?.95f:band==1?.42f:band==2?.18f:.38f);
     Box(-.12f,-w*.5f,line.magnitude+.24f,w,glow);
    }
    a=b;
   }
  }
  GUI.matrix=root;
 }
}
