using UnityEngine;
using UnityEngine.UIElements;

namespace FabricatedDawn.CaseFile
{
    public sealed partial class CaseFileAdventureUI
    {
        public CaseFileCharacterLibrary characterLibrary;
        Sprite CharacterArtwork(AdventureHotspot actor)
        {
            if(actor.artwork!=null)return actor.artwork;
            var art=characterLibrary!=null?characterLibrary.Find(actor.characterTag):null;
            if(art==null)return null;
            if(session.ActiveDialogue!=null&&session.ActiveDialogue.speaker==actor.characterTag)return art.talk;
            return ArtMoodFor(session)==SceneArtMood.Day?art.neutral:art.uneasy;
        }
        Sprite RitualArtwork(int round)=>characterLibrary==null?null:round==4?characterLibrary.smilingGhostBack:
            characterLibrary.Find(new[]{"Bia","Băng","Bảo"}[Mathf.Clamp(round-1,0,2)])?.ritualBack;
        bool HasLivingCharacter(AdventureHotspot actor)=>actor.artwork==null&&characterLibrary!=null&&characterLibrary.Find(actor.characterTag)!=null&&
            (session.CurrentRoom.id=="M1_DAY_LIVING"||session.CurrentRoom.id=="M1_LIVING"||session.CurrentRoom.id=="M1_READY");
        Rect CharacterSceneBounds(AdventureHotspot actor)=>HasLivingCharacter(actor)?
            new Rect(actor.characterTag=="Bia"?.22f:actor.characterTag=="Băng"?.42f:.54f,.24f,.19f,.42f):actor.artworkBounds;
        Rect CharacterHitBounds(AdventureHotspot actor)
        {
            if(!HasLivingCharacter(actor))return actor.bounds;
            var area=CharacterSceneBounds(actor);return new Rect(area.x+.045f,area.y+.01f,.10f,area.height-.01f);
        }
        void AddCharacterMotion(VisualElement image,string tag)
        {
            if(characterLibrary==null||characterLibrary.Find(tag)==null)return;
            image.style.transformOrigin=new TransformOrigin(Length.Percent(50),Length.Percent(100),0);
            float elapsed=tag=="Bia"?0:tag=="Băng"?1.7f:3.2f,last=Time.realtimeSinceStartup;
            image.schedule.Execute(()=>{
                float now=Time.realtimeSinceStartup,dt=Mathf.Clamp(now-last,0,.1f);last=now;
                if(paused||CurrentScreen!=CaseFileScreen.Hud)return;
                elapsed+=dt;float breath=Mathf.Sin(elapsed*1.7f);
                // Feet remain planted while the upper body breathes. No 3D object is involved.
                image.style.scale=new Scale(new Vector3(1+breath*.0025f,1+breath*.004f,1));
            }).Every(32);
        }
        Sprite ApparitionArtwork(AdventureHotspot actor)=>actor.artwork!=null?actor.artwork:
            actor.id=="RUSH_STRANGER"&&characterLibrary!=null?characterLibrary.smilingGhost:null;
    }
}
