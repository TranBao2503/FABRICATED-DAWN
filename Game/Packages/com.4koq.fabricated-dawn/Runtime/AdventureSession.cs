using System;
using UnityEngine;

namespace FabricatedDawn
{
    public sealed class InteractionResult
    {
        public bool succeeded;
        public bool checkpoint;
        public string message;
        public string clueId;
        public Sprite examinedArtwork;
    }

    // UI, automated checks and future scene controllers share this interaction path.
    public sealed class AdventureSession
    {
        public AdventureDefinition Content { get; }
        public StorySession Story { get; }
        public string SelectedItemId { get; private set; }
        public DialogueDefinition ActiveDialogue { get; private set; }
        public int DialogueLine { get; private set; }
        public AdventureRoom CurrentRoom => Content.Room(Story.State.roomId);
        public bool IsRoomLightOff => !string.IsNullOrEmpty(CurrentRoom.lightsOffEvent) &&
            Story.State.completedEvents.Contains(CurrentRoom.lightsOffEvent);

        public Sprite BackgroundForView(bool reverse = false)
        {
            var room = CurrentRoom;
            if (reverse && room.reverseBackground != null) return room.reverseBackground;
            if (Story.State.world != WorldPhase.Present) return room.pastBackground;
            var background = room.presentBackground;
            if (room.changedBackground != null && !string.IsNullOrEmpty(room.backgroundAfterPuzzle) &&
                Story.State.solvedPuzzles.Contains(room.backgroundAfterPuzzle)) background = room.changedBackground;
            foreach (var state in room.backgroundStates ?? Array.Empty<AdventureBackgroundState>())
                if (state != null && state.background != null && !string.IsNullOrEmpty(state.afterPuzzle) &&
                    Story.State.solvedPuzzles.Contains(state.afterPuzzle)) background = state.background;
            return background;
        }

        public bool Completed => Story.State.ending == StoryEnding.Good ||
            (!string.IsNullOrEmpty(Content.completionPuzzleId) && Story.State.solvedPuzzles.Contains(Content.completionPuzzleId));
        public string Objective
        {
            get
            {
                if (Completed) return Content.completedObjective;
                string text = Content.initialObjective;
                foreach (var update in Content.objectiveUpdates)
                    if (update != null && Story.State.solvedPuzzles.Contains(update.afterPuzzle)) text = update.text;
                return text;
            }
        }

        public AdventureSession(AdventureDefinition content)
        {
            Content = content ?? throw new ArgumentNullException(nameof(content));
            if (content.Room(content.startRoomId) == null) throw new ArgumentException("Unknown starting room.");
            var start=content.Room(content.startRoomId);
            var initial = new StoryState { roomId = content.startRoomId, chapter=Math.Max(1,start.chapter), world=start.pastOnly?WorldPhase.PastEnclosed:WorldPhase.Present };
            initial.unlockedRooms.Clear(); initial.unlockedRooms.Add(content.startRoomId);
            foreach (var id in content.initiallyUnlockedRooms ?? Array.Empty<string>())
            {
                if (content.Room(id) == null) throw new ArgumentException("Unknown unlocked room: " + id);
                if (!initial.unlockedRooms.Contains(id)) initial.unlockedRooms.Add(id);
            }
            Story = new StorySession(initial);
            foreach (var item in content.initialItems ?? Array.Empty<ItemDefinition>())
                if (item != null) Story.Collect(item);
        }

        public bool SelectItem(string id)
        {
            if (Story.State.ending != StoryEnding.None || ActiveDialogue != null || !Story.State.inventory.Exists(x => x.id == id)) return false;
            SelectedItemId = SelectedItemId == id ? null : id;
            return true;
        }

        public bool IsVisible(AdventureHotspot h)
        {
            if (h == null) return false;
            var state = Story.State;
            return (string.IsNullOrEmpty(h.visibleAfterPuzzle) || state.solvedPuzzles.Contains(h.visibleAfterPuzzle)) &&
                (string.IsNullOrEmpty(h.visibleAfterEvent) || state.completedEvents.Contains(h.visibleAfterEvent)) &&
                Array.TrueForAll(h.visibleAfterPuzzles ?? Array.Empty<string>(), state.solvedPuzzles.Contains) &&
                (string.IsNullOrEmpty(h.hiddenAfterPuzzle) || !state.solvedPuzzles.Contains(h.hiddenAfterPuzzle)) &&
                (string.IsNullOrEmpty(h.hiddenAfterEvent) || !state.completedEvents.Contains(h.hiddenAfterEvent)) &&
                !(h.kind == InteractionKind.Pickup && h.item != null && state.completedEvents.Contains("pickup:" + h.item.id));
        }

