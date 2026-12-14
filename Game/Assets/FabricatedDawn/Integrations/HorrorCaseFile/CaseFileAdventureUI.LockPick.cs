using UnityEngine;
using UnityEngine.UIElements;

namespace FabricatedDawn.CaseFile
{
    public sealed partial class CaseFileAdventureUI
    {
        private void ShowLockPick(LockPickMinigame game, string title)
        {
            const float leverTilt = 16f;
            var data = game.Lock;
            var (work, message, refreshHints) = BeginMinigame(game, title, "fd-lock-pick", "fd-lock");
            feedback = "";
            Hide("fd-gameplay-feedback");
            float aspect = data.housing.rect.width / data.housing.rect.height;
            float width = Mathf.Min(1100, 524 * aspect);
            float height = width / aspect;
            var board = new Rect((MinigameWidth - width) / 2, (MinigameHeight - height) / 2, width, height);
            var housing = MinigamePiece(work, data.housing, board, "fd-lock-housing");
            housing.AddToClassList("fd-box-stretch");

            float seamY = board.y + height * data.seam;
            float liftRange = height * .246f;
            float springTop = board.y + height * .136f;
            float pinHeight = height * .345f;
            float pinWidth = pinHeight * data.pin.rect.width / data.pin.rect.height;
            var curl = new Vector2(board.x + width * .18f, board.y + height * .79f);
            var pick = MinigamePiece(work, data.pick, new Rect(curl.x, curl.y, width * .25f, height * .113f), "fd-lock-wire");
            pick.AddToClassList("fd-lock-wire");

            var pivot = board.position + Vector2.Scale(board.size, data.leverPivot);
            float leverWidth = width * .225f;
            float leverHeight = leverWidth * data.lever.rect.height / data.lever.rect.width;
            var lever = MinigamePiece(work, data.lever,
                new Rect(pivot.x - .82f * leverWidth, pivot.y - .51f * leverHeight, leverWidth, leverHeight), "fd-lock-lever");
            lever.style.transformOrigin = new TransformOrigin(Length.Percent(82), Length.Percent(51), 0);
            lever.pickingMode = PickingMode.Position;
            lever.tooltip = "Cán đồng";
            lever.AddToClassList("fd-lock-lever");

            var pins = new VisualElement[data.pins.Length];
            var springs = new VisualElement[data.pins.Length];
            var grips = new VisualElement[data.pins.Length];
            game.WrongAttempt += () => PlayChapterCue(data.slipCue);
            refreshHints("Ổ còn giữ ngăn tủ. Kéo cán đồng để giữ lực rồi thử nâng các chốt bằng kẹp tóc.");
            MinigameDrag(lever, work, delta => RotateLever(delta.y), delta =>
            {
                if (Mathf.Abs(delta.y) >= 33 && game.SetTension(delta.y > 0))
                {
                    PlayChapterCue(data.leverCue);
                    lever.EnableInClassList("fd-lock-lever-held", game.Tension);
                    message.text = game.Tension ? "Cán đồng đã giữ lực. Nhấc một chốt và để ý vạch ngang." :
                        "Cán đã nhả. Các chốt đã đặt vẫn nằm nguyên.";
                }
                RotateLever(0);
            }, () => RotateLever(0));

            for (int index = 0; index < data.pins.Length; index++)
            {
                int current = index;
                var center = Center(index);
                springs[index] = MinigamePiece(work, data.spring, new Rect(), "fd-lock-spring-" + index);
                springs[index].AddToClassList("fd-box-stretch");
                pins[index] = MinigamePiece(work, data.pin, new Rect(), "fd-lock-pin-" + index);
                var grip = MinigamePiece(work, null, new Rect(center - width * .046f, springTop,
                    width * .092f, height * .58f), "fd-lock-grip-" + index);
                grips[index] = grip;
                grip.pickingMode = PickingMode.Position;
                grip.tooltip = "Chốt đồng";
                grip.AddToClassList("fd-lock-grip");
                DrawPin(index, animate: false);
                MinigameDrag(grip, work, delta =>
                {
                    var feel = game.Feel(current, -delta.y / liftRange, out var lift);
                    DrawPin(current, false, lift, feel);
                    MoveMinigamePiece(pick, Center(current) - curl.x - width * .228f,
                        RestTop(current) - lift * liftRange + pinHeight * .83f - curl.y);
                }, delta =>
                {
                    float lift = -delta.y / liftRange;
                    var feel = game.Feel(current, lift, out _);
                    bool seated = game.ReleasePin(current, lift);
                    DrawPin(current, !ReducedHorror);
                    MoveMinigamePiece(pick, 0, 0);
                    if (!seated)
                    {
                        message.text = feel switch
                        {
                            LockPickFeel.Binding when !game.Tension => "Chốt cựa rồi tụt xuống. Cán đồng đang nhả.",
                            LockPickFeel.Binding => "Chốt mắc trước vạch. Thử xem chốt khác nhúc nhích được không.",
                            LockPickFeel.Overset => "Vành chốt vượt qua vạch, rồi bật trở xuống.",
                            LockPickFeel.Rising => "Vành chốt chưa tới vạch nên lò xo đẩy nó về chỗ cũ.",
                            _ => message.text
                        };
                        return;
                    }
                    PlayChapterCue(data.seatCue);
                    if (!game.Solved)
                    {
                        message.text = "Nghe tách một tiếng. Vành chốt đã nằm yên ngang vạch.";
                        return;
                    }
                    PlayChapterCue(data.openCue);
                    lever.EnableInClassList("fd-lock-lever-release", !ReducedHorror);
                    RotateLever(0);
                    feedback = "Ổ đã nhả. Giờ mình xem được gáy những tập giấy trong tủ.";
                    refreshHints("Cán đồng xoay hẳn sang một bên. Quay lại phòng để tìm tập giấy của bé.");
                    SaveMinigame(message);
                }, () =>
                {
                    DrawPin(current, false);
                    MoveMinigamePiece(pick, 0, 0);
                });
            }
            RotateLever(0);

            float Center(int index) => board.x + width * data.pins[index].lane;
            float RestTop(int index) => seamY + data.pins[index].seat * liftRange - pinHeight;

            void RotateLever(float pull)
            {
                float angle = game.Solved ? -36 : Mathf.Clamp((game.Tension ? -leverTilt : 0) - pull * .32f, -leverTilt, 0);
                lever.style.rotate = new Rotate(new Angle(angle));
            }

            void DrawPin(int index, bool animate, float lift = 0, LockPickFeel feel = LockPickFeel.Rest)
            {
                var pin = pins[index];
                bool seated = game.Seated(index);
                float top = RestTop(index) - (seated ? data.pins[index].seat : lift) * liftRange;
                float center = Center(index);
                float springWidth = pinWidth * .82f;
                PlaceMinigameElement(springs[index], new Rect(center - springWidth / 2, springTop,
                    springWidth, Mathf.Max(10, top - springTop + 6)));
                PlaceMinigameElement(pin, new Rect(center - pinWidth / 2, RestTop(index), pinWidth, pinHeight));
                pin.EnableInClassList("fd-lock-pin-springback", animate && !seated);
                pin.EnableInClassList("fd-lock-pin-aligned", feel == LockPickFeel.AtSeam);
                pin.EnableInClassList("fd-lock-pin-binding", feel == LockPickFeel.Binding || feel == LockPickFeel.Overset);
                pin.EnableInClassList("fd-lock-pin-seated", seated);
                MoveMinigamePiece(pin, 0, top - RestTop(index));
                grips[index].EnableInClassList("fd-lock-grip-seated", seated);
            }
        }
    }
}
