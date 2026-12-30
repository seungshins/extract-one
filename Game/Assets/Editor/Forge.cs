using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEditor.Build.Reporting;
public class Forge {
 public static void Mac()=>Compile(true);
 public static void Build()=>Compile(false);
 static void Compile(bool mac){
  PlayerSettings.bundleVersion="0.12.11";
  if(mac){
   PlayerSettings.SetApplicationIdentifier(UnityEditor.Build.NamedBuildTarget.Standalone,"com.extractone.floodline");
   EditorUserBuildSettings.SetPlatformSettings("OSXUniversal","Architecture","x64arm64");
  }
  var path="Assets/Floodline.unity";
  var scene=EditorSceneManager.NewScene(NewSceneSetup.EmptyScene);
  new GameObject("Floodline",typeof(Floodline),typeof(AudioListener));
  EditorSceneManager.SaveScene(scene,path);
  EditorBuildSettings.scenes=new[]{new EditorBuildSettingsScene(path,true)};
  PlayerSettings.companyName="Extract One";PlayerSettings.productName="Floodline";
  PlayerSettings.fullScreenMode=FullScreenMode.FullScreenWindow;
  PlayerSettings.defaultScreenWidth=1920;PlayerSettings.defaultScreenHeight=1080;
  var result=BuildPipeline.BuildPlayer(new[]{path},mac?"../Mac-v12p11/Floodline.app":"../Build-v12p11/ExtractOne.exe",mac?BuildTarget.StandaloneOSX:BuildTarget.StandaloneWindows64,BuildOptions.None);
  if(result.summary.result!=BuildResult.Succeeded)throw new System.Exception("build failed");
 }
}
