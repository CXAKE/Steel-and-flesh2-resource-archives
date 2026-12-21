<div align="center">
  <img src="docs/banner.svg" alt="钢铁之躯2 2.3.0 资源与代码分析档案" width="100%">
</div>

<h1 align="center">钢铁之躯2 2.3.0 · 资源与代码分析档案</h1>

<p align="center">
  《Steel And Flesh 2: New Lands》Android 2.3.0<br>
  资源导出包 · IL2CPP 元数据 · 类/方法索引 · 反汇编小工具
</p>

<p align="center">
  <img src="https://img.shields.io/badge/Unity-6000.3.20f1-222c37?style=flat-square&logo=unity&logoColor=white" alt="Unity">
  <img src="https://img.shields.io/badge/IL2CPP-metadata%20v39-5b6ee1?style=flat-square" alt="IL2CPP metadata v39">
  <img src="https://img.shields.io/badge/Android-arm64--v8a-3DDC84?style=flat-square&logo=android&logoColor=white" alt="Android arm64-v8a">
  <img src="https://img.shields.io/badge/包名-com.VS.SteelAndFlesh2-8b5cf6?style=flat-square" alt="package">
  <img src="https://img.shields.io/badge/文件-8%2C839-0ea5e9?style=flat-square" alt="files">
  <img src="https://img.shields.io/badge/体积-约%201.25%20GiB-f59e0b?style=flat-square" alt="size">
</p>

<p align="center">
  <a href="#-内容速览">内容速览</a> ·
  <a href="#-仓库结构">仓库结构</a> ·
  <a href="#-资源包">资源包</a> ·
  <a href="#-代码分析">代码分析</a> ·
  <a href="#-快速开始">快速开始</a> ·
  <a href="#-检查结果">检查结果</a> ·
  <a href="#-说明与版权">说明与版权</a>
</p>

---

## 📌 这是什么

这是一个整理好的 **《钢铁之躯2》2.3.0 Android 版资源与逆向分析档案**，包含：

- 🖼️ 从 APK 导出的 **图片 / 音频 / 视频 / 字体 / 文本** 资源
- 🗂️ 贴图、精灵图、音频、字体等 **12 份 TSV 索引**
- 🔍 IL2CPP **类声明、字段偏移、方法签名、RVA** 与 938 个游戏类的分类整理
- 🛠️ 一个可按“类名 + 方法名”或 RVA 反汇编的 Python 小工具
- 📄 已确认的架构、联机、存档、战斗、经济与广告内购逻辑说明

> **注意**：这是 IL2CPP 逆向结果，**不是可编译的 C# 源码**。`dump.cs` 里方法体为空，真正的逻辑是 `libil2cpp.so` 中的 ARM64 机器码。

---

## ✨ 内容速览

| 模块 | 文件数 | 大小 | 亮点 |
|---|---:|---:|---|
| 🌄 `resources/` | 8,730 | 约 1.04 GiB | 6,889 PNG、880 OGG + 880 FSB5、3 MP4、20 字体、12 清单 |
| 🧠 `code-analysis/` | 103 | 约 215.5 MiB | 1,734 个类型、938 个游戏类、1,051 个关键方法 RVA 索引 |
| 📚 `docs/` | 2 | 少量 | 资源说明、README 横幅 |
| **总计** | **8,839** | **约 1.25 GiB** | 已按 GitHub 仓库结构整理（含根目录文件） |

<details>
<summary><b>📦 资源包内容明细（点击展开）</b></summary>

| 目录 | 文件数 | 大小 | 内容 |
|---|---:|---:|---|
| `resources/图片/` | 6,919 | 922.0 MiB | 贴图 4,000 PNG、精灵图 2,623 PNG、APK res 296 张 |
| `resources/音频/` | 1,760 | 92.8 MiB | 音乐 17、语音/音效 682 组、语音候选 181 组（OGG + FSB5） |
| `resources/视频/` | 3 | 10.2 MiB | `V_Ads_*` 广告视频 MP4 |
| `resources/字体/` | 20 | 1.8 MiB | 19 TTF + 1 OTF |
| `resources/清单/` | 12 | 1.8 MiB | TSV 索引（贴图、精灵图、音频、字体、脚本类等） |
| `resources/其他/` | 9 | 34.2 MiB | 配置、`global-metadata.dat`、嵌入式 SDK 原始包 |
| `resources/文本/` | 6 | < 0.1 MiB | JSON / TXT TextAsset |

