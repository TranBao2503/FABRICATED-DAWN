using System;
using System.IO;
using System.Linq;
using FabricatedDawn.Editor;
using UnityEditor;
using UnityEngine;

namespace FabricatedDawn.CaseFile.Editor
{
    public static class ProductionFixes
    {
        public const string LockedArt=RushFourSetup.ArtRoot+"/kitchen-side-locked.png";
        public const string UnlockedArt=RushFourSetup.ArtRoot+"/kitchen-side-unlocked.png";
        public const string EveningEvent="dialogue:M1_END_TALK";
        public static void Apply()
        {
            if(EditorApplication.isPlaying)throw new InvalidOperationException("Dừng Play trước khi sửa dữ liệu.");
            AssetDatabase.Refresh();
            foreach(var path in new[]{LockedArt,UnlockedArt}) {
                var importer=AssetImporter.GetAtPath(path) as TextureImporter;
                if(importer==null)throw new IOException("Missing door artwork: "+path);
                importer.textureType=TextureImporterType.Sprite;importer.spriteImportMode=SpriteImportMode.Single;
                importer.mipmapEnabled=false;importer.alphaIsTransparency=false;importer.maxTextureSize=4096;importer.SaveAndReimport();
            }
            var game=AssetDatabase.LoadAssetAtPath<AdventureCampaignDefinition>(CampaignSetup.CampaignPath);
            var first=game.chapters.Single(c=>c.number==1);
            var next=first.rooms.Single(r=>r.id=="M1_READY").hotspots.Single(h=>h.id=="M1_TO_M2");
            next.visibleAfterEvent=EveningEvent;next.requiredEvent=EveningEvent;
            next.visualClass="action";next.label="Chơi Vỗ Vai Ma ›";next.checkpointAfter=true;
            var second=game.chapters.Single(c=>c.number==2);
            var manager=second.rooms.Single(r=>r.id=="DEMO_M2_SHRINE").hotspots.Single(h=>h.id=="RUSH_MANAGER");
            manager.artworkBounds=new Rect(.12f,.39f,.19f,.50f);
            manager.bounds=new Rect(.145f,.40f,.14f,.46f);
            var fourth=game.chapters.Single(c=>c.number==4);
            var door=fourth.rooms.Single(r=>r.id=="M4_SIDE");
            door.presentBackground=AssetDatabase.LoadAssetAtPath<Sprite>(LockedArt);door.pastBackground=door.presentBackground;
            door.backgroundAfterPuzzle="M4_SIDE_DOOR";door.changedBackground=AssetDatabase.LoadAssetAtPath<Sprite>(UnlockedArt);
            var unlock=door.hotspots.Single(h=>h.id=="M4_UNLOCK");unlock.bounds=new Rect(.64f,.405f,.065f,.13f);unlock.sceneHotspot=true;
            var open=door.hotspots.Single(h=>h.id=="M4_OPEN_DOOR");open.bounds=new Rect(.51f,.125f,.19f,.58f);open.sceneHotspot=true;
            foreach(var asset in new[]{first,second,fourth})EditorUtility.SetDirty(asset);
            AssetDatabase.SaveAssets();
            Verify();CampaignVerification.Verify();CampaignSetup.Open();
            Debug.Log("FIVE_FIXES_APPLIED: evening continuation, side door states, reverse plaque, grounded manager and readable narration.");
        }

