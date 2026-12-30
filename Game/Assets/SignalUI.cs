using UnityEngine;
public partial class Floodline {
 // Top-left pixel bounds in the original 1254 square transparent sheet.
 static readonly Rect[] badges={
  new(28,30,284,297),new(328,30,291,297),new(635,30,291,297),new(936,30,289,297),
  new(12,376,1230,288),new(6,738,1240,128),
  new(19,915,292,311),new(342,969,220,218),new(587,968,360,223),new(952,936,278,280)
 };
 void Signal(int index,Rect b,Color? tint=null){
  Rect s=badges[index];GUI.color=tint??Color.white;
  GUI.DrawTextureWithTexCoords(b,art["Signal"],new Rect(s.x/1254,1-s.yMax/1254,s.width/1254,s.height/1254));
  GUI.color=Color.white;
 }
 Rect Marker(Raid.Cache c){
  float px=c.pos-r.cam;
  float dx=c.pos-r.x;
  if(Mathf.Abs(dx)<36)px=r.x-r.cam+(dx<0?-40:40);
  return new Rect(px-14,Ground-(c.body?86:56)-14,28,28);
 }
 void CacheLabel(Raid.Cache c){
  float x=Mathf.Clamp((c.pos-r.cam)/WorldSpan-116,12,1036),y=Ground-249/WorldSpan;
  Signal(4,new Rect(x,y,232,52));
  Signal(8,new Rect(x+19,y+11,45,30));
  Label(x+20,y+11,43,Key(10),14,night);
  Text(x+68,y+10,63,c.body?"시체":"가방",16,ivory);
  Text(x+127,y+10,87,c.Status,15,c.Stored?mint:c.opened?silver:gold);
 }
 void Plate(Rect b,string name,bool enabled=true,bool selected=false){
  bool hot=enabled&&b.Contains(mouse);
  Signal(4,b,hot||selected?Color.white:enabled?new Color(.77f,.81f,.83f):new Color(.48f,.52f,.54f));
  Text(b.x,b.center.y-16,b.width,name,16,hot||selected?gold:enabled?ivory:silver);
 }
}
