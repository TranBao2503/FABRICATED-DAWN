using System;
using UnityEngine;
using UnityEngine.UIElements;

namespace FabricatedDawn.CaseFile
{
    public sealed partial class CaseFileAdventureUI
    {
        private const string HorrorPrefs = "FabricatedDawn.M7M8.";
        private string ambienceRoom;
        private HorrorAmbience? ambienceOverride;
        private AudioSource[] horrorBeds;
        private AudioSource horrorCue, warningAudio, menuMusic;
        private int warningAudioBeat;
        private VisualElement horrorStage, horrorProps, horrorLight, horrorImage, horrorBlocker, horrorCutaway;
        private VisualElement horrorImageWindow;
        private Label horrorCaption, warningCounter;
        private HorrorEvent playingHorror;
        private float horrorDelay, flashTime;
        private int horrorStepIndex;
        private GhostPresentation horrorGhostPresentation, encounterGhostPresentation;
#if UNITY_EDITOR
        private System.Collections.Generic.Dictionary<string, float> isolatedHorrorSettings;
#endif
        private bool ReducedHorror => ReadHorrorSetting("Reduced", 0) != 0;
        private float ChapterMaster => ReadHorrorSetting("Master", 1);
        private float ChapterEffects => ReadHorrorSetting("Effects", 1);

        private float ReadHorrorSetting(string key, float fallback)
        {
#if UNITY_EDITOR
            if (isolatedHorrorSettings != null) return isolatedHorrorSettings.TryGetValue(key, out var value) ? value : fallback;
#endif
            return PlayerPrefs.GetFloat(HorrorPrefs + key, fallback);
        }

        private void WriteHorrorSetting(string key, float value)
        {
#if UNITY_EDITOR
            if (isolatedHorrorSettings != null)
            {
                isolatedHorrorSettings[key] = value;
                return;
            }
#endif
            PlayerPrefs.SetFloat(HorrorPrefs + key, value);
            PlayerPrefs.Save();
        }

        private void Update()
        {
            if (session == null || content.horror == null) return;
            float elapsed = Time.unscaledDeltaTime;
            UpdateMenuMusic();
            UpdateAmbience(elapsed);
            UpdateWarningAudio();
            if (!CanPresentHorror()) return;
            UpdateHorrorSequence(elapsed);
            if (session.AdvanceEncounterClock(elapsed))
            {
                feedback = session.Encounter.Phase == EncounterPhase.Pursue
                    ? "Bà đã thấy Nam. Giơ dao hoặc đổi phòng." : "Khoảng lặng đã hết. Bà bắt đầu rà lại cửa.";
                Show(CaseFileScreen.Hud);
                return;
            }
            if (warningCounter != null && session.Encounter.Remaining > 0)
                warningCounter.text = Mathf.CeilToInt(session.Encounter.Remaining) + " giây";
        }

        private bool CanPresentHorror() => session.Horror.Active && CurrentScreen == CaseFileScreen.Hud &&
            overlay == null && session.ActiveDialogue == null && horrorStage != null;

        private void StartHorror()
        {
            if (playingHorror != null || !CanPresentHorror()) return;
            var next = session.Horror.Next(DateTimeOffset.UtcNow.ToUnixTimeMilliseconds());
            if (next == null) return;
            playingHorror = next;
            horrorStepIndex = 0;
            horrorDelay = 0;
            if (!next.blocksInput)
            {
                session.Horror.Commit(next, DateTimeOffset.UtcNow.ToUnixTimeMilliseconds());
                RefreshHorrorProps();
            }
            if (next.blocksInput)
            {
                screen.AddToClassList("fd-apparition-staged");
                horrorBlocker = new VisualElement { name = "fd-apparition-blocker" };
                horrorBlocker.AddToClassList("fd-horror-light");
                screen.Add(horrorBlocker);
            }
            UpdateHorrorSequence(0);
            if (!next.blocksInput && next.checkpointAfter && !session.Encounter.Active) Save(false);
        }

