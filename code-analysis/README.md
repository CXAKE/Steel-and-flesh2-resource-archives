# 钢铁之躯2（com.VS.SteelAndFlesh2）2.3.0 代码分析包

来源 APK：`/storage/emulated/0/MT2/apks/钢铁之躯2_2.3.0.apk`
Unity 6000.3.20f1 / IL2CPP / arm64-v8a / IL2CPP metadata **version 39**

## 包里有什么

| 路径 | 内容 |
|---|---|
| `原始输出/dump.cs` | 全量类/结构/枚举声明，带字段偏移、方法 RVA/文件 Offset（22 MB） |
| `原始输出/script.json` | 全部方法 RVA 表和签名（供 IDA/Ghidra/objdump 使用） |
| `原始输出/il2cpp.h` | C 结构体布局（IDA/Ghidra 用） |
| `原始输出/stringliteral.json` | 字符串字面量表 |
| `原始输出/libil2cpp.so` | APK 里原样提取的 IL2CPP 主库 |
| `DummyDll/` | 87 个 Dumper 生成的占位程序集（86 个程序集 + Il2CppDummyDll.dll）；`Assembly-CSharp.dll` 可用 dnSpy / ILSpy 打开看类结构 |
| `游戏类/` | 从 dump.cs 抽出的 938 个游戏类，按模块分 6 个文件（不含 Photon/Unity/广告等第三方库） |
| `清单/类清单.tsv` | 1734 个 Assembly-CSharp 类型的类名、基类、字段数、方法数、首个方法 RVA、分类 |
| `清单/关键方法RVA索引.tsv` | 1051 个游戏方法（带关键字筛选）的类名、签名、RVA、文件 Offset、属性 |
| `工具/反汇编函数.py` | 用 objdump 按 RVA/类+方法名反汇编单个函数 |
| `关键逻辑说明.md` | 已确认的架构与关键类说明 |

## 重要限制

- 这是 **IL2CPP 逆向**：拿到的是类名、字段名、字段偏移、方法名、方法签名和每个方法的入口地址（RVA）；
  `dump.cs` 里的方法体是空的（`{ }`），**不是 C# 源码**。
- 方法体只剩 ARM64 机器码。当前手机环境没有装 Ghidra/IDA，所以没有批量反编译成 C 伪代码；
  用 `工具/反汇编函数.py` 可以看指定函数的汇编，用 Ghidra 导入 `libil2cpp.so` + `il2cpp.h`/`script.json` 可进一步还原。
- Assembly-CSharp 里同时也编进了 Photon、IAP、广告 SDK 等的脚本；`游戏类/` 只抽了游戏自己的类，
  第三方库全量仍在 `dump.cs` 里。

## 怎么查某个函数

- 在 `清单/类清单.tsv` 或 `清单/关键方法RVA索引.tsv` 搜类名/方法名，得到 RVA。
- 或者直接 `grep -n "类名" 原始输出/dump.cs`。
- 反汇编示例：

```bash
python3 工具/反汇编函数.py --class sc_net_work --method CloseServer
python3 工具/反汇编函数.py 0x1A61104 0x80
```

RVA 与文件偏移：`文件偏移 = RVA - 0x4000`（本 SO 的代码段偏移固定差 0x4000，dump.cs 里每行同时给了两者）。

## 版本说明

- 官方 Il2CppDumper v6.7.46 不支持 metadata v39，本次用的是支持 v39 的分支
  `benjGam/Il2CppDumper-v39-rva-fixed`（含 FieldRVA 修正），用 .NET 8 编译运行；
  输出目录：`/tmp/tools/v39/build`。
- 原始 APK 未修改。
