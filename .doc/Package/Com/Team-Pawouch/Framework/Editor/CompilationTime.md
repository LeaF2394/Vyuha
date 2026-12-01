# CompilationTime API 文档

## 概述

`TPF.Editor.CompilationTime` 用于在 Unity 编辑器中统计每次脚本编译的耗时，并配合 `EditorPrefsKey.COMPILE_TIME`
维护一个递增的编译序号。类型通过 `[InitializeOnLoad]` 自动订阅编译事件，调用方无需编写任何启动代码。1.1
起，编译日志中的序号与耗时数值改为富文本着色。

| 项目       | 内容                                                                                                                        |
|------------|-----------------------------------------------------------------------------------------------------------------------------|
| 命名空间   | `TPF.Editor`                                                                                                                |
| 类型       | `[InitializeOnLoad] public static class CompilationTime`                                                                    |
| 适用版本   | Editor 1.1（2026/12/2）                                                                                                     |
| 许可证     | MIT（源文件 SPDX 标识）                                                                                                     |
| 主要依赖   | `UnityEditor`、`UnityEditor.Compilation`、`UnityEngine`、`System.Diagnostics`                                               |
| 项目内依赖 | `EditorIO.Log`（见 [EditorIO.md](EditorIO.md)）、`EditorPrefsKey.COMPILE_TIME`（见 [EditorPrefsKey.md](EditorPrefsKey.md)） |
| 运行范围   | 仅编辑器；由静态构造函数驱动的静态类，非运行时组件、非 `MonoBehaviour`                                                      |
| 条件符号   | 源文件顶部 `#define JETBRAIN_RIDER`                                                                                         |
| 变更记录   | 见 [CHANGELOG.md](CHANGELOG.md)                                                                                             |

## 编译符号说明

源文件顶部定义了 `#define JETBRAIN_RIDER`。C# 的 `#define` 作用域仅限当前文件，且必须位于所有 `using` 之前；本文件内没有任何
`#if JETBRAIN_RIDER` 分支，也未使用 `JetBrains.Annotations` 中的类型，因此该定义对本文件自身的编译结果没有实际影响。

`EditorIO.cs` 在 1.1 中同样于文件顶部定义了 `JETBRAIN_RIDER`，使 `EditorIO.Log` 上的 `[StringFormatMethod("format")]`
在该文件内恒定生效。两个文件各自独立定义、互不传递；1.0 时 `EditorIO.cs` 尚未自带该定义，其特性是否生效取决于项目级 Define
Symbols 或 IDE 注入。详见 [EditorIO.md](EditorIO.md)。

## 类型声明

```csharp
[InitializeOnLoad]
public static class CompilationTime
```

`InitializeOnLoad` 使静态构造函数在编辑器加载及每次域重载后自动执行。构造函数先对两个事件执行 `-=`、再执行 `+=`
，保证重复域重载下订阅不会累积成多份。

## 公开成员

该类型 **没有公开的方法、属性、字段或事件**，也不提供手动启停、查询、重置或注销接口。唯一对外可见的是类型本身；所有行为由 Unity
编译事件自动触发，通过 `EditorIO.Log` 输出到 Console，通过 `EditorPrefs` 落地序号。

## 内部状态

以下成员均为 `private`，列出仅用于说明行为依据，不属于可调用 API。

| 成员         | 类型                                             | 说明                                                                                                                                     |
|--------------|--------------------------------------------------|------------------------------------------------------------------------------------------------------------------------------------------|
| `TimeRecord` | `private class`                                  | 单条编译记录，含只读 `int Serial { get; }` 与可空可写 `Stopwatch? Watch { get; set; }`；构造为 `TimeRecord(int serial, Stopwatch watch)` |
| `_records`   | `static readonly Dictionary<object, TimeRecord>` | 以事件传入对象为键，关联「开始」与「完成」两次回调                                                                                       |
| `_lock`      | `static readonly object`                         | 保护 `_records` 及 `EditorPrefs` 读写的互斥锁                                                                                            |

`_records` 与 `_lock` 是内存态静态字段，域重载后重新创建；未完成的计时记录不会跨域重载保留。`Dictionary` 以 `object`
默认相等性比较键，要求同一次编译的 `compilationStarted` 与 `compilationFinished` 传入同一个对象引用才能正确配对。

## 事件订阅

| Unity 事件                                | 处理方法              | 触发时机         |
|-------------------------------------------|-----------------------|------------------|
| `CompilationPipeline.compilationStarted`  | `Started(object obj)` | 一次脚本编译开始 |
| `CompilationPipeline.compilationFinished` | `Stopped(object obj)` | 一次脚本编译结束 |

两个方法都是 `private static void`，均在 `lock (_lock)` 内完成全部工作，因此日志输出与序号更新是串行化的。

## Started 流程

