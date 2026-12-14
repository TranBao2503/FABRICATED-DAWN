using System;
using UnityEngine;

namespace FabricatedDawn
{
    public enum HorrorSpirit { House, Wife, Husband, Child, Couple, Family }
    public enum HorrorTrigger { Enter, Return, Observation, Puzzle, Dialogue, DeductionWrong, DeductionRight, Interaction, Encounter }
    [Flags]
    public enum HorrorAmbience { None = 0, Fan = 1, Insects = 2, Lane = 4, Electricity = 8, Breath = 16 }

    [Serializable]
    public sealed class HorrorStep
    {
        [Min(0)] public float delay;
        public AudioClip sound;
        [Range(0, 1)] public float volume = .6f;
        [Range(.5f, 1.5f)] public float pitch = 1;
        [TextArea] public string caption;
        public Sprite cutaway;
        public Sprite image;
        public Rect bounds;
        public Rect depthWindow;
        public bool withdraw;
        [Range(0, .6f)] public float light;
        public bool flash;
        public bool changeAmbience;
        public HorrorAmbience ambience;
        public string setFlag;
    }

    [Serializable]
    public sealed class HorrorEvent
    {
        public string eventId;
        public HorrorSpirit spirit;
        public string sceneId;
        public HorrorTrigger trigger;
        public string key;
        public string[] requires = Array.Empty<string>();
        public string[] forbids = Array.Empty<string>();
        [Tooltip("Warnings and cues that signal a gameplay change stay available during the exploration cooldown.")]
        public bool storyCue;
        public bool blocksInput;
        public bool checkpointAfter;
        public bool jumpScare;
        [Range(0, 10)] public int dread;
        public string finishFlag;
        public HorrorStep[] steps = Array.Empty<HorrorStep>();
    }

    [Serializable]
    public sealed class HorrorProp
    {
        public string sceneId;
        public string after;
        public string until;
        public Sprite sprite;
        public Rect bounds;
        public float rotation;
        [Range(0, 1)] public float opacity = 1;
        public Rect revealCrop = new Rect(0, 0, 1, 1);
        public Rect contactShadow;
        public Color tint;
    }

    [Serializable]
    public sealed class HorrorDetour
    {
        public string travelId;
        public string when;
        public string redirectedTo;
        public string spentFlag;
        [TextArea] public string response;
    }

    [Serializable]
    public sealed class HorrorLayer
    {
        public HorrorAmbience layer;
        public AudioClip clip;
        [Range(0, 1)] public float volume;
    }

    [CreateAssetMenu(menuName = "Fabricated Dawn/Horror Profile")]
    public sealed class AdventureHorrorProfile : ScriptableObject
    {
        [Min(0)] public float cooldownSeconds = 45;
        public HorrorLayer[] layers = Array.Empty<HorrorLayer>();
        public HorrorProp[] props = Array.Empty<HorrorProp>();
        public HorrorEvent[] events = Array.Empty<HorrorEvent>();
        public string quietRoom;
        public HorrorDetour detour;
        public string journalFlag;
        public string journalAfter;
        [TextArea] public string journalLine;
        public string[] marginalClues = Array.Empty<string>();
    }
}
