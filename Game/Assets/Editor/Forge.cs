using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEditor.Build.Reporting;
public class Forge {
 public static void Build(){
  var path="Assets/Floodline.unity";
  var scene=EditorSceneManager.NewScene(NewSceneSetup.EmptyScene);
  new GameObject("Floodline",typeof(Floodline),typeof(AudioListener));
  EditorSceneManager.SaveScene(scene,path);
  EditorBuildSettings.scenes=new[]{new EditorBuildSettingsScene(path,true)};
  PlayerSettings.companyName="Extract One";PlayerSettings.productName="Floodline";
  PlayerSettings.fullScreenMode=FullScreenMode.Windowed;
  PlayerSettings.defaultScreenWidth=1280;PlayerSettings.defaultScreenHeight=720;
  var result=BuildPipeline.BuildPlayer(new[]{path},"../Build-v06/ExtractOne.exe",BuildTarget.StandaloneWindows64,BuildOptions.None);
  if(result.summary.result!=BuildResult.Succeeded)throw new System.Exception("build failed");
 }
}
