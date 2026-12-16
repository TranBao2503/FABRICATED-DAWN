using System;
using System.Collections.Generic;
using UnityEngine;

namespace FabricatedDawn
{
    public enum LockPickFeel { Rest, Rising, Binding, AtSeam, Overset }

    [Serializable]
    public sealed class LockPickCheckpoint
    {
        public string puzzleId;
        public int seatedPins;
    }

    public sealed class LockPickMinigame : MinigameBase
    {
        private LockPickCheckpoint progress;
        public LockPickDefinition Lock { get; }
        public bool Tension { get; private set; }
        protected override IReadOnlyList<string> Hints => Solved ? Array.Empty<string>() : Lock.hints;

        internal LockPickMinigame(AdventureSession session, LockPickDefinition definition) : base(session, definition) =>
            Lock = definition;

        protected override void LoadState()
        {
            progress = Session.Story.State.lockPicks?.Find(saved => saved.puzzleId == Lock.puzzleId) ??
                new LockPickCheckpoint { puzzleId = Lock.puzzleId, seatedPins = Solved ? Lock.AllPins : 0 };
            Tension = false;
        }

        protected override void SaveState()
        {
            var states = Session.Story.State.lockPicks ??= new List<LockPickCheckpoint>();
            if (!states.Contains(progress)) states.Add(progress);
        }

        public bool Seated(int index) => (progress.seatedPins & (1 << index)) != 0;

        public bool SetTension(bool engaged)
        {
            if (!IsOpen || Solved || Tension == engaged) return false;
            Tension = engaged;
            return true;
        }

        public LockPickFeel Feel(int index, float requested, out float lift)
        {
            lift = 0;
            if (!IsOpen || Solved || index < 0 || index >= Lock.pins.Length || Seated(index) || requested < .035f)
                return LockPickFeel.Rest;
            var pin = Lock.pins[index];
            if (!Tension || pin.afterPin >= 0 && !Seated(pin.afterPin))
            {
                lift = Mathf.Min(requested, pin.seat - Lock.tolerance - .04f);
                return LockPickFeel.Binding;
            }
            lift = Mathf.Min(requested, 1f);
            if (lift > pin.seat + Lock.tolerance) return LockPickFeel.Overset;
            return lift >= pin.seat - Lock.tolerance ? LockPickFeel.AtSeam : LockPickFeel.Rising;
        }

        public bool ReleasePin(int index, float height)
        {
            switch (Feel(index, height, out _))
            {
                case LockPickFeel.Rest:
                    return false;
                case LockPickFeel.AtSeam:
                    progress.seatedPins |= 1 << index;
                    if (progress.seatedPins == Lock.AllPins) OnSolved();
                    else StateChanged();
                    return true;
                default:
                    OnWrongAttempt();
                    return false;
            }
        }

        internal static void ValidateCheckpoint(LockPickDefinition definition, LockPickCheckpoint saved, bool solved)
        {
            if (definition == null || saved.seatedPins < 0 || (saved.seatedPins & ~definition.AllPins) != 0 ||
                (saved.seatedPins == definition.AllPins) != solved)
                throw new ArgumentException("Trạng thái các chốt tủ giấy không hợp lệ.");
            for (int i = 0; i < definition.pins.Length; i++)
            {
                int prerequisite = definition.pins[i].afterPin;
                if (prerequisite >= 0 && (saved.seatedPins & (1 << i)) != 0 &&
                    (saved.seatedPins & (1 << prerequisite)) == 0)
                    throw new ArgumentException("Thứ tự chốt trong điểm lưu không hợp lệ.");
            }
        }
    }
}