1. `EditorPrefs.GetInt(EditorPrefsKey.COMPILE_TIME, 0)` 读取当前编译序号，键不存在时取 `0`。
2. `_records.Add(obj, new TimeRecord(serial, Stopwatch.StartNew()))` 建立记录并立即启动计时。
3. 输出
   `EditorIO.Log(LogType.Log, "Compiler: Start <color=#{0}>#{1}</color>", ColorUtility.ToHtmlStringRGB(Color.softYellow), serial)`。

使用 `Add` 而非索引器赋值：若同一 `obj` 在未完成时再次触发 `Started`，会抛出 `ArgumentException`。

## Stopped 流程

| 条件                                      | 行为                                                                                                                                                   | 是否递增序号 |
|-------------------------------------------|--------------------------------------------------------------------------------------------------------------------------------------------------------|--------------|
| 找不到 `obj`，或取出的 `record` 为 `null` | 输出 `LogType.Warning`：`Compiler: Finish but <color=#{0}>REFERENCE MISSING</color>`，颜色取自 `ColorUtility.ToHtmlStringRGB(Color.crimson)`；直接返回 | 否           |
| `record.Watch == null`                    | 输出 `LogType.Error`：`Compiler: Invalid Task <color=#{0}>#{1}</color>`，颜色取自 `Color.softYellow`；移除该记录后返回                                 | 否           |
| 正常命中                                  | 停止计时 → 读取耗时 → 清理记录 → 写回序号 → 输出完成日志                                                                                               | 是           |

正常命中的完整顺序：

1. `record.Watch.Stop()`。
2. 读取 `Elapsed.TotalSeconds` 与 `Elapsed.TotalMilliseconds`，分别存入 `elapsedSec`、`elapsedMS`。
3. `record.Watch.Reset()`，随后将 `Watch` 置为 `null`。
4. `_records.Remove(obj)` 删除记录。
5. `EditorPrefs.SetInt(EditorPrefsKey.COMPILE_TIME, serial + 1)` 递增并持久化序号。
6. 输出完成日志，格式见「日志输出」。

`Reset()` 与置空发生在记录被移除之前，对序号与外部可见行为无影响，属于对象丢弃前的清理动作。

## 日志输出

| 场景       | 级别      | 格式字符串                                                                                                     | 参数                                                                |
|------------|-----------|----------------------------------------------------------------------------------------------------------------|---------------------------------------------------------------------|
| 编译开始   | `Log`     | `Compiler: Start <color=#{0}>#{1}</color>`                                                                     | `softYellow` 的 RGB 十六进制串、`serial`                            |
| 配对缺失   | `Warning` | `Compiler: Finish but <color=#{0}>REFERENCE MISSING</color>`                                                   | `crimson` 的 RGB 十六进制串                                         |
| 计时器无效 | `Error`   | `Compiler: Invalid Task <color=#{0}>#{1}</color>`                                                              | `softYellow` 的 RGB 十六进制串、`record.Serial`                     |
| 编译完成   | `Log`     | `Compiler: Finish <color=#{0}>#{1}</color>. DUR: <color=#{0}>{2:F2} s</color> (<color=#{0}>{3:F3} ms</color>)` | `softYellow` 的 RGB 十六进制串、`serial`、`elapsedSec`、`elapsedMS` |

输出经 `EditorIO.Log` 处理，会附带 UTC 时间戳与按级别着色的 `[Log]` / `[Warning]` / `[Error]` 标签。`EditorIO.Log` 内部使用
`CultureInfo.InvariantCulture`，因此 `F2` / `F3` 的小数点固定为 `.`，不受系统区域设置影响。

### 着色与占位符索引

1.1 起，序号 `#N` 与两个耗时数值都包裹在 `<color=#RRGGBB>…</color>` 中，颜色统一取自
`ColorUtility.ToHtmlStringRGB(Color.softYellow)`；`REFERENCE MISSING` 仍用 `Color.crimson`。颜色由调用方计算一次后作为
`args[0]` 传入，格式串通过重复使用 `{0}` 复用同一个值。

| 格式串                                                                                                         | 占位符                                                    | 对应实参                                                     |
|----------------------------------------------------------------------------------------------------------------|-----------------------------------------------------------|--------------------------------------------------------------|
| `Compiler: Start <color=#{0}>#{1}</color>`                                                                     | `{0}` 颜色、`{1}` 序号                                    | `softYellow` 十六进制串、`serial`                            |
| `Compiler: Invalid Task <color=#{0}>#{1}</color>`                                                              | `{0}` 颜色、`{1}` 序号                                    | `softYellow` 十六进制串、`record.Serial`                     |
| `Compiler: Finish <color=#{0}>#{1}</color>. DUR: <color=#{0}>{2:F2} s</color> (<color=#{0}>{3:F3} ms</color>)` | `{0}` 颜色（出现 4 次）、`{1}` 序号、`{2}` 秒、`{3}` 毫秒 | `softYellow` 十六进制串、`serial`、`elapsedSec`、`elapsedMS` |

