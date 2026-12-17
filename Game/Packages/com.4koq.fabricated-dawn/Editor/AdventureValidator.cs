using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace FabricatedDawn.Editor
{
    public static class AdventureValidator
    {
        public static List<string> Errors(AdventureDefinition content)
        {
            var errors = new List<string>();
            if (content == null) { errors.Add("Missing adventure asset."); return errors; }
            if (string.IsNullOrWhiteSpace(content.contentId)) errors.Add("Missing content ID.");
            if (content.rooms == null || content.items == null || content.clues == null || content.dialogues == null)
            { errors.Add("Missing content arrays."); return errors; }
            var ids = new HashSet<string>(StringComparer.Ordinal);
            var puzzleIds = new HashSet<string>(StringComparer.Ordinal);
            foreach (var room in content.rooms)
            {
                if (room == null) { errors.Add("Null room."); continue; }
                Id(room.id, ids, errors);
                if (room.hotspots == null) { errors.Add("Null hotspot list: " + room.id); continue; }
                foreach (var h in room.hotspots)
                {
                    if (h == null) { errors.Add("Null hotspot: " + room.id); continue; }
                    if (!string.IsNullOrEmpty(h.solvesPuzzle)) puzzleIds.Add(h.solvesPuzzle);
                }
            }
            foreach (var item in content.items)
            {
                if (item == null) { errors.Add("Null item."); continue; }
                Id(item.id, ids, errors);
                if (item.uses < 1) errors.Add("Invalid item uses: " + item.id);
            }
            foreach (var clue in content.clues)
            {
                if (clue == null) { errors.Add("Null clue."); continue; }
                Id(clue.id, ids, errors);
                if (string.IsNullOrWhiteSpace(clue.title) || string.IsNullOrWhiteSpace(clue.body)) errors.Add("Empty clue: " + clue.id);
            }
            foreach (var dialogue in content.dialogues)
            {
                if (dialogue == null) { errors.Add("Null dialogue."); continue; }
                Id(dialogue.id, ids, errors);
                if (dialogue.lines == null || dialogue.lines.Length == 0 || Array.Exists(dialogue.lines, string.IsNullOrWhiteSpace))
                    errors.Add("Empty dialogue: " + dialogue.id);
            }
            foreach (var initialItem in content.initialItems ?? Array.Empty<ItemDefinition>())
                if (initialItem == null || !content.items.Contains(initialItem)) errors.Add("Unknown initial item.");
            foreach (var d in content.dialogues) {
                if (d == null) continue;
                if (!string.IsNullOrEmpty(d.puzzleOnComplete)) puzzleIds.Add(d.puzzleOnComplete);
                if (!string.IsNullOrEmpty(d.clueOnComplete) && content.Clue(d.clueOnComplete) == null) errors.Add("Unknown dialogue clue: " + d.id);
            }
            if (content.Room(content.startRoomId) == null) errors.Add("Unknown start room.");
            if (!(content.isStoryDemo && string.IsNullOrEmpty(content.completionPuzzleId)) &&
                !puzzleIds.Contains(content.completionPuzzleId ?? "")) errors.Add("Completion puzzle is never solved.");
            foreach (var room in content.rooms)
            {
                if (room?.hotspots == null) continue;
                if (room.changedPastBackground != null && !puzzleIds.Contains(room.pastBackgroundAfterPuzzle ?? ""))
                    errors.Add("Past background has no puzzle trigger: " + room.id);
                foreach (var h in room.hotspots)
                {
                    if (h == null) continue;
                    Id(h.id, ids, errors);
                    foreach (var clueId in h.requiredClues ?? Array.Empty<string>())
                        if (content.Clue(clueId) == null) errors.Add("Unknown required clue: " + h.id);
                    if (!string.IsNullOrEmpty(h.visibleAfterClue) && content.Clue(h.visibleAfterClue) == null)
                        errors.Add("Unknown visibility clue: " + h.id);
                    if (h.opensPastDoor && (room.chapter != 4 || h.kind != InteractionKind.Travel || content.Room(h.destinationRoom)?.pastOnly != true))
                        errors.Add("Invalid past door: " + h.id);
                    if (h.protectionItem != null && !content.items.Contains(h.protectionItem)) errors.Add("Unknown protection item: " + h.id);
                    if (string.IsNullOrWhiteSpace(h.label) || string.IsNullOrWhiteSpace(h.response)) errors.Add("Missing label/feedback: " + h.id);
                    if (!Enum.IsDefined(typeof(InteractionKind), h.kind)) errors.Add("Unknown interaction kind: " + h.id);
                    if (!Finite(h.bounds.x) || !Finite(h.bounds.y) || !Finite(h.bounds.width) || !Finite(h.bounds.height) ||
                        h.bounds.width <= 0 || h.bounds.height <= 0 || h.bounds.xMin < 0 || h.bounds.yMin < 0 ||
                        h.bounds.xMax > 1 || h.bounds.yMax > 1) errors.Add("Invalid hotspot bounds: " + h.id);
                    foreach (var puzzle in new[] { h.requiredPuzzle, h.visibleAfterPuzzle, h.hiddenAfterPuzzle }
                        .Concat(h.requiredPuzzles ?? Array.Empty<string>()).Concat(h.visibleAfterPuzzles ?? Array.Empty<string>()))
                        if (!string.IsNullOrEmpty(puzzle) && !puzzleIds.Contains(puzzle)) errors.Add("Puzzle has no producer: " + h.id + " -> " + puzzle);
                    if ((h.kind == InteractionKind.Pickup || h.kind == InteractionKind.UseItem) &&
                        (h.item == null || !Array.Exists(content.items, x => x == h.item))) errors.Add("Unknown item: " + h.id);
                    if (h.kind == InteractionKind.ReadClue && content.Clue(h.clueId) == null) errors.Add("Unknown clue: " + h.id);
                    if (h.kind == InteractionKind.Examine) ValidateExamination(content, h, errors);
                    if (h.kind == InteractionKind.WoodBox &&
                        (content.woodBox == null || content.woodBox.roomId != room.id || content.woodBox.hotspotId != h.id ||
                         content.woodBox.puzzleId != h.solvesPuzzle))
                        errors.Add("Unbound wood box hotspot: " + h.id);
                    if (h.kind == InteractionKind.Minigame &&
                        (h.minigame == null || h.minigame.roomId != room.id || h.minigame.hotspotId != h.id ||
                         string.IsNullOrWhiteSpace(h.minigame.puzzleId) || h.minigame.puzzleId != h.solvesPuzzle))
                        errors.Add("Unbound minigame hotspot: " + h.id);
                    if (h.minigame is LockPickDefinition cabinet) ValidateLockPick(content, h, cabinet, errors);
                    if (h.kind == InteractionKind.EvidencePuzzle) ValidateEvidencePuzzle(content, h, errors);
                    if ((h.kind == InteractionKind.Talk || !string.IsNullOrEmpty(h.dialogueId)) &&
                        content.Dialogue(h.dialogueId) == null) errors.Add("Unknown dialogue: " + h.id);
                    if (h.kind == InteractionKind.Travel && content.Room(h.destinationRoom) == null) errors.Add("Unknown destination: " + h.id);
                    if (h.kind == InteractionKind.GoodEnding &&
                        (content.Room(h.destinationRoom)?.ending != StoryEnding.Good ||
                         content.Room(h.destinationRoom)?.presentOnly != true || (h.requiredPuzzles?.Length ?? 0) < 3 ||
                         h.requiredClues == null || h.requiredClues.Length == 0))
                        errors.Add("Ungated or invalid Good Ending: " + h.id);
                    if (h.kind == InteractionKind.BadEnding &&
                        (room.chapter != 8 || content.Room(h.destinationRoom)?.ending != StoryEnding.Bad || !h.visibleWhenReady))
                        errors.Add("Invalid final sacrifice branch: " + h.id);
                    if (h.encounterAction == EncounterAction.WardOff && h.item?.id != content.encounter?.knifeItem)
                        errors.Add("Invalid encounter knife: " + h.id);
                    if (!Finite(h.apparitionSeconds) || h.apparitionSeconds < 0 || h.apparitionSeconds > 3)
                        errors.Add("Invalid apparition duration: " + h.id);
                    if (!Finite(h.apparitionLeadIn) || h.apparitionLeadIn < 0 || h.apparitionLeadIn > 3 ||
                        (h.apparitionLeadIn > 0 && (h.apparitionSeconds <= 0 || string.IsNullOrWhiteSpace(h.apparitionWarning))) ||
                        (h.apparitionApproaches && h.apparitionRecedes))
                        errors.Add("Invalid apparition staging: " + h.id);
                    if (h.apparitionSeconds > 0) {
                        if (h.hiddenAfterEvent != "interaction:" + h.id || h.artworkBounds.width <= 0 || h.artworkBounds.height <= 0)
                            errors.Add("Apparition must be a one-shot visual event: " + h.id);
                        if (!string.IsNullOrEmpty(h.afterApparition) && !room.hotspots.Any(x => x.id == h.afterApparition))
                            errors.Add("Unknown apparition follow-up: " + h.id);
                    }
                    if (!string.IsNullOrEmpty(h.unlocksRoom) && content.Room(h.unlocksRoom) == null) errors.Add("Unknown unlock: " + h.id);
                }
            }
            var route = content.encounter?.route;
            if (route != null && route.Length > 0 &&
                (route.Length < 2 || route.Distinct().Count() != route.Length || route.Any(id => content.Room(id) == null)))
                errors.Add("The encounter patrol must contain distinct existing rooms.");
            ValidateHorror(content, errors);
            ValidateInvestigationDocuments(content, errors);
            ValidateWoodBox(content, errors);
            return errors;
        }

        private static void ValidateWoodBox(AdventureDefinition content, List<string> errors)
        {
            var box = content.woodBox;
            if (box == null) return;
            var room = content.Room(box.roomId);
            var entry = room?.hotspots?.FirstOrDefault(h => h != null && h.id == box.hotspotId);
            var reward = room?.hotspots?.FirstOrDefault(h => h != null && h.id == box.rewardHotspot);
            if (string.IsNullOrWhiteSpace(box.puzzleId) || entry?.kind != InteractionKind.WoodBox ||
                reward?.kind != InteractionKind.Examine || reward.visibleAfterPuzzle != box.puzzleId ||
                content.Clue(box.sourceClue) == null || box.legacyRewardClues == null ||
                box.legacyRewardClues.Any(id => content.Clue(id) == null))
                errors.Add("Missing wood box source, interaction or document reward.");
            if (box.views == null || box.views.Length < 3 || box.views.Any(sprite => sprite == null) ||
                box.frame == null || box.lid == null || box.petal == null || box.opened == null || box.reward == null ||
                !InsideSurface(box.latchHit) || !InsideSurface(box.markHit) ||
                !InsideSurface(box.lidGrip) || !InsideSurface(box.rewardHit))
                errors.Add("Missing artwork or hit area in the wood box.");
            if (box.columns < 3 || box.rows < 2 || box.rails == null || box.rails.Length == 0 ||
                box.mainRail < 0 || box.mainRail >= box.rails.Length ||
                box.rails.Any(rail => rail == null || rail.sprite == null || rail.length < 2) ||
                !box.rails[box.mainRail].horizontal)
                errors.Add("Invalid sliding layout.");
            else
            {
                var occupied = new HashSet<Vector2Int>();
                foreach (var rail in box.rails)
                    for (int i = 0; i < rail.length; i++)
                    {
                        var cell = rail.horizontal
                            ? new Vector2Int(rail.start + i, rail.line) : new Vector2Int(rail.line, rail.start + i);
                        if (cell.x < 0 || cell.y < 0 || cell.x >= box.columns || cell.y >= box.rows || !occupied.Add(cell))
                            errors.Add("Wood box rails overlap or start outside their grooves.");
                    }
            }
            if (box.petalOrder == null || !box.petalOrder.OrderBy(index => index).SequenceEqual(new[] { 0, 1, 2, 3 }) ||
                new[] { box.inspectHints, box.slidingHints, box.petalHints }.Any(hints =>
                    hints == null || hints.Length != 3 || hints.Any(string.IsNullOrWhiteSpace)) ||
                box.turnCue == null || box.metalCue == null || box.caughtCue == null || box.petalCue == null || box.lidCue == null)
                errors.Add("Missing flower order, hints or physical wood box cues.");

            static bool InsideSurface(Rect bounds) => bounds.width > 0 && bounds.height > 0 &&
                bounds.xMin >= 0 && bounds.yMin >= 0 && bounds.xMax <= 1 && bounds.yMax <= 1;
        }

        private static void ValidateLockPick(AdventureDefinition content, AdventureHotspot hotspot,
            LockPickDefinition cabinet, List<string> errors)
        {
            if (hotspot.kind != InteractionKind.Minigame || hotspot.item == null || !content.items.Contains(hotspot.item) ||
                cabinet.housing == null || cabinet.pin == null || cabinet.spring == null || cabinet.lever == null || cabinet.pick == null ||
                cabinet.leverCue == null || cabinet.seatCue == null || cabinet.slipCue == null || cabinet.openCue == null ||
                cabinet.hints?.Length != 3 || cabinet.hints.Any(string.IsNullOrWhiteSpace))
                errors.Add("Missing lock pick tool, artwork, cues or hints: " + hotspot.id);
            var pins = cabinet.pins;
            if (pins == null || pins.Length < 4 || pins.Length > 5 || !Finite(cabinet.tolerance) ||
                cabinet.tolerance < .035f || cabinet.tolerance > .16f ||
                !Finite(cabinet.seam) || cabinet.seam < .35f || cabinet.seam > .65f ||
                !Finite(cabinet.leverPivot.x) || !Finite(cabinet.leverPivot.y) ||
                cabinet.leverPivot.x < 0 || cabinet.leverPivot.x > 1 || cabinet.leverPivot.y < 0 || cabinet.leverPivot.y > 1)
            {
                errors.Add("Invalid lock pick layout: " + hotspot.id);
                return;
            }
            for (int i = 0; i < pins.Length; i++)
            {
                var pin = pins[i];
                if (pin == null || !Finite(pin.lane) || pin.lane < .1f || pin.lane > .9f ||
                    !Finite(pin.seat) || pin.seat < .26f || pin.seat > .79f ||
                    pin.afterPin < -1 || pin.afterPin >= pins.Length ||
                    (i > 0 && pin.lane - pins[i - 1].lane < .085f))
                {
                    errors.Add("Invalid lock pick pin: " + hotspot.id + " / " + i);
                    return;
                }
            }
            for (int i = 0; i < pins.Length; i++)
            {
                int cursor = i;
                for (int count = 0; count < pins.Length && cursor >= 0; count++) cursor = pins[cursor].afterPin;
                if (cursor < 0) continue;
                errors.Add("Cyclic lock pick dependency: " + hotspot.id);
                return;
            }
        }

        private static void ValidateInvestigationDocuments(AdventureDefinition content, List<string> errors)
        {
            if (content.investigationDocuments == null) return;
            InvestigationDocuments library;
            try { library = InvestigationDocuments.Read(content.investigationDocuments); }
            catch (ArgumentException exception)
            {
                errors.Add("Invalid investigation documents: " + exception.Message);
                return;
            }
            if (library?.pages == null || library.questions == null ||
                library.pages.Any(page => page == null || string.IsNullOrWhiteSpace(page.id)) ||
                library.pages.GroupBy(page => page.id).Any(group => group.Count() > 1))
            {
                errors.Add("Missing or duplicate investigation document IDs.");
                return;
            }
            foreach (var room in content.rooms.Where(room => room.chapter is 7 or 8))
                foreach (var hotspot in room.hotspots)
                {
                    foreach (var surface in hotspot.examination?.surfaces ?? Array.Empty<AdventureEvidenceSurface>())
                    {
                        if (string.IsNullOrEmpty(surface.documentId)) continue;
                        if (string.IsNullOrWhiteSpace(library.Page(surface.documentId)?.body))
                            errors.Add("Missing page for " + hotspot.id + ": " + surface.documentId);
                    }
                    if (hotspot.kind == InteractionKind.EvidencePuzzle && hotspot.evidencePuzzle?.hints?.Length != 3)
                        errors.Add("Investigation clue needs three hint levels: " + hotspot.id);
                }
            foreach (var dialogue in content.dialogues.Where(dialogue => !string.IsNullOrEmpty(dialogue.documentId)))
            {
                var page = library.Page(dialogue.documentId);
                if (page?.transcript?.Length != dialogue.lines.Length || page.transcript.Any(string.IsNullOrWhiteSpace))
                    errors.Add("Transcript and dialogue pages differ: " + dialogue.id);
            }
            foreach (var page in library.pages.Where(page => !string.IsNullOrEmpty(page.inventoryItem)))
                if (content.Item(page.inventoryItem) == null || string.IsNullOrWhiteSpace(page.body))
                    errors.Add("Invalid item document: " + page.id);
        }

        private static void ValidateHorror(AdventureDefinition content, List<string> errors)
        {
            var profile = content.horror;
            if (profile == null) return;
            var ids = new HashSet<string>();
            foreach (var evt in profile.events)
            {
                bool knownRoom = evt.sceneId == "M8_*" || content.Room(evt.sceneId)?.chapter is 7 or 8;
                if (!knownRoom || !ids.Add(evt.eventId) || string.IsNullOrEmpty(evt.eventId) ||
                    string.IsNullOrEmpty(evt.key) || evt.steps.Length == 0 || evt.dread < 0 || evt.dread > 10)
                    errors.Add("Invalid horror event: " + evt.eventId);
                foreach (var step in evt.steps)
                    if (!Finite(step.delay) || step.delay < 0 || step.sound != null && string.IsNullOrEmpty(step.caption))
                        errors.Add("Horror step lacks a valid delay or visual caption: " + evt.eventId);
            }
            if (profile.events.Count(e => e.jumpScare && e.sceneId.StartsWith("M7_", StringComparison.Ordinal)) > 1 ||
                profile.events.Count(e => e.jumpScare && e.sceneId.StartsWith("M8_", StringComparison.Ordinal)) > 2 ||
                profile.events.Any(e => e.jumpScare && (e.trigger != HorrorTrigger.Encounter || e.key != "Pursue")))
                errors.Add("The jumpscare caps or warning requirements are violated.");
            if (content.encounter == null || content.encounter.warningSeconds is < 3 or > 5 ||
                content.encounter.respiteSeconds is < 20 or > 40 || content.encounter.hostileRespiteSeconds is < 20 or > 40 ||
            content.encounter.warningLullaby == null || content.encounter.warningFootsteps == null ||
            !Finite(content.encounter.warningFootstepDelay) || content.encounter.warningFootstepDelay <= 0 ||
            content.encounter.warningFootstepDelay >= content.encounter.warningSeconds ||
            content.Item(content.encounter.protectionItem) == null)
            errors.Add("Invalid reactive encounter timings, warning sounds or protection item.");
            if (profile.layers.Any(layer => layer.clip == null) || profile.props.Any(prop => prop.sprite == null || content.Room(prop.sceneId) == null))
                errors.Add("Missing layered audio or scene artwork.");
        }

        private static void ValidateEvidencePuzzle(AdventureDefinition content, AdventureHotspot hotspot, List<string> errors)
        {
            var puzzle = hotspot.evidencePuzzle;
            if (puzzle == null || string.IsNullOrWhiteSpace(puzzle.prompt) ||
                string.IsNullOrWhiteSpace(puzzle.incorrectResponse) || string.IsNullOrWhiteSpace(hotspot.solvesPuzzle))
            {
                errors.Add("Missing evidence puzzle definition: " + hotspot.id);
                return;
            }

            var options = new HashSet<string>(StringComparer.Ordinal);
            foreach (var option in puzzle.options ?? Array.Empty<AdventureEvidenceOption>())
            {
                if (option == null || string.IsNullOrWhiteSpace(option.label) ||
                    string.IsNullOrWhiteSpace(option.id) || !options.Add(option.id))
                    errors.Add("Empty/duplicate evidence option: " + hotspot.id);
            }
            var answer = puzzle.answer ?? Array.Empty<string>();
            if (options.Count < 2 || answer.Length == 0 ||
                answer.Distinct(StringComparer.Ordinal).Count() != answer.Length || answer.Any(id => !options.Contains(id)))
                errors.Add("Invalid evidence answer: " + hotspot.id);
            if (!string.IsNullOrEmpty(hotspot.clueId) && content.Clue(hotspot.clueId) == null)
                errors.Add("Unknown evidence reward: " + hotspot.id);
            var linkAnswers = new HashSet<string>(StringComparer.Ordinal);
            foreach (var link in puzzle.links ?? Array.Empty<AdventureEvidenceLink>())
            {
                if (link == null || options.Count < 3 || string.IsNullOrWhiteSpace(link.question) ||
                    string.IsNullOrWhiteSpace(link.incorrectResponse) || link.candidates == null ||
                    link.candidates.Distinct().Count() < 2 || link.candidates.Any(id => content.Clue(id) == null) ||
                    !link.candidates.Contains(link.answerClue) || !linkAnswers.Add(link.answerClue) ||
                    !(hotspot.requiredClues ?? Array.Empty<string>()).Contains(link.answerClue))
                    errors.Add("Invalid evidence source link: " + hotspot.id);
            }
        }

        private static void ValidateExamination(AdventureDefinition content, AdventureHotspot hotspot, List<string> errors)
        {
            var examination = hotspot.examination;
            if (examination == null || string.IsNullOrWhiteSpace(examination.introduction) ||
                examination.surfaces == null || examination.surfaces.Length == 0)
            {
                errors.Add("Missing examination surfaces: " + hotspot.id);
                return;
            }
            var observations = new HashSet<string>(StringComparer.Ordinal);
            foreach (var surface in examination.surfaces)
            {
                if (surface == null || string.IsNullOrWhiteSpace(surface.label) || surface.artwork == null ||
                    surface.observations == null ||
                    content.investigationDocuments == null && surface.observations.Length == 0)
                {
                    errors.Add("Missing examination surface artwork or details: " + hotspot.id);
                    continue;
                }
                foreach (var observation in surface.observations)
                    if (observation == null || string.IsNullOrWhiteSpace(observation.label) ||
                        content.Clue(observation.clueId) == null || !observations.Add(observation.clueId))
                        errors.Add("Unknown or duplicate observation: " + hotspot.id);
            }
            if (content.investigationDocuments != null && observations.Count == 0)
                errors.Add("An investigation needs at least one recordable detail: " + hotspot.id);
        }

        private static bool Finite(float value) => !float.IsNaN(value) && !float.IsInfinity(value);
        private static void Id(string id, HashSet<string> ids, List<string> errors)
        { if (string.IsNullOrWhiteSpace(id) || !ids.Add(id)) errors.Add("Empty/duplicate ID: " + id); }
    }
}
