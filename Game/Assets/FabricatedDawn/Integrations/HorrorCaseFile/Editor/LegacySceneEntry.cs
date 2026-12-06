using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace FabricatedDawn.CaseFile.Editor
{
    // Old scene GUIDs remain available for regression, but normal Play uses the current game.
    [InitializeOnLoad]
    public static class LegacySceneEntry
    {
        const string RestoreFlag="FabricatedDawn.LegacyEntry.Restore";
        const string PreviousStart="FabricatedDawn.LegacyEntry.Previous";
        static LegacySceneEntry() { EditorApplication.playModeStateChanged+=OnPlay; }

        static void OnPlay(PlayModeStateChange state)
        {
            if(state==PlayModeStateChange.EnteredPlayMode||state==PlayModeStateChange.EnteredEditMode) {
                if(!SessionState.GetBool(RestoreFlag,false))return;
                string previous=SessionState.GetString(PreviousStart,"");
                EditorSceneManager.playModeStartScene=string.IsNullOrEmpty(previous)?null:AssetDatabase.LoadAssetAtPath<SceneAsset>(previous);
                SessionState.SetBool(RestoreFlag,false);
                return;
            }
            if(state!=PlayModeStateChange.ExitingEditMode||SessionState.GetBool("FabricatedDawn.RushUiTour",false))return;
            var existing=EditorSceneManager.playModeStartScene;
            string existingPath=AssetDatabase.GetAssetPath(existing);
            if(existing!=null&&Target(existingPath)==null)return;
            string source=existing!=null?existingPath:SceneManager.GetActiveScene().path;
            string destination=Target(source);
            if(destination==null)return;
            var target=AssetDatabase.LoadAssetAtPath<SceneAsset>(destination);
            if(target==null)return;
            SessionState.SetString(PreviousStart,existingPath);
            SessionState.SetBool(RestoreFlag,true);
            EditorSceneManager.playModeStartScene=target;
            Debug.Log("LEGACY_SCENE_REDIRECT: "+source+" → "+destination);
        }

        static string Target(string path)
        {
            const string old=CampaignSetup.LegacyScenes+"/";
            switch(path) {
                case old+"ChapterOne.unity":return CampaignSetup.Root+"/Chapter01/Chapter01.unity";
                case old+"RushDemo.unity":
                case old+"StoryDemo.unity":return CampaignSetup.OpeningScene;
                default:return null;
            }
        }
    }
}
