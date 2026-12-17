using System;
using System.IO;
using System.Linq;
using FabricatedDawn.Editor;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace FabricatedDawn.CaseFile.Editor
{
    public static class CampaignVerification
    {
        [MenuItem("Tools/Fabricated Dawn/Game/Kiểm tra các chapter")]
        public static void Verify()
        {
            var game=AssetDatabase.LoadAssetAtPath<AdventureCampaignDefinition>(CampaignSetup.CampaignPath);
            Require(game!=null,"Missing Game.asset");
            var content=game.CreateContent();
            try {
                var source=AssetDatabase.LoadAssetAtPath<AdventureDefinition>(CampaignSetup.LegacyCampaignFixture);
                Require(source!=null,"Missing pre-split reference");
                var report=new VerificationReport{unityVersion=Application.unityVersion};
                Check(report,"Opening and eight independent chapter assets own every room exactly once",()=>{
                    Require(game.chapters.Select(c=>c.number).SequenceEqual(Enumerable.Range(0,9)));
                    Require(game.settings.rooms.Length==0&&game.settings.clues.Length==0&&game.settings.dialogues.Length==0);
                    Require(content.rooms.Length==content.rooms.Select(r=>r.id).Distinct().Count());
                    Require(game.chapters.Take(5).Sum(c=>c.rooms.Length)==source.rooms.Length);
                    foreach(var room in source.rooms) {
                        var owners=game.chapters.Where(c=>c.rooms.Any(r=>r.id==content.ResolveCheckpointRoomId(room.id))).ToArray();
                        Require(owners.Length==1);
                        Require(owners[0].number==(room.id=="RUSH_INTRO"?0:room.chapter));
                    }
                });
                Check(report,"Stable room/hotspot IDs and story/save identity survive production fixes",()=>{
                    Require(source.rooms.Select(r=>content.ResolveCheckpointRoomId(r.id)).OrderBy(id=>id).SequenceEqual(game.chapters.Take(5).SelectMany(c=>c.rooms).Select(r=>r.id).OrderBy(id=>id)));
                    foreach(var room in source.rooms) Require(room.hotspots.Select(h=>h.id).OrderBy(id=>id).SequenceEqual(content.Room(content.ResolveCheckpointRoomId(room.id)).hotspots.Where(h=>h.id!="M4_TO_M5").Select(h=>h.id).OrderBy(id=>id)),"Hotspot identity changed: "+room.id);
                    Same(source.clues,game.chapters.Take(5).SelectMany(c=>c.clues).ToArray(),c=>c.id);Same(source.dialogues,game.chapters.Take(5).SelectMany(c=>c.dialogues).ToArray(),d=>d.id);
                    Require(source.items.SequenceEqual(content.items.Take(source.items.Length))&&source.initialItems.SequenceEqual(content.initialItems));
                    Require(source.initiallyUnlockedRooms.Select(content.ResolveCheckpointRoomId).SequenceEqual(content.initiallyUnlockedRooms));
                    Require(source.objectiveUpdates.Select(o=>JsonUtility.ToJson(o)).SequenceEqual(content.objectiveUpdates.Take(source.objectiveUpdates.Length).Select(o=>JsonUtility.ToJson(o))));
                    Require(source.contentId==content.contentId&&source.startRoomId==content.startRoomId&&source.completionPuzzleId==content.completionPuzzleId);
                    Require(source.initialObjective==content.initialObjective&&source.completedObjective==content.completedObjective);
                    Require(source.isStoryDemo==content.isStoryDemo&&source.plannedChapterCount==content.plannedChapterCount);
                });
                Check(report,"All chapter and cross-chapter room, clue and puzzle references validate",()=>{
                    var errors=AdventureValidator.Errors(content);Require(errors.Count==0,string.Join("; ",errors));
                    foreach(var h in content.rooms.SelectMany(r=>r.hotspots).Where(h=>h.kind==InteractionKind.Travel))Require(game.ChapterForRoom(h.destinationRoom)!=null);
                });
                Check(report,"Preview entries resolve to their own chapters and preserve the original opening route",()=>{
                    var entries=CampaignSetup.EntryStates(content);
                    for(int n=0;n<game.chapters.Length;n++) {
                        var chapter=game.chapters[n];var preview=new AdventureSession(content);preview.Restore(chapter.editorPreviewCheckpoint);
                        Require(preview.CurrentRoom.id==chapter.entryRoomId&&game.ChapterForRoom(preview.CurrentRoom.id)==chapter);
                        if(n<entries.Length) Require(preview.Story.CaptureCheckpoint()==entries[n].Story.CaptureCheckpoint());
                        else Require(preview.Story.State.world == WorldPhase.PastEnclosed);
                    }
                });
                Check(report, "Finale previews include the items and notes earned through Chapter 6", () => {
                    var route = new AdventureSession(content);
                    route.Restore(game.chapters[5].editorPreviewCheckpoint);
                    FullCampaignSetup.Route(route, FullCampaignSetup.Five);
                    var chapterSix = CheckpointCodec.Restore(game.chapters[6].editorPreviewCheckpoint);
                    var afterFive = route.Story.State;
                    Require(afterFive.roomId == chapterSix.roomId && afterFive.clues.SequenceEqual(chapterSix.clues) &&
                        afterFive.solvedPuzzles.SequenceEqual(chapterSix.solvedPuzzles) &&
                        afterFive.choices.SequenceEqual(chapterSix.choices),
                        "Chapter 6 preview differs from the Chapter 5 story route.");
                    FullCampaignSetup.Route(route, FullCampaignSetup.Six);
                    var earned = route.Story.State;
                    foreach (int number in new[] { 7, 8 })
                    {
                        var preview = CheckpointCodec.Restore(game.chapters[number].editorPreviewCheckpoint);
                        Require(earned.inventory.Select(item => JsonUtility.ToJson(item))
                            .SequenceEqual(preview.inventory.Take(earned.inventory.Count).Select(item => JsonUtility.ToJson(item))),
                            "Preview inventory differs from the Chapter 6 route: " + number);
                        Require(earned.clues.SequenceEqual(preview.clues.Take(earned.clues.Count)),
                            "Preview journal differs from the Chapter 6 route: " + number);
                        Require(earned.choices.SequenceEqual(preview.choices), "Preview lost the Chapter 5 choice: " + number);
                    }
                });
                Check(report,"Existing checkpoint format restores inventory, clues and the enclosed world",()=>{
                    var old=RushFourVerification.Past(source);
                    var directory=Path.Combine(Path.GetTempPath(),"FabricatedDawn-ChapterChecks",Guid.NewGuid().ToString("N"));
                    var store=new CheckpointStore(Path.Combine(directory,"checkpoint.json"),source.contentId);
                    store.Save(old);var restored=new AdventureSession(content);store.Load(restored);
                    Require(restored.CurrentRoom.id==content.ResolveCheckpointRoomId(old.CurrentRoom.id));
                    Require(game.ChapterForRoom(restored.CurrentRoom.id).number==4);
                    store.Save(restored);
                    var roundTrip=new AdventureSession(source);store.Load(roundTrip);
                    Require(roundTrip.Story.CaptureCheckpoint()==old.Story.CaptureCheckpoint(),"Bedroom rename changed the on-disk checkpoint.");
                });
                Check(report,"Only Opening and Chapter01–08 are enabled in build order",()=>{
                    Require(EditorBuildSettings.scenes.All(s=>s.enabled) && EditorBuildSettings.scenes.Select(s=>s.path).SequenceEqual(game.chapters.Select(c=>c.scenePath)));
                    foreach(var chapter in game.chapters)Require(AssetDatabase.LoadAssetAtPath<SceneAsset>(chapter.scenePath)!=null);
                    Require(!AssetDatabase.IsValidFolder(CampaignSetup.LegacyScenes));
                    Require(new[] { game.settings, game.middleSettings, game.dreamSettings, game.finaleSettings }
                        .All(s => s != null && s.rooms.Length == 0 && s.clues.Length == 0 && s.dialogues.Length == 0),
                        "Settings must not duplicate chapter content.");
                });
                Check(report, "Opening and all chapters reference preloaded campaign audio", () => {
                    var interfaceCues = new[] { content.menuMusic, content.menuClickCue, content.inventoryCue,
                        content.journalCue, content.dialogueAdvanceCue };
                    Require(interfaceCues.All(clip => clip != null && clip.preloadAudioData), "Missing or unloaded UI audio.");
                    foreach (var chapter in game.chapters)
                    {
                        var cues = chapter.rooms.SelectMany(room => room.hotspots)
                            .Select(hotspot => hotspot.cue).Where(clip => clip != null).ToArray();
                        Require(cues.Length > 0 && cues.All(clip => clip.preloadAudioData),
                            "Missing or unloaded chapter cues: " + chapter.number);
                    }
                });
                Check(report,"Each scene references its own chapter and the shared campaign, with no duplicate controller",()=>{
                    foreach(var chapter in game.chapters) {
                        var scene=EditorSceneManager.OpenScene(chapter.scenePath);
                        var ui=UnityEngine.Object.FindAnyObjectByType<CaseFileAdventureUI>();
                        Require(ui!=null&&ui.campaign==game&&ui.chapter==chapter&&ui.content==null);
                        Require(ui.GetComponent<AdventureUI>()==null&&ui.mainMenu!=null&&ui.hud!=null&&ui.overrides!=null);
                    }
                });
                Directory.CreateDirectory("Assets/FabricatedDawn/Reports");
                File.WriteAllText("Assets/FabricatedDawn/Reports/chapter-structure-checks.json",JsonUtility.ToJson(report,true));
                if(report.failed.Count>0)throw new InvalidOperationException(string.Join("\n",report.failed));
                RushFourVerification.VerifyContent(content,"Assets/FabricatedDawn/Reports/gameplay-checks.json");
                AssetDatabase.Refresh();
                Debug.Log("GAME_CHAPTERS_VERIFIED: "+report.passed.Count+" structure checks, gameplay suite passed.");
            } finally { UnityEngine.Object.DestroyImmediate(content); }
        }
        static void Same<T>(T[] before,T[] after,Func<T,string> id) {
            Require(before.Length==after.Length);
            foreach(var value in before)Require(JsonUtility.ToJson(value)==JsonUtility.ToJson(after.Single(v=>id(v)==id(value))),"Content differs: "+id(value));
        }
        static void Require(bool condition,string message="Chapter verification failed") { if(!condition)throw new InvalidOperationException(message); }
        static void Check(VerificationReport report,string name,Action action) {
            try { action();report.passed.Add(name); } catch(Exception e) { report.failed.Add(name+": "+e.Message); }
        }
    }
}
