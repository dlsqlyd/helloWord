#!/usr/bin/env python3
"""打包版本号管理（唯一真源：工程根目录 version.json）。

用法：
    python3 Tools/version.py show           打印当前版本号
    python3 Tools/version.py bump           打包前调用：末位 +1，写回 version.json 并同步 GameVersion.ts
    python3 Tools/version.py sync           只按 version.json 重新生成 GameVersion.ts
    python3 Tools/version.py set 1.2.3      手动指定版本号（同步 versionCode 自增）

版本号会被三处使用：
    1. Android 版本：native/engine/android/app/build.gradle 直接读取 version.json 的 version / versionCode
    2. 游戏内显示：assets/scripts/Code/Game/GameVersion.ts（本脚本自动生成）
    3. 打包脚本 / 人：直接看 version.json
"""
import json
import os
import sys

ROOT = os.path.dirname(os.path.dirname(os.path.abspath(__file__)))
VERSION_FILE = os.path.join(ROOT, "version.json")
TS_FILE = os.path.join(ROOT, "assets", "scripts", "Code", "Game", "GameVersion.ts")
SETTING_PREFAB = os.path.join(ROOT, "assets", "assetsPackage", "ui", "uisetting", "prefabs", "uiSettingView.prefab")


def load():
    with open(VERSION_FILE, "r", encoding="utf-8") as f:
        data = json.load(f)
    return str(data.get("version", "1.0.0")), int(data.get("versionCode", 1))


def save(version, code):
    with open(VERSION_FILE, "w", encoding="utf-8") as f:
        json.dump({"version": version, "versionCode": code}, f, ensure_ascii=False, indent=2)
        f.write("\n")
    sync_ts(version, code)


def sync_ts(version, code):
    os.makedirs(os.path.dirname(TS_FILE), exist_ok=True)
    content = (
        "// 本文件由 Tools/version.py 根据工程根目录 version.json 自动生成，请勿手动修改。\n"
        "// 打包前执行 `python3 Tools/version.py bump` 会把末位 +1 并同步到这里。\n"
        f'export const GAME_VERSION: string = "{version}";\n'
        f"export const GAME_VERSION_CODE: number = {code};\n"
    )
    with open(TS_FILE, "w", encoding="utf-8") as f:
        f.write(content)
    sync_prefab(version)


def sync_prefab(version):
    """同步 uiSettingView.prefab 里 versionLabel 节点的默认文字（编辑器里看到的也是当前版本）。"""
    if not os.path.exists(SETTING_PREFAB):
        return
    try:
        with open(SETTING_PREFAB, "r", encoding="utf-8") as f:
            data = json.load(f)
        changed = False
        for i, obj in enumerate(data):
            if obj.get("__type__") != "cc.Label":
                continue
            node_ref = obj.get("node") or {}
            node = data[node_ref.get("__id__", -1)] if isinstance(node_ref.get("__id__"), int) else None
            if node is not None and node.get("_name") == "versionLabel" and obj.get("_string") != f"v{version}":
                obj["_string"] = f"v{version}"
                changed = True
        if changed:
            with open(SETTING_PREFAB, "w", encoding="utf-8") as f:
                json.dump(data, f, ensure_ascii=False, indent=2)
                f.write("\n")
    except Exception as e:
        print(f"sync prefab failed: {e}", file=sys.stderr)


def bump(version):
    parts = version.split(".")
    while len(parts) < 3:
        parts.append("0")
    try:
        parts[2] = str(int(parts[2]) + 1)
    except ValueError:
        parts[2] = "1"
    return ".".join(parts[:3])


def main():
    args = sys.argv[1:]
    cmd = args[0] if args else "show"
    version, code = load()
    if cmd == "bump":
        version = bump(version)
        code += 1
        save(version, code)
        print(version)
    elif cmd == "set":
        if len(args) < 2:
            print("usage: version.py set X.Y.Z", file=sys.stderr)
            sys.exit(2)
        version = args[1]
        code += 1
        save(version, code)
        print(version)
    elif cmd == "sync":
        sync_ts(version, code)
        print(version)
    else:
        print(version)


if __name__ == "__main__":
    main()