</details>

<details>
<summary><b>🧠 代码分析内容明细（点击展开）</b></summary>

| 文件 / 目录 | 大小 | 说明 |
|---|---:|---|
| `code-analysis/原始输出/dump.cs` | 21.4 MiB | 全量类/结构/枚举声明，带字段偏移、方法 RVA、文件 Offset |
| `code-analysis/原始输出/script.json` | 59.9 MiB | 全部方法 RVA 表和签名，可用于 IDA / Ghidra |
| `code-analysis/原始输出/il2cpp.h` | 57.3 MiB | C 结构体布局（IDA / Ghidra 用） |
| `code-analysis/原始输出/stringliteral.json` | 2.8 MiB | 字符串字面量表 |
| `code-analysis/原始输出/libil2cpp.so` | 58.3 MiB | APK 中提取的 IL2CPP 主库（原样） |
| `code-analysis/游戏类/` | 1.0 MiB | 从 `dump.cs` 抽出的 938 个游戏类，按模块分为 6 个 `.cs` |
| `code-analysis/清单/` | 0.2 MiB | `类清单.tsv`、`关键方法RVA索引.tsv` |
| `code-analysis/DummyDll/` | 14.6 MiB | Dumper 生成的占位程序集（可用 dnSpy / ILSpy 看结构） |
| `code-analysis/工具/反汇编函数.py` | 1.8 KiB | 按类名/方法名或 RVA 调用 `objdump` 反汇编单个函数 |

</details>

---

## 🗂 仓库结构

```text
SteelAndFlesh2-2.3.0/
├── README.md                    # 你正在看的这份说明
├── NOTICE.md                    # 版权与使用说明
├── .gitignore                   # 排除大 ZIP、临时文件
├── .gitattributes               # 二进制文件与换行规则
├── docs/
│   ├── banner.svg               # README 横幅（矢量图）
│   └── 资源包说明.md            # 资源目录、清单与 APK 位置说明
├── resources/                   # 8,730 个导出资源
│   ├── 图片/                    # 贴图 / 精灵图 / APK-res
│   ├── 音频/                    # 音乐 / 语音音效 / 语音候选
│   ├── 视频/                    # 广告视频
│   ├── 文本/                    # TextAsset
│   ├── 字体/
│   ├── 其他/                    # 配置、global-metadata.dat、SDK 包
│   ├── 清单/                    # 12 份 TSV 索引
│   └── README.txt               # 原始资源导出说明（保留）
└── code-analysis/               # IL2CPP 元数据与代码结构分析
    ├── README.md                # 代码分析使用说明
    ├── 关键逻辑说明.md          # 已确认的联机/存档/战斗/经济/广告逻辑
    ├── 原始输出/                # dump.cs、script.json、il2cpp.h、.so 等
    ├── DummyDll/                # 占位程序集
    ├── 游戏类/                  # 6 个按模块拆分的游戏类文件
    ├── 清单/                    # 类清单 / 关键方法 RVA 索引
    └── 工具/                    # 反汇编函数.py
```

> 原目录中名为 `测试包/` 的文件夹为空，未纳入本仓库。

---

## 🌄 资源包

资源直接从 APK 导出，原始 APK 未修改；文件结构与清单对应关系详见
[`docs/资源包说明.md`](docs/资源包说明.md)。

- 图片总数 6,919：`贴图/` 4,000 张 PNG、`精灵图/` 2,623 张 PNG、`APK-res/` 296 张
- 音频 1,760 个文件：同时保留 **OGG 可直接播放版** 与 **FSB5 原始版**
- 12 份 TSV 索引可快速定位原始资源名、尺寸、偏移、PathID 等
- 模型、材质、动画、Shader、Cubemap 目前只有名称索引，尚未导出为 OBJ 等格式

---

## 🧠 代码分析

技术栈：**Unity 6000.3.20f1 / IL2CPP / arm64-v8a / metadata v39**。

- 1,734 个 `Assembly-CSharp` 类型，抽出 938 个游戏类
- 1,051 个带关键字筛选的关键方法 RVA 索引
- 每个方法都有 RVA 与文件 Offset；本 SO 中 `文件偏移 = RVA - 0x4000`
- `Assembly-CSharp.dll` 可用 dnSpy / ILSpy 打开查看类结构（无方法体）

