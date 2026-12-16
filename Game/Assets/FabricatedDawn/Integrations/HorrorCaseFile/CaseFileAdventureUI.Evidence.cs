using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.UIElements;

namespace FabricatedDawn.CaseFile
{
    public sealed partial class CaseFileAdventureUI
    {
        private bool refreshAfterObservation;

        private void CloseInvestigation()
        {
            if (refreshAfterObservation) Show(CaseFileScreen.Hud);
            else CloseOverlay();
            if (content.horror != null) StartHorror();
        }

        private VisualElement InvestigationCard(string title)
        {
            var card = Card(title);
            card.AddToClassList("fd-investigation-card");
            return card;
        }

        private void ShowExamination(string hotspotId, string title, AdventureExamination examination)
        {
            var card = InvestigationCard(title);
            if (documents != null)
            {
                card.AddToClassList("fd-wide-document");
                overlay.AddToClassList("fd-paper-reader");
            }
            Text(card, examination.introduction, "fd-investigation-intro");
            var tabs = new VisualElement();
            tabs.AddToClassList("fd-investigation-toolbar");
            card.Add(tabs);

            var work = new VisualElement();
            work.AddToClassList("fd-investigation-work");
            card.Add(work);
            var viewer = new VisualElement();
            viewer.AddToClassList("fd-investigation-viewer");
            work.Add(viewer);
            var details = new ScrollView(ScrollViewMode.Vertical);
            details.AddToClassList("fd-investigation-paper");
            work.Add(details);

            var footer = new VisualElement();
            footer.AddToClassList("fd-investigation-toolbar");
            card.Add(footer);
            var zoom = Button(footer, "Phóng to", null, "fd-investigation-button");
            zoom.name = "fd-observation-zoom";
            if (documents != null) AddReadingSize(footer, details);
            Button(footer, "Quay lại", CloseInvestigation, "fd-investigation-button").name = "fd-observation-close";

            var tabsByIndex = new Button[examination.surfaces.Length];
            for (int i = 0; i < tabsByIndex.Length; i++)
            {
                int index = i;
                tabsByIndex[i] = Button(tabs, examination.surfaces[i].label, () => OpenSurface(index), "fd-investigation-button");
                tabsByIndex[i].name = "fd-observation-surface-" + i;
            }
            VisualElement picture = null;
            bool enlarged = false;
            zoom.clicked += () =>
            {
                enlarged = !enlarged;
                picture.style.scale = new Scale(Vector2.one * (enlarged ? 1.45f : 1));
                zoom.text = enlarged ? "Thu nhỏ" : "Phóng to";
            };
            OpenSurface(0);

            void OpenSurface(int index)
            {
                var surface = examination.surfaces[index];
                var document = documents?.Page(surface.documentId);
                for (int tab = 0; tab < tabsByIndex.Length; tab++)
                    tabsByIndex[tab].EnableInClassList("fd-investigation-selected", tab == index);

                viewer.Clear();
                details.Clear();
                picture = new VisualElement { name = "fd-observation-artwork" };
                picture.AddToClassList("fd-investigation-picture");
                viewer.Add(picture);
                if (surface.artwork != null) picture.style.backgroundImage = new StyleBackground(surface.artwork);
                enlarged = false;
                zoom.text = "Phóng to";
                zoom.SetEnabled(surface.artwork != null);

                var parts = new VisualElement();
                parts.AddToClassList("fd-investigation-toolbar");
                details.Add(parts);
                var copy = new VisualElement();
                copy.AddToClassList("fd-investigation-excerpt");
                details.Add(copy);
                if (document != null)
                {
                    Text(details, document.heading, "fd-document-heading");
                    ReadablePage(details, document, document.body);
                }
                else if (surface.observations.Length > 0)
                    Text(copy, "Xem từng chỗ trên vật.", "fd-investigation-muted");

                foreach (var observation in surface.observations)
                {
                    string clueId = observation.clueId;
                    var part = Button(parts, observation.label, () => Read(observation), "fd-investigation-button");
                    part.name = "fd-observe-" + clueId;
                    part.EnableInClassList("fd-investigation-saved", session.Story.State.clues.Contains(clueId));
                    var area = observation.target;
                    if (document != null || area.width <= 0 || area.height <= 0) continue;
                    var marker = Button(picture, "", () => Read(observation), "fd-inspection-marker");
                    marker.tooltip = observation.label;
                    marker.style.left = Length.Percent(100 * area.x);
                    marker.style.top = Length.Percent(100 * area.y);
                    marker.style.width = Length.Percent(100 * area.width);
                    marker.style.height = Length.Percent(100 * area.height);
                }

                void Read(AdventureObservation observation)
                {
                    copy.Clear();
                    session.Horror.Signal(HorrorTrigger.Observation, observation.clueId);
                    var clue = content.Clue(observation.clueId);
                    Text(copy, clue.title, "fd-investigation-heading");
                    var excerpt = Text(copy, clue.body, "fd-investigation-copy");
                    excerpt.name = "fd-observation-copy";
                    if (documents != null)
                    {
                        excerpt.AddToClassList("fd-document-copy");
                        excerpt.style.fontSize = ReadingSize;
                    }
                    bool saved = session.Story.State.clues.Contains(clue.id);
                    var note = Button(copy, saved ? "Đã ghi vào sổ" : "Ghi vào sổ", null, "fd-investigation-button");
                    note.name = "fd-observation-note";
                    note.SetEnabled(!saved);
                    var status = Text(copy, "", "fd-investigation-muted");
                    note.clicked += () =>
                    {
                        var result = session.RecordObservation(hotspotId, clue.id);
                        status.text = result.message;
                        if (!result.succeeded) return;
                        refreshAfterObservation = true;
                        note.text = "Đã ghi vào sổ";
                        note.SetEnabled(false);
                        parts.Q<Button>("fd-observe-" + clue.id)?.AddToClassList("fd-investigation-saved");
                        PlayChapterCue(result.cue);
                        if (result.checkpoint) Save(false);
                    };
                }
            }
        }

