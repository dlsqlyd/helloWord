#!/usr/bin/env python3
# -*- coding: utf-8 -*-
"""PSD → UI 中间数据（IR）+ 图片导出。

由 Unity 编辑器窗口调用，也可以命令行单独跑：

    python3 build_ir.py --psd <psd路径> --project <工程根> --module setting \
        --work <临时目录> --png-subdir Assets/GameRes/ui/img/setting

输出：
    <work>/ir.json          预制体列表 + 节点树 + 图片映射
    <work>/png/*.png        待导入的图片（已按内容去重，命中的不导出）

一个 PSD 可以放多个 UI：顶层每个 `e_xxx_ui` 组各出一份 prefab，
名字就是组名去掉 `e_`（`e_setting_ui` → `setting_ui`）。

设计约束（见 psd2unity/docs/PSD转UI_方案冻结_v1.md）：
  · 只认 e_ 前缀 + 后缀表；同父重名直接报错
  · 无名层不出节点，烘焙进同组面积最大的有名 _img
  · 全画布遮罩 / 全透明层丢弃
  · 非 NORMAL 混合模式用 numpy 手算，不用 psd-tools 的合成
"""
import argparse
import base64
import hashlib
import io
import json
import os
import re
import sys
import urllib.error
import urllib.request
from concurrent.futures import ThreadPoolExecutor

import numpy as np
from PIL import Image, ImageDraw, ImageFont
from psd_tools import PSDImage

# ---------------------------------------------------------------- 常量

ROLE_BY_SUFFIX = {
    "img": "image",
    "btn": "btn",
    "txt": "text",
    "text": "text",
    "go": "group",
    "obj": "obj",      # 外链子预制体：整个子树不处理，只留一个引用点
}

IMPLEMENTED_SUFFIX = set(ROLE_BY_SUFFIX)

# PSD 里出现但本版不支持的语义后缀 → 直接报错，别静默放过
KNOWN_UNSUPPORTED = {"scroll", "cell", "state", "slider", "uscroll",
                     "rtf", "cimg", "effect"}

# Photoshop 的默认图层名（等于没起名）。中文版 PS 会起「矩形 9 / 形状 12 / 圆角矩形 9 / 组 1」
# 这种「形状词 + 空格 + 序号」，英文版是 "Rectangle 9" / "Shape 12"。
# 只认「形状词 + 序号」整串（序号必需），避免把 `Rectangle` / `文本` / `e_bg_rect_2_img`
# 这类人起的名误判成未命名 —— 误判成「未命名」会让人去 PS 里改一个本来就没问题的名字。
_UNNAMED_WORDS = ("图层", "Layer", "组", "Group", "矩形", "Rectangle", "形状", "Shape",
                  "椭圆", "Ellipse", "圆角矩形", "Rounded Rectangle", "直线", "Line",
                  "多边形", "Polygon", "文本", "Text")
UNNAMED_RE = re.compile(
    r"^(?:%s)\s+\d+$|^\d+\s*拷贝(?:\s+\d+)?$"
    % "|".join(re.escape(w) for w in _UNNAMED_WORDS))

# 同父重名时自动补的字母序号（老李 2026-12-02：要 a/b/c，不要 2/3）
DUP_LETTERS = "abcdefghijklmnopqrstuvwxyz"
ALL_SUFFIX = set(ROLE_BY_SUFFIX) | KNOWN_UNSUPPORTED


def dup_letter(i):
    """0->a, 25->z, 26->aa, 27->ab ……"""
    s = ""
    i += 1
    while i > 0:
        i, r = divmod(i - 1, 26)
        s = DUP_LETTERS[r] + s
    return s


def with_dup_letter(name, letter):
    """序号插在后缀前面：e_item44_obj -> e_item44a_obj。

    后缀要认全（含未实现的 _scroll 之类），否则 e_xxx_scroll 会被接成 e_xxx_scrolla，
    下次跑还是重名，白改。
    """
    suf = suffix_of(name)
    if suf and suf.lower() in ALL_SUFFIX:
        head = name[: -(len(suf) + 1)]
        return "%s%s_%s" % (head, letter, suf)
    return name + letter


def dedupe_sibling_names(node, log, path=""):
    """同父重名自动加字母后缀，递归处理整棵子树。返回改了名的条数。

    三个 e_item44_obj → e_item44a_obj / e_item44b_obj / e_item44c_obj（**每个都带字母**，
    不是只改后两个 —— 重名时没有哪一个是「正统」的）。

    改名只改本工具产出的节点名，不动 PSD 文件。`_obj` 的外链预制体名要保留原名
    （三个同名 _obj 通常是同一个子 prefab 的三个实例），所以把原名挂在
    `_p2u_orig_name` 上，build_node 取它去找 prefab。

    隐藏层不参与重名：它整棵都不进 prefab，既不占名字也不该被改名，否则一个可见节点
    会因为它那个「隐形兄弟」被改成 e_xxb_img，脚本里绑的名字莫名其妙多一个 b。
    """
    children = [l for l in node if l.visible]
    buckets = {}
    for l in children:
        buckets.setdefault(l.name, []).append(l)
    # 占用名分两份算：
    #   hidden_names —— 隐藏层的名字。它们不参与改名，但名字还在，新名不能撞上去。
    #   used         —— 可见层的名字。遇上同名批要整批改名时，把这一批的名字让出去。
    hidden_names = {l.name for l in node if not l.visible}
    used = {l.name for l in children}
    for name, same in buckets.items():
        if len(same) < 2:
            continue
        used.discard(name)       # 这一批整体要改，原名让出来
        for i, l in enumerate(same):
            k = i
            new = with_dup_letter(name, dup_letter(k))
            # 改出来的名字可能本来就有（可见层 e_xa_img，或隐藏层占着），往后顺延
            while new in used or new in hidden_names:
                k += 1
                new = with_dup_letter(name, dup_letter(k))
            used.add(new)
            l._p2u_orig_name = name
            l.name = new
            log.append({"path": path or "/", "old": name, "new": new})
    for l in children:
        if l.is_group():
            dedupe_sibling_names(l, log, (path + "/" + l.name) if path else l.name)
    return len(log)

SCRIM_AREA_RATIO = 0.90
MAX_BAKE_AREA = 0.25

JUSTIFY = {0: "left", 1: "right", 2: "center"}


# ---------------------------------------------------------------- 工具函数

def walk(node, parent=None):
    for layer in node:
        yield layer, parent
        if layer.is_group():
            yield from walk(layer, layer)


def strip_layer_names(psd):
    """清掉所有图层名首尾的空白（含不间断空格 \\xa0）。

    美术很容易在名字末尾多敲一个空格：`e_btn2_txt ` 和 `e_btn2_txt` 在 PS
    图层面板里长得一模一样，肉眼根本看不出来。但多这一个空格会让 e_ 前缀判断、
    后缀判断全部失配，最后报出来的还是「未命名图层」或「无前缀」这种完全指错
    方向的错误，人得盯着名字看半天。

    所以读进来先统一清一遍，再走后面的所有逻辑。返回改动条数，给 main 打印用。
    """
    n = 0
    for layer, _ in walk(psd):
        raw = layer.name
        clean = raw.replace("\u00a0", " ").strip()
        if clean != raw:
            layer.name = clean
            n += 1
    return n


def has_e_descendant(layer):
    """组里有没有 e_ 节点。有就不该把这个组压成一张图（会把子节点一起压平）。"""
    for l, _ in walk(layer):
        if l.name.startswith("e_"):
            return True
    return False


def area(bbox):
    return max(0, bbox[2] - bbox[0]) * max(0, bbox[3] - bbox[1])


def suffix_of(name):
    if not name.startswith("e_"):
        return None
    return name.rsplit("_", 1)[-1]


def count_layers(layer):
    """子树里的图层数（说清 _obj 节点跳过了多少层）。"""
    if not layer.is_group():
        return 0
    n = 0
    for l in layer:
        n += 1 + count_layers(l)
    return n


def rgba(layer, with_opacity=False):
    """图层自身像素（RGBA）。PSD 里每层都存了光栅，shape / text 也有。

    with_opacity=True 会把图层的「不透明度」乘进 alpha —— 单独出图时必须开，
    否则 `e_xxx_img` 这种设了 20% 不透明度的蒙层会导成实心块，
    Unity 里比 PS 里看到的深得多。

    注意 bake() 走的是 with_opacity=False：它自己在循环里乘 opacity，
    两边都乘就会乘两次。
    """
    im = layer.topil()
    if im is None:
        return None
    arr = np.asarray(im.convert("RGBA"))
    if not with_opacity:
        return arr
    op = getattr(layer, "opacity", 255)
    if op >= 255:
        return arr
    arr = arr.copy()
    arr[..., 3] = np.round(arr[..., 3].astype(np.float32) * (op / 255.0)).astype(arr.dtype)
    return arr


def blend(base, src, mode):
    """按混合模式把 src 叠到 base 上（都是 float 0..1，HxWx4）。"""
    cb, ab = base[..., :3], base[..., 3:4]
    cs, as_ = src[..., :3], src[..., 3:4]
    m = mode.upper()
    if m == "MULTIPLY":
        b = cb * cs
    elif m == "SCREEN":
        b = 1 - (1 - cb) * (1 - cs)
    elif m == "DIVIDE":
        b = np.clip(np.divide(cb, np.maximum(cs, 1e-6)), 0, 1)
    elif m == "OVERLAY":
        b = np.where(cb <= 0.5, 2 * cb * cs, 1 - 2 * (1 - cb) * (1 - cs))
    elif m in ("DARKEN", "LIGHTEN"):
        b = np.minimum(cb, cs) if m == "DARKEN" else np.maximum(cb, cs)
    else:
        b = cs  # NORMAL / 未支持的一律按普通叠加
    out = as_ * (1 - ab) * cs + as_ * ab * b + (1 - as_) * ab * cb
    ao = as_ + ab * (1 - as_)
    return np.concatenate([out, ao], axis=2)


def bake(layers, bbox):
    """把若干图层按 z 序（底→顶）合到 bbox 范围内，返回 RGBA uint8。"""
    x0, y0, x1, y1 = bbox
    w, h = x1 - x0, y1 - y0
    canvas = np.zeros((h, w, 4), dtype=np.float64)
    for layer in layers:
        a = rgba(layer)
        if a is None or not a.size:
            continue
        lx, ly = layer.bbox[0], layer.bbox[1]
        ox, oy = lx - x0, ly - y0
        sh, sw = a.shape[:2]
        # 目标画布上的落点
        dx0, dy0 = max(0, ox), max(0, oy)
        dx1, dy1 = min(w, ox + sw), min(h, oy + sh)
        if dx1 <= dx0 or dy1 <= dy0:
            continue
        sx0, sy0 = dx0 - ox, dy0 - oy
        sx1, sy1 = sx0 + (dx1 - dx0), sy0 + (dy1 - dy0)
        patch = a[sy0:sy1, sx0:sx1].astype(np.float64) / 255.0
        op = getattr(layer, "opacity", 255) / 255.0
        patch[..., 3] *= op
        mode = str(getattr(layer, "blend_mode", "NORMAL")).split(".")[-1]
        canvas[dy0:dy1, dx0:dx1] = blend(canvas[dy0:dy1, dx0:dx1], patch, mode)
    return (np.clip(canvas, 0, 1) * 255).astype(np.uint8)


