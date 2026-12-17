using System;
using System.Collections.Generic;
using UnityEngine;

namespace FabricatedDawn
{
    public enum ChildDisposition { None, Return, Leave, Harm }

    public enum InteractionKind { Inspect, Pickup, UseItem, ReadClue, Talk, Travel, EvidencePuzzle, GoodEnding, Examine, BadEnding, WoodBox, Minigame = 11 }

    [Serializable]
    public sealed class AdventureHotspot
    {
        public string id;
        public string label;
        public InteractionKind kind;
        public Rect bounds = new Rect(.1f, .1f, .15f, .15f);
        [Tooltip("Optional CSS class for placeholder presentation.")]
        public string visualClass;
        public Sprite artwork;
        public Rect artworkBounds;
        public bool contactShadow;
        public Rect artworkContact;
        public Color artworkTint;
        public float artworkRotation;
        public float artworkDepth;
        public string artworkAfterClue;
        public string artworkAfterPuzzle;
        public Sprite alternateArtwork;
        public Rect alternateArtworkBounds;
        public bool stickFigure;
        public string characterTag;
        public string[] requiredClues = Array.Empty<string>();
        public bool opensPastDoor;
        public bool leadsOutside;
        public ItemDefinition protectionItem;
        public string requiredPuzzle;
        public string[] requiredPuzzles = Array.Empty<string>();
        public string requiredEvent;
        public string[] requiredEvents = Array.Empty<string>();
        public string visibleAfterPuzzle;
        public string visibleAfterEvent;
        public string visibleAfterClue;
        public bool visibleWhenReady;
        public bool requiresUnharmedChild;
        public string[] visibleAfterPuzzles = Array.Empty<string>();
        public string hiddenAfterPuzzle;
        public string hiddenAfterEvent;
        public ItemDefinition item;
        public bool consumeItem;
        public ChildDisposition childDisposition;
        public bool breaksSanctuary;
        public string clueId;
        public string dialogueId;
        public AdventureEvidencePuzzle evidencePuzzle;
        public AdventureExamination examination;
        public MinigameDefinition minigame;
        public AudioClip cue;
        public string destinationRoom;
        public string solvesPuzzle;
        // Optional reversible household action; its state is saved with events.
        public string toggleEvent;
        [TextArea] public string alternateResponse;
        public string unlocksRoom;
        [TextArea] public string response;
        [TextArea] public string lockedResponse;
        public bool checkpointAfter;
        public bool sceneHotspot;
        public bool reverseView;
        public float apparitionSeconds;
        public bool apparitionApproaches;
        public bool apparitionRecedes;
        public float apparitionLeadIn;
        [TextArea] public string apparitionWarning;
        public string afterApparition;
        public EncounterAction encounterAction;
        public bool opensDestination;
    }

    [Serializable]
    public sealed class AdventureEvidencePuzzle
    {
        [TextArea] public string prompt;
        [TextArea] public string hint;
        [TextArea] public string[] hints = Array.Empty<string>();
        [TextArea] public string incorrectResponse;
        public Sprite artwork;
        public AdventureEvidenceOption[] options = Array.Empty<AdventureEvidenceOption>();
        [Tooltip("Option IDs in the expected order. A single ID is a single-choice question.")]
        public string[] answer = Array.Empty<string>();
        public AdventureEvidenceLink[] links = Array.Empty<AdventureEvidenceLink>();
    }

    [Serializable]
    public sealed class AdventureEvidenceOption
    {
        public string id;
        [TextArea] public string label;
        [TextArea] public string incorrectResponse;
    }

    [Serializable]
    public sealed class AdventureEvidenceLink
    {
        public string question;
        public string[] candidates = Array.Empty<string>();
        public string answerClue;
        [TextArea] public string incorrectResponse;
    }

    [Serializable]
    public sealed class AdventureExamination
    {
        [TextArea] public string introduction;
        public AdventureEvidenceSurface[] surfaces = Array.Empty<AdventureEvidenceSurface>();
    }

    [Serializable]
    public sealed class AdventureEvidenceSurface
    {
        public string label;
        public Sprite artwork;
        public string documentId;
        public AdventureObservation[] observations = Array.Empty<AdventureObservation>();
    }

    [Serializable]
    public sealed class AdventureObservation
    {
        public string label;
        public string clueId;
        public Rect target;
        public AudioClip cue;
    }

    [Serializable]
    public sealed class AdventureBackgroundState
    {
        public string afterPuzzle;
        public Sprite background;
    }

    [Serializable]
    public sealed class AdventureRoom
    {
        public string id;
        public string title;
        public string subtitle;
        public int chapter;
        public StoryEnding ending;
        [TextArea] public string description;
        [TextArea] public string narration;
        public bool isTitleCard;
        public bool pastOnly;
        public bool presentOnly;
        public bool nightScene;
        public bool introCard;
        public Color placeholderColor = new Color(.22f, .28f, .24f);
        public Sprite presentBackground;
        public Sprite pastBackground;
        public Sprite changedPastBackground;
        public string pastBackgroundAfterPuzzle;
        public Sprite reverseBackground;
        public string backgroundAfterPuzzle;
        public Sprite changedBackground;
        // Ordered visual milestones; the last completed state takes precedence.
        public AdventureBackgroundState[] backgroundStates = Array.Empty<AdventureBackgroundState>();
        public string lightsOffEvent;
        public bool startReversed;
        public AdventureHotspot[] hotspots = Array.Empty<AdventureHotspot>();
        public AdventureEndingBeat[] endingBeats = Array.Empty<AdventureEndingBeat>();
        public Rect encounterBounds;
    }

