using System;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using FabricatedDawn.Editor;
using UnityEditor;
using UnityEngine;

namespace FabricatedDawn.CaseFile.Editor
{
    public static class SceneArtVerification
    {
        [Serializable] public sealed class ArtLock { public Entry[] files; }
        [Serializable] public sealed class Entry { public string path, sha256, metaSha256; }

        [MenuItem("Tools/Fabricated Dawn/Game/Kiểm tra chuẩn art")]
        public static void Verify()
        {
            var report = new VerificationReport();
            var repo = Path.GetFullPath(Path.Combine(Application.dataPath, "../.."));
            Check(report, "Locked background set and GUIDs match the approved snapshot", () => {
                var locked = JsonUtility.FromJson<ArtLock>(File.ReadAllText(Path.Combine(repo, "docs/ART_LOCK.json")));
                var art = Path.Combine(Application.dataPath, "FabricatedDawn/Art/RushFour");
                Require(locked.files.Length == Directory.GetFiles(art, "*.png").Length, "Background set changed");
                foreach (var entry in locked.files) {
                    var file = Path.Combine(repo, entry.path);
                    Require(Hash(file) == entry.sha256, "Artwork changed: " + entry.path);
                    Require(Hash(file + ".meta") == entry.metaSha256, "GUID/import changed: " + entry.path);
                }
            });
            var campaign = AssetDatabase.LoadAssetAtPath<AdventureCampaignDefinition>(CampaignSetup.CampaignPath);
            var content = campaign.CreateContent();
            try {
                Check(report, "First-day rooms on both floors retain daylight", () => {
                    var s = RushFourVerification.OrdinaryDay(content);
                    foreach (var room in content.rooms.Where(r => r.id.StartsWith("M1_DAY_") && !r.introCard)) {
                        s.Story.State.roomId = room.id;
                        Require(CaseFileAdventureUI.ArtMoodFor(s) == SceneArtMood.Day, room.id);
                    }
                });
                Check(report, "Night lighting survives the real ground-floor to upstairs chase route", () => {
                    var s = RushFourVerification.BeforeChase(content);
                    Require(CaseFileAdventureUI.ArtMoodFor(s) == SceneArtMood.Night);
                    Act(s, "DEMO_ESCAPE_UP");
                    Require(CaseFileAdventureUI.ArtMoodFor(s) == SceneArtMood.Night);
                    Act(s, "DEMO_ESCAPE_SHRINE");
                    Require(CaseFileAdventureUI.ArtMoodFor(s) == SceneArtMood.Night);
                });
                Check(report, "Ghost-world lighting survives stairs, hidden room and checkpoint restore", () => {
                    var s = RushFourVerification.Past(content);
                    Require(CaseFileAdventureUI.ArtMoodFor(s) == SceneArtMood.Past);
                    Act(s, "M4_PAST_UP");
                    Require(CaseFileAdventureUI.ArtMoodFor(s) == SceneArtMood.Past);
                    Act(s, "M4_TO_HIDDEN");
                    var restored = new AdventureSession(content);
                    restored.Restore(s.Story.CaptureCheckpoint());
                    Require(CaseFileAdventureUI.ArtMoodFor(restored) == SceneArtMood.Past);
                });
            } finally { UnityEngine.Object.DestroyImmediate(content); }
            string path = "Assets/FabricatedDawn/Reports/art-direction-checks.json";
            File.WriteAllText(path, JsonUtility.ToJson(report, true));
            Debug.Log("ART_DIRECTION_VERIFIED: " + report.passed.Count + " passed, " + report.failed.Count + " failed.");
            if (report.failed.Count > 0) throw new InvalidOperationException(string.Join("\n", report.failed));
        }
        static string Hash(string path) {
            using (var algorithm = SHA256.Create()) using (var file = File.OpenRead(path))
                return BitConverter.ToString(algorithm.ComputeHash(file)).Replace("-", "").ToLowerInvariant();
        }
        static void Act(AdventureSession s, string id) { var result = s.Interact(id); Require(result.succeeded, id + ": " + result.message); }
        static void Require(bool ok, string message = "Lighting continuity failed") { if (!ok) throw new InvalidOperationException(message); }
        static void Check(VerificationReport report, string name, Action action) {
            try { action(); report.passed.Add(name); } catch (Exception e) { report.failed.Add(name + ": " + e.Message); }
        }
    }
}