        public InteractionResult Interact(string id)
        {
            if (Story.State.ending != StoryEnding.None) return Fail("Bản demo đã kết thúc.");
            if (ActiveDialogue != null) return Fail("Hãy kết thúc hội thoại trước.");
            var h = Array.Find(CurrentRoom.hotspots, x => x != null && x.id == id);
            if (h == null || !IsVisible(h)) return Fail("Không thể tương tác ở đây.");
            if (!string.IsNullOrEmpty(h.requiredPuzzle) && !Story.State.solvedPuzzles.Contains(h.requiredPuzzle))
                return Fail(string.IsNullOrEmpty(h.lockedResponse) ? "Chưa đủ điều kiện." : h.lockedResponse);
            foreach (var required in h.requiredEvents ?? Array.Empty<string>())
                if (!Story.State.completedEvents.Contains(required))
                    return Fail(string.IsNullOrEmpty(h.lockedResponse) ? "Hãy nói chuyện với các bạn trước." : h.lockedResponse);
            foreach (var required in h.requiredPuzzles ?? Array.Empty<string>())
                if (!Story.State.solvedPuzzles.Contains(required))
                    return Fail(string.IsNullOrEmpty(h.lockedResponse) ? "Hãy hoàn thành việc đang làm trước." : h.lockedResponse);
            if (!string.IsNullOrEmpty(h.requiredEvent) && !Story.State.completedEvents.Contains(h.requiredEvent))
                return Fail(string.IsNullOrEmpty(h.lockedResponse) ? "Hãy nghe hết cuộc trò chuyện trước." : h.lockedResponse);
            foreach (var clue in h.requiredClues ?? Array.Empty<string>())
                if (!Story.State.clues.Contains(clue)) return Fail(string.IsNullOrEmpty(h.lockedResponse) ? "Cần đối chiếu thêm lời kể và giấy tờ." : h.lockedResponse);
            if(h.breaksSanctuary&&(h.kind!=InteractionKind.Inspect||!Story.BreakSanctuary()))
                return Fail("Chưa thể vượt qua biến cố trong phòng thờ.");
            switch (h.kind)
            {
                case InteractionKind.Pickup:
                    if (!Story.Collect(h.item)) return Fail("Vật phẩm không còn ở đây.");
                    break;
                case InteractionKind.UseItem:
                    if (h.item == null || SelectedItemId != h.item.id ||
                        !Story.TryUseItem(h.item.id, true, h.consumeItem))
                        return Fail(string.IsNullOrEmpty(SelectedItemId) ? "Chọn vật phẩm trong túi rồi nhấn vào đồ vật."
                            : "Vật phẩm này không phù hợp. Bạn vẫn giữ nguyên vật phẩm.");
                    SelectedItemId = null;
                    break;
                case InteractionKind.ReadClue:
                    if (Content.Clue(h.clueId) == null) return Fail("Thiếu dữ liệu manh mối.");
                    Story.RecordClue(h.clueId);
                    break;
                case InteractionKind.Talk:
                    var dialogue = Content.Dialogue(h.dialogueId);
                    if (dialogue == null || dialogue.lines == null || dialogue.lines.Length == 0) return Fail("Thiếu hội thoại.");
                    ActiveDialogue = dialogue; DialogueLine = 0;
                    break;
                case InteractionKind.Travel:
                    var destination = Content.Room(h.destinationRoom);
                    if (destination == null) return Fail("Lối đi chưa mở.");
                    if (h.protectionItem != null && destination.ending == StoryEnding.Bad &&
                        Story.State.inventory.Exists(i => i.id == h.protectionItem.id) && Story.TryProtection())
                    {
                        Story.RecordChoice("rescue:" + h.id); SelectedItemId = null;
                        return new InteractionResult { succeeded = true, checkpoint = true,
                            message = "Vật hộ thân bỗng nóng rực. Nam lùi lại kịp. Ánh sáng trên vật đã tắt — phải chọn lại đường." };
                    }
                    bool granted=h.unlocksRoom==destination.id&&!Story.State.unlockedRooms.Contains(destination.id);
                    if(granted&&((destination.pastOnly&&Story.State.world!=WorldPhase.PastEnclosed)||(destination.presentOnly&&Story.State.world!=WorldPhase.Present)))
                        return Fail("Lối đi chưa mở trong không gian này.");
                    if(granted)Story.State.unlockedRooms.Add(destination.id);
                    if (h.opensPastDoor)
                    {
                        if (!destination.pastOnly || !Story.OpenPastDoor(h.destinationRoom)) return Fail("Cửa còn bị giữ. Phải tìm đúng lối và mở khóa trước.");
                    }
                    else if ((destination.pastOnly && Story.State.world != WorldPhase.PastEnclosed) ||
                        (destination.presentOnly && Story.State.world != WorldPhase.Present) || !Story.TryTravel(h.destinationRoom, h.leadsOutside))
                        return Fail(string.IsNullOrEmpty(h.lockedResponse) ? "Không thể ra ngoài theo lối này." : h.lockedResponse);
                    SelectedItemId = null;
                    if (CurrentRoom.chapter > 0) Story.State.chapter = CurrentRoom.chapter;
                    Story.State.ending = CurrentRoom.ending;
                    break;
            }
            if(h.childDisposition!=ChildDisposition.None&&!Story.State.completedEvents.Contains("interaction:"+h.id)){
                Story.RecordChoice(h.id);
                if(h.childDisposition==ChildDisposition.Return)Story.State.childTrust++;
                else if(h.childDisposition==ChildDisposition.Harm){Story.State.childHarmed=true;Story.State.childTrust--;}
            }
            if (!string.IsNullOrEmpty(h.solvesPuzzle)) Story.SolvePuzzle(h.solvesPuzzle);
            if (!string.IsNullOrEmpty(h.unlocksRoom) && !Story.State.unlockedRooms.Contains(h.unlocksRoom))
                Story.State.unlockedRooms.Add(h.unlocksRoom);
            string message = h.response;
            if (!string.IsNullOrEmpty(h.toggleEvent))
            {
                if (Story.State.completedEvents.Contains(h.toggleEvent))
                {
                    Story.State.completedEvents.Remove(h.toggleEvent);
                    message = h.alternateResponse;
                }
                else Story.CompleteEvent(h.toggleEvent);
            }
            Story.CompleteEvent("interaction:" + h.id);
            return new InteractionResult { succeeded = true, checkpoint = h.checkpointAfter,
                message = message, examinedArtwork = h.kind == InteractionKind.ReadClue ? h.artwork : null, clueId = h.kind == InteractionKind.ReadClue ? h.clueId : null };
        }

