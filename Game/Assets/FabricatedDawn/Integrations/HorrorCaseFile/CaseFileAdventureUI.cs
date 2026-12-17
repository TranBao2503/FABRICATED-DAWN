using System;
using System.IO;
using System.Linq;
using FabricatedDawn;
using HorrorCaseFile.UI;
using UnityEngine;
using UnityEngine.UIElements;

namespace FabricatedDawn.CaseFile
{
    public enum CaseFileScreen { MainMenu, Hud, Inventory, Journal, Pause, Ending }

    [RequireComponent(typeof(UIDocument))]
    public sealed partial class CaseFileAdventureUI : MonoBehaviour
    {
        public AdventureDefinition content;
        public VisualTreeAsset mainMenu, hud, inventory, journal, pause;
        public StyleSheet overrides;
        public Texture2D keyIcon;
        private AdventureSession session;
        private CheckpointStore saves;
        private VisualElement root, canvas, screen, overlay;
        private string feedback = "Khám phá căn phòng và thử tương tác với đồ vật.";
        private string inspectedItem;
        private bool paused;
        private string viewedRoom;
        private bool reverseView;
        public bool IsReverseView => reverseView;
        public bool ApparitionPlaying => apparitionPlaying || playingHorror?.blocksInput == true;
        private bool apparitionPlaying;
        private int viewVersion;
        private VisualElement apparitionLayer;
        private IVisualElementScheduledItem apparitionAnimation;
        private float previousTimeScale = 1;
        private Font bodyFont;
        public CaseFileScreen CurrentScreen { get; private set; }
        public AdventureSession Session => session;

#if UNITY_EDITOR
        // Regression tours must never replace a player's real checkpoint.
        public void UseVerificationCheckpointDirectory(string directory)
        {
            saves = new CheckpointStore(Path.Combine(directory, Path.GetFileName(saves.FilePath)), content.contentId);
            isolatedHorrorSettings ??= new System.Collections.Generic.Dictionary<string, float>();
        }
#endif

        private void OnEnable()
        {
            if (!Application.isPlaying) return;
            InitializeChapterContent();
            if (content == null) return;
            documents = chapter != null && chapter.number < 7 ? null : InvestigationDocuments.Read(content.investigationDocuments);
            session = new AdventureSession(content);
            var saveDirectory = Application.persistentDataPath;
#if UNITY_EDITOR
            if (standaloneChapterPreview)
                saveDirectory = Path.Combine(saveDirectory, "ChapterPreviews", "Chapter" + chapter.number.ToString("00"));
#endif
            saves = new CheckpointStore(Path.Combine(saveDirectory, content.isStoryDemo ? Uri.EscapeDataString(content.contentId) + "-checkpoint.json" : "toolkit-checkpoint.json"), content.contentId);
            bodyFont = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            root = GetComponent<UIDocument>().rootVisualElement;
            root.Clear(); root.style.backgroundColor = new Color(.025f, .02f, .02f); root.focusable = true;
            root.RegisterCallback<GeometryChangedEvent>(OnGeometry);
            root.RegisterCallback<KeyDownEvent>(OnKey, TrickleDown.TrickleDown);
            InitializeAudio();
            Show(ResumeChapterTransfer() ? CaseFileScreen.Hud : CaseFileScreen.MainMenu);
        }

        private void OnDisable()
        {
            StopApparition();
            ResetHorrorView();
            ResetRitualPov();
            audioPlayer?.StopAll();
            if (horrorBeds != null) foreach (var bed in horrorBeds) bed.Stop();
            horrorBeds = null;
            if (typedFont != null && typedFont != bodyFont) Destroy(typedFont);
            SetPaused(false);
            root?.UnregisterCallback<GeometryChangedEvent>(OnGeometry);
            root?.UnregisterCallback<KeyDownEvent>(OnKey, TrickleDown.TrickleDown);
        }

        private bool UsesChapter56Art => chapter?.number is 5 or 6 || content.contentId is "fabricated-dawn-chapter-five-v1" or "fabricated-dawn-chapter-six-v1";

        public void Show(CaseFileScreen page)
        {
            var previousScreen=CurrentScreen;
            ClearHorrorPresentation();
            StopApparition();viewVersion++;
            if (session.Story.State.ending != StoryEnding.None && page != CaseFileScreen.MainMenu) page = CaseFileScreen.Ending;
            CloseOverlay(); SetPaused(page == CaseFileScreen.Pause || page == CaseFileScreen.Ending);
            CurrentScreen = page; canvas?.RemoveFromHierarchy();
            canvas = new VisualElement { name = "fd-casefile-canvas" };
            canvas.style.position = Position.Absolute; canvas.style.width = 1920; canvas.style.height = 1080;
            canvas.style.transformOrigin = new TransformOrigin(Length.Percent(0), Length.Percent(0), 0);
            root.Add(canvas);
            Template(page).CloneTree(canvas);
            screen = canvas.Q<VisualElement>("screen");
            if (screen == null) throw new InvalidOperationException("Case File template has no screen root.");
            screen.AddToClassList("fd-ui");
            screen.EnableInClassList("fd-investigation-edition", documents != null);
            if (overrides != null) screen.styleSheets.Add(overrides);
            if (UsesChapter56Art || content.contentId.StartsWith("fabricated-dawn-rush-four")) screen.AddToClassList("fd-rush");
            // Film grain is a visual option, not part of the game state or clue system.
            Hide("grain");
            switch (page)
            {
                case CaseFileScreen.MainMenu: BuildMainMenu(); break;
                case CaseFileScreen.Hud: BuildHud(); break;
                case CaseFileScreen.Inventory: BuildInventory(); break;
                case CaseFileScreen.Journal: BuildJournal(); break;
                case CaseFileScreen.Pause: BuildPause(); break;
                case CaseFileScreen.Ending: BuildEnding(); break;
            }
            HcfScreenInteractions.Wire(screen);
            Fit();SoundScreen(previousScreen);int version=viewVersion;
            root.schedule.Execute(() => { if(version==viewVersion){root.Focus();TryPlayApparition();} });
        }

        private VisualTreeAsset Template(CaseFileScreen page)
        {
            switch (page)
            {
                case CaseFileScreen.MainMenu: return mainMenu;
                case CaseFileScreen.Inventory: return inventory;
                case CaseFileScreen.Journal: return journal;
                case CaseFileScreen.Pause: return pause;
                default: return hud;
            }
        }

        private void OnGeometry(GeometryChangedEvent evt) => Fit();
        private void Fit()
        {
            if (canvas == null || root.contentRect.width <= 0 || root.contentRect.height <= 0) return;
            float scale = Mathf.Min(root.contentRect.width / 1920f, root.contentRect.height / 1080f);
            canvas.style.scale = new Scale(new Vector3(scale, scale, 1));
            canvas.style.left = (root.contentRect.width - 1920 * scale) * .5f;
            canvas.style.top = (root.contentRect.height - 1080 * scale) * .5f;
        }

