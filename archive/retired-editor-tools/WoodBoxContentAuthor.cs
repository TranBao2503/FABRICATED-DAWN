using System;
using System.Linq;
using UnityEditor;
using UnityEngine;

namespace FabricatedDawn.CaseFile.Editor
{
    public static class WoodBoxContentAuthor
    {
        private const string Root = "Assets/FabricatedDawn/Chapters/Chapter07/";
        private const string Id = "P7_1_WOOD_BOX";

        public static void Apply()
        {
            foreach (string guid in AssetDatabase.FindAssets("t:Texture2D", new[] { Root + "WoodBoxArt" }))
            {
                var path = AssetDatabase.GUIDToAssetPath(guid);
                var importer = (TextureImporter)AssetImporter.GetAtPath(path);
                importer.textureType = TextureImporterType.Sprite;
                importer.spriteImportMode = SpriteImportMode.Single;
                importer.alphaIsTransparency = true;
                importer.mipmapEnabled = false;
                importer.maxTextureSize = 2048;
                importer.textureCompression = TextureImporterCompression.Uncompressed;
                importer.SaveAndReimport();
            }
            var chapter = Load<AdventureChapterDefinition>("Chapter07.asset");
            var settings = Load<AdventureDefinition>("PreviewSettings.asset");
            var horror = Load<AdventureHorrorProfile>("HorrorProfile.asset");
            var care = chapter.rooms.Single(x => x.id == "M7_CARE_CORNER");
            var study = chapter.rooms.Single(x => x.id == "M7_STUDY");
            var memory = chapter.rooms.Single(x => x.id == "M7_MEMORY");
            var log = Target(care, "M7_LOG");
            var cabinetLock = Target(memory, "M7_RIM");
            var cache = Target(memory, "M7_CACHE_BOARD");
            var knife = Target(memory, "M7_KNIFE");
            const string BoxAsset = Root + "P7.1_WoodBox.asset";
            var box = AssetDatabase.LoadAssetAtPath<WoodBoxDefinition>(BoxAsset) ?? ScriptableObject.CreateInstance<WoodBoxDefinition>();
            box.puzzleId = Id;
            box.roomId = care.id;
            box.hotspotId = "M7_WOOD_BOX";
            box.sourceClue = "M7_BOX_NOTE";
            box.rewardHotspot = log.id;
            box.legacyRewardClues = new[] { "M7_FEVER_LOG", "M7_FILING_TAG" };
            box.views = new[] {
                Paint("InvestigationArt/hiding-box-closed"), Paint("WoodBoxArt/box-side"), Paint("WoodBoxArt/box-bottom")
            };
            box.latchHit = new Rect(.445f, .444f, .34f, .258f);
            box.markHit = new Rect(.31f, .355f, .383f, .254f);
            box.frame = Paint("WoodBoxArt/track-frame");
            box.lid = Paint("WoodBoxArt/box-lid");
            box.lidGrip = new Rect(.425f, .872f, .15f, .125f);
            box.petal = Paint("WoodBoxArt/box-petal");
            box.opened = Paint("InvestigationArt/hiding-box-open");
            box.reward = log.artwork;
            box.rewardHit = new Rect(.285f, .474f, .46f, .196f);
            box.rails = new[]
            {
                Rail(true, 1, 3, "rail-main"),
                Rail(true, 3, 2, "rail-brace"),
                Rail(false, 2, 0, "rail-metal"),
                Rail(false, 1, 1, "rail-wood")
            };
            box.petalOrder = new[] { 0, 3, 1, 2 };
            box.inspectHints = new[]
            {
                "Nhìn kỹ những mặt của hộp mà lúc đặt trên tủ mình không thấy.",
                "Dưới đáy có vết khắc. Thử tìm giấy ghi về cái hộp ở phòng bàn giấy.",
                "Ghi lại lời dặn ở bàn, xem dấu khắc dưới đáy rồi trở lại tấm đồng."
            };
            box.slidingHints = new[]
            {
                "Nhìn khoảng gỗ còn trống dưới hai thanh đứng.",
                "Mảnh giấy nói thanh gỗ nằm ngang dưới cùng đi về phía còn trống.",
                "Đẩy thanh dưới sang phải, hạ hai thanh đứng, rồi rút thanh đồng sang trái."
            };
            box.petalHints = new[]
            {
                "Mấy cánh hoa nổi lên khỏi mặt gỗ.",
                "Phần cuối mảnh giấy nhắc tới bản lề và chỗ khóa.",
                "Ấn trên, trái, phải, dưới. Sau đó nhấc mép nắp dưới cùng."
            };
            box.turnCue = Sound("Audio/lat_so_giay_to");
            box.metalCue = Sound("Audio/mo_khoa");
            box.caughtCue = Sound("Audio/mo_tu_ngan_keo");
            box.petalCue = Sound("Audio/cassette_bam_nut");
            box.lidCue = Sound("Audio/mo_tu_ngan_keo");
            if (!AssetDatabase.Contains(box)) AssetDatabase.CreateAsset(box, BoxAsset);
            EditorUtility.SetDirty(box);
            settings.woodBox = box;

            care.description = "Trên tủ có một chiếc hộp gỗ. Nắp sơn hoa đã mòn quanh chỗ khóa.";
            var boxBounds = new Rect(.461f, .385f, .131f, .120f);
            var boxProp = new AdventureHotspot
            {
                id = box.hotspotId, label = "Hộp gỗ", kind = InteractionKind.WoodBox, bounds = boxBounds,
                sceneHotspot = true, visualClass = "investigation-target", artwork = box.views[0],
                artworkBounds = boxBounds, contactShadow = true, artworkAfterPuzzle = Id,
                alternateArtwork = box.opened, alternateArtworkBounds = new Rect(.461f, .35f, .131f, .155f),
                solvesPuzzle = Id, response = "Chiếc hộp sơn hoa trên tủ."
            };
            care.hotspots = new[] { boxProp }.Concat(care.hotspots).ToArray();
            log.artwork = null;
            log.contactShadow = false;
            log.bounds = new Rect(.494f, .454f, .059f, .036f);
            log.visibleAfterPuzzle = Id;
            log.requiredPuzzle = Id;
            log.visualClass = "investigation-target wood-box-notebook";
            log.response = "Cuốn sổ của bé.";
            log.examination.introduction = "Có hai trang gấp góc. Trang đầu ghi lại từng lần đo sốt.";
            // The small notebook in the open box uses the same sprite as its original room presentation.
            log.artwork = box.reward;
            log.artworkBounds = new Rect(.497f, .449f, .049f, .034f);
            log.artworkRotation = -8;
            log.artworkDepth = .58f;

            var paper = Paint("InvestigationArt/letter-paper");
            var noteBounds = new Rect(.628f, .719f, .071f, .062f);
            var note = new AdventureHotspot
            {
                id = "M7_BOX_NOTE_LOOK", label = "Mảnh giấy gấp", kind = InteractionKind.Examine, bounds = noteBounds,
                sceneHotspot = true, visualClass = "investigation-target", artwork = paper,
                artworkBounds = noteBounds, artworkDepth = .31f, artworkRotation = -10, contactShadow = true,
                response = "Mảnh giấy gấp ở bàn.", checkpointAfter = true,
                examination = new AdventureExamination
                {
                    introduction = "Một mẩu giấy gấp tư. Dòng đầu nhắc tới cái hộp hoa.",
                    surfaces = new[]
                    {
                        new AdventureEvidenceSurface
                        {
                            label = "Nét bút chì", artwork = paper, documentId = "box-repair-note",
                            observations = new[]
                            {
                                new AdventureObservation
                                {
                                    label = "Dòng ghi cách mở hộp", clueId = box.sourceClue,
                                    target = new Rect(.21f, .28f, .58f, .49f)
                                }
                            }
                        }
                    }
                }
            };
            study.hotspots = new[] { note }.Concat(study.hotspots).ToArray();
            chapter.clues = chapter.clues.Concat(new[]
            {
                new ClueDefinition
                {
                    id = box.sourceClue, title = "Mẩu giấy ghi cách mở hộp",
                    body = "Dòng ngày 21/9 nhắc tới các thanh trượt, dấu khắc dưới đáy và bốn cánh hoa trên nắp."
                }
            }).ToArray();

            var drawer = Paint("WoodBoxArt/hidden-drawer");
            cabinetLock.label = "Mép ngăn kín";
            cabinetLock.bounds = new Rect(.448f, .510f, .092f, .058f);
            cabinetLock.artwork = drawer;
            cabinetLock.artworkBounds = new Rect(.455f, .525f, .146f, .039f);
            cabinetLock.contactShadow = false;
            cabinetLock.response = "Một khe mỏng ngay dưới mặt tủ.";
            cabinetLock.examination.introduction = "Cái lẫy đồng mắc vào rãnh. Mép trái nhẵn hơn.";
            cabinetLock.examination.surfaces[0].label = "Mép dưới mặt tủ";
            cabinetLock.examination.surfaces[0].artwork = drawer;
            cabinetLock.examination.surfaces[0].observations[0].label = "Vết cọ bên trái lẫy";
            cabinetLock.examination.surfaces[0].observations[0].target = new Rect(.28f, .4f, .3f, .26f);
            cache.label = "Lẫy đồng của ngăn kín";
            cache.bounds = new Rect(.54f, .510f, .068f, .058f);
            cache.response = "Ngăn gỗ vừa nhô ra.";
            cache.lockedResponse = "Mình chưa nhìn kỹ cái lẫy.";
            cache.evidencePuzzle.artwork = drawer;
            cache.evidencePuzzle.prompt = "Cái lẫy này mở thế nào?";
            knife.bounds = new Rect(.491f, .518f, .069f, .037f);
            knife.artworkBounds = new Rect(.499f, .522f, .048f, .024f);
            knife.artworkRotation = 8;
            var drawerProp = horror.props.Single(prop => prop.sceneId == memory.id && prop.after == "puzzle:M7_CACHE_OPEN");
            drawerProp.sprite = drawer;
            drawerProp.bounds = new Rect(.443f, .518f, .16f, .05f);
            var cacheOrder = chapter.clues.Single(clue => clue.id == "M7_CACHE_ORDER");
            cacheOrder.title = "Dòng bút chì về ngăn kín";
            cacheOrder.body = "“Gạt miếng đồng hết đường trượt, rồi mới nhấc lẫy lên.” Người viết còn nhắc mép ngăn đã mẻ.";
            var letterNote = Target(study, "M7_LETTER_OPEN");
            if (letterNote != null)
            {
                var noteSurface = Array.Find(letterNote.examination.surfaces, surface => surface.documentId == "box-margin");
                noteSurface.observations[0].label = "Dòng ghi về ngăn kín";
            }

            settings.initialObjective = "Tìm cách mở chiếc hộp gỗ.";
            settings.objectiveUpdates = new[]
            {
                new AdventureObjective { afterPuzzle = Id, text = "Đọc cuốn sổ vừa tìm thấy." }
            }.Concat(settings.objectiveUpdates).ToArray();
            foreach (var objective in settings.objectiveUpdates)
            {
                if (string.IsNullOrEmpty(objective.afterPuzzle) && string.IsNullOrEmpty(objective.afterClue) &&
                    string.IsNullOrEmpty(objective.afterEvent) && (objective.roomId == study.id || objective.roomId == "M7_KITCHEN"))
                    objective.afterClue = "M7_FEVER_LOG";
                if (objective.afterPuzzle == "M7_THREE_DEATHS") objective.text = "Tìm cách mở ngăn kín trong tủ.";
                if (objective.afterPuzzle == "M7_CACHE_OPEN") objective.text = "Xem trong ngăn có gì.";
            }

            horror.events = new[]
            {
                new HorrorEvent
                {
                    eventId = "H7_WOOD_BOX_OPEN", sceneId = care.id, spirit = HorrorSpirit.Child,
                    trigger = HorrorTrigger.Puzzle, key = Id, storyCue = true, checkpointAfter = true, dread = 5,
                    steps = new[]
                    {
                        new HorrorStep
                        {
                            sound = Sound("HorrorAudio/vong_nhi_buoc_chan_chay"), volume = .36f,
                            caption = "Hai tiếng chân nhỏ ngoài cửa."
                        }
                    }
                }
            }.Concat(horror.events).ToArray();

            EditorUtility.SetDirty(chapter);
            EditorUtility.SetDirty(settings);
            EditorUtility.SetDirty(horror);
            AssetDatabase.SaveAssets();
            var preview = Load<AdventureCampaignDefinition>("Preview.asset").CreateContent();
            var errors = FabricatedDawn.Editor.AdventureValidator.Errors(preview);
            if (errors.Count > 0) throw new InvalidOperationException(string.Join("\n", errors));
            Debug.Log("WOOD_BOX_AUTHORED");
        }

        private static AdventureHotspot Target(AdventureRoom room, string id) =>
            Array.Find(room.hotspots, hotspot => hotspot.id == id);

        private static WoodBoxRail Rail(bool horizontal, int line, int start, string art) => new WoodBoxRail
        {
            horizontal = horizontal, line = line, start = start, sprite = Paint("WoodBoxArt/" + art)
        };

        private static Sprite Paint(string path) => Load<Sprite>(path + ".png");
        private static AudioClip Sound(string path) => Load<AudioClip>(path + ".wav");
        private static T Load<T>(string path) where T : UnityEngine.Object =>
            AssetDatabase.LoadAssetAtPath<T>(Root + path) ?? throw new InvalidOperationException(path);
    }
}
