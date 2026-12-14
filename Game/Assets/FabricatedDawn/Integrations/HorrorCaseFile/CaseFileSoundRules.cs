using System;

namespace FabricatedDawn.CaseFile
{
    public static class CaseFileSoundRules
    {
        public static bool AllowsSupernatural(AdventureSession session)
        {
            var id=session.CurrentRoom.id;
            if(id.StartsWith("M1_DAY_",StringComparison.Ordinal)||id=="M1_DAYS_LATER"||id=="RUSH_INTRO")return false;
            return session.CurrentRoom.chapter>=2||session.Story.State.solvedPuzzles.Contains("M1_SIGNS_BEGIN");
        }
        public static string Ambience(AdventureSession session)
        {
            var room=session.CurrentRoom;
            if(room.introCard||room.isTitleCard||room.ending!=StoryEnding.None||session.Story.State.world!=WorldPhase.Present)return null;
            var id=room.id;
            if(id.Contains("SHRINE"))return null;
            if(id=="DEMO_LIVING"&&session.Story.State.solvedPuzzles.Contains("DEMO_GAME_START"))return null;
            if(id.Contains("ALLEY")||id=="M3_STREET"||id=="M3_SHOP")return "street";
            if(id.Contains("BED")||id.Contains("LIVING")||id=="M1_READY"||id=="M1_LATER"||id=="M3_HOME"||id=="M3_PHONE"||id=="M3_PACK_ROOM")return "fan";
            return null;
        }
        public static string DefaultCue(AdventureHotspot hotspot)
        {
            if(!string.IsNullOrEmpty(hotspot.toggleEvent))return "switch";
            switch(hotspot.kind)
            {
                case InteractionKind.Pickup:return "pickup";
                case InteractionKind.Talk:return "dialogue-open";
                case InteractionKind.ReadClue:return "examine";
                case InteractionKind.UseItem:return "item-select";
                case InteractionKind.Travel:
                    if(hotspot.id.Contains("STAIRS")||hotspot.id.Contains("LIVING_UP")||hotspot.id.Contains("HALL_DOWN")||
                       hotspot.id=="DEMO_ESCAPE_UP"||hotspot.id=="M4_PAST_UP"||hotspot.id=="M4_PAST_DOWN"||
                       hotspot.id=="M3_LEAVE"||hotspot.id=="M3_HOME_PACK"||hotspot.id=="M1_NEXT_EVENING")return "stairs";
                    if(hotspot.destinationRoom=="RUSH_INTRO"||hotspot.destinationRoom=="M1_DAYS_LATER"||
                       hotspot.destinationRoom=="M1_LATER"||hotspot.destinationRoom=="M1_BED_NIGHT"||
                       hotspot.id=="M1_DAYS_LATER_NEXT"||hotspot.id=="RUSH_TO_M3")return "back";
                    return "footsteps";
                default:return "click";
            }
        }
    }
}