def text_info(layer):
    # 规范稿里偶尔还会出现「像素化的 _txt」（图层被栅格化，或干脆是导出的图）。
    # 这种层取不到 text，硬取会直接 AttributeError 把整次导出打断，
    # 所以退化成「空内容 + 默认样式」，节点照样出，内容由美术/策划后补。
    is_type = getattr(layer, "kind", None) == "type"
    out = {
        "content": (layer.text or "").replace("\r", "\n") if is_type else "",
        "size": 30.0,
        "color": [0, 0, 0],
        "caps": 0,
        "tracking": 0,
        "align": "center",
        "stroke": None,
        "pixel": not is_type,
    }
    try:
        rs = layer.engine_dict["StyleRun"]["RunArray"][0]["StyleSheet"]["StyleSheetData"]
        out["size"] = float(rs.get("FontSize", 0) or 0)
        vals = rs["FillColor"]["Values"]
        out["color"] = [max(0, min(255, round(float(v) * 255))) for v in vals[-3:]]
        out["caps"] = int(getattr(rs.get("FontCaps", 0), "value", rs.get("FontCaps", 0)) or 0)
        out["tracking"] = int(getattr(rs.get("Tracking", 0), "value", rs.get("Tracking", 0)) or 0)
    except Exception:
        pass
    try:
        props = layer.engine_dict["ParagraphRun"]["RunArray"][0]["ParagraphSheet"]["Properties"]
        j = int(getattr(props.get("Justification", 2), "value",
                        props.get("Justification", 2)) or 0)
        out["align"] = JUSTIFY.get(j, "center")
    except Exception:
        pass
    try:
        for e in layer.effects or []:
            if type(e).__name__ == "Stroke" and getattr(e, "enabled", True):
                c = e.color
                out["stroke"] = {
                    "size": float(e.size),
                    "color": [int(c[b"Rd  "]), int(c[b"Grn "]), int(c[b"Bl  "])],
                }
                break
    except Exception:
        pass
    return out


# ---------------------------------------------------------------- 图片去重
#
# 先分清两件事：
#   · **落盘** —— 永远按图层原框、原尺寸、RGBA 带 alpha。不裁透明边、不缩放。
#   · **比对** —— 只决定「这张图要不要复用工程里已有的那张」，跟落盘尺寸无关。
#
# 比对分三层，从硬到软：
#   1. 规范像素哈希  —— 裁掉透明边后的 RGBA 原始字节做 sha256。
#      换编码器、换压缩、加 padding 都能对上，只要像素真的一样。
#   2. 归一化比对    —— 两张图各自拉伸到同一尺寸（12×12）再比灰度差 + dHash。
#      **尺寸不同也认**：200×100 和 100×40 只要拉伸后长得一样就算同一张。
#      尺寸、长宽比都只用来挡「横竖颠倒 / 极端细长」这种明显不是一回事的。
#   3. 人工/AI 复核   —— 前两层没结论但看着像的，导出对照图，由人或模型拍一次。
#      复核结果写进 reuse_map.json，工具下次直接读。
#
# 关键取舍：**归一化命中默认不自动复用**。
# 像素一致（canon 相同）才算「确定相同」，直接复用；归一化接近只是「候选」，
# 落到 reuse_candidates.png + reuse_report.json 里，由人/模型拍板。
# 要全自动吃候选，显式加 --auto-near。
#
# 另：同一次执行里的「同批重复」用**原图逐字节**判（见 emit_image），
# 尺寸/透明边不同就不合并 —— 比对口径宽松，不能拿来做「这张图能不能顶替那张」的决定。

SIG_CACHE_NAME = "hash_cache.json"
REUSE_MAP_NAME = "reuse_map.json"
REPORT_NAME = "reuse_report.json"
SHEET_NAME = "reuse_candidates.png"
PROMPT_NAME = "ai_review_prompt.md"

NEAR_HAMMING = 6          # dHash 汉明距离阈值（<= 视为候选）
NEAR_NDIFF = 0.045        # 归一化灰度差阈值（0..1，越小越像）
GRID = 12                 # 归一化比对用的灰度网格边长（两张图都拉到这个尺寸）
NEAR_SCALE = (0.08, 12.0)  # 面积比范围（放宽：不同分辨率/不同导出尺寸都要能比）
NEAR_ASPECT_RATIO = 2.5   # 两张图「长宽比」的比值上限，只用来挡横竖颠倒/极端细长
FLAT_STD = 0.02           # 灰度网格标准差低于此值 = 近似纯色，没有可比结构，不做相似判定
CAND_PER_NODE = 3         # 每个节点最多留几个候选

# 「九宫格复用」这一档：同一个弹窗底板，美术出了两个高度 —— 上下两条边（花纹边 / 底边）
# 逐像素一致，只有中间那块纯色面板长度不同。复用短的那张、把中间拉长就行，
# 不用为每个高度各导一张大图（test1_bottom_img 897×1337 vs common_popup_1 898×728 就是这种）。
#
# 常规档全靠「归一化到 12×12 后长得像」，高度差近一倍时必然对不上，
# 而且预筛里的「横竖必须一致」会直接把一竖一横的两张挡掉。
# 所以这一档**不走归一化**，改成：横向不动（宽度必须基本一致）+ 逐行找上下边 + 合成出来和目标逐像素比。
SLICE_WIDTH_TOL = 2       # 宽度最多差几像素（横向不拉伸，所以必须基本一致）
SLICE_ROW_TOL = 2         # 相邻行差 ≤ 此值算「纵向一致」= 这块可以拉伸
SLICE_MIN_RUN = 40        # 可拉伸区至少要连续这么多行才算数（太短就说明是花纹里的纯色间隔）
SLICE_DIFF_TOL = 8        # 合成后单像素差超过此值算「对不上」
SLICE_BAD_RATIO = 0.005   # 合成后对不上的像素占比上限（0.5%）

# 「同款不同渲染」这一档：同一张图标，一个带投影/黑描边/高分辨率，一个是 PSD 里缩小的平涂版。
# 这种灰度差会被投影和描边拉到 0.1 上下、dHash 也会飘到 7~10，按上面的严格阈值永远进不了候选，
# 但它确实是同一张图（power_item1_img 和 icon/item/item_2.png 就是这种情况）。
# 判据是「形状差不太多 **且** 主色几乎一样 **且** dHash 也基本一致」。
#
# 那个 dHash 闸门是踩了两次坑才定下来的，别随手放宽：
#   第一版只卡 nd+md → client11 池子里 3 条命中全错（商店图标 vs 岩石纹理、蓝按钮 vs 青色底纹、
#   灰徽章 vs 紫眼睛）；第二版加了色块网格 cd≤0.105 → 又漏了 e_item2_img vs power_item3_img
#   （一叠肉片 vs 单只火腿），因为它的 cd 只有 0.088，比真同款的 0.100 还小。
#   把真阳和全部误判摆一起，唯一能把 7 个样本全分对的是 dHash：
#
#   样本                        nd     cd      h    md
#   e_item1_img → item_2       0.102  0.100    7   15.3   ← 真同款
#   e_quality3  → cq_3         0.015  0.017    0    0.7   ← 真同款
#   e_quality4  → cq_4         0.014  0.016    1    1.0   ← 真同款
#   e_item2     → power_item3  0.087  0.088    8    0.7   ← 误判
#   e_shop      → abyss_area   0.078  0.111   15    6.3   ← 误判
#   e_btn_blue  → common_btn   0.085  0.120    8   20.0   ← 误判
#   e_sold_out  → skill_6201   0.114  0.112   15   26.0   ← 误判
#
# 语义上也讲得通：dHash 是**结构**哈希，同一张图换渲染（投影/描边/分辨率）不会改变结构；
# 结构差到 8 位以上就是另一张图了。md 和 cd 都会被「都是圆团 + 同色系」骗过去。
# 代价是召回偏紧（只能覆盖 h≤7），漏了宁可进候选让人看一眼，也别自动换成错的图。
NEAR_SHAPE_NDIFF = 0.12   # 形状（灰度网格）差上限
NEAR_SHAPE_MEDIAN = 30.0  # 主色（中位 RGB 每通道）差上限
NEAR_ART_HAMMING = 7      # dHash 上限（结构必须基本一致）


def is_same_art(nd, d, md):
    """同款不同渲染档的判定。预筛、排序、自动复用三处共用，别各写一份。"""
    return nd <= NEAR_SHAPE_NDIFF and md <= NEAR_SHAPE_MEDIAN and d <= NEAR_ART_HAMMING


def _slice_bands(arr):
    """从两端往里找第一个「足够长的纵向一致段」，它外侧就是不能拉伸的上下边。

    用相邻行差判断：中间面板是纯色，上下相邻行几乎一样（差 ≤ SLICE_ROW_TOL）；
    花纹边 / 描边有图案，相邻行差很大。

    保守偏大是安全的 —— 多留几行不可拉伸的边，拉伸区短一点而已，
    合成出来照样和目标一致。反过来 border 给小了、花纹边被拉长，就变形了。
    """
    if arr.shape[0] <= SLICE_MIN_RUN + 1:
        return 0, 0
    rc = np.abs(arr[1:] - arr[:-1]).reshape(arr.shape[0] - 1, -1).max(axis=1)
    ok = rc <= SLICE_ROW_TOL
    n = len(ok)

    top = 0
    for y in range(n - SLICE_MIN_RUN):
        if ok[y:y + SLICE_MIN_RUN].all():
            top = y
            break

    bottom = 0
    for y in range(n - 1, SLICE_MIN_RUN - 1, -1):
        if ok[y - SLICE_MIN_RUN + 1:y + 1].all():
            bottom = n - y
            break
    return top, bottom


def detect_9slice(path_q, path_e):
    """能不能把 e 当九宫格底板，横向不动、纵向拉伸成 q。

    path_q 是这次要导出的图，path_e 是工程里已有的候选。返回
    (left, bottom, right, top) —— Unity spriteBorder 的顺序；不成立返回 None。

    判定是「合成出来再逐像素比」：先按检测到的上下边把 e 的中间段拉成 q 的高度，
    再和 q 比。差得超过 SLICE_BAD_RATIO 就放弃。
    这一步是最强的闸门 —— 上下边只要有一处图案对不上，合成图立刻露馅。
    """
    try:
        q = np.asarray(Image.open(path_q).convert("RGBA")).astype(np.int32)
        e = np.asarray(Image.open(path_e).convert("RGBA")).astype(np.int32)
    except Exception:
        return None
    if q.ndim != 3 or e.ndim != 3 or q.shape[2] != 4 or e.shape[2] != 4:
        return None

    hq, wq = q.shape[:2]
    he, we = e.shape[:2]
    if abs(wq - we) > SLICE_WIDTH_TOL:
        return None          # 横向要拉伸就不归这一档管
    if hq == he:
        return None          # 高度一样那就是 exact 的活，不用切九宫格

    w = min(wq, we)
    q, e = q[:, :w], e[:, :w]

    top, bottom = _slice_bands(e)
    mid_src = he - top - bottom
    mid_dst = hq - top - bottom
    if mid_src < SLICE_MIN_RUN or mid_dst < 1:
        return None

    mid = e[top:he - bottom] if bottom else e[top:]
    idx = np.clip((np.arange(mid_dst) * mid_src / float(mid_dst)).astype(int), 0, mid_src - 1)
    parts = [e[:top], mid[idx]]
    if bottom:
        parts.append(e[he - bottom:])
    synth = np.concatenate(parts, axis=0)
    if synth.shape != q.shape:
        return None

    d = np.abs(synth - q).max(axis=2)
    op = (q[..., 3] > 0) | (synth[..., 3] > 0)
    if not op.any():
        return None
    if float((d[op] > SLICE_DIFF_TOL).mean()) > SLICE_BAD_RATIO:
        return None
    return (0, bottom, 0, top)


