#!/usr/bin/env python3
# -*- coding: utf-8 -*-
"""按竞品（Cat Sort 系）飘字 1:1 复刻 praise 序列帧（第三版·逐字母分层）。

竞品实测（576×1280，24fps）：
  · NICE!  薄荷绿  填充 #5FD1B9 / 内边 #087C61
  · WOW!   紫      填充 #A583E8 / 内边 #622BAC / 高光 #C6A5FE
  · 字形：极粗圆体，字距紧，整串 -7° 左倾
  · 结构：淡投影 → 白粗描边 → 深色内边 → 对角渐变填充
  · 两侧"翅膀"：左 3 枚 + 右 2 枚钝头楔形，各自成贴纸
  · 动画：逐字母弹入（从下方弹起并回弹，带半透明残影）→ 停留（上下波浪浮动）
          → 逐字母依次缩小 + 左上漂移淡出

关键：每个字母拆成 投影/白边/填充/内边 四层，整帧按层统一合成，
所以白边不会被邻居的填充切掉，也不会出现整串灰块。
"""
import os, math, random
import numpy as np
from PIL import Image, ImageDraw, ImageFilter, ImageFont

ROOT = os.path.dirname(os.path.dirname(os.path.abspath(__file__)))
FX = os.environ.get("PRAISE_OUT") or os.path.join(
    ROOT, "assets", "assetsPackage", "ui", "uigamemain", "fx", "praise")
FONT_PATH = "/System/Library/Fonts/Supplemental/Arial Rounded Bold.ttf"

OUT_W, OUT_H = 480, 200
SS = 3
W, H = OUT_W * SS, OUT_H * SS
FRAMES = 20

WHITE_R = 5 * SS
INNER_R = int(3.2 * SS)
PAD = 16 * SS

MAX_TEXT_W = int(340 * SS)
MAX_TEXT_H = int(58 * SS)

WORDS = [
    ("nice",      "NICE!",    dict(top="#C4F8E8", bot="#43CFA6", inner="#0B8A6E", glow="#8FC4B6")),
    ("wow",       "WOW!",     dict(top="#E2D2FF", bot="#9C79EC", inner="#6E3BC8", glow="#A79BC4")),
    ("perfect",   "PERFECT!", dict(top="#FFF0C4", bot="#F3AC2C", inner="#B0710F", glow="#CDB692")),
    ("well_done", "GOOD!",    dict(top="#FFD4B8", bot="#F9603F", inner="#B32A18", glow="#CFA296")),
]


def _hex(h):
    h = h.lstrip("#")
    return tuple(int(h[i:i + 2], 16) for i in (0, 2, 4))


def _max(m, r):
    return m.filter(ImageFilter.MaxFilter(2 * int(r) + 1))


def _min(m, r):
    return m.filter(ImageFilter.MinFilter(2 * int(r) + 1))


def grad_fill(w, h, c_top, c_bot):
    y, x = np.mgrid[0:h, 0:w].astype(np.float32)
    a = math.radians(52.0)
    t = x * math.cos(a) + y * math.sin(a)
    t = (t - t.min()) / max(t.max() - t.min(), 1e-6)
    t = t ** 0.85
    c0, c1 = np.array(c_top, np.float32), np.array(c_bot, np.float32)
    arr = c0[None, None, :] * (1 - t[..., None]) + c1[None, None, :] * t[..., None]
    return Image.fromarray(np.clip(arr, 0, 255).astype(np.uint8), "RGB")


def layer_from_mask(mask, color=None, grad=None):
    """mask → 单色层（color）或渐变层（grad=(top,bot)）。"""
    w, h = mask.size
    out = Image.new("RGBA", (w, h), (0, 0, 0, 0))
    if grad is not None:
        out.paste(grad_fill(w, h, _hex(grad[0]), _hex(grad[1])).convert("RGBA"), (0, 0), mask)
    else:
        out.paste(_hex(color) + (255,), (0, 0), mask)
    return out


def build_glyph(mask, col):
    """返回 dict(shadow, white, fill, inner) 四层，尺寸统一带 PAD。"""
    w, h = mask.size
    cw, ch = w + 2 * PAD, h + 2 * PAD
    big = Image.new("L", (cw, ch), 0)
    big.paste(mask, (PAD, PAD))

    white_m = _max(big, WHITE_R)
    inner_m = Image.fromarray(
        (np.asarray(big, np.int16) - np.asarray(_min(big, INNER_R), np.int16))
        .clip(0, 255).astype(np.uint8), "L")

    sh_m = _max(big, 2 * SS).filter(ImageFilter.GaussianBlur(3 * SS)).point(lambda v: int(v * 0.14))

    return {
        "shadow": layer_from_mask(sh_m, col["glow"]),
        "white":  layer_from_mask(white_m, "#FFFFFF"),
        "fill":   layer_from_mask(big, grad=(col["top"], col["bot"])),
        "inner":  layer_from_mask(inner_m, col["inner"]),
        "mask":   big,
        "pad":    PAD,
    }


