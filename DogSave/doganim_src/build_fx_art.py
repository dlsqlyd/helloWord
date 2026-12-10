#!/usr/bin/env python3
# -*- coding: utf-8 -*-
"""DogSave 特效序列帧美术生成器（bomb / boom / praise）。

只替换 PNG 像素：文件名、尺寸、meta 全部保持不变，因此 .anim 里的
SpriteFrame uuid 引用不受影响，工程无需重新绑定。

用法：python3 build_fx_art.py [bomb|boom|praise|all]
"""
import os, sys, math
import numpy as np
from PIL import Image, ImageDraw, ImageFont, ImageFilter

ROOT = os.path.dirname(os.path.dirname(os.path.abspath(__file__)))
FX = os.path.join(ROOT, "assets", "assetsPackage", "ui", "uigamemain", "fx")


def smoothstep(e0, e1, x):
    """支持 e1 < e0（反向渐变）的 smoothstep。"""
    d = e1 - e0
    if abs(d) < 1e-6:
        return (np.asarray(x) > e0).astype(np.float32)
    t = np.clip((x - e0) / d, 0.0, 1.0)
    return t * t * (3.0 - 2.0 * t)


# ---------------------------------------------------------------- bomb
def build_bomb(src_path, out_dir, frames=5, size=140):
    """无数字炸弹 + 循环脉动（整体缩放 + 引信火花闪烁）。"""
    src = Image.open(src_path).convert("RGBA")
    bbox = src.getbbox()
    src = src.crop(bbox)
    # 对齐原帧构图：主体 bbox 高约 130、宽不超过 133，中心落在 (72.5, 70)
    max_w, max_h = 138, 136
    scale = min(max_w / src.width, max_h / src.height)
    w, h = max(1, int(round(src.width * scale))), max(1, int(round(src.height * scale)))
    src = src.resize((w, h), Image.LANCZOS)

    # 火花（黄色高饱和像素，取右上区域）掩膜，用于闪烁
    arr = np.asarray(src).astype(np.float32)
    r, g, b, a = arr[..., 0], arr[..., 1], arr[..., 2], arr[..., 3]
    spark = ((r > 195) & (g > 135) & (b < 165) & (a > 40)).astype(np.float32)
    yy = np.arange(src.height)[:, None] / src.height
    xx = np.arange(src.width)[None, :] / src.width
    spark *= ((xx > 0.55) & (yy < 0.55)).astype(np.float32)
    spark_img = Image.fromarray((spark * 255).astype(np.uint8), "L").filter(
        ImageFilter.GaussianBlur(10)
    )
    spark_np = np.asarray(spark_img).astype(np.float32) / 255.0

    sy, sx = int(round(70 - h / 2)), int(round(72.5 - w / 2))
    base = Image.new("RGBA", (size, size), (0, 0, 0, 0))
    base.paste(src, (sx, sy), src)

    # 火花辉光掩膜（画布坐标，只取贴图区域）
    spark_canvas = np.zeros((size, size), dtype=np.float32)
    h2, w2 = min(src.height, sy + src.height), min(src.width, sx + src.width)
    spark_canvas[sy:sy + h2, sx:sx + w2] = spark_np[:h2, :w2]

    # 循环相位：5 帧走完一个正弦周期，帧 4 → 帧 0 无缝
    amp_scale = 0.032
    glow = [0.30, 0.78, 0.40, 0.88, 0.48]
    warm = np.array([1.00, 0.86, 0.42], dtype=np.float32)
    for i in range(frames):
        g_amt = glow[i % len(glow)]
        arr = np.asarray(base).astype(np.float32).copy()
        arr[..., :3] += spark_canvas[..., None] * warm * (255.0 * 0.55 * g_amt)
        arr[..., :3] = np.clip(arr[..., :3], 0, 255)
        arr[..., 3] = np.maximum(arr[..., 3], spark_canvas * 255.0 * 0.22 * g_amt)
        lit = Image.fromarray(arr.astype(np.uint8), "RGBA")

        s = 1.0 + amp_scale * math.sin(2 * math.pi * i / frames)
        nw = max(1, int(round(size * s)))
        zoom = lit.resize((nw, nw), Image.LANCZOS)
        big = Image.new("RGBA", (max(nw, size) + 4, max(nw, size) + 4), (0, 0, 0, 0))
        big.paste(zoom, ((big.width - nw) // 2, (big.height - nw) // 2), zoom)
        canvas = big.crop(((big.width - size) // 2, (big.height - size) // 2,
                           (big.width - size) // 2 + size, (big.height - size) // 2 + size))
        canvas.save(os.path.join(out_dir, "bomb_%02d.png" % i))


# ---------------------------------------------------------------- boom
def build_boom(out_dir, src_path, frames=6, size=280, content=206):
    """以 AI 生成的爆炸主图为底，做「炸开 → 铺满 → 消散」6 帧。

    帧间只做整体缩放 / 透明度 / 高光衰减，不做形变 —— 单张图逐帧扩张
    比程序化星形更耐看，也不会出现「靶子」感。
    """
    src = Image.open(src_path).convert("RGBA")
    src = src.crop(src.getbbox())
    scale = content / max(src.width, src.height)
    w, h = max(1, int(round(src.width * scale))), max(1, int(round(src.height * scale)))
    src = src.resize((w, h), Image.LANCZOS)

    # hero 图整体做过曝（中心接近纯白），先压一点亮度让橙黄更实
    arr = np.asarray(src).astype(np.float32)
    arr[..., :3] = np.clip(arr[..., :3] * 0.96 + np.array([8, 0, -4], np.float32), 0, 255)
    src = Image.fromarray(arr.astype(np.uint8), "RGBA")

    steps = [
        # (缩放, 透明度)：先小亮团炸开，再铺满，最后靠透明度消散（不混白，避免发灰）
        (0.50, 0.92),
        (0.72, 1.00),
        (0.90, 1.00),
        (1.04, 0.96),
        (1.16, 0.56),
        (1.28, 0.22),
    ]
    for i in range(frames):
        s, a = steps[i % len(steps)]
        fw, fh = max(1, int(w * s)), max(1, int(h * s))
        img = src.resize((fw, fh), Image.LANCZOS)
        ai = np.asarray(img).astype(np.float32).copy()
        ai[..., 3] = np.clip(ai[..., 3] * a, 0, 255)
        img = Image.fromarray(ai.astype(np.uint8), "RGBA")
        canvas = Image.new("RGBA", (size, size), (0, 0, 0, 0))
        canvas.paste(img, ((size - fw) // 2, (size - fh) // 2), img)
        canvas.save(os.path.join(out_dir, "boom_%02d.png" % i))


# ---------------------------------------------------------------- praise
WORDS = [
    ("nice", 1.0), ("wow", 1.0), ("perfect", 1.0), ("well_done", 1.0),
]
PALETTE = {
    "nice":      ((0.46, 0.94, 0.64), (0.10, 0.68, 0.42)),
    "wow":       ((0.82, 0.64, 1.00), (0.52, 0.26, 0.82)),
    "perfect":   ((1.00, 0.88, 0.40), (0.96, 0.60, 0.06)),
    "well_done": ((0.70, 0.93, 0.44), (0.34, 0.68, 0.16)),
}
FONT = "/System/Library/Fonts/Supplemental/Arial Rounded Bold.ttf"


def _text_mask(text, font, W, H, pad):
    canvas = Image.new("L", (W, H), 0)
    d = ImageDraw.Draw(canvas)
    bbox = d.textbbox((0, 0), text, font=font)
    tw, th = bbox[2] - bbox[0], bbox[3] - bbox[1]
    d.text(((W - tw) / 2 - bbox[0], (H - th) / 2 - bbox[1]), text, font=font, fill=255)
    return canvas


def _fit_font(text, max_w, max_h, ss):
    """4x 超采样下找一个既撑满宽度又不超高的字号。"""
    lo, hi = 8, int(max_h * 1.6)
    best = lo
    while lo <= hi:
        mid = (lo + hi) // 2
        f = ImageFont.truetype(FONT, mid)
        b = ImageDraw.Draw(Image.new("L", (1, 1))).textbbox((0, 0), text, font=f)
        if (b[2] - b[0]) <= max_w and (b[3] - b[1]) <= max_h:
            best = mid
            lo = mid + 1
        else:
            hi = mid - 1
    return ImageFont.truetype(FONT, best)


def _gradient(W, H, top, bottom):
    ramp = np.linspace(0, 1, H, dtype=np.float32)[:, None, None]
    arr = np.array(top, np.float32)[None, None, :] * (1 - ramp) + np.array(bottom, np.float32)[None, None, :] * ramp
    return Image.fromarray((np.repeat(arr, W, axis=1) * 255).clip(0, 255).astype(np.uint8), "RGB")


def _praise_sticker(word, size=(480, 200), ss=4):
    """渲一张高分辨率贴纸：底影 + 外发光 + 描边 + 渐变填充 + 顶部高光。"""
    W, H = size[0] * ss, size[1] * ss
    text = word.replace("_", " ").upper() + "!"
    top, bottom = PALETTE[word]
    font = _fit_font(text, int(W * 0.78), int(H * 0.52), ss)
    mask = _text_mask(text, font, W, H, 0)

    out = Image.new("RGBA", (W, H), (0, 0, 0, 0))

    # 1) 底部投影
    sh = Image.new("RGBA", (W, H), (0, 0, 0, 0))
    sh.paste((0, 0, 0, 110), (0, 0), mask.filter(ImageFilter.GaussianBlur(9 * ss)).point(lambda v: int(v * 0.6)))
    out = Image.alpha_composite(out, sh.transform(
        (W, H), Image.AFFINE, (1, 0, -2 * ss, 0, 1, -9 * ss), resample=Image.BICUBIC))

    # 2) 外发光
    glow = mask.filter(ImageFilter.GaussianBlur(12 * ss)).point(lambda v: int(v * 0.40))
    gl = Image.new("RGBA", (W, H), (0, 0, 0, 0))
    gl.paste((255, 255, 255, 255), (0, 0), glow)
    out = Image.alpha_composite(out, gl)

    # 3) 描边（膨胀）
    r = 5 * ss
    outline_mask = mask.filter(ImageFilter.MaxFilter(2 * r + 1))
    dark = tuple(int(c * 255 * 0.55) for c in bottom) + (255,)
    ol = Image.new("RGBA", (W, H), (0, 0, 0, 0))
    ol.paste(dark, (0, 0), outline_mask)
    out = Image.alpha_composite(out, ol)

    # 4) 渐变填充
    fill = _gradient(W, H, top, bottom).convert("RGBA")
    fl = Image.new("RGBA", (W, H), (0, 0, 0, 0))
    fl.paste(fill, (0, 0), mask)
    out = Image.alpha_composite(out, fl)

    # 5) 顶部高光（只在上半部分）
    hi = Image.new("L", (W, H), 0)
    g = np.asarray(mask, np.float32) / 255.0
    yy = np.arange(H, dtype=np.float32)[:, None] / H
    band = np.clip(1.0 - (yy - 0.18) / 0.34, 0, 1)
    hi = Image.fromarray((g * band * 255).clip(0, 255).astype(np.uint8), "L").filter(
        ImageFilter.GaussianBlur(3 * ss))
    hl = Image.new("RGBA", (W, H), (0, 0, 0, 0))
    hl.paste((255, 255, 255, 190), (0, 0), hi)
    out = Image.alpha_composite(out, hl)

    return out.rotate(-4, resample=Image.BICUBIC, center=(W / 2, H / 2))


def build_praise(out_dir, frames=8):
    # 入场 overshoot → 停留 → 上浮淡出
    keys = [
        (0.64, 0.0, 0.40, 2),
        (1.10, 0.0, 1.00, 0),
        (1.16, 0.0, 1.00, -2),
        (1.00, 0.0, 1.00, -4),
        (1.03, 0.0, 1.00, -7),
        (1.05, 0.0, 0.92, -12),
        (1.07, 0.0, 0.72, -19),
        (1.10, 0.0, 0.34, -28),
    ]
    for word, _ in WORDS:
        base = _praise_sticker(word)
        W, H = 480, 200
        for i in range(frames):
            s, dx, a, up = keys[i % len(keys)]
            fw, fh = int(W * s), int(H * s)
            img = base.resize((fw, fh), Image.LANCZOS)
            alpha = img.getchannel("A").point(lambda v: int(v * a))
            img.putalpha(alpha)
            canvas = Image.new("RGBA", (W, H), (0, 0, 0, 0))
            canvas.paste(img, (int((W - fw) / 2) + int(dx), int((H - fh) / 2) + int(up)), img)
            canvas.save(os.path.join(out_dir, "praise_%s_%02d.png" % (word, i)))


if __name__ == "__main__":
    what = sys.argv[1] if len(sys.argv) > 1 else "all"
    if what in ("bomb", "all"):
        build_bomb("/tmp/bomb_gen.png", os.path.join(FX, "bomb"))
        print("bomb  ok")
    if what in ("boom", "all"):
        build_boom(os.path.join(FX, "boom"), "/tmp/boom_gen.png")
        print("boom  ok")
    if what in ("praise", "all"):
        build_praise(os.path.join(FX, "praise"))
        print("praise ok")