# 「纯色复用」这一档：整张图每个像素都是同一个 RGBA 值（0,0,0,179 这种 70% 黑蒙版）。
# 这种图**拉伸到任何尺寸都还是它自己**，所以尺寸差多少都无所谓，直接复用最短的那张。
#
# 为什么不能靠现有几档：
#   · 精确档 canon 是按字节算的，100×100 和 1444×2558 必然不同；
#   · 九宫格档要求宽度基本一致（横向不拉伸），这里宽度差 13 倍；
#   · 归一化档有 FLAT_STD 闸门 —— 两边 grid_std 都是 0，被当成「近似纯色、没结构、不猜」跳过。
#     那道闸门本身是对的（*近似*纯色确实没结构），但**完全**纯色是另一回事：
#     它不是「看起来像」，是数学上恒等 —— 拉伸不改变任何一个像素的值。
#
# 判定必须按**整张原图**（不裁透明边）来算：裁完再判会把「中间一块纯色 + 四周透明」
# 误认成纯色，而那种图拉伸后透明边会被拉成一片颜色，是错的。
# 颜色必须逐通道完全相等，不给容差 —— 差 1 就是另一种蒙版浓度，视觉上看得出来。
def solid_rgba(path):
    """整张图是不是纯色。是就返回 (r,g,b,a)，不是返回 None；打不开也返回 None。"""
    try:
        with Image.open(path) as im:
            a = np.asarray(im.convert("RGBA"))
    except Exception:
        return None
    if a.ndim != 3 or a.shape[2] != 4 or a.size == 0:
        return None
    flat = a.reshape(-1, 4)
    lo = flat.min(axis=0)
    hi = flat.max(axis=0)
    if (hi != lo).any():
        return None
    if int(lo[3]) == 0:
        return None          # 全透明不是「一个颜色」，别拿它去顶替别的东西
    return tuple(int(v) for v in lo)


# 高置信自动复用：形状和颜色都几乎一样时才直接复用，不用问人。
# 只卡灰度会被配色变体骗（橙按钮 vs 红按钮灰度差只有 0.03），所以颜色必须一起卡。
CONF_NDIFF = 0.012        # 归一化灰度差上限
CONF_CDIFF = 0.03         # 归一化彩色差上限
CONF_MEDIAN = 10.0        # 中位色差上限（每通道 0..255）
CONF_HAMMING = 5          # dHash 距离上限
SIG_WORKERS = 8           # 指纹解码线程数


def _sig_trim_rgba(im):
    """裁掉全透明边，**只给指纹比对用，绝不用于导出**。

    导出永远按图层原框落盘（见 emit_image）：透明边要留着，图多大就多大。
    这里裁掉透明边是为了让「同一张图被导出成不同尺寸 / 带不同 padding」也能认成同一张，
    纯粹是比对口径。
    返回 (trimmed, box)，全透明返回 (None, None)。
    """
    if im.mode != "RGBA":
        im = im.convert("RGBA")
    bbox = im.getchannel("A").getbbox()
    if not bbox:
        return None, None
    return im.crop(bbox), bbox


def _dhash(im, size=9):
    """alpha 合成到黑底后算 64 位 dHash。"""
    if im.mode != "RGBA":
        im = im.convert("RGBA")
    bg = Image.new("RGBA", im.size, (0, 0, 0, 255))
    bg.alpha_composite(im)
    small = bg.convert("L").resize((size, size - 1), Image.LANCZOS)
    a = np.asarray(small, dtype=np.int16)
    bits = (a[:, 1:] > a[:, :-1]).flatten()
    v = 0
    for b in bits:
        v = (v << 1) | int(bool(b))
    return v


def _grid(im, size=GRID):
    """归一化灰度网格。

    dHash 只看相邻像素的升降，细长条 / 纯色块很容易撞成 0。
    这里再压一张 size×size 灰度图，逐格比差值，能挡住大部分假命中。
    """
    if im.mode != "RGBA":
        im = im.convert("RGBA")
    bg = Image.new("RGB", im.size, (0, 0, 0))
    bg.paste(im, (0, 0), im)
    a = np.asarray(bg.convert("L").resize((size, size), Image.LANCZOS), dtype=np.uint8)
    return [int(v) for v in a.flatten()]


def ndiff(a, b):
    if not a or not b or len(a) != len(b):
        return 1.0
    return float(np.abs(np.asarray(a, dtype=np.int16) - np.asarray(b, dtype=np.int16)).mean()) / 255.0


def _cgrid(im, size=GRID):
    """归一化彩色网格（size×size×3，按行铺平）。

    灰度网格对「同形状不同配色」几乎没有区分度：橙按钮和红按钮的
    灰度差只有 0.03，色块差能到 0.4 以上。复用判定必须再看一遍颜色。
    """
    if im.mode != "RGBA":
        im = im.convert("RGBA")
    bg = Image.new("RGB", im.size, (0, 0, 0))
    bg.paste(im, (0, 0), im)
    a = np.asarray(bg.resize((size, size), Image.LANCZOS), dtype=np.uint8)
    return [int(v) for v in a.reshape(-1)]


def _median_rgb(im):
    """不透明像素的中位色。纯色底按钮靠这个一眼分橙/红/青。"""
    if im.mode != "RGBA":
        im = im.convert("RGBA")
    a = np.asarray(im, dtype=np.uint8)
    m = a[:, :, 3] > 128
    if not m.any():
        return None
    px = a[m][:, :3]
    return [int(v) for v in np.median(px, axis=0)]


def rgb_gap(a, b):
    """中位色差（0..255）。任一侧拿不到中位色就当成最不像。"""
    if not a or not b:
        return 255.0
    return float(np.abs(np.asarray(a, dtype=np.int16) - np.asarray(b, dtype=np.int16)).mean())


def grid_std(g):
    """灰度网格的标准差（0..1）。近似纯色的图没有可比结构，不能拿来做相似判定。"""
    if not g:
        return 0.0
    return float(np.std(np.asarray(g, dtype=np.float32))) / 255.0


def fingerprint(path):
    """返回 {w,h,tw,th,canon,phash,grid,cgrid,rgb,solid}；打不开或全透明返回 None。"""
    try:
        im = Image.open(path)
        im.load()
    except Exception:
        return None
    trim, _ = _sig_trim_rgba(im)
    if trim is None:
        return None
    # 纯色判定走**整张原图**（不裁透明边），和 solid_rgba() 口径一致。
    # 图已经解码在这儿了，顺手算掉，比外面再开一次文件便宜。
    solid = solid_rgba(path)
    return {
        "w": im.size[0], "h": im.size[1],
        "tw": trim.size[0], "th": trim.size[1],
        "canon": hashlib.sha256(trim.tobytes()).hexdigest(),
        "phash": _dhash(trim),
        "grid": _grid(trim),
        "cgrid": _cgrid(trim),
        "rgb": _median_rgb(trim),
        "solid": list(solid) if solid else None,
    }


def hamming(a, b):
    return bin(a ^ b).count("1")


def header_size(path):
    """只读文件头拿宽高，便宜，用于预筛。"""
    try:
        with Image.open(path) as im:
            return im.size
    except Exception:
        return None


def build_png_index(project, scan_subdirs, cache=None):
    """扫工程里的 png，记 路径/大小/宽高。

    scan_subdirs 可以是单个子目录字符串，也可以是列表 —— 现在固定扫
    `Assets/GameRes/ui` + `Assets/GameRes/bgs` 两处，背景图也参与相似判断。

    宽高走缓存：这台机器上 Image.open 一张 PNG 要 ~60ms，1477 张就是 1 分半，
    而 os.stat 是免费的。文件没动过就直接用上次记的宽高。
    """
    if isinstance(scan_subdirs, str):
        scan_subdirs = [scan_subdirs]
    entries = []
    seen = set()
    for sub in scan_subdirs:
        root = os.path.join(project, sub)
        if not os.path.isdir(root):
            continue
        for dirpath, _, files in os.walk(root):
            for fn in files:
                if not fn.lower().endswith(".png"):
                    continue
                full = os.path.join(dirpath, fn)
                try:
                    st = os.stat(full)
                except OSError:
                    continue
                rel = os.path.relpath(full, project)
                if rel in seen:      # 两个子目录万一有重叠，别把同一张图记两遍
                    continue
                seen.add(rel)
                mtime = int(st.st_mtime)
                rec = cache.lookup(rel, mtime) if cache else None
                if rec and rec.get("w"):
                    w, h = rec["w"], rec["h"]
                else:
                    wh = header_size(full)
                    if not wh or wh[0] <= 0 or wh[1] <= 0:
                        continue
                    w, h = wh
                    if cache:
                        cache.put_geom(rel, mtime, w, h)
                entries.append({
                    "rel": rel,
                    "full": full,
                    "mtime": mtime,
                    "bytes": st.st_size,
                    "w": w, "h": h,
                })
    return entries


class SigCache(object):
    """指纹缓存：按 (路径, mtime) 命中，第二次跑基本不花时间。

    首次要解 1000+ 张 PNG，单线程 2 分半，所以批量预热时走线程池
    （PIL 解码大部分时间在 C 里，放得开 GIL）。写字典仍只在主线程做。
    """

    def __init__(self, work, workers=SIG_WORKERS):
        self.path = os.path.join(work, SIG_CACHE_NAME)
        self.workers = workers
        self.data = {}
        try:
            with open(self.path, encoding="utf-8") as f:
                raw = json.load(f)
            if isinstance(raw, dict):
                self.data = raw
        except (OSError, ValueError):
            self.data = {}
        self.dirty = False

    def _hit(self, entry):
        rec = self.data.get(entry["rel"])
        if not rec or rec.get("mtime") != entry["mtime"]:
            return None
        sig = rec.get("sig")
        # 老缓存没有彩色网格 / 纯色标记的，一律重算 —— 少了字段会让新档位静默失效，
        # 表现为「明明是同一张纯色图却没复用」，比慢一次难查得多。
        if not sig or not sig.get("grid") or not sig.get("cgrid") or "solid" not in sig:
            return None
        return sig

    def lookup(self, rel, mtime):
        rec = self.data.get(rel)
        if rec and rec.get("mtime") == mtime:
            return rec
        return None

    def put_geom(self, rel, mtime, w, h):
        rec = self.data.get(rel)
        if rec and rec.get("mtime") == mtime:
            rec["w"], rec["h"] = w, h
        else:
            self.data[rel] = {"mtime": mtime, "w": w, "h": h}
        self.dirty = True

    def prime(self, entries):
        """把一批条目的指纹一次性补齐（并行）。"""
        todo = [e for e in entries if self._hit(e) is None]
        if not todo:
            return
        if len(todo) < 16 or self.workers <= 1:
            for e in todo:
                self.get(e)
            return
        print("  指纹预热 %d 张（%d 线程）…" % (len(todo), self.workers), flush=True)
        with ThreadPoolExecutor(max_workers=self.workers) as ex:
            sigs = list(ex.map(fingerprint, [e["full"] for e in todo]))
        for e, sig in zip(todo, sigs):
            if sig is None:
                continue
            rec = self.data.get(e["rel"])
            if rec is None or rec.get("mtime") != e["mtime"]:
                rec = {"mtime": e["mtime"]}
                self.data[e["rel"]] = rec
            rec["sig"] = sig
            self.dirty = True

    def get(self, entry):
        sig = self._hit(entry)
        if sig is not None:
            return sig
        sig = fingerprint(entry["full"])
        if sig is None:
            return None
        rec = self.data.get(entry["rel"])
        if rec is None or rec.get("mtime") != entry["mtime"]:
            rec = {"mtime": entry["mtime"]}
            self.data[entry["rel"]] = rec
        rec["sig"] = sig
        self.dirty = True
        return sig

    def save(self):
        if not self.dirty:
            return
        try:
            with open(self.path, "w", encoding="utf-8") as f:
                json.dump(self.data, f)
        except OSError:
            pass


def load_reuse_map(work):
    """人工/AI 复核结论：{"e_bg_img": "Assets/xxx.png" 或 false}"""
    p = os.path.join(work, REUSE_MAP_NAME)
    if not os.path.isfile(p):
        return {}
    try:
        with open(p, encoding="utf-8") as f:
            d = json.load(f)
        if not isinstance(d, dict):
            print("  [警告] reuse_map.json 不是对象，已忽略", flush=True)
            return {}
        return d
    except (OSError, ValueError) as e:
        print("  [警告] reuse_map.json 解析失败，已忽略：%s" % e, flush=True)
        return {}


# ---------------------------------------------------------------- 主流程

