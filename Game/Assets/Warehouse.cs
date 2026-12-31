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
  if(!layingOut&&filter==0)foreach(var entry in sparePacks)
   if(entry.cell/PageSize==index/PageSize&&StockRect(entry.id,entry.cell).Overlaps(b))return false;
  for(int j=0;j<bankRects.Length;j++)
   if(j!=id&&j!=ignore&&(layingOut?bankPages[j]:(r.cells[j]-1)/PageSize)==index/PageSize){
    if(layingOut&&bankRects[j].width>0&&bankRects[j].Overlaps(b))return false;
    if(!layingOut&&r.Stocked(j)&&r.cells[j]>0&&StockRect(j,r.cells[j]-1).Overlaps(b))return false;
   }
  return true;
 }
 bool layingOut;
 Rect VaultTrack=>new Rect(1223,153,22,384);
 int rowOffset;
 int TopRow=>stashPage*Rows+rowOffset;
 void SlideVault()=>ScrollVault(RoundToInt((mouse.y-153)/384*pageCount*Rows)-Rows/2);
 void ScrollVault(int row){
  row=Clamp(row,0,(pageCount-1)*Rows);
  if(!Wide||splitMax>0||row==TopRow)return;
  if(grab==null)Unselect();else dragging=true;
  lastExternal=-1;stashPage=row/Rows;rowOffset=row%Rows;LayoutVault();
 }
 Rect VisibleStock(int id,int index){
  Rect b=StockRect(id,index);
  b.y+=48*(index/PageSize*Rows-TopRow);
  if(!VaultGrid.Overlaps(b))return default;
  b.yMin=Max(b.yMin,VaultGrid.yMin);b.yMax=Min(b.yMax,VaultGrid.yMax);
  return b;
 }
 void VaultRail(){
  if(pageCount<=1)return;
  Box(1228,153,5,384,ink);Box(1226,153+384f*TopRow/(Rows*pageCount),9,384f/pageCount,brass);
 }
 int filter,allPage;
 static readonly string[] categories={"전체","장비","소모품","부품","기타","자동 정리"};
 Rect CategoryTab(int i)=>new Rect(646+90*i,106,i==5?126:87,40);
 int Category(int id)=>B.Book[id].Wearable?1:id>=13&&id<=15||id>=Arsenal.Serum?2:B.Book[id].SaleOnly?4:3;
 void SetCategory(int i){
  if(!r.CanEdit)return;
  rowOffset=0;if(filter==0)allPage=stashPage;
  Unselect();lastExternal=-1;stashPage=i==0?allPage:0;filter=i==5?0:i;
  if(i==5){
   var order=new System.Collections.Generic.List<int>();
   for(int id=0;id<r.stash.Length;id++)if(r.Stocked(id))order.Add(id);
   order.Sort((a,b)=>{
    int c=Category(a).CompareTo(Category(b));if(c!=0)return c;
    c=B.Book[b].Cells.CompareTo(B.Book[a].Cells);if(c!=0)return c;
    c=B.Book[b].price.CompareTo(B.Book[a].price);return c!=0?c:a.CompareTo(b);
   });
   System.Array.Clear(r.cells,0,r.cells.Length);
   layingOut=true;System.Array.Clear(bankRects,0,bankRects.Length);
   foreach(var id in order){int n=0;while(!FitsStock(id,n))n++;
    r.cells[id]=n+1;bankPages[id]=n/PageSize;bankRects[id]=StockRect(id,n);}
   layingOut=false;r.SaveHome();Notice("창고 전체를 종류와 크기순으로 정리했습니다.");
  }
  LayoutVault();
 }
 int FirstSpace(int id){
  int n=0;while(!FitsStock(id,n))n++;return n;
 }

 void VaultPage(int i){
  if(splitMax>0||!Wide||i<0||i>=pageCount||i==stashPage)return;
  if(grab==null)Unselect();else dragging=true;
  lastExternal=-1;rowOffset=0;stashPage=i;LayoutVault();
 }
 readonly System.Collections.Generic.List<(int id,int cell,B.Thing bag)> sparePacks=new();
 void LayoutPacks(){
  sparePacks.Clear();
  var occupied=new System.Collections.Generic.HashSet<int>();
  bool Free(int id,int n,bool mark){
   var s=B.Book[id];
   if(n%Cols+s.w>Cols||n%PageSize/Cols+s.h>Rows)return false;
   for(int y=0;y<s.h;y++)for(int x=0;x<s.w;x++){
    int k=n+x+y*Cols;if(mark)occupied.Add(k);else if(occupied.Contains(k))return false;
   }
   return true;
  }
  for(int j=0;j<bankRects.Length;j++)if(bankRects[j].width>0)
   Free(j,bankPages[j]*PageSize+RoundToInt((bankRects[j].y-VaultGrid.y)/48)*Cols+RoundToInt((bankRects[j].x-VaultGrid.x)/48),true);
  int next=0;
  void Place(int id,B.Thing a){
   if(filter!=0&&Category(id)!=filter)return;
   while(!Free(id,next,false))next++;
   Free(id,next,true);sparePacks.Add((id,next,a));pageCount=Max(pageCount,1+next/PageSize);
  }
  foreach(var a in r.packed)Place(a.id,a);
  for(int j=0;j<r.stash.Length;j++)if(B.Book[j].slot==B.Zone.Back)
   for(int n=1;n<r.stash[j];n++)Place(j,null);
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
  if(filter!=0){
   System.Array.Clear(bankRects,0,bankRects.Length);pageCount=1;
   for(int j=0;j<r.stash.Length;j++)if(r.Stocked(j)&&Category(j)==filter){
    int n=FirstSpace(j);bankRects[j]=StockRect(j,n);bankPages[j]=n/PageSize;
    pageCount=Max(pageCount,bankPages[j]+1);
   }
  }
  LayoutPacks();layingOut=false;stashPage=Min(stashPage,pageCount-1);
  if(stashPage==pageCount-1)rowOffset=0;
  for(int j=0;j<bankRects.Length;j++)if(bankRects[j].width>0){
   int index=bankPages[j]*PageSize+RoundToInt((bankRects[j].y-VaultGrid.y)/48)*Cols+RoundToInt((bankRects[j].x-VaultGrid.x)/48);
   bankRects[j]=VisibleStock(j,index);
  }
 }
 int VaultDestination(){
  if(filter!=0)return FirstSpace(grab.id);
  var p=(mouse-VaultGrid.position)/48;
  var spec=grab.Info;
  int x=Clamp(FloorToInt(p.x)-Clamp((int)offset.x,0,spec.w-1),0,Cols-spec.w);
  int y=Clamp(FloorToInt(p.y)-Clamp((int)offset.y,0,spec.h-1),0,Rows-spec.h);
  return (TopRow+y)*Cols+x;
 }
 int StockUnder(){
  for(int i=0;i<bankRects.Length;i++)if(bankRects[i].Contains(mouse))return i;
  return -1;
 }
 bool MoveStock(int id,int index,bool preview){
  if(filter!=0)return false;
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
