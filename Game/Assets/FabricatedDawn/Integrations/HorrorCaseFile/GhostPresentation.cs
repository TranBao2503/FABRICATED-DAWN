using System;
using UnityEngine;
using UnityEngine.UIElements;

namespace FabricatedDawn.CaseFile
{
    public sealed class GhostPresentationOptions
    {
        public bool reducedMotion;
        public bool allowHeadTurn;
        public bool allowClickDismiss = true;
        public bool driveOpacity = true;
        public Sprite[] headTurnFrames;
        public float baseOpacity = 0.68f;
        public Vector2 doubleExposureOffset = new Vector2(8f, 2f);
        public Action onDismissed;
    }

    /// <summary>
    /// Attaches uncanny presentation motion (irregular micro-jitter, periodic 2-3 frame stutter,
    /// opacity flicker 55-80%, double-exposure drift, optional 3-frame hover/idle head turn, and
    /// click/scene-change dismissal without acting as a clickable hotspot) to a ghost UI layer.
    /// </summary>
    public sealed class GhostPresentation
    {
        private readonly VisualElement host;
        private readonly VisualElement stage;
        private readonly VisualElement doubleLayer;
        private readonly VisualElement aura;
        private readonly GhostPresentationOptions options;

        private IVisualElementScheduledItem ticker;
        private EventCallback<PointerMoveEvent> moveHandler;
        private EventCallback<PointerDownEvent> clickHandler;

        private float elapsed;
        private float dwellSeconds;
        private float pointerIdleSeconds;
        private float nextStutterTime;
        private int stutterFramesLeft;
        private float stutterOffsetX;
        private float stutterOffsetY;
        private int headTurnIndex;
        private bool pointerNear;
        private bool dismissed;

        private GhostPresentation(
            VisualElement host,
            VisualElement stage,
            Sprite primarySprite,
            GhostPresentationOptions options)
        {
            this.host = host;
            this.stage = stage;
            this.options = options ?? new GhostPresentationOptions();

            nextStutterTime = 4.5f;
            aura = AddAura(host, primarySprite);

            // Double-exposure ghost duplicate (6-12 px offset, 20-30% opacity)
            var spriteForDouble = primarySprite;
            if (spriteForDouble == null && this.options.headTurnFrames != null && this.options.headTurnFrames.Length > 0)
            {
                spriteForDouble = this.options.headTurnFrames[0];
            }

            if (spriteForDouble != null)
            {
                doubleLayer = new VisualElement { name = "fd-ghost-double-exposure", pickingMode = PickingMode.Ignore };
                doubleLayer.AddToClassList("fd-horror-sprite");
                doubleLayer.style.position = Position.Absolute;
                doubleLayer.style.left = 0;
                doubleLayer.style.top = 0;
                doubleLayer.style.right = 0;
                doubleLayer.style.bottom = 0;
                doubleLayer.style.backgroundImage = new StyleBackground(spriteForDouble);
                doubleLayer.style.opacity = 0.25f;
                doubleLayer.style.translate = new Translate(
                    new Length(this.options.doubleExposureOffset.x, LengthUnit.Pixel),
                    new Length(this.options.doubleExposureOffset.y, LengthUnit.Pixel),
                    0);
                host.Insert(0, doubleLayer);
            }

            if (this.options.allowClickDismiss)
            {
                host.pickingMode = PickingMode.Ignore;
                clickHandler = evt =>
                {
                    if (evt.button != 0 || !host.worldBound.Contains(evt.position) ||
                        !stage.worldBound.Contains(evt.position)) return;
                    for (var element = evt.target as VisualElement; element != null; element = element.parent)
                        if (element is Button) return;
                    evt.StopPropagation();
                    Dismiss();
                };
                stage?.RegisterCallback(clickHandler, TrickleDown.TrickleDown);
            }

            if (this.options.allowHeadTurn && stage != null)
            {
                moveHandler = evt =>
                {
                    pointerIdleSeconds = 0f;
                    var wb = host.worldBound;
                    if (wb.width > 0 && wb.height > 0)
                    {
                        var expanded = new Rect(
                            wb.x - wb.width * 0.55f,
                            wb.y - wb.height * 0.35f,
                            wb.width * 2.1f,
                            wb.height * 1.7f);
                        pointerNear = expanded.Contains(evt.position);
                    }
                };
                stage.RegisterCallback(moveHandler, TrickleDown.TrickleDown);
            }

            ApplyFrame(0f);
            ticker = host.schedule.Execute(() => Tick(0.033f)).Every(33);
            host.RegisterCallback<DetachFromPanelEvent>(OnDetach);
        }

