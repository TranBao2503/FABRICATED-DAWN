using System;
using System.Collections;
using System.Linq;
using UnityEditor;
using UnityEngine;
using UnityEngine.UIElements;

namespace FabricatedDawn.CaseFile.Editor
{
    internal static class WoodBoxPlayVerification
    {
        private const string Box = "M7_WOOD_BOX";
        private const string Horror = "horror:H7_WOOD_BOX_OPEN";
        internal static event Action<string, CaseFileAdventureUI> CapturePoint;

        internal static IEnumerator Tour(CaseFileAdventureUI ui, VisualElement root, Action<string> pass)
        {
            var session = ui.Session;
            var config = session.Content.woodBox;
            Require(config != null && session.Objective == "Tìm cách mở chiếc hộp sơn hoa trên tủ." &&
                root.Q("M7_LOG") == null && !session.Interact("M7_LOG").succeeded,
                "The notebook was available before the lock or the objective was stale.");
            string beforeBox = session.CaptureCheckpoint();
            CapturePoint?.Invoke("01-room", ui);

            Click(root, Box);
            yield return null;
            CapturePoint?.Invoke("02-front", ui);
            Require(root.Q("fd-box-rails-frame") == null && root.Q("fd-box-hint").resolvedStyle.display == DisplayStyle.None,
                "Rails or hints were exposed too early.");
            Click(root, "fd-box-latch");
            Require(session.WoodBoxProgress.stage == WoodBoxStage.Inspect, "The plaque opened before the arrow.");

            Drag(root, "fd-box-view", new Vector2(.50f, .25f), new Vector2(120, 0));
            yield return null;
            Require(session.WoodBoxProgress.view == 1, "The mouse drag did not turn the box.");
            CapturePoint?.Invoke("03-side", ui);
            Drag(root, "fd-box-view", new Vector2(.50f, .25f), new Vector2(120, 0));
            yield return null;
            Require(session.WoodBoxProgress.view == 2, "The underside did not become available.");
            var picture = root.Q("fd-box-view");
            using (var wheel = WheelEvent.GetPooled(new Event { type = EventType.ScrollWheel, delta = new Vector2(0, -5) }))
            {
                wheel.target = picture;
                picture.SendEvent(wheel);
            }
            Require(picture.style.scale.value.value.x > 1, "The close-up did not zoom.");
            yield return null;
            CapturePoint?.Invoke("04-bottom", ui);
            Click(root, "fd-box-mark");
            Require(session.WoodBoxProgress.markSeen, "The engraved arrow was not recorded.");
            Drag(root, "fd-box-view", new Vector2(.50f, .25f), new Vector2(120, 0));
            yield return null;
            Click(root, "fd-box-latch");
            Require(session.WoodBoxProgress.stage == WoodBoxStage.Inspect, "The plaque opened without the source note.");
            Click(root, "fd-box-back");
            yield return null;

            Submit(root, "M7_CARE_EXIT");
            Submit(root, "M7_TO_STUDY");
            yield return null;
            Click(root, "M7_BOX_NOTE_LOOK");
            yield return null;
            var page = root.Q<Label>("fd-document-copy");
            Require(page?.text.Contains("mũi tên") == true && page.text.Contains("bản lề") &&
                !session.Story.State.clues.Contains(config.sourceClue), "Missing instructions or the note was automatically recorded.");
            CapturePoint?.Invoke("05-note", ui);
            Chapter07PlayVerification.Observe(root, config.sourceClue);
            Submit(root, "fd-observation-close");
            Submit(root, "M7_STUDY_EXIT");
            Submit(root, "fd-turn-view");
            Submit(root, "M7_LANDING_CARE");
            Submit(root, Box);
            yield return null;
            Click(root, "fd-box-latch");
            yield return null;
            Require(session.Story.State.clues.Contains(config.sourceClue) && session.WoodBoxProgress.stage == WoodBoxStage.Sliding,
                "The arrow and recorded note did not unlock the rail mechanism.");
            pass("P7.1 requires inspecting the underside and recording the separate study note before seeing the rails.");
            CapturePoint?.Invoke("06-sliding", ui);

            var help = root.Q<Toggle>("fd-box-help-toggle");
            help.value = true;
            for (int level = 0; level < 3; ++level)
            {
                Submit(root, "fd-box-hint");
                Require(root.Q<Label>("fd-box-message").text == config.slidingHints[level], "Incorrect hint level.");
            }
            help.value = false;
            Require(root.Q("fd-box-hint").resolvedStyle.display == DisplayStyle.None, "Hints did not turn off.");
            Drag(root, "fd-box-rail-0", new Vector2(.50f, .50f), new Vector2(-660, 0));
            Require(session.WoodBoxProgress.positions[0] == 3 && session.WoodBoxProgress.stage == WoodBoxStage.Sliding,
                "The main rail passed through a blocker.");
            Drag(root, "fd-box-rail-1", new Vector2(.57f, .50f), new Vector2(125, 0));
            yield return null;
            Require(session.WoodBoxProgress.positions[1] == 3, "The lower rail did not slide.");
            Click(root, "fd-box-back");
            ReopenFromCheckpoint(ui, root);
            yield return null;
            Require(session.WoodBoxProgress.stage == WoodBoxStage.Sliding &&
                session.WoodBoxProgress.positions.SequenceEqual(new[] { 3, 3, 0, 1 }), "The checkpoint lost a rail position.");
            Drag(root, "fd-box-rail-2", new Vector2(.50f, .50f), new Vector2(0, 245));
            yield return null;
            Drag(root, "fd-box-rail-3", new Vector2(.50f, .50f), new Vector2(0, 125));
            yield return null;
            Drag(root, "fd-box-rail-0", new Vector2(.50f, .50f), new Vector2(-610, 0));
            yield return null;
            yield return null;
            Require(session.WoodBoxProgress.stage == WoodBoxStage.Petals, "The unobstructed main rail did not leave the frame.");
            pass("The rails stop at collisions. Four legal drags release the lock. Continue kept the partway rail positions.");
            CapturePoint?.Invoke("07-petals", ui);

            Drag(root, "fd-box-lift", new Vector2(.50f, .50f), new Vector2(0, -125));
            Require(session.WoodBoxProgress.stage == WoodBoxStage.Petals, "The lid lifted before releasing the petals.");
            Click(root, "fd-box-petal-0");
            Click(root, "fd-box-petal-2");
            Require(session.WoodBoxProgress.petalsPressed == 0 && session.WoodBoxProgress.stage == WoodBoxStage.Petals,
                "A wrong petal unlocked the lid or reset the rails.");
            Click(root, "fd-box-petal-0");
            Click(root, "fd-box-back");
            ReopenFromCheckpoint(ui, root);
            yield return null;
            Require(session.WoodBoxProgress.petalsPressed == 1 && session.WoodBoxProgress.stage == WoodBoxStage.Petals,
                "The checkpoint lost the pressed petal.");
            Click(root, "fd-box-petal-3");
            Click(root, "fd-box-petal-1");
            Click(root, "fd-box-petal-2");
            Drag(root, "fd-box-lift", new Vector2(.50f, .50f), new Vector2(0, -125));
            yield return null;
            Require(session.Story.State.solvedPuzzles.Contains(config.puzzleId) && session.WoodBoxProgress.stage == WoodBoxStage.Open &&
                !session.Horror.Has(Horror) && root.Q("fd-horror-caption") == null && session.Story.State.pendingHorrorEvents.Count == 1,
                "Lifting did not solve once, or the horror ran while the minigame was open.");
            CapturePoint?.Invoke("08-reward", ui);
            Click(root, "fd-box-reward");
            yield return null;
            Require(root.Q<Label>("fd-document-copy")?.text.Contains("40°C") == true && !session.Horror.Has(Horror) &&
                !session.Story.State.clues.Contains("M7_FEVER_LOG"), "The original reward was missing, auto-recorded, or interrupted.");
            CapturePoint?.Invoke("09-notebook", ui);
            Submit(root, "fd-observation-close");
            yield return null;
            Require(session.Horror.Has(Horror) && root.Q<Label>("fd-horror-caption")?.text.Contains("chân nhỏ") == true &&
                session.Objective == "Tìm xem trong cuốn sổ mẹ bé đã ghi gì.", "Closing did not play the child's caption or update the objective.");
            CapturePoint?.Invoke("10-after-reading", ui);
            Submit(root, Box);
            yield return null;
            Require(root.Q("fd-box-reward") != null && session.Story.State.pendingHorrorEvents.Count == 0,
                "Reopening reset the box or queued a second horror cue.");
            Click(root, "fd-box-back");
            ReopenFromCheckpoint(ui, root);
            yield return null;
            Require(root.Q("fd-box-reward") != null && session.Horror.Has(Horror), "Continue lost the open lid or one-time cue.");
            Click(root, "fd-box-back");
            yield return null;
            pass("A wrong petal resets just the flower. Petals, open lid and one-time horror persist across Continue.");
            pass("The original notebook is readable from the opened box, with no forced clue or horror over the text.");

            var legacy = new AdventureSession(session.Content);
            legacy.Restore(beforeBox);
            legacy.Story.RecordClue("M7_FEVER_LOG");
            legacy.Restore(legacy.CaptureCheckpoint());
            Require(legacy.WoodBoxProgress.stage == WoodBoxStage.Open && legacy.Story.State.pendingHorrorEvents.Count == 0,
                "An old save that has read the notebook was gated or replayed the cue.");
            pass("An older M7 checkpoint that already read the notebook preserves its progress.");
        }

