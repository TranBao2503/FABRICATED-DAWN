using System;
using System.Linq;
using UnityEngine;

namespace FabricatedDawn
{
    [CreateAssetMenu(menuName = "Fabricated Dawn/Game Campaign")]
    public sealed class AdventureCampaignDefinition : ScriptableObject
    {
        [Tooltip("Shared items, objectives and save identity. Rooms, clues and dialogue live in the chapter assets.")]
        public AdventureDefinition settings;
        public AdventureChapterDefinition[] chapters = Array.Empty<AdventureChapterDefinition>();

        public AdventureChapterDefinition ChapterForRoom(string roomId) =>
            Array.Find(chapters, c => c != null && Array.Exists(c.rooms, r => r != null && r.id == roomId));

        public AdventureDefinition CreateContent()
        {
            if (settings == null || chapters.Length == 0 || chapters.Any(c => c == null))
                throw new InvalidOperationException("Game campaign has missing settings or chapters.");
            var content = Instantiate(settings);
            content.name = name + " (runtime)";
            content.hideFlags = HideFlags.DontSave;
            content.rooms = chapters.SelectMany(c => c.rooms).ToArray();
            content.clues = chapters.SelectMany(c => c.clues).ToArray();
            content.dialogues = chapters.SelectMany(c => c.dialogues).ToArray();
            return content;
        }
    }
}
