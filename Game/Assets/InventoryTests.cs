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
  string Snap(B g)=>string.Join(";",g.items.Select(a=>$"{a.id}/{a.x}/{a.y}/{a.zone}/{a.turned}/{a.issued}"));
  ResetRun(); OpenBag(true);
  B g=r.gear;
  Assert("starter-capacity",g.Capacity==16&&g.Valid()&&g.Used()==5&&g.Value==0);
  Assert("four-footprints",new[]{0,1,2,8}.Select(a=>B.Book[a].Cells).SequenceEqual(new[]{1,2,3,4}));
  var kit=g.Find(14);
  V cell0=PackRect.position+new V(33,33);
  var before=Snap(g);
  Drag(cell0+new V(66,0),cell0);
  Assert("drag-overlap-rollback",g.Valid()&&Snap(g)==before);
  Drag(cell0+new V(66,0),cell0+new V(66,132));
  Assert("drag-legal",kit.y==2&&kit.x==1);
  before=Snap(g);
  Drag(cell0+new V(66,132),cell0+new V(198,132));
  Assert("drag-boundary",Snap(g)==before);
  Drag(cell0+new V(66,132),cell0+new V(132,0));
  Interact(ItemRect(kit).center,false,true,false,false);
  Assert("select-right-click",selectedItem==kit);
  Interact(mouse,false,false,false,true);
  Assert("rotate",kit.turned&&kit.H==2&&g.Valid());
  before=Snap(g);Drag(EquipRect(Z.Weapon).center,EquipRect(Z.Back).center);
  Assert("slot-mismatch",Snap(g)==before);
  Drag(EquipRect(Z.Back).center,PocketRect.position+new V(12,12));
  Assert("full-pack-locked",g.Capacity==16&&Snap(g)==before);
  var empty=new B(false);empty.Add(7);
  Assert("pack-attach",empty.Capacity==4&&empty.Toggle(empty.Find(7))&&empty.Capacity==16);
  Assert("pack-detach",empty.Toggle(empty.Find(7))&&empty.Capacity==4&&empty.Valid());
  var blocked=new B(false);
  blocked.Add(0);blocked.Add(0);blocked.Move(blocked.items[1],Z.Pocket,1,1);
  Assert("fragmented-no-fit",blocked.Used()==2&&!blocked.CanAdd(1)&&blocked.Valid());
  Assert("auto-pack",blocked.Sort()&&blocked.CanAdd(1));
  ResetRun();g=r.gear;
  while(g.Add(0)){}
  before=Snap(g);
  Assert("full-upgrade-preview",g.Used()==16&&g.Receive(8,false,Z.Back,0,0,false,true)&&Snap(g)==before);
  Assert("full-upgrade",g.Receive(8,false,Z.Back)&&g.Capacity==24&&g.Used()==20&&g.Valid());
  var small=g.Find(7);before=Snap(g);
  Assert("downgrade-rollback",!g.Toggle(small)&&g.Valid()&&Snap(g)==before);
  ResetRun();OpenBag(true);g=r.gear;
  r.active=new Raid.Cache(r.x,false,8,9){opened=true};
  Drag(WorldRect(0).center,EquipRect(Z.Back).center);
  Assert("loot-start-delay",r.left>0&&g.Capacity==16&&r.active.items[0]==8);
  var src=r.active;
  r.Tick(.016f,new Raid.Keys{cancel=true});
  Assert("loot-abort",src.items[0]==8&&g.Worn(Z.Back)==7&&r.active==null);
  r.active=src;Drag(WorldRect(0).center,EquipRect(Z.Back).center);Step(80);
  Assert("loot-wear",r.active.items[0]==-1&&g.Capacity==24&&g.Count(8)==1);
  Drag(WorldRect(1).center,EquipRect(Z.Armor).center);Step(80);
  Assert("armor-stats",r.protection==10&&r.active==null&&g.Valid());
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
    var item=test.items[rng.Next(test.items.Count)];int v=test.Value,count=test.items.Count;
    bool ok;string snap=Snap(test);
    switch(rng.Next(5)){
     case 0:ok=test.Sort();break;
     case 1:ok=test.Toggle(item);break;
     case 2:ok=test.Add(rng.Next(B.Book.Length));break;
     default:ok=test.Move(item,(Z)rng.Next(5),rng.Next(5),rng.Next(4),rng.Next(2)>0);break;
    }
    ops++;
    if(!test.Valid()||(!ok&&snap!=Snap(test))||(test.items.Count==count&&test.Value!=v))safe=false;
   }
  }
  Assert("random-grid-"+ops,safe);ResetRun();
 }
}


