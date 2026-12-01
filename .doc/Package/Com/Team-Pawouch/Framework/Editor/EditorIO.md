# EditorIO API 文档

## 概述

`TPF.Editor.EditorIO` 是 Unity 编辑器环境下的静态日志输出工具，对 `Debug.unityLogger` 进行封装。每次调用会生成一段带 UTC
时间戳、按日志级别着色的标签以及格式化正文的富文本消息，并交由 Unity 日志系统按原始 `LogType` 记录。

| 项目         | 内容                                                                                                                |
|--------------|---------------------------------------------------------------------------------------------------------------------|
| 命名空间     | `TPF.Editor`                                                                                                        |
| 类型         | `public static class EditorIO`                                                                                      |
| 适用版本     | Editor 1.1（2026/12/2）                                                                                             |
| 可空上下文   | 当前源文件未声明 `#nullable enable`，且不含可空引用类型注解                                                         |
| 许可证       | MIT（源文件 SPDX 标识）                                                                                             |
| 主要依赖     | `UnityEngine`（`LogType`、`Color`、`ColorUtility`、`Debug`、`HideInCallstackAttribute`）                            |
| 特性依赖     | `JetBrains.Annotations.StringFormatMethodAttribute`，由本文件顶部 `#define JETBRAIN_RIDER` 触发，见「编译符号说明」 |
| 条件编译符号 | `JETBRAIN_RIDER`（本文件内恒定定义）、`UNITY_6000_4_OR_NEWER`（由 Unity 版本决定）                                  |
| 变更记录     | 见 [CHANGELOG.md](CHANGELOG.md)                                                                                     |

## 编译符号说明

`EditorIO.cs` 在所有 `using` 之前定义了 `#define JETBRAIN_RIDER`。C# 的 `#define` 只作用于当前文件，且必须位于文件中其他标记之前；本文件的位置满足该要求。

| 符号                    | 定义来源             | 在本文件内的状态                  |
|-------------------------|----------------------|-----------------------------------|
| `JETBRAIN_RIDER`        | 本文件顶部 `#define` | 恒定定义                          |
| `UNITY_6000_4_OR_NEWER` | Unity 编译环境       | 由 Unity 版本决定，可定义可不定义 |

因此 1.1 中 `using JetBrains.Annotations;` 与 `[StringFormatMethod("format")]` 恒定参与编译，不再依赖项目级 Define
Symbols 或 IDE 注入。这也使 `JetBrains.Annotations` 程序集成为本文件实际上的编译前提：若程序集未引用该命名空间，`using`
与特性都会报找不到类型或命名空间。

`CompilationTime.cs` 顶部同样写有 `#define JETBRAIN_RIDER`，两个文件各自独立定义，互不传递。

## 条件编译对 API 的影响

| 符号状态                           | 影响范围                                        | 结果                                                                                       |
|------------------------------------|-------------------------------------------------|--------------------------------------------------------------------------------------------|
| `JETBRAIN_RIDER`（本文件恒定定义） | `using JetBrains.Annotations`、`Log` 方法的特性 | 始终引入该命名空间；`Log` 始终带 `[StringFormatMethod("format")]`                          |
| `UNITY_6000_4_OR_NEWER` 已定义     | `ColorPalettes` 属性、`Log` 方法取色分支        | 暴露 `ColorPalettes`；`Log` 使用 `ColorPalettes`                                           |
| `UNITY_6000_4_OR_NEWER` 未定义     | `Log` 方法取色分支                              | 不暴露 `ColorPalettes`；`Log` 使用 `CompatibleColorPalettes`（该分支存在拼写问题，见文末） |
| 任意情况                           | `CompatibleColorPalettes` 属性、`Log` 方法      | 始终可用                                                                                   |

`HideInCallstack` 特性无条件应用于 `Log` 方法，使该方法在 Unity Console 的调用栈中被隐藏，双击日志时直接定位到调用方。

## 属性

### ColorPalettes

适用条件：`UNITY_6000_4_OR_NEWER` 已定义。

```csharp
public static Dictionary<LogType, Color> ColorPalettes { get; }
```

只读自动属性，在类型首次被访问时完成静态初始化。属性没有 setter，但返回的 `Dictionary<LogType, Color>`
实例本身可变，外部增删或改写键值会直接影响后续 `Log` 调用的取色结果。

| `LogType` 键 | `Color` 值             |
|--------------|------------------------|
| `Error`      | `Color.crimson`        |
| `Warning`    | `Color.coral`          |
| `Assert`     | `Color.deepPink`       |
| `Log`        | `Color.cornflowerBlue` |
| `Exception`  | `Color.orangeRed`      |

### CompatibleColorPalettes

适用条件：所有编译配置。

```csharp
public static Dictionary<LogType, Color> CompatibleColorPalettes { get; }
```

只读自动属性，静态初始化，返回的字典实例同样可变。

| `LogType` 键 | `Color` 值     |
|--------------|----------------|
| `Error`      | `Color.red`    |
| `Warning`    | `Color.yellow` |
| `Assert`     | `Color.red`    |
| `Log`        | `Color.blue`   |
| `Exception`  | `Color.red`    |

### 两套调色板对照

| `LogType`   | `ColorPalettes`（6000.4+） | `CompatibleColorPalettes`（全版本） |
|-------------|----------------------------|-------------------------------------|
| `Error`     | `Color.crimson`            | `Color.red`                         |
| `Warning`   | `Color.coral`              | `Color.yellow`                      |
| `Assert`    | `Color.deepPink`           | `Color.red`                         |
| `Log`       | `Color.cornflowerBlue`     | `Color.blue`                        |
| `Exception` | `Color.orangeRed`          | `Color.red`                         |