class Builder(object):
    def __init__(self, psd, project, module, work, png_subdir):
        self.psd = psd
        self.project = project
        self.module = module
        self.work = work
        self.png_subdir = png_subdir
        self.png_dir = os.path.join(work, "png")
        self.canvas = (psd.width, psd.height)
        self.canvas_area = psd.width * psd.height
        self.images = {}          # key -> {"png":..., "reuse":...}
        self.todos = []
        self.big_bakes = []
        self.bg_layer = None
        self.size_index = None
        self.sig_cache = SigCache(work)
        # 复用池：UI 图 + 背景图（bgs）都参与相似判断。
        # bgs 里的背景图常常和某个界面的底图是同一张，扫进来能少导一份。
        self.png_index = build_png_index(
            project, ["Assets/GameRes/ui", "Assets/GameRes/bgs"], self.sig_cache)
        self.reuse_map = load_reuse_map(work)
        self.reuse_log = []       # 命中的（含人工指定）
        self.confident_hits = []  # 高置信自动复用的（形状+颜色都对得上）
        self.same_art_hits = []   # 同款不同渲染自动复用的（形状像 + 主色一样）
        self.slice_hits = []      # 九宫格复用的（同一个底板的不同高度，拉中间那块）
        self.solid_hits = []      # 纯色复用的（整张一个 RGBA 值，拉伸不改变任何像素）
        self.near_miss = []       # 差一点命中、留给人工/AI 复核的
        self.hidden_skipped = []  # 隐藏图层（整棵子树跳过，不导图也不校验）
        self.hamming_limit = NEAR_HAMMING
        self.ndiff_limit = NEAR_NDIFF
        self.auto_near = False    # 感知命中是否直接复用（默认否，交给复核）
        self.flat_skipped = 0     # 近似纯色、跳过相似判定的次数
        self.emitted = {}         # 本次已出图的 原图字节哈希 → key，用于同一次执行内去重
        self.same_run = 0
        self.same_run_log = []
        self.obj_nodes = []       # e_xxx_obj 外链节点（子树整棵跳过）
        self.problems = []        # 不合法的节点（攒齐了一次性报，别第一条就中止）
        self.renames = []         # 同父重名自动改名的记录
        self.multi_prefab = False # 一个 PSD 出多个 prefab 时，图片名要带 prefab 短名
        self._cur_prefab = None
        self._cur_prefab_short = None
        self._key_seq = 0
        self._fp_done = 0

    def _sig(self, entry):
        sig = self.sig_cache.get(entry)
        self._fp_done += 1
        if self._fp_done % 150 == 0:
            print("  指纹进度 %d" % self._fp_done, flush=True)
        return sig

    def find_reuse(self, path, hint):
        """工程里已有同内容图片就复用。

        返回 (相对路径, 判定方式, 汉明距离) 或 None。
        判定方式：
          solid     —— 整张图一个 RGBA 值，拉伸到任何尺寸都恒等，直接复用
          exact     —— 裁掉透明边后像素逐字节一致，直接复用，不用问人
          manual    —— reuse_map.json 里指定/否决过，按结论办
          confident —— 形状和颜色都几乎一致（高置信），直接复用
          near      —— 只有开了 --auto-near 才返回，否则只进候选
        """
        # 0) 人工/AI 复核结论优先（false 表示「这张不要复用，按新图导」）
        if hint in self.reuse_map:
            forced = self.reuse_map[hint]
            if forced is False or forced is None or forced == "":
                return None
            if isinstance(forced, str):
                if os.path.isfile(os.path.join(self.project, forced)):
                    return (forced, "manual", None)
                self.todos.append({"type": "reuse-map-miss", "name": hint,
                                   "why": "reuse_map 指定的文件不存在：%s" % forced})

        sig = fingerprint(path)
        if sig is None or not sig["th"]:
            return None

        qa = sig["tw"] / float(sig["th"])
        q_portrait = qa < 1.0

        # 预筛只做两件事：面积差太离谱的、横竖颠倒的。
        # 长宽比不再卡死 —— 200×100 和 100×40 要能进比对，靠下面的归一化网格判。
        pool = []
        for e in self.png_index:
            if e["full"] == path:
                continue
            r = (e["w"] * e["h"]) / float(sig["tw"] * sig["th"])
            if not (NEAR_SCALE[0] <= r <= NEAR_SCALE[1]):
                continue
            ea = e["w"] / float(e["h"])
            if (ea < 1.0) != q_portrait:
                continue
            if max(ea / qa, qa / ea) > NEAR_ASPECT_RATIO:
                continue
            pool.append(e)
        self.sig_cache.prime(pool)

        exact = None
        cands = []
        q_flat = grid_std(sig["grid"]) < FLAT_STD
        for e in pool:
            esig = self._sig(e)
            if not esig:
                continue
            if esig["canon"] == sig["canon"]:
                exact = e["rel"]
                break
            if not esig["tw"] or not esig["th"]:
                continue
            # 近乎纯色的图（纯色底/纯白块）拉伸后谁跟谁都一样，判了也是猜
            if q_flat or grid_std(esig["grid"]) < FLAT_STD:
                self.flat_skipped += 1
                continue
            # 两边都拉伸到 GRID×GRID 再比 —— 尺寸不同、比例略有出入都不影响。
            # 进候选有两条路：
            #   ① 严格档：灰度差和 dHash 都小（老口径，最稳）
            #   ② 同款不同渲染档：形状差 ≤ 0.12 且主色差 ≤ 30 且 dHash ≤ 7
            #      （带投影/黑描边的高清原图 vs PSD 里缩小的平涂版，就是这一类）
            # 能不能**自动**复用由 is_same_art() 决定，口径只此一处；cd 只用来排序，不参与闸门
            # （cd 分不开「一叠肉片」和「单只火腿」，见上面的样本表）。
            nd = ndiff(sig["grid"], esig["grid"])
            d = hamming(esig["phash"], sig["phash"])
            md = rgb_gap(sig.get("rgb"), esig.get("rgb"))
            cd = ndiff(sig.get("cgrid"), esig.get("cgrid"))
            strict = nd <= self.ndiff_limit and d <= self.hamming_limit
            same_art = is_same_art(nd, d, md)
            if not strict and not same_art:
                continue
            ta = esig["tw"] / float(esig["th"])
            if max(ta / qa, qa / ta) > NEAR_ASPECT_RATIO:
                continue
            cands.append((nd, cd, d, e["rel"], esig["tw"], esig["th"], md))

        if exact:
            return (exact, "exact", 0)

        # 纯色档：整张图一个 RGBA 值，拉伸到任何尺寸都恒等。
        # 必须排在归一化/高置信/同款前面 —— 那些档的 FLAT_STD 闸门会把纯色图当
        # 「没结构」直接跳过。但**必须排在 exact 后面**：exact 命中的是同模块里
        # 字节一致的图（README 明确说「复用自己比跨模块复用 common 更好，少一个跨目录依赖」），
        # 纯色档挑的是面积最小的候选，放前面会把它顶掉、凭空多出跨目录依赖。
        hit = self._try_solid(path, sig, hint)
        if hit:
            return hit

        # 九宫格复用：同一个底板的不同高度版本。
        # 必须排在 confident / same-art 前面 —— 那一档是统计相似，这一档是
        # 合成出来逐像素比过，命中了就是真能替；反过来统计档可能挑到一张
        # "归一化后很像"但内容其实不对的图。
        hit = self._try_9slice(path, sig, hint)
        if hit:
            return hit

        if not cands:
            return None

        def _rank(c):
            """严格档 > 同款不同渲染档 > 其它；同档里按灰度差 → 色差 → dHash。"""
            nd, cd, d, _rel, _w, _h, md = c
            if nd <= self.ndiff_limit and d <= self.hamming_limit:
                tier = 0
            elif is_same_art(nd, d, md):
                tier = 1
            else:
                tier = 2
            return (tier, nd, cd, d)

        cands.sort(key=_rank)
        cands = cands[:CAND_PER_NODE]

        # 高置信：形状几乎一致、颜色也几乎一致。这种不用问人。
        nd, cd, d, rel, _, _, md = cands[0]
        if (nd <= CONF_NDIFF and cd <= CONF_CDIFF
                and md <= CONF_MEDIAN and d <= CONF_HAMMING):
            self.confident_hits.append({"node": hint, "existing": rel,
                                        "ndiff": round(nd, 4), "cdiff": round(cd, 4),
                                        "meddiff": round(md, 1), "hamming": d})
            return (rel, "confident", d)

        # 同款不同渲染：同一张图，但工程里那张带投影/黑描边/是高清原图。
        # 形状像 + 主色像 + 色块/哈希也大致同意 → 直接复用（老李 2026-12-02 拍板）。
        if is_same_art(nd, d, md):
            self.same_art_hits.append({"node": hint, "existing": rel,
                                       "ndiff": round(nd, 4), "meddiff": round(md, 1),
                                       "hamming": d})
            return (rel, "same-art", d)

        if self.auto_near:
            nd, cd, d, rel, _, _, md = cands[0]
            return (rel, "near", d)

        # 默认：只记候选，不复用 —— 判断权交给人/AI
        self.near_miss.append({
            "node": hint, "key": getattr(self, "_cur_key", None),
            "png": path,
            "w": int(sig["tw"]), "h": int(sig["th"]),
            "cands": [{"path": rel, "hamming": d, "ndiff": round(nd, 4),
                       "cdiff": round(cd, 4), "meddiff": round(md, 1),
                       "w": w, "h": h,
                       "how": ("strict" if (nd <= self.ndiff_limit and d <= self.hamming_limit)
                               else "same-art")}
                      for nd, cd, d, rel, w, h, md in cands],
        })
        return None

    def _try_9slice(self, path, sig, hint):
        """九宫格复用：横向不动、纵向拉伸。

        候选只按「宽度基本一致」筛 —— 高度可以差很多，横竖也允许相反
        （897×1337 的竖图对 898×728 的横图，正是这一档要抓的情况，
        而常规预筛的「横竖必须一致」会把它挡掉）。

        代价是要真读两张图并合成，所以只在 exact 没命中时才走。
        """
        qw = sig["w"]
        for e in self.png_index:
            if e["full"] == path:
                continue
            if abs(e["w"] - qw) > SLICE_WIDTH_TOL:
                continue
            if e["h"] == sig["h"]:
                continue
            border = detect_9slice(path, e["full"])
            if not border:
                continue
            self.slice_hits.append({
                "node": hint, "existing": e["rel"],
                "w": int(sig["w"]), "h": int(sig["h"]),
                "ew": int(e["w"]), "eh": int(e["h"]),
                "border": list(border),
            })
            return (e["rel"], "9slice", None, list(border))
        return None

    def _try_solid(self, path, sig, hint):
        """纯色复用：整张图一个 RGBA 值 → 拉伸到任何尺寸都还是它自己。

        尺寸完全不用管（100×100 的 70% 黑蒙版顶替 1444×2558 的同一片黑，视觉上恒等），
        颜色必须逐通道相等，不给容差。

        挑候选时优先面积小的：反正拉伸不变色，底板越小越省显存/包体。
        """
        q = sig.get("solid")
        if not q:
            return None
        # 纯色查询不走常规预筛（尺寸完全不参与），所以候选是整个池子 ——
        # 先并行把指纹补齐，别在循环里一张张串行解。
        self.sig_cache.prime(self.png_index)
        best = None
        for e in self.png_index:
            if e["full"] == path:
                continue
            esig = self._sig(e)
            if not esig:
                continue
            es = esig.get("solid")
            if not es or list(es) != list(q):
                continue
            if best is None or (e["w"] * e["h"]) < (best["w"] * best["h"]):
                best = e
        if best is None:
            return None
        self.solid_hits.append({
            "node": hint, "existing": best["rel"],
            "rgba": list(q),
            "w": int(sig["w"]), "h": int(sig["h"]),
            "ew": int(best["w"]), "eh": int(best["h"]),
        })
        return (best["rel"], "solid", None)

    # ---- 图片出口 ----
    def image_base_name(self, node_name):
        """图片落地后的文件名主干（不含 .png）。

        单 prefab 时沿用老规矩 `<模块>_<节点名>`，比如 setting2_bg_img.png。
        一个 PSD 出多个 prefab 时必须再加一段 prefab 短名 —— 否则两个组里的
        e_bg_img 会撞名，撞了就得靠 _2 / _3 兜，而那个后缀每次跑还可能变。
        """
        node = strip_entity(node_name)
        if not self.multi_prefab:
            return "%s_%s" % (self.module, node)
        short = self._cur_prefab_short or self._cur_prefab or "ui"
        if short == self.module:      # 别拼出 setting_setting_bg_img 这种
            return "%s_%s" % (self.module, node)
        return "%s_%s_%s" % (self.module, short, node)

    def reuse_hint(self, node_name):
        """reuse_map / 候选清单里用的键。

        多 prefab 时必须带 prefab 名：两个组都有 e_bg_img 时，只按节点名做键，
        人工/AI 给的「复用这张」会被同时套到两张内容不同的图上。
        """
        if not self.multi_prefab:
            return node_name
        return "%s/%s" % (self._cur_prefab or "?", node_name)

    def emit_image(self, key_hint, arr, bbox):
        self._key_seq += 1
        key = "%03d_%s" % (self._key_seq, re.sub(r"[^0-9A-Za-z_\u4e00-\u9fff]+", "_", key_hint))
        base = self.image_base_name(key_hint)
        hint = self.reuse_hint(key_hint)

        # ---- 落盘口径：图层原框、原尺寸、RGBA 带 alpha ----
        # 不裁透明边、不缩放、不转 RGB。透明边是设计稿的一部分（描边/阴影/留白都在里面），
        # 裁掉会让 RectTransform 的尺寸和像素对不上，Unity 里就是被拉伸/被切。
        im = Image.fromarray(arr, "RGBA")
        w, h = im.size
        expect = (int(bbox[2] - bbox[0]), int(bbox[3] - bbox[1]))
        if im.size != expect:
            print("[png] 尺寸异常 %s：导出 %dx%d，图层框 %dx%d"
                  % (key_hint, w, h, expect[0], expect[1]), flush=True)
        if im.getchannel("A").getbbox() is None:
            # 形状图层（矢量）没被栅格化时，PSD 里存的光栅是空的，导出来就是一张全透明图。
            print("[png] 全透明 %s：图层栅格是空的（形状/矢量图层可能没栅格化），"
                  "需要在 PS 里栅格化后重导" % key_hint, flush=True)

        # 同批去重用的是**原图逐字节**（含尺寸和透明边）：尺寸不同就不算同一张，
        # 否则 21×49 的图会被当成 51×49 那张的同款，直接把尺寸换掉。
        full = hashlib.sha256(arr.tobytes()).hexdigest()

        # 同一个 PSD 里同一张图出现好几次（三个按钮共用一张底、声音/音乐滑条一模一样）：
        # 只导第一份，后面几张记成 alias 指过去。不然一次执行就会导出一堆重复文件。
        prev = self.emitted.get(full)
        if prev:
            self.images[key] = {
                "png": None,
                "reuse": None,
                "alias": prev,
                "reuseHow": "same-run",
                "hamming": 0,
                "w": w,
                "h": h,
                "baseName": base,
            }
            self.same_run += 1
            self.same_run_log.append({"node": hint, "alias": prev})
            return key

        path = os.path.join(self.png_dir, key + ".png")
        im.save(path)
        self.emitted[full] = key

        self._cur_key = key
        hit = self.find_reuse(path, hint)
        reuse = hit[0] if hit else None
        # 九宫格档会多带一个 border（left, bottom, right, top），其余档是 3 元组
        border = hit[3] if hit and len(hit) > 3 else None
        self.images[key] = {
            "png": path,
            "reuse": reuse,          # 工程里已有同内容图片时，直接用这个路径
            "alias": None,
            "reuseHow": hit[1] if hit else None,
            "hamming": hit[2] if hit else None,
            "border": border,        # 只有 reuseHow == "9slice" 才有
            "w": w,
            "h": h,
            "baseName": base,
        }
        if hit:
            self.reuse_log.append({"node": hint, "existing": reuse,
                                   "how": hit[1], "hamming": hit[2]})
            # 感知哈希命中的先留着，方便导出对照图给人复核
            if hit[1] != "near":
                os.remove(path)
        return key

    # ---- 分类 ----
    def is_dropped(self, layer):
        """全画布遮罩 / 全透明 / 设计框。看 alpha，别只看面积 —— 盖满画布但实心的纹理要留。"""
        if layer.is_group():
            return False
        if layer.name.strip() == "1080x1920":
            return True
        if UNNAMED_RE.search(layer.name) and area(layer.bbox) >= self.canvas_area * SCRIM_AREA_RATIO:
            a = rgba(layer)
            if a is None:
                return True
            al = a[..., 3].astype(np.float64)
            # 图层自身的 opacity 也要算进去（遮罩层常是「实心黑 + 70% 不透明度」）
            eff = al.mean() * (getattr(layer, "opacity", 255) / 255.0)
            if al.max() == 0 or eff < 200:
                return True
            # 纯色铺满 = 没用的一次性底/罩
            if a[..., :3].std() < 1.0:
                return True
        return False

    def collect(self, group):
        """返回该组下要处理的子项（已剔除），保持 z 序（底→顶）。"""
        items = []
        for layer in group:
            # 隐藏的整棵子树直接跳过：不导图、不建节点、也不做命名校验。
            # PS 里关掉的小眼睛通常是废稿/备用状态/旧版本，按它报错或切图都是白费；
            # 而且隐藏组里的子层 visible 可能还是 True，所以必须整棵跳，不能只跳一层。
            if not layer.visible:
                self.hidden_skipped.append({"name": layer.name,
                                            "layers": 1 + count_layers(layer)})
                continue
            if self.is_dropped(layer):
                self.todos.append({"type": "drop", "name": layer.name, "bbox": list(layer.bbox),
                                   "why": "全画布遮罩 / 全透明 / 设计框"})
                continue
            # 盖满画布的无名实心纹理（DIVIDE 之类）单独挂到面板底图，不按组烘
            if (not layer.is_group() and UNNAMED_RE.search(layer.name)
                    and area(layer.bbox) >= self.canvas_area * SCRIM_AREA_RATIO):
                self.big_bakes.append(layer)
                continue
            items.append(layer)
        return items

    def _problem(self, kind, name, detail, parent=None):
        """记一条不合法节点。攒着，最后一起来报 —— 一次跑完能看完所有要改的地方。"""
        self.problems.append({"kind": kind, "node": name,
                              "parent": parent or self._cur_prefab or "/",
                              "detail": detail})

    def build_node(self, layer, emit=True, parent=None):
        name = layer.name
        suf = suffix_of(name)
        # e_xxx_obj：整棵子树都不归本工具管，一张图都不导，只留引用点
        if suf == "obj":
            # 同父重名时节点名会被改成 e_item44a_obj，但外链的预制体还是原来那个
            orig = getattr(layer, "_p2u_orig_name", name)
            node = {"name": name, "role": "obj", "rect": self.rect(layer.bbox),
                    "objPrefab": orig}
            if not layer.visible:
                node["hidden"] = True
            n = count_layers(layer)
            self.obj_nodes.append({"node": name, "rect": list(self.rect(layer.bbox)),
                                   "layers": n, "prefab": getattr(self, "_cur_prefab", None),
                                   "objPrefab": orig})
            self.todos.append({"type": "obj", "name": name, "target": orig,
                               "why": "外链子预制体：子树 %d 层整棵跳过，不导图" % n})
            return node
        if layer.is_group():
            # `_img` / `_btn` 写成组 = 把组里内容烘成一张图（README 一直这么写，但之前没实现，
            # 结果组里的装饰层（圆角矩形/形状/文字）全被当成「没按 e_ 命名」报错）。
            # 只有「组里一个 e_ 节点都没有」才烘 —— 否则会把人特意摆的子节点压平。
            if suf in ("img", "btn") and not has_e_descendant(layer):
                node = {"name": name,
                        "role": "image" if suf == "img" else "btn",
                        "rect": self.rect(layer.bbox)}
                if not layer.visible:
                    node["hidden"] = True
                if emit:
                    # 组的 topil() 取不到像素（psd-tools 不给组合成），自己按 z 序叠
                    leaves = [l for l, _ in walk(layer)
                              if not l.is_group() and l.visible]
                    leaves.sort(key=self.zindex)
                    node["image"] = self.emit_image(
                        name, bake(leaves, tuple(layer.bbox)), layer.bbox)
                self.todos.append({"type": "bake-group", "name": name,
                                   "why": "`_%s` 组烘成一张图（%d 层）"
                                          % (suf, count_layers(layer))})
                return node
            role = ROLE_BY_SUFFIX.get(suf or "", "group")
            if role != "group":
                role = "group"
            node = {
                "name": name,
                "role": "group",
                "rect": self.rect(layer.bbox),
                "children": self.build_children(layer),
            }
            if not layer.visible:
                node["hidden"] = True
            return node
        if suf is None:
            # 不是 e_ 开头。以前这里直接抛异常，一个 PSD 里有 5 处就得改 5 次跑 5 遍。
            # 分清「PS 里根本没起名」（Photoshop 默认名：矩形 9 / 图层 3 / Layer 1 / 形状 12）
            # 和「起了名但忘了加 e_ 前缀」—— 前者要去 PS 里改，后者就在这加个前缀，指引不一样。
            if UNNAMED_RE.search(name):
                self._problem("unnamed", name,
                              "这是 Photoshop 的默认图层名，等于没起名。"
                              "在 PS 里按 `e_模块_功能_后缀` 重命名（比如 e_setting_close_btn），"
                              "或者把它合进别的图层", parent)
            else:
                self._problem("no-prefix", name,
                              "图层名不是 e_ 开头，判断不出语义。"
                              "脚本要序列化的节点一律加 e_ 前缀，不需要的就把 e_ 去掉当装饰层"
                              "（也可以整层合掉）", parent)
            return None
        role = ROLE_BY_SUFFIX.get(suf)
        if role is None:
            # 分清「写错了」和「还没做」：_scroll/_cell 这些是老规范里有、工具还没实现的，
            # 报「拼错了」会让人白改半天名字。
            if suf in KNOWN_UNSUPPORTED:
                self._problem("unsupported", name,
                              "后缀 `_%s` 还没实现。改成已支持的后缀，"
                              "或者把这个节点写成组（组不报错，但也不挂组件）" % suf, parent)
            else:
                self._problem("bad-suffix", name,
                              "后缀 `_%s` 不在规范里（可用：%s）"
                              % (suf, " / ".join("_" + s for s in sorted(IMPLEMENTED_SUFFIX))),
                              parent)
            return None
        node = {"name": name, "role": role, "rect": self.rect(layer.bbox)}
        if not layer.visible:
            node["hidden"] = True
        if role in ("image", "btn"):
            if emit:
                # with_opacity=True：图层不透明度要落到 alpha 上，和 bake() 保持一致
                arr = rgba(layer, with_opacity=True)
                node["image"] = self.emit_image(name, arr, layer.bbox)
        elif role == "text":
            info = text_info(layer)
            node["text"] = info
            if info.get("pixel"):
                self.todos.append({"type": "pixel-text", "name": name,
                                   "why": "这一层是像素图、不是文字层：内容留空，"
                                          "字号/颜色/描边用默认值，需要在 Unity 里补"})
        return node

    def build_children(self, group):
        items = self.collect(group)
        if not items:
            return []

        # 无名层 → 烘焙进同组面积最大的有名 _img
        named = [l for l in items if suffix_of(l.name) in ("img", "btn")]
        unnamed = [l for l in items if not l.is_group() and UNNAMED_RE.search(l.name)]
        bake_map = {}
        if unnamed and named:
            target = max(named, key=lambda l: area(l.bbox))
            bake_map[id(target)] = unnamed
        # 已经被烘进 _img 的无名层不算问题（工具自己消化了），只有烘不掉的才报
        bake_targets = {id(u) for v in bake_map.values() for u in v}
        if unnamed and not named:
            self.todos.append({"type": "skip-unnamed", "count": len(unnamed),
                               "names": [l.name for l in unnamed],
                               "why": "组内没有可承载的有名 _img，无名层被丢弃"})

        nodes = []
        for layer in items:
            if id(layer) in {id(u) for v in bake_map.values() for u in v}:
                continue
            if layer.is_group():
                n = self.build_node(layer, parent=group.name)
                if n is not None:
                    nodes.append(n)
                continue
            if id(layer) in bake_map:
                nodes.append(self.build_baked(layer, bake_map[id(layer)]))
                continue
            if UNNAMED_RE.search(layer.name):
                # 以前这里静默跳过 —— 结果「未命名图层」这个最容易犯的错反而一条都不报，
                # 跑完看着眼不见为净，导出来的 prefab 却缺了一层。现在统一进 problems。
                if id(layer) not in bake_targets:
                    self._problem(
                        "unnamed", layer.name,
                        "这是 Photoshop 的默认图层名，等于没起名，工具不知道该挂什么组件、"
                        "也不知道要不要给脚本序列化。在 PS 里按 `e_模块_功能_后缀` 重命名，"
                        "或者把它合进同组的 `_img` / `_btn`（组里有 _img 时会自动烘进去）",
                        group.name)
                continue
            if layer.name == "e_bg_img":
                self.bg_layer = layer
            n = self.build_node(layer, parent=group.name)
            if n is not None:
                nodes.append(n)
        return self.wrap_sliders(nodes, items)

    def apply_big_bakes(self, tree):
        """盖满画布的无名纹理并进面板底图 e_bg_img。"""
        if not self.big_bakes or self.bg_layer is None:
            return
        target = self.bg_layer
        bbox = tuple(target.bbox)
        order = sorted([target] + self.big_bakes, key=lambda l: self.zindex(l))
        arr = bake(order, bbox)
        key = self.emit_image("e_bg_img", arr, bbox)
        for node in tree["children"]:
            if node["name"] == "e_bg_img":
                node["image"] = key
                node["baked"] = [l.name for l in self.big_bakes]
                break
        self.todos.append({"type": "bake", "target": "e_bg_img",
                           "into": [l.name for l in self.big_bakes], "rect": list(bbox),
                           "why": "盖满画布的纹理，裁到面板范围"})

    # ---- 一个顶层组 = 一个 prefab ----
    def build_prefab(self, root):
        """把顶层组 e_xxx_ui 编成一棵独立的树。

        多个组共用同一个 Builder：图片池、指纹缓存、复用判定都只做一遍，
        所以两个 prefab 用同一张图时不会各导一份。
        """
        name = prefab_name_of(root.name)
        self.bg_layer = None      # 这几个是「当前组」的临时状态，换组必须清
        self.big_bakes = []
        self._cur_prefab = name
        self._cur_prefab_short = prefab_short_of(name, self.module)
        todo_start = len(self.todos)

        tree = self.build_node(root)
        if tree is None:
            return None
        self.apply_big_bakes(tree)
        tree["name"] = "content"
        # content 用面板底图的尺寸（对齐 setting_ui.prefab 的 868×1137）
        for c in tree.get("children", []):
            if c["name"] == "e_bg_img":
                tree["rect"] = c["rect"]
                break

        # 这一组产生的提示都打上归属，日志里才分得清是哪个 prefab 的事
        for t in self.todos[todo_start:]:
            t.setdefault("prefab", name)

        return {
            "name": name,
            "source": root.name,
            "rootRect": [0, 0, self.canvas[0], self.canvas[1]],
            "tree": tree,
        }

    # ---- Slider 合成（PSD 里三层平级，Unity 需要 Slider 根）----
    def wrap_sliders(self, nodes, items):
        by_name = {l.name: l for l in items if not l.is_group()}
        out = list(nodes)
        made = []
        for name, layer in by_name.items():
            if not name.endswith("_slider_img"):
                continue
            base = name[: -len("_slider_img")]
            fill = by_name.get(base + "_slider_progress_img")
            handle = by_name.get(base + "_slider2_img")
            if fill is None or handle is None:
                self.todos.append({"type": "slider-incomplete", "track": name,
                                   "why": "找不到 _slider_progress_img / _slider2_img"
                                          "（命名不对，或者那层被隐藏了——隐藏节点会被跳过）"})
                continue
            idxs = []
            for n in (name, fill.name, handle.name):
                for i, node in enumerate(out):
                    if node["name"] == n:
                        idxs.append(i)
                        break
            if len(idxs) != 3:
                continue
            kids = [out[i] for i in idxs]
            for i in sorted(idxs, reverse=True):
                out.pop(i)
            tw = max(1, layer.bbox[2] - layer.bbox[0])
            value = (handle.bbox[0] + handle.bbox[2]) / 2.0 - layer.bbox[0]
            node = {
                "name": base + "_slider",
                "role": "slider",
                "rect": self.rect(layer.bbox),
                "children": kids,
                "slider": {
                    "value": round(max(0.0, min(1.0, value / tw)), 4),
                    "track": name,
                    "fill": fill.name,
                    "handle": handle.name,
                },
            }
            out.insert(min(idxs), node)
            made.append(node["name"])
        if made:
            self.todos.append({"type": "slider", "made": made})
        return out

    def build_baked(self, target, extra):
        """目标图 + 无名层一起烘焙，rect 扩到并集。"""
        x0 = min([target.bbox[0]] + [l.bbox[0] for l in extra])
        y0 = min([target.bbox[1]] + [l.bbox[1] for l in extra])
        x1 = max([target.bbox[2]] + [l.bbox[2] for l in extra])
        y1 = max([target.bbox[3]] + [l.bbox[3] for l in extra])
        x0, y0 = max(0, x0), max(0, y0)
        x1, y1 = min(self.canvas[0], x1), min(self.canvas[1], y1)

        # 超大图（如盖满画布的那张 DIVIDE 纹理）不能整幅烘，夹到目标层范围外扩 24px
        if (x1 - x0) * (y1 - y0) > self.canvas_area * MAX_BAKE_AREA:
            tx0, ty0, tx1, ty1 = target.bbox
            x0, y0 = max(0, tx0 - 24), max(0, ty0 - 24)
            x1, y1 = min(self.canvas[0], tx1 + 24), min(self.canvas[1], ty1 + 24)
            self.todos.append({"type": "clamp", "target": target.name,
                               "why": "并集超过画布 25%，裁到目标层 ±24px"})
        bbox = (x0, y0, x1, y1)

        order = sorted([target] + extra, key=lambda l: self.zindex(l))
        arr = bake(order, bbox)
        node = self.build_node(target, emit=False)   # 先按原样建节点（拿 text 等），不单独出图
        node["rect"] = self.rect(bbox)
        node["image"] = self.emit_image(target.name, arr, bbox)
        node["baked"] = [l.name for l in extra]
        self.todos.append({"type": "bake", "target": target.name,
                           "into": [l.name for l in extra], "rect": list(bbox)})
        return node

    def zindex(self, layer):
        return self._z.get(id(layer), 0)

    def rect(self, bbox):
        return [int(bbox[0]), int(bbox[1]), int(bbox[2] - bbox[0]), int(bbox[3] - bbox[1])]


