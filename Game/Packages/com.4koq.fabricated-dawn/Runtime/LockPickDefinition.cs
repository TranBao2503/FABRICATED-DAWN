using System;
using UnityEngine;

namespace FabricatedDawn
{
    [Serializable]
    public sealed class LockPickPin
    {
        [Range(0, 1)] public float lane;
        [Range(0, 1)] public float seat;
        public int afterPin = -1;
    }

    [CreateAssetMenu(menuName = "Fabricated Dawn/Puzzles/Lock Pick")]
    public sealed class LockPickDefinition : MinigameDefinition
    {
        public LockPickPin[] pins = Array.Empty<LockPickPin>();
        [Range(.035f, .16f)] public float tolerance = .095f;
        [Range(0, 1)] public float seam = .526f;
        public Vector2 leverPivot = new Vector2(.934f, .854f);
        public Sprite housing;
        public Sprite pin;
        public Sprite spring;
        public Sprite lever;
        public Sprite pick;
        public AudioClip leverCue;
        public AudioClip seatCue;
        public AudioClip slipCue;
        public AudioClip openCue;
        public string[] hints = Array.Empty<string>();

        internal int AllPins => (1 << pins.Length) - 1;
        internal override MinigameBase Create(AdventureSession session) => new LockPickMinigame(session, this);
    }
}
