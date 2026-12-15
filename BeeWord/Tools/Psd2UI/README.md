# PSD → UI 工具

一个一次性的转换工具：把带语义命名的 PSD 变成工程里能直接用的 `_ui` 预制体。
只生成资源和预制体，脚本要另外点一次按钮。

**一个 PSD 可以出多个预制体**：每有一个 `e_xxx_ui` 组，就生成一个 `xxx_ui.prefab`
（名字就是组名去掉 `e_`）。`e_a_ui` + `e_b_ui` 两个组 → `a_ui.prefab` + `b_ui.prefab`。

组的层级规则：**优先只看顶层**；顶层一个 `e_xxx_ui` 都没有时，才往深处找
（设计常把几个界面塞进一个文件夹里，这种情况照样能拆开）。顶层有就只用顶层的，
不会把某个 `e_xxx_ui` 里面的子 `e_xxx_ui` 也单独拎出来。

## 安装（每人一次）

### 1. Unity

工程版本是 **2022.3.62f2**（`ProjectSettings/ProjectVersion.txt`），要用同版本打开。

1. 装 [Unity Hub](https://unity.com/download)
2. Hub → **Installs** → **Install Editor** → 选 **2022.3.62f2**
3. 模块只勾 **macOS Build Support**（要出 iOS 再加 iOS；这个工具本身不需要任何平台模块）
4. Hub → **Open** → 选工程根目录 `client11`

> 别用更高版本打开再保存。Library 会整库重导一遍，而且 `UIScriptGenerator` 这类老 Editor 脚本
> 在新版本上不一定还编译得过 —— 到时候是工具链坏了，不是稿子坏了。

### 2. Python

工具本体是 python 脚本（`Tools/Psd2UI/build_ir.py`），Unity 那边只是调它。

- **3.9 以上都行**，本机实测 3.13 正常，macOS 自带的 `/usr/bin/python3`（3.9.6）也够
- **不需要 Photoshop**：工具直接读 psd 二进制，不经过 PS。稿子要在 PS 里做，跑转换不用

### 3. Python 包

只有三个：`psd-tools` / `numpy` / `Pillow`（`Tools/Psd2UI/requirements.txt`）。

```bash
cd <工程根>
python3 -m venv Tools/Psd2UI/.venv
Tools/Psd2UI/.venv/bin/pip install -U pip
Tools/Psd2UI/.venv/bin/pip install -r Tools/Psd2UI/requirements.txt
```

验证一下：

```bash
Tools/Psd2UI/.venv/bin/python -c \
  "import psd_tools, numpy, PIL; print(psd_tools.__version__, numpy.__version__, PIL.__version__)"
```

`.venv` 已进 `.gitignore`，不会污染版本库。**别把某个人的 venv 绝对路径写进代码**，
窗口里那栏存的是本机 EditorPrefs。

### 4. Unity 侧不用装任何插件

| 依赖 | 从哪来 | 要装吗 |
| --- | --- | --- |
| TextMeshPro `3.0.7` | `Packages/manifest.json` | 不要，工程已带 |
| UGUI `1.0.0` | 同上 | 不要 |
| `UIClickEvent` / `RESlider` / `UIScriptGenerator` | 工程自带脚本 | 不要 |
| 工具本体 `Assets/Editor/Psd2UI/` | 跟着仓库走 | 不要，拉代码就有 |

没有第三方 UPM 包、没有 DLL、没有 Editor 扩展需要导入。

### 5. 工程里必须有的两样东西

| 东西 | 路径 | 缺了会怎样 |
| --- | --- | --- |
| `FontText` Tag | `ProjectSettings/TagManager.asset` | 文字节点不打标签，切语言不换字体；日志提示，不中断 |
| 默认 TMP 字体 | `Assets/GameRes/fonts/tmp/default/default.asset` | 文字落 TMP 默认字体；日志警告；描边被跳过 |

本工程两个都有。换新工程时自己补上。

### 6. 可选：AI 判图

不配也能用（默认走人工复核）。要全自动只需要一个 **OpenAI 兼容、支持 `image_url`** 的视觉模型接口，
在窗口「高级」里填地址 / 模型 / Key。不用装任何东西。

### 安装踩坑

- **工程放在 `~/Documents` 下时，从终端跑 batchmode Unity 会报 `project folder or disk is read only`**
  —— 这是 macOS 的文件夹隐私限制，不是权限坏了。用 Hub 打开一切正常；非要用命令行，
  就把终端加进「系统设置 → 隐私与安全性 → 文件与文件夹」。
- `pip install` 报 `externally-managed-environment` = 系统 python 不让装，用上面的 venv。
- 窗口里「Python」那栏填的是**本机解释器绝对路径**，换机器会自动重探，上次记住的路径失效也会重探。

## 打开

Unity 菜单 **Tools → PSD → UI 工具**。

## 跑一遍（第一次）

1. 菜单打开窗口
2. **PSD 路径** 选稿子（里面有 `e_xxx_ui` 组）
3. **图集目录** `Assets/GameRes/ui/img/<模块>`，**Prefab 目录** `Assets/GameRes/prefabs/ui/<模块>`，
   **模块名** 填 `<模块>`
4. 展开「高级」点一下 **检测**，确认 Python 和三个包都在
5. 点 **① 生成资源与预制体** —— 日志里会列出这次出了几个预制体、导了几张图、复用了多少
6. 效果不对就点 **↩ 撤销上一次导出**，改稿再跑
7. 确认没问题再点 **② 生成脚本**

想先试、不想留垃圾：目录先用临时模块名（比如 `setting_tmp`），看完点 **↩ 撤销** 就干净了 ——
撤销会按清单把这次新写的图和预制体一起删掉。

两个目录**必须在 `Assets/` 下**（`Psd2UIWork/` 这种工程内但不在 Assets 里的也不行）。
图片要靠 `AssetDatabase` 导入成 sprite，Assets 外面 Unity 看不见；填错会在开跑前直接报
「图集目录和 Prefab 目录都必须在 Assets/ 下」，不会跑到一半才失败。

## 界面上有什么

窗口分三块：**输入 / 输出 / 高级**，下面三个按钮，再下面是日志区。

| 位置 | 控件 | 说明 |
| --- | --- | --- |
| 输入 | **PSD 路径** | 输入稿，放一个或多个 `e_xxx_ui` 组（顶层优先，没有才往深处找） |
| 输出 | **图集目录** | 一般填 `Assets/GameRes/ui/img/<模块>`。工具只负责把 png 写进这个目录，图集要不要收进去看同目录 `<模块>.spriteatlas` 的配置（本工程是按文件夹收录的，新图会自动进去） |
| 输出 | **Prefab 目录** | 一般填 `Assets/GameRes/prefabs/ui/<模块>` |
| 输出 | **模块名** | 决定默认目录和图片名前缀（`setting` → `setting_bg_img.png`） |
| 高级 | **Python** + 检测 | 本机解释器路径，存 EditorPrefs 不进 git；点「检测」会报缺哪个包、该敲哪条命令 |
| 高级 | **覆盖已有预制体** | 不勾时目标已存在就报错停下（见「覆盖保护」） |
| 高级 | **不做图片复用** | 全部重新导出，只用于排查 |
| 高级 | **Slider 形态** | `Unity Slider（可拖动）` / `RESlider（只显示，脚本生成器认这个）` |
| 高级 | **生成后自动让 AI 判候选图** + 接口地址 / 模型 | 可选，不填就走人工复核（见「图片复用」） |

**没有「Prefab 名」输入框** —— 名字由 PSD 里的组名决定，工具不去猜。

日志区底下还有几个小按钮：`清空日志`、`打开图集目录`、`打开 Prefab 目录`、`复用对照图`、
`粘贴复核结论`、`清空复核结论`。

## 三个按钮

1. **① 生成资源与预制体** —— 解析 PSD、切图、搭层级、存预制体。不碰脚本。
   PSD 里有几个 `e_xxx_ui` 组就出几个预制体，日志里会逐个列出来。
2. **② 生成脚本** —— 把①刚生成的那批预制体逐个选中，调用工程原有的 `UIScriptGenerator`，
   生成 `XxxUIBase` / `XxxUI` 并回填字段。多个预制体就循环跑多遍。
   关掉窗口 / 重启 Unity 之后 ② 仍然可用：它会读 `last_build.json` 里记的预制体，
   不用为了出脚本再白跑一遍①。
3. **↩ 撤销上一次导出** —— 把①刚做出来的东西收回去，见下。

第 2 步必须手动点，因为生成的 base 类会覆盖同名文件。

### ② 失败时会说清楚原因

`UIScriptGenerator` 原来是一路 `return false`，调用方也直接 `return` ——
点完菜单什么反应都没有，只能猜是没选中、选错了、还是文件坏了。

现在每一处中止都会往 Console 打一条 `[UIScriptGenerator]` 开头的错误，带**具体路径和节点名**：

| 情况 | 报错内容 |
| --- | --- |
| 没选中任何东西 | 提示先在 Project 面板选中 `_ui` / `_obj` 预制体 |
| 选中的不是工程资源 | 说明「不在 Assets 目录里」，并提示别选场景实例 |
| 选中的不是 `.prefab` | 打印实际扩展名，提示可能选中了子节点或 `.cs` |
| 文件不存在 | 打印完整路径，提示先 Refresh |
| prefab 解析异常 | 带上完整路径和异常堆栈 |
| 后缀不认识 | 打印节点名、路径、实际后缀，并列出全部支持的后缀 |
| 节点缺组件 | 打印路径和「`e_xx_txt` 要求挂 TextMeshProUGUI，但没找到」 |
| 会生成重复类型名 | 打印冲突的两个节点 |

末尾还会补一条 `已中止：…没有生成任何脚本`，明确告诉你这次是失败而不是没反应。

> 节点缺组件这条以前是**静默产出坏 prefab**：`GetGlobalObjectIdSlow(null)` 不抛异常，
> 只会写出一个 `fileID: 0` 的空引用，预制体看着生成了、运行时字段全是空。现在直接拦下来报错。

### 撤销

每次①跑完会写一份清单 `Psd2UIWork/last_build.json`：这次新导了哪些图、
每个预制体是新建的还是覆盖的。点撤销就按清单回退：

- 这次新写进 `Assets` 的图 → 连 `.meta` 一起删掉
- 预制体（可能有好几个）：覆盖前就有 → 用备份盖回去；本来没有 → 删掉
- 只回退**最近一次**，回退完清单就删了，连点两次不会把更早的东西也删了

覆盖前的预制体备份放在 `Psd2UIWork/backup/`（**工程外**）。
老版本是往 `Assets` 里写 `xxx.prefab.bak_时间戳`，每份都多一个 `.meta`，几次下来目录就乱了 ——
现在不写了，①每次还会顺手把目录里遗留的旧 `.bak_` 清掉。

## PSD 命名规范

工具**完全靠名字认语义**，名字写错就等于没写。主干只有一条：

```
e_<模块名>_<功能名>_<后缀>
```

- `e_` 前缀 = 这个节点要进预制体、要被脚本序列化。没有 `e_` 的图层不产生节点（会被烘进邻居或丢弃）。
- `<模块名>` 一般就是输出目录那个模块（`setting` / `bag` / `shop` …），也是图片名的前缀。
- `<功能名>` 是这个节点干什么的（`bg` / `logout_btn` / `sound_slider` …）。
- `<后缀>` 决定挂什么组件，见下面的总表。

### 图层名首尾的空格：工具自动清掉

美术在 PS 里敲名字时，末尾很容易多留一个空格 —— `e_btn2_txt ` 和 `e_btn2_txt`
在**图层面板里长得一模一样**，肉眼根本看不出来。

多这一个空格，`e_` 前缀判断、后缀判断会全部失配，而报出来的错还完全指错方向：
要么「顶层组 `e_test_ui ` 没法推出 prefab 名」，要么「未命名图层 / 无前缀」，
人会盯着名字看半天也看不出哪里不对。

所以工具在读 PSD 之后、找根之前，会先把**所有图层名**（含组名）首尾的空白统一清掉
（普通空格、制表符、不间断空格 `\xa0` 都算），并打印一行：

```
  图层名首尾空白已清理：3 个
```

看到这行就说明有图层名不干净，已经被修正，不用管它继续跑就行。
清理是纯内存操作，**不会改动 PSD 文件本身**。

`UIScriptGenerator` 侧也做了兜底：判断后缀前对节点名做 `TrimEnd()`，
所以老 prefab 里残留的空格不会让生成器认不出 `_txt` / `_btn`。

### 界面组：`e_<模块名>_<功能名>_ui`

一个界面 = 一个组，组名写成 `e_模块名_功能名_ui`，工具按它出预制体：

| PSD 里的组名 | 生成的预制体 |
| --- | --- |
| `e_setting_main_ui` | `setting_main_ui.prefab` |
| `e_setting_bag_ui` | `setting_bag_ui.prefab` |
| `e_shop_detail_ui` | `shop_detail_ui.prefab` |

规则是机械的：**去掉 `e_` 就是预制体名**，不改大小写、不猜缩写、不拼模块名。

- 一个 PSD 里放几个这样的组，就出几个预制体。
- 位置：**优先只看顶层**；顶层一个都没有时才往深处找（界面被塞进文件夹的情况）。
- 顶层有多个组时，某个 `e_xxx_ui` **内部**的子 `e_xxx_ui` 不会被单独拎出来。
- 预制体名必须以 `_ui` / `_obj` 结尾（`UIScriptGenerator` 的硬性要求）；两个组映射到同一个
  预制体名会直接报错停下。

### 后缀总表

| 后缀 | 对应组件 | 要求 | 状态 |
| --- | --- | --- | --- |
| `_img` | `Image` | 像素层或组都可以；默认 `Type.Simple`，命中九宫格复用时才是 `Sliced` | ✅ 已实现 |
| `_btn` | `Image` + `UIClickEvent` | 同上，另挂点击事件 | ✅ 已实现 |
| `_txt` | `TextMeshProUGUI` + `FontText` tag | **必须是真文字层**，不能是栅格化的图 | ✅ 已实现 |
| `_text` | 老规范是 UGUI `Text` | 真文字层 | ⚠️ 目前也出 TMP，见「遗留未实现」 |
| `_go` | 空节点（只有 `RectTransform`） | 组或图层都行，不挂任何组件 | ✅ 已实现 |
| `_obj` | 外链子预制体（`UIObject`） | 组；子树整棵跳过，一张图都不导 | ✅ 已实现 |
| `_scroll` | `REScrollRectBase` | — | ❌ 未实现 |
| `_cell` | `BaseCell` | — | ❌ 未实现 |
| `_state` | `UIState` | — | ❌ 未实现 |
| `_uscroll` | `ScrollRect` | — | ❌ 未实现 |
| `_rtf` | `RectTransform` | — | ❌ 未实现（所有节点本来就有 RectTransform） |
| `_cimg` | `CircleImage` | — | ❌ 未实现 |
| `_effect` | `UIEffect` | — | ❌ 未实现 |
| `_slider` | `Slider` / `RESlider` | **不能直接写这个后缀**（扁平图层会报「后缀 `_slider` 还没实现」）；按三层 `_img` 摆，工具自己合成 | ⚠️ 靠合成 |
| `e_safe_go` | 刘海屏适配代码 | — | ❌ 未实现 |

`_slider` 的正确写法见下面「Slider」一节：三层 `_img` 平级摆好，工具合成一个 `Slider` 节点。

### 各后缀的具体要求

**`_img` / `_btn`**

- 扁平图层或组都行；写成组时，组里的内容会**烘成一张图**，不会拆成子节点。
  组里只要有一个 `e_` 节点就**不烘**了（否则会把特意摆的子节点一起压平），按普通组递归建树。
  烘的时候按 z 序叠加可见叶子层，`MULTIPLY` 之类照原样烘进去。
- 导出的 png **原图多大就切多大**（尺寸 = PSD 图层框），不裁透明边、不缩放，RGBA 原样保留。
  详见下面「图片导出：原框原尺寸、保留 alpha」。
- 默认 `Image.Type.Simple`。只有命中「九宫格复用」那一档时才是 `Sliced`（工具自己写
  `spriteBorder`，见「图片复用」）。要拉伸不出糊边，素材自己留够边距。

**`_txt` / `_text`**

- 必须是 **Photoshop 文字层**（`type`）。被栅格化成图片的 `_txt` 取不到文案，会退化成
  「空内容 + 默认字号颜色」，节点照出，日志里打 `[pixel-text]` —— 不会打断整次导出，
  但文案得回 Unity 补，或者回 PSD 修。
- 字号、颜色、对齐、字距、全大写、描边都从图层读；字体名只用来对字号，实际统一用工程默认 TMP 字体。
- `_txt` 会自动打 `FontText` 标签（工程切语言换字体靠这个 tag 找节点，漏了就不生效）。
  工程里没有这个 Tag 时日志会提示，节点照常生成。

**`_go`**

- 纯占位/分组，只留 `RectTransform`，不挂 `CanvasGroup`（和现有 prefab 一致）。
- 想默认收起的弹层/下拉：**不要靠关眼睛**（关了就整棵跳过、根本不出节点）。
  正常导出后在 Unity 里把该节点 `SetActive(false)`，或让代码在 `Awake` 里收。

### `_obj`：外链子预制体

`e_xxx_obj` 是「这里放一个现成的子预制体」，工具**不处理它的子树**：

- 子树整棵跳过，一张图都不导（PSD 里那块可以随便画，只是占位）
- 去 `Assets/GameRes/prefabs/ui/` 下按文件名找 `e_xxx_obj.prefab`，找不到再按工程惯例找 `xxx_obj.prefab`
- 找到就实例化成**嵌套预制体**挂上来，根节点改名成 `e_xxx_obj`（和工程里 `e_bottom_pages_obj` 那些一致），
  位置尺寸按 PSD 的矩形摆
- 找不到就在 Console 里 `LogError`，窗口上标红，并留一个同名空节点占位 —— 别的节点照常生成

因为节点名是 `e_` 开头 + `_obj` 结尾，`UIScriptGenerator` 会照常给它生成 `UIObject` 和对应子类。

### Slider

PSD 里保持三层平级即可，工具自己合成：

```
e_sound_slider_img            ← 滑轨
e_sound_slider_progress_img   ← 填充
e_sound_slider2_img           ← 滑块
```

合成后的节点叫 `sound_slider`（去掉 `e_` 前缀），与工程里现有滑条命名一致。
滑块形态有两种：

- **Unity Slider（默认）**：能拖，`fillRect` / `handleRect` 按 Unity 标准驱动。
- **RESlider**：只显示，但 `UIScriptGenerator` 认这个类型（`_slider` → RESlider）。
  用这个时节点保留 `e_` 前缀，才会被脚本生成器收成字段。

硬性要求：

- 三层必须是**同一个父级下的扁平图层**，不能包在组里。
- 名字必须严格是 `<base>_slider_img` / `<base>_slider_progress_img` / `<base>_slider2_img`
  （滑块那层是 `slider2`，因为同父不能重名）。
- 缺任何一层 → 日志打 `slider-incomplete`，这一组不当滑条，退化成三个普通 `_img`。
- 初始值按滑块图层中心在滑轨里的位置算，所以**滑块在 PSD 里摆哪儿，prefab 里就在哪儿**。

### 遗留未实现

下面这些后缀**现在没有对应实现**，写在 PSD 里不会报错、但也不会得到组件：

| 后缀 | 期望组件 |
| --- | --- |
| `_scroll` | `REScrollRectBase` |
| `_cell` | `BaseCell` |
| `_state` | `UIState` |
| `_uscroll` | `ScrollRect` |
| `_rtf` | `RectTransform`（所有节点本来就有，语义上无差别） |
| `_cimg` | `CircleImage` |
| `_effect` | `UIEffect` |
| `e_safe_go` | 刘海屏适配 |

行为要分清，不然会以为「没报错就是支持了」：

- 写成**组**（如 `e_list_scroll` 是个组）→ 当成普通空组，只留 `RectTransform`，不挂组件、不报错。
- 写成**扁平图层**（如 `e_mask_cimg` 是像素层）→ 直接报
  「后缀 `_cimg` 还没实现」并中止整次导出（不会静默出一个没组件的节点）。

另外两处与老规范不一致，也算遗留：

- **`_text` 出的是 TMP，不是 UGUI `Text`**。老规范 `_txt` = TMP、`_text` = Text；
  现在两者都走 TMP（TMP 更清晰、也和工程里 19 个文字节点一致）。真要 legacy `Text` 得另加分支。
- **列表 / 滚动 / cell 整块不做**。PSD 里按静态节点出，动态列表要在 Unity 里手接。

### 隐藏节点

PSD 里小眼睛关掉的图层/组，工具**完全不管**：整棵子树跳过。

具体跳过的四件事：

| 项目 | 隐藏节点的处理 |
| --- | --- |
| 切图 | 不导，`Assets/GameRes/ui/img/` 下不会多出 png |
| 建节点 | 不进 prefab，父级也不留占位 |
| 命名校验 | 不查后缀。隐藏组里写错后缀、甚至写了未实现的 `_scroll`，都不会报错 |
| 图片复用 | 不参与比对，也不会去 `Assets/GameRes/ui/**` 里找同款 |

为什么要整棵跳而不是只跳一层：隐藏组里面的子层 `visible` 可能还是 `True`，
只跳一层会把里面的东西照常导出来，等于白跳。

跑完日志里会有一行汇总，`ir.json` 的 `hiddenNodes` 里也有明细：

```
[隐藏] 跳过 2 个节点（共 14 层，不导图也不校验）：e_bg_img、e_all_btns_go
```

`layers` 数的是「这一层 + 下面所有子层」，方便确认没漏掉大块内容。

**例外**：如果整个 `e_xxx_ui` 根组本身是隐藏的，会直接中止并报

```
要出的组现在是隐藏的（['e_setting_main_ui']）。PS 里把那个组的小眼睛打开再跑
```

—— 这种情况按「跳过」处理的话，结果是一个 prefab 都不出，静默成功比报错更难查。

> 顺带一个副作用：不能再靠关眼睛表达「prefab 里默认不激活」。
> 默认收起的弹层，导出后在 Unity 里 `SetActive(false)`，或者代码里收。

### 同父重名：工具自动加字母

`UIScriptGenerator` 遇同父重名会 `LogError` 中止，所以工具在**建树之前**就先把重名改掉，
不用回 PS 手动改。

规则：**整批都加字母**，不是只改后几个 —— 重名时没有哪一个是「正统」的。

```
e_item44_obj  ×3   →   e_item44a_obj / e_item44b_obj / e_item44c_obj
e_power_bg_img ×2  →   e_power_bga_img / e_power_bgb_img
```

字母插在**后缀前面**（`e_item44` + `a` + `_obj`），别写成 `e_item44_obja`。
超过 26 个继续 `aa / ab / …`。

三条边界：

| 情况 | 行为 |
| --- | --- |
| 改出来的名字已经被占用（已有 `e_xa_img`） | 自动往后顺延 → `e_xb_img` / `e_xc_img` |
| 隐藏层同名 | **不参与改名**（它整棵不进 prefab），但它的名字仍占位，新名不会撞上去 |
| `_obj` 外链节点被改名 | 改名只影响节点名，找预制体仍用**原名**（三个同名 `_obj` 通常就是同一个子 prefab 的三个实例） |

跑完日志会逐条列出，`ir.json` 的 `renamedNodes` 里也有：

```
[重名] e_monster_info_ui/e_reward_go：e_reward_cell_obj → e_reward_cella_obj
[重名] e_monster_info_ui/e_reward_go：e_reward_cell_obj → e_reward_cellb_obj
[重名] e_monster_info_ui/e_reward_go：e_reward_cell_obj → e_reward_cellc_obj
```

### 不合法的节点：一次全列，不是报一条停一条

以前遇到第一个命名不对的层就 `SystemExit`，一个 PSD 里有 5 处就得「改一个 → 跑一遍」重复 5 次。
现在会把**整份 PSD 遍历完**，把所有不合法的节点一次性列出来，然后才中止（这次不产出 prefab）：

```
发现 5 个不合法的节点（全部列出，不是只报第一条）：
  1. [no-prefix] blue-btn
     所在组: e_test_ui
     图层名不是 e_ 开头，判断不出语义。...
  2. [unsupported] e_list_scroll
     所在组: e_test_ui
     后缀 `_scroll` 还没实现。...
  3. [bad-suffix] e_weird_zzz
     所在组: e_test_ui
     后缀 `_zzz` 不在规范里（可用：_btn / _go / _img / _obj / _text / _txt）
  4. [unnamed] Shape 12
     所在组: e_test3_ui
     这是 Photoshop 的默认图层名，等于没起名。...
  5. [unnamed] Ellipse 4
     所在组: e_test3_ui
     ...
```

四种问题分开报，因为要改的地方不一样：

| 类型 | 什么意思 | 怎么改 |
| --- | --- | --- |
| `unnamed` | PS 默认名（`矩形 9` / `Shape 12` / `1 拷贝 29` / `图层 3`） | 在 PS 里按规范重命名，或合进同组的 `_img` / `_btn` |
| `no-prefix` | 起了名但没加 `e_` 前缀 | 要脚本序列化就加 `e_`；纯装饰就去掉前缀/整层合掉 |
| `unsupported` | 后缀合法但本版还没实现（`_scroll` / `_cell` / `_state` / `_slider`…） | 换成已支持的后缀，或写成组 |
| `bad-suffix` | 后缀不在规范里（拼错了） | 按提示里给的可用后缀改 |

两个「不算问题」的例外：

- 无名层**烘得掉**就不报 —— 同组里有 `_img` / `_btn` 时，无名装饰层会自动烘进去。
- 隐藏层不查（见上一节）。

> 这一条比「静默跳过」严格：`1 拷贝 29` 这种盖满画布的设计底图会被 `is_dropped` 当成底图丢掉，不报；
> 但一个 20×20 的 `Shape 12` 烘不掉又没名字，就会报出来。宁可多报一句，也别让导出的 prefab 悄悄少一层。

### 其它硬性要求

- **PSD 里关掉的眼睛 = 这个节点不存在**。隐藏的图层/组**整棵子树跳过**：不导图、不建节点、
  不校验后缀、不做图片复用。PS 里关眼睛通常是废稿、备用状态、旧版本，按它报错或切图都是白费。
  详见下面「隐藏节点」。
- 混合模式（`MULTIPLY` 等）在切图时按原样烘焙，不会变成 UGUI 的混合。

## 图片导出：原框原尺寸、保留 alpha

导出的 PNG **就是 PSD 里那张图层的框**，不裁透明边、不缩放、不转 RGB：

- 尺寸 = `layer.bbox` 的宽高。比如滑条手柄在 PSD 里是 `21×49`、内容只占中间 `12×40`，
  导出来还是 `21×49`，透明边留着 —— RectTransform 的尺寸和像素才对得上，Unity 里不会被拉伸。
- 始终 RGBA 落盘，alpha 原样保留（工具里裁透明边的逻辑只用于「是不是同一张图」的比对，
  跟落盘无关）。
- 同一次执行里的「同批重复」要求**逐字节一致**（含尺寸和透明边）才合并成一张；
  尺寸不同的两张图不会被当成同一张。

Unity 导入时（工具自动设置）：`Texture Type = Sprite`、`Single`、`Alpha Is Transparency`、
关 Mipmap、`Wrap = Clamp`、`Filter = Bilinear`、`Max Size = 4096`、
**`Mesh Type = Full Rect`**（默认的 Tight 会把透明边从网格里收掉，且 Sliced/Tiled 必须 FullRect）。

复用到的老图（工程里本来就有的、之前生成的）不用手工改：生成时会顺手把它的 Mesh Type
也刷成 Full Rect，同一张图一次构建只处理一次。

如果日志里出现：

```text
[png] 全透明 e_xxx_img：图层栅格是空的（形状/矢量图层可能没栅格化），需要在 PS 里栅格化后重导
```

说明那一层在 PSD 里只存了矢量数据、没有像素（psd-tools 不栅格化矢量形状），导出来是一张空白图。
在 PS 里对该图层「栅格化图层」后重导即可。

### 图层不透明度：落到 alpha 上

PS 图层面板上的**「不透明度」**（不是填充）会被乘进 alpha，导出的图和 PS 里看到的一致。

美术常拿「实心深色 + 20% 不透明度」做锁定蒙层。如果不乘这个值，导出来就是一张**几乎不透明的深色块**，
Unity 里比设计稿深得多，看起来像"颜色不对"，但其实 RGB 一个数都没差。

实测例子（`e_attri_bg_lock_img`，opacity = 51 → 20%）：

| | RGB | alpha 均值 |
| --- | --- | --- |
| PSD 图层原始像素 | `20, 20, 33` | 244.5 |
| PS 里看到的（× 20%） | `20, 20, 33` | **48.9** |
| 修复前导出的 PNG | `20, 20, 33` | 244.5 ❌ |
| 现在导出的 PNG | `20, 20, 33` | **48.9** ✅ |

> 注意：这一条**只影响单独出图的图层**。多图层烘焙（`_img` / `_btn` 组、底图烘焙、Slider）
> 早就在乘了，现在是两条路径统一。
>
> 被禁用的图层效果（描边/投影/颜色叠加）**不会**被应用，导出的是图层原始像素。
> 需要效果的话在 PS 里「栅格化图层样式」再导。

## 图片复用

切完图会扫 `Assets/GameRes/ui/**` 和 `Assets/GameRes/bgs/**` 下的所有 png，按下面几档依次判定（越靠前越可信）：

> **扫描范围（两个目录）**
>
> | 目录 | client11 | client12 |
> | --- | --- | --- |
> | `Assets/GameRes/ui` | 1497 张 | 884 张 |
> | `Assets/GameRes/bgs` | 91 张 | 16 张 |
>
> `bgs` 也进池子的原因：界面的底图常常就是 `bgs` 里那张（`bgs_equip` / `common_baseboard` 之类），
> 扫进来能直接复用、少导一份大图。
>
> 目录不存在会自动跳过，不报错。bgs 里的图尺寸都很大（1444×2558、2888×2555），
> 尺寸预筛会挡住它们和小图标乱配；真命中的就是尺寸也对得上的底图。

| 层 | 判据 | 处理 |
| --- | --- | --- |
| 0. 同批 | 本次执行里已经有内容完全相同的图（同一个 PSD 内重复） | 直接指向先导出的那一张，不重复导出 |
| 1. 精确 | 裁掉透明边后 RGBA 逐字节一致（sha256） | 直接复用，不问人 |
| 1a. 纯色 | 整张图每个像素都是同一个 RGBA 值，且池子里有同色的纯色图 | 直接复用（拉伸不改变任何像素），日志里打 `[纯色]` |
| 1b. 九宫格 | 宽度基本一致（±2px）、上下边逐像素一致，只有中间纯色段长度不同 | 直接复用 + 写 `spriteBorder` + `Image.Type.Sliced`，日志里打 `[九宫格]` |
| 2. 高置信 | 12×12 归一化后：灰度差 ≤ 0.012 **且** 色差 ≤ 0.03 **且** 中位色差 ≤ 10 **且** dHash ≤ 5 | 直接复用，日志里打 `[高置信]` |
| 3. 归一化 | 灰度差 ≤ 0.045 **且** dHash ≤ 6 | **不自动复用**，进候选清单 |
| 3b. 同款不同渲染 | 灰度差 ≤ 0.12 **且** 中位色差 ≤ 30 **且** dHash ≤ 7 | 直接复用，日志里打 `[同款]` |
| 4. 复核 | 人 / AI 看对照图拍板 | 结论写 `reuse_map.json`，下次生效 |

第 0 层解决的是「一个 PSD 里三个按钮共用同一张底图」这种：以前会导出 3 个内容一样的 png，
现在只留一份，其余记 `alias` 指过去（`ir.json` 里的 `alias` 字段，C# 侧递归解析）。

### 第 1a 层：纯色复用

整张图**每个像素都是同一个 RGBA 值**（最典型的就是各种浓度的黑/白蒙版，
比如 `RGBA(0,0,0,179)` = 70% 黑）。这种图拉伸到任何尺寸都还是它自己，
所以尺寸差多少都无所谓 —— 100×100 的 `common_black_70.png` 可以直接顶替
1444×2558 的 `test1_black_img.png`，视觉上**逐像素恒等**，不用导那张 20KB 的新图。

它必须单独一档，因为现有几档全都够不着：

| 档位 | 为什么够不着 |
| --- | --- |
| 精确 | canon 按字节算，尺寸不同必然不同 |
| 九宫格 | 要求宽度基本一致，这里宽度差 13 倍 |
| 归一化 / 高置信 / 同款 | `FLAT_STD` 闸门把纯色图当「没结构」直接跳过 |

判定口径（这几条都是硬要求，别放宽）：

- 按**整张原图**算，不裁透明边 —— 否则「中间一块纯色 + 四周透明」会被误认成纯色，
  那种图拉伸后透明边会被拉成一片颜色，是错的；
- 颜色必须**逐通道完全相等**，不给容差 —— 差 1 就是另一种蒙版浓度，看得出来；
- 全透明（alpha = 0）不算「一个颜色」，不参与。

候选里优先挑**面积最小**的：反正拉伸不变色，底板越小越省显存和包体。

> ⚠️ 这一档**排在精确档之后**。精确档命中的是同模块里字节一致的图，
> 「复用自己」比跨模块复用 `common` 更好（少一个跨目录依赖）；
> 纯色档挑的是面积最小的候选，放到精确档前面会把它顶掉、凭空多出跨目录依赖。

### 第 1b 层：九宫格复用

同一个弹窗底板，美术出了两个高度 —— 上下两条边（花纹边 / 底边）逐像素一致，
只有中间那块纯色面板长度不同。复用短的那张、把中间拉长就行，
不用为每个高度各导一张大图。

实测案例：`e_bottom_img`（897×1337）→ `power_bg_img.png`（897×728），
上下边 130 / 46 px 不拉伸，只拉中间。

判定方式是**合成出来再逐像素比**：按检测到的上下边把候选的中间段拉成目标高度，
再和目标图比，对不上的像素超过 0.5% 就放弃。这一步是最强的闸门 ——
上下边只要有一处图案对不上，合成图立刻露馅。

宽度必须基本一致（±2px），因为这一档**横向不拉伸**。

Unity 侧会做三件事：

1. 给复用的那张图写 `TextureImporter.spriteBorder`（顺序 `left, bottom, right, top`）；
2. 把它刷成 `SpriteMeshType.FullRect`（Sliced 必须配 FullRect）；
3. 节点上用 `Image.Type.Sliced`，并把 `pixelsPerUnitMultiplier` 设成
   `canvas.referencePixelsPerUnit / sprite.pixelsPerUnit`（两边默认都是 100，即 1）。

> ⚠️ 那个 multiplier 别写成 `1 / sprite.pixelsPerUnit`。UGUI 的算法是
> `multipliedPixelsPerUnit = (sprite.pixelsPerUnit / canvas.referencePixelsPerUnit) × multiplier`，
> 漏掉 canvas 那一项会得到 0.01，130px 的上下边会被放大成 13000 个单位，整张图直接拉不开。

**注意副作用**：这张图被写入了 `spriteBorder`，别的界面若也用它，
请确认没有在用 `Tiled`（Tiled 也读 border，行为会变）。

第 2 层为什么必须带颜色：只比灰度会被**配色变体**骗。实测 `setting_notice_btn` 对
`common_btn_1`（该复用）灰度差 0.0030，对 `common_btn_3`（不该复用，青色版）灰度差 0.0305
—— 灰度根本分不开；但色差是 0.0026 对 0.4130，一眼就分开了。所以高置信要求「形状像 **且**
颜色像」，配色不同的仍只进候选。

第 3 层**尺寸不同也认**。`200×100` 和 `100×40` 的长宽比、面积都不一样，
但只要拉伸到同一尺寸后长得一样，就算同一张：

```
面积比        0.08 ~ 12 倍     （不同分辨率、不同导出尺寸都放进来）
长宽比比值    ≤ 2.5 倍         （只挡横竖颠倒 / 极端细长）
```

尺寸和比例只在预筛用，真正判相似靠 12×12 归一化网格，所以 2.0 和 2.5 的长宽比照样能对上。

第 3b 层是「同款不同渲染」：**同一张图标**，工程里那张带投影/黑描边、或者是高清原图，
PSD 里这个是缩小后的平涂版。这种灰度差会被投影和描边拉到 0.1 上下、dHash 也飘到 7~10，
按第 3 层的严格阈值永远进不了候选，但视觉上确实是同一张。

判据是「形状差不太多 **且** 主色几乎一样 **且** dHash（结构哈希）也基本一致」：

- 换色变体（蓝按钮 / 黄按钮）靠主色挡住 —— 实测主色差 120+，远大于 30；
- 不同图（绿宝石 / 红肉块）也挡得住 —— 主色差 100+。

`色块网格差（cd）` **不参与闸门**，只用来排序。这是第二版踩坑的结果：加了 `cd ≤ 0.105`
之后，`e_item2_img`（一叠肉片）被判成 `power_item3_img`（单只火腿）—— 它的 cd 只有 0.088，
比真同款的 0.100 **还小**，这个指标只会帮倒忙。

真正能分开的是 **dHash**。把真阳和全部误判摆一起，7 个样本只有 dHash 全分对：

```
样本                        nd     cd      h    md
e_item1_img → item_2       0.102  0.100    7   15.3   ← 真同款
e_quality3  → cq_3         0.015  0.017    0    0.7   ← 真同款
e_quality4  → cq_4         0.014  0.016    1    1.0   ← 真同款
e_item2     → power_item3  0.087  0.088    8    0.7   ← 误判（一叠肉 vs 单只火腿）
e_shop      → abyss_area   0.078  0.111   15    6.3   ← 误判
e_btn_blue  → common_btn   0.085  0.120    8   20.0   ← 误判
e_sold_out  → skill_6201   0.114  0.112   15   26.0   ← 误判
```

**dHash ≤ 7 是硬闸门，别随手放宽**：真同款最高就是 7，误判最低就是 8，中间没有余量。
语义上也讲得通 —— dHash 是**结构**哈希，同一张图换渲染（投影/描边/分辨率）不会改变结构，
结构差到 8 位以上就是另一张图了；而 md 和 cd 都会被「都是圆团 + 同色系」骗过去。

代价是召回偏紧（只覆盖 h ≤ 7）：漏了宁可进候选让人看一眼，也别自动换成错的图。

**注意副作用**：工程里那张比 PSD 图层大时（比如 180×180 对 70×66），复用到节点上会被**拉伸**，
而且它自带的投影/描边会一起进画面。不想要就在 `reuse_map.json` 里给那个节点写 `false`，
下次跑就会重新导一张。

两条排除规则：

- **近似纯色不做判定**。灰度网格标准差 < 0.02 的图（纯色底、纯白块）拉伸后谁跟谁都一样，
  判了也是猜。这类图只在像素完全一致时才复用，否则重新导一张（本身也没几 KB）。
  > 例外是**完全**纯色（整张一个 RGBA 值）—— 那不是「看起来像」，是数学恒等，
  > 走第 0b 层直接复用。「近似」纯色（带渐变/噪点）仍然不判。
- 第 3 层故意不自动生效：自动吃会错杀，判定权交出去，工具只负责把候选排好给人看。
  真要全自动就加 `--auto-near`。

> 目标模块目录里已经有上一轮导出的同名图时，会先命中第 1 层（复用自己）。
> 这比跨模块复用 `common` 更好 —— 少一个跨目录依赖。想看对 `common` 的判定，
> 得先把该模块目录里的旧图挪走再跑。

命中时日志里会写「复用已有 N」。目标目录已有同名但内容不同的文件时，**不会覆盖**，
另存成 `xxx_2.png` 并在日志里提示。

### 候选图怎么判

跑完①之后，`Psd2UIWork/` 里会有：

```
reuse_candidates.png    对照图：左边新切图，右边 A/B/C 是工程里已有的近似图
reuse_report.json       同一份数据的机器可读版（含每个候选的路径、hamming、ndiff、cdiff、meddiff）
ai_review_prompt.md     可以直接粘给大模型的复核说明 + 待判清单表格
```

窗口底部点 **复用对照图** 打开。

判完把结论写成 JSON 交给工具，两种方式：

- **窗口里点「粘贴复核结论」** —— 复制 AI 回的 JSON，点一下按钮，落到 `reuse_map.json`。
- 手动写 `Psd2UIWork/reuse_map.json`，格式：

```json
{
  "e_bg_img": "Assets/GameRes/ui/img/setting/setting_bg.png",
  "e_head_img": false
}
```

值是工程内路径 = 复用这张；`false` = 这张不要复用、按新图导。
键名就是 PSD 里的节点名。写完再点①即生效，同一张图以后不会再问。

**一个 PSD 出多个 prefab 时，键名要带 prefab 前缀**，写成 `<prefab名>/<节点名>`：

```json
{
  "setting_main_ui/e_bg_img": "Assets/GameRes/ui/img/setting/setting_bg.png",
  "setting_bag_ui/e_bg_img": false
}
```

原因很直接：两个组里都可能有 `e_bg_img`，只按节点名做键，一条结论会被同时套到两张
内容不同的图上。工具在 `reuse_report.json`、对照图、`reuseMapSkeleton` 里给出的都是
带前缀的键，照着填就行。单 prefab 的 PSD 仍然是不带前缀的纯节点名，老 `reuse_map.json`
不用改。

### 全自动（可选）

窗口「高级」里勾上 **生成后自动让 AI 判候选图**，填 OpenAI 兼容的接口地址、模型、Key，
工具就会在切完图后直接把候选对发给视觉模型判，结论同样落到 `reuse_map.json`。
接口需要支持 `image_url`（base64 data URI）。不填就纯走人工回路，功能不受影响。

> Unity 里没有官方途径调 WorkBuddy 本体，所以这里用的是通用视觉模型接口。
> Key 存在本机 EditorPrefs 里，不外传。

## 覆盖保护

目标预制体已存在时，不勾「覆盖已有预制体」会直接报错停下。
勾了会先把原文件复制到 **`Psd2UIWork/backup/`（工程外）** 再写 —— 不再往 `Assets` 里丢
`.bak_时间戳`（那样每份还会多一个 `.meta`，几次就把目录撑乱）。①每次还会顺手清掉目录里
遗留的旧 `.bak_`。

## Python 解释器怎么选

工具是「Unity 编辑器脚本 + 一个 python 脚本」，两边都要在。哪些进 git：

| 东西 | 在哪 | 进 git 吗 |
| --- | --- | --- |
| `build_ir.py` | `Tools/Psd2UI/` | **进**，跟着仓库走 |
| `requirements.txt` | `Tools/Psd2UI/` | **进** |
| Editor 脚本 | `Assets/Editor/Psd2UI/` | **进** |
| python 解释器路径 | 窗口「高级 → Python」，存本机 EditorPrefs | **不进**（每人自己的） |
| 中间产物 `Psd2UIWork/` | 工程根 | **不进**（`.gitignore` 已忽略） |

窗口里「Python」那一栏填的是**本机解释器路径**，只影响这台机器。默认值由工具自己探测：

```
环境变量 PSD2UI_PYTHON
  → 工程内 Tools/Psd2UI/.venv（推荐，自动认）
  → PATH 里的 python3 / python
  → /usr/bin/python3、/usr/local/bin、/opt/homebrew
```

换机器打开会自动重找，上次记住的路径失效了也会重探。点「检测」会告诉你缺哪个包、该敲哪条命令。

> 别把某个人的 venv 绝对路径写死进代码 —— 仓库是多人共用的，别人机器上没那个目录。

## 命令行（可选，验证用）

**预制体名不在命令行里传** —— 一个 PSD 出几个 `e_xxx_ui` 就出几个预制体，名字从组名来。

```bash
# 完整链路：解析 PSD → 切图 → 搭预制体（等价于点「①」，会真的调 python）
Unity -batchmode -quit -projectPath <工程> \
  -executeMethod Psd2UI.Psd2UIBatch.SelfTest \
  -psd2ui-selftest <psd> <图集目录> <prefab目录> <模块> [force]

# 只重建预制体：吃已经存在的 Psd2UIWork/ir.json，不重新解析 PSD
Unity -batchmode -quit -projectPath <工程> \
  -executeMethod Psd2UI.Psd2UIBatch.Build \
  -psd2ui - <图集目录> <prefab目录> <模块> [force] [reslider]

# 生成脚本（一条命令一个预制体；多个预制体就多跑几次）
Unity -batchmode -quit -projectPath <工程> \
  -executeMethod Psd2UI.Psd2UIBatch.GenScripts \
  -psd2ui-gen <prefab 资产路径>

# 撤销上一次导出（无参数，读 Psd2UIWork/last_build.json）
Unity -batchmode -quit -projectPath <工程> \
  -executeMethod Psd2UI.Psd2UIBatch.Undo

# 渲染预制体成 PNG 看效果
Unity -batchmode -quit -projectPath <工程> \
  -executeMethod Psd2UI.Psd2UIPreview.Render \
  -psd2ui-preview <prefab 资产路径> <输出 png 绝对路径> [宽] [高]
```

两个容易踩的点：

- `-psd2ui` 的第一个参数是**占位**，`Build` 根本不读它（它吃的是 `ir.json`），填 `-` 即可，
  但位置不能省 —— 代码是按位置取第 2~4 个参数的。
- `reslider` 是**开关**：带上就用 `RESlider`（只显示），不带就用 Unity `Slider`（能拖）。
- 工程放在 `~/Documents` 下时，命令行跑 Unity 会被 macOS 隐私限制挡住（见「安装踩坑」），
  这种情况直接用窗口。

## 文件

```
Tools/Psd2UI/build_ir.py                  解析 PSD → ir.json + 切图 + 复用候选
Tools/Psd2UI/requirements.txt             python 依赖（psd-tools / numpy / Pillow）
Assets/Editor/Psd2UI/Psd2UIBuilder.cs     读 ir.json 搭预制体
Assets/Editor/Psd2UI/Psd2UIWindow.cs      工具窗口
Assets/Editor/Psd2UI/Psd2UIUndo.cs        撤销上一次导出
Assets/Editor/Psd2UI/Psd2UIPython.cs      调 python（窗口和批处理共用）
Assets/Editor/Psd2UI/Psd2UIBatch.cs       命令行入口 + 自检
Assets/Editor/Psd2UI/Psd2UIPreview.cs     渲染预览
Psd2UIWork/                               中间产物（ir.json / png / 复核产物），可以随时删
Psd2UIWork/hash_cache.json                图片指纹缓存，删了下次要重新解一遍（约 2 分钟）
Psd2UIWork/backup/                        覆盖前的预制体备份（撤销用）
```

### 单独跑 python

```bash
python3 Tools/Psd2UI/build_ir.py \
  --psd <psd> --project <工程根> --module setting \
  --work <工程根>/Psd2UIWork --png-subdir Assets/GameRes/ui/img/setting \
  [--no-reuse] [--hamming 6] [--ndiff 0.045] [--auto-near] \
  [--ai-base-url https://xxx/v1 --ai-key sk-xxx --ai-model <模型>]
```

`--auto-near` 会让第 2 层也自动复用（默认只出候选）。
`--no-reuse` 全部重新导出，只用于排查。
`--png-subdir` 是图片最终落地的工程内目录（默认 `Assets/GameRes/ui/img/<模块>`）；
填绝对路径也行，用来在不污染工程的前提下试跑。
`--name` 现在基本用不上：prefab 名由 PSD 里的组名决定，只有在顶层组没按 `_ui` / `_obj`
规范命名时才会拿它当兜底。

### 图片落地命名

| 情况 | 文件名 |
| --- | --- |
| 一个 PSD 一个 prefab | `<模块>_<节点名去 e_>.png`，如 `setting2_bg_img.png` |
| 一个 PSD 多个 prefab | `<模块>_<prefab 短名>_<节点名去 e_>.png`，如 `setting_detail_bg_img.png` |

多 prefab 必须多一段，否则两个组里的 `e_bg_img` 会撞名，撞了只能靠 `_2` / `_3` 兜，
而那个后缀每次跑还可能不一样。短名 = prefab 名去掉 `_ui` / `_obj`，再去掉重复的模块前缀。

## 已知限制

- 列表 / 滚动 / cell 不处理，PSD 里按静态节点出（详见「遗留未实现」）。
- 混合模式（MULTIPLY 等）靠烘焙解决，不还原成 UGUI 混合。
- 九宫格只在「命中九宫格复用」时自动做（工具自己写 `spriteBorder` + `Sliced`）；
  手动指定 border 的能力没有 —— 要自己切九宫格得回 Unity 设。
- 字体统一用 `Assets/GameRes/fonts/tmp/default/default.asset`，PSD 里的字体名只用来对字号/描边。
- 文字如果 PSD 里是栅格化的（`pixel` 而不是 `type`），会出成一个**空文案的 TMP 节点**
  （`[pixel-text]` 提示），不会变成一张图 —— 文案要回 Unity 补，或者把稿子里的文字留成文字层。
- 图片复用只判「视觉上是不是同一张」，不判语义：两个不同用途但画得一模一样的图标，
  会被判成可复用（这通常是对的，省资源）。
- **根节点不挂 `Animator`**。以前会给每个 prefab 根节点挂同一个公共 Controller（`setting_ui` 那个），
  结果是所有界面都带着别人的状态机。现在不挂了 —— 需要开场动画的界面，自己在 Unity 里加。
- 隐藏节点整棵跳过，所以**不能用眼睛表达「prefab 里默认不激活」**；要默认收起请导出后在 Unity 里
  `SetActive(false)`，或代码里收。
