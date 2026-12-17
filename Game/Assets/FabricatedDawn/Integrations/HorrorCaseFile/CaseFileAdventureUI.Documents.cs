using UnityEngine;
using UnityEngine.UIElements;

namespace FabricatedDawn.CaseFile
{
    public sealed partial class CaseFileAdventureUI
    {
        private InvestigationDocuments documents;
        private Font typedFont;
        private static Texture2D contactShadow;
        private const float NormalReadingSize = 31;
        private float ReadingSize => NormalReadingSize + 6 * Mathf.Round(ReadHorrorSetting("ReadingSize", 0));

        private Label ReadablePage(VisualElement host, InvestigationDocument page, string body)
        {
            var text = Text(host, body, "fd-document-copy");
            text.name = "fd-document-copy";
            text.enableRichText = false;
            text.style.fontSize = ReadingSize;
            bool written = page.script is "hand" or "quick";
            var font = written
                ? content.investigationHandwriting ?? bodyFont
                : (typedFont ??= AvailableFont("Consolas", bodyFont));
            text.style.unityFontDefinition = FontDefinition.FromFont(font);
            if (page.script == "quick" || written && font == bodyFont)
                text.style.unityFontStyleAndWeight = FontStyle.Italic;
            return text;
        }

        private static Font AvailableFont(string family, Font fallback)
        {
#if UNITY_WEBGL && !UNITY_EDITOR
            return fallback;
#else
            if (System.Array.IndexOf(Font.GetOSInstalledFontNames(), family) < 0) return fallback;
            var font = Font.CreateDynamicFontFromOSFont(family, 32);
            foreach (char glyph in "ẮằặẤầậẾệểỄỵửởổộượăơđĐềữễò")
            {
                if (font.HasCharacter(glyph)) continue;
                Destroy(font);
                return fallback;
            }
            return font;
#endif
        }

        private void AddReadingSize(VisualElement parent, VisualElement readingArea)
        {
            var size = Button(parent, ReadingSizeLabel(), null, "fd-investigation-button");
            size.name = "fd-document-text-size";
            size.clicked += () =>
            {
                int level = Mathf.RoundToInt(ReadHorrorSetting("ReadingSize", 0));
                WriteHorrorSetting("ReadingSize", (level + 1) % 3);
                size.text = ReadingSizeLabel();
                readingArea.Query<Label>(className: "fd-document-copy").ForEach(label => label.style.fontSize = ReadingSize);
            };
        }

        private string ReadingSizeLabel() => "Cỡ chữ · " + Mathf.RoundToInt(100 * ReadingSize / NormalReadingSize) + "%";

        private void AddTranscript(VisualElement card, InvestigationDocument page, int index)
        {
            card.AddToClassList("fd-wide-document");
            overlay.AddToClassList("fd-paper-reader");
            var scroll = new ScrollView(ScrollViewMode.Vertical);
            scroll.AddToClassList("fd-transcript");
            card.Add(scroll);
            Text(scroll, page.heading, "fd-document-heading");
            ReadablePage(scroll, page, page.transcript[index]);
            AddReadingSize(card, scroll);
        }

        private void AddInvestigationTasks(ScrollView list)
        {
            if (documents == null) return;
            var task = Button(list, "Nhiệm vụ", () =>
            {
                Set("page-title-1", "Việc đang làm");
                Set("journal-page-num", "NHIỆM VỤ");
                var page = screen.Q<ScrollView>("page-scroll");
                page.Clear();
                Text(page, ObjectiveForView(), "fd-journal-task");
                var state = session.Story.State;
                var rows = System.Array.FindAll(documents.questions, entry =>
                    entry.chapter == session.CurrentRoom.chapter &&
                    (string.IsNullOrEmpty(entry.afterClue) || state.clues.Contains(entry.afterClue)) &&
                    (string.IsNullOrEmpty(entry.afterPuzzle) || state.solvedPuzzles.Contains(entry.afterPuzzle)));
                DrawQuestions("Đã biết", true);
                DrawQuestions("Chưa biết", false);

                void DrawQuestions(string title, bool known)
                {
                    Text(page, title, "fd-journal-section");
                    bool any = false;
                    foreach (var row in rows)
                    {
                        bool resolved = state.clues.Contains(row.resolvedByClue) || state.solvedPuzzles.Contains(row.resolvedByPuzzle);
                        if (resolved != known) continue;
                        Text(page, known ? row.recorded : row.question, "fd-journal-body");
                        any = true;
                    }
                    if (!any) Text(page, "—", "fd-journal-body");
                }
            }, "fd-document-button");
            task.name = "fd-journal-tasks";
        }