        private void UpdateHorrorSequence(float elapsed)
        {
            if (playingHorror == null) return;
            if (flashTime > 0)
            {
                flashTime -= elapsed;
                if (flashTime <= 0 && horrorLight != null) horrorLight.style.opacity = 0;
            }
            horrorDelay += elapsed;
            var steps = playingHorror.steps;
            while (horrorStepIndex < steps.Length && horrorDelay >= steps[horrorStepIndex].delay)
            {
                var step = steps[horrorStepIndex++];
                horrorDelay -= step.delay;
                PresentHorrorStep(step);
            }
            if (horrorStepIndex >= steps.Length) FinishHorror();
        }

        private void PresentHorrorStep(HorrorStep step)
        {
            session.Horror.Flag(step.setFlag);
            if (step.changeAmbience) ambienceOverride = step.ambience;
            if (step.cutaway != null)
            {
                horrorCutaway?.RemoveFromHierarchy();
                horrorCutaway = SceneSprite(step.cutaway, new Rect(0, 0, 1, 1));
                horrorCutaway.AddToClassList("fd-horror-cutaway");
                horrorStage.Add(horrorCutaway);
            }
            if (!string.IsNullOrEmpty(step.caption))
            {
                feedback = step.caption;
                Set("fd-gameplay-feedback", feedback);
                var hudFeedback = screen.Q<Label>("fd-gameplay-feedback");
                if (hudFeedback != null) hudFeedback.style.visibility = Visibility.Hidden;
                horrorCaption?.RemoveFromHierarchy();
                horrorCaption = Text(screen, step.caption, "fd-horror-caption");
                horrorCaption.name = "fd-horror-caption";
            }
            PlayHorrorSound(ref horrorCue, step.sound, step.volume, step.pitch);
            if (step.light > 0)
            {
                horrorLight?.RemoveFromHierarchy();
                horrorLight = new VisualElement { name = "fd-horror-light", pickingMode = PickingMode.Ignore };
                horrorLight.AddToClassList("fd-horror-light");
                bool sharp = step.flash && !ReducedHorror;
                horrorLight.EnableInClassList("fd-horror-smooth", !sharp);
                horrorLight.style.backgroundColor = sharp ? new Color(.85f, .78f, .56f) : new Color(.04f, .065f, .06f);
                horrorLight.style.opacity = sharp ? step.light : 0;
                horrorStage.Add(horrorLight);
                if (!sharp)
                {
                    var layer = horrorLight;
                    layer.schedule.Execute(() => layer.style.opacity = step.light).StartingIn(18);
                }
                flashTime = sharp ? .14f : .85f;
            }
            if (step.image == null) return;
            horrorImage?.RemoveFromHierarchy();
            horrorImageWindow?.RemoveFromHierarchy();
            horrorImageWindow = null;
            var bounds = step.bounds;
            if (step.depthWindow.width > 0 && step.depthWindow.height > 0)
            {
                var opening = step.depthWindow;
                horrorImageWindow = SceneSprite(null, opening);
                horrorImageWindow.style.overflow = Overflow.Hidden;
                horrorStage.Add(horrorImageWindow);
                bounds = new Rect((bounds.x - opening.x) / opening.width, (bounds.y - opening.y) / opening.height,
                    bounds.width / opening.width, bounds.height / opening.height);
            }
            horrorImage = SceneSprite(step.image, bounds);
            horrorImage.name = "fd-horror-figure";
            horrorImage.AddToClassList("fd-horror-figure");
            (horrorImageWindow ?? horrorStage).Add(horrorImage);
            horrorGhostPresentation?.Dispose();
            horrorGhostPresentation = step.image.name.StartsWith("uncanny-", StringComparison.Ordinal)
                ? GhostPresentation.Attach(
                    horrorImage,
                    horrorImageWindow ?? horrorStage,
                    step.image,
                    new GhostPresentationOptions
                    {
                        reducedMotion = ReducedHorror,
                        onDismissed = () => horrorImage = null
                    })
                : null;
            if (step.withdraw && !ReducedHorror)
            {
                var figure = horrorImage;
                figure.schedule.Execute(() => figure.AddToClassList("fd-horror-withdraw")).StartingIn(70);
            }
        }

