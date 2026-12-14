using System;
using System.Collections;
using System.Linq;
using UnityEngine;
using UnityEngine.UIElements;

namespace FabricatedDawn.CaseFile.Editor
{
    internal static class LockPickPlayVerification
    {
        private const string Hotspot = "M7_ARCHIVE_LOCK";
        private const string Puzzle = "M7_ARCHIVE_UNLOCKED";
        private const string Horror = "horror:H7_ARCHIVE_DRAWER";
        internal static event Action<string, CaseFileAdventureUI> CapturePoint;
        internal static void Capture(string point, CaseFileAdventureUI ui) => CapturePoint?.Invoke(point, ui);

        internal static IEnumerator Tour(CaseFileAdventureUI ui, VisualElement root, Action<string> pass, bool testAudio)
        {
            var session = ui.Session;
            var definition = (LockPickDefinition)session.CurrentRoom.hotspots.Single(x => x.id == Hotspot).minigame;
            Require(root.Q("fd-lock-pick") != null && definition.pins.Length == 4 &&
                root.Q("M7_ARCHIVE_INDEX") == null && Mask() == 0, "The cabinet or its contents opened with one click.");
            var fixture = new AdventureSession(session.Content);
            var withoutTool = CheckpointCodec.Restore(session.CaptureCheckpoint());
            withoutTool.inventory.RemoveAll(item => item.id == "M7_STUDY_KEY");
            fixture.Restore(CheckpointCodec.Capture(withoutTool));
            Require(!fixture.Interact(Hotspot).succeeded && !fixture.Story.State.solvedPuzzles.Contains(Puzzle),
                "The lock can be entered without the hairpin.");
            pass("The lock needs the hairpin from the tin liner. The pencil is rejected without being consumed.");
            Capture("01-locked", ui);

            Lift(0, definition.pins[0].seat);
            Require(Mask() == 0 && IsReleased(0), "A pin held without tension.");
            Turn();
            if (testAudio)
            {
                Require(ui.GetComponents<AudioSource>().Any(source => !source.loop && source.isPlaying && source.volume > 0),
                    "No audible source was playing after engaging the lever.");
                pass("The mechanical cue runs on an unmuted Unity AudioSource.");
            }
            Lift(2, definition.pins[2].seat);
            Require(Mask() == 0 && IsReleased(2), "The dependent pin crossed its physical stop early.");
            Lift(0, .99f);
            Require(Mask() == 0 && IsReleased(0) && !session.Horror.Has(Horror),
                "Lifting too far latched the pin or triggered horror.");
            pass("No tension, a blocked pin and oversetting each let the pin fall without spending the tool.");

            Seat(0);
            Require(Mask() == 1 && root.Q("fd-lock-pin-0").ClassListContains("fd-lock-pin-seated"), "A seated pin did not visibly hold.");
            yield return null;
            Capture("02-first-pin", ui);
            ClickBack();
            if (testAudio) Chapter07PlayVerification.SilenceAndReduce(ui, root);
            ui.Show(CaseFileScreen.Pause);
            Submit(root, "menu-item-03");
            Submit(root, Hotspot);
            yield return null;
            Require(Mask() == 1 && root.Q("fd-lock-pin-0").ClassListContains("fd-lock-pin-seated") &&
                !root.Q("fd-lock-lever").ClassListContains("fd-lock-lever-held"), "Continue lost a pin or carried over the tool's grip.");
            pass("Continue restores seated pins from disk while the lever is released.");

            var badSave = CheckpointCodec.Restore(session.CaptureCheckpoint());
            badSave.lockPicks.Single(x => x.puzzleId == Puzzle).seatedPins = 1 << 2;
            try
            {
                fixture.Restore(CheckpointCodec.Capture(badSave));
                throw new InvalidOperationException("An impossible pin order passed checkpoint validation.");
            }
            catch (ArgumentException) { }

            Turn();
            Seat(1);
            Seat(2);
            yield return null;
            Capture("03-three-pins", ui);
            Seat(3);
            Require(Mask() == 15 && session.Story.State.solvedPuzzles.Contains(Puzzle) &&
                session.Story.State.completedEvents.Contains("interaction:" + Hotspot), "Four seated pins did not complete the original puzzle.");
            Require(!session.Horror.Has(Horror) && root.Q("fd-horror-caption") == null &&
                session.Story.State.pendingHorrorEvents.Contains("H7_ARCHIVE_DRAWER"), "Horror did not wait for the close-up to close.");
            pass("With sound at zero, the shear-line glint is enough to seat all four pins. Horror remains pending while the lock is open.");

            yield return null;
            Capture("04-unlocked", ui);
            ClickBack();
            Require(session.Horror.Has(Horror) && root.Q(Hotspot) == null && root.Q("M7_ARCHIVE_INDEX") != null,
                "The filing cabinet did not reveal its folder index and cue upon exiting.");
            var old = CheckpointCodec.Restore(session.CaptureCheckpoint());
            old.lockPicks.Clear();
            fixture.Restore(CheckpointCodec.Capture(old));
            var cabinet = fixture.CurrentRoom.hotspots.Single(x => x.id == Hotspot);
            Require(!fixture.IsVisible(cabinet) && fixture.Story.State.solvedPuzzles.Contains(Puzzle),
                "An older checkpoint with an open cabinet needs to pick it again.");
            pass("Solving the lock opens the existing cabinet once and leaves legacy unlocked saves unlocked.");

            int Mask() => session.Story.State.lockPicks?.Find(saved => saved.puzzleId == Puzzle)?.seatedPins ?? 0;
            bool IsReleased(int pin) => !root.Q("fd-lock-pin-" + pin).ClassListContains("fd-lock-pin-seated");
            void Turn() => WoodBoxPlayVerification.Drag(root, "fd-lock-work", "fd-lock-lever",
                new Vector2(.22f, .60f), new Vector2(0, 75));
            void Seat(int index) => Lift(index, definition.pins[index].seat,
                () => Require(root.Q("fd-lock-pin-" + index).ClassListContains("fd-lock-pin-aligned"),
                    "The collar did not brighten at the valid lift."));
            void Lift(int index, float amount, Action inspect = null)
            {
                float travel = root.Q("fd-lock-housing").layout.height * .246f;
                WoodBoxPlayVerification.Drag(root, "fd-lock-work", "fd-lock-grip-" + index,
                    new Vector2(.50f, .57f), new Vector2(0, -travel * amount), inspect);
            }
            void ClickBack() => WoodBoxPlayVerification.Click(root, "fd-lock-back");
        }

        private static void Submit(VisualElement root, string id)
        {
            var button = root.Q<Button>(id);
            Require(button != null && button.enabledInHierarchy, "Unavailable button: " + id);
            using var submit = NavigationSubmitEvent.GetPooled();
            submit.target = button;
            button.SendEvent(submit);
        }

        private static void Require(bool ok, string message)
        {
            if (!ok) throw new InvalidOperationException(message);
        }
    }
}