        private void OnKey(KeyDownEvent evt)
        {
            if(ApparitionPlaying&&evt.keyCode!=KeyCode.Escape){evt.StopPropagation();return;}
            if (CurrentScreen == CaseFileScreen.Ending) return;
            if (evt.keyCode == KeyCode.Escape)
            {
                if (minigameOpen != null) CloseMinigame();
                else if (overlay != null && session.ActiveDialogue == null) CloseInvestigation();
                else if (overlay == null && CurrentScreen != CaseFileScreen.MainMenu)
                    Show(CurrentScreen == CaseFileScreen.Hud ? CaseFileScreen.Pause : CaseFileScreen.Hud);
                evt.StopPropagation(); root.focusController.IgnoreEvent(evt);
            }
            else if (evt.keyCode == KeyCode.Tab && overlay == null && CurrentScreen != CaseFileScreen.MainMenu)
            {
                Show(CurrentScreen == CaseFileScreen.Inventory ? CaseFileScreen.Hud : CaseFileScreen.Inventory);
                evt.StopPropagation(); root.focusController.IgnoreEvent(evt);
            }
        }

        private void BuildMainMenu()
        {
            var lines = screen.Query<Label>(className: "s01-title__line").ToList();
            for (int i = 0; i < lines.Count; i++) lines[i].text = i % 2 == 0 ? "FABRICATED" : "DAWN";
            SetClass("s01-header__code", "FABRICATED DAWN / 4KOQ");
            SetClass("s01-header__date", content.isStoryDemo ? "Demo cốt truyện · Hà Nội 2004" : "Bản thử hệ thống");
            if (content.contentId.StartsWith("fabricated-dawn-rush-four")) {
                var preview = screen.Q<VisualElement>("key-art");
                var picture = content.Room("M1_LIVING")?.presentBackground;
                if (preview != null && picture != null) preview.style.backgroundImage = new StyleBackground(picture);
                HideClass("s01-keyart__hatch"); HideClass("s01-keyart__vignette");
            }
            SetClass("s01-fig", content.contentId.StartsWith("fabricated-dawn-rush-four") ? "Nhà trọ · Hà Nội, 2004" : "Hình minh họa đi kèm gói UI · chưa phải bối cảnh chính thức");
            SetClass("s01-version", campaign != null ? "FABRICATED DAWN · 8 MÀN" : content.isStoryDemo ? content.contentId.StartsWith("fabricated-dawn-chapter-one") ? "MÀN 1 · NHỮNG NGÀY Ở TRỌ / DEMO 8 MÀN" : "PROLOGUE / DEMO 8 MÀN / ĐANG PHÁT TRIỂN" : "TOOLKIT 0.2 / CASE FILE UI");
            HideClass("s01-menu-item__meta"); HideClass("s01-hints");
            Menu(1, "TIẾP TỤC", () => { if (Load()) Show(CaseFileScreen.Hud); });
            screen.Q<Button>("menu-item-01").SetEnabled(saves.Exists);
            if (!saves.Exists)
            {
                screen.Q<Button>("menu-item-01").RemoveFromClassList("is-active");
                screen.Q<Button>("menu-item-02").AddToClassList("is-active");
            }
            Menu(2, "BẮT ĐẦU", BeginCurrentChapter);
#if UNITY_EDITOR
            if (standaloneChapterPreview)
            {
                SetClass("s01-version", $"MÀN {chapter.number} · BẢN CHƠI THỬ");
                SetClass("s01-fig", chapter.title);
                var keyArt = screen.Q<VisualElement>("key-art");
                if (keyArt != null && content.Room(chapter.entryRoomId).pastBackground != null)
                    keyArt.style.backgroundImage = new StyleBackground(content.Room(chapter.entryRoomId).pastBackground);
                Menu(3, "CÁCH CHƠI", () => Message("Cách chơi", "Quan sát vật chứng, mở Sổ manh mối và đối chiếu tại các điểm được chỉ dẫn. Chọn vật trong túi rồi bấm nơi cần dùng.\n\nTab mở túi đồ. Esc tạm dừng."));
                Menu(4, "VỀ BẢN THỬ", () => Message(chapter.title, "Chơi thử riêng trong Unity Editor. Checkpoint được lưu ở thư mục riêng. Các hồ sơ có đánh dấu cần nhóm duyệt là dữ liệu thử."));
                Hide("menu-item-05");
                return;
            }
#endif
            Menu(3, "HƯỚNG DẪN", () => Message("Cách chơi", content.isStoryDemo ? "Khám phá nhà, nhặt đồ và đọc manh mối. Học đường tới phòng thờ trước khi chơi Vỗ Vai Ma.\n\nTrong đoạn thoát thân, chọn sai đường dẫn tới BAD END. Tới phòng thờ là mốc hoàn thành Màn 2. Hành trình có tám màn, kết thúc thường ở Màn 8.\n\nTAB: túi đồ. ESC: tạm dừng. Có thể tải checkpoint để thử lại. Màn 1: quan sát đồ vật, chọn chìa trong túi để mở tủ. Các tiếng động có phụ đề; một số hình và âm thanh đang được bổ sung." : "Nhấn đồ vật để tương tác. Chọn vật phẩm trong túi rồi nhấn mục tiêu.\n\nTAB: túi đồ. ESC: tạm dừng. Checkpoint lưu toàn bộ tiến độ.\n\nĐây là cảnh thử toolkit, chưa phải Màn 1 chính thức."));
            Menu(4, "VỀ BẢN THỬ", () => Message("Fabricated Dawn", "Giao diện sử dụng Horror GUI Kit – Case File UI Toolkit.\n\nInventory, manh mối, tương tác và checkpoint được nối với hệ thống của Fabricated Dawn. Màn 1 được dựng theo mục 5.2 của tài liệu. Hội thoại triển khai và hình sinh bổ sung đang chờ nhóm duyệt."));
            if (content.contentId.StartsWith("fabricated-dawn-rush-four")) {
                SetClass("s01-version", "BẢN CHƠI MÀN 1–4 · NHÂN VẬT TẠM · KHÔNG ÂM THANH");
                Menu(4, "VỀ BẢN THỬ", () => Message("Fabricated Dawn", "Hà Nội, năm 2004. Bốn người bạn thuê chung một căn nhà để tiện đi học. Những điều lạ dần len vào cuộc sống thường ngày.\n\nBản chơi hiện tại kết thúc ở cuối Màn 4. Câu chuyện dự kiến kéo dài tám màn; hình và thoại vẫn đang được hoàn thiện."));
                Menu(3, "CÁCH CHƠI", () => Message("Cách chơi", "Nhấn đồ vật và nhân vật để quan sát hoặc nói chuyện. Chọn vật trong túi rồi nhấn nơi cần dùng.\n\nSổ giữ các lời kể và dấu vết. Khi đối chiếu, chọn những điều đã có chứng cứ. Màn 4: tìm dấu mốc không đổi, đừng chỉ tin số phòng.\n\nTab: túi đồ. Esc: tạm dừng. Bản này chơi liên tục đến hết Màn 4; phần sau tiếp tục được phát triển."));
            }
            if (campaign != null) {
                SetClass("s01-header__date", "Hà Nội, 2004");
                SetClass("s01-version", (chapter.number == 0 ? "MỞ ĐẦU" : "CHAPTER " + chapter.number) + " · ĐANG PHÁT TRIỂN");
                Menu(4, "VỀ TRÒ CHƠI", () => Message("Fabricated Dawn", "Hà Nội, năm 2004. Bốn người bạn thuê chung một căn nhà để tiện đi học. Những điều lạ dần len vào cuộc sống thường ngày.\n\nBản chơi thử gồm phần mở đầu và tám màn. Hình và thoại vẫn đang được hoàn thiện."));
            }
            Hide("menu-item-05");
        }