`string.Format` 允许同一索引在格式串中重复出现，因此完成日志只计算一次颜色却能着色四处。与 1.0 相比，参数索引整体后移一位：1.0
的 `{0}` 是 `serial`，1.1 的 `{0}` 是颜色串、`{1}` 才是 `serial`。调用方正文里的着色与 `EditorIO.Log`
生成的时间戳、级别标签着色并列存在，一条日志中会出现多段 `<color>` 标签。

### 典型输出

```
Compiler: Start <color=#RRGGBB>#0</color>
Compiler: Finish <color=#RRGGBB>#0</color>. DUR: <color=#RRGGBB>2.41 s</color> (<color=#RRGGBB>2413.572 ms</color>)
```

`RRGGBB` 为 `Color.softYellow` 的实际十六进制值（不含 `#`，格式串自行补上）。上面是 `formatted` 正文部分，Console 中还会前置
`EditorIO.Log` 生成的 UTC 时间戳与 `[Log]` 标签。

## 序号语义

| 项目       | 规则                                                                             |
|------------|----------------------------------------------------------------------------------|
| 存储位置   | `EditorPrefs`，键由 `EditorPrefsKey.COMPILE_TIME` 提供                           |
| 初始值     | 键不存在时为 `0`，因此首次编译从 `#0` 开始                                       |
| 递增时机   | 仅 `Stopped` 正常命中分支，写入 `serial + 1`                                     |
| 不递增场景 | `REFERENCE MISSING` 与 `Invalid Task` 两个分支均不写回，下一次编译会复用同一序号 |
| 类型       | `int`，由 `EditorPrefs.GetInt` / `SetInt` 读写                                   |

序号是持久值，不随域重载、编辑器重启而清零；它统计的是「成功完成配对并计时的编译次数」，并非编译触发次数。键名本身的定义与存储语义见 [EditorPrefsKey.md](EditorPrefsKey.md)
。1.1 未改动序号逻辑，仅改变其显示样式。

## 使用方式

无需调用方代码。将源文件置于 Editor 目录下的程序集即可：域重载后静态构造函数完成订阅，此后每次脚本编译自动在 Console
输出起止日志与耗时。

```csharp
EditorIO.Log(LogType.Log, "Compiler: Start <color=#{0}>#{1}</color>", ColorUtility.ToHtmlStringRGB(Color.softYellow), serial);
```

模块内部共 4 处 `EditorIO.Log` 调用（开始、配对缺失、计时器无效、完成），均依赖
`EditorIO.Log(LogType, string, params object[])` 的签名与行为，上面是其中一句的调用形式。

## 编译前提与行为边界

| 事项              | 说明                                                                                                                                                                                                                  |
|-------------------|-----------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------|
| 低版本 Unity 编译 | `EditorIO.cs` 在 `UNITY_6000_4_OR_NEWER` 未定义时引用了拼错的 `CompatibleColorPalates`（应为 `CompatibleColorPalettes`），会编译失败；本模块因调用 `EditorIO.Log` 会一并受影响，需先修正该标识符                      |
| 可空注解          | 源文件使用了 `Stopwatch?` 与 `TimeRecord?`，但当前各源文件均未声明 `#nullable enable`；在 C# 8+ 项目下会触发 CS8632 警告，提示可空注解仅在 `#nullable` 上下文内有效。属警告而非错误，补上 `#nullable enable` 即可消除 |
| 域重载            | `_records` 为内存态静态字典，域重载后清空；若完成回调到达时记录已不存在，走 `REFERENCE MISSING` 警告分支                                                                                                              |
| 重复开始          | 同一 `obj` 连续触发 `Started` 会由 `Dictionary.Add` 抛出 `ArgumentException`                                                                                                                                          |
| 计时器状态        | `TimeRecord.Watch` 声明为 `Stopwatch?` 且构造参数非空，代码仍保留 `null` 防御分支，对应 `Invalid Task` 错误日志                                                                                                       |
| 键冲突            | `COMPILE_TIME` 为无前缀裸键，存在与其他模块共用同一份 `EditorPrefs` 数据的可能，详见 [EditorPrefsKey.md](EditorPrefsKey.md)                                                                                           |
| 线程安全          | 仅通过 `_lock` 串行化本模块内部的两处回调；`EditorPrefs` 本身若被外部并发读写，不在该锁保护范围内                                                                                                                     |

## 相关文档

- [EditorIO.md](EditorIO.md)：`EditorIO.Log` 的参数、格式化规则、调色板与条件编译分支说明。
- [EditorPrefsKey.md](EditorPrefsKey.md)：`COMPILE_TIME` 常量的定义、`nameof` 取值与键名语义。
- [BundleBuilder.md](BundleBuilder.md)：1.1 同批新增的占位类，与本类型无依赖。
- [CHANGELOG.md](CHANGELOG.md)：1.0 / 1.1 版本变更记录。
