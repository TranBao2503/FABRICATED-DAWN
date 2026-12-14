using System;
using UnityEngine;
using UnityEngine.UIElements;

namespace FabricatedDawn.CaseFile
{
    public sealed partial class CaseFileAdventureUI
    {
        private void ShowWoodBox(WoodBoxMinigame game, string title)
        {
            var box = game.Box;
            var (work, message, refreshHints) = BeginMinigame(game, title, "fd-wood-box", "fd-box");
            Render();

            void Render()
            {
                work.Clear();
                work.SetEnabled(true);
                refreshHints(session.WoodBoxProgress.stage switch
                {
                    WoodBoxStage.Inspect => "Hộp có tấm khóa đồng. Kéo ngang để xoay, lăn chuột để nhìn gần.",
                    WoodBoxStage.Sliding => "Tấm đồng đã nhấc ra. Kéo các thanh dọc theo rãnh để mở lối cho thanh đồng.",
                    WoodBoxStage.Petals => "Thanh đồng đã rời rãnh. Các cánh hoa trên nắp ấn xuống được.",
                    WoodBoxStage.Open => "Trong hộp có một cuốn sổ quăn góc. Mở sổ xem người nhà đã ghi gì.",
                    _ => ""
                });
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
                var turntable = MinigamePiece(work, null, BoxPropBounds(), "fd-box-turntable");
                var picture = MinigamePiece(turntable, box.views[progress.view],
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
                MinigameDrag(picture, work,
                    delta => MoveMinigamePiece(picture, Mathf.Clamp(delta.x, -140, 140) * .28f, 0),
                    delta =>
                    {
                        MoveMinigamePiece(picture, 0, 0);
                        if (Mathf.Abs(delta.x) < 55) return;
                        int turn = delta.x > 0 ? 1 : -1;
                        if (!game.Turn((progress.view + turn + box.views.Length) % box.views.Length)) return;
                        PlayChapterCue(box.turnCue);
                        Render();
                    },
                    () => MoveMinigamePiece(picture, 0, 0));

                if (progress.view == 0)
                {
                    MinigameControl(picture, SurfaceBox(box.latchHit, 720, 570), "fd-box-latch", "Tấm khóa đồng", () =>
                    {
                        if (!game.OpenLatch())
                        {
                            message.text = LatchRefusal(progress);
                            KnockMinigamePiece(picture, box.caughtCue);
                            return;
                        }
                        PlayChapterCue(box.metalCue);
                        Render();
                    });
                }
                else if (progress.view == box.views.Length - 1)
                {
                    var mark = MinigameControl(picture, SurfaceBox(box.markHit, 720, 570), "fd-box-mark",
                        "Mũi tên dưới đáy", () =>
                        {
                            game.ExamineMark();
                            message.text = box.exitsLeft ? "Ở đáy có một mũi tên khắc về bên trái." :
                                "Ở đáy có một mũi tên khắc về bên phải.";
                            PlayChapterCue(box.turnCue);
                            picture.Q("fd-box-mark").AddToClassList("fd-box-mark-seen");
                        });
                    if (progress.markSeen) mark.AddToClassList("fd-box-mark-seen");
                }

                string LatchRefusal(WoodBoxCheckpoint state) =>
                    !state.markSeen ? "Tấm đồng vẫn mắc. Còn mấy mặt hộp mình chưa xem kỹ." :
                    !session.Story.State.clues.Contains(box.sourceClue) ? "Có dấu chỉ hướng rồi. Phải tìm xem người nhà có ghi cách mở ở đâu không." :
                    "Tấm đồng vẫn mắc. Thử nhìn lại chỗ tiếp giáp giữa tấm đồng và mặt gỗ.";
            }

            void Slide()
            {
                float cell = Mathf.Min(670f / box.columns, 480f / box.rows);
                float width = box.columns * cell, height = box.rows * cell;
                var origin = new Vector2((MinigameWidth - width) / 2, (MinigameHeight - height) / 2);
                MinigamePiece(work, box.frame, new Rect(origin.x - 44, origin.y - 61, width + 88, height + 74),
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
                    var piece = MinigamePiece(work, main ? null : rail.sprite, bounds, "fd-box-rail-" + index);
                    if (main)
                        MinigamePiece(piece, rail.sprite, new Rect(0, (bounds.height - 43) * .5f, bounds.width, 43), null)
                            .AddToClassList("fd-box-stretch");
                    else piece.AddToClassList("fd-box-stretch");
                    piece.AddToClassList("fd-box-grip");
                    piece.pickingMode = PickingMode.Position;
                    piece.tooltip = main ? "Thanh đồng có hõm tay" : "Thanh trượt";
                    Vector2Int limits = game.RailRange(index);
                    MinigameDrag(piece, work, delta =>
                    {
                        float distance = rail.horizontal ? delta.x : delta.y;
                        float travel = Mathf.Clamp(distance, (limits.x - start) * cell, (limits.y - start) * cell);
                        MoveMinigamePiece(piece, rail.horizontal ? travel : 0, rail.horizontal ? 0 : travel);
                    }, delta =>
                    {
                        float distance = rail.horizontal ? delta.x : delta.y;
                        var result = game.SlideRail(index, start + Mathf.RoundToInt(distance / cell));
                        if (result is WoodBoxMove.Moved or WoodBoxMove.Released)
                        {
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
                            MoveMinigamePiece(piece, 0, 0);
                            if (result == WoodBoxMove.Blocked)
                            {
                                message.text = "Thanh vừa chạm vào vật cản trong rãnh.";
                                KnockMinigamePiece(piece, box.caughtCue, rail.horizontal);
                            }
                        }
                    }, () => MoveMinigamePiece(piece, 0, 0));
                }
            }

            void Inlay()
            {
                var lid = MinigamePiece(work, box.lid, new Rect(234, 58, 904, 535), "fd-box-lid");
                var handle = MinigamePiece(lid, null, SurfaceBox(box.lidGrip, 904, 535), "fd-box-lift");
                handle.pickingMode = PickingMode.Position;
                handle.tooltip = "Mép nắp";
                handle.AddToClassList("fd-box-control");
                var directions = new[] { Vector2.up * -1, Vector2.right, Vector2.up, Vector2.left };
                for (int i = 0; i < directions.Length; i++)
                {
                    int index = i;
                    Vector2 at = new Vector2(452, 248) + directions[i] * 82;
                    var petal = MinigameControl(lid, new Rect(at.x - 52, at.y - 59, 104, 118), "fd-box-petal-" + i,
                        "Cánh hoa", () =>
                        {
                            var result = game.PressPetal(index);
                            if (result == WoodBoxMove.Still) return;
                            PlayChapterCue(result == WoodBoxMove.Moved ? box.petalCue : box.caughtCue);
                            UpdateFlower();
                            message.text = result == WoodBoxMove.Blocked
                                ? "Cánh vừa ấn bật lên theo mấy cánh kia. Mình nên xem lại lời dặn."
                                : session.WoodBoxProgress.petalsPressed == box.petalOrder.Length
                                    ? "Các cánh hoa đã nằm sát mặt gỗ. Mép nắp vừa nhích lên."
                                    : "Cánh hoa đã lún xuống và nằm yên.";
                            if (result == WoodBoxMove.Blocked) KnockMinigamePiece(work.Q("fd-box-petal-" + index), null);
                        });
                    petal.style.backgroundImage = new StyleBackground(box.petal);
                    petal.style.rotate = new Rotate(new Angle(90 * i));
                    petal.AddToClassList("fd-box-petal");
                }
                MinigameDrag(handle, work, delta =>
                {
                    float rise = Mathf.Clamp(delta.y, -118, 0);
                    if (session.WoodBoxProgress.petalsPressed < box.petalOrder.Length) rise *= .11f;
                    MoveMinigamePiece(lid, 0, rise);
                }, delta =>
                {
                    MoveMinigamePiece(lid, 0, 0);
                    if (delta.y > -72) return;
                    if (!game.Lift())
                    {
                        message.text = "Mép nắp nhích lên một chút rồi mắc lại.";
                        KnockMinigamePiece(lid, box.caughtCue, false);
                        return;
                    }
                    PlayChapterCue(box.lidCue);
                    Render();
                    SaveMinigame(message);
                }, () => MoveMinigamePiece(lid, 0, 0));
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
                var open = MinigamePiece(work, box.opened, prop, "fd-box-opened");
                var reward = MinigameControl(open, SurfaceBox(box.rewardHit, prop.width, prop.height), "fd-box-reward",
                    "Cuốn sổ của bé", () =>
                    {
                        CloseMinigame(presentHorror: false);
                        Interact(box.rewardHotspot);
                    });
                reward.style.backgroundImage = new StyleBackground(box.reward);
                reward.AddToClassList("fd-box-notebook");
            }
        }

        private static Rect BoxPropBounds() => new Rect((MinigameWidth - 720) / 2, 24, 720, 570);
        private static Rect SurfaceBox(Rect fraction, float width, float height) =>
            new Rect(fraction.x * width, fraction.y * height, fraction.width * width, fraction.height * height);

        private static void BoxGroove(VisualElement parent, Rect bounds)
        {
            var groove = MinigamePiece(parent, null, bounds, null);
            groove.AddToClassList("fd-box-groove");
        }

    }
}
