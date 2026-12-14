using System;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace FabricatedDawn.CaseFile.Editor
{
    // Editor-only, local test commands; request file lives in the ignored project Temp folder.
    [InitializeOnLoad]
    public static class SoundEditorBridge
    {
        [Serializable] class Request {public string action,report;}
        [Serializable] class Reply {public string status,message,scene;public bool playing,dirty;public int revision=9;public bool audioMuted;public float listenerVolume;public string room,screen;public bool ambiencePlaying;public float master;public string ritualPhase;public int ritualRound;}
        static double next;
        static string PathName=>Path.Combine(Directory.GetParent(Application.dataPath).FullName,"Temp","fd-sound-request.json");
        static SoundEditorBridge(){EditorApplication.update+=Tick;}
        static void Tick()
        {
            if(EditorApplication.timeSinceStartup<next||EditorApplication.isCompiling||EditorApplication.isUpdating)return;
            next=EditorApplication.timeSinceStartup+.5;
            if(!File.Exists(PathName))return;
            var request=JsonUtility.FromJson<Request>(File.ReadAllText(PathName));File.Delete(PathName);
            var scene=EditorSceneManager.GetActiveScene();
            var property=typeof(EditorUtility).GetProperty("audioMasterMute",System.Reflection.BindingFlags.Public|System.Reflection.BindingFlags.Static);
            var reply=new Reply{status="ok",scene=scene.path,playing=EditorApplication.isPlaying,dirty=scene.isDirty,audioMuted=property!=null&&(bool)property.GetValue(null),listenerVolume=AudioListener.volume};
            var ui=UnityEngine.Object.FindAnyObjectByType<CaseFileAdventureUI>();
            if(ui!=null&&ui.Session!=null){reply.room=ui.Session.CurrentRoom.id;reply.screen=ui.CurrentScreen.ToString();reply.ambiencePlaying=ui.SoundPlayer!=null&&ui.SoundPlayer.AmbienceSource.isPlaying;reply.master=ui.SoundPlayer!=null?ui.SoundPlayer.Master:0;reply.ritualPhase=ui.RitualPhase.ToString();reply.ritualRound=ui.RitualRound;}
            try {
                if(request.action=="chapters56-play")Chapter56PlayVerification.RunAt(Path.GetDirectoryName(request.report));
                else if(request.action=="chapters56-verify"){Chapter56Verification.Verify();CampaignVerification.Verify();SceneArtVerification.Verify();}
                else if(request.action=="characters-apply"){CharacterSetup.Apply();}
                else if(request.action=="apply"||request.action=="verify") {
                    if(EditorApplication.isPlayingOrWillChangePlaymode)throw new InvalidOperationException("Stop Play before applying or verifying.");
                    for(int i=0;i<EditorSceneManager.sceneCount;i++)if(EditorSceneManager.GetSceneAt(i).isDirty)throw new InvalidOperationException("An open scene has unsaved changes. Save it before sound setup.");
                    if(request.action=="apply")SoundSetup.Apply();else SoundSetup.Verify();
                } else if(request.action=="play"){SessionState.SetString("FabricatedDawn.SoundPlay.Output",Path.GetDirectoryName(request.report));SoundPlayVerification.Run();}
                else if(request.action=="preview"){SessionState.SetString("FabricatedDawn.SoundPlay.Output",Path.GetDirectoryName(request.report));SoundPlayVerification.Preview();}
                else if(request.action=="pov-play")RitualPovVerification.RunAt(Path.GetDirectoryName(request.report));
                else if(request.action=="pov-ghost-preview")RitualPovVerification.PreviewGhostAt(Path.GetDirectoryName(request.report));
                else if(request.action=="pov-preview")RitualPovVerification.PreviewAt(Path.GetDirectoryName(request.report));
                else if(request.action=="campaign-play")CampaignPlayVerification.Run();
                else if(request.action=="campaign-result"){var output=SessionState.GetString("FabricatedDawn.CampaignPlayChecks.Output","");var report=Path.Combine(output,"chapter-play-checks.json");if(File.Exists(report))File.Copy(report,Path.Combine(Path.GetDirectoryName(request.report),"campaign-play-report.json"),true);else reply.status="pending";}
                else if(request.action!="state")throw new InvalidOperationException("Unknown sound request.");
            }catch(Exception ex){reply.status="error";reply.message=ex.ToString();Debug.LogException(ex);}
            Directory.CreateDirectory(Path.GetDirectoryName(request.report));File.WriteAllText(request.report,JsonUtility.ToJson(reply,true));
        }
    }
}

