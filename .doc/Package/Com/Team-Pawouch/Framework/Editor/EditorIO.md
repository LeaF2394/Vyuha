# EditorIO API 文档

## 概述

`TPF.Editor.EditorIO` 是 Unity 编辑器环境下的静态日志输出工具，对 `Debug.unityLogger` 进行封装。每次调用会生成一段带 UTC 时间戳、按日志级别着色的标签以及格式化正文的富文本消息，并交由 Unity 日志系统按原始 `LogType` 记录。

| 项目 | 内容 |
| --- | --- |
| 命名空间 | `TPF.Editor` |
| 类型 | `public static class EditorIO` |
| 可空上下文 | `#nullable enable` |
| 许可证 | MIT（源文件 SPDX 标识） |
| 主要依赖 | `UnityEngine`（`LogType`、`Color`、`ColorUtility`、`Debug`、`HideInCallstackAttribute`） |
| 可选依赖 | `JetBrains.Annotations`（`StringFormatMethodAttribute`） |
| 条件编译符号 | `UNITY_6000_4_OR_NEWER`、`JETBRAIN_RIDER` |

## 条件编译对 API 的影响

| 符号 | 影响范围 | 结果 |
| --- | --- | --- |
| `UNITY_6000_4_OR_NEWER` 已定义 | `ColorPalettes` 属性、`Log` 方法取色分支 | 暴露 `ColorPalettes`；`Log` 使用 `ColorPalettes` |
| `UNITY_6000_4_OR_NEWER` 未定义 | `Log` 方法取色分支 | 不暴露 `ColorPalettes`；`Log` 使用 `CompatibleColorPalettes` |
| `JETBRAIN_RIDER` 已定义 | `Log` 方法的特性 | 追加 `[StringFormatMethod("format")]` |
| 任意情况 | `CompatibleColorPalettes` 属性、`Log` 方法 | 始终可用 |

`HideInCallstack` 特性无条件应用于 `Log` 方法，使该方法在 Unity Console 的调用栈中被隐藏，双击日志时直接定位到调用方。

## 属性

### ColorPalettes

适用条件：`UNITY_6000_4_OR_NEWER` 已定义。

```csharp
public static Dictionary<LogType, Color> ColorPalettes { get; }
```

只读自动属性，在类型首次被访问时完成静态初始化。属性没有 setter，但返回的 `Dictionary<LogType, Color>` 实例本身可变，外部增删或改写键值会直接影响后续 `Log` 调用的取色结果。

| `LogType` 键 | `Color` 值 |
| --- | --- |
| `Error` | `Color.crimson` |
| `Warning` | `Color.coral` |
| `Assert` | `Color.deepPink` |
| `Log` | `Color.cornflowerBlue` |
| `Exception` | `Color.orangeRed` |

### CompatibleColorPalettes

适用条件：所有编译配置。

```csharp
public static Dictionary<LogType, Color> CompatibleColorPalettes { get; }
```

只读自动属性，静态初始化，返回的字典实例同样可变。

| `LogType` 键 | `Color` 值 |
| --- | --- |
| `Error` | `Color.red` |
| `Warning` | `Color.yellow` |
| `Assert` | `Color.red` |
| `Log` | `Color.blue` |
| `Exception` | `Color.red` |

### 两套调色板对照

| `LogType` | `ColorPalettes`（6000.4+） | `CompatibleColorPalettes`（全版本） |
| --- | --- | --- |
| `Error` | `Color.crimson` | `Color.red` |
| `Warning` | `Color.coral` | `Color.yellow` |
| `Assert` | `Color.deepPink` | `Color.red` |
| `Log` | `Color.cornflowerBlue` | `Color.blue` |
| `Exception` | `Color.orangeRed` | `Color.red` |

## 方法

### Log

```csharp
[HideInCallstack]
public static void Log(LogType type, string format, params object[] args)
```

向 Unity 日志系统输出一条经过着色与格式化处理的日志。方法为 `void`，无返回值，无重载。

#### 特性

| 特性 | 生效条件 | 作用 |
| --- | --- | --- |
| `HideInCallstack` | 始终 | 在 Unity Console 调用栈中隐藏本方法帧 |
| `StringFormatMethod("format")` | `JETBRAIN_RIDER` | 告知 JetBrains IDE 将 `format` 视作复合格式字符串进行参数校验与高亮 |

#### 参数

| 参数 | 类型 | 说明 |
| --- | --- | --- |
| `type` | `UnityEngine.LogType` | 日志级别；同时用于写入日志系统、生成级别标签文本、从调色板字典取色 |
| `format` | `string` | 复合格式字符串，遵循 `string.Format` 语法 |
| `args` | `params object[]` | 填充 `format` 中格式项的对象，可省略，也可显式传入数组 |

#### 处理流程

1. 取 `DateTime.UtcNow`，以 `CultureInfo.InvariantCulture` 按 `HH:mm:ss.fff` 格式化，并用 `ColorUtility.ToHtmlStringRGB(Color.gray4)` 的结果包裹为 `<color=#RRGGBB>HH:mm:ss.fff</color>`。
2. 以 `CultureInfo.InvariantCulture` 执行 `string.Format(format, args)` 得到正文。
3. 按编译分支选择调色板，用字典索引器以 `type` 取出 `Color`。
4. 生成级别标签 `<color=#RRGGBB>[类型名]</color>`，其中类型名为 `type.ToString()`。
5. 以 `Debug.unityLogger.Log(type, message)` 输出，`message` 形如 `时间 级别标签 正文`。

#### 输出形态

```
<color=#RRGGBB>14:03:22.147</color> <color=#RRGGBB>[Log]</color> Asset loaded: 12
```

时间戳为 UTC，不是本地时间；时间与正文的格式化均使用固定区域设置，不受 `CultureInfo.CurrentCulture` 影响；颜色值由 `ColorUtility.ToHtmlStringRGB` 转为不含 `#` 的十六进制 RGB 字符串后嵌入富文本标签。

#### 异常

| 异常 | 触发条件 |
| --- | --- |
| `ArgumentNullException` | `format` 为 `null`，或显式传入的 `args` 数组为 `null` |
| `FormatException` | `format` 含无效格式项，或 `args` 数量不足以填充格式项 |
| `KeyNotFoundException` | `type` 不是当前生效调色板中已注册的键 |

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

## 编译分支差异

在 `UNITY_6000_4_OR_NEWER` 未定义的分支中，`Log` 方法体内的取色语句引用标识符 `CompatibleColorPalates`，而公开属性声明为 `CompatibleColorPalettes`。两者拼写不一致，该分支在编译期会报「当前上下文中不存在该名称」的错误。使用低于 Unity 6000.4 的版本时，需先统一该标识符与属性名，才能编译通过。

`UNITY_6000_4_OR_NEWER` 已定义的分支引用 `ColorPalettes`，与属性声明一致，不受此差异影响。
