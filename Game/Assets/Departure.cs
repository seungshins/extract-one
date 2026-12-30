using UnityEngine;
public partial class Floodline{
 bool askLeave,quitAfter;
 Rect KeepRun=>new Rect(426,403,195,46);
 Rect LeaveRun=>new Rect(659,403,195,46);
 void OnApplicationQuit(){if(!qa&&home)r?.SaveHome();}
 void OnApplicationFocus(bool focus){if(!qa&&!focus&&home)r?.SaveHome();}
 bool HasRisk=>!home&&!results&&(r.cash>0||r.inspected);
 void RequestExit(bool quit){
  if(home)r.SaveHome();
  if(HasRisk){askLeave=true;quitAfter=quit;return;}
  if(quit)Application.Quit();else ResetRun();
 }
 void ResolveExit(bool commit){
  askLeave=false;
  if(commit){if(quitAfter)Application.Quit();else ResetRun();}
 }
 void ExitPrompt(){
  Fill(new Rect(0,0,1280,720),new Color(.015f,.02f,.018f,.72f));
  Frame(378,221,524,271);
  Text(378,255,524,quitAfter?"출격을 포기하고 종료할까요?":"출격을 포기하고 다시 시작할까요?",24,paper);
  Text(378,315,524,"미반출 물품   $ "+r.cash.ToString("N0"),18,gold);
  Text(378,349,524,r.inspected?"현장 조사 기록도 사라집니다.":"창고와 발전기 납품 기록은 유지됩니다.",15,silver);
  ButtonSkin(KeepRun,"취소");ButtonSkin(LeaveRun,quitAfter?"포기 후 종료":"포기 후 재시작");
 }
}