def wing_art(length, thick, angles, col, mirror=False):
    pad = int(thick * 2.6)
    size = int(2 * (length + pad))
    cx = cy = size / 2.0
    out = []
    for ang, scale in angles:
        L, T = length * scale, thick * scale
        a = math.radians(-ang if mirror else ang)
        ca, sa = math.cos(a), math.sin(a)
        local = [(0.0, -T * 0.20), (L + T * 0.16, -T * 0.52), (L, -T * 0.10),
                 (L, T * 0.40), (0.0, T * 0.20)]
        ox, oy = math.cos(a) * T * 0.85, math.sin(a) * T * 0.85
        pts = [(cx + ox + lx * ca - ly * sa, cy + oy + lx * sa + ly * ca) for lx, ly in local]
        m = Image.new("L", (size, size), 0)
        ImageDraw.Draw(m).polygon(pts, fill=255)
        m = m.filter(ImageFilter.GaussianBlur(T * 0.17)).point(lambda v: 255 if v > 108 else 0)

        img = Image.new("RGBA", (size, size), (255, 255, 255, 0))
        img.putalpha(_max(m, int(2.6 * SS)))
        img = Image.alpha_composite(img, layer_from_mask(m, grad=(col["top"], col["bot"])))
        ei = Image.fromarray((np.asarray(m, np.int16) - np.asarray(_min(m, int(0.8 * SS)), np.int16))
                             .clip(0, 255).astype(np.uint8), "L")
        img = Image.alpha_composite(img, layer_from_mask(ei, col["inner"]))
        out.append((img, -size / 2.0, -size / 2.0))
    return out


CONF_COLORS = ["#FF6FA8", "#7BD86B", "#6FB6FF", "#FFD24A", "#B78BFF", "#FF9A5A"]


def make_confetti(bx0, bx1, cy, capT, seed=11):
    rnd = random.Random(seed)
    out = []
    mx0 = bx0 + (bx1 - bx0) * 0.18
    mx1 = bx1 - (bx1 - bx0) * 0.18
    for _ in range(10):
        out.append(dict(x=rnd.uniform(mx0, mx1), y=cy - capT * rnd.uniform(0.34, 0.80),
                        w=rnd.uniform(2.6, 4.2) * SS, h=rnd.uniform(7, 13) * SS,
                        ang=rnd.uniform(0, 360), vx=rnd.uniform(-0.45, 0.45) * SS,
                        vy=-rnd.uniform(0.8, 1.7) * SS, spin=rnd.uniform(-16, 16),
                        col=rnd.choice(CONF_COLORS), ph=rnd.uniform(0, 6.28)))
    return out


def draw_confetti(canvas, lst, t, alpha):
    if alpha <= 0.01:
        return
    for c in lst:
        x = c["x"] + c["vx"] * t + math.sin(t * 0.9 + c["ph"]) * 3 * SS
        y = c["y"] + c["vy"] * t
        sp = Image.new("RGBA", (int(c["w"]) + 6, int(c["h"]) + 6), (0, 0, 0, 0))
        ImageDraw.Draw(sp).rectangle([3, 3, 3 + int(c["w"]), 3 + int(c["h"])],
                                     fill=_hex(c["col"]) + (int(235 * alpha),))
        sp = sp.rotate(c["ang"] + c["spin"] * t, resample=Image.BICUBIC, expand=True)
        canvas.paste(sp, (int(x - sp.width / 2.0), int(y - sp.height / 2.0)), sp)


ENTRY = [(0.26, 0.55), (-0.095, 1.0), (0.052, 1.0), (-0.020, 1.0), (0.0, 1.0)]


def _lerp_entry(t):
    if t >= len(ENTRY) - 1:
        return 0.0, 1.0
    i = int(t)
    f = t - i
    a0, b0 = ENTRY[i]
    a1, b1 = ENTRY[i + 1]
    return a0 + (a1 - a0) * f, b0 + (b1 - b0) * f


