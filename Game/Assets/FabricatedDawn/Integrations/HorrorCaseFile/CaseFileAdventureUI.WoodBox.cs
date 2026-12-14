using System;
using UnityEngine;
using UnityEngine.UIElements;

namespace FabricatedDawn.CaseFile
{
    public sealed partial class CaseFileAdventureUI
    {
        private const float BoxWorkWidth = 1372;
        private const float BoxWorkHeight = 650;
        private WoodBoxDefinition woodBoxOpen;
        private bool woodBoxChanged;

        private void ShowWoodBox(WoodBoxDefinition box, string title)
        {
            var card = Card(title);
            card.name = "fd-wood-box";
            card.AddToClassList("fd-box-card");
            overlay.AddToClassList("fd-box-overlay");
            woodBoxOpen = box;
            woodBoxChanged = false;

            var work = new VisualElement { name = "fd-box-work" };
            work.AddToClassList("fd-box-work");
            card.Add(work);
            var footer = new VisualElement();
            footer.AddToClassList("fd-box-footer");
            card.Add(footer);
            Button(footer, "Quay lại cảnh", CloseWoodBox, "fd-nav-button").name = "fd-box-back";
            var offerHelp = new Toggle("Gợi ý") { name = "fd-box-help-toggle", value = ReadHorrorSetting("BoxHints", 0) > 0 };
            offerHelp.AddToClassList("fd-box-help-toggle");
            Vietnamese(offerHelp);
            footer.Add(offerHelp);
            var hint = Button(footer, "Gợi ý 1/3", null, "fd-nav-button");
            hint.name = "fd-box-hint";
            var message = Text(footer, "", "fd-box-message");
            message.name = "fd-box-message";
            int hintLevel = 0;
            hint.clicked += () =>
            {
                if (!offerHelp.value) return;
                var hints = session.WoodBoxProgress.stage switch
                {
                    WoodBoxStage.Sliding => box.slidingHints,
                    WoodBoxStage.Petals => box.petalHints,
                    _ => box.inspectHints
                };
                message.text = hints[hintLevel];
                if (hintLevel < hints.Length - 1) hintLevel++;
                hint.text = "Gợi ý " + (hintLevel + 1) + "/" + hints.Length;
            };
            offerHelp.RegisterValueChangedCallback(change =>
            {
                WriteHorrorSetting("BoxHints", change.newValue ? 1 : 0);
                hint.style.display = change.newValue ? DisplayStyle.Flex : DisplayStyle.None;
                if (!change.newValue) message.text = StagePrompt();
            });
            Render();

            string StagePrompt() => session.WoodBoxProgress.stage switch
            {
                WoodBoxStage.Inspect => "Kéo hộp để xoay · Lăn chuột để nhìn gần",
                WoodBoxStage.Open => "Cuốn sổ của bé.",
                _ => ""
            };

            void Render()
            {
                work.Clear();
                work.SetEnabled(true);
                hintLevel = 0;
                hint.text = "Gợi ý 1/3";
                bool canHelp = session.WoodBoxProgress.stage != WoodBoxStage.Open;
                offerHelp.style.display = canHelp ? DisplayStyle.Flex : DisplayStyle.None;
                hint.style.display = canHelp && offerHelp.value ? DisplayStyle.Flex : DisplayStyle.None;
                message.text = StagePrompt();
                switch (session.WoodBoxProgress.stage)
                {
                    case WoodBoxStage.Inspect: Inspect(); break;
                    case WoodBoxStage.Sliding: Slide(); break;
                    case WoodBoxStage.Petals: Inlay(); break;
                    case WoodBoxStage.Open: Reward(); break;
                }
            }

            void Inspect()
            {
                var progress = session.WoodBoxProgress;
                var turntable = BoxPiece(work, null, BoxPropBounds(), "fd-box-turntable");
                var picture = BoxPiece(turntable, box.views[progress.view],
                    new Rect(0, 0, 720, 570), "fd-box-view");
                picture.pickingMode = PickingMode.Position;
                picture.AddToClassList("fd-box-grip");
                float zoom = 1;
                picture.RegisterCallback<WheelEvent>(evt =>
                {
                    zoom = Mathf.Clamp(zoom - evt.delta.y * .055f, 1, 1.48f);
                    picture.style.scale = new Scale(Vector2.one * zoom);
                    evt.StopPropagation();
                });
                BoxDrag(picture, work,
                    delta => TranslateBox(picture, Mathf.Clamp(delta.x, -140, 140) * .28f, 0),
                    delta =>
                    {
                        TranslateBox(picture, 0, 0);
                        if (Mathf.Abs(delta.x) < 55) return;
                        int turn = delta.x > 0 ? 1 : -1;
                        if (!session.TurnWoodBox((progress.view + turn + box.views.Length) % box.views.Length)) return;
                        woodBoxChanged = true;
                        PlayChapterCue(box.turnCue);
                        Render();
                    },
                    () => TranslateBox(picture, 0, 0));

                if (progress.view == 0)
                {
                    BoxControl(picture, SurfaceBox(box.latchHit, 720, 570), "fd-box-latch", "Tấm khóa đồng", () =>
                    {
                        if (!session.OpenWoodBoxLatch())
                        {
                            message.text = "Tấm đồng vẫn mắc.";
                            Knock(picture, box.caughtCue);
                            return;
                        }
                        woodBoxChanged = true;
                        PlayChapterCue(box.metalCue);
                        Render();
                    });
                }
                else if (progress.view == box.views.Length - 1)
                {
                    var mark = BoxControl(picture, SurfaceBox(box.markHit, 720, 570), "fd-box-mark",
                        "Mũi tên dưới đáy", () =>
                        {
                            if (session.ExamineWoodBoxMark()) woodBoxChanged = true;
                            message.text = box.exitsLeft ? "Mũi tên khắc chỉ sang trái." : "Mũi tên khắc chỉ sang phải.";
                            PlayChapterCue(box.turnCue);
                            picture.Q("fd-box-mark").AddToClassList("fd-box-mark-seen");
                        });
                    if (progress.markSeen) mark.AddToClassList("fd-box-mark-seen");
                }
            }

            void Slide()
            {
                float cell = Mathf.Min(670f / box.columns, 480f / box.rows);
                float width = box.columns * cell, height = box.rows * cell;
                var origin = new Vector2((BoxWorkWidth - width) / 2, (BoxWorkHeight - height) / 2);
                BoxPiece(work, box.frame, new Rect(origin.x - 44, origin.y - 61, width + 88, height + 74),
                    "fd-box-rails-frame").AddToClassList("fd-box-stretch");
                for (int row = 1; row < box.rows; row++)
                    BoxGroove(work, new Rect(origin.x, origin.y + cell * row, width, 3));
                for (int column = 1; column < box.columns; column++)
                    BoxGroove(work, new Rect(origin.x + cell * column, origin.y, 3, height));
                for (int i = 0; i < box.rails.Length; i++)
                {
                    int index = i;
                    var rail = box.rails[index];
                    int start = session.WoodBoxProgress.positions[index];
                    var bounds = rail.horizontal
                        ? new Rect(origin.x + start * cell + 5, origin.y + rail.line * cell + 5, rail.length * cell - 10, cell - 10)
                        : new Rect(origin.x + rail.line * cell + 5, origin.y + start * cell + 5, cell - 10, rail.length * cell - 10);
                    bool main = index == box.mainRail;
                    var piece = BoxPiece(work, main ? null : rail.sprite, bounds, "fd-box-rail-" + index);
                    if (main)
                        BoxPiece(piece, rail.sprite, new Rect(0, (bounds.height - 43) * .5f, bounds.width, 43), null)
                            .AddToClassList("fd-box-stretch");
                    else piece.AddToClassList("fd-box-stretch");
                    piece.AddToClassList("fd-box-grip");
                    piece.pickingMode = PickingMode.Position;
                    piece.tooltip = main ? "Thanh đồng có hõm tay" : "Thanh trượt";
                    Vector2Int limits = session.WoodBoxRailRange(index);
                    BoxDrag(piece, work, delta =>
                    {
                        float distance = rail.horizontal ? delta.x : delta.y;
                        float travel = Mathf.Clamp(distance, (limits.x - start) * cell, (limits.y - start) * cell);
                        TranslateBox(piece, rail.horizontal ? travel : 0, rail.horizontal ? 0 : travel);
                    }, delta =>
                    {
                        float distance = rail.horizontal ? delta.x : delta.y;
                        var result = session.SlideWoodBoxRail(index, start + Mathf.RoundToInt(distance / cell));
                        if (result is WoodBoxMove.Moved or WoodBoxMove.Released)
                        {
                            woodBoxChanged = true;
                            PlayChapterCue(box.metalCue);
                            if (result == WoodBoxMove.Moved) Render();
                            else
                            {
                                work.SetEnabled(false);
                                work.schedule.Execute(Render).StartingIn(175);
                            }
                        }
                        else
                        {
                            TranslateBox(piece, 0, 0);
                            if (result == WoodBoxMove.Blocked) Knock(piece, box.caughtCue, rail.horizontal);
                        }
                    }, () => TranslateBox(piece, 0, 0));
                }
            }

            void Inlay()
            {
                var lid = BoxPiece(work, box.lid, new Rect(234, 58, 904, 535), "fd-box-lid");
                var handle = BoxPiece(lid, null, SurfaceBox(box.lidGrip, 904, 535), "fd-box-lift");
                handle.pickingMode = PickingMode.Position;
                handle.tooltip = "Mép nắp";
                handle.AddToClassList("fd-box-control");
                var directions = new[] { Vector2.up * -1, Vector2.right, Vector2.up, Vector2.left };
                for (int i = 0; i < directions.Length; i++)
                {
                    int index = i;
                    Vector2 at = new Vector2(452, 248) + directions[i] * 82;
                    var petal = BoxControl(lid, new Rect(at.x - 52, at.y - 59, 104, 118), "fd-box-petal-" + i,
                        "Cánh hoa", () =>
                        {
                            var result = session.PressWoodBoxPetal(index);
                            if (result == WoodBoxMove.Still) return;
                            woodBoxChanged = true;
                            PlayChapterCue(result == WoodBoxMove.Moved ? box.petalCue : box.caughtCue);
                            UpdateFlower();
                            if (result == WoodBoxMove.Blocked) Knock(work.Q("fd-box-petal-" + index), null);
                        });
                    petal.style.backgroundImage = new StyleBackground(box.petal);
                    petal.style.rotate = new Rotate(new Angle(90 * i));
                    petal.AddToClassList("fd-box-petal");
                }
                BoxDrag(handle, work, delta =>
                {
                    float rise = Mathf.Clamp(delta.y, -118, 0);
                    if (session.WoodBoxProgress.petalsPressed < box.petalOrder.Length) rise *= .11f;
                    TranslateBox(lid, 0, rise);
                }, delta =>
                {
                    TranslateBox(lid, 0, 0);
                    if (delta.y > -72) return;
                    if (!session.LiftWoodBox())
                    {
                        Knock(lid, box.caughtCue, false);
                        return;
                    }
                    PlayChapterCue(box.lidCue);
                    Render();
                    woodBoxChanged = !Save(false, showError: false);
                    if (woodBoxChanged) message.text = "Chưa lưu được. Game sẽ thử lại khi bạn quay về phòng.";
                }, () => TranslateBox(lid, 0, 0));
                UpdateFlower();

                void UpdateFlower()
                {
                    int pressed = session.WoodBoxProgress.petalsPressed;
                    for (int i = 0; i < directions.Length; i++)
                    {
                        int order = Array.IndexOf(box.petalOrder, i);
                        work.Q("fd-box-petal-" + i).EnableInClassList("fd-box-petal-set", order >= 0 && order < pressed);
                    }
                    handle.EnableInClassList("fd-box-grip-ready", pressed == box.petalOrder.Length);
                }
            }

            void Reward()
            {
                var prop = BoxPropBounds();
                var open = BoxPiece(work, box.opened, prop, "fd-box-opened");
                var reward = BoxControl(open, SurfaceBox(box.rewardHit, prop.width, prop.height), "fd-box-reward",
                    "Cuốn sổ của bé", () =>
                    {
                        CloseWoodBox();
                        Interact(box.rewardHotspot);
                    });
                reward.style.backgroundImage = new StyleBackground(box.reward);
                reward.AddToClassList("fd-box-notebook");
            }
        }