        private void ShowEvidencePuzzle(string hotspotId, string title, AdventureEvidencePuzzle puzzle)
        {
            var card = InvestigationCard(title);
            Text(card, puzzle.prompt, "fd-investigation-intro");
            bool investigationChapter = documents != null && session.CurrentRoom.chapter is 7 or 8;
            var workspace = new VisualElement();
            workspace.AddToClassList("fd-investigation-work");
            card.Add(workspace);
            var conclusion = new ScrollView(ScrollViewMode.Vertical);
            conclusion.AddToClassList("fd-investigation-paper");
            workspace.Add(conclusion);
            if (puzzle.artwork != null) AddArtwork(conclusion, puzzle.artwork, "fd-investigation-board-art");

            int limit = puzzle.answer.Length;
            var selection = Text(conclusion, "", "fd-investigation-muted");
            selection.name = "fd-evidence-selection";
            var chosen = new List<AdventureEvidenceOption>();
            var options = new List<Button>();
            var links = puzzle.links ?? Array.Empty<AdventureEvidenceLink>();
            var sources = new string[links.Length];
            var pinned = new Label[links.Length];
            var sourceButtons = new List<Button>[links.Length];

            var footer = new VisualElement();
            footer.AddToClassList("fd-investigation-toolbar");
            var submit = Button(footer, "Đối chiếu", null, "fd-investigation-button");
            submit.name = "fd-evidence-submit";
            var reset = Button(footer, "Chọn lại", null, "fd-investigation-button");
            reset.name = "fd-evidence-reset";

            var status = Text(card, "", "fd-investigation-status");
            status.name = "fd-evidence-status";
            foreach (var option in puzzle.options)
            {
                var button = Button(conclusion, option.label, () =>
                {
                    if (limit == 1) chosen.Clear();
                    if (!chosen.Remove(option) && chosen.Count < limit) chosen.Add(option);
                    status.text = "";
                    Refresh();
                }, "fd-investigation-button");
                button.name = "fd-evidence-option-" + option.id;
                options.Add(button);
            }

            card.Add(footer);
            if (links.Length > 0)
            {
                var notebook = new ScrollView(ScrollViewMode.Vertical);
                notebook.AddToClassList("fd-investigation-paper");
                workspace.Add(notebook);
                Text(notebook, "TRÍCH TỪ SỔ MANH MỐI", "fd-investigation-heading");
                for (int i = 0; i < links.Length; i++)
                {
                    int index = i;
                    Text(notebook, links[i].question, "fd-investigation-heading");
                    var candidates = new VisualElement();
                    candidates.AddToClassList("fd-investigation-toolbar");
                    notebook.Add(candidates);
                    sourceButtons[i] = new List<Button>();
                    foreach (var clueId in links[i].candidates.Where(session.Story.State.clues.Contains))
                    {
                        var clue = content.Clue(clueId);
                        var button = Button(candidates, clue.title, () =>
                        {
                            sources[index] = clueId;
                            status.text = "";
                            Refresh();
                        }, "fd-investigation-button");
                        button.AddToClassList("fd-investigation-source");
                        button.name = "fd-evidence-source-" + i + "-" + clueId;
                        button.userData = clueId;
                        sourceButtons[i].Add(button);
                    }
                    pinned[i] = Text(notebook, "", "fd-investigation-quote");
                    pinned[i].name = "fd-evidence-quote-" + i;
                }
            }

            submit.clicked += () =>
            {
                var result = session.SubmitEvidence(hotspotId, chosen.Select(option => option.id).ToArray(), sources);
                if (result.succeeded) ApplyInteraction(hotspotId, result);
                else status.text = result.message;
            };
            reset.clicked += () =>
            {
                chosen.Clear();
                Array.Clear(sources, 0, sources.Length);
                status.text = "";
                Refresh();
            };
            if (puzzle.hints?.Length > 0)
            {
                int level = 0;
                var hint = Button(footer, "Gợi ý 1/" + puzzle.hints.Length, null, "fd-investigation-button");
                hint.name = "fd-evidence-hint";
                hint.clicked += () =>
                {
                    status.text = puzzle.hints[level];
                    if (level + 1 >= puzzle.hints.Length) return;
                    level++;
                    hint.text = "Gợi ý " + (level + 1) + "/" + puzzle.hints.Length;
                };
            }
            else if (!string.IsNullOrWhiteSpace(puzzle.hint))
                Button(footer, "Gợi ý", () => status.text = puzzle.hint, "fd-investigation-button").name = "fd-evidence-hint";
            Button(footer, "Quay lại", CloseInvestigation, "fd-investigation-button").name = "fd-evidence-close";
            Refresh();

            void Refresh()
            {
                if (limit == 1 && !investigationChapter)
                    selection.text = "Chọn một phương án.";
                else if (chosen.Count != 0)
                    selection.text = string.Join("\n", chosen.Select((option, index) =>
                        limit == 1 ? $"Nam đang nghĩ: {option.label}" : $"{index + 1}. {option.label}"));
                else if (limit > 1)
                    selection.text = investigationChapter ? $"Chọn {limit} bước theo thứ tự. Có thể xem lại ghi chép bên cạnh." :
                        $"Chọn {limit} thẻ theo thứ tự.";
                else
                    selection.text = links.Length > 0 ? "Chọn cách giải thích và tìm đoạn ghi chép ủng hộ nó." :
                        "So các lựa chọn với những gì Nam đã thấy.";
                for (int index = 0; index < options.Count; index++)
                {
                    bool selected = chosen.Contains(puzzle.options[index]);
                    options[index].EnableInClassList("fd-investigation-selected", selected);
                    options[index].SetEnabled(limit == 1 || selected || chosen.Count < limit);
                }
                for (int i = 0; i < sources.Length; i++)
                {
                    pinned[i].text = sources[i] == null
                        ? investigationChapter ? "Chọn đoạn ghi chép trả lời câu hỏi này." : "Chưa gắn nguồn."
                        : content.Clue(sources[i]).body;
                    foreach (var button in sourceButtons[i])
                        button.EnableInClassList("fd-investigation-selected", (string)button.userData == sources[i]);
                }
                submit.SetEnabled(chosen.Count == limit && sources.All(id => id != null));
                reset.SetEnabled(chosen.Count > 0 || sources.Any(id => id != null));
            }
        }
    }
}
