using System;
using UnityEngine;

namespace FabricatedDawn
{
    public enum WoodBoxStage { Inspect, Sliding, Petals, Open }
    public enum WoodBoxMove { Still, Moved, Blocked, Released }

    [Serializable]
    public sealed class WoodBoxRail
    {
        public bool horizontal;
        public int line;
        public int start;
        public int length = 2;
        public Sprite sprite;
    }

    [CreateAssetMenu(menuName = "Fabricated Dawn/Puzzles/Wood Box")]
    public sealed class WoodBoxDefinition : MinigameDefinition
    {
        public string sourceClue;
        public string rewardHotspot;
        public string[] legacyRewardClues = Array.Empty<string>();
        public Sprite[] views = Array.Empty<Sprite>();
        public Rect latchHit;
        public Rect markHit;
        public Sprite frame;
        public Sprite lid;
        public Rect lidGrip;
        public Sprite petal;
        public Sprite opened;
        public Sprite reward;
        public Rect rewardHit;
        public int columns = 5;
        public int rows = 4;
        public int mainRail;
        public bool exitsLeft = true;
        public WoodBoxRail[] rails = Array.Empty<WoodBoxRail>();
        public int[] petalOrder = Array.Empty<int>();
        public string[] inspectHints = Array.Empty<string>();
        public string[] slidingHints = Array.Empty<string>();
        public string[] petalHints = Array.Empty<string>();
        public AudioClip turnCue;
        public AudioClip metalCue;
        public AudioClip caughtCue;
        public AudioClip petalCue;
        public AudioClip lidCue;

        internal override MinigameBase Create(AdventureSession session) => new WoodBoxMinigame(session, this);
    }

    [Serializable]
    public sealed class WoodBoxCheckpoint
    {
        public string puzzleId;
        public WoodBoxStage stage;
        public int view;
        public bool markSeen;
        public int[] positions;
        public int petalsPressed;
    }
}
