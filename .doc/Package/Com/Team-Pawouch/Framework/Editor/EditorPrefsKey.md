# EditorPrefsKey API 文档

## 概述

`TPF.Editor.EditorPrefsKey` 是集中存放 Unity `EditorPrefs` 键名的静态常量类。当前版本仅定义一个常量 `COMPILE_TIME`，供编译耗时统计模块持久化编译序号使用。类型本身不读写 `EditorPrefs`，只提供键名字符串。1.1 未修改本类型，文档按当前源码核对，仅更新版本标注与交叉引用。

| 项目 | 内容 |
| --- | --- |
| 命名空间 | `TPF.Editor` |
| 类型 | `public static class EditorPrefsKey` |
| 适用版本 | Editor 1.1（2026/12/2），自 1.0 起未改动 |
| 许可证 | MIT（源文件 SPDX 标识） |
| 公开成员数 | 1 个 `public const string` 常量 |
| 依赖 | 仅 `System` 隐式基础类型；不依赖 `UnityEngine` / `UnityEditor` |
| 主要使用方 | `CompilationTime`（见 [CompilationTime.md](CompilationTime.md)） |
| 运行范围 | 编译期常量，可用于编辑器代码与程序集内任意引用方 |
| 变更记录 | 见 [CHANGELOG.md](CHANGELOG.md) |

## 类型声明

```csharp
public static class EditorPrefsKey
```

静态类，无实例构造、无静态构造函数、无方法、无属性、无事件、无非常量字段。类本身不会被实例化，也不产生运行时状态。

## 公开成员

| 常量 | 类型 | 值 | 定义式 |
| --- | --- | --- | --- |
| `COMPILE_TIME` | `public const string` | `"COMPILE_TIME"` | `nameof(COMPILE_TIME)` |

### COMPILE_TIME

```csharp
public const string COMPILE_TIME = nameof(COMPILE_TIME);
```

| 项目 | 说明 |
| --- | --- |
| 取值方式 | `nameof(COMPILE_TIME)` 在编译期取得标识符文本，结果等同于字面量 `"COMPILE_TIME"`，重命名标识符时值会同步变化 |
| 常量性质 | `const` 字段在编译期内联到每个引用方，访问 `EditorPrefsKey.COMPILE_TIME` 不会产生字段读取或类型初始化 |
| 修改影响 | 修改常量值后，所有引用方必须重新编译才会生效；仅替换定义方程序集可能导致旧值继续被使用 |
| 用途 | 作为 `EditorPrefs` 的键，存储一个 `int` 类型的编译序号 |
| 值类型约定 | 本类只定义键名，不定义值类型；当前使用方以 `GetInt` / `SetInt` 读写 `int` |

## 存储语义

`EditorPrefs` 是编辑器级偏好存储，键名在编辑器范围内全局有效，不按程序集或类型自动隔离。本常量没有命名空间、项目或模块前缀，因此任何代码使用同名键都会读写同一份数据。

| 操作 | 使用方实际调用 |
| --- | --- |
| 读取序号 | `EditorPrefs.GetInt(EditorPrefsKey.COMPILE_TIME, 0)` |
| 写入序号 | `EditorPrefs.SetInt(EditorPrefsKey.COMPILE_TIME, serial + 1)` |

数据不随脚本域重载、编辑器重启而清空。键不存在时 `GetInt` 带回退值 `0`，因此首次编译从 `#0` 起算。序号的分支递增规则、未配对时不写回等行为，属于使用方逻辑，见 [CompilationTime.md](CompilationTime.md)。

## 行为边界与风险

| 事项 | 说明 |
| --- | --- |
| 键名冲突 | `COMPILE_TIME` 为无前缀裸键，若其他插件或模块使用同名键，会共享同一份值，序号可能被外部改写 |
| `const` 内联 | 值在编译期固化到引用方，改键名后需全量重编译引用程序集 |
| 无删除能力 | 本类不提供清除键的方法；如需重置，由调用方执行 `EditorPrefs.DeleteKey(EditorPrefsKey.COMPILE_TIME)` 或 `EditorPrefs.SetInt(EditorPrefsKey.COMPILE_TIME, 0)` |
| 无类型约束 | 常量只是字符串，不能阻止其他代码用 `SetString` 等不同类型写入同名键 |
| 可空上下文 | 本文件与同版本其他源文件均未声明 `#nullable enable`；类内不含可空引用类型注解，因此无相关告警 |

## 使用示例

```csharp
using TPF.Editor;
using UnityEditor;

public static class Example {
	public static int Next() {
		int current = EditorPrefs.GetInt(EditorPrefsKey.COMPILE_TIME, 0);
		EditorPrefs.SetInt(EditorPrefsKey.COMPILE_TIME, current + 1);
		return current;
	}

	public static void Reset() {
		EditorPrefs.DeleteKey(EditorPrefsKey.COMPILE_TIME);
	}
}
```

示例仅演示键的读写与清理方式，不是 `EditorPrefsKey` 自身提供的 API。

## 相关文档

- [CompilationTime.md](CompilationTime.md)：该键的实际使用方，含编译事件订阅、计时流程与序号递增条件。
- [EditorIO.md](EditorIO.md)：编译日志的输出封装，与本类无直接依赖，同属 `TPF.Editor` 命名空间。
- [BundleBuilder.md](BundleBuilder.md)：1.1 新增的占位类，与本类无依赖。
- [CHANGELOG.md](CHANGELOG.md)：1.0 / 1.1 版本变更记录。
