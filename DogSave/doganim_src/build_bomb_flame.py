"""炸弹序列帧：主体静止不动，只有引信火苗在烧。

旧做法是整张图 ±3% 缩放 + 火花提亮，看起来像"炸弹在呼吸"，火苗本身是死的。
这里改成：把引信尖端的火苗从原图里剥成独立图层，主体保持原样（火苗区域压暗当余烬），
每帧让火苗绕引信末端做形变（纵向窜动 + 轻微扭转 + 明暗），叠三层（外焰/主焰/焰尖）。

用法：python3 build_bomb_flame.py
"""
import math
import os

import numpy as np
from PIL import Image, ImageFilter

SRC = "/tmp/bomb_gen.png"
ROOT = os.path.dirname(os.path.dirname(os.path.abspath(__file__)))
OUT = os.environ.get("BOMB_OUT") or os.path.join(
    ROOT, "assets", "assetsPackage", "ui", "uigamemain", "fx", "bomb")

SIZE = 140          # 画布边长（与 .png.meta 里记录的 140x140 必须一致）
FRAMES = 10
MAX_W, MAX_H = 138, 136

# 火苗在原图里的裁切窗口（缩放后坐标，128x136 坐标系）
FX0, FY0, FX1, FY1 = 70, 0, 112, 40
ANCHOR = (79.0, 31.0)   # 引信末端 / 火苗根部

# 每帧三层火焰的 (纵向缩放, 横向缩放, 旋转角, 额外上移)
OUTER = [(0.96, 0.96, -11, 0.2), (1.10, 1.02, -3, -0.6), (1.22, 1.08, 6, -1.4),
         (1.34, 1.12, 1, -1.9), (1.40, 1.14, -7, -2.2), (1.30, 1.10, -10, -1.7),
         (1.18, 1.06, 9, -1.0), (1.05, 1.00, 3, -0.4), (0.94, 0.95, -4, 0.3)]
MAIN = [(0.90, 0.96, 8, 0.1), (1.00, 1.00, 2, -0.4), (1.08, 1.04, -6, -0.8),
        (0.97, 0.99, -2, -0.5), (0.95, 0.99, 5, -0.3), (1.05, 1.02, 7, -0.7),
        (1.12, 1.05, -8, -1.0), (1.00, 1.00, -1, -0.4), (0.92, 0.97, 6, 0.1)]
TIP = [(1.00, 0.98, 7, -0.3), (1.14, 1.04, 2, -0.9), (1.30, 1.10, -9, -1.8),
       (1.20, 1.06, 5, -1.4), (1.08, 1.02, 9, -0.9), (1.26, 1.09, -3, -1.9),
       (1.36, 1.14, -5, -2.2), (1.12, 1.03, 3, -0.9), (1.02, 0.99, 5, -0.4)]


def load_body():
    src = Image.open(SRC).convert("RGBA")
    src = src.crop(src.getbbox())
    s = min(MAX_W / src.width, MAX_H / src.height)
    return src.resize((int(src.width * s), int(src.height * s)), Image.LANCZOS)


def yellow_mask(img):
    a = np.asarray(img).astype(np.int16)
    r, g, b, al = a[..., 0], a[..., 1], a[..., 2], a[..., 3]
    return ((r > 200) & (g > 145) & (b < 195) & ((r - b) > 50) & (al > 50))


def build():
    body = load_body()
    w, h = body.size
    ox, oy = (SIZE - w) // 2, (SIZE - h) // 2

    # --- 火苗层：裁窗口内的黄色像素（不带引信的金棕）
    win = body.crop((FX0, FY0, FX1, FY1))
    m = yellow_mask(win)
    mm = np.zeros_like(m, np.uint8)
    mm[m] = 255
    soft = Image.fromarray(mm, "L").filter(ImageFilter.GaussianBlur(0.8))
    flame = win.copy()
    flame.putalpha(Image.fromarray(
        (np.asarray(soft).astype(np.float32) *
         (np.asarray(win.split()[3]).astype(np.float32) / 255.0)).astype(np.uint8), "L"))
    flame = flame.crop(flame.getbbox())

    # --- 主体：火苗区域压暗，当作还没烧起来的余烬，避免和动态火苗叠成双影
    burn = Image.fromarray(mm, "L").filter(ImageFilter.MaxFilter(9)).filter(
        ImageFilter.GaussianBlur(2.0))
    # 贴回整张 body 坐标系（窗口内才是火苗）
    burn_full = Image.new("L", (w, h), 0)
    burn_full.paste(burn, (FX0, FY0))
    arr = np.asarray(body).astype(np.float32).copy()
    k = 1.0 - 0.62 * (np.asarray(burn_full).astype(np.float32) / 255.0)[..., None]
    arr[..., :3] *= k
    body_dark_small = Image.fromarray(np.clip(arr, 0, 255).astype(np.uint8), "RGBA")
    body_dark = Image.new("RGBA", (SIZE, SIZE), (0, 0, 0, 0))
    body_dark.paste(body_dark_small, (ox, oy), body_dark_small)

    ax, ay = ox + ANCHOR[0], oy + ANCHOR[1]
    fw, fh = flame.size
    base = Image.new("RGBA", (SIZE, SIZE), (0, 0, 0, 0))
    base.paste(flame, (ox + FX0, oy + FY0), flame)

    def warp(sx, sy, deg, dy):
        """以引信末端为锚点，对火苗层做缩放+旋转（反向仿射）。"""
        ca, sa = math.cos(math.radians(deg)), math.sin(math.radians(deg))
        sxx, syy = sx, sy * 1.0
        a = ca / sxx
        b = sa / sxx
        c = ax - a * ax - b * (ay - dy)
        d = -sa / syy
        e = ca / syy
        f = (ay - dy) - d * ax - e * (ay - dy)
        return base.transform((SIZE, SIZE), Image.AFFINE, (a, b, c, d, e, f),
                              resample=Image.BICUBIC)

    def tint(img, rgb, amt):
        a = np.asarray(img).astype(np.float32)
        a[..., 0] = a[..., 0] * (1 - amt) + rgb[0] * amt
        a[..., 1] = a[..., 1] * (1 - amt) + rgb[1] * amt
        a[..., 2] = a[..., 2] * (1 - amt) + rgb[2] * amt
        return Image.fromarray(np.clip(a, 0, 255).astype(np.uint8), "RGBA")

    def fade(img, k):
        a = np.asarray(img).astype(np.float32)
        a[..., 3] *= k
        return Image.fromarray(np.clip(a, 0, 255).astype(np.uint8), "RGBA")

    out = []
    for i in range(FRAMES):
        canvas = body_dark.copy()
        j = 0 if i == FRAMES - 1 else i   # 末帧复用首帧参数 → 首末完全一致
        osy, osx, oang, ody = OUTER[j]
        canvas = Image.alpha_composite(canvas, fade(tint(warp(osx, osy, oang, ody), (255, 138, 40), 0.55), 0.50))
        msy, msx, mang, mdy = MAIN[j]
        canvas = Image.alpha_composite(canvas, warp(msx, msy, mang, mdy))
        tsy, tsx, tang, tdy = TIP[j]
        canvas = Image.alpha_composite(canvas, fade(tint(warp(tsx, tsy, tang, tdy), (255, 248, 205), 0.70), 0.62))
        out.append(canvas)

    os.makedirs(OUT, exist_ok=True)
    for i, im in enumerate(out):
        im.save(os.path.join(OUT, "bomb_%02d.png" % i))
    return out


if __name__ == "__main__":
    frames = build()
    print("bomb flame ok:", len(frames), "frames ->", OUT)
