# IVersion API

## Overview

`TPF.Core.Api.IVersion` is the version contract introduced in **Editor 1.2**. It describes a semantic-version-like value through three read-only numeric components, two string renderings, two parsers and a JSON round-trip. The interface is implemented by `TPF.Core.AppVersion` and consumed by `TPF.Editor.VersionControl` through that concrete type.

| Item | Value |
| --- | --- |
| Namespace | `TPF.Core.Api` |
| Type | `public interface IVersion` |
| Since | 1.2 (2026-12-02) |
| License | MIT (source SPDX header) |
| Implementation | [`TPF.Core.AppVersion`](AppVersion.md) |
| Dependencies | None; BCL types only |
| Runtime scope | Runtime-safe; no `UnityEngine` / `UnityEditor` references |
| Changelog | [CHANGELOG.md](CHANGELOG.md) |

## Declaration

```csharp
namespace TPF.Core.Api;

public interface IVersion {
    int Major { get; }
    int Minor { get; }
    int Patch { get; }

    string Release();
    string Snapshot();

    IVersion Release(string version);
    IVersion Snapshot(string version);

    string   Json();
    IVersion Json(string json);
}
```

## Members

| Member | Signature | Returns | Description |
| --- | --- | --- | --- |
| `Major` | `int Major { get; }` | `int` | Major component, getter-only |
| `Minor` | `int Minor { get; }` | `int` | Minor component, getter-only |
| `Patch` | `int Patch { get; }` | `int` | Patch / build component, getter-only |
| `Release()` | `string Release()` | `string` | Release rendering; `X.Y.Z` in the shipped implementation |
| `Snapshot()` | `string Snapshot()` | `string` | Snapshot rendering; `X.Y-SNAPSHOT-Z` in the shipped implementation |
| `Release(string)` | `IVersion Release(string version)` | `IVersion` | Parse `version` as a release value and return a new instance |
| `Snapshot(string)` | `IVersion Snapshot(string version)` | `IVersion` | Parse `version` as a snapshot value and return a new instance |
| `Json()` | `string Json()` | `string` | Serialize the current state |
| `Json(string)` | `IVersion Json(string json)` | `IVersion` | Deserialize `json` and return a new instance |

Two overload pairs share a name but differ in parameters and return type: the parameterless forms produce **strings**, while the `string`-argument forms produce **new `IVersion` instances**. Because the parsers return the interface, callers that need implementation-specific transitions (`Build`, `UpdateMajor`, `ToSnapshot`, …) must cast, exactly as `VersionControl` does.

## Contract notes

- The interface exposes **no `IsSnapshot` flag** and **no mutation methods**. Immutability is a facade guarantee only: `AppVersion` is a `readonly record struct` whose transitions return new values through `with` expressions.
- `ToString()` is not part of the contract; the implementation decides whether it renders a release or a snapshot string.
- Parsing strictness, accepted grammar, JSON schema and exception types are implementation-defined. See [AppVersion.md](AppVersion.md) for the shipped behavior.
- `Json()` / `Json(string)` are expected to round-trip all state needed to reconstruct the value; invalid input should surface as an exception rather than a silent default.

## Usage

```csharp
using TPF.Core;
using TPF.Core.Api;

IVersion current  = AppVersion.Class;               // baseline 0.1.0
IVersion parsed   = AppVersion.Class.Release("1.2");
string   text     = parsed.Release();               // "1.2.0"

IVersion snap     = AppVersion.Class.Snapshot("1.2-SNAPSHOT-3");
string   snapText = snap.Snapshot();                // "1.2-SNAPSHOT-3"

string   json     = parsed.Json();                  // {"Major":1,"Minor":2,"Patch":0,"Snapshot":false}
IVersion restored = AppVersion.Class.Json(json);

// Implementation-specific transitions require a cast:
AppVersion bumped = ((AppVersion)restored).UpdateMinor();
```

`AppVersion.Class` is a static factory/baseline on the concrete type. Starting a parse from any other instance works equally well: the parser reads only the supplied string, never the instance state.

## Compile prerequisites and boundaries

| Item | Detail |
| --- | --- |
| Assembly | Pure BCL; can live in a runtime assembly |
| Unity dependency | None at the interface level; the 1.2 editor tooling that consumes it requires Unity 6000.4+ (see [EditorIO.md](EditorIO.md)) |
| Nullability | No `?` annotations and no `#nullable enable` in this file |
| Error handling | Not specified by the interface; `AppVersion` raises `ArgumentException`, `FormatException` or `JsonException` |
| Thread safety | Not specified; the shipped implementation is an immutable value type |
| Extensibility | Any type implementing the interface can be substituted, but `VersionControl` hard-casts to `AppVersion` and therefore only supports that implementation |

## Related documentation

- [AppVersion.md](AppVersion.md): concrete implementation, parsing grammar, transitions and JSON schema.
- [VersionControl.md](VersionControl.md): editor menus that persist and consume `IVersion` values.
- [EditorPrefsKey.md](EditorPrefsKey.md): `APP_VERSION` key used for persistence.
- [CHANGELOG.md](CHANGELOG.md): version history.