        [MenuItem("Tools/Fabricated Dawn/Game/Gỡ lỗi P7.1 (chỉ trong Play)")]
        private static void SolveInEditor()
        {
            var ui = UnityEngine.Object.FindAnyObjectByType<CaseFileAdventureUI>();
            if (!EditorApplication.isPlaying || ui?.Session == null ||
                ui.CurrentScreen != CaseFileScreen.Hud || ui.GetComponent<UIDocument>().rootVisualElement.Q("fd-wood-box") != null)
                return;
            if (ui.Session.DebugSolveWoodBox()) ui.Show(CaseFileScreen.Hud);
        }

        private static void ReopenFromCheckpoint(CaseFileAdventureUI ui, VisualElement root)
        {
            ui.Show(CaseFileScreen.Pause);
            Submit(root, "menu-item-03");
            Submit(root, Box);
        }

        internal static void Click(VisualElement root, string id)
        {
            var element = Target(root, id, new Vector2(.50f, .50f), out var point);
            Down(element, point);
            Up(element, point);
        }

        private static void Drag(VisualElement root, string id, Vector2 anchor, Vector2 delta)
            => Drag(root, "fd-box-work", id, anchor, delta);

        internal static void Drag(VisualElement root, string spaceId, string id, Vector2 anchor, Vector2 delta,
            Action inspect = null)
        {
            var element = Target(root, id, anchor, out var point);
            var work = root.Q(spaceId);
            var end = point + work.LocalToWorld(delta) - work.LocalToWorld(Vector2.zero);
            Down(element, point);
            using var move = PointerMoveEvent.GetPooled(new Event { type = EventType.MouseDrag, mousePosition = end, button = 0 });
            move.target = element;
            element.SendEvent(move);
            try { inspect?.Invoke(); }
            finally { Up(element, end); }
        }