        private void BuildHud()
        {
            if (viewedRoom != session.CurrentRoom.id) {
                viewedRoom = session.CurrentRoom.id;
                reverseView = session.CurrentRoom.startReversed;
            }
            Hide("vitals"); Hide("ammo"); Hide("torch"); Hide("crosshair"); Hide("notifications");
            Hide("hints"); Hide("gear"); Hide("vignette");
            if (session.CurrentRoom.id is "M5_BEDROOM_1_PAST" or "M7_BEDROOM_1_PAST") screen.AddToClassList("fd-care-room");
            SetClass("s07-objective__kicker", session.CurrentRoom.title.ToUpperInvariant());
            Set("objective-title", ObjectiveForView());
            var stage = screen.Q<VisualElement>("gameplay-view");
            stage.RemoveFromClassList("hcf-placeholder"); stage.AddToClassList("fd-room");
            stage.style.backgroundImage = StyleKeyword.None;
            stage.style.backgroundColor = session.CurrentRoom.placeholderColor;
            var background = SceneBackground();
            if (background != null) stage.style.backgroundImage = new StyleBackground(background);
            if(BuildRitualPov(stage,background))return;
            AddArtworkCorrection(stage, background);
            var floor = new VisualElement(); floor.AddToClassList("fd-floor"); stage.Add(floor);
            if (content.horror != null) BuildHorrorRoom(stage);
            if (!reverseView && (session.CurrentRoom.id == "M4_LOOP_A" || session.CurrentRoom.id == "M4_LOOP_B")) {
                var plaque = Text(stage, session.CurrentRoom.id == "M4_LOOP_A" ? "203" : "302", "fd-door-plaque");
                plaque.pickingMode = PickingMode.Ignore;
            }
            foreach (var actor in session.CurrentRoom.hotspots)
            {
                if (actor.apparitionSeconds > 0 || !InView(actor) || !session.IsVisible(actor) || (actor.artwork == null && !actor.stickFigure) || actor.artworkBounds.width <= 0) continue;
                // The drawer remains clickable while locked. Its contents are not on display yet.
                if ((actor.id is "M5_TAKE_LETTER" or "M5_TAKE_CASSETTE") &&
                    !string.IsNullOrEmpty(actor.requiredPuzzle) &&
                    !session.Story.State.solvedPuzzles.Contains(actor.requiredPuzzle)) continue;
                bool alternate = actor.alternateArtwork != null &&
                    (session.Story.State.clues.Contains(actor.artworkAfterClue) ||
                     session.Story.State.solvedPuzzles.Contains(actor.artworkAfterPuzzle));
                var propSprite = alternate ? actor.alternateArtwork : CharacterArtwork(actor);
                var propBounds = alternate && actor.alternateArtworkBounds.width > 0 ? actor.alternateArtworkBounds : actor.artworkBounds;
                if (actor.contactShadow && propSprite != null)
                    AddContactShadow(stage, propSprite, propBounds, actor.artworkContact);
                VisualElement image = actor.stickFigure ? new StickFigureElement(actor.characterTag) : new VisualElement();
                image.pickingMode = PickingMode.Ignore;
                image.AddToClassList("fd-scene-image");
                if (!actor.stickFigure) image.style.backgroundImage = new StyleBackground(propSprite);
                if (actor.artworkTint.a > 0) image.style.unityBackgroundImageTintColor = actor.artworkTint;
                if (actor.artworkRotation != 0) image.style.rotate = new Rotate(new Angle(actor.artworkRotation));
                if (actor.artworkDepth is > 0 and < 1)
                {
                    image.style.transformOrigin = new TransformOrigin(Length.Percent(50), Length.Percent(100), 0);
                    image.style.scale = new Scale(new Vector2(1, actor.artworkDepth));
                }
                image.name = actor.id + "-art";
                if(characterLibrary!=null&&characterLibrary.Find(actor.characterTag)!=null)image.name="fd-character-"+actor.characterTag;
                image.style.left = Length.Percent(propBounds.x * 100); image.style.top = Length.Percent(propBounds.y * 100);
                image.style.width = Length.Percent(propBounds.width * 100); image.style.height = Length.Percent(propBounds.height * 100);
                stage.Add(image);
                AddCharacterMotion(image,actor.characterTag);
            }
            VisualElement encounterControls = null;
            foreach (var h in session.CurrentRoom.hotspots)
            {
                if (h.apparitionSeconds > 0 || !InView(h) || !session.IsVisible(h)) continue;
                if (session.Encounter.Active && h.encounterAction is EncounterAction.Wait or EncounterAction.Hide
                    or EncounterAction.LeaveCover or EncounterAction.WardOff or EncounterAction.Talisman)
                {
                    if (encounterControls == null)
                    {
                        encounterControls = new VisualElement { pickingMode = PickingMode.Ignore };
                        encounterControls.AddToClassList("fd-encounter-controls");
                        screen.Add(encounterControls);
                    }
                    Button(encounterControls, h.label, () => Interact(h.id), "fd-encounter-button").name = h.id;
                    continue;
                }
                if(session.CurrentRoom.chapter>=5&&h.visualClass=="choice"){ChapterChoice(h);continue;}
                if (h.visualClass == "action") {
                    var action = h;
                    var actionButton = Button(screen, h.label, () => Interact(action.id), "fd-turn-view");
                    actionButton.name = h.id;
                    continue;
                }
                bool quietTarget = h.sceneHotspot && !session.CurrentRoom.introCard;
                var local = h; var button = new Button(() => Interact(local.id)) { name = h.id, text = quietTarget ? "" : h.label };
                if (quietTarget) button.AddToClassList("fd-quiet-hotspot");
                button.AddToClassList("fd-hotspot"); button.AddToClassList("fd-" + h.visualClass);
                button.style.left = Length.Percent(h.bounds.x * 100); button.style.top = Length.Percent(h.bounds.y * 100);
                button.style.width = Length.Percent(h.bounds.width * 100); button.style.height = Length.Percent(h.bounds.height * 100);
                var artwork = h.artwork;
                if (artwork == null && h.kind == InteractionKind.Pickup && h.item != null) artwork = h.item.icon;
                if (h.artworkBounds.width > 0)
                {
                    artwork = null; button.text = "";
                    if (!quietTarget) Text(button, h.label, "fd-scene-label");
                }
                if (h.sceneHotspot)
                {
                    // Discoverable by clicking the scene; no floating names or hover tooltips.
                    if (h.kind == InteractionKind.Travel)
                    {
                        button.text = "";
                        if (!quietTarget) Text(button, h.label, "fd-exit-label");
                        button.AddToClassList("fd-scene-travel");
                    }
                    button.AddToClassList("fd-scene-hotspot");
                    if (h.kind != InteractionKind.Travel) button.AddToClassList("fd-scene-object");
                    if (artwork != null)
                    {
                        button.text = "";
                        AddArtwork(button, artwork, "fd-scene-image");
                        if (!quietTarget) Text(button, h.label, "fd-scene-label");
                    }
                }
                else if (artwork != null)
                {
                    button.text = "";
                    button.AddToClassList("fd-hotspot-with-art");
                    AddArtwork(button, artwork, "fd-hotspot-image");
                    Text(button, h.label, "fd-hotspot-caption");
                }
                if (quietTarget && (documents != null || UsesChapter56Art)) BindItemHover(button, h.label);
                Vietnamese(button); stage.Add(button);
            }
            AddSceneLighting(stage, background);
            if (session.IsRoomLightOff) {
                var unlit = new VisualElement { name = "fd-room-lights-off", pickingMode = PickingMode.Ignore };
                unlit.AddToClassList("fd-room-lights-off"); stage.Add(unlit);
            }
            if (!string.IsNullOrWhiteSpace(session.CurrentRoom.narration))
            {
                var narration = Text(stage, session.CurrentRoom.narration, "fd-room-narration");
                narration.pickingMode = PickingMode.Ignore;
                narration.EnableInClassList("fd-title-card", session.CurrentRoom.isTitleCard);
                narration.EnableInClassList("fd-scene-narration", !session.CurrentRoom.introCard && !session.CurrentRoom.isTitleCard);
            }
            floor.style.display = session.CurrentRoom.isTitleCard || background != null ? DisplayStyle.None : DisplayStyle.Flex;
            if (session.CurrentRoom.introCard) {
                stage.AddToClassList("fd-intro-scene");
                return;
            }
            Navigation();
            if (session.CurrentRoom.reverseBackground != null) {
                var turn = Button(screen, "Quay người", TurnView, "fd-turn-view");
                turn.name = "fd-turn-view";
            }
            var tray = new VisualElement { pickingMode = PickingMode.Ignore }; tray.AddToClassList("fd-quick-tray"); screen.Add(tray);
            var caption = Text(tray, session.SelectedItemId == null ? "VẬT PHẨM" : "ĐANG CHỌN: " + content.Item(session.SelectedItemId)?.displayName, "fd-caption");
            caption.pickingMode = PickingMode.Ignore;
            if (documents != null && session.Story.State.inventory.Count == 0) tray.style.display = DisplayStyle.None;
            var quickScroll = new ScrollView(ScrollViewMode.Horizontal);
            quickScroll.AddToClassList("fd-quick-scroll");
            quickScroll.verticalScrollerVisibility = ScrollerVisibility.Hidden;
            quickScroll.horizontalScrollerVisibility = ScrollerVisibility.Auto;
            quickScroll.pickingMode = PickingMode.Ignore;
            quickScroll.contentContainer.pickingMode = PickingMode.Ignore;
            quickScroll.contentViewport.pickingMode = PickingMode.Ignore;
            // Empty scroll-view containers must let scene clicks through. Item
            // buttons are added afterward and keep their normal picking mode.
            quickScroll.Query<VisualElement>().ForEach(element => element.pickingMode = PickingMode.Ignore);
            quickScroll.horizontalScroller.Query<VisualElement>().ForEach(element => element.pickingMode = PickingMode.Position);
            tray.Add(quickScroll);
            var row = new VisualElement { pickingMode = PickingMode.Ignore }; row.AddToClassList("fd-row"); quickScroll.Add(row);
            var knife = content.encounter?.knifeItem;
            foreach (var entry in session.Story.State.inventory.OrderByDescending(item => item.id == knife))
            {
                var local = entry; var definition = content.Item(entry.id);
                var button = Button(row, definition.displayName, () => { if(session.SelectItem(local.id))Sound("item-select"); Show(CaseFileScreen.Hud); }, "fd-quick");
                if (definition.icon != null)
                {
                    button.text = "";
                    button.AddToClassList("fd-quick-with-art");
                    AddArtwork(button, definition.icon, "fd-quick-image");
                    Text(button, definition.displayName, "fd-quick-name");
                }
                BindItemHover(button, definition.displayName);
                button.EnableInClassList("is-selected", session.SelectedItemId == entry.id);
            }
            var hudFeedback = Text(screen, feedback, "fd-feedback");
            hudFeedback.name = "fd-gameplay-feedback";
            if (documents != null && string.IsNullOrWhiteSpace(feedback)) hudFeedback.style.display = DisplayStyle.None;
            BuildEncounter(stage);
        }