def prefab_name_of(group_name):
    """组名 → prefab 名：e_xxxx_xxxx_ui → xxxx_xxxx_ui（只去掉 e_ 前缀）。

    老李的规则是机械的：PSD 里画几个 e_xxx_ui，就出几个 xxx_ui。
    """
    return group_name[2:] if group_name.startswith("e_") else group_name


def strip_entity(name):
    return name[2:] if name.startswith("e_") else name


def prefab_short_of(prefab_name, module):
    """prefab 名 → 图片名前缀用的短名。

    setting_ui        → setting
    setting_detail_ui → detail        （module=setting 时把前缀省掉）
    main_panel_ui     → main_panel
    """
    s = prefab_name
    for suf in ("_ui", "_obj"):
        if s.endswith(suf):
            s = s[: -len(suf)]
            break
    if module and s.startswith(module + "_"):
        s = s[len(module) + 1:]
    return s or prefab_name


def is_ui_root_name(name):
    return name.startswith("e_") and (name.endswith("_ui") or name.endswith("_obj"))


def _deep_roots(node, out):
    """递归找 e_xxx_ui；命中就不再往下钻，避免父子重复。隐藏的组整棵跳过。"""
    for layer in node:
        if not layer.is_group():
            continue
        if not layer.visible:
            continue
        if is_ui_root_name(layer.name):
            out.append(layer)
            continue
        _deep_roots(layer, out)