        private void CloseWoodBox()
        {
            bool save = woodBoxChanged;
            woodBoxOpen = null;
            woodBoxChanged = false;
            Show(CaseFileScreen.Hud);
            if (save) Save(false);
        }

        private void Knock(VisualElement target, AudioClip cue, bool horizontal = true)
        {
            PlayChapterCue(cue);
            if (ReducedHorror) return;
            TranslateBox(target, horizontal ? 4 : 0, horizontal ? 0 : 4);
            target.schedule.Execute(() => TranslateBox(target, 0, 0)).StartingIn(95);
        }

        private static Rect BoxPropBounds() => new Rect((BoxWorkWidth - 720) / 2, 24, 720, 570);
        private static Rect SurfaceBox(Rect fraction, float width, float height) =>
            new Rect(fraction.x * width, fraction.y * height, fraction.width * width, fraction.height * height);

        private static VisualElement BoxPiece(VisualElement parent, Sprite sprite, Rect bounds, string name)
        {
            var piece = new VisualElement { name = name, pickingMode = PickingMode.Ignore };
            piece.AddToClassList("fd-box-piece");
            if (sprite != null) piece.style.backgroundImage = new StyleBackground(sprite);
            PlaceBoxElement(piece, bounds);
            parent.Add(piece);
            return piece;
        }

        private static Button BoxControl(VisualElement parent, Rect bounds, string name, string tooltip, Action action)
        {
            var button = new Button(action) { name = name, tooltip = tooltip };
            button.AddToClassList("fd-box-control");
            PlaceBoxElement(button, bounds);
            parent.Add(button);
            return button;
        }

        private static void BoxGroove(VisualElement parent, Rect bounds)
        {
            var groove = BoxPiece(parent, null, bounds, null);
            groove.AddToClassList("fd-box-groove");
        }

        private static void PlaceBoxElement(VisualElement element, Rect bounds)
        {
            element.style.position = Position.Absolute;
            element.style.left = bounds.x;
            element.style.top = bounds.y;
            element.style.width = bounds.width;
            element.style.height = bounds.height;
        }

        private static void TranslateBox(VisualElement element, float x, float y) =>
            element.style.translate = new Translate(x, y, 0);

        private static void BoxDrag(VisualElement target, VisualElement space, Action<Vector2> move,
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