        private void BindItemHover(Button button, string name)
        {
            if (documents == null && !UsesChapter56Art) return;
            button.tooltip = name;
            var label = new Label(name) { pickingMode = PickingMode.Ignore };
            label.AddToClassList("fd-item-tooltip");
            Vietnamese(label);
            bool over = false;
            bool focused = false;
            button.RegisterCallback<PointerEnterEvent>(_ => { over = true; Refresh(); });
            button.RegisterCallback<PointerLeaveEvent>(_ => { over = false; Refresh(); });
            button.RegisterCallback<FocusEvent>(_ => { focused = true; Refresh(); });
            button.RegisterCallback<BlurEvent>(_ => { focused = false; Refresh(); });
            button.RegisterCallback<DetachFromPanelEvent>(_ => label.RemoveFromHierarchy());

            void Refresh()
            {
                if (!(over || focused))
                {
                    label.RemoveFromHierarchy();
                    return;
                }
                if (label.parent != null) return;
                var position = screen.WorldToLocal(button.worldBound.center);
                label.style.left = Mathf.Clamp(position.x - 146, 28, 1598);
                label.style.top = Mathf.Max(30, screen.WorldToLocal(button.worldBound.min).y - 46);
                screen.Add(label);
            }
        }

        private static void AddContactShadow(VisualElement stage, Sprite sprite, Rect box, Rect contact = default)
        {
            if (contactShadow == null)
            {
                const int size = 64;
                contactShadow = new Texture2D(size, size, TextureFormat.RGBA32, false);
                contactShadow.hideFlags = HideFlags.HideAndDontSave;
                var pixels = new Color32[size * size];
                for (int y = 0; y < size; y++)
                    for (int x = 0; x < size; x++)
                    {
                        var uv = new Vector2((x + .5f) * 2 / size - 1, (y + .5f) * 2 / size - 1);
                        float density = Mathf.Clamp01(1 - uv.sqrMagnitude);
                        pixels[y * size + x] = new Color32(33, 31, 24, (byte)(98 * density * density));
                    }
                contactShadow.SetPixels32(pixels);
                contactShadow.Apply(false, true);
            }

            float aspect = sprite.rect.width / sprite.rect.height * 1080 / 1920;
            float height = Mathf.Min(box.height, box.width / aspect);
            float width = height * aspect;
            if (contact.width <= 0)
                contact = new Rect(box.center.x - .48f * width, box.center.y + .39f * height, width,
                    Mathf.Min(.021f, height * .31f));
            var shadow = new VisualElement { pickingMode = PickingMode.Ignore };
            shadow.AddToClassList("fd-contact-shadow");
            shadow.style.backgroundImage = new StyleBackground(contactShadow);
            shadow.style.left = Length.Percent(100 * contact.x);
            shadow.style.top = Length.Percent(100 * contact.y);
            shadow.style.width = Length.Percent(100 * contact.width);
            shadow.style.height = Length.Percent(100 * contact.height);
            stage.Add(shadow);
        }

        private void InspectCarriedItem(ItemDefinition item)
        {
            if (documents == null)
            {
                Message(item.displayName, item.purpose);
                return;
            }
            var page = System.Array.Find(documents.pages, candidate => candidate.inventoryItem == item.id);
            if (page == null)
            {
                Message(item.displayName, item.purpose, item.icon);
                return;
            }
            var card = InvestigationCard(item.displayName);
            card.AddToClassList("fd-wide-document");
            overlay.AddToClassList("fd-paper-reader");
            var scroll = new ScrollView(ScrollViewMode.Vertical);
            scroll.AddToClassList("fd-transcript");
            card.Add(scroll);
            Text(scroll, page.heading, "fd-document-heading");
            ReadablePage(scroll, page, page.body);
            var actions = new VisualElement();
            actions.AddToClassList("fd-investigation-toolbar");
            card.Add(actions);
            AddReadingSize(actions, scroll);
            Button(actions, "Đóng", CloseOverlay, "fd-nav-button");
        }
    }
}