        private string ObjectiveForView()
        {
            if (!content.contentId.StartsWith("fabricated-dawn-rush-four") || session.CurrentRoom.chapter != 1)
                return session.Objective;
            var id = AdventureDefinition.AuthoringRoomId(session.CurrentRoom.id);
            var done = session.Story.State.solvedPuzzles;
            if (id == "M1_READY")
                return session.Story.State.completedEvents.Contains("dialogue:M1_END_TALK")
                    ? "Đã nghe xong. Chọn Chơi Vỗ Vai Ma để bắt đầu."
                    : "Nghe các bạn nhắc lại những chuyện lạ trước khi chơi.";
            if (id.StartsWith("M1_DAY_")) {
                if (id == "M1_DAY_BEDROOM_1" && !done.Contains("M1_DAY_UNPACK")) {
                    if (!done.Contains("M1_CABINET")) return session.Objective;
                    return !done.Contains("M1_DAY_CLOTHES")
                        ? "Bấm chồng quần áo trên giường để cất vào tủ."
                        : "Bấm sách đang mở trên bàn để xếp gọn giáo trình, rồi ra cửa phòng.";
                }
                if (!done.Contains("M1_DAY_MEAL")) {
                    if (id == "M1_DAY_LIVING") {
                        int talked = 0; foreach (var tag in new[] { "BIA", "BANG", "BAO" }) if (done.Contains("M1_DAY_" + tag)) talked++;
                        return talked < 3 ? "Nói chuyện với ba bạn (" + talked + "/3), rồi bấm bát cơm trên mâm." : "Đã nói chuyện đủ ba bạn. Bấm một bát cơm trên mâm để ăn.";
                    }
                    if (id == "M1_DAY_HALL") return reverseView ? "Chọn Quay người, rồi xuống cầu thang bên phải để ăn cơm." : "Xuống cầu thang bên phải, gặp các bạn ở phòng khách.";
                } else if (!done.Contains("M1_DAY_WASH")) {
                    if (id == "M1_DAY_WC2") return "Bấm vào vòi nước để rửa mặt.";
                    if (id == "M1_DAY_HALL") return reverseView ? "Chọn Quay người để nhìn về cửa WC." : "Vào cửa WC màu kem bên phải.";
                } else if (!done.Contains("M1_ROUTE") && id == "M1_DAY_HALL")
                    return reverseView ? "Vào cửa phòng thờ màu nâu bên trái, xem ký hiệu trên bàn thờ." : "Chọn Quay người để nhìn về phòng thờ.";
                if (id == "M1_DAY_BEDROOM_1" && done.Contains("M1_ROUTE")) return "Chọn Xong việc, nghỉ ngơi để kết thúc buổi sinh hoạt.";
            }
            if (id == "M1_LIVING" && !done.Contains("M1_BOWL")) {
                int talked = 0; foreach (var tag in new[] { "BIA", "BANG", "BAO" }) if (done.Contains("M1_SIGNS_" + tag)) talked++;
                return talked < 3 ? "Nói chuyện với ba bạn (" + talked + "/3), rồi xem chiếc bát nhỏ trên mâm." : "Đã nói chuyện đủ ba bạn. Xem chiếc bát nhỏ khác với bốn bát cơm.";
            }
            if (done.Contains("M1_BOWL") && !done.Contains("M1_HAND")) {
                if (id == "M1_WC2") {
                    if (!done.Contains("M1_WASHED")) return "Bấm vào vòi nước để rửa mặt.";
                    if (!done.Contains("M1_TURNED")) return "Chọn Quay lại nhìn phía sau để kiểm tra bóng trong gương.";
                    return "Bấm dấu bàn tay nhỏ sát mép dưới gương để xem kỹ.";
                }
                if (id == "M1_BEDROOM_1") return "Ra cửa phòng, trở lại WC tầng 2 để kiểm tra gương.";
                if (id == "M1_HALL") return reverseView ? "Chọn Quay người để nhìn về cửa WC." : "Vào cửa WC màu kem bên phải để kiểm tra gương.";
                if (id == "M1_LIVING") return "Lên cầu thang bên phải, trở lại WC tầng 2 để kiểm tra gương.";
            }
            if (done.Contains("M1_HAND") && !done.Contains("M1_NIGHT")) {
                if (!done.Contains("M1_ROUTE")) {
                    if (id == "M1_BEDROOM_1") return "Ra hành lang, ghé phòng thờ để nhớ đường trước khi nghỉ.";
                    if (id == "M1_HALL") return reverseView ? "Vào cửa phòng thờ màu nâu bên trái." : "Chọn Quay người để nhìn về phòng thờ.";
                }
                if (id == "M1_WC2") return "Ra hành lang rồi quay về phòng ngủ.";
                if (id == "M1_HALL") return reverseView ? "Vào cửa phòng ngủ màu xanh." : "Chọn Quay người, rồi vào cửa phòng ngủ màu xanh.";
                if (id == "M1_BEDROOM_1") return "Chọn Nghỉ tới khuya để đi ngủ.";
            }
            if (id == "M1_HALL_NIGHT" && !done.Contains("M1_FLOAT")) return "Quan sát quả bóng đỏ giữa hành lang.";
            if (id == "M1_WC_NIGHT" && !done.Contains("M1_NIGHT_WC")) return "Bấm vòi nước để rửa tay sau khi đi vệ sinh.";
            if (id == "M1_HALL_RETURN") return done.Contains("M1_BALLOON") ? "Vào cửa phòng ngủ màu xanh." : "Xem quả bóng nằm trước cửa phòng ngủ.";
            return session.Objective;
        }

