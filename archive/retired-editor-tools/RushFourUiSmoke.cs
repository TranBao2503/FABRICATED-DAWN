using System;
using System.IO;
using System.Linq;
using FabricatedDawn.Editor;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.UIElements;

namespace FabricatedDawn.CaseFile.Editor
{
    // Editor-only UI regression tour; never ships in a player build.
    [InitializeOnLoad]
    public static class RushFourUiSmoke
    {
        const string Flag="FabricatedDawn.RushUiTour";
        const string UnpackOnly="FabricatedDawn.RushUiUnpackOnly";
        static int phase;static double next;
        static VerificationReport report;
        static Action afterCapture;
        static bool previousRunInBackground;
        static int lastFrame=-1;
        static Vector2 removedBowlPoint;
        static readonly string Output=Path.Combine(Path.GetTempPath(),"FabricatedDawn-RushUI");
        static RushFourUiSmoke(){EditorApplication.playModeStateChanged+=OnPlay;}
        [MenuItem("Tools/Fabricated Dawn/Development/Demo Màn 1–4/Kiểm tra giao diện trong Play")]
        public static void Run()
        {
            SessionState.SetBool(UnpackOnly,false);Begin();
        }
        [MenuItem("Tools/Fabricated Dawn/Development/Demo Màn 1–4/Kiểm tra riêng cất quần áo và sách")]
        public static void RunUnpacking()
        {
            SessionState.SetBool(UnpackOnly,true);Begin();
        }
        static void Begin()
        {
            if(EditorApplication.isPlaying)throw new InvalidOperationException("Dừng Play trước khi kiểm tra giao diện.");
            EditorSceneManager.OpenScene(RushFourSetup.ScenePath);
            SessionState.SetBool(Flag,true);EditorApplication.isPlaying=true;
        }
        static void OnPlay(PlayModeStateChange mode)
        {
            if(mode==PlayModeStateChange.EnteredPlayMode&&SessionState.GetBool(Flag,false)){
                phase=0;lastFrame=-1;report=new VerificationReport{unityVersion=Application.unityVersion};Directory.CreateDirectory(Output);
                previousRunInBackground=Application.runInBackground;Application.runInBackground=true;
                EditorApplication.ExecuteMenuItem("Window/General/Game");
                var game=EditorWindow.focusedWindow;
                if(game!=null&&game.GetType().Name=="GameView")game.maximized=true;
                next=EditorApplication.timeSinceStartup+3;EditorApplication.update+=Tick;
            }
            if(mode==PlayModeStateChange.ExitingPlayMode)Stop();
        }
        static void Stop(){if(SessionState.GetBool(Flag,false))Application.runInBackground=previousRunInBackground;SessionState.SetBool(Flag,false);EditorApplication.update-=Tick;afterCapture=null;}
        static void Tick()
        {
            if(EditorApplication.timeSinceStartup<next||lastFrame==Time.frameCount)return;
            lastFrame=Time.frameCount;next=EditorApplication.timeSinceStartup+1.2;
            var ui=UnityEngine.Object.FindAnyObjectByType<CaseFileAdventureUI>();
            if(ui==null||ui.Session==null)return;
            var root=ui.GetComponent<UIDocument>().rootVisualElement;
            try{
                if(afterCapture!=null){var action=afterCapture;afterCapture=null;action();return;}
                switch(phase){
                    case 0:
                        ui.UseVerificationCheckpointDirectory(Path.Combine(Output,"checkpoints"));
                        if(SessionState.GetBool(UnpackOnly,false)){ui.Show(CaseFileScreen.MainMenu);phase=75;}
                        else ui.Show(CaseFileScreen.Hud);
                        break;
                    case 1:
                        Hit(root,"RUSH_INTRO_NEXT");var text=root.Q<Label>(className:"fd-room-narration");
                        Require(text.worldBound.yMax<root.Q<Button>("RUSH_INTRO_NEXT").worldBound.yMin,"Opening overlaps start button");Shot("01-opening");break;
                    case 2:
                        ui.Session.Restore(RushFourVerification.AtMeal(ui.content).Story.CaptureCheckpoint());ui.Show(CaseFileScreen.Hud);break;
                    case 3:QuietScene(root);foreach(var id in new[]{"M1_BIA","M1_BANG","M1_BAO","M1_BOWL_LOOK","M1_RICE_0","M1_RICE_1","M1_RICE_2","M1_RICE_3"})Hit(root,id);Shot("02-meal",()=>ui.Interact("M1_BIA"));break;
                    case 4:DialogFits(root);Shot("02-dialogue",()=>ClickLast(root));break;
                    case 5:DialogFits(root);ClickLast(root);break;
                    case 6:Require(ui.Session.ActiveDialogue==null,"Dialogue did not finish");ui.Session.Restore(RushFourVerification.Morning(ui.content).Story.CaptureCheckpoint());ui.Show(CaseFileScreen.Hud);break;
                    case 7:QuietScene(root);foreach(var id in new[]{"M3_READ_LEASE","M3_HOME_BOARD","M3_HOME_PHONE","M3_HOME_PACK"})Hit(root,id);Require(root.Q<Button>("M3_READ_PHOTO")==null,"Family photo present in normal world");ui.Interact("M3_READ_LEASE");break;
                    case 8:DialogFits(root);Shot("03-evidence",()=>ClickLast(root));break;
                    case 9:
                        Require(root.Q<Button>("M3_READ_PHOTO")==null,"Family photo present before world change");
                        Shot("03-normal-no-photo",()=>{ui.Session.Restore(RushFourVerification.Loop(ui.content).Story.CaptureCheckpoint());ui.Show(CaseFileScreen.Hud);});break;
                    case 10:QuietScene(root);foreach(var id in new[]{"M4_MARK_A","M4_STAIRS_A","M4_ROUTE_A"})Hit(root,id);Shot("04-loop",()=>{ui.Session.Restore(RushFourVerification.Side(ui.content).Story.CaptureCheckpoint());ui.Show(CaseFileScreen.Hud);});break;
                    case 11:ui.Session.SelectItem("RUSH_SIDEKEY");ui.Interact("M4_UNLOCK");break;
                    case 12:Hit(root,"M4_OPEN_DOOR");ui.Interact("M4_OPEN_DOOR");break;
                    case 13:Require(root.Q(className:"fd-door-transition")!=null,"Missing global change transition");DialogFits(root);Shot("05-door-transition",()=>ClickLast(root));break;
                    case 14:
                        Require(ui.Session.Story.State.world==WorldPhase.PastEnclosed,"World has not changed");
                        foreach(var id in new[]{"M4_CHECK_EXIT","M4_CHECK_WINDOW","M4_PAST_UP","M4_FAMILY_PHOTO"})Hit(root,id);
                        ui.Interact("M4_FAMILY_PHOTO");Require(root.Q<Label>(className:"fd-feedback").text==RushFourSetup.FamilyPhotoDescription,"Old-house photo subtitle differs from requested text");
                        Require(root.Q<Label>(className:"fd-dialogue-body").text==RushFourSetup.FamilyPhotoDescription,"Family photo description differs from requested text");
                        Shot("06-family-photo",()=>{ClickLast(root);Shot("06-old-house",()=>ui.Show(CaseFileScreen.Inventory));});break;
                    case 15:Require(root.Query<Button>(className:"fd-item").ToList().Count==ui.Session.Story.State.inventory.Count,"Inventory layout lost items");Shot("07-inventory",()=>ui.Show(CaseFileScreen.Journal));break;
                    case 16:Shot("08-journal",()=>{ui.Session.Restore(RushFourVerification.AtBathroom(ui.content).Story.CaptureCheckpoint());ui.Session.Interact("M1_WC2_BACK");ui.Show(CaseFileScreen.Hud);});break;
                    case 17:
                        QuietScene(root);Hit(root,"M1_HALL_DOWN");Hit(root,"M1_HALL_WC");
                        Require(root.Q<Button>("M1_HALL_BED")==null,"Front bedroom rendered in rear view");
                        Shot("09-hall-plan",()=>ui.TurnView());break;
                    case 18:
                        Require(ui.IsReverseView,"Camera did not turn");QuietScene(root);
                        Hit(root,"M1_HALL_BED");Hit(root,"M1_HALL_SHRINE");Hit(root,"fd-turn-view");
                        Require(root.Q<Button>("M1_HALL_WC")==null,"Rear WC rendered in front view");
                        Shot("10-hall-reverse",()=>ui.Interact("M1_HALL_BED"));break;
                    case 19:
                        Require(ui.Session.CurrentRoom.id=="M1_BEDROOM","Bedroom door leads to wrong room");
                        Hit(root,"M1_BED_OUT");QuietScene(root);Shot("11-bedroom-plan",()=>{
                            ui.Session.Restore(new AdventureSession(ui.content).Story.CaptureCheckpoint());
                            ui.Session.Interact("RUSH_INTRO_NEXT");ui.Show(CaseFileScreen.Hud);
                        });break;
                    case 20:
                        Hit(root,"M1_DAY_KEY_PICK");Hit(root,"M1_DAY_CABINET_USE");
                        Require(root.Q<Button>("M1_DAY_NOTE_READ")==null,"Removed note still has a target");
                        ui.Interact("M1_DAY_KEY_PICK");Require(root.Q<Button>("M1_DAY_KEY_PICK")==null,"Collected key remains visible");
                        Shot("12-bedroom-key-collected",()=>{
                            ui.Session.Restore(RushFourVerification.Past(ui.content).Story.CaptureCheckpoint());
                            ui.Session.Interact("M4_PAST_UP");ui.Show(CaseFileScreen.Hud);
                        });break;
                    case 21:
                        Require(ui.Session.CurrentRoom.id=="M4_PAST_HALL","Past hall route failed");
                        Hit(root,"M4_TO_HIDDEN");Hit(root,"M4_PAST_DOWN");QuietScene(root);
                        Shot("13-hall-past-plan",()=>{
                            ui.Session.Restore(RushFourVerification.AtBathroom(ui.content).Story.CaptureCheckpoint());
                            ui.Show(CaseFileScreen.Hud);
                        });break;
                    case 22:
                        Hit(root,"M1_WASH");ui.Interact("M1_WASH");next=EditorApplication.timeSinceStartup+.09;break;
                    case 23:
                        Require(ui.ApparitionPlaying&&root.Q("fd-apparition-M1_MIRROR")!=null,"Mirror flash did not play after washing");
                        Require(root.Q<Button>("M1_MIRROR")==null,"Mirror ghost is an inspectable static target");Shot("14-mirror-flash");break;
                    case 24:
                        Require(!ui.ApparitionPlaying&&root.Q("fd-apparition-M1_MIRROR")==null,"Mirror ghost did not disappear");
                        Require(ui.Session.Story.State.clues.Contains("M1_MIRROR_CLUE"),"Fleeting mirror clue not recorded");
                        Hit(root,"M1_TURN");Require(!string.IsNullOrEmpty(root.Q<Button>("M1_TURN").text),"Turn-around action is invisible");ui.Interact("M1_TURN");break;
                    case 25:
                        Hit(root,"M1_HAND");Require(root.Q<Button>("M1_MIRROR")==null,"Mirror ghost returned");
                        Shot("15-mirror-empty-handprint",()=>{ui.Session.Interact("M1_WC2_BACK");ui.Session.Interact("M1_HALL_WC");ui.Show(CaseFileScreen.Hud);});break;
                    case 26:
                        Require(!ui.ApparitionPlaying&&root.Q<Button>("M1_MIRROR")==null,"Mirror replayed on room revisit");
                        Shot("16-mirror-revisit",()=>{ui.Session.Restore(RushFourVerification.AtMeal(ui.content).Story.CaptureCheckpoint());ui.Show(CaseFileScreen.Hud);});break;
                    case 27:
                        Hit(root,"M1_BOWL_LOOK");Require(root.Q<Button>("M1_MEAL")!=null,"Tray hint missing before bowl event");removedBowlPoint=root.Q<Button>("M1_BOWL_LOOK").worldBound.center;
                        ui.Interact("M1_BOWL_LOOK");break;
                    case 28:DialogFits(root);Shot("17-bowl-pattern",()=>ClickLast(root));break;
                    case 29:
                        Require(root.Q<Button>("M1_BOWL_LOOK")==null&&root.Q<Button>("M1_MEAL")==null,"Vanished bowl or stale tray hint is clickable");
                        for(int n=0;n<4;n++)Hit(root,"M1_RICE_"+n);
                        var picked=root.panel.Pick(removedBowlPoint);
                        while(picked!=null&&!picked.ClassListContains("fd-hotspot"))picked=picked.parent;
                        Require(picked==null,"An old hotspot still covers the vanished bowl");
                        Shot("18-bowl-gone-no-hitbox",()=>{ui.Session.Interact("M1_LIVING_UP");ui.Session.Interact("M1_HALL_DOWN");ui.Show(CaseFileScreen.Hud);});break;
                    case 30:
                        Require(root.Q<Button>("M1_BOWL_LOOK")==null&&root.Q<Button>("M1_MEAL")==null,"Bowl replayed on revisit");
                        ui.Session.Restore(RushFourVerification.BeforeChase(ui.content,false).Story.CaptureCheckpoint());ui.Show(CaseFileScreen.Hud);
                        next=EditorApplication.timeSinceStartup+.12;break;
                    case 31:
                        Require(ui.ApparitionPlaying&&root.Q("fd-apparition-RUSH_STRANGER")!=null,"Mother approach did not play");
                        Require(root.Q<Button>("RUSH_STRANGER")==null,"Mother is an inspectable static person");Shot("19-mother-approach");break;
                    case 32:
                        Require(!ui.ApparitionPlaying&&ui.Session.CurrentRoom.id=="DEMO_CHASE_STAIRS","Mother approach did not start escape");
                        ui.Session.Restore(RushFourVerification.Loop(ui.content).Story.CaptureCheckpoint());ui.Session.Interact("M4_STAIRS_A");ui.Show(CaseFileScreen.Hud);
                        next=EditorApplication.timeSinceStartup+.09;break;
                    case 33:
                        Require(ui.ApparitionPlaying&&root.Q("fd-apparition-M4_FATHER_GLIMPSE")!=null,"M4 fleeting shadow did not play");
                        Require(root.Q<Button>("M4_FATHER_GLIMPSE")==null,"M4 shadow is an inspectable person");Shot("20-stair-glimpse");break;
                    case 34:
                        Require(!ui.ApparitionPlaying,"M4 shadow did not disappear");
                        ui.Session.Interact("M4_STAIRS_B");ui.Session.Interact("M4_STAIRS_A");ui.Show(CaseFileScreen.Hud);break;
                    case 35:
                        Require(!ui.ApparitionPlaying&&root.Q("fd-apparition-M4_FATHER_GLIMPSE")==null,"M4 shadow replayed");
                        Shot("21-loop-no-repeat",()=>{ui.Session.Restore(RushFourVerification.AtBathroom(ui.content).Story.CaptureCheckpoint());ui.Show(CaseFileScreen.Hud);});break;
                    case 36:ui.Interact("M1_WASH");next=EditorApplication.timeSinceStartup+.09;break;
                    case 37:
                        Require(ui.ApparitionPlaying,"Mirror not playing before pause test");ui.Show(CaseFileScreen.Pause);
                        Require(!ui.ApparitionPlaying,"Pause left an apparition running");ui.Show(CaseFileScreen.Hud);break;
                    case 38:
                        Require(!ui.ApparitionPlaying&&root.Q("fd-apparition-M1_MIRROR")==null,"Resuming replayed the mirror event");
                        ui.Session.Restore(ui.Session.Story.CaptureCheckpoint());ui.Show(CaseFileScreen.Hud);break;
                    case 39:
                        Require(!ui.ApparitionPlaying&&root.Q<Button>("M1_MIRROR")==null,"Restoring a save replayed the mirror event");
                        ui.Session.Restore(RushFourVerification.AtBathroom(ui.content).Story.CaptureCheckpoint());
                        ui.Session.Interact("M1_WC2_BACK");ui.Session.Interact("M1_HALL_DOWN");ui.Show(CaseFileScreen.Hud);break;
                    case 40:
                        StairFlight(root,"M1_LIVING_UP");Shot("22-whole-staircase",()=>ui.Interact("M1_LIVING_UP"));break;
                    case 41:
                        Hit(root,"fd-turn-view");
                        ui.Session.Restore(RushFourVerification.Past(ui.content).Story.CaptureCheckpoint());ui.Show(CaseFileScreen.Hud);break;
                    case 42:
                        StairFlight(root,"M4_PAST_UP");ui.Interact("M4_PAST_UP");break;
                    case 43:
                        Hit(root,"fd-turn-view");Hit(root,"M4_TO_HIDDEN");
                        Shot("23-old-hall-turn",()=>ui.TurnView());break;
                    case 44:
                        Require(ui.IsReverseView,"Old hall did not turn");Hit(root,"fd-turn-view");
                        Require(root.Q<Button>("M4_TO_HIDDEN")==null,"Rear door remains clickable when facing front");
                        Shot("24-old-hall-reverse",()=>ui.TurnView());break;
                    case 45:
                        Require(!ui.IsReverseView,"Old hall did not turn back");Hit(root,"M4_TO_HIDDEN");ui.Interact("M4_TO_HIDDEN");break;
                    case 46:
                        Hit(root,"M4_MATCH_OBJECT");Require(root.Q<Button>("M4_CONFIRM")==null,"Conclusion visible before work");
                        Shot("25-rabbit-on-cabinet",()=>ui.Interact("M4_MATCH_OBJECT"));break;
                    case 47:
                        DialogFits(root);ClickLast(root);break;
                    case 48:
                        Require(root.Q<Button>("M4_CONFIRM")==null,"Conclusion visible with only rabbit checked");
                        ui.Session.Interact("M4_HIDDEN_BACK");ui.Session.Interact("M4_PAST_DOWN");
                        ui.Session.Interact("M4_CHECK_EXIT");ui.Session.Interact("M4_CHECK_WINDOW");
                        ui.Session.Interact("M4_PAST_UP");ui.Session.Interact("M4_TO_HIDDEN");ui.Show(CaseFileScreen.Hud);break;
                    case 49:
                        Hit(root,"M4_CONFIRM");Shot("26-conclusion-after-work",()=>ui.Interact("M4_CONFIRM"));break;
                    case 50:
                        Require(root.Q<Button>("M4_CONFIRM")==null,"Conclusion remains after completion");Hit(root,"M4_REST");
                        ui.Session.Restore(RushFourVerification.DayAtMeal(ui.content).Story.CaptureCheckpoint());ui.Show(CaseFileScreen.Hud);break;
                    case 51:
                        QuietScene(root);for(int n=0;n<4;n++)Hit(root,"M1_DAY_RICE_"+n);
                        Require(root.Q<Button>("M1_BOWL_LOOK")==null&&root.Q<Button>("M1_DAY_BOWL_LOOK")==null,"Fifth bowl appears during ordinary day");
                        Require(!ui.Session.Interact("M1_DAY_LIVING_UP").succeeded,"WC stage opened before the meal");
                        Shot("27-ordinary-meal",()=>{
                            foreach(var id in new[]{"M1_DAY_BIA","M1_DAY_BANG","M1_DAY_BAO"}){
                                ui.Session.Interact(id);while(ui.Session.ActiveDialogue!=null)ui.Session.AdvanceDialogue();
                            }
                            ui.Interact("M1_DAY_RICE_0");
                        });break;
                    case 52:
                        Require(ui.Session.Objective.Contains("WC"),"Meal did not advance the displayed objective");
                        StairFlight(root,"M1_DAY_LIVING_UP");ui.Interact("M1_DAY_LIVING_UP");break;
                    case 53:Hit(root,"M1_DAY_HALL_WC");Hit(root,"fd-turn-view");ui.Interact("M1_DAY_HALL_WC");break;
                    case 54:Hit(root,"M1_DAY_WASH");ui.Interact("M1_DAY_WASH");break;
                    case 55:
                        Require(!ui.ApparitionPlaying&&!ui.Session.Story.State.clues.Contains("M1_MIRROR_CLUE"),"Ordinary wash triggered haunting");
                        Shot("28-ordinary-empty-mirror",()=>{ui.Session.Restore(RushFourVerification.OrdinaryDay(ui.content).Story.CaptureCheckpoint());ui.Show(CaseFileScreen.Hud);});break;
                    case 56:
                        Hit(root,"M1_DAY_REST");Require(root.Q<Button>("M1_DAY_NOTE_READ")==null,"Note remains in ordinary bedroom");
                        Shot("29-bedroom-without-note",()=>ui.Interact("M1_DAY_REST"));break;
                    case 57:
                        Require(ui.Session.CurrentRoom.id=="M1_DAYS_LATER","Routine did not reach the time skip");Hit(root,"M1_DAYS_LATER_NEXT");
                        Require(root.Q<Label>(className:"fd-room-narration").worldBound.yMax<root.Q<Button>("M1_DAYS_LATER_NEXT").worldBound.yMin,"Time skip text overlaps continue");
                        Shot("30-days-later",()=>ui.Interact("M1_DAYS_LATER_NEXT"));break;
                    case 58:
                        Require(ui.Session.CurrentRoom.id=="M1_LIVING"&&root.Q<Button>("M1_BOWL_LOOK")!=null,"Later meal missing its fifth bowl");
                        Require(!ui.Session.Interact("M1_LIVING_UP").succeeded,"Later WC stage opened before conversation and bowl");
                        Shot("31-later-meal",()=>{ui.Session.Restore(RushFourVerification.AtEvening(ui.content).Story.CaptureCheckpoint());ui.Show(CaseFileScreen.Hud);});break;
                    case 59:
                        Require(ui.Session.CurrentRoom.id=="M1_LATER","Missing evening break");Hit(root,"M1_NEXT_EVENING");
                        Require(root.Q<Label>(className:"fd-room-narration").worldBound.yMax<root.Q<Button>("M1_NEXT_EVENING").worldBound.yMin,"Evening text overlaps continue");
                        Shot("32-evening-break",()=>ui.Interact("M1_NEXT_EVENING"));break;
                    case 60:
                        Require(ui.Session.CurrentRoom.id=="M1_READY"&&root.Q(className:"fd-night-shade")!=null,"Group invitation is not at night");
                        Hit(root,"M1_END_GROUP");
                        ui.Session.Restore(new AdventureSession(ui.content).Story.CaptureCheckpoint());
                        ui.Session.Interact("RUSH_INTRO_NEXT");ui.Session.Interact("M1_DAY_KEY_PICK");ui.Session.SelectItem("M1_KEY");
                        ui.Session.Interact("M1_DAY_CABINET_USE");ui.Session.Interact("M1_DAY_PUT_CLOTHES");ui.Show(CaseFileScreen.Hud);break;
                    case 61:
                        Hit(root,"M1_DAY_PACK");Require(root.Q<Label>("objective-title").text.Contains("trên bàn"),"Unpack hint points away from desk");
                        Shot("33-books-on-desk",()=>ui.Interact("M1_DAY_PACK"));break;
                    case 62:
                        Require(root.Q<Button>("M1_DAY_PACK")==null,"Completed unpack task remains clickable");
                        Shot("34-books-finished",()=>{
                            ui.Session.Restore(RushFourVerification.AtBathroom(ui.content).Story.CaptureCheckpoint());
                            ui.Session.Interact("M1_WASH");ui.Session.Interact("M1_MIRROR");
                            ui.Session.Interact("M1_WC2_BACK");ui.Session.Interact("M1_HALL_BED");ui.Show(CaseFileScreen.Hud);
                        });break;
                    case 63:
                        Require(root.Q<Button>("M1_PACK")==null,"Old unpack target remains after the bowl");
                        Require(root.Q<Label>("objective-title").text.Contains("WC"),"Bedroom does not explain the unfinished WC task");
                        Shot("35-bedroom-next-step",()=>{ui.Session.Interact("M1_BED_OUT");ui.Session.Interact("M1_HALL_WC");ui.Show(CaseFileScreen.Hud);});break;
                    case 64:
                        Hit(root,"M1_TURN");Require(root.Q<Button>("M1_TURN").text.Contains("Quay lại"),"Missing explicit turn-around action");
                        Shot("36-visible-turn-around",()=>ui.Interact("M1_TURN"));break;
                    case 65:
                        Hit(root,"M1_HAND");Require(root.Q<Label>("objective-title").text.Contains("dấu bàn tay"),"Missing handprint direction");
                        Shot("37-handprint-next-step",()=>ui.Interact("M1_HAND"));break;
                    case 66:DialogFits(root);ClickLast(root);break;
                    case 67:ui.Session.Interact("M1_WC2_BACK");ui.Session.Interact("M1_HALL_BED");ui.Show(CaseFileScreen.Hud);break;
                    case 68:
                        Hit(root,"M1_SLEEP");Require(root.Q<Button>("M1_SLEEP").text.Contains("Nghỉ"),"Sleep action is invisible");
                        Require(root.Q<Label>("objective-title").text.Contains("Nghỉ"),"Bedroom does not show the next step");
                        Shot("38-visible-sleep-action",()=>{ui.Session.Restore(new AdventureSession(ui.content).Story.CaptureCheckpoint());ui.Show(CaseFileScreen.MainMenu);});break;
                    case 69:
                        ui.Session.Interact("RUSH_INTRO_NEXT");ui.Show(CaseFileScreen.Hud);break;
                    case 70:
                        Require(root.Q("gameplay-view").resolvedStyle.backgroundImage.sprite==ui.Session.CurrentRoom.presentBackground,"Closed cabinet not rendered before key");
                        Hit(root,"M1_DAY_BEDROOM_LIGHT_SWITCH");
                        Shot("39-cabinet-integrated-lock",()=>ui.Interact("M1_DAY_BEDROOM_LIGHT_SWITCH"));break;
                    case 71:
                        Require(ui.Session.IsRoomLightOff&&root.Q("fd-room-lights-off")!=null,"Switch did not dim bedroom");
                        Hit(root,"M1_DAY_BEDROOM_LIGHT_SWITCH");
                        Shot("40-switch-off",()=>{
                            ui.Session.Restore(ui.Session.Story.CaptureCheckpoint());ui.Show(CaseFileScreen.Hud);
                        });break;
                    case 72:
                        Require(root.Q("fd-room-lights-off")!=null,"Restored switch no longer dims room");
                        ui.Interact("M1_DAY_BEDROOM_LIGHT_SWITCH");break;
                    case 73:
                        Require(!ui.Session.IsRoomLightOff&&root.Q("fd-room-lights-off")==null,"Switch did not restore light");
                        ui.Interact("M1_DAY_KEY_PICK");ui.Session.SelectItem("M1_KEY");ui.Interact("M1_DAY_CABINET_USE");break;
                    case 74:
                        Require(root.Q("gameplay-view").resolvedStyle.backgroundImage.sprite==ui.Session.CurrentRoom.changedBackground,"Key failed to display opened door and inner lock");
                        Require(root.Q<Button>("M1_DAY_CABINET_USE")==null,"Old locked hitbox remains after opening");
                        Shot("41-cabinet-open-latch",()=>{
                            ui.Session.Interact("M1_DAY_PUT_CLOTHES");ui.Session.Interact("M1_DAY_PACK");ui.Session.Interact("M1_DAY_BED_OUT");
                            ui.Session.Interact("M1_DAY_HALL_BED");ui.Session.Restore(ui.Session.Story.CaptureCheckpoint());ui.Show(CaseFileScreen.Hud);
                        });break;
                    case 75:
                        Require(root.Q("gameplay-view").resolvedStyle.backgroundImage.sprite==ui.Session.CurrentRoom.backgroundStates.Last().background,"Revisit/save lost the tidy room");
                        Hit(root,"M1_DAY_BEDROOM_LIGHT_SWITCH");QuietScene(root);
                        Shot("42-cabinet-open-restored",()=>{ui.Session.Restore(new AdventureSession(ui.content).Story.CaptureCheckpoint());ui.Show(CaseFileScreen.MainMenu);});break;
                    case 76:
                        ui.Session.Interact("RUSH_INTRO_NEXT");ui.Session.Interact("M1_DAY_KEY_PICK");ui.Session.SelectItem("M1_KEY");
                        ui.Session.Interact("M1_DAY_CABINET_USE");ui.Show(CaseFileScreen.Hud);break;
                    case 77:
                        Hit(root,"M1_DAY_PUT_CLOTHES");Require(root.Q<Button>("M1_DAY_PACK")==null,"Books enabled before clothes");
                        Require(root.Q<Label>("objective-title").text.Contains("quần áo trên giường"),"Clothing direction missing");
                        Shot("43-open-before-storing-clothes",()=>ui.Interact("M1_DAY_PUT_CLOTHES"));break;
                    case 78:
                        Require(root.Q<Button>("M1_DAY_PUT_CLOTHES")==null,"Clothes remain clickable after storing");
                        Require(root.Q("gameplay-view").resolvedStyle.backgroundImage.sprite==ui.Session.CurrentRoom.backgroundStates[0].background,"Storing clothes did not change art");
                        Require(!root.Q<Label>(className:"fd-feedback").text.Contains("giáo trình"),"Clothing action claims to store books");
                        Shot("44-clothes-in-wardrobe",()=>{ui.Session.Restore(ui.Session.Story.CaptureCheckpoint());ui.Show(CaseFileScreen.Hud);});break;
                    case 79:
                        Hit(root,"M1_DAY_PACK");Require(root.Q<Button>("M1_DAY_PUT_CLOTHES")==null,"Save respawned clothing pile");
                        Require(root.Q<Label>("objective-title").text.Contains("giáo trình"),"Book direction missing after clothing");
                        Shot("45-desk-before-arranging-books",()=>ui.Interact("M1_DAY_PACK"));break;
                    case 80:
                        Require(root.Q<Button>("M1_DAY_PACK")==null,"Arranged books remain clickable");
                        Require(root.Q("gameplay-view").resolvedStyle.backgroundImage.sprite==ui.Session.CurrentRoom.backgroundStates.Last().background,"Arranging books did not change art");
                        Require(root.Q<Label>(className:"fd-feedback").text.Contains("giáo trình trên bàn")&&!root.Q<Label>(className:"fd-feedback").text.Contains("tủ"),"Books described as stored in wardrobe");
                        Shot("46-desk-books-arranged",()=>{ui.Session.Interact("M1_DAY_BED_OUT");ui.Session.Interact("M1_DAY_HALL_BED");ui.Session.Restore(ui.Session.Story.CaptureCheckpoint());ui.Show(CaseFileScreen.Hud);});break;
                    case 81:
                        Require(root.Q("gameplay-view").resolvedStyle.backgroundImage.sprite==ui.Session.CurrentRoom.backgroundStates.Last().background,"Revisit/restore lost arranged books");
                        Require(root.Q<Button>("M1_DAY_PUT_CLOTHES")==null&&root.Q<Button>("M1_DAY_PACK")==null,"Finished chores respawned");
                        Hit(root,"M1_DAY_BEDROOM_LIGHT_SWITCH");Shot("47-tidy-room-restored",()=>ui.Interact("M1_DAY_BEDROOM_LIGHT_SWITCH"));break;
                    case 82:
                        Require(root.Q("fd-room-lights-off")!=null,"Room states broke wall switch");
                        ui.Session.Restore(new AdventureSession(ui.content).Story.CaptureCheckpoint());ui.Show(CaseFileScreen.MainMenu);break;
                    default:File.WriteAllText(Path.Combine(Output,"ui-checks.json"),JsonUtility.ToJson(report,true));Debug.Log("RUSH_UI_VERIFIED: "+report.passed.Count+" phases passed. "+Output);Stop();return;
                }
                report.passed.Add("UI phase "+phase);phase++;
            }catch(Exception ex){ScreenCapture.CaptureScreenshot(Path.Combine(Output,"failed-phase-"+phase+".png"));report.failed.Add("UI phase "+phase+": "+ex.Message);File.WriteAllText(Path.Combine(Output,"ui-checks.json"),JsonUtility.ToJson(report,true));Debug.LogException(ex);Stop();}
        }
        static void QuietScene(VisualElement root)
        {
            Require(root.Q(className:"fd-room-note")==null,"Chapter banner covers the scene");
            var stage=root.Q("gameplay-view");
            Require(stage.Query<Label>(className:"fd-scene-label").ToList().Count==0 &&
                stage.Query<Label>(className:"fd-exit-label").ToList().Count==0,"Scene captions still present");
            foreach(var target in stage.Query<Button>(className:"fd-quiet-hotspot").ToList())
                Require(string.IsNullOrEmpty(target.text)&&string.IsNullOrEmpty(target.tooltip),"Name or tooltip on "+target.name);
        }
        static void Hit(VisualElement root,string id)
        {
            var b=root.Q<Button>(id);Require(b!=null,"Missing button "+id);var point=b.worldBound.center;
            var picked=root.panel.Pick(point);var blocker=picked;while(picked!=null&&picked!=b)picked=picked.parent;
            Require(picked==b,"Blocked hotspot "+id+" by "+(blocker==null?"nothing":blocker.name+" "+blocker.GetType().Name)+" at "+point+" target="+b.worldBound+" root="+root.worldBound);
        }
        static void StairFlight(VisualElement root,string id)
        {
            var stage=root.Q("gameplay-view").worldBound;
            var button=root.Q<Button>(id);Require(button!=null,"Missing stair travel "+id);
            // Test the upper, middle and lower ends, away from the inventory and HUD.
            foreach(var at in new[]{new Vector2(.715f,.20f),new Vector2(.83f,.49f),new Vector2(.985f,.84f)}){
                var point=new Vector2(stage.xMin+stage.width*at.x,stage.yMin+stage.height*at.y);
                var picked=root.panel.Pick(point);var first=picked;while(picked!=null&&picked!=button)picked=picked.parent;
                Require(picked==button,"Stair flight blocked: "+id+" at "+at+" by "+first?.name);
            }
        }
        static void DialogFits(VisualElement root)
        {
            var card=root.Q(className:"fd-card");var body=card?.Q<Label>(className:"fd-dialogue-body");var button=card?.Query<Button>().ToList().LastOrDefault();
            Require(card!=null&&body!=null&&button!=null,"Missing dialogue UI");
            Require(body.worldBound.yMax<=button.worldBound.yMin+2,"Text overlaps continue button");
            Require(button.worldBound.yMax<=card.worldBound.yMax+2&&card.worldBound.xMin>=root.worldBound.xMin&&card.worldBound.xMax<=root.worldBound.xMax+2,"Dialogue outside screen");
        }
        static void ClickLast(VisualElement root)
        {
            var button=root.Q(className:"fd-card").Query<Button>().ToList().Last();button.Focus();
            using(var evt=NavigationSubmitEvent.GetPooled()){evt.target=button;button.SendEvent(evt);}
        }
        static void Shot(string name,Action after=null){ScreenCapture.CaptureScreenshot(Path.Combine(Output,name+".png"));afterCapture=after;}
        static void Require(bool ok,string text){if(!ok)throw new InvalidOperationException(text);}
    }
}
