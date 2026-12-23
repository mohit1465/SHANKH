using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
[InitializeOnLoad]
static class FirstSurvey{
 static FirstSurvey(){EditorApplication.delayCall+=Prepare;}
 [MenuItem("Frontier/Prepare initial terrain")]
 static void Prepare(){
  if(EditorApplication.isPlayingOrWillChangePlaymode||EditorApplication.isCompiling||System.IO.File.Exists("Assets/Range/NCR.asset"))return;
  const string path="Assets/Scenes/Frontier.unity";
  var previous=SceneManager.GetActiveScene();
  var scene=SceneManager.GetSceneByPath(path);
  bool additive=!scene.isLoaded;
  if(additive)scene=EditorSceneManager.OpenScene(path,OpenSceneMode.Additive);
  if(scene.isDirty||!SceneManager.SetActiveScene(scene))return;
  try{
   foreach(var go in scene.GetRootGameObjects()){
    var f=go.GetComponent<Frontier>();
    if(!f||f.land)continue;
    TerrainData terrain=null;
    f.Build(asset=>{
     if(asset is TerrainData td){terrain=td;AssetDatabase.CreateAsset(td,"Assets/Range/NCR.asset");}
     else if(asset is TerrainLayer)AssetDatabase.CreateAsset(asset,"Assets/Range/"+asset.name+".terrainlayer");else AssetDatabase.AddObjectToAsset(asset,terrain);
    });
    EditorUtility.SetDirty(terrain);AssetDatabase.SaveAssetIfDirty(terrain);
    EditorUtility.SetDirty(f);EditorSceneManager.MarkSceneDirty(scene);
    if(EditorSceneManager.SaveScene(scene))Debug.Log("Frontier survey saved");
   }
  }finally{
   if(additive){SceneManager.SetActiveScene(previous);EditorSceneManager.CloseScene(scene,true);}
  }
 }
}

