using System;
using System.Collections.Generic;

namespace FabricatedDawn
{
    public sealed class AdventureHorror
    {
        private readonly AdventureHorrorProfile profile;
        private readonly StorySession story;
        private readonly Func<AdventureRoom> room;

        public AdventureHorror(AdventureHorrorProfile profile, StorySession story, Func<AdventureRoom> room)
        {
            this.profile = profile;
            this.story = story;
            this.room = room;
        }

        public bool Active => profile != null && room()?.chapter is 7 or 8 &&
            story.State.world == WorldPhase.PastEnclosed && story.State.sanctuary == SanctuaryPhase.Broken;

        public void Initialize()
        {
            if (profile == null || story.State.world != WorldPhase.PastEnclosed || room()?.chapter is not (7 or 8)) return;
            story.State.sanctuary = SanctuaryPhase.Broken;
            story.State.pendingHorrorEvents ??= new List<string>();
            if (story.State.dread == 0) story.State.dread = room().chapter == 7 ? 5 : 7;
        }

        public void Enter(string previousRoom)
        {
            if (!Active || previousRoom == room().id) return;
            story.State.pendingHorrorEvents.RemoveAll(id => !InRoom(Find(id)));
            bool first = story.CompleteEvent("horror-visit:" + room().id);
            if (room().chapter == 8 && story.State.dread < 7) story.State.dread = 7;
            Signal(first ? HorrorTrigger.Enter : HorrorTrigger.Return, room().id);
        }

        public void Signal(HorrorTrigger trigger, string key)
        {
            if (!Active) return;
            foreach (var entry in profile.events)
                if (entry.trigger == trigger && entry.key == key && InRoom(entry) &&
                    Eligible(entry) && !story.State.pendingHorrorEvents.Contains(entry.eventId))
                    story.State.pendingHorrorEvents.Add(entry.eventId);
        }

        public HorrorEvent Next(long now)
        {
            if (!Active) return null;
            var pending = story.State.pendingHorrorEvents;
            pending.RemoveAll(id => Find(id) is not HorrorEvent entry || !InRoom(entry) || !Eligible(entry));
            long cooldown = (long)(profile.cooldownSeconds * 1000);
            bool cooling = story.State.lastExplorationHorror > 0 && now - story.State.lastExplorationHorror < cooldown;
            foreach (string id in pending)
            {
                var entry = Find(id);
                if (entry.storyCue || !cooling) return entry;
            }
            return null;
        }

        public void Commit(HorrorEvent entry, long now)
        {
            story.State.pendingHorrorEvents.Remove(entry.eventId);
            if (!story.CompleteEvent("horror:" + entry.eventId)) return;
            if (entry.trigger != HorrorTrigger.Encounter) story.State.lastExplorationHorror = now;
            if (entry.dread > 0) story.State.dread = entry.dread;
        }

        public void Flag(string id)
        {
            if (!string.IsNullOrEmpty(id)) story.CompleteEvent(id);
        }

        public bool Has(string condition)
        {
            if (string.IsNullOrEmpty(condition)) return false;
            if (condition.StartsWith("clue:", StringComparison.Ordinal)) return story.State.clues.Contains(condition.Substring(5));
            if (condition.StartsWith("puzzle:", StringComparison.Ordinal)) return story.State.solvedPuzzles.Contains(condition.Substring(7));
            return story.State.completedEvents.Contains(condition);
        }

        public HorrorDetour DetourFor(string travel)
        {
            var detour = profile?.detour;
            return Active && detour != null && detour.travelId == travel && Has(detour.when) && !Has(detour.spentFlag)
                ? detour : null;
        }

        private HorrorEvent Find(string id) => Array.Find(profile.events, entry => entry.eventId == id);
        private bool InRoom(HorrorEvent entry) => entry != null &&
            (entry.sceneId.EndsWith("*", StringComparison.Ordinal)
                ? room().id.StartsWith(entry.sceneId.Substring(0, entry.sceneId.Length - 1), StringComparison.Ordinal)
                : room().id == entry.sceneId);
        private bool Eligible(HorrorEvent entry) => !Has("horror:" + entry.eventId) &&
            Array.TrueForAll(entry.requires, Has) && !Array.Exists(entry.forbids, Has);
    }
}
