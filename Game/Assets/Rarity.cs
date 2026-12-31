using UnityEngine;
public partial class Floodline{
 static readonly Color[] quality={new(.6f,.64f,.65f),new(.35f,.82f,.53f),new(.33f,.69f,1),new(.79f,.5f,1),new(1,.68f,.20f)};
 static readonly Rect[] gradedSprites={
  new(29,183,462,117),new(521,177,484,128),new(1025,161,508,140),
  new(25,462,464,514),new(531,462,478,518),new(1026,456,508,523)
 };
 void GradeArt(int i,Rect dst,float alpha){
  var b=gradedSprites[i];
  GUI.color=new Color(1,1,1,alpha);
  GUI.DrawTextureWithTexCoords(dst,art["Grades"],new Rect(b.x/1536,1-b.yMax/1024,b.width/1536,b.height/1024));
  GUI.color=Color.white;
 }
 int DisplayRank(int id)=>r!=null&&Arsenal.PartIndex(id)>=0?r.Tier(id):Loadout.Book[id].Rank;
 string DisplayGrade(int id)=>r!=null&&Arsenal.PartIndex(id)>=0?QualityLabel(id):Loadout.Book[id].Grade;
 void QualityFrame(Rect b,int id,bool focus){
  int grade=DisplayRank(id);Color c=quality[grade];
  Fill(b,Color.Lerp(new Color(.045f,.056f,.06f),c,focus?.26f:.11f));
  Rim(b,c,grade>=2?2:1);
  // Keep the grade border visible even on a selected item.
  if(focus){
   for(int i=0;i<4;i++){
    float x=i%2==0?b.x+3:b.xMax-5,y=i<2?b.y+3:b.yMax-5;
    Box(i%2==0?x:x-7,y,9,2,Color.white);
    Box(x,i<2?y:y-7,2,9,Color.white);
   }
  }
 }
}
