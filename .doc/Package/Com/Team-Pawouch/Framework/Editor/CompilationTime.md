# CompilationTime API

## Overview

`TPF.Editor.CompilationTime` measures the duration of every script compilation in the Unity editor and maintains a monotonically increasing compilation serial in `EditorPrefs`. The type is `[InitializeOnLoad]`: its static constructor subscribes to compilation events automatically, so no startup code is needed. In **Editor 1.2** the source is unchanged from 1.1; only the version label and the platform requirement (via `EditorIO`) are updated.

| Item | Value |
| --- | --- |
| Namespace | `TPF.Editor` |
| Type | `[InitializeOnLoad] public static class CompilationTime` |
| Since | 1.0; last changed in 1.1 (2026-12-02), unchanged in 1.2 |
| License | MIT (source SPDX header) |
| Dependencies | `UnityEditor`, `UnityEditor.Compilation`, `UnityEngine`, `System.Diagnostics`, `System.Collections.Generic` |
| In-project dependencies | [`EditorIO.Log`](EditorIO.md), [`EditorPrefsKey.COMPILE_TIME`](EditorPrefsKey.md) |
| Runtime scope | Editor only; static, event-driven, not a `MonoBehaviour` |
| Minimum Unity | 6000.4+ (transitively via `EditorIO`) |
| Changelog | [CHANGELOG.md](CHANGELOG.md) |

## Declaration and conditional symbols

```csharp
[InitializeOnLoad]
public static class CompilationTime
```

`InitializeOnLoad` runs the static constructor after editor load and after every domain reload. The constructor performs `-=` before `+=` on both events, so repeated reloads do not accumulate duplicate subscriptions.

The file defines `#define JETBRAIN_RIDER` at the top. C# `#define` is file-scoped; this file contains no `#if JETBRAIN_RIDER` branch and does not use `JetBrains.Annotations`, so the definition has no effect here. `EditorIO.cs` defines the same symbol independently for its `[StringFormatMethod]` attribute.

## Public surface

The type exposes **no public methods, properties, fields or events**. There is no manual start/stop, query, reset or unsubscribe API. Behavior is triggered by Unity compilation events; output goes to the Console through `EditorIO.Log`, and the serial is persisted in `EditorPrefs`.

## Internal state

Listed for behavior explanation only — none of these are callable API.

| Member | Type | Description |
| --- | --- | --- |
| `TimeRecord` | `private class` | One compilation record: `int Serial { get; }` and `Stopwatch? Watch { get; set; }` |
| `_records` | `static readonly Dictionary<object, TimeRecord>` | Maps the event object passed by Unity from `compilationStarted` to `compilationFinished` |
| `_lock` | `static readonly object` | Serializes access to `_records` and `EditorPrefs` |

`_records` is in-memory static state and is recreated on domain reload; unfinished records do not survive it. Keys use default `object` equality, so correct pairing requires the same object reference for both callbacks of one compilation.

## Event subscriptions

| Unity event | Handler | Timing |
| --- | --- | --- |
| `CompilationPipeline.compilationStarted` | `Started(object obj)` | A script compilation begins |
| `CompilationPipeline.compilationFinished` | `Stopped(object obj)` | A script compilation ends |

Both handlers are `private static void` and do all work inside `lock (_lock)`.

### Started

1. `EditorPrefs.GetInt(EditorPrefsKey.COMPILE_TIME, 0)` reads the current serial (defaults to `0`).
2. `_records.Add(obj, new TimeRecord(serial, Stopwatch.StartNew()))` starts timing.
3. Logs `Compiler: Start <color=#{0}>#{1}</color>` with the `Color.softYellow` hex string.

`Add` (rather than an indexer) means a second `Started` for the same unfinished `obj` throws `ArgumentException`.

### Stopped

| Condition | Behavior | Increments serial? |
| --- | --- | --- |
| `obj` not found, or `record == null` | `LogType.Warning`: `Compiler: Finish but <color=#{0}>REFERENCE MISSING</color>` (`Color.crimson`); return | No |
| `record.Watch == null` | `LogType.Error`: `Compiler: Invalid Task <color=#{0}>#{1}</color>`; remove record; return | No |
| Normal hit | Stop watch → read elapsed → clear record → persist serial → log completion | Yes |

