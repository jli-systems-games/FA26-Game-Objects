using System;
using System.IO;
using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine.SceneManagement;

public static class SceneOneValidation
{
    const string Folder="Assets/SceneOne_Industrial";
    [MenuItem("Tools/Scene One/Validate New Scene")]
    public static void Validate()
    {
        if(EditorApplication.isPlayingOrWillChangePlaymode) { Debug.LogWarning("Stop Play Mode before validating.");return; }
        var previous=SceneManager.GetActiveScene();
        string path=Folder+"/Scenes/SceneOne_Awakening.unity";
        Scene target=SceneManager.GetSceneByPath(path);bool opened=!target.isLoaded;
        if(opened)target=EditorSceneManager.OpenScene(path,OpenSceneMode.Additive);
        try {
            SceneOneAwakening a=null;int missing=0,renderers=0;
            foreach(var root in target.GetRootGameObjects()) {
                if(a==null)a=root.GetComponentInChildren<SceneOneAwakening>(true);
                foreach(var t in root.GetComponentsInChildren<Transform>(true))missing+=GameObjectUtility.GetMonoBehavioursWithMissingScriptCount(t.gameObject);
                renderers+=root.GetComponentsInChildren<MeshRenderer>(true).Length;
            }
            if(missing!=0)throw new Exception("Missing scripts: "+missing);
            if(a==null||!a.player||!a.visual||!a.character||!a.sceneCamera||!a.organicMotion||!a.bodyMaterial||!a.exitMarker)throw new Exception("Incomplete scene references");
            if(a.tethers.Length!=7||a.anchors.Length!=7)throw new Exception("Tether count mismatch");
            foreach(var t in a.tethers)if(!t)throw new Exception("Missing tether");
            foreach(var t in a.anchors)if(!t)throw new Exception("Missing anchor");
            var shader=a.bodyMaterial.shader;
            if(!shader||shader.name!="SceneOne/ConcreteToChromatic")throw new Exception("Missing awakening shader");
            var messages=ShaderUtil.GetShaderMessages(shader);
            foreach(var message in messages)if(message.severity==UnityEditor.Rendering.ShaderCompilerMessageSeverity.Error)throw new Exception(message.message);
            string report="PASS — Unity "+Application.unityVersion+" imported the scene; no missing scripts; camera, controller, material and seven tether references resolved; "+renderers+" MeshRenderers. Shader compiler errors: 0. Play Mode/Web build not exercised by this check.";
            File.WriteAllText(Folder+"/UnityImportValidation.txt",report);
            Debug.Log(report);
        }
        finally {if(opened)EditorSceneManager.CloseScene(target,true);if(previous.IsValid()&&previous.isLoaded)SceneManager.SetActiveScene(previous);}
    }
}
