#!/usr/bin/env python3
"""Post-processing, compositing, self-check, and GIF preview tool for uncanny ghost layers.

Implements the mandatory Fabricated Dawn uncanny ghost pipeline:
1. Extract clean decontaminated RGBA alpha when source has a solid/white studio backdrop.
2. Downscale 50% and upscale back (lower effective resolution than painted background).
3. Gaussian blur 2-4 px (preserving a slightly clearer single focal part if specified).
4. Double exposure duplicate offset 6-12 px at 20-30% opacity.
5. Reduce contrast by 20%.
6. Multiply room color at 30-40% + luminance check/clamp <= surrounding door/wall.
7. Heavy film grain inside alpha.
8. Knee-down alpha gradient dissolve into mist/darkness (no floor contact).
9. Generate grayscale, black/light backdrop alpha-edge check, in-scene composite, and motion GIF.
"""

from __future__ import annotations

import argparse
import json
import math
from pathlib import Path
import random
from typing import Iterable, Optional, Tuple

import numpy as np
from PIL import Image, ImageEnhance, ImageFilter


def srgb_luma(rgb: np.ndarray) -> np.ndarray:
    """Compute Rec.709 luma Y' in [0, 255] from RGB float/uint8 array."""
    r = rgb[..., 0].astype(np.float32)
    g = rgb[..., 1].astype(np.float32)
    b = rgb[..., 2].astype(np.float32)
    return 0.2126 * r + 0.7152 * g + 0.0722 * b


def extract_clean_alpha(
    img: Image.Image,
    bg_tol: float = 18.0,
    soft_band: float = 42.0,
    force_white_key: bool = False,
) -> Image.Image:
    """Ensure transparent RGBA with color-decontaminated soft edges (no white halo)."""
    rgba = img.convert("RGBA")
    arr = np.asarray(rgba, dtype=np.float32)
    alpha = arr[..., 3]

    # Check if already genuinely transparent around borders
    corners = [alpha[0, 0], alpha[0, -1], alpha[-1, 0], alpha[-1, -1]]
    if not force_white_key and max(corners) < 15.0 and np.min(alpha) < 15.0:
        return rgba

    rgb = arr[..., :3]
    h, w = rgb.shape[:2]

    # Estimate backdrop color from border median
    border = np.concatenate(
        [rgb[0, :], rgb[-1, :], rgb[:, 0], rgb[:, -1]], axis=0
    )
    bg = np.median(border, axis=0)

    # Distance in RGB space from backdrop
    dist = np.linalg.norm(rgb - bg[None, None, :], axis=-1)

    # Flood-fill connected background mask from edges so interior light areas stay intact
    candidate = dist <= (bg_tol + soft_band)
    visited = np.zeros((h, w), dtype=bool)
    stack = []
    for x in range(w):
        if candidate[0, x]:
            visited[0, x] = True
            stack.append((0, x))
        if candidate[h - 1, x] and not visited[h - 1, x]:
            visited[h - 1, x] = True
            stack.append((h - 1, x))
    for y in range(h):
        if candidate[y, 0] and not visited[y, 0]:
            visited[y, 0] = True
            stack.append((y, 0))
        if candidate[y, w - 1] and not visited[y, w - 1]:
            visited[y, w - 1] = True
            stack.append((y, w - 1))

    while stack:
        cy, cx = stack.pop()
        for ny, nx in ((cy - 1, cx), (cy + 1, cx), (cy, cx - 1), (cy, cx + 1)):
            if 0 <= ny < h and 0 <= nx < w and not visited[ny, nx] and candidate[ny, nx]:
                visited[ny, nx] = True
                stack.append((ny, nx))

    new_alpha = np.full((h, w), 255.0, dtype=np.float32)
    # Inside flood-filled background region, ramp alpha smoothly across [bg_tol, bg_tol + soft_band]
    ramp = np.clip((dist - bg_tol) / max(soft_band, 1e-3), 0.0, 1.0) * 255.0
    new_alpha[visited] = ramp[visited]

    # Slightly erode/feather 1px to avoid bright fringe
    alpha_img = Image.fromarray(new_alpha.astype(np.uint8), mode="L").filter(
        ImageFilter.GaussianBlur(radius=0.8)
    )
    a_norm = np.asarray(alpha_img, dtype=np.float32) / 255.0

    # Color decontamination: unmix background color from semi-transparent edge pixels
    decontam = rgb.copy()
    edge = (a_norm > 0.02) & (a_norm < 0.98)
    for c in range(3):
        unmixed = (rgb[..., c] - (1.0 - a_norm) * bg[c]) / np.maximum(a_norm, 0.08)
        decontam[..., c] = np.where(edge, np.clip(unmixed, 0.0, 255.0), rgb[..., c])

    # Zero out RGB where alpha is effectively 0
    decontam[a_norm <= 0.01] = 0.0
    out = np.dstack([decontam, a_norm * 255.0]).astype(np.uint8)
    return Image.fromarray(out, mode="RGBA")


