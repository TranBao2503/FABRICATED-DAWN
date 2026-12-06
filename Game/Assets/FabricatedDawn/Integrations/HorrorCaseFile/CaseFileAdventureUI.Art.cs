using UnityEngine;
using UnityEngine.UIElements;

namespace FabricatedDawn.CaseFile
{
    public enum SceneArtMood { Day, Night, Past }

    public sealed partial class CaseFileAdventureUI
    {
        // One palette for the whole house. Camera direction and floor never select a palette.
        public SceneArtMood CurrentArtMood => session == null ? SceneArtMood.Day : ArtMoodFor(session);

        public static SceneArtMood ArtMoodFor(AdventureSession current)
        {
            if (current.Story.State.world == WorldPhase.PastEnclosed) return SceneArtMood.Past;
            return current.CurrentRoom.nightScene ? SceneArtMood.Night : SceneArtMood.Day;
        }

        public static Color ArtShadeFor(SceneArtMood mood)
        {
            switch (mood)
            {
                case SceneArtMood.Night: return new Color(11f / 255, 19f / 255, 31f / 255, .48f);
                case SceneArtMood.Past: return new Color(16f / 255, 26f / 255, 22f / 255, .28f);
                default: return Color.clear;
            }
        }

        // Source calibration corrects the bedroom's baked yellow cast before the shared time/world light.
        // Apply it to the background image only, identically for every wardrobe/book variant.
        public static Color ArtworkCorrectionFor(Sprite background)
        {
            return background != null && background.name.StartsWith("bedroom", System.StringComparison.Ordinal)
                ? new Color(100f / 255, 124f / 255, 170f / 255, .28f) : Color.clear;
        }

        private void AddArtworkCorrection(VisualElement host, Sprite background)
        {
            var color = ArtworkCorrectionFor(background);
            if (color.a <= 0) return;
            var correction = new VisualElement { name = "fd-art-calibration", pickingMode = PickingMode.Ignore };
            correction.AddToClassList("fd-art-calibration");
            correction.style.backgroundColor = color;
            host.Add(correction);
        }

        private void AddSceneLighting(VisualElement host, Sprite background)
        {
            if (background == null || session.CurrentRoom.introCard || session.CurrentRoom.isTitleCard) return;
            var mood = CurrentArtMood;
            var shade = new VisualElement { name = "fd-scene-lighting", pickingMode = PickingMode.Ignore };
            shade.AddToClassList("fd-scene-lighting");
            // Keep the established night class for existing UI regression checks.
            if (mood == SceneArtMood.Night) shade.AddToClassList("fd-night-shade");
            if (mood == SceneArtMood.Past) shade.AddToClassList("fd-past-shade");
            shade.style.backgroundColor = ArtShadeFor(mood);
            host.Add(shade);
        }
    }
}
