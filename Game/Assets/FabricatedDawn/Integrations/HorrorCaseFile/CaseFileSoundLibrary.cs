using System;
using UnityEngine;

namespace FabricatedDawn.CaseFile
{
    public enum CaseFileSoundBus { Interface, Effects, Story }
    [Serializable] public sealed class CaseFileSoundCue
    {
        public string id;
        public AudioClip clip;
        [Range(0,1)] public float gain=.5f;
        public CaseFileSoundBus bus;
        public bool supernatural;
        public float maxSeconds;
    }
    [Serializable] public sealed class CaseFileSoundBinding
    {
        public string hotspotId, cue, followUp;
        public float followUpDelay;
        public bool firstTimeOnly;
    }
    [CreateAssetMenu(menuName="Fabricated Dawn/Sound Library")]
    public sealed class CaseFileSoundLibrary : ScriptableObject
    {
        public CaseFileSoundCue[] cues=Array.Empty<CaseFileSoundCue>();
        public CaseFileSoundBinding[] bindings=Array.Empty<CaseFileSoundBinding>();
        public AudioClip fanLoop, streetLoop;
        public CaseFileSoundCue Cue(string id)=>Array.Find(cues,c=>c!=null&&c.id==id);
        public CaseFileSoundBinding Binding(string id)=>Array.Find(bindings,b=>b!=null&&b.hotspotId==id);
    }
}

