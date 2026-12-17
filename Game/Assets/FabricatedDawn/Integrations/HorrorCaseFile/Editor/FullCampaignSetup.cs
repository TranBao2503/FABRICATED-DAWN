using System;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace FabricatedDawn.CaseFile.Editor
{
    public static class FullCampaignSetup
    {
        static T Read<T>(string path) where T : UnityEngine.Object =>
            AssetDatabase.LoadAssetAtPath<T>(path) ?? throw new IOException(path);

        public static void Configure()
        {
            var game = Read<AdventureCampaignDefinition>(CampaignSetup.CampaignPath);
            if (game.chapters.Length != 9) throw new InvalidOperationException("Expected Opening + 8 chapters");
            CampaignSetup.ConfigureBuild(game);
            var content = game.CreateContent();
            try
            {
                foreach (string choice in new[] { "M5_CHOICE_RETURN", "M5_CHOICE_LEAVE", "M5_CHOICE_HARM" })
                {
                    var session = RushFourVerification.Past(content);
                    Route(session, EndFour);
                    var path = Five.Replace("M5_CHOICE_LEAVE", choice == "M5_CHOICE_HARM" ? "@M5_WARD_CHARM " + choice : choice);
                    Route(session, path);
                    Route(session, Six);
                    var store = new CheckpointStore(Path.Combine(Path.GetTempPath(), "FabricatedDawn-Full", Guid.NewGuid().ToString("N"), "test.json"), content.contentId);
                    store.Save(session);
                    var restored = new AdventureSession(content);
                    store.Load(restored);
                    var state = restored.Story.State;
                    if (session.CaptureCheckpoint() != restored.CaptureCheckpoint() || !state.choices.Contains(choice) ||
                        state.childHarmed != (choice == "M5_CHOICE_HARM") || state.sanctuary != SanctuaryPhase.Broken ||
                        state.chapter != 7 || !state.inventory.Any(i=>i.id=="M5_CASSETTE")) throw new Exception(choice);
                    Debug.Log("FULL_CHOICE_PASS " + choice);
                }
            }
            finally { UnityEngine.Object.DestroyImmediate(content); }
            CampaignVerification.Verify();
        }

        internal const string EndFour = "M4_PAST_UP M4_TO_HIDDEN M4_MATCH_OBJECT M4_HIDDEN_BACK M4_PAST_DOWN M4_CHECK_EXIT M4_CHECK_WINDOW M4_PAST_UP M4_TO_HIDDEN M4_CONFIRM M4_REST M4_TO_M5";
        internal const string Five = "M5_PICK_SHARD_1 M5_PICK_SHARD_2 M5_PAST_BOWL_BALL M5_KITCHEN_EXIT M5_LIVING_UP " +
            "M5_TO_CHILD_ROOM M5_PICK_SHARD_3 M5_MERGE_SHARDS M5_RED_BALL M5_FOLDED_CLOTH M5_PLACE_DRAWING M5_OPEN_TOY_BOX " +
            "M5_READ_TOY_BOX M5_CHOICE_LEAVE M5_CHILD_BACK M5_TO_STUDY M5_CHECK_CALENDAR M5_CHECK_OLD_PHOTO M5_UNLOCK_DRAWER " +
            "M5_READ_HUSBAND_SECRET M5_TAKE_LETTER M5_TAKE_CASSETTE M5_HIDE_AND_FLEE M5_CHASE_TO_SHRINE " +
            "M5_TO_SHRINE_SAFE M5_EXAMINE_CLUES_IN_SHRINE M5_TO_M6_DREAM";
        internal const string Six = "M6_REVIEW_AND_REST M6_DREAM_VOICE M6_HEAR_DREAM_WORDS M6_MAP_WALL M6_VIEW_MARKED_MAP " +
            "M6_SHRINE_BREACH M6_READ_BREACH_TRACE M6_DODGE_FIRST_STRIKE M6_LEAVE_SHRINE_TO_M7_TARGET M6_NO_SAFE_ROOM M6_TO_M7";

        internal static void Route(AdventureSession s, string path)
        {
            foreach (var id in path.Split(' '))
            {
                if (id.StartsWith("@"))
                {
                    if (!s.SelectItem(id.Substring(1))) throw new InvalidOperationException(id);
                    continue;
                }
                var result = s.Interact(id);
                if (result.evidencePuzzle != null)
                    result = id switch
                    {
                        "M5_MERGE_SHARDS" => s.SubmitEvidence(id, new[] { "M5_SHARD_1", "M5_SHARD_2", "M5_SHARD_3" }, Array.Empty<string>()),
                        "M6_MAP_WALL" => s.SubmitEvidence(id, new[] { "M6_HIDDEN_WALL" }, new[] { "M6_DREAM_WORDS_CLUE" }),
                        _ => throw new InvalidOperationException("Unexpected evidence puzzle: " + id)
                    };
                if (!result.succeeded) throw new InvalidOperationException(id + " " + result.message);
                while (s.ActiveDialogue != null) s.AdvanceDialogue();
            }
        }
    }
}