        private bool InView(AdventureHotspot hotspot) => session.CurrentRoom.reverseBackground == null || hotspot.reverseView == reverseView;

        private Sprite SceneBackground() => session.BackgroundForView(reverseView);

        public void TurnView()
        {
            if (ApparitionPlaying || CurrentScreen != CaseFileScreen.Hud || overlay != null || session.CurrentRoom.reverseBackground == null) return;
            Sound("turn");
            reverseView = !reverseView;
            Show(CaseFileScreen.Hud);
        }

        public void Interact(string id)
        {
            if (ApparitionPlaying || overlay != null || CurrentScreen != CaseFileScreen.Hud || BlockRitualInput(id)) return;
            var target=Array.Find(session.CurrentRoom.hotspots,h=>h.id==id);
            bool alreadyDone=session.Story.State.completedEvents.Contains("interaction:"+id);
            var result = session.Interact(id);
            if (result.confirmSacrifice)
            {
                var confirm = Card("Đánh đổi");
                Text(confirm, "Nếu bước qua ngưỡng một mình, có thể có người bị giữ lại trong nhà.", "fd-dialogue-body");
                Button(confirm, "Quay lại", CloseOverlay, "fd-nav-button");
                Button(confirm, "Chấp nhận đánh đổi", () => ApplyInteraction(id, session.ConfirmSacrifice(id)), "fd-nav-button")
                    .name = "fd-horror-confirm-bad";
                return;
            }
            if (result.examination != null)
            {
                PlayChapterCue(result.cue);
                ShowExamination(id, result.message, result.examination);
                return;
            }
            if (result.evidencePuzzle != null)
            {
                ShowEvidencePuzzle(id, result.message, result.evidencePuzzle);
                return;
            }
            if (result.minigame != null)
            {
                ShowMinigame(result.minigame, result.message);
                return;
            }
            ApplyInteraction(id, result, target, alreadyDone);
        }

        private void ApplyInteraction(string id, InteractionResult result, AdventureHotspot soundTarget=null, bool alreadyDone=false)
        {
            feedback = result.message;
            PlayChapterCue(result.cue);
            PlayChapterCue(result.encounterCue);
            Show(CaseFileScreen.Hud);
            if(session.CurrentRoom.chapter<7)SoundInteraction(soundTarget,result,alreadyDone);
            if (result.checkpoint) Save(false);
            if (session.ActiveDialogue != null) Dialogue();
            else if (result.succeeded && id == "M4_OPEN_DOOR")
            {
                var card = Card("Một bước qua cửa");
                overlay.AddToClassList("fd-door-transition");
                Text(card, "Cả nhóm bước ra.\n\nNhưng dưới chân lại là nền gạch trước cửa nhà.\n\nChỉ trong một thoáng, mọi căn phòng và đồ đạc đã đổi. Phía sau lưng, lối ra khép lại.", "fd-dialogue-body");
                Button(card, "Nhìn lại căn nhà ›", CloseOverlay, "fd-nav-button");
            }
            else if (!string.IsNullOrEmpty(result.clueId))
            {
                var clue = content.Clue(result.clueId); Message(clue.title, clue.body, result.examinedArtwork);
            }
            else if (content.horror != null) StartHorror();
        }