Normal order: `Watch.Stop()` → read `TotalSeconds` / `TotalMilliseconds` → `Watch.Reset()` and set `Watch = null` → `_records.Remove(obj)` → `EditorPrefs.SetInt(COMPILE_TIME, serial + 1)` → emit the finish log. `Reset()` and nulling happen before removal and have no effect on externally visible behavior.

## Log output

| Scenario | Level | Format string | Arguments |
| --- | --- | --- | --- |
| Start | `Log` | `Compiler: Start <color=#{0}>#{1}</color>` | `softYellow` hex, `serial` |
| Missing pairing | `Warning` | `Compiler: Finish but <color=#{0}>REFERENCE MISSING</color>` | `crimson` hex |
| Invalid timer | `Error` | `Compiler: Invalid Task <color=#{0}>#{1}</color>` | `softYellow` hex, `record.Serial` |
| Finish | `Log` | `Compiler: Finish <color=#{0}>#{1}</color>. DUR: <color=#{0}>{2:F2} s</color> (<color=#{0}>{3:F3} ms</color>)` | `softYellow` hex, `serial`, seconds, milliseconds |

Since 1.1, serials and durations are wrapped in `<color=#RRGGBB>…</color>`; the color string is computed once and passed as `args[0]`, reused by repeating `{0}` (four times in the finish format). `EditorIO.Log` prepends its own UTC timestamp and level tag, and formats with `CultureInfo.InvariantCulture`, so `F2` / `F3` always use `.` as the decimal separator.

```
Compiler: Start <color=#RRGGBB>#0</color>
Compiler: Finish <color=#RRGGBB>#0</color>. DUR: <color=#RRGGBB>2.41 s</color> (<color=#RRGGBB>2413.572 ms</color>)
```

## Serial semantics

| Item | Rule |
| --- | --- |
| Storage | `EditorPrefs` under `EditorPrefsKey.COMPILE_TIME`, `int` |
| Initial value | `0` when the key is absent; first compilation is `#0` |
| Increment | Only on the normal `Stopped` branch (`serial + 1`) |
| No increment | `REFERENCE MISSING` and `Invalid Task` branches reuse the same serial next time |
| Lifetime | Persists across domain reloads and editor restarts; counts successfully paired compilations, not compilation triggers |

## Usage

No caller code is needed. Place the file in an editor assembly; after a domain reload the static constructor subscribes, and every compilation prints start/finish lines with the elapsed time. All four `EditorIO.Log` calls depend on the `Log(LogType, string, params object[])` signature:

```csharp
EditorIO.Log(LogType.Log, "Compiler: Start <color=#{0}>#{1}</color>",
             ColorUtility.ToHtmlStringRGB(Color.softYellow), serial);
```

## Compile prerequisites and boundaries

| Item | Detail |
| --- | --- |
| Unity version | Requires `EditorIO`, which is compiled only under `UNITY_6000_4_OR_NEWER`; older Unity fails with a missing type |
| Nullable annotations | `Stopwatch?` / `TimeRecord?` appear without `#nullable enable`; C# 8+ projects may emit CS8632 warnings (not errors) |
| Named colors | `Color.softYellow`, `Color.crimson` and `Color.gray4` must be available to `ColorUtility.ToHtmlStringRGB` |
| Domain reload | `_records` is cleared; a finish callback arriving afterwards takes the `REFERENCE MISSING` warning path |
| Duplicate start | Consecutive `Started` for the same `obj` throws `ArgumentException` from `Dictionary.Add` |
| Key conflicts | `COMPILE_TIME` is an unprefixed global key; see [EditorPrefsKey.md](EditorPrefsKey.md) |
| Thread safety | Only the two internal callbacks are serialized by `_lock`; external concurrent `EditorPrefs` access is not covered |

## History (1.0 → 1.2)

- **1.0:** initial implementation with plain-text serials and durations.
- **1.1:** rich-text coloring of serials and durations; parameter indices shifted by one (`{0}` became the color).
- **1.2:** source unchanged; documentation refreshed to English and to the 6000.4+ requirement.

## Related documentation

- [EditorIO.md](EditorIO.md): log formatting, palette and conditional compilation.
- [EditorPrefsKey.md](EditorPrefsKey.md): `COMPILE_TIME` key definition and storage semantics.
- [VersionControl.md](VersionControl.md): 1.2 version/build menus.
- [CHANGELOG.md](CHANGELOG.md): version history.
