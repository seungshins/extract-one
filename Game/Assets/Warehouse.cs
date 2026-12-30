using UnityEngine;
using B=Loadout;
using static UnityEngine.Mathf;
public partial class Floodline{
 // A warehouse cell is stored in grid coordinates, never screen pixels.
 const int Cols=12, Rows=8, PageSize=Cols*Rows;
 Rect StockRect(int id,int index){
  var s=B.Book[id];int n=index%PageSize;
  return new Rect(VaultGrid.x+n%Cols*48,VaultGrid.y+n/Cols*48,s.w*48,s.h*48);
 }
 bool FitsStock(int id,int index,int ignore=-1){
  if(index<0||index>=PageSize*B.Book.Length)return false;
  var s=B.Book[id];int n=index%PageSize;
  if(n%Cols+s.w>Cols||n/Cols+s.h>Rows)return false;
  var b=StockRect(id,index);
  for(int j=0;j<bankRects.Length;j++)
   if(j!=id&&j!=ignore&&bankPages[j]==index/PageSize){
    if(bankRects[j].width>0&&bankRects[j].Overlaps(b))return false;
    if(!layingOut&&r.Stocked(j)&&r.cells[j]>0&&StockRect(j,r.cells[j]-1).Overlaps(b))return false;
   }
  return true;
 }
 bool layingOut;
 Rect PageTab(int i)=>new Rect(849+i*34,109,32,36);
 void VaultPage(int i){
  if(splitMax>0||!Wide||i<0||i>=pageCount||i==stashPage)return;
  if(grab==null)Unselect();else dragging=true;
  lastExternal=-1;stashPage=i;LayoutVault();
 }
 void LayoutVault(){
  layingOut=true;
  System.Array.Clear(bankRects,0,bankRects.Length);
  pageCount=1+r.Level;
  for(int pass=0;pass<2;pass++)for(int i=0;i<r.stash.Length;i++){
   if(!r.Stocked(i)){r.cells[i]=0;continue;}
   if(bankRects[i].width>0)continue;
   int n=r.cells[i]-1;
   if(pass==0&&!FitsStock(i,n))continue;
   if(pass==1){n=0;while(!FitsStock(i,n))n++;r.cells[i]=n+1;}
   bankRects[i]=StockRect(i,n);bankPages[i]=n/PageSize;pageCount=Max(pageCount,bankPages[i]+1);
  }
  layingOut=false;stashPage=Min(stashPage,pageCount-1);
  for(int j=0;j<bankRects.Length;j++)if(bankPages[j]!=stashPage)bankRects[j]=default;
 }
 int VaultDestination(){
  var p=(mouse-VaultGrid.position)/48;
  var spec=grab.Info;
  int x=Clamp(FloorToInt(p.x)-Clamp((int)offset.x,0,spec.w-1),0,Cols-spec.w);
  int y=Clamp(FloorToInt(p.y)-Clamp((int)offset.y,0,spec.h-1),0,Rows-spec.h);
  return stashPage*PageSize+y*Cols+x;
 }
 int StockUnder(){
  for(int i=0;i<bankRects.Length;i++)if(bankRects[i].Contains(mouse))return i;
  return -1;
 }
 bool MoveStock(int id,int index,bool preview){
  int other=StockUnder();
  if(other>=0&&other!=id){
   int origin=r.cells[id]-1;
   if(!FitsStock(id,index,other)||!FitsStock(other,origin,id)||index/PageSize==origin/PageSize&&StockRect(id,index).Overlaps(StockRect(other,origin)))return false;
   if(!preview){r.cells[id]=index+1;r.cells[other]=origin+1;LayoutVault();r.SaveHome();}
   return true;
  }
  if(!r.Stocked(id)||!FitsStock(id,index))return false;
  if(!preview){r.cells[id]=index+1;LayoutVault();r.SaveHome();}
  return true;
 }
}
