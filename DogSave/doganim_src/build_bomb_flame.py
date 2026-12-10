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
# 引信绝对静止：只有锚点「以上」的像素参与形变，锚点以下（引信本体）每帧原样贴回。
# 之前是按颜色分火苗/引信，但引信的金黄和火苗的亮黄在色相上几乎连续，分不干净，
# 结果引信尖端跟着火苗一起抖。改成按几何切：锚点以上才动。
FLAME_YMAX = int(ANCHOR[1])

# 每帧三层火焰的 (纵向缩放, 横向缩放, 旋转角, 额外上移)
OUTER = [(0.94, 1.00, -6, 0.4), (1.00, 1.01, -2, -0.4), (1.05, 1.02, 5, -0.9),
         (1.09, 1.03, 2, -1.3), (1.10, 1.03, -5, -1.5), (1.07, 1.02, -7, -1.1),
         (1.03, 1.01, 6, -0.7), (0.98, 1.00, 3, -0.2), (0.92, 0.99, -3, 0.4)]
MAIN = [(0.86, 0.98, 6, 0.3), (0.96, 1.00, 1, -0.5), (1.06, 1.02, -5, -0.9),
        (0.98, 1.00, -2, -0.6), (0.92, 0.99, 4, -0.3), (1.02, 1.01, 6, -0.8),
        (1.10, 1.03, -7, -1.1), (0.98, 1.00, -1, -0.5), (0.90, 0.98, 5, 0.2)]