        private static VisualElement Target(VisualElement root, string id, Vector2 anchor, out Vector2 point)
        {
            var element = root.Q(id);
            Require(element != null && element.enabledInHierarchy, "Unavailable pointer target: " + id);
            var bounds = element.worldBound;
            point = bounds.min + Vector2.Scale(bounds.size, anchor);
            var visible = root.panel.Pick(point);
            while (visible != null && visible != element) visible = visible.parent;
            Require(visible == element, "Covered pointer target: " + id + " at " + point);
            return element;
        }

        private static void Down(VisualElement element, Vector2 point)
        {
            using var down = PointerDownEvent.GetPooled(new Event { type = EventType.MouseDown, mousePosition = point, button = 0 });
            down.target = element;
            element.SendEvent(down);
        }

        private static void Up(VisualElement element, Vector2 point)
        {
            using var up = PointerUpEvent.GetPooled(new Event { type = EventType.MouseUp, mousePosition = point, button = 0 });
            up.target = element;
            element.SendEvent(up);
        }

        private static void Submit(VisualElement root, string id)
        {
            var button = root.Q<Button>(id);
            Require(button != null && button.enabledInHierarchy, "Unavailable button: " + id);
            using var submit = NavigationSubmitEvent.GetPooled();
            submit.target = button;
            button.SendEvent(submit);
        }

        private static void Require(bool condition, string message)
        {
            if (!condition) throw new InvalidOperationException(message);
        }
    }
}