1.1 未改动两套调色板的键值映射。

## 方法

### Log

```csharp
[StringFormatMethod("format")]
[HideInCallstack]
public static void Log(LogType type, string format, params object[] args)
```

向 Unity 日志系统输出一条经过着色与格式化处理的日志。方法为 `void`，无返回值，无重载。1.0 中 `[StringFormatMethod]` 仅在
`JETBRAIN_RIDER` 由外部定义时存在，1.1 起因本文件自带 `#define` 而恒定存在。

#### 特性

| 特性                           | 生效条件                                | 作用                                                                |
|--------------------------------|-----------------------------------------|---------------------------------------------------------------------|
| `HideInCallstack`              | 始终                                    | 在 Unity Console 调用栈中隐藏本方法帧                               |
| `StringFormatMethod("format")` | 始终（1.1 起，由本文件 `#define` 保证） | 告知 JetBrains IDE 将 `format` 视作复合格式字符串进行参数校验与高亮 |

#### 参数

| 参数     | 类型                  | 说明                                                               |
|----------|-----------------------|--------------------------------------------------------------------|
| `type`   | `UnityEngine.LogType` | 日志级别；同时用于写入日志系统、生成级别标签文本、从调色板字典取色 |
| `format` | `string`              | 复合格式字符串，遵循 `string.Format` 语法                          |
| `args`   | `params object[]`     | 填充 `format` 中格式项的对象，可省略，也可显式传入数组             |

#### 处理流程

1. 取 `DateTime.UtcNow`，以 `CultureInfo.InvariantCulture` 按 `HH:mm:ss.fff` 格式化，并用
   `ColorUtility.ToHtmlStringRGB(Color.gray4)` 的结果包裹为 `<color=#RRGGBB>HH:mm:ss.fff</color>`。
2. 以 `CultureInfo.InvariantCulture` 执行 `string.Format(format, args)` 得到正文。
3. 按编译分支选择调色板，用字典索引器以 `type` 取出 `Color`。
4. 生成级别标签 `<color=#RRGGBB>[类型名]</color>`，其中类型名为 `type.ToString()`。
5. 以 `Debug.unityLogger.Log(type, message)` 输出，`message` 形如 `时间 级别标签 正文`。

#### 输出形态

```
<color=#RRGGBB>14:03:22.147</color> <color=#RRGGBB>[Log]</color> Asset loaded: 12
```

时间戳为 UTC，不是本地时间；时间与正文的格式化均使用固定区域设置，不受 `CultureInfo.CurrentCulture` 影响；颜色值由
`ColorUtility.ToHtmlStringRGB` 转为不含 `#` 的十六进制 RGB 字符串后嵌入富文本标签。

调用方可以在 `format` 里继续书写自己的 `<color>` 标签，与本方法生成的时间戳、级别标签着色并列存在。1.1
的 [CompilationTime.md](CompilationTime.md) 正是这样做的。

#### 异常

| 异常                    | 触发条件                                              |
|-------------------------|-------------------------------------------------------|
| `ArgumentNullException` | `format` 为 `null`，或显式传入的 `args` 数组为 `null` |
| `FormatException`       | `format` 含无效格式项，或 `args` 数量不足以填充格式项 |
| `KeyNotFoundException`  | `type` 不是当前生效调色板中已注册的键                 |

## 调用示例

```csharp
using TPF.Editor;
using UnityEngine;

public static class Example {
	public static void Run() {
		EditorIO.Log(LogType.Log, "Asset loaded: {0}", 12);
		EditorIO.Log(LogType.Warning, "Missing {0} entries", 3);
		EditorIO.Log(LogType.Error, "{0}: {1}", "Build", "failed");
		EditorIO.Log(LogType.Log, "No placeholders here");
	}
}
```

## 编译前提与已知问题

### 低版本分支拼写

在 `UNITY_6000_4_OR_NEWER` 未定义的分支中，`Log` 方法体内的取色语句引用标识符 `CompatibleColorPalates`，而公开属性声明为
`CompatibleColorPalettes`。两者拼写不一致，该分支在编译期会报「当前上下文中不存在该名称」的错误。使用低于 Unity 6000.4
的版本时，需先统一该标识符与属性名，才能编译通过。该问题自 1.0 起存在，1.1 仍未修复。

`UNITY_6000_4_OR_NEWER` 已定义的分支引用 `ColorPalettes`，与属性声明一致，不受此差异影响。

### 具名颜色

本文件引用的 `Color.gray4`、`Color.crimson`、`Color.coral`、`Color.deepPink`、`Color.cornflowerBlue`、`Color.orangeRed` 为
`UnityEngine.Color` 与 `Unity 6` 以上版本新增。

### 可空上下文

1.0 的源文件带有文件级 `#nullable enable`，1.1 的源文件已移除该指令。当前类内不含 `?` 注解，因此不产生 CS8632 警告；同版本的
`CompilationTime.cs` 仍使用可空注解，见 [CompilationTime.md](CompilationTime.md)。

## 相关文档

- [CompilationTime.md](CompilationTime.md)：1.1 起在日志正文中嵌套自定义 `<color>` 标签的主要调用方。
- [EditorPrefsKey.md](EditorPrefsKey.md)：`EditorPrefs` 键名常量，与本类型无直接依赖。
- [BundleBuilder.md](BundleBuilder.md)：1.1 新增的占位类。
- [CHANGELOG.md](CHANGELOG.md)：1.0 / 1.1 版本变更记录。