TIP = [(0.92, 0.98, 5, 0.2), (1.06, 1.00, 1, -0.8), (1.22, 1.02, -7, -1.6),
       (1.10, 1.01, 4, -1.2), (0.98, 0.99, 8, -0.7), (1.16, 1.01, -2, -1.7),
       (1.28, 1.02, -4, -2.0), (1.04, 1.00, 2, -0.8), (0.94, 0.99, 4, 0.1)]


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
    # 锚点以下一律不算火苗（引信本体），保证它不参与任何形变
    ygrid = np.arange(FY0, FY1)[:, None]
    m = m & (ygrid < FLAME_YMAX)
    mm = np.zeros_like(m, np.uint8)
    mm[m] = 255
    mm = ((mm > 110) * 255).astype(np.uint8)          # 先硬阈值，去掉一圈半透明毛边
    soft = Image.fromarray(mm, "L").filter(ImageFilter.GaussianBlur(0.45))
    flame = win.copy()
    flame.putalpha(Image.fromarray(
        (np.asarray(soft).astype(np.float32) *
         (np.asarray(win.split()[3]).astype(np.float32) / 255.0)).astype(np.uint8), "L"))
    flame = flame.crop(flame.getbbox())
    # RGB bleed：把「alpha=0 处的 RGB」也染成火焰色。否则仿射插值会把窗口里的
    # 紫色炸弹／暗背景一起插进来，帧上出现一块块脏褐色（之前 F4 顶部那块就是）。
    _fa = np.asarray(flame).astype(np.float32)
    _al = _fa[..., 3:4] / 255.0
    _fuel = np.array([255.0, 196.0, 92.0], dtype=np.float32)
    _fa[..., :3] = _fa[..., :3] * _al + _fuel * (1.0 - _al)
    flame = Image.fromarray(np.clip(_fa, 0, 255).astype(np.uint8), "RGBA")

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
    # 画布底色必须是「火焰色 + alpha 0」，不能用 (0,0,0,0)：
    # 仿射 + BICUBIC 在边缘会采到空白像素，RGB 被拉黑、alpha 还留着，
    # 于是火苗旁边就挂出一块灰黑脏块。
    base = Image.new("RGBA", (SIZE, SIZE), (255, 200, 96, 0))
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
                              resample=Image.BICUBIC, fillcolor=(255, 200, 96, 0))

    # TIP 层只保留「离锚点较远」的焰尖：整片火焰放大成淡黄副本会在火苗上方糊出一块
    # 米白雾，看起来像脏棉花。加一层径向权重，近焰心不给 TIP。
    _yy, _xx = np.mgrid[0:SIZE, 0:SIZE]
    _dist = np.hypot(_xx - ax, _yy - ay)
    TIPW = Image.fromarray((np.clip((_dist - 5.5) / 9.0, 0, 1) * 255).astype(np.uint8), "L")

    # OUTER 改成「根部热光」：只在锚点附近一圈亮橙，往外淡出。
    # 原来它是整片火焰放大 1.1 倍的暗橙副本，叠在深色背景上就是一块灰棕脏块。
    ROOTW = Image.fromarray((np.clip((15.0 - _dist) / 8.0, 0, 1) * 255).astype(np.uint8), "L")

    def tint(img, rgb, amt):
        a = np.asarray(img).astype(np.float32)
        a[..., 0] = a[..., 0] * (1 - amt) + rgb[0] * amt
        a[..., 1] = a[..., 1] * (1 - amt) + rgb[1] * amt
        a[..., 2] = a[..., 2] * (1 - amt) + rgb[2] * amt
        return Image.fromarray(np.clip(a, 0, 255).astype(np.uint8), "RGBA")

    def fade(img, k, gamma=1.6):
        a = np.asarray(img).astype(np.float32)
        al = a[..., 3] / 255.0
        a[..., 3] = (al ** gamma) * 255.0 * k
        return Image.fromarray(np.clip(a, 0, 255).astype(np.uint8), "RGBA")

    # 锚点以下的原始像素（引信 + 炸弹局部），每帧最后原样贴回 → 引信逐像素不动。
    # 贴回带上 30→34 的羽化带：既让火苗不会溢出到锚点下方，又不会出现一条硬切线。
    KEEP_Y0 = FLAME_YMAX - 1
    keep_box = (FX0, KEEP_Y0, FX1, FY1)
    keep = body.crop(keep_box).copy()
    _ka = np.asarray(keep.split()[3]).astype(np.float32)
    _rows = np.arange(keep.size[1])[:, None] + KEEP_Y0
    _wgt = np.clip((_rows - (KEEP_Y0 - 1)) / 4.0, 0.0, 1.0)
    keep_mask = Image.fromarray((_ka * _wgt).astype(np.uint8), "L")

    out = []
    for i in range(FRAMES):
        canvas = body_dark.copy()
        j = 0 if i == FRAMES - 1 else i   # 末帧复用首帧参数 → 首末完全一致
        osy, osx, oang, ody = OUTER[j]
        outr = fade(tint(warp(osx, osy, oang, ody), (255, 154, 44), 0.62), 0.55, 1.2)
        _oa = np.asarray(outr).astype(np.float32)
        _oa[..., 3] *= (np.asarray(ROOTW).astype(np.float32) / 255.0)
        outr = Image.fromarray(np.clip(_oa, 0, 255).astype(np.uint8), "RGBA")
        canvas = Image.alpha_composite(canvas, outr)
        msy, msx, mang, mdy = MAIN[(j + 3) % 9]
        canvas = Image.alpha_composite(canvas, warp(msx, msy, mang, mdy))
        tsy, tsx, tang, tdy = TIP[(j + 6) % 9]
        # TIP 层是「整片火焰放大 1.28 倍的淡黄副本」，叠出来就是火苗外围一圈
        # 发灰的幽灵轮廓（F0/F4/F5 那块灰绿就是它）。焰尖白热改由 MAIN 的纵向
        # 拉伸 + 根部热光表达，不再单独叠一层。
        pass
        _px, _py = ox + keep_box[0], oy + keep_box[1]
        canvas.paste((0, 0, 0, 0), (_px, _py, _px + keep.size[0], _py + keep.size[1]))
        canvas.paste(keep, (_px, _py), keep_mask)
        out.append(canvas)

    os.makedirs(OUT, exist_ok=True)
    for i, im in enumerate(out):
        im.save(os.path.join(OUT, "bomb_%02d.png" % i))
    return out


if __name__ == "__main__":
    frames = build()
    print("bomb flame ok:", len(frames), "frames ->", OUT)
