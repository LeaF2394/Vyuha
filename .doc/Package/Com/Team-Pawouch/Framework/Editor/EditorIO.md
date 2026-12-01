# EditorIO API

## Overview

`TPF.Editor.EditorIO` is a static logging helper that wraps `Debug.unityLogger`. Each call produces a rich-text message made of a UTC timestamp, a level-colored `[LogType]` tag and a formatted body, then hands it to Unity's logger with the original `LogType`. In **Editor 1.2** the entire type is wrapped in `#if UNITY_6000_4_OR_NEWER`, and only one color palette remains.

| Item | Value |
| --- | --- |
| Namespace | `TPF.Editor` |
| Type | `public static class EditorIO` |
| Since | 1.0; refreshed in 1.2 (2026-12-02) |
| License | MIT (source SPDX header) |
| Dependencies | `UnityEngine` (`LogType`, `Color`, `ColorUtility`, `Debug`, `HideInCallstack`), `JetBrains.Annotations` |
| Conditional symbols | `JETBRAIN_RIDER` (defined at the top of this file), `UNITY_6000_4_OR_NEWER` (from Unity) |
| Minimum Unity | **6000.4+** — the type does not exist on older versions |
| Changelog | [CHANGELOG.md](CHANGELOG.md) |

## Conditional compilation

```csharp
#define JETBRAIN_RIDER
...
#if JETBRAIN_RIDER
using JetBrains.Annotations;
#endif
...
#if UNITY_6000_4_OR_NEWER
public static class EditorIO { ... }
#endif
```

| Symbol | Source | Effect in this file |
| --- | --- | --- |
| `JETBRAIN_RIDER` | File-level `#define`, always effective | `using JetBrains.Annotations;` and `[StringFormatMethod("format")]` always compile |
| `UNITY_6000_4_OR_NEWER` | Unity build environment | When defined, `EditorIO` is compiled with `ColorPalettes`; when **not** defined, the type is absent entirely |

A C# `#define` is file-scoped: `CompilationTime.cs` defines the same symbol independently, and the two definitions do not propagate. Because `JETBRAIN_RIDER` is always defined here, the `JetBrains.Annotations` assembly is a real compile-time dependency.

`[HideInCallstack]` is applied unconditionally and hides `EditorIO.Log` from the Console call stack, so double-clicking a log jumps to the caller.

## Property

### ColorPalettes

Available only when `UNITY_6000_4_OR_NEWER` is defined — i.e. in every configuration where `EditorIO` exists.

```csharp
public static Dictionary<LogType, Color> ColorPalettes { get; }
```

A get-only auto-property initialized on first type access. The returned dictionary is **mutable**: adding, removing or overwriting entries changes the colors used by subsequent `Log` calls.

| `LogType` | `Color` |
| --- | --- |
| `Error` | `Color.crimson` |
| `Warning` | `Color.coral` |
| `Assert` | `Color.deepPink` |
| `Log` | `Color.cornflowerBlue` |
| `Exception` | `Color.orangeRed` |

## Method

### Log

```csharp
[StringFormatMethod("format")]
[HideInCallstack]
public static void Log(LogType type, string format, params object[] args)
```

Outputs one colored, formatted log entry. Returns `void`; there is no overload.

| Parameter | Type | Description |
| --- | --- | --- |
| `type` | `UnityEngine.LogType` | Log level; also selects the palette color and the level tag text |
| `format` | `string` | Composite format string, `string.Format` syntax |
| `args` | `params object[]` | Format arguments; may be omitted or passed as an explicit array |

#### Processing order

1. `DateTime.UtcNow` formatted as `HH:mm:ss.fff` with `CultureInfo.InvariantCulture`, wrapped in `<color=#RRGGBB>…</color>` using `ColorUtility.ToHtmlStringRGB(Color.gray4)`.
2. `string.Format(CultureInfo.InvariantCulture, format, args)` produces the body.
3. `ColorPalettes[type]` supplies the level color.
4. Level tag `<color=#RRGGBB>[{type}]</color>` is built from `type.ToString()`.
5. `Debug.unityLogger.Log(type, $"{time} {lvl} {formatted}")`.

#### Output shape

```
<color=#RRGGBB>14:03:22.147</color> <color=#RRGGBB>[Log]</color> Asset loaded: 12
```

The timestamp is **UTC**, not local time. Both timestamp and body use invariant culture, so decimal separators are stable. Callers may embed their own `<color>` tags in `format`; they coexist with the generated ones — [CompilationTime](CompilationTime.md) does exactly this.

#### Exceptions

| Exception | Trigger |
| --- | --- |
| `ArgumentNullException` | `format` is `null`, or an explicitly passed `args` array is `null` |
| `FormatException` | Invalid format item, or too few arguments |
| `KeyNotFoundException` | `type` is not a registered key in `ColorPalettes` |

## Usage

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

## History (1.0 → 1.2)

- **1.0 / 1.1:** two palettes — `ColorPalettes` for `UNITY_6000_4_OR_NEWER` and `CompatibleColorPalettes` for older Unity. The legacy branch referenced a misspelled `CompatibleColorPalates`, which made sub-6000.4 builds fail to compile.
- **1.1:** a file-level `#define JETBRAIN_RIDER` was added and the file-level `#nullable enable` was removed; logs in `CompilationTime` gained rich-text coloring.
- **1.2:** the legacy palette and branch were removed and the whole type was gated behind `UNITY_6000_4_OR_NEWER`. The typo disappears with the branch, but support for older Unity versions is dropped instead of fixed. `ColorPalettes`, the `Log` signature and the output flow are otherwise unchanged.

## Compile prerequisites and boundaries

| Item | Detail |
| --- | --- |
| Unity 6000.4+ | Below that version `TPF.Editor.EditorIO` is not compiled; every consumer (`CompilationTime`, `VersionControl`) fails with a missing-type error |
| `JetBrains.Annotations` | Must be referenced, otherwise `using` and `[StringFormatMethod]` fail to resolve |
| Named colors | `Color.gray4`, `crimson`, `coral`, `deepPink`, `cornflowerBlue`, `orangeRed`, plus `softYellow` / `crimson` used by callers, must be provided by the project/Unity version and accepted by `ColorUtility.ToHtmlStringRGB` |
| Nullability | No `#nullable enable` and no `?` annotations in this file |
| Palette mutability | External mutation of `ColorPalettes` is unguarded and not synchronized |
| Culture | Invariant only; no local-time or localized number formatting |

## Related documentation

- [CompilationTime.md](CompilationTime.md): call site that nests its own `<color>` tags in the body.
- [VersionControl.md](VersionControl.md): build/reset logging in 1.2.
- [EditorPrefsKey.md](EditorPrefsKey.md): `EditorPrefs` key constants.
- [CHANGELOG.md](CHANGELOG.md): version history.
