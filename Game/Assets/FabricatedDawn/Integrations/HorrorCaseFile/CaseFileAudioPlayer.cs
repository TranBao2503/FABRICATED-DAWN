using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace FabricatedDawn.CaseFile
{
    [DisallowMultipleComponent]
    public sealed class CaseFileAudioPlayer : MonoBehaviour
    {
        public const string PreferencePrefix="FabricatedDawn.Audio.";
        CaseFileSoundLibrary library;
        AudioSource ui, effects, story, ambience;
        string context, loopKey;
        int generation;
        bool worldPaused;
        float uiGain=1,effectGain=1,storyGain=1;
        readonly Dictionary<string,float> lastPlayed=new Dictionary<string,float>();
        readonly Dictionary<AudioSource,int> playback=new Dictionary<AudioSource,int>();
        public float Master { get; private set; }=.7f;
        public float EffectsLevel { get; private set; }=.8f;
        public float AmbienceLevel { get; private set; }=.55f;
        public string LastCueId { get; private set; }
        public AudioSource AmbienceSource=>ambience;
        public AudioSource InterfaceSource=>ui;
        public AudioSource EffectsSource=>effects;
        public AudioSource StorySource=>story;
#if UNITY_EDITOR
        public readonly List<string> PlayedCues=new List<string>();
#endif
        public void Initialize(CaseFileSoundLibrary value)
        {
            library=value;
            if(ui==null)
            {
                ui=Source("Interface");effects=Source("Effects");story=Source("Story");ambience=Source("Ambience");
                ambience.loop=true;
                if(FindObjectsByType<AudioListener>(FindObjectsSortMode.None).Length==0)
                    gameObject.AddComponent<AudioListener>();
            }
            Master=Mathf.Clamp01(PlayerPrefs.GetFloat(PreferencePrefix+"Master",.7f));
            EffectsLevel=Mathf.Clamp01(PlayerPrefs.GetFloat(PreferencePrefix+"Effects",.8f));
            AmbienceLevel=Mathf.Clamp01(PlayerPrefs.GetFloat(PreferencePrefix+"Ambience",.55f));
            ApplyLevels();
        }
        AudioSource Source(string label)
        {
            var child=new GameObject("FD Audio - "+label);child.transform.SetParent(transform,false);
            var source=child.AddComponent<AudioSource>();
            source.playOnAwake=false;source.spatialBlend=0;source.dopplerLevel=0;source.priority=label=="Interface"?32:64;
            return source;
        }
        public void SetLevels(float master,float effect,float ambient,bool persist=true)
        {
            Master=Mathf.Clamp01(master);EffectsLevel=Mathf.Clamp01(effect);AmbienceLevel=Mathf.Clamp01(ambient);ApplyLevels();
            if(!persist)return;
            PlayerPrefs.SetFloat(PreferencePrefix+"Master",Master);
            PlayerPrefs.SetFloat(PreferencePrefix+"Effects",EffectsLevel);
            PlayerPrefs.SetFloat(PreferencePrefix+"Ambience",AmbienceLevel);
            PlayerPrefs.Save();
        }
        void ApplyLevels()
        {
            if(ui==null)return;
            ui.volume=Master*EffectsLevel*uiGain;effects.volume=Master*EffectsLevel*effectGain;
            story.volume=Master*EffectsLevel*storyGain;ambience.volume=Master*AmbienceLevel*(loopKey=="street"?.16f:.2f);
        }
        public bool Play(string id,bool allowSupernatural=false)
        {
            var cue=library==null?null:library.Cue(id);
            if(cue==null||cue.clip==null||(cue.supernatural&&!allowSupernatural))return false;
            if(worldPaused&&cue.bus!=CaseFileSoundBus.Interface)return false;
            if(lastPlayed.TryGetValue(id,out var previous)&&Time.unscaledTime-previous<.09f)return false;
            lastPlayed[id]=Time.unscaledTime;
            var source=cue.bus==CaseFileSoundBus.Interface?ui:cue.bus==CaseFileSoundBus.Effects?effects:story;
            if(cue.bus==CaseFileSoundBus.Interface)uiGain=cue.gain;
            else if(cue.bus==CaseFileSoundBus.Effects)effectGain=cue.gain;else storyGain=cue.gain;
            ApplyLevels();source.clip=cue.clip;source.panStereo=0;source.Play();
            int serial=playback.TryGetValue(source,out var number)?number+1:1;playback[source]=serial;
            LastCueId=id;
#if UNITY_EDITOR
            if(PlayedCues.Count>=256)PlayedCues.RemoveAt(0);PlayedCues.Add(id);
#endif
            if(cue.maxSeconds>0&&cue.maxSeconds<cue.clip.length)StartCoroutine(StopAfter(source,cue.clip,cue.maxSeconds,generation,serial));
            return true;
        }
        IEnumerator StopAfter(AudioSource source,AudioClip clip,float seconds,int version,int serial)
        {
            float elapsed=0;
            while(version==generation&&elapsed<seconds){if(!worldPaused||source==ui)elapsed+=Time.unscaledDeltaTime;yield return null;}
            if(version==generation&&source!=null&&source.clip==clip&&playback[source]==serial)source.Stop();
        }
        public void FollowUp(string cue,float seconds,bool allowSupernatural)
            =>StartCoroutine(Delayed(cue,seconds,allowSupernatural,generation));
        IEnumerator Delayed(string cue,float seconds,bool allow,int version)
        {
            float elapsed=0;
            while(version==generation&&elapsed<seconds){if(!worldPaused)elapsed+=Time.unscaledDeltaTime;yield return null;}
            if(version==generation)Play(cue,allow);
        }
        public void SetContext(string value)
        {
            if(value==context)return;
            context=value;generation++;effects.Stop();story.Stop();
        }
        public void SetAmbience(string key)
        {
            if(key==loopKey)return;
            loopKey=key;ambience.Stop();ambience.clip=key=="fan"?library?.fanLoop:key=="street"?library?.streetLoop:null;
            ApplyLevels();if(ambience.clip!=null&&!worldPaused)ambience.Play();
        }
        public void SetWorldPaused(bool value)
        {
            if(value==worldPaused)return;worldPaused=value;
            foreach(var source in new[]{effects,story,ambience})
            {
                if(source==null)continue;
                if(value)source.Pause();
                else if(source==ambience&&loopKey!=null&&source.clip!=null&&!source.isPlaying){source.UnPause();if(!source.isPlaying)source.Play();}
                else source.UnPause();
            }
        }
        public void StopWorld()
        {
            generation++;effects?.Stop();story?.Stop();ambience?.Stop();loopKey=null;context=null;
        }
        public void StopAll()
        {
            StopAllCoroutines();StopWorld();ui?.Stop();lastPlayed.Clear();worldPaused=false;
        }
        void OnDisable()=>StopAll();
    }
}