def _composite_layer(canvas, img, x, y, sc, alpha):
    if alpha <= 0.004:
        return
    if abs(sc - 1.0) > 0.008:
        nw, nh = max(1, int(img.width * sc)), max(1, int(img.height * sc))
        img = img.resize((nw, nh), Image.LANCZOS)
        x += (img.width - nw) / 2.0 if False else 0
        px = x + (0 - (nw - img.width) / 2.0) if False else x
    else:
        px = x
    if alpha < 0.999:
        img = img.copy()
        img.putalpha(img.getchannel("A").point(lambda v: int(v * alpha)))
    canvas.alpha_composite(img, (int(px), int(y)))


def blit_layer(canvas, img, cx, cy, sc, alpha, ox=0.0, oy=0.0):
    """以 (cx,cy) 为中心放置图层（缩放围绕中心）。"""
    if alpha <= 0.004:
        return
    w, h = img.size
    if abs(sc - 1.0) > 0.008:
        nw, nh = max(1, int(w * sc)), max(1, int(h * sc))
        img2 = img.resize((nw, nh), Image.LANCZOS)
    else:
        img2 = img
    if alpha < 0.999:
        img2 = img2.copy()
        img2.putalpha(img2.getchannel("A").point(lambda v: int(v * alpha)))
    canvas.alpha_composite(img2, (int(cx - img2.width / 2.0 + ox), int(cy - img2.height / 2.0 + oy)))