        private void TryPlayApparition()
        {
            if(RitualBlocksApparition)return;
            if (session.Horror.Active)
            {
                StartHorror();
                return;
            }
            if(CurrentScreen!=CaseFileScreen.Hud||overlay!=null||apparitionPlaying||session.ActiveDialogue!=null)return;
            var target=Array.Find(session.CurrentRoom.hotspots,h=>h.apparitionSeconds>0&&InView(h)&&session.IsVisible(h));
            if(target==null)return;
            bool staged = target.apparitionLeadIn > 0;
            if (!staged && !CompleteApparition(target)) return;
            PlayChapterCue(target.cue);
            apparitionPlaying=true;int version=viewVersion;
            apparitionLayer=new VisualElement{name="fd-apparition-blocker"};
            apparitionLayer.style.position=Position.Absolute;apparitionLayer.style.left=0;apparitionLayer.style.top=0;
            apparitionLayer.style.right=0;apparitionLayer.style.bottom=0;screen.Add(apparitionLayer);
            VisualElement shade = null;
            if (staged)
            {
                screen.AddToClassList("fd-apparition-staged");
                Set("fd-gameplay-feedback", target.apparitionWarning);
                shade = new VisualElement { pickingMode = PickingMode.Ignore };
                shade.AddToClassList("fd-apparition-shade");
                shade.style.opacity = 0;
                apparitionLayer.Add(shade);
            }
            var clip=new VisualElement{name="fd-apparition-"+target.id,pickingMode=PickingMode.Ignore};
            clip.style.position=Position.Absolute;clip.style.overflow=Overflow.Hidden;
            var area=target.artworkBounds;
            clip.style.left=Length.Percent(area.x*100);clip.style.top=Length.Percent(area.y*100);
            clip.style.width=Length.Percent(area.width*100);clip.style.height=Length.Percent(area.height*100);
            apparitionLayer.Add(clip);
            VisualElement shadow = target.artwork == null ? new ShadowFigureElement() :
                new VisualElement { pickingMode = PickingMode.Ignore };
            if (target.artwork != null)
            {
                shadow.AddToClassList("fd-apparition-art");
                shadow.style.backgroundImage = new StyleBackground(target.artwork);
            }
            shadow.style.position = Position.Absolute;
            clip.Add(shadow);
            float started=Time.realtimeSinceStartup;
            Action<float> pose=t=>{
                shadow.style.opacity=Mathf.Clamp01(Mathf.Min(t/.12f,(1-t)/.18f)) * (staged ? .67f : 1);
                if(target.apparitionApproaches || target.apparitionRecedes){
                    float depth = target.apparitionRecedes ? 1 - t : t;
                    float width=Mathf.Lerp(28,100,depth),height=Mathf.Lerp(50,100,depth);
                    shadow.style.width=Length.Percent(width);shadow.style.height=Length.Percent(height);
                    shadow.style.left=Length.Percent((100-width)*.5f);shadow.style.top=Length.Percent(100-height);
                }else{
                    shadow.style.width=Length.Percent(46);shadow.style.height=Length.Percent(100);
                    shadow.style.left=Length.Percent(Mathf.Lerp(-46,100,t));shadow.style.top=0;
                }
            };
            pose(0);
            apparitionAnimation=root.schedule.Execute(()=>{
                if(version!=viewVersion){StopApparition();return;}
                float elapsed = Time.realtimeSinceStartup - started;
                float t=(elapsed-target.apparitionLeadIn)/target.apparitionSeconds;
                if (shade != null)
                    shade.style.opacity = Mathf.Min(Mathf.Clamp01(elapsed / target.apparitionLeadIn),
                        Mathf.Clamp01((1 - t) / .28f));
                if (t < 0) return;
                if(t>=1){
                    StopApparition();
                    // Staged cues are read before committing the one-shot event. A pause can interrupt and replay the cue.
                    if (staged && !CompleteApparition(target)) return;
                    if(!string.IsNullOrEmpty(target.afterApparition))Interact(target.afterApparition);
                }else pose(t);
            }).Every(16);
        }

        private bool CompleteApparition(AdventureHotspot target)
        {
            var result = session.Interact(target.id);
            if (!result.succeeded) return false;
            feedback = result.message;
            Show(CaseFileScreen.Hud);
            if(session.CurrentRoom.chapter<7)SoundInteraction(target,result,false);
            if (result.checkpoint) Save(false);
            return true;
        }

        private void StopApparition()
        {
            if(apparitionPlaying&&audioPlayer!=null)audioPlayer.StorySource.Stop();
            apparitionAnimation?.Pause();apparitionAnimation=null;
            apparitionLayer?.RemoveFromHierarchy();apparitionLayer=null;apparitionPlaying=false;
            screen?.RemoveFromClassList("fd-apparition-staged");
        }

        private void BuildInventory()
        {
            SetClass("s11-title", "TÚI ĐỒ"); Set("inv-meta", session.Story.State.inventory.Count + " vật phẩm");
            HideClass("s11-hints"); Hide("stats"); Hide("btn-combine"); Hide("btn-drop");
            var grid = screen.Q<VisualElement>("grid"); grid.Clear(); grid.pickingMode = PickingMode.Position;
            grid.style.height = 650;
            var scroll = new ScrollView(ScrollViewMode.Vertical); scroll.style.flexGrow = 1;
            var cells = new VisualElement(); cells.AddToClassList("fd-inventory-grid"); scroll.Add(cells); grid.Add(scroll);
            foreach (var entry in session.Story.State.inventory)
            {
                var local = entry; var item = content.Item(entry.id);
                var button = new Button(() => { inspectedItem = local.id; Sound("item-select"); UpdateInventoryDetail(); }) { name = "fd-item-" + entry.id };
                button.AddToClassList("s11-cell"); button.AddToClassList("s11-cell--full"); button.AddToClassList("fd-item");
                var image = new VisualElement(); image.AddToClassList("fd-item-image");
                if (item.icon != null) image.style.backgroundImage = new StyleBackground(item.icon);
                else if (item.id == "ITEM_SANDBOX_KEY" && keyIcon != null) image.style.backgroundImage = new StyleBackground(keyIcon);
                button.Add(image); Text(button, item.displayName, "fd-item-name"); cells.Add(button);
                BindItemHover(button, item.displayName);
            }
            if (session.Story.State.inventory.Count == 0) Text(cells, "Túi đang trống.\nVật phẩm nhặt được sẽ xuất hiện ở đây.", "fd-empty");
            if (!session.Story.State.inventory.Exists(x => x.id == inspectedItem))
                inspectedItem = session.Story.State.inventory.Count > 0 ? session.Story.State.inventory[0].id : null;
            BindButton("btn-equip", "CHỌN DÙNG", () => { if (inspectedItem != null && session.SelectItem(inspectedItem)) Sound("item-select"); Show(CaseFileScreen.Hud); });
            BindButton("btn-examine", "XEM KỸ", () =>
            {
                var item = content.Item(inspectedItem);
                if (item != null) InspectCarriedItem(item);
            });
            Navigation(true); UpdateInventoryDetail();
        }

        private void UpdateInventoryDetail()
        {
            var item = content.Item(inspectedItem);
            Set("detail-kicker", item == null ? "CHƯA CHỌN VẬT PHẨM" : "VẬT PHẨM ĐANG XEM");
            Set("detail-title", item?.displayName ?? "Túi trống");
            Set("detail-body", item?.purpose ?? "Hãy khám phá căn phòng để tìm vật phẩm.");
            var preview = screen.Q<VisualElement>("fd-item-preview");
            if (preview == null)
            {
                preview = new VisualElement { name = "fd-item-preview", pickingMode = PickingMode.Ignore };
                preview.AddToClassList("fd-detail-image");
                var body = screen.Q<Label>("detail-body");
                body.parent.Insert(body.parent.IndexOf(body), preview);
            }
            preview.style.backgroundImage = item != null && item.icon != null
                ? new StyleBackground(item.icon) : new StyleBackground(StyleKeyword.None);
            preview.style.display = item != null && item.icon != null ? DisplayStyle.Flex : DisplayStyle.None;
            screen.Q<Button>("btn-equip").SetEnabled(item != null);
            screen.Q<Button>("btn-examine").SetEnabled(item != null);
            screen.Query<Button>(className: "fd-item").ForEach(b => b.EnableInClassList("is-active", b.name == "fd-item-" + inspectedItem));
        }