        private void FinishHorror()
        {
            var finished = playingHorror;
            if (finished.blocksInput) session.Horror.Commit(finished, DateTimeOffset.UtcNow.ToUnixTimeMilliseconds());
            session.Horror.Flag(finished.finishFlag);
            bool refresh = finished.blocksInput || !string.IsNullOrEmpty(finished.finishFlag);
            ClearHorrorPresentation(false);
            if (finished.blocksInput && finished.checkpointAfter && !session.Encounter.Active) Save(false);
            if (refresh) Show(CaseFileScreen.Hud);
        }

        private void ClearHorrorPresentation(bool stopSound = true)
        {
            if (stopSound && horrorCue != null) horrorCue.Stop();
            horrorGhostPresentation?.Dispose();
            horrorGhostPresentation = null;
            encounterGhostPresentation?.Dispose();
            encounterGhostPresentation = null;
            horrorImage?.RemoveFromHierarchy();
            horrorImageWindow?.RemoveFromHierarchy();
            horrorLight?.RemoveFromHierarchy();
            horrorCaption?.RemoveFromHierarchy();
            horrorBlocker?.RemoveFromHierarchy();
            horrorCutaway?.RemoveFromHierarchy();
            horrorCaption = null;
            horrorImage = null;
            horrorImageWindow = null;
            horrorLight = null;
            horrorBlocker = null;
            horrorCutaway = null;
            playingHorror = null;
            flashTime = 0;
            var hudFeedback = screen?.Q<Label>("fd-gameplay-feedback");
            if (hudFeedback != null) hudFeedback.style.visibility = Visibility.Visible;
            screen?.RemoveFromClassList("fd-apparition-staged");
        }

        private void ResetHorrorView()
        {
            ClearHorrorPresentation();
            if (warningAudio != null) warningAudio.Stop();
            warningAudioBeat = 0;
            ambienceRoom = null;
            ambienceOverride = null;
        }

        private void BuildHorrorRoom(VisualElement stage)
        {
            horrorStage = stage;
            warningCounter = null;
            if (!session.Horror.Active) return;
            if (ambienceRoom != session.CurrentRoom.id)
            {
                ambienceRoom = session.CurrentRoom.id;
                ambienceOverride = null;
            }
            if (session.CurrentRoom.id == content.horror.quietRoom)
            {
                var facing = new VisualElement { pickingMode = PickingMode.Ignore };
                facing.AddToClassList("fd-horror-light");
                facing.style.backgroundColor = session.Story.State.childHarmed
                    ? new Color(.29f, .40f, .50f, .22f) : new Color(.76f, .51f, .20f, .14f);
                stage.Add(facing);
            }
            horrorProps = new VisualElement { pickingMode = PickingMode.Ignore };
            horrorProps.AddToClassList("fd-horror-light");
            stage.Add(horrorProps);
            RefreshHorrorProps();
        }

        private void RefreshHorrorProps()
        {
            if (horrorProps == null) return;
            horrorProps.Clear();
            foreach (var prop in content.horror.props)
            {
                if (prop.sprite == null || prop.sceneId != session.CurrentRoom.id || !string.IsNullOrEmpty(prop.after) && !session.Horror.Has(prop.after) ||
                    !string.IsNullOrEmpty(prop.until) && session.Horror.Has(prop.until)) continue;
                if (prop.contactShadow.width > 0) AddContactShadow(horrorProps, prop.sprite, prop.bounds, prop.contactShadow);
                var sprite = SceneSprite(prop.sprite, prop.bounds);
                sprite.name = prop.sprite.name;
                horrorProps.Add(sprite);
                sprite.style.rotate = new Rotate(new Angle(prop.rotation));
                sprite.style.opacity = prop.opacity;
                if (prop.revealCrop.width < 1)
                {
                    sprite.style.overflow = Overflow.Hidden;
                    var picture = new VisualElement { pickingMode = PickingMode.Ignore };
                    picture.AddToClassList("fd-horror-sprite");
                    picture.style.backgroundImage = new StyleBackground(prop.sprite);
                    if (prop.tint.a > 0) picture.style.unityBackgroundImageTintColor = prop.tint;
                    picture.style.width = Length.Percent(100 / prop.revealCrop.width);
                    picture.style.height = Length.Percent(100);
                    sprite.style.backgroundImage = StyleKeyword.None;
                    sprite.Add(picture);
                    sprite.style.width = Length.Percent(prop.bounds.width * prop.revealCrop.width * 100);
                }
                else if (prop.tint.a > 0) sprite.style.unityBackgroundImageTintColor = prop.tint;
            }
        }

