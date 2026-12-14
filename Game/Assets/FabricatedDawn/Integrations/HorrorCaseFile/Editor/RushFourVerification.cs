using System;
using System.IO;
using System.Linq;
using FabricatedDawn.Editor;
using UnityEditor;
using UnityEngine;

namespace FabricatedDawn.CaseFile.Editor
{
    public static class RushFourVerification
    {
        [MenuItem("Tools/Fabricated Dawn/Demo Màn 1–4/Kiểm tra mạch chơi")]
        public static void Verify()
        {
            var c=AssetDatabase.LoadAssetAtPath<AdventureDefinition>(RushFourSetup.ContentPath);
            VerifyContent(c,"Assets/FabricatedDawn/Reports/rush-four-checks.json");
            ChapterOneSetup.Verify();StoryDemoSetup.Verify();
        }

        public static void VerifyContent(AdventureDefinition c,string reportPath)
        {
            var report=ToolkitVerification.Run(AssetDatabase.LoadAssetAtPath<AdventureDefinition>("Assets/FabricatedDawn/Data/Sandbox/ToolkitAdventure.asset"));
            Check(report,"GDD scope: opening, separate shrine, chapters1–4, eight planned, no early final ending",()=>{
                var errors=AdventureValidator.Errors(c);Require(errors.Count==0,string.Join("; ",errors));
                Require(c.startRoomId=="RUSH_INTRO"&&c.plannedChapterCount==8);
                Require(c.Room("RUSH_INTRO").narration.Contains("Đại học Thủy Lợi"));
                Require(c.Room("M1_SHRINE")!=null&&c.Room("M1_HALL").hotspots.Any(h=>h.destinationRoom=="M1_SHRINE"));
                Require(c.rooms.All(r=>r.ending!=StoryEnding.Good&&r.ending!=StoryEnding.True));
                Require(c.rooms.Where(r=>r.chapter>=3).All(r=>r.chapter<=(c.Room("M5_PAST_DINING")==null?4:6)));
            });
            Check(report,"All active backgrounds and item icons resolve; people use replaceable stick figures",()=>{
                Require(c.rooms.All(r=>r.presentBackground!=null),"Missing background");
                Require(c.rooms.All(r=>AssetDatabase.GetAssetPath(r.presentBackground).StartsWith(RushFourSetup.ArtRoot)),"Mixed legacy backgrounds");
                Require(c.items.All(i=>i.icon!=null),"Missing item icon");
                foreach(var h in c.rooms.SelectMany(r=>r.hotspots).Where(h=>h.stickFigure))Require(h.artwork==null&&h.artworkBounds.width>0);
                Require(c.Room("M3_STREET").hotspots.Any(h=>h.stickFigure));
            });
            Check(report,"Full opening and M1 route reaches the game without Prologue",()=>{
                var s=BeforeChase(c);Require(s.Story.State.chapter==2&&s.Story.State.ending==StoryEnding.None);
                Require(s.Story.State.clues.Contains("M1_ROUTE_CLUE"));
                foreach(var clue in new[]{"M1_BOWL_CLUE","M1_HAND_CLUE","M1_BALLOON_CLUE"})Require(s.Story.State.clues.Contains(clue));
            });
            Check(report,"Ordinary day has no note or scare and requires the meal before WC",()=>{
                Require(c.rooms.SelectMany(r=>r.hotspots).All(h=>h.id!="M1_NOTE_READ"&&h.id!="M1_DAY_NOTE_READ"));
                var s=new AdventureSession(c);Act(s,"RUSH_INTRO_NEXT");Require(s.CurrentRoom.id=="M1_DAY_BEDROOM");
                Require(!s.Interact("M1_DAY_BED_OUT").succeeded);
                Act(s,"M1_DAY_KEY_PICK");s.SelectItem("M1_KEY");Act(s,"M1_DAY_CABINET_USE");
                Require(!s.Interact("M1_DAY_BED_OUT").succeeded);Act(s,"M1_DAY_PUT_CLOTHES");Act(s,"M1_DAY_PACK");Act(s,"M1_DAY_BED_OUT");
                Require(!s.Interact("M1_DAY_HALL_WC").succeeded);Act(s,"M1_DAY_HALL_DOWN");
                Require(!s.Interact("M1_DAY_RICE_0").succeeded&&!s.Interact("M1_DAY_LIVING_UP").succeeded);
                Talk(s,"M1_DAY_BIA");Talk(s,"M1_DAY_BANG");Require(!s.Interact("M1_DAY_RICE_0").succeeded);
                Talk(s,"M1_DAY_BAO");Act(s,"M1_DAY_RICE_0");Require(s.Objective.Contains("WC"));
                Act(s,"M1_DAY_LIVING_UP");Act(s,"M1_DAY_HALL_WC");Act(s,"M1_DAY_WASH");
                var loaded=new AdventureSession(c);loaded.Restore(s.Story.CaptureCheckpoint());
                Require(!loaded.Story.State.solvedPuzzles.Contains("M1_WASHED"));
                Require(!loaded.Story.State.clues.Any(id=>id=="M1_NOTE_CLUE"||id=="M1_BOWL_CLUE"||id=="M1_MIRROR_CLUE"||id=="M1_HAND_CLUE"||id=="M1_BALLOON_CLUE"));
                Require(c.rooms.Where(r=>r.id.StartsWith("M1_DAY_")).SelectMany(r=>r.hotspots).All(h=>h.apparitionSeconds==0));
            });
            Check(report,"Time skip follows finished routine, preserves belongings and opens later signs",()=>{
                var day=OrdinaryDay(c);var rest=day.CurrentRoom.hotspots.Single(h=>h.id=="M1_DAY_REST");
                Require(day.IsVisible(rest)&&day.Story.State.clues.Contains("M1_ROUTE_CLUE"));
                Require(!day.Story.State.clues.Contains("M1_BOWL_CLUE")&&!day.Story.State.clues.Contains("M1_NOTE_CLUE"));
                Act(day,"M1_DAY_REST");Require(day.CurrentRoom.id=="M1_DAYS_LATER"&&day.CurrentRoom.introCard);
                var loaded=new AdventureSession(c);loaded.Restore(day.Story.CaptureCheckpoint());Act(loaded,"M1_DAYS_LATER_NEXT");
                Require(loaded.CurrentRoom.id=="M1_LIVING"&&loaded.Story.State.inventory.Exists(i=>i.id=="M1_KEY"));
                Require(!loaded.Interact("M1_BOWL_LOOK").succeeded&&!loaded.Interact("M1_LIVING_UP").succeeded);
                Talk(loaded,"M1_BIA");Talk(loaded,"M1_BANG");Require(!loaded.Interact("M1_BOWL_LOOK").succeeded);
                Talk(loaded,"M1_BAO");Act(loaded,"M1_BOWL_LOOK");Require(loaded.Objective.Contains("WC"));
                Act(loaded,"M1_LIVING_UP");Act(loaded,"M1_HALL_WC");Require(loaded.IsVisible(loaded.CurrentRoom.hotspots.Single(h=>h.id=="M1_WASH")));
                var evening=AtEvening(c);Require(evening.CurrentRoom.id=="M1_LATER"&&evening.CurrentRoom.introCard);
                Require(evening.CurrentRoom.narration.Contains("TỐI HÔM SAU"));
                Act(evening,"M1_NEXT_EVENING");Require(evening.CurrentRoom.id=="M1_READY"&&evening.CurrentRoom.nightScene);
                Require(!evening.Interact("M1_TO_M2").succeeded);Talk(evening,"M1_END_GROUP");Act(evening,"M1_TO_M2");
                Require(evening.CurrentRoom.id=="DEMO_LIVING");
            });
            Check(report,"Desk unpacking finishes once and never returns as a misleading later task",()=>{
                var s=new AdventureSession(c);Act(s,"RUSH_INTRO_NEXT");Act(s,"M1_DAY_KEY_PICK");s.SelectItem("M1_KEY");Act(s,"M1_DAY_CABINET_USE");
                Act(s,"M1_DAY_PUT_CLOTHES");var pack=s.CurrentRoom.hotspots.Single(h=>h.id=="M1_DAY_PACK");Require(s.IsVisible(pack));
                Act(s,pack.id);Require(!s.IsVisible(pack)&&!s.Interact(pack.id).succeeded);
                var loaded=new AdventureSession(c);loaded.Restore(s.Story.CaptureCheckpoint());Require(!loaded.IsVisible(pack));
                Require(c.rooms.SelectMany(r=>r.hotspots).All(h=>h.id!="M1_PACK"),"Obsolete unpack interaction remains in later bedroom");
            });
            Check(report,"Wardrobe opening requires its key and persists in art across revisits and saves",()=>{
                var s=new AdventureSession(c);Act(s,"RUSH_INTRO_NEXT");
                var shut=s.BackgroundForView();var opened=s.CurrentRoom.changedBackground;
                Require(opened!=null&&opened!=shut,"Missing distinct open wardrobe art");
                Require(!s.Interact("M1_DAY_CABINET_USE").succeeded&&s.BackgroundForView()==shut);
                Act(s,"M1_DAY_KEY_PICK");s.SelectItem("M1_AMULET");
                Require(!s.Interact("M1_DAY_CABINET_USE").succeeded&&s.BackgroundForView()==shut);
                s.SelectItem("M1_KEY");Act(s,"M1_DAY_CABINET_USE");Require(s.BackgroundForView()==opened);
                Require(!s.Interact("M1_DAY_CABINET_USE").succeeded,"Opened cabinet reuses locked action");
                Act(s,"M1_DAY_PUT_CLOTHES");Act(s,"M1_DAY_PACK");Act(s,"M1_DAY_BED_OUT");Act(s,"M1_DAY_HALL_BED");
                var tidy=c.Room("M1_DAY_BEDROOM").backgroundStates.Last().background;
                Require(s.BackgroundForView()==tidy,"Revisit lost unpacked room art");
                var loaded=new AdventureSession(c);loaded.Restore(s.Story.CaptureCheckpoint());
                Require(loaded.BackgroundForView()==tidy,"Save lost unpacked room art");
                var later=AtBathroom(c);Act(later,"M1_WC2_BACK");Act(later,"M1_HALL_BED");
                Require(later.BackgroundForView()==tidy,"Later bedroom forgot unpacking");
            });
            Check(report,"Bedroom wall switch toggles repeatedly without gating chores and saves its state",()=>{
                var s=new AdventureSession(c);Act(s,"RUSH_INTRO_NEXT");
                var light=s.CurrentRoom.hotspots.Single(h=>!string.IsNullOrEmpty(h.toggleEvent));
                Require(light.bounds.Contains(new Vector2(.675f,.37f))&&light.sceneHotspot);
                var before=s.Story.CaptureCheckpoint();var shut=s.BackgroundForView();
                Require(!s.IsRoomLightOff);Act(s,light.id);Require(s.IsRoomLightOff&&s.BackgroundForView()==shut);
                var loaded=new AdventureSession(c);loaded.Restore(s.Story.CaptureCheckpoint());Require(loaded.IsRoomLightOff);
                var on=Act(loaded,light.id);Require(!loaded.IsRoomLightOff&&on.message.Contains("bật"));
                Act(loaded,light.id);Require(loaded.IsRoomLightOff);
                Require(!loaded.Story.State.solvedPuzzles.Contains("M1_CABINET"),"Switch unlocked the cabinet");
                var route=OrdinaryDay(c);Act(route,"M1_DAY_REST");Require(route.CurrentRoom.id=="M1_DAYS_LATER","Switch became mandatory");
            });
            Check(report,"Clothes move into the wardrobe before textbooks are arranged on the desk",()=>{
                var s=new AdventureSession(c);Act(s,"RUSH_INTRO_NEXT");var before=s.BackgroundForView();
                Require(!s.Interact("M1_DAY_PUT_CLOTHES").succeeded,"Clothes bypassed locked cabinet");
                Act(s,"M1_DAY_KEY_PICK");s.SelectItem("M1_KEY");Act(s,"M1_DAY_CABINET_USE");
                var opened=s.BackgroundForView();Require(opened!=before);
                Require(!s.Interact("M1_DAY_PACK").succeeded,"Books bypassed clothing step");
                var result=Act(s,"M1_DAY_PUT_CLOTHES");var stored=s.BackgroundForView();
                Require(stored!=opened&&result.message.Contains("quần")&&!result.message.Contains("giáo trình"));
                Require(!s.Interact("M1_DAY_PUT_CLOTHES").succeeded,"Stored clothes remain clickable");
                var loaded=new AdventureSession(c);loaded.Restore(s.Story.CaptureCheckpoint());
                Require(loaded.BackgroundForView()==stored&&!loaded.Interact("M1_DAY_PUT_CLOTHES").succeeded);
                var books=Act(loaded,"M1_DAY_PACK");Require(loaded.BackgroundForView()!=stored);
                Require(books.message.Contains("giáo trình trên bàn")&&!books.message.Contains("tủ"));
                Require(!loaded.Interact("M1_DAY_PACK").succeeded);Act(loaded,"M1_DAY_BED_OUT");
            });
            Check(report,"Existing unpacked checkpoints show the tidy room without asking to store clothes again",()=>{
                var old=DayAtMeal(c);old.Story.State.solvedPuzzles.Remove("M1_DAY_CLOTHES");
                old.Story.State.completedEvents.Remove("interaction:M1_DAY_PUT_CLOTHES");
                old.Story.State.roomId="M1_DAY_BEDROOM";
                var loaded=new AdventureSession(c);loaded.Restore(old.Story.CaptureCheckpoint());
                Require(loaded.BackgroundForView()==loaded.CurrentRoom.backgroundStates.Last().background);
                Require(!loaded.IsVisible(loaded.CurrentRoom.hotspots.Single(h=>h.id=="M1_DAY_PUT_CLOTHES")));
                Require(!loaded.IsVisible(loaded.CurrentRoom.hotspots.Single(h=>h.id=="M1_DAY_PACK")));Act(loaded,"M1_DAY_BED_OUT");
            });
            Check(report,"Family photo appears only after the world change; M3 investigation needs no photo",()=>{
                var photo=AssetDatabase.LoadAssetAtPath<Sprite>(RushFourSetup.ArtRoot+"/family-photo-obscured.png");
                Require(photo!=null,"Missing obscured photo sprite");
                Require(c.rooms.Where(r=>!r.pastOnly).SelectMany(r=>r.hotspots).All(h=>h.artwork!=photo),"Photo visible in normal world");
                var before=Loop(c);Require(!before.Story.State.clues.Contains("M3_PHOTO"),"Photo acquired before world change");
                var after=Past(c);var photoTarget=after.CurrentRoom.hotspots.Single(x=>x.id=="M4_FAMILY_PHOTO");
                Require(photoTarget.artwork==photo&&photoTarget.artworkBounds.yMax<.5f,"Photo is not hung on the wall");
                var result=Act(after,photoTarget.id);Require(result.message==RushFourSetup.FamilyPhotoDescription);
                Require(after.Story.State.clues.Contains("M3_PHOTO"));
                Require(c.Clue("M3_PHOTO").body==RushFourSetup.FamilyPhotoDescription);
            });
            Check(report,"Vanished fifth bowl removes its art, click target and stale tray hint across saves",()=>{
                var s=AtMeal(c);var bowl=s.CurrentRoom.hotspots.Single(h=>h.id=="M1_BOWL_LOOK");
                var tray=s.CurrentRoom.hotspots.Single(h=>h.id=="M1_MEAL");
                Require(s.IsVisible(bowl)&&s.IsVisible(tray));Act(s,bowl.id);
                Require(!s.IsVisible(bowl)&&!s.IsVisible(tray));
                Require(!s.Interact(bowl.id).succeeded&&!s.Interact(tray.id).succeeded);
                Require(s.CurrentRoom.hotspots.Where(h=>h.id.StartsWith("M1_RICE_")).All(s.IsVisible));
                var loaded=new AdventureSession(c);loaded.Restore(s.Story.CaptureCheckpoint());
                Require(!loaded.IsVisible(bowl)&&!loaded.IsVisible(tray));
            });
            Check(report,"Mirror follows wash, fleeting shadow, empty turn and handprint without replay",()=>{
                var s=AtBathroom(c);var mirror=s.CurrentRoom.hotspots.Single(h=>h.id=="M1_MIRROR");
                var hand=s.CurrentRoom.hotspots.Single(h=>h.id=="M1_HAND");
                Require(mirror.apparitionSeconds>0&&!mirror.stickFigure&&!s.IsVisible(mirror)&&!s.IsVisible(hand));
                Act(s,"M1_WASH");Require(s.IsVisible(mirror));Act(s,"M1_MIRROR");
                Require(!s.IsVisible(mirror)&&!s.Interact("M1_MIRROR").succeeded&&!s.IsVisible(hand));
                Act(s,"M1_TURN");Require(s.IsVisible(hand));
                var loaded=new AdventureSession(c);loaded.Restore(s.Story.CaptureCheckpoint());
                Require(!loaded.IsVisible(mirror)&&loaded.IsVisible(hand));
            });
            Check(report,"Only GDD M1/M2/M4 apparition beats exist; M4 glimpse and night cannot repeat",()=>{
                var scripted=c.rooms.SelectMany(r=>r.hotspots).Where(h=>h.apparitionSeconds>0).Select(h=>h.id).OrderBy(x=>x).ToArray();
                Require(scripted.SequenceEqual(new[]{"M1_MIRROR","M4_FATHER_GLIMPSE","RUSH_STRANGER"}));
                Require(c.Room("DEMO_LIVING").hotspots.Single(h=>h.id=="RUSH_STRANGER").afterApparition=="DEMO_RUN");
                var s=Loop(c);Act(s,"M4_STAIRS_A");Act(s,"M4_FATHER_GLIMPSE");
                Act(s,"M4_STAIRS_B");Act(s,"M4_STAIRS_A");
                Require(!s.Interact("M4_FATHER_GLIMPSE").succeeded);
                Require(!s.IsVisible(c.Room("M1_BEDROOM").hotspots.Single(h=>h.id=="M1_SLEEP")));
            });
            Check(report,"M2 first wrong turn spends exactly one amulet charge; second produces Bad End",()=>{
                var s=BeforeChase(c);var room=s.CurrentRoom.id;
                Act(s,"DEMO_ESCAPE_DOWN");Require(s.CurrentRoom.id==room&&s.Story.State.ending==StoryEnding.None&&s.Story.State.protectionCharges==0);
                var load=new AdventureSession(c);load.Restore(s.Story.CaptureCheckpoint());
                Require(load.Story.State.protectionCharges==0);Act(load,"DEMO_ESCAPE_DOWN");Require(load.Story.State.ending==StoryEnding.Bad);
            });
            Check(report,"M2 bedroom rescue also allows returning to the separate shrine",()=>{
                var s=BeforeChase(c);Act(s,"DEMO_ESCAPE_UP");Act(s,"DEMO_ESCAPE_BED");Require(s.Story.State.ending==StoryEnding.None);
                Act(s,"DEMO_ESCAPE_SHRINE");Require(s.CurrentRoom.id=="DEMO_M2_SHRINE"&&!s.Completed);
                Require(!s.Interact("RUSH_TO_M3").succeeded);Talk(s,"RUSH_MANAGER");Act(s,"RUSH_TO_M3");Require(s.Story.State.chapter==3);
            });
            Check(report,"M3 conclusions require all evidence and never expose the child's hidden cause",()=>{
                var s=Morning(c);Act(s,"M3_HOME_BOARD");Require(!s.Interact("M3_FACT_CRIME").succeeded);
                Act(s,"M3_WRONG_FACT");Require(s.Story.State.ending==StoryEnding.None&&!s.Story.State.solvedPuzzles.Contains("M3_COMPARE"));
                Require(!s.Interact("M3_COMPARE").succeeded);
            });
            Check(report,"NPC clue appears only after final dialogue line; checkpoint preserves it",()=>{
                var s=Morning(c);Act(s,"M3_HOME_PHONE");Act(s,"M3_CALL_FAMILY");Require(!s.Story.State.clues.Contains("M3_FAMILY"));
                var load=new AdventureSession(c);load.Restore(s.Story.CaptureCheckpoint());Require(!load.Story.State.completedEvents.Contains("dialogue:M3_FAMILY_TALK"));
                Talk(load,"M3_CALL_FAMILY");Require(load.Story.State.clues.Contains("M3_FAMILY"));
                var again=new AdventureSession(c);again.Restore(load.Story.CaptureCheckpoint());Require(again.Story.State.clues.Contains("M3_FAMILY"));
            });
            Check(report,"Packing cannot skip comparison, side key and protective object",()=>{
                var s=Morning(c);Act(s,"M3_HOME_PACK");Require(!s.Interact("M3_PACK_GROUP").succeeded&&!s.Interact("M3_LEAVE").succeeded);
                Require(!s.Interact("M3_TAKE_SIDEKEY").succeeded);
            });
            Check(report,"M3 complete investigation, optional purchases, comparison and packing enter M4",()=>{
                var s=Loop(c);Require(s.Story.State.chapter==4&&s.CurrentRoom.id=="M4_LOOP_A");
                Require(s.Story.State.inventory.Exists(i=>i.id=="RUSH_WARD")&&s.Story.State.inventory.Exists(i=>i.id=="RUSH_SIDEKEY"));
                foreach(var id in new[]{"RUSH_INCENSE","RUSH_MATCHES","RUSH_BATTERIES"})Require(s.Story.State.inventory.Exists(i=>i.id==id));
            });
            Check(report,"M4 wrong paths retain evidence; map and two observations unlock stable route",()=>{
                var s=Loop(c);Require(!s.Interact("M4_ROUTE_A").succeeded);Act(s,"M4_MARK_A");
                var clues=s.Story.State.clues.Count;Act(s,"M4_WRONG_A");Require(s.CurrentRoom.id=="M4_LOOP_B"&&s.Story.State.clues.Count==clues);
                Require(!s.Interact("M4_ROUTE_B").succeeded);Act(s,"M4_MARK_B");
                var load=new AdventureSession(c);load.Restore(s.Story.CaptureCheckpoint());Act(load,"M4_ROUTE_B");Require(load.CurrentRoom.id=="M4_SIDE");
            });
            Check(report,"Side-door wrong item cannot consume anything or change the house",()=>{
                var s=Side(c);Require(!s.Interact("M4_OPEN_DOOR").succeeded);s.SelectItem("RUSH_WARD");Require(!s.Interact("M4_UNLOCK").succeeded);
                Require(s.Story.State.inventory.Exists(i=>i.id=="RUSH_WARD")&&s.Story.State.world==WorldPhase.Present);
                s.SelectItem("RUSH_SIDEKEY");Act(s,"M4_UNLOCK");Require(s.Story.State.world==WorldPhase.Present);
            });
            Check(report,"One door action changes whole world and checkpoints at old entrance; sanctuary intact",()=>{
                var s=Past(c);Require(s.CurrentRoom.id=="M4_PAST_ENTRY"&&s.Story.State.world==WorldPhase.PastEnclosed);
                Require(s.Story.State.completedEvents.Count(e=>e=="M4_DOOR_OPENED")==1);
                Require(s.Story.State.sanctuary==SanctuaryPhase.Active&&!s.Story.BreakSanctuary());
                Require(!s.Story.TryTravel("M3_STREET",true));
                var load=new AdventureSession(c);load.Restore(s.Story.CaptureCheckpoint());
                Require(load.CurrentRoom.id==s.CurrentRoom.id&&load.Story.State.world==WorldPhase.PastEnclosed&&load.Story.State.inventory.Count==s.Story.State.inventory.Count);
                var invalid=CheckpointCodec.Restore(s.Story.CaptureCheckpoint());invalid.roomId="M3_HOME";
                bool refused=false;try{load.Restore(CheckpointCodec.Capture(invalid));}catch(ArgumentException){refused=true;}Require(refused&&load.CurrentRoom.id=="M4_PAST_ENTRY");
            });
            Check(report,"M4 conclusion requires exits plus matching object, ends at milestone without final ending",()=>{
                var s=Past(c);Act(s,"M4_PAST_UP");Act(s,"M4_TO_HIDDEN");
                var confirm=s.CurrentRoom.hotspots.Single(h=>h.id=="M4_CONFIRM");
                Require(!s.IsVisible(confirm)&&!s.Interact("M4_CONFIRM").succeeded,"Conclusion shown before any checks");
                Act(s,"M4_MATCH_OBJECT");Require(!s.IsVisible(confirm),"Object alone exposed conclusion");
                Act(s,"M4_HIDDEN_BACK");Act(s,"M4_PAST_DOWN");Act(s,"M4_CHECK_EXIT");
                Require(!s.IsVisible(confirm),"Conclusion shown before window check");
                Act(s,"M4_CHECK_WINDOW");Require(s.IsVisible(confirm),"All checks did not reveal conclusion");
                var ready=new AdventureSession(c);ready.Restore(s.Story.CaptureCheckpoint());Require(ready.IsVisible(confirm));
                Act(s,"M4_PAST_UP");Act(s,"M4_TO_HIDDEN");var finish=Act(s,"M4_CONFIRM");Require(finish.checkpoint&&s.Completed==(c.Room("M5_PAST_DINING")==null));
                Require(!s.IsVisible(confirm),"Completed conclusion stays on screen");
                Act(s,"M4_REST");Require(s.CurrentRoom.id=="M4_MILESTONE"&&s.Story.State.ending==StoryEnding.None);
                Require(!s.Story.CanChooseEnding(StoryEnding.Good,false)&&!s.Story.CanChooseEnding(StoryEnding.True,true));
                var load=new AdventureSession(c);load.Restore(s.Story.CaptureCheckpoint());Require(load.Completed==(c.Room("M5_PAST_DINING")==null)&&load.CurrentRoom.id=="M4_MILESTONE");
            });
            Check(report,"Two hall camera directions remain available through M4 and preserve travel",()=>{
                foreach(var id in new[]{"M1_HALL","M1_HALL_NIGHT","M1_HALL_RETURN","DEMO_CHASE_HALL","M4_LOOP_A","M4_LOOP_B","M4_PAST_HALL"})
                    Require(c.Room(id).reverseBackground!=null,"Missing reverse view: "+id);
                var s=Past(c);Act(s,"M4_PAST_UP");Act(s,"M4_TO_HIDDEN");Act(s,"M4_HIDDEN_BACK");Act(s,"M4_PAST_DOWN");
                Require(s.CurrentRoom.id=="M4_PAST_ENTRY"&&s.Story.State.world==WorldPhase.PastEnclosed);
            });
            Check(report,"Ghost hall uses its own aged reverse art instead of the daylight hall",()=>{
                var normal=c.Room("M1_HALL").reverseBackground;var past=c.Room("M4_PAST_HALL").reverseBackground;
                Require(normal!=null&&past!=null&&normal!=past,"Ghost hall reuses daytime reverse art");
                Require(AssetDatabase.GetAssetPath(past)==RushFourSetup.ArtRoot+"/hall-reverse-past.png");
            });
            Directory.CreateDirectory("Assets/FabricatedDawn/Reports");
            File.WriteAllText(reportPath,JsonUtility.ToJson(report,true));AssetDatabase.Refresh();
            if(report.failed.Count>0)throw new InvalidOperationException(string.Join("\n",report.failed));
            Debug.Log("RUSH_FOUR_VERIFIED: "+report.passed.Count+" passed, 0 failed.");
        }