        public static GhostPresentation Attach(
            VisualElement host,
            VisualElement stage,
            Sprite sprite,
            GhostPresentationOptions options)
        {
            if (host == null) return null;
            return new GhostPresentation(host, stage, sprite, options);
        }

        private static VisualElement AddAura(VisualElement figure, Sprite sprite)
        {
            if (sprite == null || figure.parent == null ||
                !sprite.name.StartsWith("uncanny-", StringComparison.Ordinal)) return null;
            var mask = Resources.Load<Texture2D>("GhostAuras/" + sprite.name);
            if (mask == null) return null;

            // The separate silhouette mask adds light behind the original sprite without tinting it.
            var glow = new VisualElement { name = "fd-ghost-aura", pickingMode = PickingMode.Ignore };
            glow.AddToClassList("fd-horror-sprite");
            glow.AddToClassList("fd-ghost-aura");
            glow.style.backgroundImage = new StyleBackground(mask);
            glow.style.left = figure.style.left;
            glow.style.top = figure.style.top;
            glow.style.width = figure.style.width;
            glow.style.height = figure.style.height;
            figure.parent.Insert(figure.parent.IndexOf(figure), glow);
            return glow;
        }

        private void SyncAura()
        {
            if (aura == null) return;
            aura.style.translate = host.style.translate;
            aura.EnableInClassList("fd-shadow-near", host.ClassListContains("fd-shadow-near"));
        }

        public void Dismiss()
        {
            if (dismissed) return;
            dismissed = true;
            Dispose();
            host.style.opacity = 0f;
            host.pickingMode = PickingMode.Ignore;
            host.RemoveFromHierarchy();
            options.onDismissed?.Invoke();
        }

        public void Dispose()
        {
            host.UnregisterCallback<DetachFromPanelEvent>(OnDetach);
            aura?.RemoveFromHierarchy();
            ticker?.Pause();
            ticker = null;
            if (stage != null && moveHandler != null)
            {
                stage.UnregisterCallback(moveHandler, TrickleDown.TrickleDown);
                moveHandler = null;
            }
            if (host != null && clickHandler != null)
            {
                stage?.UnregisterCallback(clickHandler, TrickleDown.TrickleDown);
                clickHandler = null;
            }
        }

        private void OnDetach(DetachFromPanelEvent _) => Dispose();

        private void Tick(float dt)
        {
            if (dismissed || host.panel == null)
            {
                Dispose();
                return;
            }

            elapsed += dt;
            pointerIdleSeconds += dt;

            if (options.allowHeadTurn && options.headTurnFrames != null && options.headTurnFrames.Length >= 3)
            {
                UpdateHeadTurn(dt);
            }

            ApplyFrame(dt);
        }

        private void UpdateHeadTurn(float dt)
        {
            // Advance only once (0 -> 1 -> 2, never loops) after >=3s of player stopping or hovering near ghost.
            if (headTurnIndex >= 2) return;
            if (pointerNear || pointerIdleSeconds >= 2.2f)
            {
                dwellSeconds += dt;
            }

            int nextIndex = dwellSeconds >= 3.65f ? 2 : dwellSeconds >= 3.0f ? 1 : 0;
            if (nextIndex == headTurnIndex) return;
            headTurnIndex = nextIndex;
            var frame = options.headTurnFrames[headTurnIndex];
            if (frame == null) return;
            host.style.backgroundImage = new StyleBackground(frame);
            if (doubleLayer != null) doubleLayer.style.backgroundImage = new StyleBackground(frame);
        }