        public bool AdvanceDialogue()
        {
            if (ActiveDialogue == null) return false;
            DialogueLine++;
            if (DialogueLine >= ActiveDialogue.lines.Length)
            {
                Story.CompleteEvent("dialogue:" + ActiveDialogue.id);
                if (!string.IsNullOrEmpty(ActiveDialogue.clueOnComplete)) Story.RecordClue(ActiveDialogue.clueOnComplete);
                if (!string.IsNullOrEmpty(ActiveDialogue.puzzleOnComplete)) Story.SolvePuzzle(ActiveDialogue.puzzleOnComplete);
                ActiveDialogue = null; DialogueLine = 0;
            }
            return true;
        }

        public void Restore(string json)
        {
            var candidate = CheckpointCodec.Restore(json);
            ValidateContentState(candidate);
            Story.RestoreCheckpoint(json);
            SelectedItemId = null; ActiveDialogue = null; DialogueLine = 0;
        }

        public void ValidateContentState(StoryState state)
        {
            if (Content.Room(state.roomId) == null || !state.unlockedRooms.Contains(state.roomId))
                throw new ArgumentException("Save refers to an unknown or locked current room.");
            if ((Content.Room(state.roomId).pastOnly && state.world != WorldPhase.PastEnclosed) ||
                (Content.Room(state.roomId).presentOnly && state.world != WorldPhase.Present))
                throw new ArgumentException("Save world does not match the saved room.");
            if (Content.isStoryDemo && state.ending != Content.Room(state.roomId).ending)
                throw new ArgumentException("Ending does not match the saved room.");
            foreach (var room in state.unlockedRooms)
                if (Content.Room(room) == null) throw new ArgumentException("Unknown room in save: " + room);
            foreach (var entry in state.inventory)
                if (Content.Item(entry.id) == null) throw new ArgumentException("Unknown item in save: " + entry.id);
            foreach (var clue in state.clues)
                if (Content.Clue(clue) == null) throw new ArgumentException("Unknown clue in save: " + clue);
        }

        private static InteractionResult Fail(string message) => new InteractionResult { message = message };
    }
}
