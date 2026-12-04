using System;
using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

public static class LiminalPlayableEditor
{
    public const string ScenePath="Assets/LiminalPlayable/Scenes/SceneOne_Playable.unity";
    const string Root="Assets/LiminalPlayable";
    [InitializeOnLoadMethod]
    static void QueueFirstPreview()
    {
        if(Application.isBatchMode)return;
        EditorApplication.delayCall+=()=>
        {
            if(EditorApplication.isPlayingOrWillChangePlaymode||File.Exists(Root+"/PreviewBuilt.txt"))return;
            if(EditorApplication.isCompiling||EditorApplication.isUpdating){QueueFirstPreview();return;}
            try{BuildPreview();}catch(Exception e){Debug.LogWarning("Liminal preview will be available after assets finish importing. Tools > Liminal Playable > Rebuild Preview Scene. "+e.Message);}
        };
    }
    public static void PrepareImports()
    {
        foreach(string name in new[]{"Environment","GeometricPlayer"})
        {
            string path=Root+"/Resources/LiminalPlayable/"+name+".fbx";
            var importer=AssetImporter.GetAtPath(path)as ModelImporter;
            if(!importer)throw new Exception("FBX not imported: "+path);
            bool body=name=="GeometricPlayer";
            bool changed=importer.importAnimation||importer.materialImportMode!=ModelImporterMaterialImportMode.None||!importer.isReadable||!importer.importBlendShapes;
            importer.importAnimation=false;importer.materialImportMode=ModelImporterMaterialImportMode.None;importer.isReadable=true;importer.importBlendShapes=true;
            if(changed)importer.SaveAndReimport();
        }
        string normal=Root+"/Resources/LiminalPlayable/ConcreteNormal.png";
        var texture=AssetImporter.GetAtPath(normal)as TextureImporter;
        if(texture&&texture.textureType!=TextureImporterType.NormalMap){texture.textureType=TextureImporterType.NormalMap;texture.sRGBTexture=false;texture.SaveAndReimport();}
    }
    [MenuItem("Tools/Liminal Playable/Rebuild Preview Scene")]
    public static void BuildPreview()
    {
        if(EditorApplication.isPlayingOrWillChangePlaymode)return;
        PrepareImports();
        // Only rebuild our generated scene. Keep the user's current unsaved scene loaded and untouched.
        var previous=SceneManager.GetActiveScene();
        Scene scene=EditorSceneManager.NewScene(NewSceneSetup.EmptyScene,NewSceneMode.Additive);
        SceneManager.SetActiveScene(scene);
        try
        {
            var root=new GameObject("LIMINAL_PLAYABLE__PRESS_PLAY");root.AddComponent<LiminalPlayableBootstrap>().Build();
            if(!EditorSceneManager.SaveScene(scene,ScenePath))throw new Exception("Could not save generated playable scene.");
            File.WriteAllText(Root+"/PreviewBuilt.txt","Scene generated from Blender assets. Open SceneOne_Playable.unity and press Play. Existing scenes were not modified.");
        }
        finally
        {
            EditorSceneManager.CloseScene(scene,true);
            if(previous.IsValid()&&previous.isLoaded)SceneManager.SetActiveScene(previous);
        }
        AssetDatabase.Refresh();
        Selection.activeObject=AssetDatabase.LoadAssetAtPath<SceneAsset>(ScenePath);
        EditorGUIUtility.PingObject(Selection.activeObject);
        Debug.Log("Playable scene ready: "+ScenePath+". Double-click it and press Play.");
    }
}