        public static AdventureSession DayAtMeal(AdventureDefinition c)
        {
            var s=new AdventureSession(c);Act(s,"RUSH_INTRO_NEXT");Act(s,"M1_DAY_KEY_PICK");s.SelectItem("M1_KEY");
            Act(s,"M1_DAY_CABINET_USE");Act(s,"M1_DAY_PUT_CLOTHES");Act(s,"M1_DAY_PACK");
            Act(s,"M1_DAY_BED_OUT");Act(s,"M1_DAY_HALL_DOWN");return s;
        }
        public static AdventureSession OrdinaryDay(AdventureDefinition c)
        {
            var s=DayAtMeal(c);foreach(var id in new[]{"M1_DAY_BIA","M1_DAY_BANG","M1_DAY_BAO"})Talk(s,id);
            foreach(var id in new[]{"M1_DAY_RICE_0","M1_DAY_LIVING_KITCHEN","M1_DAY_COOK","M1_DAY_KITCHEN_BACK",
                "M1_DAY_LIVING_UP","M1_DAY_HALL_WC","M1_DAY_WASH","M1_DAY_WC2_BACK","M1_DAY_HALL_SHRINE",
                "M1_DAY_SHRINE_SIGN","M1_DAY_SHRINE_BACK","M1_DAY_HALL_BED"})Act(s,id);
            return s;
        }
        public static AdventureSession AtMeal(AdventureDefinition c)
        {
            var s=OrdinaryDay(c);Act(s,"M1_DAY_REST");Act(s,"M1_DAYS_LATER_NEXT");
            foreach(var id in new[]{"M1_BIA","M1_BANG","M1_BAO"})Talk(s,id);return s;
        }
        public static AdventureSession AtBathroom(AdventureDefinition c)
        {
            var s=AtMeal(c);Act(s,"M1_BOWL_LOOK");Act(s,"M1_LIVING_UP");Act(s,"M1_HALL_WC");return s;
        }
        public static AdventureSession AtEvening(AdventureDefinition c)
        {
            var s=AtMeal(c);
            foreach(var id in new[]{"M1_BOWL_LOOK","M1_LIVING_UP","M1_HALL_WC","M1_WASH","M1_MIRROR","M1_TURN","M1_HAND","M1_WC2_BACK","M1_HALL_BED","M1_SLEEP","M1_NIGHT_OUT","M1_FLOAT","M1_NIGHT_TO_WC","M1_NIGHT_WASH","M1_NIGHT_RETURN","M1_BALLOON_RETURN","M1_RETURN_BED"})Act(s,id);
            return s;
        }
        public static AdventureSession BeforeChase(AdventureDefinition c,bool startChase=true)
        {
            var s=AtEvening(c);Act(s,"M1_NEXT_EVENING");
            Talk(s,"M1_END_GROUP");Act(s,"M1_TO_M2");Talk(s,"DEMO_GAME_BEGIN");for(int n=1;n<=4;n++)Act(s,"DEMO_CORNER_HOTSPOT_"+n);if(startChase)Act(s,"DEMO_RUN");return s;
        }
        public static AdventureSession Morning(AdventureDefinition c,bool enterNextChapter=true){var s=BeforeChase(c);Act(s,"DEMO_ESCAPE_UP");Act(s,"DEMO_ESCAPE_SHRINE");Talk(s,"RUSH_MANAGER");if(enterNextChapter)Act(s,"RUSH_TO_M3");return s;}
        public static AdventureSession Loop(AdventureDefinition c,bool enterNextChapter=true)
        {
            var s=Morning(c);Act(s,"M3_READ_LEASE");Act(s,"M3_HOME_PHONE");Talk(s,"M3_CALL_FAMILY");Talk(s,"M3_CALL_GRANDMA");Act(s,"M3_PHONE_BACK");Act(s,"M3_HOME_STREET");Talk(s,"M3_ASK_NEIGHBOR");Act(s,"M3_STREET_SHOP");Talk(s,"M3_ASK_ELDER");
            foreach(var id in new[]{"M3_TAKE_WARD","M3_BUY_INCENSE","M3_BUY_MATCHES","M3_BUY_BATTERIES","M3_SHOP_BACK","M3_STREET_HOME","M3_HOME_BOARD","M3_FACT_CRIME","M3_FACT_HIDDEN","M3_FACT_KIN","M3_COMPARE","M3_BOARD_BACK","M3_HOME_PACK","M3_TAKE_SIDEKEY"})Act(s,id);
            Talk(s,"M3_PACK_GROUP");if(enterNextChapter)Act(s,"M3_LEAVE");return s;
        }
        public static AdventureSession Side(AdventureDefinition c){var s=Loop(c);Act(s,"M4_MARK_A");Act(s,"M4_STAIRS_A");Act(s,"M4_MARK_B");Act(s,"M4_ROUTE_B");return s;}
        public static AdventureSession Past(AdventureDefinition c){var s=Side(c);s.SelectItem("RUSH_SIDEKEY");Act(s,"M4_UNLOCK");Act(s,"M4_OPEN_DOOR");return s;}
        static InteractionResult Act(AdventureSession s,string id){var r=s.Interact(id);Require(r.succeeded,id+": "+r.message);return r;}
        static void Talk(AdventureSession s,string id){Act(s,id);while(s.ActiveDialogue!=null)s.AdvanceDialogue();}
        static void Require(bool condition,string text="Rush demo assertion failed"){if(!condition)throw new InvalidOperationException(text);}
        static void Check(VerificationReport r,string name,Action check){try{check();r.passed.Add(name);}catch(Exception e){r.failed.Add(name+": "+e.Message);}}
    }
}
