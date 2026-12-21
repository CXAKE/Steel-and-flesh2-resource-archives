钢铁之躯2 (com.VS.SteelAndFlesh2) 2.3.0 资源导出包
APK: /storage/emulated/0/MT2/apks/钢铁之躯2_2.3.0.apk
架构: arm64-v8a（仅此架构）
引擎: Unity 6000.3.20f1 / IL2CPP
原 APK 未修改。

总览（共约 8730 个文件，1.04 GB）：
  图片/贴图       4000 张 PNG（4020 个 Texture2D，其中 20 个是 0x0 空贴图，未导出）
  图片/精灵图     2623 张 PNG（UI 图标/头像等，名称比贴图更直观）
  图片/APK-res    296 张（APK 的 Android res 目录图片，多为系统/插件 UI，不一定是游戏素材）
  音频/音乐       17 首（16 首 Music 播放列表 + 1 首主菜单 capture），OGG + 原始 FSB5
  音频/语音音效   682 个其余音频，OGG + 原始 FSB5
  音频/语音候选   181 个按文件名识别的语音候选（OGG + FSB5 副本）
  视频            3 个 MP4（V_Ads_*，广告视频）
  文本            6 个 TextAsset（JSON/TXT）
  字体            20 个 TTF/OTF
  其他            配置、global-metadata.dat、嵌入式 SDK 原始包（bsk/cd）
  清单            12 个 TSV 索引

目录：
  图片/
  音频/
  视频/
  文本/
  字体/
  其他/
  清单/

清单文件说明：
  资源类型统计.tsv    两个 Unity 包内全部对象类型和数量
  贴图清单.tsv        Texture2D 原始名、导出文件、尺寸、格式、所在文件、PathID、状态
  精灵图清单.tsv      Sprite 原始名、导出文件、尺寸、所在文件、PathID、状态
  音频清单.tsv        699 个 AudioClip 的名称、时长、资源文件、偏移、OGG/FSB5 文件
  音乐清单.tsv        17 首音乐的单独清单
  语音候选清单.tsv    181 个按名称识别的语音候选
  视频清单.tsv        3 个视频的名称、广告原始路径、大小
  文本清单.tsv        6 个 TextAsset
  字体清单.tsv        20 个字体的字体族、文件、大小
  安卓res图片清单.tsv APK res 图片路径和大小
  其他资产清单.tsv    Mesh / Material / AnimationClip / Shader / Avatar / MonoScript 等名称索引
  脚本类清单.tsv      IL2CPP 的 C# 类名、命名空间、程序集

原 APK 内的主要位置：
  assets/bin/Data/data.unity3d      主场景/主菜单等
  assets/bin/Data/datapack.unity3d  大部分模型、贴图、音频、动画
  assets/bin/Data/sharedassets*.resource 与 resources.resource  原始资源数据
  音频 FSB5 的精确偏移见 音频清单.tsv
  Texture2D / Sprite 的原始位置见 贴图清单 / 精灵图清单

说明：
- 文件名有重复时，导出时自动加了 _2、_3 等后缀，对应关系见各清单。
- 语音候选是按名称规则（man_、woman_、rus_、en_、battlecry 等）识别的，不能保证完全准确；
  全部 682 个非音乐音频都在 音频/语音音效 里。
- 游戏逻辑是 IL2CPP（libil2cpp.so + global-metadata.dat），不是普通 DLL，不能直接看到 C# 源码。
- 模型、材质、动画、Shader、Cubemap 目前只做了名称索引，尚未导出成 OBJ/其他格式；
  需要时可以继续按索引导出。
- 嵌入式SDK_bsk.zip / 嵌入式SDK_cd.zip 是 APK assets 里的第三方 SDK/插件包，不是游戏美术素材，
  只原样保留，没有解包执行。
