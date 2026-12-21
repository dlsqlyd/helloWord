using UnityEngine;
using UnityEditor;
using System.Linq;
using UnityEngine.AssetGraph;
using UnityEngine.SceneManagement;
using ToastUI = SP.Framework.ToastUI;
[InitializeOnLoad]
static class BeeWordClickCheck {
 const string Key="ClickMusic75317A";
 static BeeWordClickCheck(){
  if(System.Diagnostics.Process.GetCurrentProcess().Id!=75317)return;
  EditorApplication.playModeStateChanged+=state=>{
   if(SessionState.GetInt(Key,0)!=1)return;
   if(state==PlayModeStateChange.EnteredPlayMode) Watch();
   if(state==PlayModeStateChange.ExitingPlayMode)SessionState.SetInt(Key,2);
  };
  EditorApplication.delayCall+=()=>{
   if(SessionState.GetInt(Key,0)!=0 || EditorApplication.isPlayingOrWillChangePlaymode) return;
   SessionState.SetInt(Key,2);
   Debug.Log("ClickMusic BEGIN");
   var graph=AssetDatabase.LoadAssetAtPath<UnityEngine.AssetGraph.DataModel.Version2.ConfigGraph>("Assets/AssetGraph/Flow/Import/Manually/sound_group.asset");
   var result=AssetGraphUtility.ExecuteGraph(graph);
   if(result.IsAnyIssueFound){Debug.LogError("ClickMusic graph failure");return;}
   AssetDatabase.SaveAssets();
   if(SceneManager.sceneCount!=1||SceneManager.GetActiveScene().isDirty||SceneManager.GetActiveScene().path!="Assets/Scenes/launch_scene.unity"){Debug.Log("ClickMusic SKIP");return;}
   SessionState.SetInt(Key,1);
   EditorApplication.EnterPlaymode();
  };
 }
 static void Watch(){
  double start=EditorApplication.timeSinceStartup;
  int clicks=0,peak=0;
  void Check(){
   if(!EditorApplication.isPlaying){EditorApplication.update-=Check;return;}
   double t=EditorApplication.timeSinceStartup-start;
   var toast=Object.FindObjectOfType<ToastUI>();
   if(toast && toast.clickFx && t>2){
    var fx=toast.clickFx;
    if(clicks<2 && t>2+clicks*0.2){
     var point=new Vector2(Screen.width*(clicks==0?0.35f:0.65f),Screen.height*0.6f);
     toast.ShowClickFx(point);
     var screen=RectTransformUtility.WorldToScreenPoint(toast.GetComponent<Canvas>().worldCamera,fx.transform.position);
     Debug.Log("ClickMusic click offset="+Vector2.Distance(screen,point)+" materials="+fx.GetComponentsInChildren<ParticleSystemRenderer>().Count(r=>r.sharedMaterial && r.sharedMaterial.shader.isSupported && r.sharedMaterial.mainTexture));
     clicks++;
    }
    peak=Mathf.Max(peak,fx.GetComponentsInChildren<ParticleSystem>().Sum(p=>p.particleCount));
   }
   if(t<8 && !EditorApplication.isPaused)return;
   EditorApplication.update-=Check;
   var music=Object.FindObjectsOfType<AudioSource>().FirstOrDefault(a=>a.clip && a.clip.name=="bgm_login");
   Debug.Log("ClickMusic END peak="+peak+" music="+(music?$"{music.isPlaying} loop={music.loop} time={music.time} volume={music.volume}":"missing"));
   EditorApplication.ExitPlaymode();
  }
  EditorApplication.update+=Check;
 }
}