def find_roots(psd):
    """PSD 里所有 e_xxx_ui / e_xxx_obj 组，按 z 序（底→顶）返回。

    一个 PSD 可以放好几个 UI：每个 e_xxx_ui 各自出一份 prefab，
    所以这里返回列表而不是单个根。

    先只看顶层 —— 顶层的才算数，嵌套在某个 e_xxx_ui 里面的子 UI 不单独出。
    顶层一个都没有时才往深处找（设计常把几个界面塞进一个文件夹里，
    那种情况不该直接报「找不到」）。
    """
    top = [l for l in psd if l.is_group() and is_ui_root_name(l.name) and l.visible]
    if top:
        return top

    deep = []
    _deep_roots(psd, deep)
    if deep:
        print("  提示：顶层没有 e_xxx_ui，改用嵌套的 %d 个组：%s"
              % (len(deep), [l.name for l in deep]), flush=True)
        return deep

    # 兜底：只有一个 e_ 开头的组、但没按规范以 _ui 结尾 —— 用 --name 指定的名字
    loose = [l for l in psd if l.is_group() and l.name.startswith("e_") and l.visible]
    if len(loose) == 1:
        return loose
    if loose:
        raise SystemExit("PSD 里有多个 e_ 组，但都没有 _ui / _obj 后缀：%s"
                         % [l.name for l in loose])
    hidden = [l.name for l in psd
              if l.is_group() and is_ui_root_name(l.name) and not l.visible]
    if hidden:
        raise SystemExit("要出的组现在是隐藏的（%s）。PS 里把那个组的小眼睛打开再跑 —— "
                         "隐藏节点按规矩整棵跳过，不导图也不校验。" % hidden)
    raise SystemExit("找不到 e_xxx_ui 组（顶层和嵌套都找过了）")


