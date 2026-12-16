using System;
using UnityEngine;
using UnityEngine.UIElements;

namespace FabricatedDawn.CaseFile
{
    public sealed partial class CaseFileAdventureUI
    {
        private const float MinigameWidth = 1372;
        private const float MinigameHeight = 650;
        private const string MinigameHintsSetting = "BoxHints";
        private MinigameBase minigameOpen;

        private void ShowMinigame(MinigameBase game, string title)
        {
            switch (game)
            {
                case WoodBoxMinigame box: ShowWoodBox(box, title); break;
                case LockPickMinigame cabinet: ShowLockPick(cabinet, title); break;
                default:
                    game.Close();
                    Message(title, "Chưa xem được cơ cấu này.");
                    break;
            }
        }

        private (VisualElement work, Label message, Action<string> refreshHints) BeginMinigame(
            MinigameBase game, string title, string cardName, string prefix)
        {
            var card = Card(title);
            card.name = cardName;
            card.AddToClassList("fd-box-card");
            overlay.AddToClassList("fd-box-overlay");
            minigameOpen = game;

            var work = new VisualElement { name = prefix + "-work" };
            work.AddToClassList("fd-box-work");
            card.Add(work);
            var footer = new VisualElement();
            footer.AddToClassList("fd-box-footer");
            card.Add(footer);
            Button(footer, "Quay lại cảnh", () => CloseMinigame(), "fd-nav-button").name = prefix + "-back";
            var offerHelp = new Toggle("Gợi ý")
            {
                name = prefix + "-help-toggle", value = ReadHorrorSetting(MinigameHintsSetting, 0) > 0
            };
            offerHelp.AddToClassList("fd-box-help-toggle");
            Vietnamese(offerHelp);
            footer.Add(offerHelp);
            var hint = Button(footer, "", null, "fd-nav-button");
            hint.name = prefix + "-hint";
            var message = Text(footer, "", "fd-box-message");
            message.name = prefix + "-message";
            int hintLevel = 1;
            string prompt = "";
            hint.clicked += () =>
            {
                if (!offerHelp.value || game.HintCount == 0) return;
                message.text = game.Hint(hintLevel);
                if (hintLevel < game.HintCount) hintLevel++;
                UpdateHintVisibility();
            };
            offerHelp.RegisterValueChangedCallback(change =>
            {
                WriteHorrorSetting(MinigameHintsSetting, change.newValue ? 1 : 0);
                UpdateHintVisibility();
                if (!change.newValue) message.text = prompt;
            });
            return (work, message, RefreshHints);

            void RefreshHints(string stagePrompt)
            {
                prompt = stagePrompt;
                hintLevel = 1;
                message.text = prompt;
                UpdateHintVisibility();
            }

            void UpdateHintVisibility()
            {
                offerHelp.style.display = game.HintCount > 0 ? DisplayStyle.Flex : DisplayStyle.None;
                hint.style.display = game.HintCount > 0 && offerHelp.value ? DisplayStyle.Flex : DisplayStyle.None;
                hint.text = $"Gợi ý {hintLevel}/{game.HintCount}";
            }
        }

        private void CloseMinigame(bool presentHorror = true)
        {
            bool save = minigameOpen?.HasChanges == true;
            Show(CaseFileScreen.Hud);
            if (save) Save(false);
            if (presentHorror) StartHorror();
        }

        private void SaveMinigame(Label message)
        {
            if (Save(false, showError: false)) minigameOpen?.MarkSaved();
            else message.text = "Chưa lưu được. Game sẽ thử lại khi bạn quay về phòng.";
        }

        private void KnockMinigamePiece(VisualElement target, AudioClip cue, bool horizontal = true)
        {
            PlayChapterCue(cue);
            if (ReducedHorror) return;
            MoveMinigamePiece(target, horizontal ? 4 : 0, horizontal ? 0 : 4);
            target.schedule.Execute(() => MoveMinigamePiece(target, 0, 0)).StartingIn(95);
        }

        private static VisualElement MinigamePiece(VisualElement parent, Sprite sprite, Rect bounds, string name)
        {
            var piece = new VisualElement { name = name, pickingMode = PickingMode.Ignore };
            piece.AddToClassList("fd-box-piece");
            if (sprite != null) piece.style.backgroundImage = new StyleBackground(sprite);
            PlaceMinigameElement(piece, bounds);
            parent.Add(piece);
            return piece;
        }

        private static Button MinigameControl(VisualElement parent, Rect bounds, string name, string tooltip, Action action)
        {
            var button = new Button(action) { name = name, tooltip = tooltip };
            button.AddToClassList("fd-box-control");
            PlaceMinigameElement(button, bounds);
            parent.Add(button);
            return button;
        }

        private static void PlaceMinigameElement(VisualElement element, Rect bounds)
        {
            element.style.position = Position.Absolute;
            element.style.left = bounds.x;
            element.style.top = bounds.y;
            element.style.width = bounds.width;
            element.style.height = bounds.height;
        }

        private static void MoveMinigamePiece(VisualElement element, float x, float y) =>
            element.style.translate = new Translate(x, y, 0);

        private static void MinigameDrag(VisualElement target, VisualElement space, Action<Vector2> move,
            Action<Vector2> release, Action cancel)
        {
            int pointer = -1;
            Vector2 start = Vector2.zero;
            target.RegisterCallback<PointerDownEvent>(evt =>
            {
                if (evt.target != target || evt.button != 0 || pointer >= 0) return;
                pointer = evt.pointerId;
                start = space.WorldToLocal(evt.position);
                target.CapturePointer(pointer);
                evt.StopPropagation();
            });
            target.RegisterCallback<PointerMoveEvent>(evt =>
            {
                if (pointer != evt.pointerId) return;
                move(space.WorldToLocal(evt.position) - start);
                evt.StopPropagation();
            });
            target.RegisterCallback<PointerUpEvent>(evt =>
            {
                if (pointer != evt.pointerId) return;
                int active = pointer;
                pointer = -1;
                target.ReleasePointer(active);
                release(space.WorldToLocal(evt.position) - start);
                evt.StopPropagation();
            });
            target.RegisterCallback<PointerCaptureOutEvent>(evt =>
            {
                if (pointer != evt.pointerId) return;
                pointer = -1;
                cancel();
            });
        }
    }
}
