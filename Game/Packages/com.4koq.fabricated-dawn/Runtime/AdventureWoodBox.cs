using System;
using System.Linq;
using UnityEngine;

namespace FabricatedDawn
{
    public sealed partial class AdventureSession
    {
        public WoodBoxCheckpoint WoodBoxProgress => Story.State.woodBox;

        private InteractionResult ExamineWoodBox(AdventureHotspot hotspot)
        {
            var definition = Content.woodBox;
            if (definition == null || definition.hotspotId != hotspot.id || definition.roomId != CurrentRoom.id)
                return Fail("Không xem được chiếc hộp ở đây.");
            if (string.IsNullOrEmpty(WoodBoxProgress?.puzzleId))
                Story.State.woodBox = NewWoodBox(definition);
            return new InteractionResult { succeeded = true, message = hotspot.label, woodBox = definition };
        }

        public bool TurnWoodBox(int view)
        {
            if (!AtWoodBox(WoodBoxStage.Inspect) || view < 0 || view >= Content.woodBox.views.Length ||
                view == WoodBoxProgress.view) return false;
            WoodBoxProgress.view = view;
            return true;
        }

        public bool ExamineWoodBoxMark()
        {
            if (!AtWoodBox(WoodBoxStage.Inspect) || WoodBoxProgress.view != Content.woodBox.views.Length - 1 ||
                WoodBoxProgress.markSeen) return false;
            WoodBoxProgress.markSeen = true;
            return true;
        }

        public bool OpenWoodBoxLatch()
        {
            if (!AtWoodBox(WoodBoxStage.Inspect) || WoodBoxProgress.view != 0 || !WoodBoxProgress.markSeen ||
                !Story.State.clues.Contains(Content.woodBox.sourceClue)) return false;
            WoodBoxProgress.stage = WoodBoxStage.Sliding;
            return true;
        }

        public Vector2Int WoodBoxRailRange(int index)
        {
            if (!AtWoodBox(WoodBoxStage.Sliding) || index < 0 || index >= Content.woodBox.rails.Length)
                throw new ArgumentOutOfRangeException(nameof(index));
            var box = Content.woodBox;
            var positions = WoodBoxProgress.positions;
            var rail = box.rails[index];
            int low = positions[index], high = low;
            while (low > 0 && RailFits(box, positions, index, low - 1)) low--;
            int farEdge = (rail.horizontal ? box.columns : box.rows) - rail.length;
            while (high < farEdge && RailFits(box, positions, index, high + 1)) high++;
            if (index == box.mainRail)
            {
                if (box.exitsLeft && low == 0) low = -rail.length;
                if (!box.exitsLeft && high == farEdge) high = box.columns;
            }
            return new Vector2Int(low, high);
        }

        public WoodBoxMove SlideWoodBoxRail(int index, int target)
        {
            if (!AtWoodBox(WoodBoxStage.Sliding) || index < 0 || index >= Content.woodBox.rails.Length)
                return WoodBoxMove.Blocked;
            var range = WoodBoxRailRange(index);
            var positions = WoodBoxProgress.positions;
            int from = positions[index];
            if (target == from) return WoodBoxMove.Still;
            var box = Content.woodBox;
            var rail = box.rails[index];
            int lastInside = (rail.horizontal ? box.columns : box.rows) - rail.length;
            if (index == box.mainRail && (range.x < 0 && target <= range.x || range.y > lastInside && target >= range.y))
            {
                positions[index] = box.exitsLeft ? 0 : lastInside;
                WoodBoxProgress.stage = WoodBoxStage.Petals;
                return WoodBoxMove.Released;
            }
            int next = Mathf.Clamp(target, Math.Max(0, range.x), Math.Min(lastInside, range.y));
            positions[index] = next;
            return next == from ? WoodBoxMove.Blocked : WoodBoxMove.Moved;
        }

        public WoodBoxMove PressWoodBoxPetal(int index)
        {
            if (!AtWoodBox(WoodBoxStage.Petals)) return WoodBoxMove.Still;
            var order = Content.woodBox.petalOrder;
            var progress = WoodBoxProgress;
            if (progress.petalsPressed == order.Length) return WoodBoxMove.Still;
            if (order[progress.petalsPressed] != index)
            {
                progress.petalsPressed = 0;
                return WoodBoxMove.Blocked;
            }
            progress.petalsPressed++;
            return WoodBoxMove.Moved;
        }

