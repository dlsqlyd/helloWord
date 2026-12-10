#!/usr/bin/env python3
# -*- coding: utf-8 -*-
"""为 fx/praise 目录下新生成的 20 帧 × 4 词 PNG 重建 .meta，并把 4 个 .anim 改成 20 帧 @24fps。"""
import json, os, uuid, copy, glob

ROOT = os.path.dirname(os.path.dirname(os.path.abspath(__file__)))
FX = os.path.join(ROOT, "assets", "assetsPackage", "ui", "uigamemain", "fx", "praise")
ANI = os.path.join(ROOT, "assets", "assetsPackage", "ui", "uigamemain", "animations", "fx")
TPL = "/tmp/meta_tpl.json"
FRAMES = 20
SAMPLE = 24

WORDS = ["nice", "wow", "perfect", "well_done"]


def make_metas():
    tpl = json.load(open(TPL, encoding="utf-8"))
    mapping = {}
    for w in WORDS:
        for i in range(FRAMES):
            name = "praise_%s_%02d" % (w, i)
            png = os.path.join(FX, name + ".png")
            assert os.path.exists(png), png
            uid = str(uuid.uuid4())
            meta = copy.deepcopy(tpl)
            meta["uuid"] = uid
            meta["subMetas"]["6c48a"]["uuid"] = uid + "@6c48a"
            meta["subMetas"]["6c48a"]["displayName"] = name
            meta["subMetas"]["6c48a"]["userData"]["imageUuidOrDatabaseUri"] = uid
            meta["subMetas"]["f9941"]["uuid"] = uid + "@f9941"
            meta["subMetas"]["f9941"]["displayName"] = name
            ud = meta["subMetas"]["f9941"]["userData"]
            ud["width"] = ud["rawWidth"] = 480
            ud["height"] = ud["rawHeight"] = 200
            ud["imageUuidOrDatabaseUri"] = uid + "@6c48a"
            ud["vertices"]["uv"] = [0, 200, 480, 200, 0, 0, 480, 0]
            meta["userData"]["redirect"] = uid + "@6c48a"
            with open(png + ".meta", "w", encoding="utf-8") as f:
                json.dump(meta, f, ensure_ascii=False, indent=2)
            mapping[name] = uid + "@f9941"
    return mapping


def rebuild_anim(word, mapping):
    path = os.path.join(ANI, "praise_%s.anim" % word)
    d = json.load(open(path, encoding="utf-8"))
    clip = d[0]
    curve = None
    for o in d:
        if o.get("__type__") == "cc.ObjectCurve":
            curve = o
            break
    clip["sample"] = SAMPLE
    clip["_duration"] = round(FRAMES / SAMPLE, 6)
    curve["_times"] = [round(i / SAMPLE, 6) for i in range(FRAMES)]
    curve["_values"] = [
        {"__uuid__": mapping["praise_%s_%02d" % (word, i)], "__expectedType__": "cc.SpriteFrame"}
        for i in range(FRAMES)
    ]
    with open(path, "w", encoding="utf-8") as f:
        json.dump(d, f, ensure_ascii=False, indent=2)


if __name__ == "__main__":
    m = make_metas()
    for w in WORDS:
        rebuild_anim(w, m)
    pngs = sorted(glob.glob(os.path.join(FX, "*.png")))
    metas = sorted(glob.glob(os.path.join(FX, "*.png.meta")))
    print("png:", len(pngs), "meta:", len(metas))