def sample_room_color(
    room_img: Image.Image, region: Optional[Tuple[float, float, float, float]] = None
) -> Tuple[int, int, int]:
    """Sample representative dark room tone (R, G, B) from background or region."""
    rgb = np.asarray(room_img.convert("RGB"), dtype=np.float32)
    h, w = rgb.shape[:2]
    if region is not None:
        x0 = max(0, min(w - 1, int(region[0] * w)))
        y0 = max(0, min(h - 1, int(region[1] * h)))
        x1 = max(x0 + 1, min(w, int(region[2] * w)))
        y1 = max(y0 + 1, min(h, int(region[3] * h)))
        patch = rgb[y0:y1, x0:x1]
    else:
        patch = rgb
    med = np.median(patch.reshape(-1, 3), axis=0)
    return int(med[0]), int(med[1]), int(med[2])


def postprocess_ghost(
    src: Image.Image,
    room_color: Tuple[int, int, int] = (32, 42, 40),
    blur_px: float = 2.8,
    double_offset: Tuple[int, int] = (9, 2),
    double_opacity: float = 0.25,
    contrast_factor: float = 0.80,
    multiply_strength: float = 0.36,
    grain_sigma: float = 11.0,
    knee_fade_start: float = 0.64,
    knee_fade_end: float = 0.96,
    max_luma_ratio: float = 0.95,
    room_luma_ref: Optional[float] = None,
    room_mean_luma_ref: Optional[float] = None,
    focal_box: Optional[Tuple[float, float, float, float]] = None,
    seed: int = 2004,
) -> Image.Image:
    """Apply the full uncanny post-processing stack to a transparent RGBA ghost sprite."""
    rgba = src.convert("RGBA")
    w, h = rgba.size

    # 1. Resolution 50% downscale -> upscale (premultiplied-safe via separate RGB + A)
    half_w, half_h = max(16, w // 2), max(16, h // 2)
    down = rgba.resize((half_w, half_h), Image.Resampling.BILINEAR)
    up = down.resize((w, h), Image.Resampling.BILINEAR)

    # 2. Gaussian blur (2-4 px), optionally keeping one focal part slightly clearer
    blurred = up.filter(ImageFilter.GaussianBlur(radius=blur_px))
    if focal_box is not None:
        sharp_focal = rgba.filter(ImageFilter.GaussianBlur(radius=0.8))
        fx0, fy0, fx1, fy1 = [
            int(v * s) for v, s in zip(focal_box, (w, h, w, h))
        ]
        mask = Image.new("L", (w, h), 0)
        mask_arr = np.zeros((h, w), dtype=np.uint8)
        mask_arr[max(0, fy0):min(h, fy1), max(0, fx0):min(w, fx1)] = 210
        mask = Image.fromarray(mask_arr, mode="L").filter(
            ImageFilter.GaussianBlur(radius=max(6.0, min(w, h) * 0.025))
        )
        blurred = Image.composite(sharp_focal, blurred, mask)

    # 3. Double exposure (shifted duplicate at 20-30% opacity)
    dx, dy = double_offset
    ghost_copy = blurred.copy()
    gc_arr = np.asarray(ghost_copy, dtype=np.float32)
    gc_arr[..., 3] *= double_opacity
    shifted = Image.new("RGBA", (w, h), (0, 0, 0, 0))
    shifted.paste(Image.fromarray(gc_arr.astype(np.uint8), mode="RGBA"), (dx, dy))
    combined = Image.alpha_composite(shifted, blurred)

    # 4. Reduce contrast by 20% (RGB only)
    c_arr = np.asarray(combined, dtype=np.float32)
    rgb_img = Image.fromarray(c_arr[..., :3].astype(np.uint8), mode="RGB")
    rgb_low = ImageEnhance.Contrast(rgb_img).enhance(contrast_factor)
    rgb_f = np.asarray(rgb_low, dtype=np.float32)
    a_f = c_arr[..., 3] / 255.0

    # 5. Multiply with room tone (30-40%)
    rc = np.array(room_color, dtype=np.float32)[None, None, :] / 255.0
    multiplied = rgb_f * rc
    rgb_f = rgb_f * (1.0 - multiply_strength) + multiplied * multiply_strength

    # 6. Ensure darker or equal to surrounding room luminance (if reference given)
    if room_luma_ref is not None:
        visible = a_f > 0.15
        if np.any(visible):
            luma = srgb_luma(rgb_f)
            p90 = float(np.percentile(luma[visible], 90))
            target_cap = room_luma_ref * max_luma_ratio
            if p90 > target_cap and p90 > 1e-3:
                scale = target_cap / p90
                rgb_f = rgb_f * scale

    # 7. Heavy film grain inside visible alpha
    rng = np.random.default_rng(seed)
    mono_grain = rng.normal(0.0, grain_sigma, size=(h, w, 1)).astype(np.float32)
    chroma_grain = rng.normal(0.0, grain_sigma * 0.25, size=(h, w, 3)).astype(np.float32)
    rgb_f = np.clip(rgb_f + mono_grain + chroma_grain, 0.0, 255.0)

    # 8. Knee-down alpha gradient dissolve into mist/darkness (no floor contact)
    ys = np.linspace(0.0, 1.0, h, dtype=np.float32)[:, None]
    fade = np.ones((h, w), dtype=np.float32)
    span = max(knee_fade_end - knee_fade_start, 1e-3)
    t = np.clip((ys - knee_fade_start) / span, 0.0, 1.0)
    # Smoothstep dissolve + slight organic horizontal wave
    xs = np.linspace(0.0, math.pi * 5.0, w, dtype=np.float32)[None, :]
    mist_wave = 0.06 * np.sin(xs) * t
    fade = 1.0 - (t * t * (3.0 - 2.0 * t))
    fade = np.clip(fade - np.maximum(0.0, mist_wave), 0.0, 1.0)
    a_f = a_f * fade

    # Also soften outer silhouette edges slightly so ghost melts into darkness
    a_img = Image.fromarray(np.clip(a_f * 255.0, 0, 255).astype(np.uint8), mode="L")
    a_img = a_img.filter(ImageFilter.GaussianBlur(radius=1.1))
    a_final = np.asarray(a_img, dtype=np.float32)

    # The film grain must not push the finished figure above the local room exposure.
    visible_after_grain = a_final > 25.0
    if room_mean_luma_ref is not None and np.any(visible_after_grain):
        mean_luma = float(np.mean(srgb_luma(rgb_f)[visible_after_grain]))
        if mean_luma > room_mean_luma_ref and mean_luma > 0.0:
            rgb_f *= max(0.0, room_mean_luma_ref - 0.5) / mean_luma
    rgb_f[a_final <= 2.0] = 0.0
    out = np.dstack([rgb_f, a_final]).astype(np.uint8)
    return Image.fromarray(out, mode="RGBA")


def composite_on_background(
    bg: Image.Image,
    ghost: Image.Image,
    bounds: Tuple[float, float, float, float],
    opacity: float = 0.85,
) -> Image.Image:
    """Composite ghost RGBA into normalized rect (x, y, w, h) on background."""
    bg_rgba = bg.convert("RGBA")
    bw, bh = bg_rgba.size
    gx = int(round(bounds[0] * bw))
    gy = int(round(bounds[1] * bh))
    gw = max(1, int(round(bounds[2] * bw)))
    gh = max(1, int(round(bounds[3] * bh)))

    g_resized = ghost.convert("RGBA").resize((gw, gh), Image.Resampling.BILINEAR)
    if opacity < 1.0:
        arr = np.asarray(g_resized, dtype=np.float32)
        arr[..., 3] *= opacity
        g_resized = Image.fromarray(arr.astype(np.uint8), mode="RGBA")

    layer = Image.new("RGBA", (bw, bh), (0, 0, 0, 0))
    layer.paste(g_resized, (gx, gy), g_resized)
    return Image.alpha_composite(bg_rgba, layer)


def build_self_check_sheet(
    orig: Image.Image,
    post: Image.Image,
    room: Image.Image,
    bounds: Tuple[float, float, float, float],
    out_path: Path,
) -> dict:
    """Create a 5-panel verification sheet (orig, black, light, grayscale, composite) and return metrics."""
    comp = composite_on_background(room, post, bounds, opacity=0.82).convert("RGB")
    comp_gray = comp.convert("L").convert("RGB")

    # Luminance check comparing ghost pixels vs surrounding room pixels
    bw, bh = room.size
    rx0 = max(0, int(bounds[0] * bw))
    ry0 = max(0, int(bounds[1] * bh))
    rx1 = min(bw, int((bounds[0] + bounds[2]) * bw))
    ry1 = min(bh, int((bounds[1] + bounds[3]) * bh))

    room_patch = np.asarray(room.convert("RGB"), dtype=np.float32)[ry0:ry1, rx0:rx1]
    post_resized = post.convert("RGBA").resize((max(1, rx1 - rx0), max(1, ry1 - ry0)), Image.Resampling.BILINEAR)
    post_arr = np.asarray(post_resized, dtype=np.float32)
    vis = post_arr[..., 3] > 25.0
    room_luma = srgb_luma(room_patch)
    ghost_luma = srgb_luma(post_arr[..., :3])

    metrics = {
        "room_patch_mean_luma": round(float(np.mean(room_luma)), 2),
        "room_patch_p90_luma": round(float(np.percentile(room_luma, 90)), 2),
        "ghost_mean_luma": round(float(np.mean(ghost_luma[vis])) if np.any(vis) else 0.0, 2),
        "ghost_p90_luma": round(float(np.percentile(ghost_luma[vis], 90)) if np.any(vis) else 0.0, 2),
        "darker_or_equal_mean": bool(
            (np.mean(ghost_luma[vis]) if np.any(vis) else 0.0) <= float(np.mean(room_luma)) + 1.5
        ),
    }

    # Edge-halo check: average RGB of near-transparent boundary pixels (5 <= A <= 50)
    edge_mask = (post_arr[..., 3] >= 5.0) & (post_arr[..., 3] <= 50.0)
    if np.any(edge_mask):
        metrics["edge_alpha_mean_luma"] = round(float(np.mean(ghost_luma[edge_mask])), 2)
    else:
        metrics["edge_alpha_mean_luma"] = 0.0

    # Render test panels (420 px tall each)
    th = 420
    tw_sprite = max(120, int(th * (post.width / max(1, post.height))))

    def fit_on(bg_rgb: Tuple[int, int, int], im: Image.Image) -> Image.Image:
        canvas = Image.new("RGBA", (tw_sprite, th), (*bg_rgb, 255))
        r = im.convert("RGBA").resize((tw_sprite, th), Image.Resampling.BILINEAR)
        return Image.alpha_composite(canvas, r).convert("RGB")

    p_orig = fit_on((230, 230, 230), orig)
    p_black = fit_on((0, 0, 0), post)
    p_light = fit_on((205, 208, 204), post)

    # Crop around ghost in scene for clarity
    cx0 = max(0, int((bounds[0] - 0.14) * bw))
    cy0 = max(0, int(max(0.0, bounds[1] - 0.08) * bh))
    cx1 = min(bw, int((bounds[0] + bounds[2] + 0.14) * bw))
    cy1 = min(bh, int(min(1.0, bounds[1] + bounds[3] + 0.08) * bh))
    crop_scene = comp.crop((cx0, cy0, cx1, cy1))
    crop_gray = comp_gray.crop((cx0, cy0, cx1, cy1))
    cw = max(160, int(th * (crop_scene.width / max(1, crop_scene.height))))
    p_scene = crop_scene.resize((cw, th), Image.Resampling.BILINEAR)
    p_gray = crop_gray.resize((cw, th), Image.Resampling.BILINEAR)

    sheet = Image.new("RGB", (tw_sprite * 3 + cw * 2 + 24, th + 16), (18, 22, 21))
    x = 4
    for panel in (p_orig, p_black, p_light, p_scene, p_gray):
        sheet.paste(panel, (x, 8))
        x += panel.width + 4

    out_path.parent.mkdir(parents=True, exist_ok=True)
    sheet.save(out_path)
    return metrics


def make_motion_gif(
    room: Image.Image,
    ghost_frames: Iterable[Image.Image],
    bounds: Tuple[float, float, float, float],
    out_gif: Path,
    fps: int = 12,
    duration_sec: float = 4.8,
    head_turn: bool = False,
    seed: int = 7,
) -> None:
    """Render an animated GIF preview simulating GhostPresentation motion on the PAST scene."""
    frames_list = [f.convert("RGBA") for f in ghost_frames]
    bw, bh = room.size

    # Crop nicely around the doorway/ghost area (16:9 crop)
    cx0 = max(0, int((bounds[0] - 0.22) * bw))
    cy0 = max(0, int(max(0.0, bounds[1] - 0.10) * bh))
    cx1 = min(bw, int((bounds[0] + bounds[2] + 0.22) * bw))
    cy1 = min(bh, int(min(1.0, bounds[1] + bounds[3] + 0.10) * bh))
    crop_w, crop_h = max(1, cx1 - cx0), max(1, cy1 - cy0)
    out_h = 480
    out_w = max(160, int(out_h * (crop_w / crop_h)))

    gx0 = int(round(bounds[0] * bw))
    gy0 = int(round(bounds[1] * bh))
    gw = max(1, int(round(bounds[2] * bw)))
    gh = max(1, int(round(bounds[3] * bh)))

    resized_frames = [f.resize((gw, gh), Image.Resampling.BILINEAR) for f in frames_list]
    rng = random.Random(seed)
    n_frames = max(12, int(round(fps * duration_sec)))
    room_rgba = room.convert("RGBA")

    gif_frames = []
    stutter_start = int(n_frames * 0.58)
    for i in range(n_frames):
        t = i / max(1, n_frames - 1)
        # Choose frame for 3-frame head turn (non-looping feel: hold back -> turn half -> hold turned)
        if head_turn and len(resized_frames) >= 3:
            if t < 0.38:
                src_f = resized_frames[0]
            elif t < 0.52:
                src_f = resized_frames[1]
            else:
                src_f = resized_frames[2]
        else:
            src_f = resized_frames[i % len(resized_frames)]

        # Irregular ±1-2 px jitter + 2-3 frame stutter glitch
        is_stutter = stutter_start <= i < stutter_start + 3
        jx = rng.choice((-2, -1, 0, 1, 2)) + (rng.choice((-7, 7)) if is_stutter else 0)
        jy = rng.choice((-1, 0, 1)) + (rng.choice((-3, 3)) if is_stutter else 0)

        # Opacity flicker 55%-80%
        flicker = 0.67 + 0.11 * math.sin(i * 0.85) + rng.uniform(-0.04, 0.04)
        if is_stutter:
            flicker = 0.56
        opacity = max(0.55, min(0.80, flicker))

        # Double-exposure drift layer
        drift_x = int(round(4.0 * math.sin(i * 0.45)))
        f_arr = np.asarray(src_f, dtype=np.float32)

        main_arr = f_arr.copy()
        main_arr[..., 3] *= opacity
        drift_arr = f_arr.copy()
        drift_arr[..., 3] *= opacity * 0.28

        canvas = Image.new("RGBA", (bw, bh), (0, 0, 0, 0))
        canvas.paste(
            Image.fromarray(drift_arr.astype(np.uint8), mode="RGBA"),
            (gx0 + jx + drift_x, gy0 + jy),
        )
        main_layer = Image.new("RGBA", (bw, bh), (0, 0, 0, 0))
        main_layer.paste(
            Image.fromarray(main_arr.astype(np.uint8), mode="RGBA"),
            (gx0 + jx, gy0 + jy),
        )
        comp = Image.alpha_composite(room_rgba, Image.alpha_composite(canvas, main_layer))
        cropped = comp.crop((cx0, cy0, cx1, cy1)).convert("RGB").resize((out_w, out_h), Image.Resampling.BILINEAR)
        gif_frames.append(cropped)

    out_gif.parent.mkdir(parents=True, exist_ok=True)
    gif_frames[0].save(
        out_gif,
        save_all=True,
        append_images=gif_frames[1:],
        duration=int(1000 / fps),
        loop=0,
        optimize=False,
    )


def main() -> None:
    parser = argparse.ArgumentParser(description="Post-process uncanny ghost sprite layers.")
    parser.add_argument("--input", required=True, help="Input ghost sprite PNG")
    parser.add_argument("--output", required=True, help="Output post-processed RGBA PNG")
    parser.add_argument("--orig-out", help="Optional path to save clean-extracted original RGBA PNG")
    parser.add_argument("--room", help="Target PAST room background PNG for color/luminance match")
    parser.add_argument(
        "--bounds",
        nargs=4,
        type=float,
        default=[0.4, 0.2, 0.2, 0.6],
        help="Normalized (x y w h) placement in room for composite & luminance check",
    )
    parser.add_argument("--blur", type=float, default=2.8, help="Gaussian blur radius (2-4 px)")
    parser.add_argument("--offset-x", type=int, default=9, help="Double exposure X offset (6-12 px)")
    parser.add_argument("--offset-y", type=int, default=2, help="Double exposure Y offset")
    parser.add_argument("--double-opacity", type=float, default=0.25, help="Double exposure opacity (0.20-0.30)")
    parser.add_argument("--multiply", type=float, default=0.36, help="Room color multiply strength (0.30-0.40)")
    parser.add_argument("--knee-start", type=float, default=0.64, help="Vertical start of knee-down alpha dissolve")
    parser.add_argument("--knee-end", type=float, default=0.96, help="Vertical end of knee-down alpha dissolve")
    parser.add_argument("--focal-box", nargs=4, type=float, help="Optional normalized (x0 y0 x1 y1) clearer part")
    parser.add_argument("--check-sheet", help="Optional path for 5-panel verification sheet PNG")
    parser.add_argument("--composite-out", help="Optional path for in-scene composite PNG")
    parser.add_argument("--gif-out", help="Optional path for motion preview GIF")
    parser.add_argument("--force-key", action="store_true", help="Force white/flat backdrop keying")
    args = parser.parse_args()

    raw = Image.open(args.input)
    orig = extract_clean_alpha(raw, force_white_key=args.force_key)
    if args.orig_out:
        Path(args.orig_out).parent.mkdir(parents=True, exist_ok=True)
        orig.save(args.orig_out)

    room_img = Image.open(args.room) if args.room else None
    if room_img is not None:
        bx, by, bw, bh = args.bounds
        region = (bx, by, min(1.0, bx + bw), min(1.0, by + bh))
        room_col = sample_room_color(room_img, region)
        room_arr = np.asarray(room_img.convert("RGB"), dtype=np.float32)
        h, w = room_arr.shape[:2]
        patch = room_arr[
            max(0, int(by * h)):min(h, int((by + bh) * h)),
            max(0, int(bx * w)):min(w, int((bx + bw) * w)),
        ]
        room_luma = float(np.percentile(srgb_luma(patch), 85)) if patch.size else None
        room_mean_luma = float(np.mean(srgb_luma(patch))) if patch.size else None
    else:
        room_col = (32, 42, 40)
        room_luma = None
        room_mean_luma = None

    post = postprocess_ghost(
        orig,
        room_color=room_col,
        blur_px=args.blur,
        double_offset=(args.offset_x, args.offset_y),
        double_opacity=args.double_opacity,
        multiply_strength=args.multiply,
        knee_fade_start=args.knee_start,
        knee_fade_end=args.knee_end,
        room_luma_ref=room_luma,
        room_mean_luma_ref=room_mean_luma,
        focal_box=tuple(args.focal_box) if args.focal_box else None,
    )

    out_path = Path(args.output)
    out_path.parent.mkdir(parents=True, exist_ok=True)
    post.save(out_path)

    report = {"output": str(out_path), "room_color": room_col}
    if room_img is not None:
        if args.composite_out:
            comp = composite_on_background(room_img, post, tuple(args.bounds))
            Path(args.composite_out).parent.mkdir(parents=True, exist_ok=True)
            comp.save(args.composite_out)
        if args.check_sheet:
            metrics = build_self_check_sheet(
                orig, post, room_img, tuple(args.bounds), Path(args.check_sheet)
            )
            report.update(metrics)
        if args.gif_out:
            make_motion_gif(room_img, [post], tuple(args.bounds), Path(args.gif_out))

    print(json.dumps(report, ensure_ascii=False, indent=2))


if __name__ == "__main__":
    main()
