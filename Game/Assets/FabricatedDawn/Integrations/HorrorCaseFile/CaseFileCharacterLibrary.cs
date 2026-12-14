using System;
using UnityEngine;

namespace FabricatedDawn.CaseFile
{
    [Serializable] public sealed class CaseFileCharacterArt
    {
        public string tag;
        public Sprite neutral, talk, uneasy, startled, ritualBack, flee, seatedMeal;
    }
    [CreateAssetMenu(menuName="Fabricated Dawn/Character Library")]
    public sealed class CaseFileCharacterLibrary : ScriptableObject
    {
        public CaseFileCharacterArt[] characters=Array.Empty<CaseFileCharacterArt>();
        public Sprite smilingGhost, smilingGhostBack;
        public CaseFileCharacterArt Find(string tag)=>Array.Find(characters,c=>c!=null&&string.Equals(c.tag,tag,StringComparison.OrdinalIgnoreCase));
    }
}
