using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace FabricatedDawn
{
    public sealed class WoodBoxMinigame : MinigameBase
    {
        private WoodBoxCheckpoint progress;
        public WoodBoxDefinition Box { get; }

        public WoodBoxMinigame(AdventureSession session, WoodBoxDefinition box) : base(session, box) => Box = box;

        protected override IReadOnlyList<string> Hints => progress.stage switch
        {
            WoodBoxStage.Sliding => Box.slidingHints,
            WoodBoxStage.Petals => Box.petalHints,
            WoodBoxStage.Open => Array.Empty<string>(),
            _ => Box.inspectHints
        };

        protected override void LoadState()
        {
            progress = Session.Story.State.woodBox;
            if (!string.IsNullOrEmpty(progress?.puzzleId)) return;
            progress = NewProgress(Box);
            SaveState();
        }

        protected override void SaveState() => Session.Story.State.woodBox = progress;

        public bool Turn(int view)
        {
            if (!At(WoodBoxStage.Inspect) || view < 0 || view >= Box.views.Length || view == progress.view) return false;
            progress.view = view;
            StateChanged();
            return true;
        }

        public bool ExamineMark()
        {
            if (!At(WoodBoxStage.Inspect) || progress.view != Box.views.Length - 1 || progress.markSeen) return false;
            progress.markSeen = true;
            StateChanged();
            return true;
        }

        public bool OpenLatch()
        {
            if (!At(WoodBoxStage.Inspect)) return false;
            if (progress.view != 0 || !progress.markSeen || !Session.Story.State.clues.Contains(Box.sourceClue))
            {
                OnWrongAttempt();
                return false;
            }
            progress.stage = WoodBoxStage.Sliding;
            StateChanged();
            return true;
        }

        public Vector2Int RailRange(int index)
        {
            if (!At(WoodBoxStage.Sliding) || index < 0 || index >= Box.rails.Length)
                throw new ArgumentOutOfRangeException(nameof(index));
            var rail = Box.rails[index];
            int low = progress.positions[index], high = low;
            while (low > 0 && RailFits(Box, progress.positions, index, low - 1)) low--;
            int farEdge = (rail.horizontal ? Box.columns : Box.rows) - rail.length;
            while (high < farEdge && RailFits(Box, progress.positions, index, high + 1)) high++;
            if (index == Box.mainRail)
            {
                if (Box.exitsLeft && low == 0) low = -rail.length;
                if (!Box.exitsLeft && high == farEdge) high = Box.columns;
            }
            return new Vector2Int(low, high);
        }

        public WoodBoxMove SlideRail(int index, int target)
        {
            if (!At(WoodBoxStage.Sliding) || index < 0 || index >= Box.rails.Length) return WoodBoxMove.Blocked;
            var range = RailRange(index);
            var rail = Box.rails[index];
            int from = progress.positions[index];
            if (target == from) return WoodBoxMove.Still;
            int lastInside = (rail.horizontal ? Box.columns : Box.rows) - rail.length;
            if (index == Box.mainRail && (range.x < 0 && target <= range.x || range.y > lastInside && target >= range.y))
            {
                progress.positions[index] = Box.exitsLeft ? 0 : lastInside;
                progress.stage = WoodBoxStage.Petals;
                StateChanged();
                return WoodBoxMove.Released;
            }
            int next = Mathf.Clamp(target, Math.Max(0, range.x), Math.Min(lastInside, range.y));
            if (next == from)
            {
                OnWrongAttempt();
                return WoodBoxMove.Blocked;
            }
            progress.positions[index] = next;
            StateChanged();
            return WoodBoxMove.Moved;
        }

        public WoodBoxMove PressPetal(int index)
        {
            if (!At(WoodBoxStage.Petals) || progress.petalsPressed == Box.petalOrder.Length) return WoodBoxMove.Still;
            if (Box.petalOrder[progress.petalsPressed] != index)
            {
                progress.petalsPressed = 0;
                StateChanged();
                OnWrongAttempt();
                return WoodBoxMove.Blocked;
            }
            progress.petalsPressed++;
            StateChanged();
            return WoodBoxMove.Moved;
        }

        public bool Lift()
        {
            if (!At(WoodBoxStage.Petals)) return false;
            if (progress.petalsPressed != Box.petalOrder.Length)
            {
                OnWrongAttempt();
                return false;
            }
            progress.stage = WoodBoxStage.Open;
            OnSolved();
            return true;
        }

        private bool At(WoodBoxStage stage) => IsOpen && progress.stage == stage;

        internal static WoodBoxCheckpoint NewProgress(WoodBoxDefinition box) => new WoodBoxCheckpoint
        {
            puzzleId = box.puzzleId,
            positions = box.rails.Select(rail => rail.start).ToArray()
        };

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

#if UNITY_EDITOR
        internal void DebugSolve()
        {
            progress = NewProgress(Box);
            progress.markSeen = true;
            progress.petalsPressed = Box.petalOrder.Length;
            progress.stage = WoodBoxStage.Open;
            OnSolved();
        }
#endif
    }

    public sealed partial class AdventureSession
    {
        public WoodBoxCheckpoint WoodBoxProgress => Story.State.woodBox;

        private void RestoreLegacyWoodBox()
        {
            var box = Content.woodBox;
            if (box == null || !string.IsNullOrEmpty(WoodBoxProgress?.puzzleId) ||
                !box.legacyRewardClues.Any(Story.State.clues.Contains)) return;
            var progress = WoodBoxMinigame.NewProgress(box);
            progress.stage = WoodBoxStage.Open;
            progress.markSeen = true;
            progress.petalsPressed = box.petalOrder.Length;
            Story.State.woodBox = progress;
            Story.SolvePuzzle(box.puzzleId);
        }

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
                if (!WoodBoxMinigame.RailFits(box, saved.positions, i, saved.positions[i]))
                    throw new ArgumentException("Vị trí thanh trượt không hợp lệ.");
        }

#if UNITY_EDITOR
        public bool DebugSolveWoodBox()
        {
            var box = Content.woodBox;
            if (box == null || CurrentRoom.id != box.roomId) return false;
            var model = new WoodBoxMinigame(this, box);
            if (!model.Open(Array.Find(CurrentRoom.hotspots, hotspot => hotspot.id == box.hotspotId))) return false;
            model.DebugSolve();
            return true;
        }
#endif
    }
}
