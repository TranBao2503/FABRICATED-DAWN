using System;
using System.Globalization;
using System.IO;
using UnityEditor;
using UnityEngine;
using UnityEngine.UIElements;

namespace FabricatedDawn.CaseFile.Editor
{
    [InitializeOnLoad]
    public static class WoodBoxReviewCapture
    {
        private const string Key = "FabricatedDawn.WoodBoxReview";
        private const string Folder = "C:/Users/ADMIN/.codex/visualizations/2026/12/13/01a27015-54ff-7e43-9716-9f47fb8af8ff/P7-1";
        private static RenderTexture target;
        private static Texture2D image;
        private static BinaryWriter mix;
        private static int samples;
        private static double start;

        static WoodBoxReviewCapture()
        {
            EditorApplication.playModeStateChanged += Changed;
            EditorApplication.update += Tick;
            WoodBoxPlayVerification.CapturePoint += Snapshot;
        }

        public static void Run()
        {
            Directory.CreateDirectory(Folder);
            File.WriteAllText(Path.Combine(Folder, "unity-p7-1-timeline.tsv"), "elapsed_seconds\tmarker\n");
            SessionState.SetBool(Key, true);
            Chapter07PlayVerification.RunWoodBox();
        }

        public static void StaticVerification()
        {
            CampaignVerification.Verify();
            SceneArtVerification.Verify();
            ChapterHorrorVerification.Run();
        }

        private static void Changed(PlayModeStateChange state)
        {
            if (state != PlayModeStateChange.ExitingPlayMode || !SessionState.GetBool(Key, false)) return;
            SessionState.SetBool(Key, false);
            QualityMixerCapture.Recording = false;
            if (mix == null) return;
            Drain();
            int rate = AudioSettings.outputSampleRate;
            mix.Seek(0, SeekOrigin.Begin);
            mix.Write(new[] { 'R','I','F','F' }); mix.Write(samples * 2 + 36);
            mix.Write(new[] { 'W','A','V','E','f','m','t',' ' }); mix.Write(16);
            mix.Write((short)1); mix.Write((short)1); mix.Write(rate); mix.Write(rate * 2);
            mix.Write((short)2); mix.Write((short)16);
            mix.Write(new[] { 'd','a','t','a' }); mix.Write(samples * 2);
            mix.Dispose();
            mix = null;
        }

        private static void Tick()
        {
            if (!EditorApplication.isPlaying || !SessionState.GetBool(Key, false)) return;
            var ui = UnityEngine.Object.FindAnyObjectByType<CaseFileAdventureUI>();
            if (ui?.Session == null) return;
            var document = ui.GetComponent<UIDocument>();
            if (target == null)
            {
                target = new RenderTexture(1280, 720, 24, RenderTextureFormat.ARGB32);
                target.Create();
                image = new Texture2D(1280, 720, TextureFormat.RGB24, false);
                document.panelSettings.targetTexture = target;
                start = EditorApplication.timeSinceStartup;
            }
            if (mix == null)
            {
                var listener = UnityEngine.Object.FindAnyObjectByType<AudioListener>();
                if (listener == null) return;
                listener.gameObject.AddComponent<QualityMixerCapture>();
                mix = new BinaryWriter(File.Create(Path.Combine(Folder, "unity-p7-1-mix.wav")));
                mix.Write(new byte[44]);
                QualityMixerCapture.Recording = true;
            }
            Drain();
        }

        private static void Drain()
        {
            while (QualityMixerCapture.Blocks.TryDequeue(out var block))
            {
                foreach (short sample in block) mix.Write(sample);
                samples += block.Length;
            }
        }

        private static void Snapshot(string name, CaseFileAdventureUI ui)
        {
            if (!SessionState.GetBool(Key, false) || target == null) return;
            var original = RenderTexture.active;
            try
            {
                RenderTexture.active = target;
                image.ReadPixels(new Rect(0, 0, 1280, 720), 0, 0, false);
                File.WriteAllBytes(Path.Combine(Folder, name + ".png"), image.EncodeToPNG());
                var elapsed = (EditorApplication.timeSinceStartup - start).ToString("F3", CultureInfo.InvariantCulture);
                File.AppendAllText(Path.Combine(Folder, "unity-p7-1-timeline.tsv"), elapsed + "\t" + name + "\n");
            }
            finally { RenderTexture.active = original; }
        }
    }
}
