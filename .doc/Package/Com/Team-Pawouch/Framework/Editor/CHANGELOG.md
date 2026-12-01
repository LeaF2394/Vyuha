# Editor Changelog

> 1.0 条目为依据现存源码与文档快照回溯补齐；日期沿用原有记录。当前版本为 **Editor 1.1**。

## 文件变更一览

| 文件 | 1.0 | 1.1 |
| --- | --- | --- |
| `EditorIO.cs` | 新增 | 修改 |
| `CompilationTime.cs` | 新增 | 修改 |
| `EditorPrefsKey.cs` | 新增 | 未改动 |
| `BundleBuilder.cs` | — | 新增 |
| `EditorIO.md` / `CompilationTime.md` / `EditorPrefsKey.md` | 新增 | 按 1.1 刷新 |
| `BundleBuilder.md` | — | 新增 |
| `CHANGELOG.md` | 建立（仅记录日期） | 补齐 1.0 / 1.1 正文 |

---

## 1.0

Updated at `2026/11/29`

首个可用版本，建立编辑器日志、编译耗时统计与键名常量三件套。

### 新增

- `EditorIO.cs`：静态类 `TPF.Editor.EditorIO`，提供 `Log(LogType type, string format, params object[] args)`。
    - 每次输出由 UTC 毫秒时间戳（`HH:mm:ss.fff`，`Color.gray4` 着色）、按级别着色的 `[LogType]` 标签、经 `string.Format` 处理的正文三段组成，走 `Debug.unityLogger.Log`。
    - `[HideInCallstack]` 恒定生效；`[StringFormatMethod("format")]` 与 `using JetBrains.Annotations` 仅当项目级定义 `JETBRAIN_RIDER` 时生效。
    - 带文件级 `#nullable enable`。
    - `UNITY_6000_4_OR_NEWER` 下暴露 `ColorPalettes`（crimson / coral / deepPink / cornflowerBlue / orangeRed），否则使用 `CompatibleColorPalettes`（red / yellow / blue）；两者均为可变的只读属性。
- `CompilationTime.cs`：`[InitializeOnLoad]` 静态类，订阅 `CompilationPipeline.compilationStarted` / `compilationFinished`。
    - 私有 `TimeRecord`（`Serial` + `Stopwatch? Watch`）、`_records` 字典与 `_lock` 互斥锁完成起止配对。
    - 编译序号存于 `EditorPrefs`，仅在正常完成分支递增；配对缺失与计时器无效分支分别输出 `Warning` / `Error`。
    - 日志为纯文本 `#N` 与耗时：`Compiler: Start #{0}`、`Compiler: Invalid Task #{0}`、`Compiler: Finish #{0}. DUR: {1:F2} s ({2:F3} ms)`；`REFERENCE MISSING` 用 `Color.crimson` 着色。
    - 文件顶部定义 `#define JETBRAIN_RIDER`（本文件内无对应 `#if`，不产生实际影响）。
- `EditorPrefsKey.cs`：`public const string COMPILE_TIME = nameof(COMPILE_TIME)`，集中提供 `EditorPrefs` 键名。
- 配套 API 文档：`EditorIO.md`、`CompilationTime.md`、`EditorPrefsKey.md`。
- `CHANGELOG.md`：建立 1.0 条目，当时仅写入日期。

### 已知问题

- `EditorIO.cs` 在 `UNITY_6000_4_OR_NEWER` 未定义的分支中把 `CompatibleColorPalettes` 误写为 `CompatibleColorPalates`，低版本 Unity 下编译失败。

---

## 1.1

Updated at `2026/12/2`

日志显示层升级、新增占位类，并同步刷新文档与变更记录。

### 新增

- `BundleBuilder.cs`：`TPF.Editor.BundleBuilder`，`public class`，当前为空实现，仅含编译器生成的 `public` 无参构造函数；可实例化、可继承，不产生任何副作用。
- `BundleBuilder.md`：新增该类型的 API 文档，按源码如实记录空的公开成员面与编译前提。

### 修改

- `CompilationTime.cs`：编译日志富文本化。
    - `Compiler: Start`、`Compiler: Invalid Task`、`Compiler: Finish` 中的序号 `#N`、秒数与毫秒数均以 `Color.softYellow` 包裹为 `<color=#RRGGBB>…</color>`；`REFERENCE MISSING` 仍用 `Color.crimson`。
    - 格式串复用 `{0}` 颜色占位符，参数索引整体后移一位：由 1.0 的 `{0}=serial` 变为 `{0}=颜色串, {1}=serial, {2}=秒, {3}=毫秒`；完成日志中 `{0}` 出现 4 次，颜色只计算一次。
    - 编译事件订阅、`_records` / `_lock` 配对、`Stopwatch` 计时、`EditorPrefs` 序号递增条件均未改动。
- `EditorIO.cs`：
    - 文件顶部新增 `#define JETBRAIN_RIDER`，使 `using JetBrains.Annotations;` 与 `[StringFormatMethod("format")]` 在本文件内恒定生效，不再依赖项目级 Define Symbols 或 IDE 注入；`JetBrains.Annotations` 程序集由此成为实际编译前提。
    - 移除文件级 `#nullable enable`（当前源码不再包含该指令，类内亦无可空注解）。
    - 两套调色板映射、`Log` 的签名与输出流程不变。
- 文档：`EditorIO.md`、`CompilationTime.md`、`EditorPrefsKey.md` 按 1.1 源码刷新；统一文档间交叉引用为实际文件名；`CHANGELOG.md` 补齐 1.0 / 1.1 正文。

### 未改动

- `EditorPrefsKey.cs`：`COMPILE_TIME` 常量定义与取值方式不变。

### 已知问题（沿用 1.0 并新增记录）

- `EditorIO.cs` 低版本分支的 `CompatibleColorPalates` 拼写错误仍未修复，低于 Unity 6000.4 的版本无法编译。
- `Color.softYellow`、`Color.crimson`、`Color.gray4` 等具名颜色并非 `UnityEngine.Color` 内置成员，源码集中未包含定义，需由项目侧提供并能被 `ColorUtility.ToHtmlStringRGB` 接受。
- `CompilationTime.cs` 使用 `Stopwatch?` / `TimeRecord?`，但当前各源文件均未声明 `#nullable enable`，在 C# 8+ 项目下可能触发 CS8632 警告（不影响编译通过）。
- `EditorIO.cs` 与 `CompilationTime.cs` 各自在文件顶部定义 `JETBRAIN_RIDER`，作用域仅限本文件，不会互相传递。
