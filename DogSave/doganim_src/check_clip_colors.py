import json, os, glob, sys, collections

root = "assets/assetsPackage/ui/uigamemain"
color = sys.argv[1]

# 只读这个颜色自己的帧 meta
uuid2folder = {}
for meta in glob.glob(root + "/dogAtlas/" + color + "/*/*.png.meta"):
    with open(meta) as f:
        d = json.load(f)
    u = d.get("uuid")
    if u:
        uuid2folder[u] = os.path.basename(os.path.dirname(meta[:-5]))
print("[%s] own frames: %d" % (color, len(uuid2folder)))

bad = 0
for anim in sorted(glob.glob(root + "/animations/dog/" + color + "/*.anim")):
    action = os.path.basename(anim)[:-5]
    with open(anim) as f:
        d = json.load(f)
    uuids = []

    def walk(o):
        if isinstance(o, dict):
            if "__uuid__" in o:
                uuids.append(o["__uuid__"])
            for v in o.values():
                walk(v)
        elif isinstance(o, list):
            for v in o:
                walk(v)

    walk(d)
    uuids = [u.split("@")[0] for u in uuids]
    foreign = [u for u in uuids if u not in uuid2folder]
    folders = collections.Counter(uuid2folder.get(u, "<FOREIGN>") for u in uuids)
    status = "OK " if not foreign else "BAD"
    if foreign:
        bad += 1
    print("  %s %-6s frames=%-3d foreign=%-3d folders=%s"
          % (status, action, len(uuids), len(foreign), dict(folders)))
print("[%s] bad=%d" % (color, bad))
