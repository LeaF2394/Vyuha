# EditorPrefsKey API

## Overview

`TPF.Editor.EditorPrefsKey` is the central holder for Unity `EditorPrefs` key names. **Editor 1.2** adds a second constant, `APP_VERSION`, alongside the original `COMPILE_TIME`. The type only supplies strings; it never reads or writes `EditorPrefs` itself.

| Item | Value |
| --- | --- |
| Namespace | `TPF.Editor` |
| Type | `public static class EditorPrefsKey` |
| Since | 1.0; extended in 1.2 (2026-12-02) |
| License | MIT (source SPDX header) |
| Public members | 2 `public const string` constants |
| Dependencies | None; no `UnityEngine` / `UnityEditor` references |
| Runtime scope | Compile-time constants usable by any referencing code |
| Changelog | [CHANGELOG.md](CHANGELOG.md) |

## Declaration

```csharp
public static class EditorPrefsKey {
    public const string COMPILE_TIME = nameof(COMPILE_TIME);
    public const string APP_VERSION  = nameof(APP_VERSION);
}
```

Static class with no instance/static constructor, no methods, no properties, no events and no non-constant fields.

## Constants

| Constant | Type | Value | Definition | Since | Consumer |
| --- | --- | --- | --- | --- | --- |
| `COMPILE_TIME` | `public const string` | `"COMPILE_TIME"` | `nameof(COMPILE_TIME)` | 1.0 | [`CompilationTime`](CompilationTime.md) — compilation serial |
| `APP_VERSION` | `public const string` | `"APP_VERSION"` | `nameof(APP_VERSION)` | 1.2 | [`VersionControl`](VersionControl.md) — serialized `AppVersion` JSON |

`nameof` captures the identifier text at compile time; renaming the identifier changes the stored key name as well. Because these are `const`, they are inlined into every referencing assembly — changing a value requires recompiling all consumers.

## Storage semantics

`EditorPrefs` is editor-wide preference storage; keys are not isolated per assembly or type.

| Key | Value type | Read | Write | Fallback |
| --- | --- | --- | --- | --- |
| `COMPILE_TIME` | `int` | `EditorPrefs.GetInt(EditorPrefsKey.COMPILE_TIME, 0)` | `EditorPrefs.SetInt(EditorPrefsKey.COMPILE_TIME, serial + 1)` | `0` |
| `APP_VERSION` | `string` (JSON) | `EditorPrefs.GetString(EditorPrefsKey.APP_VERSION, AppVersion.Class.Json())` | `EditorPrefs.SetString(EditorPrefsKey.APP_VERSION, appVersion.Json())` | JSON of the `0.1.0` baseline |

Data survives script domain reloads and editor restarts. The class defines key names only; value types, defaults and increment rules belong to the consumers. See [AppVersion.md](AppVersion.md) for the JSON schema and [VersionControl.md](VersionControl.md) for the update flow.

## Usage

```csharp
using TPF.Editor;
using UnityEditor;

public static class Example {
    public static int NextSerial() {
        int current = EditorPrefs.GetInt(EditorPrefsKey.COMPILE_TIME, 0);
        EditorPrefs.SetInt(EditorPrefsKey.COMPILE_TIME, current + 1);
        return current;
    }

    public static string StoredVersion() =>
        EditorPrefs.GetString(EditorPrefsKey.APP_VERSION, "{}");

    public static void Reset() {
        EditorPrefs.DeleteKey(EditorPrefsKey.COMPILE_TIME);
        EditorPrefs.DeleteKey(EditorPrefsKey.APP_VERSION);
    }
}
```

These examples demonstrate key usage; none of these methods are provided by `EditorPrefsKey` itself.

## Behavior boundaries and risks

| Item | Detail |
| --- | --- |
| Key collisions | Both keys are unprefixed; another plugin using the same name reads/writes the same value |
| `const` inlining | Renaming a key requires a full rebuild of referencing assemblies |
| No delete helper | Reset requires `EditorPrefs.DeleteKey(...)` or an explicit `SetInt` / `SetString` in caller code |
| No type constraint | The strings cannot stop other code from using `SetString` on `COMPILE_TIME` or `SetInt` on `APP_VERSION` |
| Persistence | Values are not cleared by domain reload; `Clear` in [VersionControl](VersionControl.md) resets `APP_VERSION` to the `0.1.0` baseline |
| Nullability | No `#nullable enable`; no nullable annotations |

## History (1.0 → 1.2)

- **1.0:** `COMPILE_TIME` introduced for compilation serial tracking.
- **1.1:** unchanged.
- **1.2:** `APP_VERSION` added to persist the serialized `AppVersion` used by the `TPF/Update` menus.

## Related documentation

- [CompilationTime.md](CompilationTime.md): consumer of `COMPILE_TIME`, including serial increment rules.
- [VersionControl.md](VersionControl.md): consumer of `APP_VERSION`.
- [AppVersion.md](AppVersion.md): JSON schema stored under `APP_VERSION`.
- [CHANGELOG.md](CHANGELOG.md): version history.
