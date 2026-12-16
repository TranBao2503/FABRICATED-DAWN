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
        public AdventureDefinition middleSettings, dreamSettings, finaleSettings;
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
            if (middleSettings != null && finaleSettings != null)
            {
                // Keep the original campaign start and save ID. Later chapters only supply their own additions.
                content.items = content.items.Concat(middleSettings.items).Concat(finaleSettings.items).Distinct().ToArray();
                content.objectiveUpdates = content.objectiveUpdates
                    .Append(new AdventureObjective { afterEvent = "interaction:M4_TO_M5", text = middleSettings.initialObjective })
                    .Concat(middleSettings.objectiveUpdates)
                    .Append(new AdventureObjective { afterEvent = "interaction:M5_TO_M6_DREAM", text = dreamSettings.initialObjective })
                    .Concat(dreamSettings.objectiveUpdates)
                    .Append(new AdventureObjective { afterEvent = "interaction:M6_TO_M7", text = finaleSettings.initialObjective })
                    .Concat(finaleSettings.objectiveUpdates).ToArray();
                content.completionChapter = 4;
                content.finale = finaleSettings;
                content.chapterFiveItems = middleSettings.initialItems;
                content.encounter = finaleSettings.encounter;
                content.horror = finaleSettings.horror;
                content.woodBox = finaleSettings.woodBox;
                content.investigationDocuments = finaleSettings.investigationDocuments;
                content.investigationHandwriting = finaleSettings.investigationHandwriting;
                content.journalPortrait = finaleSettings.journalPortrait;
            }
            return content;
        }
    }
}
