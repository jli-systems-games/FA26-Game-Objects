using System;
using System.IO;
using UnityEditor;
using UnityEditor.Build;
using UnityEditor.Build.Reporting;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.Video;

public class MuseumWebBuild : IProcessSceneWithReport, IPostprocessBuildWithReport
{
    public const string Work="C:/Users/isabe/Documents/Codex/2026-11-18/unity-midterm-improvements/work/";
    public int callbackOrder=>100;
    public void OnProcessScene(Scene scene,BuildReport report)
    {
        if(report==null || report.summary.platform!=BuildTarget.WebGL)return;
        foreach(var root in scene.GetRootGameObjects())foreach(var piano in root.GetComponentsInChildren<MuseumPiano>(true)){
            string[] files={"Rachmaninoff_I.mp4","Rachmaninoff_II.mp4","Mahler_Adagietto.mp4"};
            for(int i=0;i<piano.recordings.Length && i<files.Length;i++){
                piano.recordings[i].webVideoFile=files[i];piano.recordings[i].video=null;
                piano.recordings[i].startSeconds=0;piano.recordings[i].endSeconds=0;
            }
            piano.GetComponent<VideoPlayer>().clip=null;
        }
    }
    public void OnPostprocessBuild(BuildReport report)
    {
        if(report.summary.platform!=BuildTarget.WebGL)return;
        string destination=Path.Combine(report.summary.outputPath,"StreamingAssets/MuseumVideo");Directory.CreateDirectory(destination);
        foreach(var file in Directory.GetFiles(Work+"webvideo","*.mp4"))File.Copy(file,Path.Combine(destination,Path.GetFileName(file)),true);
        File.Copy(Path.Combine(Application.dataPath,"Editor/MuseumBuildTools/MuseumWebPage.html"),Path.Combine(report.summary.outputPath,"index.html"),true);
    }
    public static void Build()
    {
        if(EditorApplication.isPlaying)throw new InvalidOperationException("Exit Play Mode first.");
        foreach(var name in new[]{"Rachmaninoff_I.mp4","Rachmaninoff_II.mp4","Mahler_Adagietto.mp4"})if(!File.Exists(Work+"webvideo/"+name))throw new FileNotFoundException("Web video not prepared: "+name);
        PlayerSettings.WebGL.compressionFormat=WebGLCompressionFormat.Gzip;
        PlayerSettings.WebGL.decompressionFallback=true;
        PlayerSettings.WebGL.template="APPLICATION:Minimal";
        PlayerSettings.SplashScreen.show=false;
        PlayerSettings.stripEngineCode=true;
        PlayerSettings.SetManagedStrippingLevel(NamedBuildTarget.WebGL,ManagedStrippingLevel.Medium);
        AssetDatabase.SaveAssets();
        var report=BuildPipeline.BuildPlayer(new BuildPlayerOptions{scenes=new[]{"Assets/Scenes/MidtermMuseum.unity"},target=BuildTarget.WebGL,locationPathName=Work+"WebBuild",options=BuildOptions.None});
        File.WriteAllText(Work+"web-build-result.txt",report.summary.result+"\nBytes="+report.summary.totalSize+"\nErrors="+report.summary.totalErrors+"\nDuration="+report.summary.totalTime);
        if(report.summary.result!=BuildResult.Succeeded)throw new Exception("Web build failed. Read Editor.log.");
    }
}