        public bool LiftWoodBox()
        {
            if (!AtWoodBox(WoodBoxStage.Petals) || WoodBoxProgress.petalsPressed != Content.woodBox.petalOrder.Length)
                return false;
            CompleteWoodBox();
            return true;
        }

        private bool AtWoodBox(WoodBoxStage stage) =>
            Content.woodBox != null && CurrentRoom.id == Content.woodBox.roomId &&
            WoodBoxProgress?.puzzleId == Content.woodBox.puzzleId && WoodBoxProgress.stage == stage;

        private void CompleteWoodBox()
        {
            WoodBoxProgress.stage = WoodBoxStage.Open;
            if (Story.SolvePuzzle(Content.woodBox.puzzleId))
                Horror.Signal(HorrorTrigger.Puzzle, Content.woodBox.puzzleId);
        }

        private static WoodBoxCheckpoint NewWoodBox(WoodBoxDefinition box) => new WoodBoxCheckpoint
        {
            puzzleId = box.puzzleId,
            positions = box.rails.Select(rail => rail.start).ToArray()
        };

        private void RestoreLegacyWoodBox()
        {
            var box = Content.woodBox;
            if (box == null || !string.IsNullOrEmpty(WoodBoxProgress?.puzzleId) ||
                !box.legacyRewardClues.Any(Story.State.clues.Contains)) return;
            var progress = NewWoodBox(box);
            progress.stage = WoodBoxStage.Open;
            progress.markSeen = true;
            progress.petalsPressed = box.petalOrder.Length;
            Story.State.woodBox = progress;
            Story.SolvePuzzle(box.puzzleId);
        }

        internal static bool RailFits(WoodBoxDefinition box, int[] positions, int index, int target)
        {
            RectInt footprint = RailRect(box.rails[index], target);
            if (footprint.xMin < 0 || footprint.yMin < 0 || footprint.xMax > box.columns || footprint.yMax > box.rows)
                return false;
            for (int i = 0; i < positions.Length; i++)
                if (i != index && footprint.Overlaps(RailRect(box.rails[i], positions[i]))) return false;
            return true;
        }

        private static RectInt RailRect(WoodBoxRail rail, int target) => rail.horizontal
            ? new RectInt(target, rail.line, rail.length, 1)
            : new RectInt(rail.line, target, 1, rail.length);

        private void ValidateWoodBox(StoryState state)
        {
            var saved = state.woodBox;
            if (string.IsNullOrEmpty(saved?.puzzleId)) return;
            var box = Content.woodBox;
            if (box == null || box.puzzleId != saved.puzzleId || !Enum.IsDefined(typeof(WoodBoxStage), saved.stage) ||
                saved.positions?.Length != box.rails.Length || saved.view < 0 || saved.view >= box.views.Length ||
                saved.petalsPressed < 0 || saved.petalsPressed > box.petalOrder.Length ||
                (saved.stage != WoodBoxStage.Inspect && !saved.markSeen) ||
                (saved.stage < WoodBoxStage.Petals && saved.petalsPressed != 0) ||
                (saved.stage == WoodBoxStage.Open && saved.petalsPressed != box.petalOrder.Length) ||
                (saved.stage == WoodBoxStage.Open) != state.solvedPuzzles.Contains(box.puzzleId))
                throw new ArgumentException("Trạng thái hộp gỗ không hợp lệ.");
            for (int i = 0; i < saved.positions.Length; i++)
                if (!RailFits(box, saved.positions, i, saved.positions[i]))
                    throw new ArgumentException("Vị trí thanh trượt không hợp lệ.");
        }

#if UNITY_EDITOR
        public bool DebugSolveWoodBox()
        {
            if (Content.woodBox == null || CurrentRoom.id != Content.woodBox.roomId) return false;
            var progress = NewWoodBox(Content.woodBox);
            progress.markSeen = true;
            progress.petalsPressed = Content.woodBox.petalOrder.Length;
            Story.State.woodBox = progress;
            CompleteWoodBox();
            return true;
        }
#endif
    }
}