        private void ApplyFrame(float dt)
        {
            if (options.reducedMotion)
            {
                host.style.translate = new Translate(0, 0, 0);
                if (options.driveOpacity) host.style.opacity = Mathf.Clamp(options.baseOpacity, 0.55f, 0.72f);
                if (doubleLayer != null)
                {
                    doubleLayer.style.translate = new Translate(
                        new Length(options.doubleExposureOffset.x * 0.75f, LengthUnit.Pixel),
                        new Length(options.doubleExposureOffset.y * 0.75f, LengthUnit.Pixel),
                        0);
                    doubleLayer.style.opacity = 0.18f;
                }
                SyncAura();
                return;
            }

            // Irregular +/-1-2 px micro-jitter + optional shoulder shiver for option A
            float jx = Mathf.Sin(elapsed * 7.3f) * 0.9f + Mathf.Cos(elapsed * 13.7f) * 0.8f;
            float jy = Mathf.Sin(elapsed * 5.9f + 1.1f) * 0.7f + Mathf.Cos(elapsed * 11.1f) * 0.5f;
            if (options.allowHeadTurn && headTurnIndex < 2)
            {
                jx += Mathf.Sin(elapsed * 29.0f) * 0.9f;
            }

            // Periodic 2-3 frame stutter every 4-8 seconds
            if (stutterFramesLeft <= 0 && elapsed >= nextStutterTime)
            {
                stutterFramesLeft = ((int)(elapsed * 10f) % 2 == 0) ? 2 : 3;
                float sign = ((int)(elapsed * 17f) % 2 == 0) ? 1f : -1f;
                stutterOffsetX = sign * (5f + (elapsed * 3.7f % 4f));
                stutterOffsetY = -sign * (1.5f + (elapsed * 2.1f % 2f));
                nextStutterTime = elapsed + 4.0f + ((elapsed * 1.93f) % 4.0f);
            }

            float sx = 0f, sy = 0f;
            if (stutterFramesLeft > 0)
            {
                sx = stutterOffsetX;
                sy = stutterOffsetY;
                stutterFramesLeft--;
            }

            host.style.translate = new Translate(
                new Length(Mathf.Clamp(jx + sx, -11f, 11f), LengthUnit.Pixel),
                new Length(Mathf.Clamp(jy + sy, -5f, 5f), LengthUnit.Pixel),
                0);

            // Opacity flicker strictly within 55% - 80%
            if (options.driveOpacity)
            {
                float wave = 0.5f + 0.5f * (0.62f * Mathf.Sin(elapsed * 4.3f) + 0.38f * Mathf.Cos(elapsed * 9.7f));
                float flicker = Mathf.Lerp(0.55f, 0.80f, Mathf.Clamp01(wave));
                if (stutterFramesLeft > 0) flicker = 0.56f;
                host.style.opacity = flicker;
            }

            SyncAura();

            // Double-exposure drift
            if (doubleLayer != null)
            {
                float driftX = options.doubleExposureOffset.x + Mathf.Sin(elapsed * 2.1f) * 3.5f + (stutterFramesLeft > 0 ? -sx * 0.6f : 0f);
                float driftY = options.doubleExposureOffset.y + Mathf.Cos(elapsed * 1.6f) * 1.5f;
                doubleLayer.style.translate = new Translate(
                    new Length(driftX, LengthUnit.Pixel),
                    new Length(driftY, LengthUnit.Pixel),
                    0);
                doubleLayer.style.opacity = stutterFramesLeft > 0 ? 0.30f : 0.24f;
            }
        }
    }
}
