using UnityEngine;
using static UnityEngine.Mathf;
using V=UnityEngine.Vector2;
public partial class Floodline {
 bool attachHit,sparkLeft;
 float impactY;
 static float BladeLength(int id)=>id==11||id==21||id==22?107:85;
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
 static V Contact(V grip,V axis,float length,float offset){
  float along=axis.x>.1f?(offset-grip.x)/axis.x:length;
  return grip+axis*Clamp(along,length*.28f,length);
 }
 void DrawSteel(V shoulder,V hand,V blade,float reach,float elapsed){
  if(elapsed<.072f||elapsed>.298f)return;
  float fade=Clamp01((.298f-elapsed)/.065f);
  // Tapered ribbons from the cutting edge, preserving the last 72 ms of travel.
  for(int band=0;band<4;band++){
   float radius=reach*(.977f-.055f*band);
   V a=hand+blade*radius;
   for(int i=1;i<=24;i++){
    float t=elapsed-i*.003f;if(t<.065f)break;
    var pose=CutPose(shoulder,t,r.rising);float rad=pose.angle*Deg2Rad;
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
