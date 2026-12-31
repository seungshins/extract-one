using UnityEngine;
using static UnityEngine.Mathf;
using K=UnityEngine.KeyCode;
public partial class Floodline {
 readonly K[] defaults={K.A,K.D,K.LeftShift,K.S,K.Mouse0,K.J,K.K,K.LeftControl,K.Space,K.H,K.F,K.Alpha1,K.Alpha2,K.I,K.G,K.M,K.R,K.P,K.Q,K.E,K.Mouse1,K.W};
 readonly string[] actions={"왼쪽 이동","오른쪽 이동","달리기","웅크리기 · 은폐","공격","공격 보조","방어 · 패링","방어 보조","회피","지혈","조사 · 닫기","첫 물품 획득","둘째 물품 획득","가방 · 창고","가방 회전 / 야외 연막","음소거","재시작 / 야외 장전","일시 정지","왼쪽으로 회전","오른쪽으로 회전","패링·회피 / 야외 조준","야외 위로 이동"};
 readonly K[] allowed=(K[])System.Enum.GetValues(typeof(K));
 K[] keys;int edit=-1;Vector2 mouse;
 static void WeaponDefense(ref Raid.Keys input,int weapon,bool held,bool pressed){
  if(weapon==12){input.evade|=pressed;return;}
  input.block|=held;input.press|=pressed;
 }
 bool Down(int i)=>Input.GetKeyDown(keys[i]);
 bool Held(int i)=>Input.GetKey(keys[i]);
 string Key(int i){
  K k=keys[i];string s=k.ToString();
  if(k==K.Mouse0)return "좌클릭";if(k==K.Mouse1)return "우클릭";
  if(k==K.Mouse2)return "휠 클릭";if(k==K.LeftShift)return "Shift";
  if(s.StartsWith("Alpha"))return s.Substring(5);
  return s.Replace("Left","L ").Replace("Right","R ").Replace("Control","Ctrl");
 }
 string ControlPrefix=>qa?"test.controls.":"control";
 void LoadBindings(){
  keys=(K[])defaults.Clone();
  for(int i=0;i<keys.Length;i++)keys[i]=(K)PlayerPrefs.GetInt(ControlPrefix+i,(int)keys[i]);
  if(!PlayerPrefs.HasKey(ControlPrefix+20)){
   if(keys[6]==K.Mouse1&&keys[7]==K.Space&&keys[8]==K.K){
    keys[6]=K.K;keys[7]=K.LeftControl;keys[8]=K.Space;
   }
   if(keys[7]==K.LeftControl&&System.Array.LastIndexOf(keys,K.LeftControl)!=System.Array.IndexOf(keys,K.LeftControl)){
    foreach(K candidate in allowed)if(candidate>=K.A&&candidate<=K.Z&&System.Array.IndexOf(keys,candidate)<0){
     keys[7]=candidate;break;
    }
   }
  }
  for(int i=0;i<keys.Length;i++)if(System.Array.IndexOf(keys,keys[i])<i){
   foreach(K fallback in new[]{K.LeftAlt,K.Z,K.C,K.V,K.B,K.N,K.T,K.Y,K.U,K.O,K.L,K.X,K.F1,K.F2,K.F3,K.F4,K.F5,K.F6,K.F7,K.F8,K.F9,K.F10})
    if(System.Array.IndexOf(keys,fallback)<0){keys[i]=fallback;break;}
  }
  if(!qa&&!PlayerPrefs.HasKey("inventory.migrated")){
   if(keys[13]==K.Tab&&System.Array.IndexOf(keys,K.I)<0)keys[13]=K.I;
   PlayerPrefs.SetInt("inventory.migrated",1);SaveBindings();
  }
 }
 void SaveBindings(){

  for(int i=0;i<keys.Length;i++)PlayerPrefs.SetInt(ControlPrefix+i,(int)keys[i]);PlayerPrefs.Save();
 }
 void Bind(int i,K k){
  int other=System.Array.IndexOf(keys,k);if(other>=0)keys[other]=keys[i];
  keys[i]=k;edit=-1;SaveBindings();
 }
 Rect Row(int i){
  int line=i==21?10:i==20?9:i==9?10:i%10;
  return new Rect(255+(i==21||i>=10&&i<20?394:0),151+line*37,372,37);
 }
 bool CombatKey(int i)=>keys[i]<K.Mouse0&&Down(i);
 Rect Gear=>new Rect(1208,23,48,48);
 Rect Bag=>new Rect(1057,18,147,62);
 Rect Button(int i)=>new Rect(258+i*268,602,236,48);
 static Vector2 CursorInField(Vector2 px,float w,float h){
  float ratio=Min(w/1280f,h/720f);return new Vector2((px.x-w*.5f)/ratio+640,(h*.5f-px.y)/ratio+360);
 }
 void DismissInventory()=>OpenBag(false);
 bool MenuInput(){

  mouse=CursorInField(Input.mousePosition,Screen.width,Screen.height);
  mouse=ScalePointer(mouse,uiScale);
  bool click=Input.GetMouseButtonDown(0);
  if(inventory&&!paused&&modGun>=0){
   if(Input.GetKeyDown(K.Escape)||Down(13)||Down(17)||click&&(ModClose.Contains(mouse)||CloseRect.Contains(mouse)))modGun=-1;
   else ModInput(click,Input.GetMouseButtonUp(0));
   // Consume modal clicks but let the normal field inventory tick advance combat and recovery.
   return home;
  }
  if(pendingGun>=0){
   if(!inventory||paused||dragging||click||Input.GetMouseButtonDown(1)||Input.GetKeyDown(K.Escape))pendingGun=-1;
   else if(Time.unscaledTime>=pendingUntil&&!Input.GetMouseButton(0)){
    OpenMod(pendingGun,pendingItem);pendingGun=-1;return true;
   }
  }
  if(benchOpen&&inventory&&!paused){
   if(Input.GetKeyDown(K.Escape)||Down(13)||Down(17)||click&&CloseRect.Contains(mouse))benchOpen=false;
   else if(click)BenchClick();
   else if(mouse.x>500&&Input.mouseScrollDelta.y!=0)shelfRow+=Input.mouseScrollDelta.y<0?1:-1;
   return true;
  }
  if(wiping){ResetInput(click,Input.GetKeyDown(K.Escape));return true;}
  if(askLeave){
   if(Input.GetKeyDown(K.Escape)||click&&KeepRun.Contains(mouse))ResolveExit(false);
   else if(click&&LeaveRun.Contains(mouse))ResolveExit(true);
   return true;
  }
  if(paused&&click&&(KeyTab.Contains(mouse)||DisplayTab.Contains(mouse)||ResetTab.Contains(mouse))){
   edit=-1;
   if(DisplayTab.Contains(mouse)){resetPage=false;if(!displayMenu)BeginDisplay();}
   else{if(displayMenu)CancelDisplay();resetPage=ResetTab.Contains(mouse);}
   return true;
  }
  if(paused&&resetPage){
   if(Input.GetKeyDown(K.Escape)||Down(17)||click&&ResetBack.Contains(mouse))resetPage=false;
   else if(click&&ResetAction.Contains(mouse))wiping=true;
   return true;
  }
  if(paused&&displayMenu){ScreenInput(click);return true;}
  if(edit>=0){
   if(Input.GetKeyDown(K.Escape)){edit=-1;return true;}
   foreach(K k in allowed)if(k>K.None&&k<=K.Mouse6&&Input.GetKeyDown(k)){Bind(edit,k);break;}
   return true;
  }
  if(Input.GetKeyDown(K.Escape)||Down(17)){
   if(splitMax>0){Unselect();return true;}
   if(inventory&&!paused){if(Inside!=null){innerBag=null;Unselect();return true;}DismissInventory();return true;}
   paused=!paused;return true;
  }
  if(paused){
   if(click){

    for(int i=0;i<keys.Length;i++)if(Row(i).Contains(mouse))edit=i;
    if(Button(0).Contains(mouse)){keys=(K[])defaults.Clone();SaveBindings();}
    if(Button(1).Contains(mouse))paused=false;
    if(Button(2).Contains(mouse))RequestExit(true);
   }
   return true;
  }
  if(!r.outdoor&&!inventory&&click&&Gear.Contains(home?CursorInField(Input.mousePosition,Screen.width,Screen.height):mouse)){paused=true;return true;}
  if(!inventory&&!r.outdoor&&Down(16)){RequestExit(false);return true;}
  if(Down(15)){muted=!muted;ApplyMaster();}
  if(Down(13)||!home&&!r.outdoor&&!inventory&&click&&Bag.Contains(mouse)){OpenBag(!inventory);return true;}
  // Mouse gestures belong to the grid. Keyboard combat cancels a search in the same tick.
  if(inventory&&!results&&!depot&&(r.outdoor&&(Down(21)||Down(3))||Down(0)||Down(1)||CombatKey(5)||CombatKey(6)||CombatKey(7)||CombatKey(8)||CombatKey(20))){
   OpenBag(false);return false;
  }
  if(inventory&&IsLoot){if(Down(11))r.Pick(0);else if(Down(12))r.Pick(1);}
  if(inventory){if(Down(10)&&r.active!=null){r.Cancel();OpenBag(false);return true;}BagInput();if(!inventory)return true;}
  return false;
 }
}
