# BundleBuilder API 文档

## 概述

`TPF.Editor.BundleBuilder` 是 Editor 1.1 新增的公开类。当前版本为 **空实现**：类体内只有空白字符，没有字段、属性、方法、事件、嵌套类型、特性，也没有
`using` 指令。本页按源码如实记录其可见面与编译前提，不对未来功能作承诺。

| 项目        | 内容                                          |
|-------------|-----------------------------------------------|
| 命名空间    | `TPF.Editor`                                  |
| 类型        | `public class BundleBuilder`                  |
| 适用版本    | Editor 1.1（2026/12/2）新增                   |
| 许可证      | MIT（源文件 SPDX 标识）                       |
| 基类        | 未显式声明，隐式继承 `System.Object`          |
| 接口 / 特性 | 无                                            |
| 依赖        | 无 `using`；仅隐式依赖基础类型库              |
| 可空上下文  | 未声明 `#nullable enable`，类内无可空引用注解 |
| 变更记录    | 见 [CHANGELOG.md](CHANGELOG.md)               |

## 类型声明

```csharp
namespace TPF.Editor {
	public class BundleBuilder {
		
	}
}
```

## 公开成员

源码中没有显式声明任何成员。编译器会为该类生成一个默认的 `public` 无参构造函数（类本身是 `public` 且未声明任何构造函数），因此：

| 成员              | 来源       | 说明                                           |
|-------------------|------------|------------------------------------------------|
| `BundleBuilder()` | 编译器生成 | `public` 无参构造函数，可被调用方 `new` 实例化 |

除此之外，公开成员仅包含从 `System.Object` 继承的 `ToString()`、`Equals(object)`、`GetHashCode()`、`GetType()`。

## 类型特征

| 特征                    | 状态 | 影响                                                                           |
|-------------------------|------|--------------------------------------------------------------------------------|
| 非 `static`             | 是   | 可实例化、可声明该类型的变量与字段                                             |
| 非 `sealed`             | 是   | 可被继承；派生类可访问编译器生成的基类构造函数                                 |
| 非 `abstract`           | 是   | 可直接 `new BundleBuilder()`                                                   |
| 无 `[InitializeOnLoad]` | 是   | 编辑器加载时不会自动触发任何行为                                               |
| 空实现                  | 是   | 构造实例不产生副作用：不订阅事件、不读写 `EditorPrefs`、不输出日志、不访问资源 |

命名暗示后续可能承载构建相关逻辑，但当前源码未包含任何实现，调用方不应依赖其具备构建能力。

## 使用示例

```csharp
using TPF.Editor;

public static class Example {
	public static void Run() {
		BundleBuilder builder = new BundleBuilder();
	}
}
```

示例只演示类型可实例化。当前版本下 `builder` 没有任何可调用的自定义成员，实例创建后不会改变编辑器状态。

## 编译前提与行为边界

| 事项                  | 说明                                                                                                                                                     |
|-----------------------|----------------------------------------------------------------------------------------------------------------------------------------------------------|
| 程序集位置            | 文件本身不引用 `UnityEditor` / `UnityEngine`，放于 Editor 目录下的程序集即可编译；按命名空间归属，仍属编辑器工具集                                       |
| 与 1.1 其他模块的关系 | 不调用 `EditorIO.Log`、不访问 `EditorPrefsKey.COMPILE_TIME`、与 `CompilationTime` 无交互，因此不受 [EditorIO.md](EditorIO.md) 中低版本分支拼写问题的影响 |
| 可空注解              | 无 `?` 注解，不触发 CS8632 警告                                                                                                                          |
| 空类告警              | 部分静态分析器可能对空类给出提示，属于分析器规则而非编译错误                                                                                             |

## 相关文档

- [EditorIO.md](EditorIO.md)：编辑器日志输出封装。
- [CompilationTime.md](CompilationTime.md)：编译耗时统计与序号维护。
- [EditorPrefsKey.md](EditorPrefsKey.md)：`EditorPrefs` 键名常量。
- [CHANGELOG.md](CHANGELOG.md)：1.0 / 1.1 版本变更记录。