        private void BuildJournal()
        {
            var visibleClues = session.Story.State.clues.FindAll(id =>
                id != "M1_NOTE_CLUE" || !content.contentId.StartsWith("fabricated-dawn-rush-four"));
            SetClass("s13-head__title", "SỔ MANH MỐI"); SetClass("s13-head__count", visibleClues.Count + " ĐÃ GHI");
            Hide("hints"); HideClass("s13-page__meta"); HideClass("s13-page__sign"); HideClass("s13-page__stamp");
            Set("page-form", "FABRICATED DAWN / GHI CHÉP"); Hide("page-title-2");
            var list = screen.Q<VisualElement>("doc-list"); list.Clear();
            if (content.journalPortrait != null)
            {
                var owner = new VisualElement();
                owner.AddToClassList("fd-journal-owner");
                AddArtwork(owner, content.journalPortrait, "fd-journal-owner-image");
                Text(owner, "Ghi chép của Nam", "fd-journal-owner-name");
                list.Add(owner);
            }
            var scroll = new ScrollView(ScrollViewMode.Vertical);
            scroll.style.height = content.journalPortrait == null ? 600 : 516;
            list.Add(scroll);
            AddInvestigationTasks(scroll);
            foreach (var id in visibleClues)
            {
                var clue = content.Clue(id); if (clue == null) continue;
                var button = Button(scroll, clue.title, () => { Sound("journal-page"); JournalPage(clue); }, "fd-document-button"); button.name = "fd-clue-" + id;
            }
            if (visibleClues.Count == 0)
            {
                Text(scroll, "Chưa có manh mối.\nCác tài liệu đã đọc sẽ được giữ trong sổ.", "fd-empty");
                Set("page-title-1", "Chưa có ghi chép"); screen.Q<ScrollView>("page-scroll").Clear();
            }
            else JournalPage(content.Clue(visibleClues[0]));
            BuildJournalMargin(scroll);
            Navigation(true);
        }

        private void JournalPage(ClueDefinition clue)
        {
            Set("page-title-1", clue.title); Set("journal-page-num", "ĐÃ LƯU TRONG SỔ");
            var page = screen.Q<ScrollView>("page-scroll"); page.Clear();
            Text(page, clue.body, "fd-journal-body");
            screen.Query<Label>(className: "s13-page__foot-item").ForEach(l => { if (l.name != "journal-page-num") l.text = "CUỘN ĐỂ ĐỌC"; });
        }

        private void BuildEnding()
        {
            if (session.Story.State.ending == StoryEnding.Good && session.CurrentRoom.endingBeats?.Length > 0)
            {
                BuildGoodEnding(session.CurrentRoom.endingBeats);
                return;
            }
            screen.Clear();
            if (content.horror != null && session.CurrentRoom.endingBeats?.Length > 0)
            {
                var beat = session.CurrentRoom.endingBeats[0];
                AddArtwork(screen, beat.background, "fd-room");
                PlayChapterCue(beat.cue);
            }
            var card = new VisualElement(); card.AddToClassList("fd-ending-card"); screen.Add(card);
            bool failed = session.Story.State.ending == StoryEnding.Bad;
            Text(card, failed ? "BAD END" : "KẾT THÚC THƯỜNG", "fd-ending-title");
            Text(card, session.CurrentRoom.title, "fd-dialogue-title");
            Text(card, session.CurrentRoom.description, "fd-dialogue-body");
            Text(card, campaign != null ? "FABRICATED DAWN" : "FABRICATED DAWN · DEMO 8 MÀN", "fd-caption");
            var retry = Button(card, "THỬ LẠI TỪ CHECKPOINT", () => { if (Load()) Show(CaseFileScreen.Hud); }, "fd-nav-button");
            retry.SetEnabled(saves.Exists);
            Button(card, "CHƠI LẠI TỪ ĐẦU", RestartGame, "fd-nav-button");
            Button(card, "VỀ MENU CHÍNH", () => Show(CaseFileScreen.MainMenu), "fd-nav-button");
        }

        private void BuildPause()
        {
            var room = session.CurrentRoom;
            var background = SceneBackground();
            var frozen = screen.Q<VisualElement>("frozen-view");
            frozen.style.backgroundImage = background != null ? new StyleBackground(background) : new StyleBackground(StyleKeyword.None);
            frozen.style.backgroundColor = room.placeholderColor;
            AddArtworkCorrection(frozen, background);
            AddSceneLighting(frozen, background);
            var preview = screen.Q<VisualElement>(className: "s10-still-art");
            if (preview != null)
            {
                preview.style.backgroundImage = background != null ? new StyleBackground(background) : new StyleBackground(StyleKeyword.None);
                preview.style.backgroundColor = room.placeholderColor;
                AddArtworkCorrection(preview, background);
                AddSceneLighting(preview, background);
                if (background == null) Text(preview, room.title + "\nHình tạm", "fd-preview-label");
            }
            SetClass("s10-title-line", "TẠM DỪNG"); SetClass("s10-file", "FABRICATED DAWN / TẠM DỪNG");
            SetClass("s10-elapsed", "Tiến độ đang được giữ nguyên");
            SetClass("s10-note", "Thời gian game đang dừng."); HideClass("s10-hints");
            var values = screen.Query<Label>(className: "s10-meta-value").ToList();
            string[] text = { session.CurrentRoom.title, campaign != null ? "CHAPTER " + session.CurrentRoom.chapter : "CẢNH THỬ", saves.Exists ? "ĐÃ CÓ CHECKPOINT" : "CHƯA LƯU" };
            for (int i = 0; i < values.Count && i < text.Length; i++) { values[i].text = text[i]; Vietnamese(values[i]); }
            var keys = screen.Query<Label>(className: "s10-meta-key").ToList();
            string[] labels = { "VỊ TRÍ", "CHẾ ĐỘ", "CHECKPOINT" };
            for (int i = 0; i < keys.Count && i < labels.Length; i++) { keys[i].text = labels[i]; Vietnamese(keys[i]); }
            Menu(1, "TIẾP TỤC", () => Show(CaseFileScreen.Hud));
            Menu(2, "LƯU CHECKPOINT", () => Save(true));
            Menu(3, "TẢI CHECKPOINT", () => { if (Load()) Show(CaseFileScreen.Hud); });
            Menu(4, "SỔ MANH MỐI", () => Show(CaseFileScreen.Journal));
            Menu(5, "VỀ MENU CHÍNH", () => Show(CaseFileScreen.MainMenu));
            Navigation(true);
            if(audioPlayer!=null)Button(screen.Q<VisualElement>(className:"fd-nav"),"Âm thanh",SoundSettings,"fd-nav-button");
            if (content.horror != null)
                Button(screen.Q<VisualElement>(className: "fd-nav"), "Âm thanh và hình ảnh", HorrorOptions, "fd-nav-button")
                    .name = "fd-horror-settings";
            Button(screen.Q<VisualElement>(className: "fd-nav"), "Tải bản dự phòng", () =>
            {
                try { saves.LoadBackup(session); chapterPreview = false; feedback = "Đã phục hồi checkpoint dự phòng."; Show(CaseFileScreen.Hud); }
                catch (Exception ex) when (ex is IOException || ex is ArgumentException || ex is UnauthorizedAccessException)
                { Message("Chưa tải được", ex.Message); }
            }, "fd-nav-button");
        }