        [MenuItem("Tools/Fabricated Dawn/Game/Kiểm tra các lỗi vừa sửa")]
        public static void Verify()
        {
            var game=AssetDatabase.LoadAssetAtPath<AdventureCampaignDefinition>(CampaignSetup.CampaignPath);
            var content=game.CreateContent();var report=new VerificationReport{unityVersion=Application.unityVersion};
            try {
                Check(report,"Evening continuation is hidden until the group story is completed",()=>{
                    var s=Ready(content);var next=s.CurrentRoom.hotspots.Single(h=>h.id=="M1_TO_M2");
                    Require(next.visualClass=="action"&&next.visibleAfterEvent==EveningEvent&&next.checkpointAfter);
                    Require(!s.IsVisible(next)&&!s.Interact(next.id).succeeded);
                    Act(s,"M1_END_GROUP");Require(!s.IsVisible(next));s.AdvanceDialogue();Require(!s.IsVisible(next));
                    while(s.ActiveDialogue!=null)s.AdvanceDialogue();Require(s.IsVisible(next));Act(s,next.id);
                    Require(s.CurrentRoom.id=="DEMO_LIVING"&&s.Story.State.chapter==2);
                });
                Check(report,"Talking to any of the three friends reveals the same single next action",()=>{
                    foreach(var friend in new[]{"M1_END_GROUP","M1_END_BANG","M1_END_BAO"}) {
                        var s=Ready(content);Talk(s,friend);Require(s.IsVisible(s.CurrentRoom.hotspots.Single(h=>h.id=="M1_TO_M2")));Act(s,"M1_TO_M2");
                        Require(s.CurrentRoom.id=="DEMO_LIVING");
                    }
                });
                Check(report,"An already-completed legacy checkpoint opens the new action without replaying dialogue",()=>{
                    var old=AssetDatabase.LoadAssetAtPath<AdventureDefinition>(RushFourSetup.ContentPath);
                    var legacy=Ready(old);Talk(legacy,"M1_END_GROUP");
                    var store=new CheckpointStore(Path.Combine(Path.GetTempPath(),"FabricatedDawn-FiveFixes",Guid.NewGuid().ToString("N"),"checkpoint.json"),old.contentId);
                    store.Save(legacy);var loaded=new AdventureSession(content);store.Load(loaded);
                    Require(loaded.IsVisible(loaded.CurrentRoom.hotspots.Single(h=>h.id=="M1_TO_M2")));Act(loaded,"M1_TO_M2");
                });
                Check(report,"Side door stays locked for wrong items and visibly changes to its unlocked state",()=>{
                    var s=RushFourVerification.Side(content);var locked=s.BackgroundForView();
                    Require(AssetDatabase.GetAssetPath(locked)==LockedArt);
                    s.SelectItem("RUSH_WARD");Require(!s.Interact("M4_UNLOCK").succeeded&&s.BackgroundForView()==locked);
                    s.SelectItem("RUSH_SIDEKEY");Act(s,"M4_UNLOCK");
                    Require(AssetDatabase.GetAssetPath(s.BackgroundForView())==UnlockedArt&&s.BackgroundForView()!=locked);
                    var loaded=new AdventureSession(content);loaded.Restore(s.Story.CaptureCheckpoint());
                    Require(loaded.BackgroundForView()==s.BackgroundForView());
                    Require(!loaded.IsVisible(loaded.CurrentRoom.hotspots.Single(h=>h.id=="M4_UNLOCK")));
                    Act(loaded,"M4_OPEN_DOOR");Require(loaded.Story.State.world==WorldPhase.PastEnclosed&&loaded.Story.State.completedEvents.Count(e=>e=="M4_DOOR_OPENED")==1);
                    Require(AssetDatabase.GetAssetPath(content.Room("M1_DAY_KITCHEN").presentBackground)==RushFourSetup.ArtRoot+"/kitchen.png");
                });
                Check(report,"Manager feet and click region are placed on the shrine floor",()=>{
                    var manager=content.Room("DEMO_M2_SHRINE").hotspots.Single(h=>h.id=="RUSH_MANAGER");
                    float foot=manager.artworkBounds.y+manager.artworkBounds.height*.9f;
                    Require(foot>=.82f&&foot<=.88f&&manager.bounds.Contains(new Vector2(manager.artworkBounds.center.x,foot)));
                });
                Directory.CreateDirectory("Assets/FabricatedDawn/Reports");
                File.WriteAllText("Assets/FabricatedDawn/Reports/five-fixes-checks.json",JsonUtility.ToJson(report,true));
                if(report.failed.Count>0)throw new InvalidOperationException(string.Join("\n",report.failed));
                Debug.Log("FIVE_FIXES_VERIFIED: "+report.passed.Count+" passed, 0 failed.");
            } finally {UnityEngine.Object.DestroyImmediate(content);}
        }
        public static AdventureSession Ready(AdventureDefinition content) {var s=RushFourVerification.AtEvening(content);Act(s,"M1_NEXT_EVENING");return s;}
        public static AdventureSession Complete(AdventureDefinition content) {
            var s=RushFourVerification.Past(content);
            foreach(var id in new[]{"M4_PAST_UP","M4_TO_HIDDEN","M4_MATCH_OBJECT","M4_HIDDEN_BACK","M4_PAST_DOWN","M4_CHECK_EXIT","M4_CHECK_WINDOW","M4_PAST_UP","M4_TO_HIDDEN","M4_CONFIRM","M4_REST"})Act(s,id);
            return s;
        }
        public static void Act(AdventureSession session,string id){var r=session.Interact(id);Require(r.succeeded,id+": "+r.message);}
        static void Talk(AdventureSession s,string id){Act(s,id);while(s.ActiveDialogue!=null)s.AdvanceDialogue();}
        static void Require(bool ok,string message="Production fix failed"){if(!ok)throw new InvalidOperationException(message);}
        static void Check(VerificationReport report,string name,Action action){try{action();report.passed.Add(name);}catch(Exception e){report.failed.Add(name+": "+e.Message);}}
    }
}
