using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEditor.Build.Reporting;
using UnityEngine;
using System.IO;
public static class BuildAndroid {
  [MenuItem("Better Me/Create playable scene")]
  public static void CreateScene(){
    Directory.CreateDirectory("Assets/Scenes");
    var scene=EditorSceneManager.NewScene(NewSceneSetup.EmptyScene,NewSceneMode.Single);
    var app=new GameObject("Better Me"); app.AddComponent<BetterMeApp>();
    EditorSceneManager.SaveScene(scene,"Assets/Scenes/Main.unity");
    EditorBuildSettings.scenes=new[]{new EditorBuildSettingsScene("Assets/Scenes/Main.unity",true)};
  }
  [MenuItem("Better Me/Build Android APK")]
  public static void Build(){
    CreateScene();PlayerSettings.productName="Better Me";PlayerSettings.companyName="Better Me Studio";
    PlayerSettings.SetApplicationIdentifier(BuildTargetGroup.Android,"com.betterme.wellnessworld");PlayerSettings.defaultInterfaceOrientation=UIOrientation.Portrait;
    PlayerSettings.Android.minSdkVersion=AndroidSdkVersions.AndroidApiLevel26;
    PlayerSettings.Android.targetArchitectures=AndroidArchitecture.ARM64;PlayerSettings.SetScriptingBackend(BuildTargetGroup.Android,ScriptingImplementation.IL2CPP);
    PlayerSettings.insecureHttpOption=InsecureHttpOption.DevelopmentOnly;
    EditorUserBuildSettings.buildAppBundle=false;
    Directory.CreateDirectory("Builds");
    var r=BuildPipeline.BuildPlayer(new[]{"Assets/Scenes/Main.unity"},"Builds/BetterMe.apk",BuildTarget.Android,BuildOptions.Development);
    if(r.summary.result!=BuildResult.Succeeded)throw new System.Exception("Android build failed: "+r.summary.result);
  }
}