        private void Navigation(bool close = false)
        {
            var nav = new VisualElement(); nav.AddToClassList("fd-nav"); screen.Add(nav);
            if (close) Button(nav, "Quay lại", () => Show(CaseFileScreen.Hud), "fd-nav-button");
            else
            {
                Button(nav, "Túi đồ", () => Show(CaseFileScreen.Inventory), "fd-nav-button");
                Button(nav, "Sổ manh mối", () => Show(CaseFileScreen.Journal), "fd-nav-button")
                    .SetEnabled(session.Encounter.Phase is not (EncounterPhase.Warning or EncounterPhase.Pursue or EncounterPhase.Caught));
                Button(nav, "Tạm dừng", () => Show(CaseFileScreen.Pause), "fd-nav-button");
            }
        }

        private void Dialogue()
        {
            var dialogue = session.ActiveDialogue;
            var transcript = documents?.Page(dialogue.documentId);
            var card = transcript == null ? Card(dialogue.speaker) : InvestigationCard(dialogue.speaker);
            overlay.AddToClassList("fd-talk-overlay"); card.AddToClassList("fd-talk-card");
            Text(card, (session.DialogueLine + 1) + " / " + dialogue.lines.Length, "fd-talk-progress");
            if (transcript != null) AddTranscript(card, transcript, session.DialogueLine);
            else
            {
                if (dialogue.illustrations != null && session.DialogueLine < dialogue.illustrations.Length &&
                    dialogue.illustrations[session.DialogueLine] != null)
                    AddArtwork(card, dialogue.illustrations[session.DialogueLine], "fd-investigation-memory-art");
                Text(card, dialogue.lines[session.DialogueLine], "fd-dialogue-body");
            }
            Button(card, session.DialogueLine + 1 == dialogue.lines.Length ? "Khép lại câu chuyện" : "Nói tiếp ›", () =>
            {
                session.AdvanceDialogue();
                CloseOverlay();
                if (session.ActiveDialogue != null) Dialogue();
                else
                {
                    feedback = session.CurrentRoom.id == "M1_READY" ? "Cả nhóm đã thống nhất. Chọn Chơi Vỗ Vai Ma để bắt đầu." : "Cuộc chuyện trò đã khép lại.";
                    Show(CaseFileScreen.Hud);
                    Save(false);
                    if (content.horror != null) StartHorror();
                }
            }, "fd-nav-button");
        }

        private void Message(string title, string body, Sprite artwork = null)
        {
            var card = Card(title); if (artwork != null) AddArtwork(card, artwork, "fd-detail-image"); Text(card, body, "fd-dialogue-body");
            Button(card, "Đóng", CloseOverlay, "fd-nav-button");
        }

        private VisualElement Card(string title)
        {
            ClearHorrorPresentation();
            CloseOverlay(); overlay = new VisualElement(); overlay.AddToClassList("fd-overlay"); screen.Add(overlay);
            var card = new VisualElement(); card.AddToClassList("fd-card"); overlay.Add(card);
            Text(card, title, "fd-dialogue-title"); return card;
        }

        private void CloseOverlay()
        {
            bool closed = overlay != null;
            overlay?.RemoveFromHierarchy();
            overlay = null;
            minigameOpen?.Close();
            minigameOpen = null;
            refreshAfterObservation = false;
            if (closed && content.horror != null)
                root.schedule.Execute(StartHorror);
        }

        private bool Save(bool notify, bool showError = true)
        {
            if (notify && session.Encounter.Active)
            {
                Message("Checkpoint", "Điểm lưu mới nằm ngoài đoạn truy đuổi. Có thể tải lại điểm lưu trước khi vào đây.");
                return false;
            }
            try
            {
                saves.Save(session);
                if(notify)Sound("save");
                if (notify) Message("Checkpoint", "Đã lưu toàn bộ tiến độ.");
                return true;
            }
            catch (Exception ex) when (ex is IOException || ex is ArgumentException || ex is UnauthorizedAccessException)
            {
                if (showError) Message("Chưa lưu được", ex.Message);
                return false;
            }
        }
        private bool Load()
        {
            try { saves.Load(session); ResetHorrorView(); ResetRitualPov(); Sound("load"); chapterPreview = false; feedback = "Đã tải toàn bộ trạng thái tại checkpoint."; return true; }
            catch (Exception ex) when (ex is IOException || ex is ArgumentException || ex is UnauthorizedAccessException)
            { Message("Chưa tải được", ex.Message); return false; }
        }
        private void SetPaused(bool value)
        {
            if (value == paused) return;
            if (value) { previousTimeScale = Time.timeScale; Time.timeScale = 0; }
            else Time.timeScale = previousTimeScale;
            paused = value;
            audioPlayer?.SetWorldPaused(value);
        }
        private void Hide(string name) { var e = screen.Q<VisualElement>(name); if (e != null) e.style.display = DisplayStyle.None; }
        private void HideClass(string cls) => screen.Query<VisualElement>(className: cls).ForEach(e => e.style.display = DisplayStyle.None);
        private void Set(string name, string value) { var l = screen.Q<Label>(name); if (l != null) { l.text = value; Vietnamese(l); } }
        private void SetClass(string cls, string value) => screen.Query<Label>(className: cls).ForEach(l => { l.text = value; Vietnamese(l); });
        private void Vietnamese(VisualElement e) => e.style.unityFontDefinition = FontDefinition.FromFont(bodyFont);
        private void AddArtwork(VisualElement parent, Sprite sprite, string cls)
        {
            var image = new VisualElement { pickingMode = PickingMode.Ignore };
            image.AddToClassList(cls);
            image.style.backgroundImage = new StyleBackground(sprite);
            parent.Add(image);
        }
        private Label Text(VisualElement parent, string text, string cls)
        { var l = new Label(text) { pickingMode = PickingMode.Ignore }; l.AddToClassList(cls); Vietnamese(l); parent.Add(l); return l; }
        private Button Button(VisualElement parent, string text, Action action, string cls)
        { var b = new Button(()=>{SoundButton(text);action?.Invoke();}) { text = text }; b.AddToClassList(cls); Vietnamese(b); parent.Add(b); return b; }
        private void Menu(int index, string text, Action action)
        {
            var button = screen.Q<Button>("menu-item-" + index.ToString("00"));
            if (button == null) return;
            var label = button.Q<Label>(className: CurrentScreen == CaseFileScreen.MainMenu ? "s01-menu-item__label" : "s10-menu-label");
            if (label != null) { label.text = text; Vietnamese(label); }
            button.clicked += ()=>{Sound("click");action();};
        }
        private void BindButton(string name, string text, Action action)
        {
            var button = screen.Q<Button>(name); if (button == null) return;
            var label = button.Q<Label>(className: "hcf-btn__label");
            if (label != null) { label.text = text; Vietnamese(label); }
            button.clicked += ()=>{Sound("click");action();};
        }
    }
}