        private static VisualElement SceneSprite(Sprite art, Rect bounds)
        {
            var element = new VisualElement { pickingMode = PickingMode.Ignore };
            element.AddToClassList("fd-horror-sprite");
            element.style.backgroundImage = new StyleBackground(art);
            element.style.left = Length.Percent(bounds.x * 100);
            element.style.top = Length.Percent(bounds.y * 100);
            element.style.width = Length.Percent(bounds.width * 100);
            element.style.height = Length.Percent(bounds.height * 100);
            return element;
        }

        private void BuildThreatLight(VisualElement stage)
        {
            var warningTint = new VisualElement { pickingMode = PickingMode.Ignore };
            warningTint.AddToClassList("fd-horror-light");
            warningTint.AddToClassList("fd-horror-smooth");
            warningTint.style.backgroundColor = new Color(.05f, .076f, .077f);
            warningTint.style.opacity = 0;
            stage.Add(warningTint);
            var tint = warningTint;
            tint.schedule.Execute(() => tint.style.opacity = .38f).StartingIn(25);
        }

        private AudioSource NewChapterSource()
        {
            var source = gameObject.AddComponent<AudioSource>();
            source.playOnAwake = false;
            source.spatialBlend = 0;
            if (FindAnyObjectByType<AudioListener>() == null) gameObject.AddComponent<AudioListener>();
            return source;
        }

        private void PlayHorrorSound(ref AudioSource source, AudioClip clip, float level, float pitch = 1)
        {
            if (clip == null || ChapterMaster <= 0 || ChapterEffects <= 0) return;
            if (source == null) source = NewChapterSource();
            source.Stop();
            source.pitch = pitch;
            source.clip = clip;
            source.volume = level * ChapterMaster * ChapterEffects;
            source.Play();
        }

        private void UpdateWarningAudio()
        {
            var encounter = session.Encounter;
            if (encounter.Phase != EncounterPhase.Warning || !CanPresentHorror())
            {
                if (warningAudio != null && warningAudio.isPlaying) warningAudio.Stop();
                if (encounter.Phase != EncounterPhase.Warning) warningAudioBeat = 0;
                return;
            }
            var warning = content.encounter;
            if (warningAudioBeat == 0)
            {
                warningAudioBeat = 1;
                PlayHorrorSound(ref warningAudio, warning.warningLullaby, .48f);
            }
            if (warningAudioBeat == 1 && encounter.Remaining <= warning.warningSeconds - warning.warningFootstepDelay)
            {
                warningAudioBeat = 2;
                PlayHorrorSound(ref warningAudio, warning.warningFootsteps, .64f);
            }
        }

        private void UpdateMenuMusic()
        {
            if (CurrentScreen != CaseFileScreen.MainMenu || content.menuMusic == null)
            {
                if (menuMusic != null && (menuMusic.isPlaying || menuMusic.volume != 0))
                {
                    menuMusic.Stop();
                    menuMusic.volume = 0;
                }
                return;
            }

            if (menuMusic == null)
            {
                menuMusic = NewChapterSource();
                menuMusic.clip = content.menuMusic;
                menuMusic.loop = true;
            }
            menuMusic.volume = .28f * ChapterMaster * ReadHorrorSetting("Ambience", 1);
            if (!menuMusic.isPlaying && menuMusic.volume > 0) menuMusic.Play();
        }

