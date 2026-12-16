using System;
using UnityEngine;
using UnityEngine.UIElements;

namespace FabricatedDawn.CaseFile
{
    public sealed partial class CaseFileAdventureUI
    {
        private AudioSource chapterAudio;

        private void PlayChapterCue(AudioClip clip)
        {
            if (clip == null) return;
            if (content.horror != null && (ChapterMaster <= 0 || ChapterEffects <= 0)) return;
            if (chapterAudio == null)
            {
                chapterAudio = NewChapterSource();
            }
            if (content.horror != null) chapterAudio.volume = ChapterMaster * ChapterEffects;
            chapterAudio.PlayOneShot(clip, .6f);
        }

        private void BuildEncounter(VisualElement stage)
        {
            var encounter = session.Encounter;
            if (!encounter.Active) return;
            string phase = encounter.Phase switch
            {
                EncounterPhase.Investigate => "Cô ấy lần về chỗ có tiếng động",
                EncounterPhase.Warning => "Tiếng ru và tiếng dép tới sát cửa. Nấp, lùi hoặc giơ dao",
                EncounterPhase.Pursue => "Cô ấy thấy Nam rồi. Giơ dao hoặc lùi ngay",
                EncounterPhase.Search => "Cô ấy còn lục tìm",
                EncounterPhase.Staggered => "Cô ấy vừa lùi. Nam tranh thủ làm nốt việc đang dở",
                EncounterPhase.Caught => "Cô ấy chặn đường Nam",
                _ => "Cô ấy đang đi dọc các phòng"
            };
            string direction = encounter.MotherHere ? "Ngay ở lối vào" : content.Room(encounter.MotherRoom).title;
            Text(screen, phase + " · " + direction + (encounter.Hidden ? " · Nam đang nấp" : ""), "fd-encounter-status")
                .name = "fd-encounter-status";
            if (encounter.Timed && encounter.Remaining > 0)
            {
                warningCounter = Text(screen, Mathf.CeilToInt(encounter.Remaining) + " giây", "fd-horror-countdown");
                warningCounter.name = "fd-horror-countdown";
                if (encounter.Phase == EncounterPhase.Warning) BuildThreatLight(stage);
            }

            if (encounter.MotherHere && encounter.Phase != EncounterPhase.Warning)
            {
                var artwork = content.encounter.artwork;
                VisualElement shadow = artwork == null ? new ShadowFigureElement() :
                    new VisualElement { pickingMode = PickingMode.Ignore };
                shadow.name = "fd-encounter-actor";
                shadow.AddToClassList("fd-encounter-shadow");
                if (artwork != null)
                {
                    shadow.AddToClassList("fd-encounter-art");
                    shadow.style.backgroundImage = new StyleBackground(artwork);
                    var bounds = session.CurrentRoom.encounterBounds;
                    shadow.style.left = Length.Percent(bounds.x * 100);
                    shadow.style.top = Length.Percent(bounds.y * 100);
                    shadow.style.width = Length.Percent(bounds.width * 100);
                    shadow.style.height = Length.Percent(bounds.height * 100);
                }
                bool pursuing = encounter.Phase == EncounterPhase.Pursue;
                shadow.style.opacity = pursuing ? .38f : .12f;
                stage.Insert(0, shadow);
                encounterGhostPresentation?.Dispose();
                encounterGhostPresentation = GhostPresentation.Attach(
                    shadow,
                    stage,
                    artwork,
                    new GhostPresentationOptions
                    {
                        reducedMotion = ReducedHorror,
                        allowClickDismiss = true,
                        baseOpacity = pursuing ? 0.76f : encounter.Phase == EncounterPhase.Staggered ? 0.56f : 0.64f
                    });
                shadow.schedule.Execute(() =>
                {
                    shadow.EnableInClassList("fd-shadow-near", pursuing);
                    if (ReducedHorror)
                    {
                        shadow.style.opacity = pursuing ? .72f : encounter.Phase == EncounterPhase.Staggered ? .24f : .59f;
                    }
                }).StartingIn(20);
            }
            if (encounter.Phase != EncounterPhase.Caught) return;

            var card = Card("Bị phát hiện");
            Text(card, "Nam mất đường lùi. Tải lại điểm lưu an toàn trước cuộc truy đuổi.", "fd-dialogue-body");
            var retry = Button(card, "Tải checkpoint", () => { if (Load()) Show(CaseFileScreen.Hud); }, "fd-nav-button");
            retry.name = "fd-encounter-retry";
            retry.SetEnabled(saves.Exists);
        }

        private void BuildGoodEnding(AdventureEndingBeat[] beats)
        {
            screen.Clear();
            int version = viewVersion;
            int index = 0;
            var artwork = new VisualElement { pickingMode = PickingMode.Ignore };
            artwork.AddToClassList("fd-room");
            artwork.AddToClassList("fd-good-art");
            screen.Add(artwork);
            var copy = new VisualElement();
            copy.AddToClassList("fd-good-copy");
            screen.Add(copy);

            void Draw()
            {
                if (version != viewVersion) return;
                artwork.Clear();
                copy.Clear();
                var beat = beats[index];
                artwork.style.backgroundImage = beat.background == null
                    ? new StyleBackground(StyleKeyword.None) : new StyleBackground(beat.background);
                artwork.RemoveFromClassList("fd-good-falling");
                if (beat.collapse)
                {
                    var shade = new VisualElement { pickingMode = PickingMode.Ignore };
                    shade.AddToClassList("fd-good-dim");
                    artwork.Add(shade);
                    shade.schedule.Execute(() => artwork.AddToClassList("fd-good-falling")).StartingIn(80);
                }
                if (beat.figuresArtwork != null)
                {
                    AddArtwork(artwork, beat.figuresArtwork, "fd-good-pair");
                    var pair = artwork.Q<VisualElement>(className: "fd-good-pair");
                    pair.schedule.Execute(() => pair.AddToClassList("fd-good-recede")).StartingIn(350);
                }
                if (beat.smokeArtwork != null)
                {
                    AddArtwork(artwork, beat.smokeArtwork, "fd-good-haze");
                    var haze = artwork.Q<VisualElement>(className: "fd-good-haze");
                    haze.schedule.Execute(() => haze.AddToClassList("fd-good-haze-rise")).StartingIn(30);
                }
                PlayChapterCue(beat.cue);
                Text(copy, beat.text, "fd-dialogue-body").name = "fd-good-beat";
                if (index + 1 < beats.Length)
                {
                    var current = index;
                    void Advance()
                    {
                        if (version != viewVersion || index != current) return;
                        index++;
                        Draw();
                    }
                    Button(copy, "Tiếp ›", Advance, "fd-nav-button").name = "fd-good-next";
                    copy.schedule.Execute(Advance).StartingIn((long)(Math.Max(beat.seconds, 1) * 1000));
                }
                else
                {
                    Text(copy, "GOOD ENDING", "fd-ending-title");
                    Button(copy, "Chơi lại từ trước đoạn kết", () => { if (Load()) Show(CaseFileScreen.Hud); }, "fd-nav-button")
                        .name = "fd-good-retry";
                    Button(copy, "Về menu chính", () => Show(CaseFileScreen.MainMenu), "fd-nav-button");
                }
            }
            Draw();
        }
    }
}
