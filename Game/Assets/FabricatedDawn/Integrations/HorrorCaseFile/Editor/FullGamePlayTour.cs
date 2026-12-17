using System;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace FabricatedDawn.CaseFile.Editor
{
    // Play Mode: never replace the live session with a chapter fixture.
    public static class FullGamePlayTour
    {
        internal static bool Active;
        const string Flag = "FabricatedDawn.FullGamePlay";
        static int step;
        static string expected;
        static readonly string[] Routes = {
            "",
            "M1_DAY_KEY_PICK @M1_KEY M1_DAY_CABINET_USE M1_DAY_PUT_CLOTHES M1_DAY_PACK M1_DAY_BED_OUT M1_DAY_HALL_DOWN M1_DAY_BIA M1_DAY_BANG M1_DAY_BAO M1_DAY_RICE_0 M1_DAY_LIVING_KITCHEN M1_DAY_COOK M1_DAY_KITCHEN_BACK M1_DAY_LIVING_UP M1_DAY_HALL_WC M1_DAY_WASH M1_DAY_WC2_BACK M1_DAY_HALL_SHRINE M1_DAY_SHRINE_SIGN M1_DAY_SHRINE_BACK M1_DAY_HALL_BED M1_DAY_REST M1_DAYS_LATER_NEXT M1_BIA M1_BANG M1_BAO M1_BOWL_LOOK M1_LIVING_UP M1_HALL_WC M1_WASH M1_MIRROR M1_TURN M1_HAND M1_WC2_BACK M1_HALL_BED M1_SLEEP M1_NIGHT_OUT M1_FLOAT M1_NIGHT_TO_WC M1_NIGHT_WASH M1_NIGHT_RETURN M1_BALLOON_RETURN M1_RETURN_BED M1_NEXT_EVENING M1_END_GROUP",
            "DEMO_GAME_BEGIN DEMO_CORNER_HOTSPOT_1 DEMO_CORNER_HOTSPOT_2 DEMO_CORNER_HOTSPOT_3 DEMO_CORNER_HOTSPOT_4 DEMO_RUN DEMO_ESCAPE_DOWN DEMO_ESCAPE_UP DEMO_ESCAPE_SHRINE RUSH_MANAGER",
            "M3_READ_LEASE M3_HOME_PHONE M3_CALL_FAMILY M3_CALL_GRANDMA M3_PHONE_BACK M3_HOME_STREET M3_ASK_NEIGHBOR M3_STREET_SHOP M3_ASK_ELDER M3_TAKE_WARD M3_BUY_INCENSE M3_BUY_MATCHES M3_BUY_BATTERIES M3_SHOP_BACK M3_STREET_HOME M3_HOME_BOARD M3_FACT_CRIME M3_FACT_HIDDEN M3_FACT_KIN M3_COMPARE M3_BOARD_BACK M3_HOME_PACK M3_TAKE_SIDEKEY M3_PACK_GROUP",
            "M4_MARK_A M4_STAIRS_A M4_MARK_B M4_ROUTE_B @RUSH_SIDEKEY M4_UNLOCK M4_OPEN_DOOR " + BeforeExit(FullCampaignSetup.EndFour),
            BeforeExit(FullCampaignSetup.Five),
            BeforeExit(FullCampaignSetup.Six)
        };
        static string BeforeExit(string route) => route.Substring(0, route.LastIndexOf(' '));
        static readonly string[] Exits = { "RUSH_INTRO_NEXT","M1_TO_M2","RUSH_TO_M3","M3_LEAVE","M4_TO_M5","M5_TO_M6_DREAM","M6_TO_M7" };

        public static void Run()
        {
            if (!Application.isBatchMode) throw new InvalidOperationException("Batchmode only");
            EditorSceneManager.OpenScene(CampaignSetup.OpeningScene);
            SessionState.SetBool(Flag, true);
            Chapter07PlayVerification.StartFullGame();
        }

        internal static bool Begin()
        {
            Active = SessionState.GetBool(Flag, false);
            SessionState.EraseBool(Flag);
            step = 0;
            expected = null;
            return Active;
        }

        internal static bool Advance(CaseFileAdventureUI ui, string directory, Action<string> pass)
        {
            if (ui.chapter.number != step) return false;
            if (step == 0)
            {
                ui.UseVerificationCheckpointDirectory(directory);
                ui.BeginCurrentChapter();
            }
            var session = ui.Session;
            if (Path.GetDirectoryName(ui.CheckpointPath) != directory || ui.standaloneChapterPreview)
                throw new Exception("Not an isolated campaign session");
            if (step > 0)
            {
                if (session.CaptureCheckpoint() != expected) throw new Exception("Transfer mismatch " + step);
                if (step >= 5)
                {
                    var disk = new AdventureSession(ui.content);
                    new CheckpointStore(ui.CheckpointPath, ui.content.contentId).Load(disk);
                    if (disk.CaptureCheckpoint() != expected) throw new Exception("Checkpoint mismatch " + step);
                }
                pass($"Chapter {step}: scene and complete transferred state match");
                Debug.Log($"FULL_ENTRY {step} {session.CurrentRoom.id} items={session.Story.State.inventory.Count} clues={session.Story.State.clues.Count}");
            }
            if (step == 7)
            {
                CheckHistory(session.Story.State);
                CampaignPlayVerification.VerifyEarlierChapterUi(ui);
                pass("Chapter 7 renders inventory and journal history earned in Chapters 1–6.");
                return true;
            }
            if (step > 0) FullCampaignSetup.Route(session, Routes[step]);
            ui.Show(CaseFileScreen.Hud);
            ui.Interact(Exits[step]);
            if (session.CurrentRoom.id != ui.campaign.chapters[step+1].entryRoomId)
                throw new Exception("Transition blocked: " + Exits[step]);
            expected = session.CaptureCheckpoint();
            step++;
            return false;
        }

        internal static void CheckHistory(StoryState state)
        {
            if (!state.choices.Contains("rescue:DEMO_ESCAPE_DOWN") || !state.choices.Contains("M5_CHOICE_LEAVE") ||
                state.childHarmed || state.protectionCharges != 0 || state.sanctuary != SanctuaryPhase.Broken ||
                !new[]{"M1_ROUTE_CLUE","M5_CHOICE_LEAVE_CLUE","M6_BREACH_CLUE"}.All(state.clues.Contains) ||
                !state.solvedPuzzles.Contains("M6_BREACH_ESCAPED") ||
                !new[]{"RUSH_WARD","M5_HUSBAND_LETTER","M5_CASSETTE"}.All(id=>state.inventory.Any(i=>i.id==id)))
                throw new Exception("Earlier chapter progress changed");
        }
    }
}