        private void UpdateAmbience(float elapsed)
        {
            bool earlyChapter = content.menuMusic != null && session.CurrentRoom.chapter < 7;
            bool audible = (session.Horror.Active || earlyChapter) && CurrentScreen == CaseFileScreen.Hud;
            if (horrorBeds == null)
            {
                if (!audible) return;
                var layers = content.horror.layers;
                horrorBeds = new AudioSource[layers.Length];
                for (int index = 0; index < layers.Length; index++)
                {
                    var source = NewChapterSource();
                    source.clip = layers[index].clip;
                    source.loop = true;
                    source.volume = 0;
                    source.Play();
                    horrorBeds[index] = source;
                }
            }
            var mask = earlyChapter
                ? session.Story.State.world == WorldPhase.PastEnclosed ? HorrorAmbience.Electricity : HorrorAmbience.Fan
                : session.CurrentRoom.chapter == 7
                ? HorrorAmbience.Fan | HorrorAmbience.Insects | HorrorAmbience.Lane | HorrorAmbience.Electricity
                : HorrorAmbience.Electricity | HorrorAmbience.Breath;
            if (session.CurrentRoom.id == content.horror.quietRoom) mask = HorrorAmbience.None;
            float gain = audible ? ChapterMaster * ReadHorrorSetting("Ambience", 1) : 0;
            for (int i = 0; i < horrorBeds.Length; i++)
            {
                var layer = content.horror.layers[i];
                float level = ((ambienceOverride ?? mask) & layer.layer) != 0 ? layer.volume * gain : 0;
                horrorBeds[i].volume = ChapterMaster <= 0 ? 0 : Mathf.MoveTowards(horrorBeds[i].volume, level, elapsed * .55f);
            }
        }

        private void HorrorOptions()
        {
            var card = Card("Âm thanh và hình ảnh");
            Volume("Âm lượng chung", "Master");
            Volume("Âm nền", "Ambience");
            Volume("Hiệu ứng", "Effects");
            var reduced = new Toggle("Giảm nhấp nháy / rung") { value = ReducedHorror, name = "fd-horror-reduced" };
            Vietnamese(reduced);
            reduced.AddToClassList("fd-horror-option");
            reduced.RegisterValueChangedCallback(evt => WriteHorrorSetting("Reduced", evt.newValue ? 1 : 0));
            card.Add(reduced);
            Button(card, "Đóng", CloseOverlay, "fd-nav-button");

            void Volume(string label, string key)
            {
                var slider = new Slider(label, 0, 1, SliderDirection.Horizontal) { value = ReadHorrorSetting(key, 1), name = "fd-horror-volume-" + key };
                slider.AddToClassList("fd-horror-option");
                Vietnamese(slider);
                slider.RegisterValueChangedCallback(evt =>
                {
                    WriteHorrorSetting(key, evt.newValue);
                    if (chapterAudio != null) chapterAudio.volume = ChapterMaster * ChapterEffects;
                    if (horrorCue != null && (ChapterMaster == 0 || ChapterEffects == 0)) horrorCue.Stop();
                });
                card.Add(slider);
            }
        }

        private void BuildJournalMargin(ScrollView list)
        {
            var profile = content.horror;
            if (profile == null) return;
            Button(list, "Ghi nhận ngoài lề", () =>
            {
                Set("page-title-1", "Ghi nhận ngoài lề");
                Set("journal-page-num", "QUAN SÁT");
                var page = screen.Q<ScrollView>("page-scroll");
                page.Clear();
                foreach (string id in profile.marginalClues)
                    if (session.Story.State.clues.Contains(id) && content.Clue(id) is ClueDefinition clue)
                        Text(page, clue.body, "fd-journal-body");
                if (page.contentContainer.childCount == 0)
                    Text(page, "Chưa có ghi nhận về phản chiếu, số người trong ký ức hay tiếng chó.", "fd-journal-body");
            }, "fd-document-button").name = "fd-horror-marginalia";

            if (!session.Horror.Has(profile.journalAfter) || session.Horror.Has(profile.journalFlag)) return;
            session.Horror.Flag(profile.journalFlag);
            Text(list, profile.journalLine, "fd-horror-margin").name = "fd-horror-margin";
            if (!session.Encounter.Active) Save(false);
        }
    }
}