    [Serializable]
    public sealed class AdventureEndingBeat
    {
        [TextArea] public string text;
        public Sprite background;
        public Sprite smokeArtwork;
        public Sprite figuresArtwork;
        public bool collapse;
        public AudioClip cue;
        [Min(0)] public float seconds = 3;
    }

    [Serializable]
    public sealed class ClueDefinition
    {
        public string id;
        public string title;
        [TextArea(3, 10)] public string body;
    }

    [Serializable]
    public sealed class DialogueDefinition
    {
        public string id;
        public string speaker;
        public string clueOnComplete;
        public string puzzleOnComplete;
        public string documentId;
        [TextArea(2, 5)] public string[] lines = Array.Empty<string>();
        public Sprite[] illustrations = Array.Empty<Sprite>();
    }

    [CreateAssetMenu(menuName = "Fabricated Dawn/Adventure")]
    public sealed class AdventureDefinition : ScriptableObject
    {
        public string contentId = "toolkit-sandbox-v1";
        public string startRoomId = "ROOM_01";
        public bool isStoryDemo;
        public int plannedChapterCount = 8;
        public Sprite journalPortrait;
        public ItemDefinition[] initialItems = Array.Empty<ItemDefinition>();
        public string[] initiallyUnlockedRooms = Array.Empty<string>();
        [TextArea] public string initialObjective;
        public AdventureObjective[] objectiveUpdates = Array.Empty<AdventureObjective>();
        [TextArea] public string completedObjective = "Hoàn tất cảnh thử. Bạn có thể quay lại hoặc tải checkpoint.";
        public string completionPuzzleId;
        public int completionChapter;
        [NonSerialized] public AdventureDefinition finale;
        [NonSerialized] public ItemDefinition[] chapterFiveItems;
        public AdventureEncounterDefinition encounter;
        public AdventureHorrorProfile horror;
        public WoodBoxDefinition woodBox;
        public TextAsset investigationDocuments;
        public Font investigationHandwriting;
        public ItemDefinition[] items = Array.Empty<ItemDefinition>();
        public AdventureRoom[] rooms = Array.Empty<AdventureRoom>();
        public ClueDefinition[] clues = Array.Empty<ClueDefinition>();
        public DialogueDefinition[] dialogues = Array.Empty<DialogueDefinition>();

        public AdventureRoom Room(string id) => Array.Find(rooms, x => x != null && x.id == id);

        // Art review names for the two bedrooms. The original keys remain the on-disk save format.
        private static readonly Dictionary<string, string> BedroomRoomIds = new Dictionary<string, string>(StringComparer.Ordinal)
        {
            { "M1_BEDROOM", "M1_BEDROOM_1" },
            { "M1_DAY_BEDROOM", "M1_DAY_BEDROOM_1" },
            { "M1_BED_NIGHT", "M1_BEDROOM_1_NIGHT" },
            { "M3_PACK_ROOM", "M3_BEDROOM_1" },
            { "M4_HIDDEN", "M4_BEDROOM_2_PAST" },
            { "M5_CHILD_ROOM", "M5_BEDROOM_1_PAST" },
            { "M5_HUSBAND_STUDY", "M5_BEDROOM_2_PAST" },
            { "M7_CARE_CORNER", "M7_BEDROOM_1_PAST" },
            { "M7_STUDY", "M7_BEDROOM_2_PAST" },
            { "M7_MEMORY", "M7_BEDROOM_2_MEMORY_PAST" },
            { "M8_PHOTO_ROOM", "M8_BEDROOM_2_PHOTO_PAST" },
            { "M8_CHILD_ROOM", "M8_BEDROOM_1_PAST" },
        };

        public string ResolveCheckpointRoomId(string id)
        {
            if (string.IsNullOrEmpty(id) || !BedroomRoomIds.TryGetValue(id, out var authoringId)) return id;
            return Room(id) == null && Room(authoringId) != null ? authoringId : id;
        }

        public static string AuthoringRoomId(string id) =>
            !string.IsNullOrEmpty(id) && BedroomRoomIds.TryGetValue(id, out var authoringId) ? authoringId : id;

        internal static string PersistentRoomId(string id)
        {
            foreach (var entry in BedroomRoomIds)
                if (entry.Value == id) return entry.Key;
            return id;
        }
        public ItemDefinition Item(string id) => Array.Find(items, x => x != null && x.id == id);
        public ClueDefinition Clue(string id) => Array.Find(clues, x => x != null && x.id == id);
        public DialogueDefinition Dialogue(string id) => Array.Find(dialogues, x => x != null && x.id == id);
    }

    [Serializable]
    public sealed class AdventureObjective
    {
        public string afterPuzzle;
        public string afterEvent;
        public string afterClue;
        public string roomId;
        [TextArea] public string text;
    }
}
