import os, sys, colorsys
from PIL import Image

root = "assets/assetsPackage/ui/uigamemain"
COLORS = ["orange", "pink", "blue", "green", "purple", "yellow", "mint", "grey"]


def dominant(path):
    im = Image.open(path).convert("RGBA")
    im.thumbnail((64, 64))
    px = im.load()
    w, h = im.size
    hist = {}
    for y in range(h):
        for x in range(w):
            r, g, b, a = px[x, y]
            if a < 200:
                continue
            mx, mn = max(r, g, b), min(r, g, b)
            if mx < 60:          # 太暗（描边/阴影）
                continue
            if mx - mn < 25:     # 接近灰白
                continue
            key = (r // 24, g // 24, b // 24)
            hist[key] = hist.get(key, 0) + 1
    if not hist:
        return None
    (r, g, b), n = max(hist.items(), key=lambda kv: kv[1])
    r, g, b = r * 24 + 12, g * 24 + 12, b * 24 + 12
    hh, ss, vv = colorsys.rgb_to_hsv(r / 255, g / 255, b / 255)
    return (round(hh * 360), round(ss * 100), round(vv * 100), n)


print("=== 静态狗脸（基准）===")
base = {}
for c in COLORS:
    p = root + "/atlas/dogface_%s.png" % c
    if not os.path.exists(p):
        print("  %-7s <缺文件>" % c)
        continue
    d = dominant(p)
    base[c] = d
    print("  %-7s hue=%-4s sat=%-4s val=%-4s n=%s" % (c, d[0], d[1], d[2], d[3]))

print()
print("=== 序列帧 idle 首帧 / 中帧 / 末帧 ===")
bad = []
for c in COLORS:
    d = root + "/dogAtlas/%s/idle" % c
    if not os.path.isdir(d):
        print("  %-7s <无目录>" % c)
        continue
    files = sorted(f for f in os.listdir(d) if f.endswith(".png"))
    picks = [files[0], files[len(files) // 2], files[-1]]
    row = []
    for f in picks:
        r = dominant(os.path.join(d, f))
        row.append(r)
    b = base.get(c)
    line = "  %-7s " % c
    for f, r in zip(picks, row):
        if r is None:
            line += "%s=None  " % f
            continue
        dh = abs(r[0] - b[0]) if b else 0
        dh = min(dh, 360 - dh)
        flag = "" if dh <= 25 else "  <<< 色相不符"
        if dh > 25:
            bad.append((c, f, r, b))
        line += "%s hue=%s%s  " % (f, r[0], flag)
    print(line)

print()
print("色相不符的帧：", len(bad))
for c, f, r, b in bad:
    print("  %s/%s hue=%s  基准=%s" % (c, f, r[0], b[0] if b else "?"))