def build_word(word, label, col, outdir):
    os.makedirs(outdir, exist_ok=True)
    probe = ImageDraw.Draw(Image.new("L", (8, 8)))
    # 字号只受高度约束；长词靠横向压缩适配宽度，保证四词视觉字高一致
    size = int(MAX_TEXT_H * 1.8)
    font = None
    while size > 10:
        f = ImageFont.truetype(FONT_PATH, size)
        bb = probe.textbbox((0, 0), label, font=f)
        if (bb[3] - bb[1]) * 0.92 <= MAX_TEXT_H:
            font = f
            break
        size -= 2
    if font is None:
        font = ImageFont.truetype(FONT_PATH, 14)

    fat = max(1, int(font.size * 0.082))
    base = H * 0.70

    raw = []
    for ch in label:
        tmp = Image.new("L", (W, H), 0)
        ImageDraw.Draw(tmp).text((0, base), ch, font=font, fill=255,
                                 anchor="ls", stroke_width=fat, stroke_fill=255)
        bb = tmp.getbbox()
        if bb is None:
            continue
        gm = tmp.crop((bb[0], bb[1], bb[2], bb[3]))
        sq = 1.0 if ch in "!.,?" else 1.14
        gm = gm.resize((max(1, int(gm.width * sq)), max(1, int(gm.height * 0.92))), Image.LANCZOS)
        raw.append({"mask": gm, "w": gm.width, "h": gm.height, "top": bb[1]})

    gap = 6.0 * SS
    tw = sum(g["w"] for g in raw) + gap * (len(raw) - 1)
    fx = min(1.0, MAX_TEXT_W / max(tw, 1.0))
    if fx < 1.0:
        gap *= fx
        for g in raw:
            g["mask"] = g["mask"].resize((max(1, int(g["w"] * fx)), g["h"]), Image.LANCZOS)
            g["w"] = g["mask"].width

    pen = 0.0
    for g in raw:
        g["x"] = pen
        pen += g["w"] + gap
    total = pen - gap
    off_x = (W - total) / 2.0

    glyphs = []
    for g in raw:
        gl = build_glyph(g["mask"], col)
        # 图层左上角 = 字块左上 - PAD
        g["layers"] = gl
        g["left"] = g["x"] + off_x - PAD
        g["topL"] = g["top"] - PAD
        g["cx"] = g["left"] + gl["white"].width / 2.0
        g["cy"] = g["topL"] + gl["white"].height / 2.0
        glyphs.append(g)

    xs0 = min(g["left"] for g in glyphs)
    xs1 = max(g["left"] + g["layers"]["white"].width for g in glyphs)
    ys0 = min(g["topL"] for g in glyphs)
    ys1 = max(g["topL"] + g["layers"]["white"].height for g in glyphs)

    capT = max(g["h"] for g in glyphs)
    txt_cy = (ys0 + ys1) / 2.0

    PL = max(int(34 * SS), int(capT * 0.52))
    PT = max(int(12 * SS), int(capT * 0.18))
    wingL = wing_art(PL, PT, [(136.0, 0.82), (180.0, 1.0), (224.0, 0.82)], col)
    wingR = wing_art(PL, PT, [(26.0, 0.86), (-12.0, 1.0)], col, mirror=True)
    pivotL = (xs0 - 3 * SS, txt_cy + 2 * SS)
    pivotR = (xs1 + 1.5 * SS, txt_cy + 2 * SS)

    # 整串（含翅膀）统一居中
    bx0 = min(xs0, pivotL[0] - wingL[0][0].width / 2.0)
    bx1 = max(xs1, pivotR[0] + wingR[0][0].width / 2.0)
    by0 = min(ys0, txt_cy - wingL[1][0].height / 2.0)
    by1 = max(ys1, txt_cy + wingL[1][0].height / 2.0)
    base_dx = W / 2.0 - (bx0 + bx1) / 2.0
    base_dy = H / 2.0 - (by0 + by1) / 2.0

    n = len(glyphs)
    OUT_START = 13.5
    conf = make_confetti(bx0, bx1, txt_cy, capT)

    for f in range(FRAMES):
        canvas = Image.new("RGBA", (W, H), (0, 0, 0, 0))

        k = min(1.0, max(0.0, (f - OUT_START) / (FRAMES - 1 - OUT_START))) if f > OUT_START else 0.0
        g_scale = 1.0 - 0.42 * (k ** 1.4)
        g_alpha = 1.0 - 0.92 * (k ** 1.15)
        g_ox = -0.26 * W * (k ** 1.4)
        g_oy = -0.09 * H * (k ** 1.4)

        # 每个字母本帧的状态
        states = []
        for i, g in enumerate(glyphs):
            t = f - i * 0.85
            if t < 0:
                states.append(None)
                continue
            dy_c, al = _lerp_entry(t)
            dy = dy_c * capT
            if t >= len(ENTRY) - 1 and k <= 0:
                dy += 0.038 * capT * math.sin(2 * math.pi * (f - n) / 5.2 + i * 1.05)
            sc = g_scale
            alpha = g_alpha * al
            if k > 0:
                span = max(1.0, (FRAMES - 1 - OUT_START) - n * 0.85)
                oi = min(1.0, max(0.0, (k * (FRAMES - 1 - OUT_START) - i * 0.95) / span))
                alpha *= 1.0 - 0.72 * (oi ** 1.05)
            states.append({"dy": dy, "sc": sc, "alpha": alpha, "dy_c": dy_c, "i": i})

        # 1) 全部投影（跟随字形，最底）
        for g, st in zip(glyphs, states):
            if st is None:
                continue
            blit_layer(canvas, g["layers"]["shadow"], g["cx"], g["cy"], st["sc"], st["alpha"] * 1.0,
                       g_ox + 1.2 * SS, g_oy + st["dy"] + 1.6 * SS)
        # 2) 全部白边
        for g, st in zip(glyphs, states):
            if st is None:
                continue
            blit_layer(canvas, g["layers"]["white"], g["cx"], g["cy"], st["sc"], st["alpha"],
                       g_ox, g_oy + st["dy"])
        # 3) 全部填充
        for g, st in zip(glyphs, states):
            if st is None:
                continue
            blit_layer(canvas, g["layers"]["fill"], g["cx"], g["cy"], st["sc"], st["alpha"],
                       g_ox, g_oy + st["dy"])
        # 4) 全部内边
        for g, st in zip(glyphs, states):
            if st is None:
                continue
            blit_layer(canvas, g["layers"]["inner"], g["cx"], g["cy"], st["sc"], st["alpha"],
                       g_ox, g_oy + st["dy"])

        # 翅膀：最后一个字母入场后弹出，带 overshoot
        bt = f - (n - 1) - 0.3
        if bt >= 0:
            bar = 0.72 if bt < 1 else 1.0
            bsc = 1.16 if bt < 1 else (0.96 if bt < 2 else 1.0)
            bar *= g_alpha
            for p, ox, oy in wingL:
                blit_layer(canvas, p, pivotL[0] + ox + p.width / 2.0, pivotL[1] + oy + p.height / 2.0,
                           bsc, bar, g_ox, g_oy)
            for p, ox, oy in wingR:
                blit_layer(canvas, p, pivotR[0] + ox + p.width / 2.0, pivotR[1] + oy + p.height / 2.0,
                           bsc, bar, g_ox, g_oy)

        ca = min(1.0, max(0.0, (f - 1) / 3.0)) * g_alpha
        draw_confetti(canvas, conf, f, ca)

        canvas = canvas.rotate(5, resample=Image.BICUBIC, center=(W / 2.0, H / 2.0))
        canvas.resize((OUT_W, OUT_H), Image.LANCZOS).save(
            os.path.join(outdir, "praise_%s_%02d.png" % (word, f)))
    return total, capT


if __name__ == "__main__":
    for w, lab, col in WORDS:
        tw, cap = build_word(w, lab, col, FX)
        print("%-10s text=%5.0f  cap=%4.0f" % (w, tw, cap))