def main():
    ap = argparse.ArgumentParser()
    ap.add_argument("--psd", required=True)
    ap.add_argument("--project", required=True)
    ap.add_argument("--module", default="setting")
    ap.add_argument("--name", default=None,
                    help="兜底 prefab 名。只在顶层组没按 _ui/_obj 规范命名时才会用到")
    ap.add_argument("--work", required=True)
    ap.add_argument("--png-subdir", default=None)
    ap.add_argument("--no-reuse", action="store_true", help="不做图片复用，全部重新导出")
    ap.add_argument("--hamming", type=int, default=NEAR_HAMMING, help="感知哈希阈值，越小越严")
    ap.add_argument("--ndiff", type=float, default=NEAR_NDIFF,
                    help="归一化灰度差阈值（0..1），越小越严")
    ap.add_argument("--auto-near", action="store_true",
                    help="感知哈希命中直接复用（默认只当候选，交人工/AI 复核）")
    ap.add_argument("--ai-base-url", default=None, help="OpenAI 兼容接口根地址，如 https://xxx/v1")
    ap.add_argument("--ai-key", default=None, help="接口 key（不给就跳过自动判定）")
    ap.add_argument("--ai-model", default=None, help="视觉模型名")
    ap.add_argument("--ai-timeout", type=int, default=120, help="单次请求超时秒数")
    args = ap.parse_args()

    os.makedirs(os.path.join(args.work, "png"), exist_ok=True)
    png_subdir = args.png_subdir or ("Assets/GameRes/ui/img/%s" % args.module)

    psd = PSDImage.open(args.psd)
    # 先清图层名首尾空白，再找根。晚于这里改就没用了：
    # prefab 名、图片名、_obj 引用点全是从 layer.name 派生的。
    fixed_names = strip_layer_names(psd)
    if fixed_names:
        print("  图层名首尾空白已清理：%d 个" % fixed_names, flush=True)

    roots = find_roots(psd)

    # 组名 → prefab 名先算一遍，重名要在开工前就拦住
    names = []
    for r in roots:
        pname = prefab_name_of(r.name)
        if not (pname.endswith("_ui") or pname.endswith("_obj")):
            if args.name:
                pname = args.name
            else:
                raise SystemExit(
                    "顶层组 `%s` 没法推出 prefab 名：组名要以 _ui 或 _obj 结尾，"
                    "或者用 --name 指定一个" % r.name)
        if not (pname.endswith("_ui") or pname.endswith("_obj")):
            raise SystemExit("prefab 名必须以 _ui 或 _obj 结尾（UIScriptGenerator 的要求）：%s" % pname)
        names.append(pname)
    dup = [n for n in set(names) if names.count(n) > 1]
    if dup:
        raise SystemExit("多个顶层组映射到同一个 prefab 名：%s" % dup)

    b = Builder(psd, args.project, args.module, args.work, png_subdir)
    b.hamming_limit = max(0, args.hamming)
    b.ndiff_limit = max(0.0, args.ndiff)
    b.auto_near = bool(args.auto_near)
    if args.no_reuse:
        b.png_index = []
    # 多个组共用一个模块目录，图片名必须带 prefab 短名才不撞
    b.multi_prefab = len(roots) > 1

    # 同父重名：自动补字母（a/b/c…）再建树，别让 UIScriptGenerator 中止。
    # 必须赶在建树之前改，图片名、_obj 引用点都是从 layer.name 派生的。
    for r in roots:
        dedupe_sibling_names(r, b.renames, r.name)

    # 给所有叶子编 z 序，供烘焙排序
    b._z = {id(l): i for i, (l, _) in enumerate(walk(psd)) if not l.is_group()}

    # 一个顶层组 = 一个 prefab。图片池共用，所以跨 prefab 的同一张图只导一份。
    prefabs = [p for p in (b.build_prefab(r) for r in roots) if p is not None]

    # 不合法的节点一次全报：改一个跑一遍太费人
    if b.problems:
        print("", flush=True)
        print("发现 %d 个不合法的节点（全部列出，不是只报第一条）：" % len(b.problems),
              flush=True)
        for i, p in enumerate(b.problems, 1):
            print("  %d. [%s] %s" % (i, p["kind"], p["node"]), flush=True)
            print("     所在组: %s" % p["parent"], flush=True)
            print("     %s" % p["detail"], flush=True)
        print("", flush=True)
        print("PSD: %s" % os.path.abspath(args.psd), flush=True)
        print("改完重跑即可；这次没有产出 prefab。", flush=True)
        raise SystemExit(1)

    # 可选：直接让视觉模型把候选判掉。不配就走人工回路，行为完全一致。
    if args.ai_base_url and args.ai_key and args.ai_model and pending_items(b):
        print("AI 复核 %d 个候选…" % len(pending_items(b)), flush=True)
        dec = ai_review(b, args.project, args.ai_base_url, args.ai_key,
                        args.ai_model, args.ai_timeout)
        n = apply_ai_decisions(b, dec)
        print("  AI 判定 %d 个，其中复用 %d 个" % (len(dec), n))
        if dec:
            print("  结论已写入 %s" % save_reuse_map(b, args.work))

    # 同父重名兜底检查：前面已经自动改过名了，走到这里说明改名有漏（工具 bug）
    def dup_check(node, path=""):
        seen = {}
        for c in node.get("children", []):
            seen[c["name"]] = seen.get(c["name"], 0) + 1
        bad = [k for k, v in seen.items() if v > 1]
        if bad:
            raise SystemExit("同父重名没改干净（工具的 bug，请报给我）：%s -> %s"
                             % (path or "/", bad))
        for c in node.get("children", []):
            dup_check(c, path + "/" + c["name"])
    for p in prefabs:
        dup_check(p["tree"], "/" + p["name"])

    ir = {
        "psd": os.path.abspath(args.psd),
        "module": args.module,
        "canvas": list(b.canvas),
        "pngSubdir": png_subdir,
        "images": [dict(key=k, **v) for k, v in b.images.items()],
        "objNodes": b.obj_nodes,
        "prefabs": prefabs,
        "hiddenNodes": b.hidden_skipped,
        "renamedNodes": b.renames,
        "todos": b.todos,
    }
    out = os.path.join(args.work, "ir.json")
    with open(out, "w", encoding="utf-8") as f:
        json.dump(ir, f, ensure_ascii=False, indent=1)

    reuse = sum(1 for v in b.images.values() if v.get("reuse"))
    alias = sum(1 for v in b.images.values() if v.get("alias"))
    exact = sum(1 for v in b.images.values() if v.get("reuseHow") == "exact")
    near = sum(1 for v in b.images.values() if v.get("reuseHow") == "near")
    manual = sum(1 for v in b.images.values() if v.get("reuseHow") == "manual")
    ai = sum(1 for v in b.images.values() if v.get("reuseHow") == "ai")
    confident = sum(1 for v in b.images.values() if v.get("reuseHow") == "confident")
    same_art = sum(1 for v in b.images.values() if v.get("reuseHow") == "same-art")
    slice9 = sum(1 for v in b.images.values() if v.get("reuseHow") == "9slice")
    solid = sum(1 for v in b.images.values() if v.get("reuseHow") == "solid")
    fresh = len(b.images) - reuse - alias
    print("IR: %s" % out)
    print("预制体 %d 个：" % len(prefabs))
    for p in prefabs:
        print("  · %s（PSD 组 %s，节点 %d）" % (p["name"], p["source"], count(p["tree"])))
    print("图片 %d：复用已有 %d（纯色 %d / 精确 %d / 九宫格 %d / 高置信 %d / 同款 %d / 人工 %d / AI %d / 自动感知 %d），"
          "同批重复 %d，新导出 %d"
          % (len(b.images), reuse, solid, exact, slice9, confident, same_art, manual, ai, near, alias, fresh))
    if b.solid_hits:
        for m in b.solid_hits:
            print("  [纯色] %s（%dx%d）→ %s（%dx%d），整张 RGBA(%s)，拉伸不改变任何像素"
                  % (m["node"], m["w"], m["h"], m["existing"], m["ew"], m["eh"],
                     ",".join(str(v) for v in m["rgba"])))
    if b.slice_hits:
        for m in b.slice_hits:
            print("  [九宫格] %s（%dx%d）→ %s（%dx%d），上下边 %d/%d px 不拉伸，只拉中间"
                  % (m["node"], m["w"], m["h"], m["existing"], m["ew"], m["eh"],
                     m["border"][3], m["border"][1]))
    if b.confident_hits:
        for m in b.confident_hits:
            print("  [高置信] %s → %s（灰 %.3f / 色 %.3f / 中位色 %.0f / h=%d）"
                  % (m["node"], m["existing"], m["ndiff"], m["cdiff"],
                     m["meddiff"], m["hamming"]))
    if b.same_art_hits:
        for m in b.same_art_hits:
            print("  [同款] %s → %s（形状 %.3f / 主色差 %.0f / h=%d）—— 同一张图，渲染不同"
                  % (m["node"], m["existing"], m["ndiff"], m["meddiff"], m["hamming"]))
    for m in b.obj_nodes:
        tgt = m.get("objPrefab") or m["node"]
        extra = "" if tgt == m["node"] else "（节点改名过，仍用原名找预制体）"
        print("  [外链] %s（%s）：子树 %d 层跳过，等 Unity 侧找 %s.prefab%s"
              % (m["node"], m.get("prefab") or "-", m["layers"], tgt, extra))
    if b.renames:
        for m in b.renames:
            print("  [重名] %s：%s → %s" % (m["path"], m["old"], m["new"]), flush=True)
    if b.hidden_skipped:
        total = sum(h["layers"] for h in b.hidden_skipped)
        names = "、".join(h["name"] for h in b.hidden_skipped[:6])
        more = "" if len(b.hidden_skipped) <= 6 else " 等"
        print("  [隐藏] 跳过 %d 个节点（共 %d 层，不导图也不校验）：%s%s"
              % (len(b.hidden_skipped), total, names, more))
    if b.same_run:
        for m in b.same_run_log:
            print("  [同批重复] %s → 复用 %s" % (m["node"], m["alias"]))
    for t in b.todos:
        if t.get("type") == "obj":
            # 外链节点上面已经按「[外链]」打过一遍了，这里只补一句原因，别再把整个 dict 倒出来
            print("  [obj] %s → %s.prefab：%s"
                  % (t["name"], t.get("target"), t.get("why")))
        elif t.get("type") == "bake-group":
            print("  [烘焙] %s：%s" % (t["name"], t.get("why")))
        else:
            print("  [%s] %s" % (t["type"], json.dumps(t, ensure_ascii=False)))
    if b.flat_skipped:
        print("  [提示] %d 次比对因近似纯色被跳过（没有可比结构，不猜）" % b.flat_skipped)
    pend = [m for m in b.near_miss if m.get("cands")]
    if pend:
        print("  [待复核] %d 个节点有相似图，等人工/AI 拍板" % len(pend))
        for m in pend[:8]:
            c = m["cands"][0]
            print("    · %s ≈ %s（形状 %.3f / 主色差 %.0f / h=%d）"
                  % (m["node"], c["path"], c["ndiff"], c["meddiff"], c["hamming"]))

    report, sheet, prompt = write_reuse_artifacts(b, work=args.work, project=args.project)
    print("复用报告: %s" % report)
    if sheet:
        print("待复核对照图: %s（%d 组）" % (sheet, len(pending_items(b))))
        print("复核说明: %s" % prompt)
    elif pending_items(b):
        print("有 %d 个候选没排进对照图（超过上限）" % len(pending_items(b)))


def count(node):
    return 1 + sum(count(c) for c in node.get("children", []))


# ---------------------------------------------------------------- 复核产物

THUMB = 128
LABEL_W = 340
GAP = 24
HEADER_H = 62

FONT_CAND = (
    "/System/Library/Fonts/Supplemental/Arial.ttf",
    "/System/Library/Fonts/Helvetica.ttc",
    "/Library/Fonts/Arial.ttf",
    "C:/Windows/Fonts/arial.ttf",
)


def _font(size):
    """对照图上只用 ASCII 标签，随便找个西文字体就行（PIL 默认字体太小）。"""
    for p in FONT_CAND:
        if os.path.exists(p):
            try:
                return ImageFont.truetype(p, size)
            except Exception:
                pass
    try:
        return ImageFont.load_default(size)
    except TypeError:
        return ImageFont.load_default()


