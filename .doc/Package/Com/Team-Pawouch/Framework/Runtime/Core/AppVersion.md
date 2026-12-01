# AppVersion API

## Overview

`TPF.Core.AppVersion` is the concrete version value introduced in **Editor 1.2**. It is an immutable `readonly record struct` implementing [`TPF.Core.Api.IVersion`](IVersion.md). It handles release/snapshot rendering, string parsing, JSON round-tripping and Major/Minor/Patch/Snapshot transitions. The editor menus in [`VersionControl`](VersionControl.md) use it to drive `PlayerSettings.bundleVersion` and to persist version state in `EditorPrefs`.

| Item | Value |
| --- | --- |
| Namespace | `TPF.Core` |
| Type | `[Serializable] public readonly record struct AppVersion(...) : IVersion` |
| Since | 1.2 (2026-12-02) |
| License | MIT (source SPDX header) |
| Implements | [`IVersion`](IVersion.md) |
| Dependencies | `System`, `System.Globalization`, `System.Text.Json`, `TPF.Core.Api` |
| Runtime scope | Runtime-safe; no `UnityEngine` / `UnityEditor` types |
| Changelog | [CHANGELOG.md](CHANGELOG.md) |

## Declaration

```csharp
[Serializable]
public readonly record struct AppVersion(
    int  Major,
    int  Minor,
    int  Patch,
    bool IsSnapshot = false) : IVersion;

public AppVersion(int major, int minor, bool isSnapshot = false)
    : this(major, minor, isSnapshot ? 1 : 0, isSnapshot) { }

public static AppVersion Class { get; } = new(0, 1, 0);
```

As a `record struct`, the type gets value equality over all four components, a generated `Deconstruct`, and `with`-expression copies. The positional properties are get/init, so instances are immutable from ordinary call sites but can be copied with modified fields. `default(AppVersion)` is `0.0.0` (release).

## Constructors and static baseline

| Member | Description |
| --- | --- |
| `AppVersion(int major, int minor, int patch, bool isSnapshot = false)` | Primary constructor. A release value with an explicit patch; `IsSnapshot` defaults to `false`. |
| `AppVersion(int major, int minor, bool isSnapshot = false)` | Convenience constructor. Patch is `1` for snapshots, `0` for releases. |
| `AppVersion.Class` | Static property returning `new AppVersion(0, 1, 0)` — the built-in baseline **0.1.0**. Used as the fallback value and as a convenient factory for `Json()` / `Json(string)` / `Release(string)` / `Snapshot(string)` calls. |

`Class` is a value, not a singleton service: each access returns a copy. It is intentionally the baseline for the `Clear` menu; see [VersionControl.md](VersionControl.md).

## Properties

| Property | Type | Description |
| --- | --- | --- |
| `Major` | `int` | Major number, non-negative when produced by `Parse` |
| `Minor` | `int` | Minor number |
| `Patch` | `int` | Patch / build number |
| `IsSnapshot` | `bool` | Snapshot flag. Affects `ToString()`, `UpdateMajor()` / `UpdateMinor()` default patch and the parser's default patch — **not** the output of `Release()` or `Snapshot()` |

## Methods

### Rendering

| Method | Returns | Output | Notes |
| --- | --- | --- | --- |
| `Release()` | `string` | `{Major}.{Minor}.{Patch}` | Always plain `X.Y.Z`, regardless of `IsSnapshot` |
| `Snapshot()` | `string` | `{Major}.{Minor}-SNAPSHOT-{Patch}` | Always includes the `SNAPSHOT` label, regardless of `IsSnapshot` |
| `ToString()` | `string` | `IsSnapshot ? Snapshot() : Release()` | Override of `ValueType.ToString()` |

### Parsing

| Method | Returns | Description |
| --- | --- | --- |
| `Release(string version)` | `IVersion` | `Parse(version, isSnapshot: false)` |
| `Snapshot(string version)` | `IVersion` | `Parse(version, isSnapshot: true)` |

Both are interface members and therefore return `IVersion`; cast to `AppVersion` when concrete transitions are needed. The parsers ignore the state of the instance they are called on.

### Serialization

| Method | Returns | Description |
| --- | --- | --- |
| `Json()` | `string` | `System.Text.Json` serialization of a private `VersionDto` |
| `Json(string json)` | `IVersion` | Deserialize into `VersionDto` and build a new `AppVersion` |

DTO shape: `private sealed record VersionDto(int Major, int Minor, int Patch, bool Snapshot)`.

```json
{"Major":1,"Minor":2,"Patch":0,"Snapshot":false}
```

Keys are PascalCase; the fourth key is `Snapshot` (mapped to `IsSnapshot`), not `IsSnapshot`. Serialization uses default `JsonSerializer` options. `Json(string)` throws `FormatException("JSON is not a valid version object")` when deserialization yields `null` (e.g. the literal `null`); malformed JSON surfaces as `JsonException` from `System.Text.Json`.

### Transitions

