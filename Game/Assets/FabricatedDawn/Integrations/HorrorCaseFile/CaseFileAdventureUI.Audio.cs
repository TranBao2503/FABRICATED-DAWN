using System;
using UnityEngine;
using UnityEngine.UIElements;

namespace FabricatedDawn.CaseFile
{
    public sealed partial class CaseFileAdventureUI
    {
        public CaseFileSoundLibrary audioLibrary;
        CaseFileAudioPlayer audioPlayer;
        public CaseFileAudioPlayer SoundPlayer=>audioPlayer;
        void InitializeAudio()
        {
            if(audioLibrary==null)return;
            audioPlayer=GetComponent<CaseFileAudioPlayer>();
            if(audioPlayer==null)audioPlayer=gameObject.AddComponent<CaseFileAudioPlayer>();
            audioPlayer.Initialize(audioLibrary);
        }
        void Sound(string id)=>audioPlayer?.Play(id,session!=null&&CaseFileSoundRules.AllowsSupernatural(session));
        void SoundScreen(CaseFileScreen previous)
        {
            if(audioPlayer==null)return;
            bool changed=previous!=CurrentScreen;
            if(previous==CaseFileScreen.Ending&&CurrentScreen!=CaseFileScreen.Ending)audioPlayer.InterfaceSource.Stop();
            if(CurrentScreen==CaseFileScreen.MainMenu){audioPlayer.StopWorld();return;}
            if(CurrentScreen==CaseFileScreen.Ending)
            {
                audioPlayer.StopWorld();
                if(changed)Sound(session.Story.State.ending==StoryEnding.Bad?"ending-bad":"ending-good");
                return;
            }
            audioPlayer.SetContext(session.CurrentRoom.id+"|"+session.Story.State.world);
            audioPlayer.SetAmbience(session.CurrentRoom.chapter<7?CaseFileSoundRules.Ambience(session):null);
            if(!changed)return;
            if(CurrentScreen==CaseFileScreen.Inventory)Sound("inventory-open");
            else if(CurrentScreen==CaseFileScreen.Journal)Sound("journal-open");
            else if(CurrentScreen==CaseFileScreen.Pause)Sound("pause");
            else if(previous==CaseFileScreen.Inventory)Sound("inventory-close");
            else if(previous==CaseFileScreen.Journal)Sound("journal-close");
            else if(previous==CaseFileScreen.Pause)Sound("resume");
        }
        void SoundInteraction(AdventureHotspot hotspot,InteractionResult result,bool alreadyDone)
        {
            if(audioPlayer==null||hotspot==null)return;
            if(!result.succeeded){
                bool locked=hotspot.id=="M4_OPEN_DOOR"||(hotspot.id.EndsWith("CABINET_USE",StringComparison.Ordinal)&&string.IsNullOrEmpty(session.SelectedItemId));
                Sound(locked?"door-locked":hotspot.kind==InteractionKind.UseItem?"invalid-item":"reject");return;
            }
            if(session.Story.State.ending!=StoryEnding.None)return;
            if(hotspot.kind==InteractionKind.Travel&&hotspot.protectionItem!=null&&session.CurrentRoom.id!=hotspot.destinationRoom){Sound("protection");return;}
            var binding=audioLibrary.Binding(hotspot.id);
            if(binding!=null)
            {
                if(binding.firstTimeOnly&&alreadyDone)return;
                Sound(binding.cue);
                if(!string.IsNullOrEmpty(binding.followUp))audioPlayer.FollowUp(binding.followUp,binding.followUpDelay,CaseFileSoundRules.AllowsSupernatural(session));
                return;
            }
            Sound(CaseFileSoundRules.DefaultCue(hotspot));
        }
        void SoundButton(string text)
        {
            if(text=="Túi đồ"||text=="Sổ manh mối"||text=="Tạm dừng"||text=="Quay lại")return;
            Sound(text=="Nói tiếp ›"||text=="Khép lại câu chuyện"?"dialogue-next":text=="Đóng"?"examine-close":"click");
        }
        void SoundSettings()
        {
            if(audioPlayer==null)return;
            var card=Card("Âm thanh");
            AudioSlider(card,"Âm lượng chung",audioPlayer.Master,value=>audioPlayer.SetLevels(value,audioPlayer.EffectsLevel,audioPlayer.AmbienceLevel));
            AudioSlider(card,"Tiếng động và giao diện",audioPlayer.EffectsLevel,value=>audioPlayer.SetLevels(audioPlayer.Master,value,audioPlayer.AmbienceLevel));
            AudioSlider(card,"Âm thanh môi trường",audioPlayer.AmbienceLevel,value=>audioPlayer.SetLevels(audioPlayer.Master,audioPlayer.EffectsLevel,value));
            Button(card,"Đóng",CloseOverlay,"fd-nav-button");
        }
        void AudioSlider(VisualElement parent,string label,float value,Action<float> changed)
        {
            var slider=new Slider(label,0,100){value=value*100,showInputField=true};
            slider.name="fd-audio-"+(label=="Âm lượng chung"?"master":label=="Âm thanh môi trường"?"ambience":"effects");
            slider.style.marginBottom=24;slider.style.height=44;slider.style.fontSize=24;
            slider.style.color=new Color(.16f,.16f,.13f);slider.labelElement.style.minWidth=300;
            Vietnamese(slider);
            slider.RegisterValueChangedCallback(evt=>changed(evt.newValue/100f));parent.Add(slider);
        }
    }
}