def _checker(size, step=8):
    """透明区用浅棋盘格垫底：深色和浅色素材都看得清，也看得出哪块是空的。"""
    im = Image.new("RGB", (size, size), (206, 206, 212))
    d = ImageDraw.Draw(im)
    for y in range(0, size, step):
        for x in range(0, size, step):
            if ((x // step) + (y // step)) % 2 == 0:
                d.rectangle([x, y, x + step - 1, y + step - 1], fill=(232, 232, 238))
    return im


def _thumb(path):
    try:
        im = Image.open(path)
        im.load()
    except Exception:
        return None
    im = im.convert("RGBA")
    bg = _checker(THUMB)
    box = THUMB - 8
    # 细长条（进度条、底框）按比例缩会变成一条线，看不清；
    # 两个缩略图用同一种拉伸方式，形状对比依然成立。
    if im.size[0] and im.size[1] and max(im.size) / float(min(im.size)) > 3.0:
        im = im.resize((box, box), Image.LANCZOS)
    else:
        im.thumbnail((box, box), Image.LANCZOS)
    bg.paste(im, ((THUMB - im.size[0]) // 2, (THUMB - im.size[1]) // 2), im)
    return bg


def pending_items(b):
    """还没结论的候选（AI 判过的、人工 map 判过的都不再列）。"""
    return [m for m in b.near_miss if not m.get("verdict")]


def make_contact_sheet(b, work, project, limit=80):
    """待复核候选排成对照图：左边新切图，右边 A/B/C 是工程里已有的近似图。"""
    rows = pending_items(b)[:limit]
    if not rows:
        return None
    maxc = min(3, max(len(r["cands"]) for r in rows))
    row_h = THUMB + 56   # 多留一行给 same-art 标记
    width = LABEL_W + THUMB * (1 + maxc) + GAP * (2 + maxc) + 16
    width = max(width, 660)   # 表头文字别被裁掉
    height = HEADER_H + row_h * len(rows) + 8
    sheet = Image.new("RGB", (width, height), (22, 22, 26))
    draw = ImageDraw.Draw(sheet)
    f11, f12, f13 = _font(11), _font(12), _font(13)

    draw.text((12, 6), "PSD2UI  image reuse review", font=f13, fill=(235, 235, 240))
    draw.text((12, 26),
              "left = newly sliced   |   A/B/C = existing candidates "
              "(h = dHash distance, d = normalized gray diff, c = color diff, lower is closer)",
              font=f11, fill=(150, 150, 160))
    draw.text((12, 42),
              "same-art = same icon, different shadow / outline / resolution "
              "(size may differ, so it gets stretched on reuse)",
              font=f11, fill=(200, 160, 90))

    for i, r in enumerate(rows):
        y = HEADER_H + i * row_h
        draw.text((12, y + 6), "%02d" % i, font=f12, fill=(110, 110, 120))
        draw.text((42, y + 6), r["node"][:40], font=f12, fill=(228, 228, 235))
        draw.text((42, y + 24), "%dx%d" % (r["w"], r["h"]), font=f11, fill=(140, 140, 150))

        x = LABEL_W
        tn = _thumb(r["png"])
        if tn:
            sheet.paste(tn, (x, y + 22))
        draw.text((x + 2, y + 22 + THUMB + 3), "new", font=f11, fill=(150, 200, 150))
        x += THUMB + GAP

        for j, c in enumerate(r["cands"][:maxc]):
            tc = _thumb(os.path.join(project, c["path"]))
            if tc:
                sheet.paste(tc, (x, y + 22))
            draw.text((x + 2, y + 4), "ABC"[j], font=f12, fill=(140, 190, 255))
            draw.text((x + 16, y + 5), "h=%d d=%.3f c=%.3f"
                      % (c["hamming"], c.get("ndiff", 0), c.get("cdiff", 0)),
                      font=f11, fill=(150, 150, 160))
            draw.text((x + 2, y + 22 + THUMB + 3),
                      "%s %dx%d" % (os.path.basename(c["path"])[:14], c.get("w", 0), c.get("h", 0)),
                      font=f11, fill=(135, 135, 145))
            if c.get("how") == "same-art":
                # 同一张图、换了渲染（投影/描边/分辨率）—— 提示一下，别当成像素级一致
                draw.text((x + 2, y + 34 + THUMB + 3), "same-art", font=f11, fill=(240, 190, 90))
            x += THUMB + GAP

    out = os.path.join(work, SHEET_NAME)
    sheet.save(out)
    return out


def write_prompt(b, work):
    """给 WorkBuddy / 任意大模型直接吃的复核说明，省得每次手写。"""
    items = pending_items(b)
    if not items:
        return None
    skeleton = {m["node"]: "<Assets/... 或 false>" for m in items}
    lines = [
        "# PSD2UI 图片复用复核",
        "",
        "## 任务",
        "看同目录的 `reuse_candidates.png`。每一行左边是 PSD 新切出来的图，",
        "右边 A/B/C 是工程里已有的候选图。判断它们是不是**同一个视觉元素**。",
        "",
        "判定标准：允许缩放、重新压缩、轻微色差、抗锯齿差异；",
        "形状 / 内容 / 风格 / 明暗结构不同的一律不复用。",
        "",
        "## 输出",
        "只输出一个 JSON 对象，键是节点名，值是：",
        "- 复用 → 候选图的工程路径（从下表原样抄，Assets/ 开头）",
        "- 不复用 → false",
        "",
        "```json",
        json.dumps(skeleton, ensure_ascii=False, indent=1),
        "```",
        "",
        "## 待判清单（%d 个）" % len(items),
        "",
        "| 节点 | 新图尺寸 | 候选 |",
        "|---|---|---|",
    ]
    for m in items:
        cands = "<br>".join("`%s` %dx%d (h=%d, d=%.3f, c=%.3f)"
                            % (c["path"], c.get("w", 0), c.get("h", 0),
                               c["hamming"], c.get("ndiff", 0), c.get("cdiff", 0))
                            for c in m["cands"])
        lines.append("| `%s` | %dx%d | %s |" % (m["node"], m["w"], m["h"], cands))
    out = os.path.join(work, PROMPT_NAME)
    with open(out, "w", encoding="utf-8") as f:
        f.write("\n".join(lines) + "\n")
    return out


def write_reuse_artifacts(b, work, project):
    b.sig_cache.save()
    report = {
        "hammingLimit": b.hamming_limit,
        "autoNear": b.auto_near,
        "confidentRule": {
            "ndiff": CONF_NDIFF, "cdiff": CONF_CDIFF,
            "meddiff": CONF_MEDIAN, "hamming": CONF_HAMMING,
        },
        "confident": b.confident_hits,
        "slice9": b.slice_hits,
        "solid": b.solid_hits,
        "applied": b.reuse_log,
        "sameRun": b.same_run_log,
        "pending": [{"node": m["node"], "newPng": m["png"],
                     "size": [m["w"], m["h"]], "candidates": m["cands"]}
                    for m in pending_items(b)],
        "reuseMapSkeleton": {m["node"]: None for m in pending_items(b)},
    }
    p = os.path.join(work, REPORT_NAME)
    with open(p, "w", encoding="utf-8") as f:
        json.dump(report, f, ensure_ascii=False, indent=1)
    return p, make_contact_sheet(b, work, project), write_prompt(b, work)


# ---------------------------------------------------------------- 可选：直接调视觉模型
#
# Unity 里没有官方途径调 WorkBuddy，所以这里留一个通用的 OpenAI 兼容入口：
# 填了 base_url + key + model，切图跑完就顺手把候选判掉，全自动。
# 不填就走「对照图 + 粘贴结论」的人工回路，一条命令都不用改。

def _img_b64(path, maxside=384):
    try:
        im = Image.open(path)
        im.load()
    except Exception:
        return None
    im = im.convert("RGBA")
    im.thumbnail((maxside, maxside), Image.LANCZOS)
    bg = Image.new("RGB", im.size, (0, 0, 0))
    bg.paste(im, (0, 0), im)
    buf = io.BytesIO()
    bg.save(buf, "PNG")
    return base64.b64encode(buf.getvalue()).decode("ascii")


def _post_json(url, payload, api_key, timeout):
    req = urllib.request.Request(
        url,
        data=json.dumps(payload).encode("utf-8"),
        headers={"Content-Type": "application/json",
                 "Authorization": "Bearer " + api_key},
        method="POST",
    )
    with urllib.request.urlopen(req, timeout=timeout) as r:
        return json.loads(r.read().decode("utf-8"))


def _extract_json(text):
    """模型爱在 JSON 前后加解释，抠出第一个完整对象。"""
    if not text:
        return None
    i = text.find("{")
    if i < 0:
        return None
    depth = 0
    instr = False
    esc = False
    for j in range(i, len(text)):
        ch = text[j]
        if instr:
            if esc:
                esc = False
            elif ch == "\\":
                esc = True
            elif ch == '"':
                instr = False
            continue
        if ch == '"':
            instr = True
        elif ch == "{":
            depth += 1
        elif ch == "}":
            depth -= 1
            if depth == 0:
                try:
                    return json.loads(text[i:j + 1])
                except ValueError:
                    return None
    return None


AI_SYS = ("You are a game UI asset reviewer. Decide whether two images depict the same "
          "visual element. Answer with JSON only, no prose.")
AI_BATCH = 5


def ai_review(b, project, base_url, api_key, model, timeout=120):
    """把 near_miss 丢给视觉模型判。返回 {node: path|False}，失败的批次跳过。"""
    items = pending_items(b)
    if not items:
        return {}
    url = base_url.rstrip("/") + "/chat/completions"
    decisions = {}

    for start in range(0, len(items), AI_BATCH):
        batch = items[start:start + AI_BATCH]
        content = [{
            "type": "text",
            "text": ("For each item below: IMG_NEW is a freshly sliced sprite, "
                     "CAND_N is an existing sprite already in the project. "
                     "Say whether one candidate is the SAME visual element as IMG_NEW "
                     "(scaling, recompression, minor color shift and AA differences are fine; "
                     "different shape/content/style is NOT the same).\n"
                     "Reply with JSON only: {\"<id>\": \"A\"|\"B\"|\"C\"|false} "
                     "where the letter is the chosen candidate, false = none matches.\n"),
        }]
        for k, m in enumerate(batch):
            content.append({"type": "text", "text": "item %d  id=%s" % (k, m["node"])})
            content.append({"type": "text", "text": "IMG_NEW"})
            d = _img_b64(m["png"])
            if d:
                content.append({"type": "image_url",
                                "image_url": {"url": "data:image/png;base64," + d}})
            for j, c in enumerate(m["cands"][:3]):
                content.append({"type": "text", "text": "CAND_%s" % "ABC"[j]})
                d = _img_b64(os.path.join(project, c["path"]))
                if d:
                    content.append({"type": "image_url",
                                    "image_url": {"url": "data:image/png;base64," + d}})

        payload = {
            "model": model,
            "temperature": 0,
            "messages": [{"role": "system", "content": AI_SYS},
                         {"role": "user", "content": content}],
        }
        try:
            resp = _post_json(url, payload, api_key, timeout)
            text = resp["choices"][0]["message"]["content"]
            if isinstance(text, list):
                text = "".join(p.get("text", "") for p in text if isinstance(p, dict))
        except Exception as e:
            print("  [AI] 第 %d 批失败：%s" % (start // AI_BATCH + 1, e))
            continue

        got = _extract_json(text) or {}
        for k, m in enumerate(batch):
            v = got.get(m["node"], got.get(str(k)))
            if v is None:
                continue
            if v is False or str(v).lower() in ("false", "none", "no"):
                decisions[m["node"]] = False
                m["verdict"] = False
                continue
            letter = str(v).strip().upper()[:1]
            idx = "ABC".find(letter)
            if 0 <= idx < len(m["cands"]):
                decisions[m["node"]] = m["cands"][idx]["path"]
                m["verdict"] = m["cands"][idx]["path"]
        print("  [AI] 第 %d 批：判了 %d 个" % (start // AI_BATCH + 1, len(got)))

    return decisions


def apply_ai_decisions(b, decisions):
    """把 AI 结论写回 images，并落进 reuse_map.json（下次不用再问模型）。"""
    if not decisions:
        return 0
    n = 0
    for node, verdict in decisions.items():
        entry = next((m for m in b.near_miss if m["node"] == node), None)
        if entry is None:
            continue
        b.reuse_map[node] = verdict
        if not verdict:
            continue
        key = entry.get("key")
        if not key or key not in b.images:
            continue
        b.images[key]["reuse"] = verdict
        b.images[key]["reuseHow"] = "ai"
        b.images[key]["hamming"] = entry["cands"][0]["hamming"] if entry["cands"] else None
        b.reuse_log.append({"node": node, "existing": verdict,
                            "how": "ai", "hamming": b.images[key]["hamming"]})
        n += 1
    return n


def save_reuse_map(b, work):
    p = os.path.join(work, REUSE_MAP_NAME)
    with open(p, "w", encoding="utf-8") as f:
        json.dump(b.reuse_map, f, ensure_ascii=False, indent=1)
    return p


if __name__ == "__main__":
    main()