| Method | Result | Example from `1.2.0` |
| --- | --- | --- |
| `Build()` | `this with { Patch = Patch + 1 }` | `1.2.1` |
| `UpdateMinor()` | `Minor + 1`, `Patch = IsSnapshot ? 1 : 0` | `1.3.0` (from a snapshot: `1.3.1`) |
| `UpdateMajor()` | `Major + 1`, `Minor = 0`, `Patch = IsSnapshot ? 1 : 0` | `2.0.0` (from a snapshot: `2.0.1`) |
| `ToSnapshot()` | `IsSnapshot = true`, `Patch = 1` | `1.2-SNAPSHOT-1` |
| `ToRelease()` | `IsSnapshot = false`, `Patch = 0` | `1.2.0` |

All transitions return a **new** `AppVersion`; none mutate the receiver. `ToSnapshot()` / `ToRelease()` are available on the type but are not wired into the 1.2 `TPF/Update` menus, which use `Build()` plus `Release()` / `Snapshot()` instead.

## Parsing grammar

`Parse(string version, bool isSnapshot)` is shared by `Release(string)` and `Snapshot(string)`:

1. `null`, empty or whitespace → `ArgumentException("Version number cannot be empty", nameof(version))`.
2. Default patch is `1` for snapshots, `0` for releases.
3. The marker `-SNAPSHOT` is searched case-insensitively (`OrdinalIgnoreCase`):
   - If found while parsing a **release** (`Release(string)`) → `FormatException("The official version should not have the SNAPSHOT label: {version}")`.
   - If found, the tail after the marker is `TrimStart('-')`; when non-empty it is parsed as the default patch, and the text before the marker becomes the numeric part.
   - If **not** found while parsing a **snapshot**, the string is still accepted: the label is optional for `Snapshot(string)`.
4. The numeric text is split on `.`; **2 or 3** segments are required, otherwise `FormatException("The version format should be X.Y.Z or X.Y-SNAPSHOT-Z, but it is actually: {version}")`.
5. Each segment is parsed with `int.TryParse(..., NumberStyles.None, CultureInfo.InvariantCulture, ...)` and must be `>= 0`; otherwise `FormatException("Version number contains invalid digits '{s}': {raw}")`. `NumberStyles.None` rejects signs, decimals and inner whitespace; leading zeros are accepted.
6. With 2 segments, `Patch` is the default patch; with 3 segments, `Patch` is the third segment.

Accepted examples:

| Input | `Release(string)` | `Snapshot(string)` |
| --- | --- | --- |
| `1.2` | `1.2.0` | `1.2-SNAPSHOT-1` |
| `1.2.3` | `1.2.3` | `1.2-SNAPSHOT-3` |
| `1.2-SNAPSHOT-3` | `FormatException` | `1.2-SNAPSHOT-3` |
| `1.2.3-SNAPSHOT-4` | `FormatException` | `1.2-SNAPSHOT-3` |
| `1` / `1.2.3.4` / `1.-2` / `v1.2` | `FormatException` | `FormatException` |

> **Quirk:** when three numeric segments are present, the `-SNAPSHOT-N` tail is parsed but then overridden by the third segment, so `1.2.3-SNAPSHOT-4` yields patch `3`. Snapshot versions should therefore be written as `X.Y-SNAPSHOT-Z` (two numeric segments).

## Usage

```csharp
using System;
using TPF.Core;

AppVersion v = new(1, 2);                       // 1.2.0, release
string   release  = v.Release();                // "1.2.0"
string   snapshot = v.Snapshot();               // "1.2-SNAPSHOT-0"

AppVersion next  = v.Build();                   // 1.2.1
AppVersion minor = v.UpdateMinor();             // 1.3.0
AppVersion major = v.UpdateMajor();             // 2.0.0

string json = minor.Json();
// {"Major":1,"Minor":3,"Patch":0,"Snapshot":false}
AppVersion restored = (AppVersion)AppVersion.Class.Json(json);

AppVersion snap = (AppVersion)AppVersion.Class.Snapshot("1.2-SNAPSHOT-3");
Console.WriteLine(snap);                        // 1.2-SNAPSHOT-3 (ToString)
```

The interface-returning parsers always need an explicit cast to reach concrete transitions such as `Build()` or `UpdateMinor()`.

## Compile prerequisites and boundaries

| Item | Detail |
| --- | --- |
| `System.Text.Json` | Required at compile and runtime; the assembly must be available to the target Unity/.NET profile |
| Value semantics | `readonly record struct` with value equality including `IsSnapshot`; `[Serializable]` for Unity serialization scenarios |
| No range policy | Any non-negative `int` is accepted; there is no cap, no leading `v`, and no pre-release labels other than `SNAPSHOT` |
| `IsSnapshot` scope | Does not change `Release()` / `Snapshot()` output; only `ToString()`, `Update*()` and parser defaults consult it |
| Interface returns | `Release(string)`, `Snapshot(string)` and `Json(string)` return `IVersion`; casting assumes the result is `AppVersion` |
| Exceptions | `ArgumentException`, `FormatException`, `JsonException` as listed above; no exception is swallowed |
| Baseline | `AppVersion.Class` is `0.1.0`, not `1.2.0`; the `Clear` menu resets to it — see [VersionControl.md](VersionControl.md) |
| Nullability | No `#nullable enable` in this file |

## Related documentation

- [IVersion.md](IVersion.md): the interface this type implements.
- [VersionControl.md](VersionControl.md): editor menus, persistence and build pipeline.
- [EditorPrefsKey.md](EditorPrefsKey.md): `APP_VERSION` key holding the serialized state.
- [CHANGELOG.md](CHANGELOG.md): version history.
