using System;
using System.Collections.Generic;
using UnityEngine;

namespace FabricatedDawn
{
    public abstract class MinigameBase
    {
        private StoryState openedState;

        protected AdventureSession Session { get; }
        public MinigameDefinition Definition { get; }
        public bool HasChanges { get; private set; }
        public bool Solved => Session.Story.State.solvedPuzzles.Contains(Definition.puzzleId);
        protected bool IsOpen => openedState == Session.Story.State && Session.CurrentRoom.id == Definition.roomId;
        protected abstract IReadOnlyList<string> Hints { get; }
        public int HintCount => Hints.Count;
        public event Action WrongAttempt;

        protected MinigameBase(AdventureSession session, MinigameDefinition definition)
        {
            Session = session;
            Definition = definition;
        }

        internal bool Open(AdventureHotspot hotspot)
        {
            if (Session.CurrentRoom.id != Definition.roomId || hotspot?.id != Definition.hotspotId ||
                hotspot.solvesPuzzle != Definition.puzzleId) return false;
            openedState = Session.Story.State;
            HasChanges = false;
            LoadState();
            return true;
        }

        public void Close()
        {
            if (IsOpen && HasChanges) SaveState();
            openedState = null;
        }

        public string Hint(int level) => HintCount == 0 ? "" : Hints[Mathf.Clamp(level - 1, 0, HintCount - 1)];
        public void MarkSaved() => HasChanges = false;

        protected abstract void SaveState();
        protected abstract void LoadState();

        protected void StateChanged()
        {
            HasChanges = true;
            SaveState();
        }

        protected void OnSolved()
        {
            StateChanged();
            Session.CompleteMinigame(Definition);
        }

        protected void OnWrongAttempt() => WrongAttempt?.Invoke();
    }
}