已整理出的关键结论见 [`code-analysis/关键逻辑说明.md`](code-analysis/关键逻辑说明.md)，包括：

| 主题 | 结论（按类名/字段/方法名确认） |
|---|---|
| 联机 | 使用 **Photon PUN / Photon Cloud** 房间模式，未发现自建账号/中心服 |
| 存档 | `ClassSaveInfo` 等本地序列化结构，未发现云存档同步类 |
| 战斗与攻城 | `sc_fight`、`sc_siege*`、`sc_catapult*`、`sc_gate_network` 等 |
| 势力与经济 | `sc_clan_ai`、`sc_town`、`SC_Window_Market*`、`SC_Window_Business_Slots` 等 |
| 广告与内购 | `sc_ads`、`sc_ads_reward`、`IAPProductCatalog.json`（去广告/金币/服装/头像包） |

详细说明见 [`code-analysis/README.md`](code-analysis/README.md)。

---

## 🚀 快速开始

```bash
# 1) 浏览按模块拆分的游戏类
less code-analysis/游戏类/01_联机网络.cs

# 2) 在 dump.cs 中搜索类
grep -n "class sc_net_work" code-analysis/原始输出/dump.cs

# 3) 按“类名 + 方法名”反汇编（需要能反汇编 AArch64 的 objdump）
python3 code-analysis/工具/反汇编函数.py --class sc_net_work --method CloseServer

# 4) 按 RVA 反汇编
python3 code-analysis/工具/反汇编函数.py 0x1A61104 0x80

# 5) 查看关键方法索引（Tab 分隔）
column -t -s $'\t' code-analysis/清单/关键方法RVA索引.tsv | less
```

进一步还原伪代码 / C 代码时，可以用 Ghidra 或 IDA 导入：

- `code-analysis/原始输出/libil2cpp.so`
- `code-analysis/原始输出/script.json` 或 `code-analysis/原始输出/il2cpp.h`

---

## ✅ 检查结果

| 检查 | 结果 |
|---|---|
| 原始资源 ZIP CRC32 全量校验 | ✅ 通过 |
| 资源文件数 | 8,730（无 0 字节文件） |
| ZIP vs 解压目录 | 8,729 个一致，仅 `README.txt` 为更新版（差 91 字节） |
| 仓库内最大单文件 | 59.9 MiB（`script.json`），低于 GitHub 100 MB 限制 |
| 1.1 GB 原始 ZIP | 因超过单文件限制且与目录重复，**不纳入 Git**，可放到 Releases |
| 大仓库提示 | 约 1.25 GiB，超过 GitHub 建议的 1 GB，但可正常推送、克隆体积较大 |

---

## 📥 下载与 Releases

- 直接 `git clone` 本仓库即可获得整理后的资源目录和代码分析文件。
- 原始 **1.1 GB** 单包 `钢铁之躯2_2.3.0_资源.zip` 没有提交到 Git（GitHub 单文件硬限制 100 MB，且与目录重复）；如果需要它以单包形式分发，可在 GitHub **Releases** 中作为附件上传（单附件上限 2 GB）。

---

## 📌 版本信息

| 项目 | 值 |
|---|---|
| 游戏 | Steel And Flesh 2: New Lands（钢铁之躯2） |
| 包名 | `com.VS.SteelAndFlesh2` |
| 版本 | `2.3.0` |
| 引擎 | Unity `6000.3.20f1` |
| 脚本后端 | IL2CPP，metadata **v39** |
| 架构 | Android `arm64-v8a` |
| 原始 APK | 未修改，仅用于资源导出与元数据分析 |

---

## ⚠️ 说明与版权

- 详细版权与使用限制见 [`NOTICE.md`](NOTICE.md)。
- 本仓库仅用于**技术学习、逆向研究与资源存档**，不是官方发布渠道。
- 游戏本体、素材、商标及相关内容的版权归原作者/发行方所有；请勿将资源用于商业用途。
- `dump.cs` 与 `游戏类/` 是 IL2CPP 元数据导出，不代表游戏官方公开源码。
- 如果权利人认为本仓库内容不妥，请通过 GitHub 联系删除。

---

<p align="center">
  <sub>Built with ❤️ for reverse engineering &amp; preservation · IL2CPP metadata v39</sub>
</p>
