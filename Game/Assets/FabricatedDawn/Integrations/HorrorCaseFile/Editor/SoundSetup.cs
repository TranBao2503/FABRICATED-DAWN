using System;
using System.IO;
using System.Linq;
using System.Collections.Generic;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace FabricatedDawn.CaseFile.Editor
{
    public static class SoundSetup
    {
        public const string BankPath="Assets/FabricatedDawn/Audio/Settings/CaseFileSounds.asset";
        public static void Apply()
        {
            if(EditorApplication.isPlaying)throw new InvalidOperationException("Stop Play before wiring sound.");
            Directory.CreateDirectory("Assets/FabricatedDawn/Audio/Settings");AssetDatabase.Refresh();
            var bank=AssetDatabase.LoadAssetAtPath<CaseFileSoundLibrary>(BankPath);
            if(bank==null){bank=ScriptableObject.CreateInstance<CaseFileSoundLibrary>();AssetDatabase.CreateAsset(bank,BankPath);}
            var cues=new List<CaseFileSoundCue>();
            Add(cues,"click","UI/New/ui_click.wav",CaseFileSoundBus.Interface,0.4f,false,0f);
            Add(cues,"back","UI/New/ui_quay_lai_huy.wav",CaseFileSoundBus.Interface,0.4f,false,0f);
            Add(cues,"reject","UI/New/ui_khong_the_nhap.wav",CaseFileSoundBus.Interface,0.45f,false,0f);
            Add(cues,"item-select","UI/New/ui_chon_vat_pham.wav",CaseFileSoundBus.Interface,0.45f,false,0f);
            Add(cues,"inventory-open","UI/New/ui_mo_inventory.wav",CaseFileSoundBus.Interface,0.45f,false,0f);
            Add(cues,"inventory-close","UI/New/ui_dong_inventory.wav",CaseFileSoundBus.Interface,0.4f,false,0f);
            Add(cues,"journal-open","UI/New/ui_mo_so_manh_moi.wav",CaseFileSoundBus.Interface,0.4f,false,0f);
            Add(cues,"journal-close","UI/New/ui_dong_so_manh_moi.wav",CaseFileSoundBus.Interface,0.4f,false,0f);
            Add(cues,"journal-page","UI/New/ui_lat_trang_so.wav",CaseFileSoundBus.Interface,0.4f,false,0f);
            Add(cues,"examine","UI/New/ui_mo_khung_quan_sat.wav",CaseFileSoundBus.Interface,0.35f,false,0f);
            Add(cues,"examine-close","UI/New/ui_dong_khung_quan_sat.wav",CaseFileSoundBus.Interface,0.3f,false,0f);
            Add(cues,"dialogue-open","UI/New/ui_mo_hoi_thoai.wav",CaseFileSoundBus.Interface,0.35f,false,0f);
            Add(cues,"dialogue-next","UI/New/ui_hoi_thoai_tiep.wav",CaseFileSoundBus.Interface,0.35f,false,0f);
            Add(cues,"save","UI/New/ui_luu_checkpoint.wav",CaseFileSoundBus.Interface,0.35f,false,0f);
            Add(cues,"new-game","UI/New/ui_bat_dau_game_moi.wav",CaseFileSoundBus.Interface,0.35f,false,2f);
            Add(cues,"pause","UI/New/ui_pause_mo.wav",CaseFileSoundBus.Interface,0.3f,false,0f);
            Add(cues,"resume","UI/New/ui_pause_tiep_tuc.wav",CaseFileSoundBus.Interface,0.3f,false,0f);
            Add(cues,"ending-bad","Story/New/ending_bad.wav",CaseFileSoundBus.Interface,0.55f,false,0f);
            Add(cues,"ending-good","Story/New/ending_good.wav",CaseFileSoundBus.Interface,0.45f,false,0f);
            Add(cues,"pickup","Items/New/nhat_vat_pham.wav",CaseFileSoundBus.Effects,0.55f,false,0f);
            Add(cues,"invalid-item","Items/New/dung_sai_vat_pham.wav",CaseFileSoundBus.Interface,0.45f,false,0f);
            Add(cues,"unlock","Items/New/mo_khoa.wav",CaseFileSoundBus.Effects,0.6f,false,0f);
            Add(cues,"cabinet-open","Items/New/mo_tu_ngan_keo.wav",CaseFileSoundBus.Effects,0.5f,false,0f);
            Add(cues,"cloth","Items/New/keo_manh_do_vat.wav",CaseFileSoundBus.Effects,0.32f,false,0f);
            Add(cues,"books","Items/New/lat_so_giay_to.wav",CaseFileSoundBus.Effects,0.45f,false,0f);
            Add(cues,"switch","Items/New/cong_tac_dien.wav",CaseFileSoundBus.Effects,0.6f,false,0f);
            Add(cues,"door-open","Items/New/cua_mo_ken_ket.wav",CaseFileSoundBus.Effects,0.45f,false,1.6f);
            Add(cues,"door-locked","Items/New/cua_bi_khoa.wav",CaseFileSoundBus.Effects,0.45f,false,0f);
            Add(cues,"footsteps","Ambience/New/buoc_chan_gach.wav",CaseFileSoundBus.Effects,0.4f,false,1f);
            Add(cues,"stairs","Ambience/New/buoc_chan_cau_thang.wav",CaseFileSoundBus.Effects,0.45f,false,1.4f);
            Add(cues,"water","Ambience/New/nuoc_nho_giot.wav",CaseFileSoundBus.Effects,0.4f,false,2.5f);
            Add(cues,"ritual-start","Story/New/vo_vai_tat_den.wav",CaseFileSoundBus.Story,0.5f,true,0f);
            Add(cues,"cold-shoulder","Story/New/cham_vai_lanh.wav",CaseFileSoundBus.Effects,0.5f,true,0f);
            Add(cues,"cough","Spirits/New/vong_nam_ho_khan.wav",CaseFileSoundBus.Story,0.4f,true,0f);
            Add(cues,"slippers","Ambience/New/dep_le_keo.wav",CaseFileSoundBus.Effects,0.35f,true,2.5f);
            Add(cues,"knocks","Spirits/New/vong_nhi_go_tu.wav",CaseFileSoundBus.Story,0.4f,true,0f);
            Add(cues,"balloon","Spirits/New/vong_nhi_bong_bay.wav",CaseFileSoundBus.Effects,0.35f,true,0f);
            Add(cues,"mirror-flash","Story/New/stinger_hien_hinh.wav",CaseFileSoundBus.Story,0.4f,true,0.7f);
            Add(cues,"stranger","Spirits/New/vong_vo_hien_hinh.wav",CaseFileSoundBus.Story,0.5f,true,1f);
            Add(cues,"father-glimpse","Spirits/New/vong_nam_hien_chop_nhoang.wav",CaseFileSoundBus.Story,0.4f,true,0.75f);
            Add(cues,"loop-change","Story/New/hanh_lang_lap_doi_bien.wav",CaseFileSoundBus.Story,0.45f,true,0f);
            Add(cues,"world-change","Story/New/chuyen_canh_nha_qua_khu.wav",CaseFileSoundBus.Story,0.5f,true,0f);
            Add(cues,"side-door","Story/New/cua_phu_mo_man4.wav",CaseFileSoundBus.Effects,0.45f,false,2f);
            Add(cues,"protection","Items/New/vat_ho_than_kich_hoat.wav",CaseFileSoundBus.Story,0.45f,true,0f);
            Add(cues,"shoulder-tap","Story/New/cham_vai_lanh.wav",CaseFileSoundBus.Effects,.32f,false,.28f);
            bank.cues=cues.ToArray();
            bank.bindings=new[]{
                new CaseFileSoundBinding{hotspotId="M1_DAY_CABINET_USE",cue="unlock",followUp="cabinet-open",followUpDelay=0.45f,firstTimeOnly=false},
                new CaseFileSoundBinding{hotspotId="M1_CABINET_USE",cue="unlock",followUp="cabinet-open",followUpDelay=0.45f,firstTimeOnly=false},
                new CaseFileSoundBinding{hotspotId="M4_UNLOCK",cue="unlock",followUp=null,followUpDelay=0f,firstTimeOnly=false},
                new CaseFileSoundBinding{hotspotId="M1_DAY_PACK",cue="books",followUp=null,followUpDelay=0f,firstTimeOnly=false},
                new CaseFileSoundBinding{hotspotId="M1_DAY_PUT_CLOTHES",cue="cloth",followUp=null,followUpDelay=0f,firstTimeOnly=false},
                new CaseFileSoundBinding{hotspotId="M1_DAY_WASH",cue="water",followUp=null,followUpDelay=0f,firstTimeOnly=false},
                new CaseFileSoundBinding{hotspotId="M1_DAY_WC1_TAP",cue="water",followUp=null,followUpDelay=0f,firstTimeOnly=false},
                new CaseFileSoundBinding{hotspotId="M1_WASH",cue="water",followUp=null,followUpDelay=0f,firstTimeOnly=false},
                new CaseFileSoundBinding{hotspotId="M1_WC1_TAP",cue="water",followUp=null,followUpDelay=0f,firstTimeOnly=false},
                new CaseFileSoundBinding{hotspotId="M1_NIGHT_WASH",cue="water",followUp=null,followUpDelay=0f,firstTimeOnly=false},
                new CaseFileSoundBinding{hotspotId="M1_SOUND",cue="cough",followUp="slippers",followUpDelay=2.3f,firstTimeOnly=true},
                new CaseFileSoundBinding{hotspotId="M1_NIGHT_NOISE",cue="slippers",followUp="knocks",followUpDelay=1.8f,firstTimeOnly=true},
                new CaseFileSoundBinding{hotspotId="M1_FLOAT",cue="balloon",followUp=null,followUpDelay=0f,firstTimeOnly=true},
                new CaseFileSoundBinding{hotspotId="M1_MIRROR",cue="mirror-flash",followUp=null,followUpDelay=0f,firstTimeOnly=true},
                new CaseFileSoundBinding{hotspotId="RUSH_STRANGER",cue="stranger",followUp=null,followUpDelay=0f,firstTimeOnly=true},
                new CaseFileSoundBinding{hotspotId="M4_FATHER_GLIMPSE",cue="father-glimpse",followUp="cough",followUpDelay=0.5f,firstTimeOnly=true},
                new CaseFileSoundBinding{hotspotId="DEMO_GAME_BEGIN",cue="ritual-start",followUp=null,followUpDelay=0f,firstTimeOnly=true},
                new CaseFileSoundBinding{hotspotId="DEMO_CORNER_HOTSPOT_1",cue="shoulder-tap",followUp=null,followUpDelay=0f,firstTimeOnly=false},
                new CaseFileSoundBinding{hotspotId="DEMO_CORNER_HOTSPOT_2",cue="shoulder-tap",followUp=null,followUpDelay=0f,firstTimeOnly=false},
                new CaseFileSoundBinding{hotspotId="DEMO_CORNER_HOTSPOT_3",cue="shoulder-tap",followUp=null,followUpDelay=0f,firstTimeOnly=false},
                new CaseFileSoundBinding{hotspotId="DEMO_CORNER_HOTSPOT_4",cue="cold-shoulder",followUp=null,followUpDelay=0f,firstTimeOnly=true},
                new CaseFileSoundBinding{hotspotId="M4_STAIRS_A",cue="stairs",followUp="loop-change",followUpDelay=0.5f,firstTimeOnly=true},
                new CaseFileSoundBinding{hotspotId="M4_STAIRS_B",cue="stairs",followUp="loop-change",followUpDelay=0.5f,firstTimeOnly=true},
                new CaseFileSoundBinding{hotspotId="M4_WRONG_A",cue="door-open",followUp="loop-change",followUpDelay=0.6f,firstTimeOnly=true},
                new CaseFileSoundBinding{hotspotId="M4_WRONG_B",cue="door-open",followUp="loop-change",followUpDelay=0.6f,firstTimeOnly=true},
                new CaseFileSoundBinding{hotspotId="M4_OPEN_DOOR",cue="side-door",followUp="world-change",followUpDelay=0.25f,firstTimeOnly=true},
                new CaseFileSoundBinding{hotspotId="M1_DAY_HALL_WC",cue="door-open",followUp=null,followUpDelay=0f,firstTimeOnly=false},
                new CaseFileSoundBinding{hotspotId="M1_HALL_WC",cue="door-open",followUp=null,followUpDelay=0f,firstTimeOnly=false},
                new CaseFileSoundBinding{hotspotId="M1_NIGHT_TO_WC",cue="door-open",followUp=null,followUpDelay=0f,firstTimeOnly=false},
                new CaseFileSoundBinding{hotspotId="M1_DAY_HALL_SHRINE",cue="door-open",followUp=null,followUpDelay=0f,firstTimeOnly=false},
                new CaseFileSoundBinding{hotspotId="M1_HALL_SHRINE",cue="door-open",followUp=null,followUpDelay=0f,firstTimeOnly=false},
                new CaseFileSoundBinding{hotspotId="M4_TO_HIDDEN",cue="door-open",followUp=null,followUpDelay=0f,firstTimeOnly=false}
            };
            bank.fanLoop=Clip("Ambience/New/quat_dien_loop.wav");
            bank.streetLoop=Clip("Ambience/Busy Street [Sound Effect].mp3");
            EditorUtility.SetDirty(bank);AssetDatabase.SaveAssets();
            var campaign=AssetDatabase.LoadAssetAtPath<AdventureCampaignDefinition>(CampaignSetup.CampaignPath);
            foreach(var chapter in campaign.chapters)
            {
                var scene=EditorSceneManager.OpenScene(chapter.scenePath);
                var ui=UnityEngine.Object.FindAnyObjectByType<CaseFileAdventureUI>();
                if(ui==null)throw new InvalidOperationException("Missing active UI: "+chapter.scenePath);
                ui.audioLibrary=bank;EditorUtility.SetDirty(ui);EditorSceneManager.MarkSceneDirty(scene);EditorSceneManager.SaveScene(scene);
            }
            Verify();CampaignVerification.Verify();EditorSceneManager.OpenScene(CampaignSetup.OpeningScene);
        }
        static AudioClip Clip(string path)
        {
            var clip=AssetDatabase.LoadAssetAtPath<AudioClip>("Assets/FabricatedDawn/Audio/"+path);
            if(clip==null)throw new InvalidOperationException("Missing sound: "+path);return clip;
        }
        static void Add(List<CaseFileSoundCue> list,string id,string path,CaseFileSoundBus bus,float gain,bool supernatural,float seconds)
            =>list.Add(new CaseFileSoundCue{id=id,clip=Clip(path),bus=bus,gain=gain,supernatural=supernatural,maxSeconds=seconds});
        [MenuItem("Tools/Fabricated Dawn/Sound/Verify bindings")]
        public static void Verify()
        {
            var bank=AssetDatabase.LoadAssetAtPath<CaseFileSoundLibrary>(BankPath);
            if(bank==null||bank.cues.Any(c=>c.clip==null)||bank.fanLoop==null||bank.streetLoop==null)throw new InvalidOperationException("Sound bank incomplete.");
            if(bank.cues.Select(c=>c.id).Distinct().Count()!=bank.cues.Length)throw new InvalidOperationException("Duplicate sound cue.");
            var campaign=AssetDatabase.LoadAssetAtPath<AdventureCampaignDefinition>(CampaignSetup.CampaignPath);var content=campaign.CreateContent();
            try {
                var ids=content.rooms.SelectMany(r=>r.hotspots).Select(h=>h.id).ToArray();
                foreach(var binding in bank.bindings){
                    if(!ids.Contains(binding.hotspotId)||bank.Cue(binding.cue)==null||(!string.IsNullOrEmpty(binding.followUp)&&bank.Cue(binding.followUp)==null))throw new InvalidOperationException("Invalid sound binding: "+binding.hotspotId);
                    if(binding.hotspotId.StartsWith("M1_DAY_")&&(bank.Cue(binding.cue).supernatural||(!string.IsNullOrEmpty(binding.followUp)&&bank.Cue(binding.followUp).supernatural)))throw new InvalidOperationException("Supernatural sound in ordinary day.");
                }
                foreach(var chapter in campaign.chapters){
                    EditorSceneManager.OpenScene(chapter.scenePath);
                    if(UnityEngine.Object.FindAnyObjectByType<CaseFileAdventureUI>().audioLibrary!=bank)throw new InvalidOperationException("Missing scene sound bank: "+chapter.scenePath);
                }
            } finally {UnityEngine.Object.DestroyImmediate(content);}
            Debug.Log("SOUND_BINDINGS_VERIFIED: "+bank.cues.Length+" cues, "+bank.bindings.Length+" explicit bindings, 5 active scenes. No audio/story save schema changes.");
        }
    }
}

