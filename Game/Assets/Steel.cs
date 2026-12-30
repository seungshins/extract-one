using UnityEngine;
using static UnityEngine.Mathf;
using V=UnityEngine.Vector2;
public partial class Floodline {
 bool attachHit,sparkLeft;
 float impactY;
 static float BladeLength(int id)=>id==11?112:90.5f;
 static (V grip,float angle) CutPose(V shoulder,float elapsed){
  float t=SmoothStep(0,1,(elapsed-.066f)/.155f);
  float arc=Lerp(-.78f,.57f,t);
  return (shoulder+new V(Cos(arc),Sin(arc))*Lerp(44,58,t),Lerp(-24,137,t));
 }
 static V Contact(V grip,V axis,float length,float offset){
  float along=axis.x>.1f?(offset-grip.x)/axis.x:length;
  return grip+axis*Clamp(along,length*.28f,length);
 }
 void DrawSteel(V shoulder,V hand,V blade,float reach,float elapsed){
  if(elapsed<.078f||elapsed>.276f)return;
  float fade=Clamp01((.276f-elapsed)/.055f);
  for(int band=0;band<3;band++){
   float radius=reach*(.97f-.12f*band);
   V a=hand+blade*radius;
   for(int i=1;i<=14;i++){
    float t=elapsed-i*.0047f;if(t<.07f)break;
    var pose=CutPose(shoulder,t);float rad=pose.angle*Deg2Rad;
    V b=pose.grip+new V(Sin(rad),-Cos(rad))*radius;
    V line=b-a;float strength=(1-i/15f)*fade;
    GUI.matrix=root*Matrix4x4.TRS(a,Quaternion.Euler(0,0,Atan2(line.y,line.x)*Rad2Deg),Vector3.one);
    float w=band==0?2.6f:band==1?10:15;
    Box(0,-w*.5f,line.magnitude+.65f,w,new Color(1,.89f,.64f,strength*(band==0?.93f:band==1?.34f:.14f)));
    a=b;
   }
  }
  GUI.matrix=root;
 }
}
