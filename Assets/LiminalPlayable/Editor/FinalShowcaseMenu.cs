using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;
public static class FinalShowcaseMenu
{
    [MenuItem("Tools/Final Showcase/01 - Start Industrial Ground")]
    public static void One(){Launch(1);}
    [MenuItem("Tools/Final Showcase/02 - Start Living Concrete")]
    public static void Two(){Launch(2);}
    [MenuItem("Tools/Final Showcase/03 - Start Film Archive")]
    public static void Three(){Launch(3);}
    [MenuItem("Tools/Final Showcase/04 - Start Common Ground")]
    public static void Four(){Launch(4);}
    [MenuItem("Tools/Final Showcase/Test Controller Speaker (Play Mode)")]
    public static void SpeakerTest(){var output=Object.FindFirstObjectByType<LiminalDualSenseSpeaker>();if(output)output.TestTone();else Debug.Log("Start a scene first, then test the controller speaker.");}
    static void Launch(int chapter)
    {
        if(EditorApplication.isPlaying)
        {
            var c=Object.FindFirstObjectByType<LiminalMechanismController>();
            if(!c){Debug.LogWarning("Stop Play first, then use the Final Showcase menu.");return;}
            if(chapter==1)c.Restart();
            else if(chapter==2){c.journey.ResetJourney();c.chapterTwo.ResetChapter();c.EnterSecondSidePreview();}
            else c.journey.BeginChapter(chapter);
        }
        else
        {
            if(!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo())return;
            string[] names={"SceneOne_Playable","SceneTwo_LivingConcrete","SceneThree_UnclassifiedArchive","SceneFour_CommonGround"};
            EditorSceneManager.OpenScene("Assets/LiminalPlayable/Scenes/"+names[chapter-1]+".unity");EditorApplication.isPlaying=true;
        }
        EditorApplication.ExecuteMenuItem("Window/General/Game");
    }
}
