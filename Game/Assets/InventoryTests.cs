using UnityEngine;
using System.Collections;
using System.Linq;
using Z=Loadout.Zone;
using B=Loadout;
using V=UnityEngine.Vector2;
public partial class Floodline{
 IEnumerator InventoryTests(){
  void Assert(string n,bool ok){Debug.Log("CHECK "+n+" "+(ok?"PASS":"FAIL"));}
  foreach(var screen in new[]{new V(2560,1440),new V(1920,1200),new V(3440,1440)}){
   float s=Mathf.Min(screen.x/1280,screen.y/720);
   V expected=new V(524,398);
   V actual=screen*.5f+s*new V(expected.x-640,360-expected.y);
   Assert("pointer-"+screen.x,V.Distance(expected,CursorInField(actual,screen.x,screen.y))<.01f);
  }
  void Drag(V a,V b){
   Interact(a,true,false,false,false);
   Interact(b,false,false,false,false);
   Interact(b,false,false,true,false);
  }
  void Step(int n){for(int i=0;i<n;i++)r.Tick(.016f,new Raid.Keys());}
  string Snap(B g)=>string.Join(";",g.items.Select(a=>$"{a.id}/{a.x}/{a.y}/{a.zone}/{a.turned}/{a.issued}/{a.qty}"));
  ResetRun(); OpenBag(true);
  B g=r.gear;
  Assert("starter-capacity",g.Capacity==24&&g.Valid()&&g.Used()==5&&g.Value==0);
  Assert("four-footprints",new[]{0,1,4,8}.Select(a=>B.Book[a].Cells).SequenceEqual(new[]{1,2,3,4}));
  var kit=g.Find(14);
  V cell0=PackRect.position+V.one*(Unit/2f);
  Assert("consistent-cells",PackRect.width/4==PocketRect.width/4&&PocketRect.width==PouchRect.width&&ItemRect(kit).width==2*Unit);
  var before=Snap(g);
  Drag(cell0+new V(1,0)*Unit,cell0);
  Assert("drag-overlap-rollback",g.Valid()&&Snap(g)==before);
  Drag(cell0+new V(1,0)*Unit,cell0+new V(1,2)*Unit);
  Assert("drag-legal",kit.y==2&&kit.x==1);
  before=Snap(g);
  Drag(cell0+new V(1,2)*Unit,cell0+new V(3,2)*Unit);
  Assert("drag-boundary",Snap(g)==before);
  Drag(cell0+new V(1,2)*Unit,cell0+new V(2,0)*Unit);
  Interact(ItemRect(kit).center,false,true,false,false);
  Assert("select-right-click",selectedItem==kit);
  Interact(mouse,false,false,false,true);
  Interact(ItemRect(kit).position+new V(10,10),true,false,false,false);
  Assert("rotate",kit.turned&&kit.H==2&&g.Valid());
  before=Snap(g);Drag(EquipRect(Z.Weapon).center,EquipRect(Z.Back).center);
  Assert("slot-mismatch",Snap(g)==before);
  Drag(EquipRect(Z.Back).center,PocketRect.position+new V(12,12));
  Assert("full-pack-locked",g.Capacity==24&&Snap(g)==before);
  var empty=new B(false);empty.Add(7);
  Assert("pack-attach",empty.Capacity==8&&empty.Toggle(empty.Find(7))&&empty.Capacity==24);
  Assert("pack-detach",empty.Toggle(empty.Find(7))&&empty.Capacity==8&&empty.Valid());
  var blocked=new B(false);
  blocked.Add(0);blocked.Add(5);blocked.Move(blocked.items[1],Z.Pocket,1,1);blocked.Add(6);blocked.Move(blocked.items[2],Z.Pocket,2,0);blocked.Add(15);blocked.Move(blocked.items[3],Z.Pocket,3,1);
  Assert("fragmented-no-fit",blocked.Used()==4&&!blocked.CanAdd(1)&&blocked.Valid());
  Assert("auto-pack",blocked.Sort()&&blocked.CanAdd(1));
  ResetRun();g=r.gear;
  while(g.Add(0)){}
  before=Snap(g);
  Assert("full-upgrade-preview",g.Used()==24&&g.Receive(8,false,Z.Back,0,0,false,true)&&Snap(g)==before);
  Assert("full-upgrade",g.Receive(8,false,Z.Back)&&g.Capacity==28&&g.Used()==28&&g.Valid());
  var small=g.Find(7);before=Snap(g);
  Assert("downgrade-rollback",!g.Toggle(small)&&g.Valid()&&Snap(g)==before);
  ResetRun();OpenBag(true);g=r.gear;
  r.active=new Raid.Cache(r.x,false,8,9){opened=true};
  Drag(WorldRect(0).center,EquipRect(Z.Back).center);
  Assert("loot-instant",r.left==0&&g.Capacity==28&&r.active.items[0]<0);
  var src=r.active;
  r.Tick(.016f,new Raid.Keys{cancel=true});
  Assert("loot-retained",src.items[0]<0&&g.Worn(Z.Back)==8&&r.active==null);
  r.active=src;Assert("no-repeat",!r.Pick(0));
  Assert("loot-wear",r.active.items[0]==-1&&g.Capacity==28&&g.Count(8)==1);
  Drag(WorldRect(1).center,EquipRect(Z.Armor).center);Step(80);
  Assert("armor-stats",r.protection==10&&r.active==src&&src.Empty&&g.Valid());
  Assert("blade-stats",g.Receive(11,false,Z.Weapon)&&r.damage==46&&r.counter==120);
  Assert("no-farming-starter",g.Value==560+420+375);
  g.Add(0);g.Add(2);g.Add(1);g.Add(5);
  for(int id=0;id<r.stash.Length;id++){r.stash[id]=id%3+1;r.total+=r.stash[id]*B.Book[id].price;}
  ArrangeStash();bool all=true;
  for(int page=0;page<pageCount;page++){
   stashPage=page;ArrangeStash();
   for(int a=0;a<bankRects.Length;a++){
    var slot=bankRects[a];if(slot.width==0)continue;
    all&=slot.width*slot.height==B.Book[a].Cells*56*56;
    for(int b=a+1;b<bankRects.Length;b++)if(bankRects[b].width>0&&slot.Overlaps(bankRects[b]))all=false;
   }
  }
  Assert("bank-grid-pages",all&&pageCount>1);stashPage=0;
  mouse=ItemRect(g.Find(8)).center;alertUntil=0;
  if(show)yield return Shot(501);
  Interact(ItemRect(g.Find(7)).center,false,true,false,false);
  if(show)yield return Shot(502);
  if(show){
   r.active=new Raid.Cache(140,true,11,8){opened=true};
   Interact(WorldRect(1).center,false,true,false,false);
   yield return Shot(503);
   Interact(WorldRect(1).center,true,false,false,false);Interact(EquipRect(Z.Back).center,false,false,false,false);yield return Shot(504);
  }
  ResetRun();OpenBag(true);g=r.gear;
  r.stash[8]=1;r.total=B.Book[8].price;ArrangeStash();
  Drag(bankRects[8].center,EquipRect(Z.Back).center);
  Assert("stash-drag",g.Worn(Z.Back)==8&&r.stash[8]==0&&r.total==0);
  Assert("no-double-withdraw",!r.Withdraw(8)&&g.Count(8)==1);
  Assert("no-starter-deposit",!r.ReturnToCamp(g.Find(7)));
  Assert("unequip-then-return",g.Toggle(g.Find(7))&&r.ReturnToCamp(g.Find(8))&&r.total==560);
  r.x=307;Assert("no-field-bank",!r.Withdraw(8));
  ResetRun();g=r.gear;r.hp=35;
  Assert("med-start",r.Use(g.Find(14)));Step(130);r.Tick(.016f,new Raid.Keys{dir=1});
  Assert("med-interrupt",g.Count(14)==1&&r.hp==35&&r.usingItem==null);
  r.Use(g.Find(14));Step(320);Assert("med-complete",g.Count(14)==0&&r.hp==85);
  r.energy=20;Assert("canteen",r.Use(g.Find(13))&&r.energy==65&&g.Count(13)==0);
  r.Leave(g.Find(15));r.Tick(.016f,new Raid.Keys{search=true});r.Pick(0);Step(40);
  Assert("issued-no-laundering",g.Find(15)?.issued==true&&g.Value==0);
  ResetRun();g=r.gear;g.Add(8);r.Leave(g.Find(8));
  r.Tick(.016f,new Raid.Keys{search=true});r.Pick(0);Step(85);
  Assert("drop-recover",g.Count(8)==1&&r.active==null&&r.cash==560);
  string prefix="qa.grid."+System.Guid.NewGuid().ToString("N")+".";
  var first=new Raid(0);first.Load(true,prefix);first.gear.Add(8);first.gear.Toggle(first.gear.Find(8));first.x=55;
  for(int i=0;i<210;i++)first.Tick(.016f,new Raid.Keys());
  var second=new Raid(0);second.Load(true,prefix);
  Assert("successful-bank-reload",first.won&&second.stash[8]==1&&second.total==560);
  second.Withdraw(8);second.hp=.001f;second.bleed=true;second.Tick(.016f,new Raid.Keys());
  var third=new Raid(0);third.Load(true,prefix);
  Assert("carried-loss-reload",second.lost==560&&third.stash[8]==0&&third.total==0);
  Raid.EraseTest(prefix);
  bool safe=true;var rng=new System.Random(1919);int ops=0;
  for(int loop=0;loop<20;loop++){
   var test=new B();
   for(int j=0;j<180;j++){
    var item=test.items[rng.Next(test.items.Count)];int v=test.Value,count=test.items.Sum(t=>t.qty);
    bool ok;string snap=Snap(test);
    switch(rng.Next(5)){
     case 0:ok=test.Sort();break;
     case 1:ok=test.Toggle(item);break;
     case 2:ok=test.Add(rng.Next(B.Book.Length));break;
     default:ok=test.Move(item,(Z)rng.Next(5),rng.Next(5),rng.Next(4),rng.Next(2)>0);break;
    }
    ops++;
    if(!test.Valid()||(!ok&&snap!=Snap(test))||(test.items.Sum(t=>t.qty)==count&&test.Value!=v))safe=false;
   }
  }
  Assert("random-grid-"+ops,safe);ResetRun();
  Assert("inventory-I",defaults[13]==KeyCode.I);
  foreach(float scale in new[]{.8f,.9f,1f}){
   V point=new V(1048,257),mid=new V(640,360);
   Assert("scaled-pointer-"+scale,V.Distance(ScalePointer(mid+(point-mid)*scale,scale),point)<.01f);
  }
  r.hunted=true;g=r.gear;var corpse=new Raid.Cache(r.x,true,1,8);
  r.caches.Add(corpse);mouse=new V(r.x-r.cam,Ground-10);
  Assert("click-corpse",PointedCache()==corpse);
  r.Tick(.016f,new Raid.Keys{search=true,target=corpse});OpenBag(true);Step(36);
  Assert("hidden-loot",!IsLoot&&!r.Pick(0)&&r.left>0);
  if(show)yield return Shot(521);
  Step(75);Assert("reveal",IsLoot);
  V at=WorldRect(1).center;
  Interact(at,true,false,false,false);Interact(at,false,false,true,false);
  Assert("single-click-receive",g.Count(8)==1&&corpse.items[1]<0);
  var pack=g.Find(8);Interact(ItemRect(pack).center,false,true,false,false);
  Assert("pack-window",Inside!=null&&Inside.Width(Z.Pack)==5);
  var inner=Inside;
  V dest=InnerGrid.position+V.one*(Unit/2f);
  Interact(WorldRect(0).position+new V(15,15),true,false,false,false);
  Interact(dest,false,true,false,false);Interact(dest,false,false,true,false);
  Assert("rotate-source-inner",inner.Find(1)?.H==2&&corpse.Empty&&g.Value==740);
  Assert("protect-contents",!g.Toggle(pack)&&!r.Leave(pack)&&!r.ReturnToCamp(pack));
  Assert("no-loop",!g.Shift(pack,inner,Z.Pack,2,0,false,false));
  var drop=SourceGrid.position+new V(99,33);
  Drag(dest,drop);
  Assert("deposit-inner",inner.Find(1)==null&&corpse.items[0]==1&&corpse.turned[0]);
  Drag(ItemRect(g.Find(15)).center,drop);
  Assert("corpse-exchange",g.Count(15)==0&&corpse.items[0]==15&&g.Count(1)==1);
  Drag(ItemRect(g.Find(1)).position+new V(8,8),drop);
  Assert("corpse-exchange-back",g.Count(15)==1&&corpse.items[0]==1&&g.Count(1)==0);
  Drag(ItemRect(g.Find(15)).center,SourceGrid.position+new V(33,33));
  Assert("corpse-issued",corpse.Stored&&corpse.free[1]&&g.Count(15)==0);
  OpenBag(false);r.Tick(.016f,new Raid.Keys{search=true,target=corpse});OpenBag(true);
  Assert("corpse-revisit",IsLoot&&corpse.items[0]==1);
  Interact(ItemRect(pack).center,false,true,false,false);
  Drag(WorldRect(0).position+new V(15,15),dest);Step(55);
  Drag(ItemRect(g.Find(13)).position+new V(25,25),dest+new V(1,0)*Unit);
  Assert("inner-storage",inner.Count(13)==1&&inner.Count(1)==1);
  corpse.Put(9,2,0,false,false,true);corpse.Put(5,1,0,false,false,true);
  mouse=WorldRect(0).center;
  if(show)yield return Shot(522);
  r.Pick(1);Step(45);
  Assert("restore-issued",g.Find(15)?.issued==true);
  Assert("corpse-marker-cleared",!corpse.Stored&&corpse.Status=="확인 완료");
  OpenBag(false);r.x=55;Step(210);
  Assert("bank-inner-only",r.won&&r.total==740&&r.stash[1]==1&&r.stash[8]==1&&r.stash[9]==0);
  ResetRun();g=r.gear;g.Add(8);g.Interior(g.Find(8)).Add(1);
  r.hp=.001f;r.bleed=true;Step(1);
  Assert("loss-inner",r.lost==740&&r.total==0&&g.items.Count==0);
  ResetRun();
  if(show){
   paused=true;BeginDisplay();yield return Shot(523);
   if(System.Array.IndexOf(System.Environment.GetCommandLineArgs(),"-testDisplay")>=0){
    var initial=sizes[resolution];bool originalFull=fullscreen;
    resolution=sizes.IndexOf(new Vector2Int(960,540));fullscreen=true;percent=90;
    mouse=VideoButton(1).center;ScreenInput(true);
    yield return new WaitForSecondsRealtime(1);
    Assert("display-full",Screen.fullScreen&&Screen.width==960&&Screen.height==540&&Mathf.Approximately(uiScale,.9f));
    BeginDisplay();if(!sizes.Contains(initial))sizes.Add(initial);resolution=sizes.IndexOf(initial);fullscreen=originalFull;percent=100;
    ScreenInput(true);yield return new WaitForSecondsRealtime(1);
    var actual=Fitted(initial,originalFull);
    Assert("display-back",Screen.fullScreen==originalFull&&Screen.width==actual.x&&Screen.height==actual.y&&uiScale==1);
    Debug.Log($"WINDOW work={Screen.mainWindowDisplayInfo.workArea} pos={Screen.mainWindowPosition} size={Screen.width}x{Screen.height}");
   }
   displayMenu=paused=false;
   for(int n=0;n<4;n++){
    for(int t=0;t<10;t++)r.Tick(.016f,new Raid.Keys{dir=1});
    yield return Shot(524+n);
   }
   ResetRun();
  }
 }
}
