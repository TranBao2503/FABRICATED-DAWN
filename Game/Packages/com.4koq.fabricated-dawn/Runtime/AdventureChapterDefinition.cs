using System;
using UnityEngine;

namespace FabricatedDawn
{
    [CreateAssetMenu(menuName = "Fabricated Dawn/Chapter")]
    public sealed class AdventureChapterDefinition : ScriptableObject
    {
        public int number;
        public string title;
        public string scenePath;
        public string entryRoomId;
        public AdventureRoom[] rooms = Array.Empty<AdventureRoom>();
        public ClueDefinition[] clues = Array.Empty<ClueDefinition>();
        public DialogueDefinition[] dialogues = Array.Empty<DialogueDefinition>();
#if UNITY_EDITOR
        [TextArea, Tooltip("Editor preview only: progress earned through the existing route, never applied during a normal chapter transition.")]
        public string editorPreviewCheckpoint;
#endif
    }
}
