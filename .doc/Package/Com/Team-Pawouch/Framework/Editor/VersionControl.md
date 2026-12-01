# VersionControl API

## Overview

`TPF.Editor.VersionControl` is the editor-side version and build tooling introduced in **Editor 1.2**. It exposes a `TPF/Update` menu for bumping, resetting and building the application version, and an internal `VersionBuildController` that performs a Unity player build into a version/platform-scoped output directory. Version state lives in two places: `EditorPrefs` (serialized [`AppVersion`](AppVersion.md)) and `PlayerSettings.bundleVersion` (the displayed version string).

| Item | Value |
| --- | --- |
| Namespace | `TPF.Editor` |
| Public type | `public static class VersionControl` |
| Internal type | `internal static class VersionBuildController` |
| Since | 1.2 (2026-12-02) |
| License | MIT (source SPDX header) |
| Dependencies | `UnityEditor`, `UnityEditor.Build.Reporting`, `UnityEditor.SceneManagement`, `UnityEngine`, `TPF.Core`, `TPF.Editor.EditorIO` |
| Runtime scope | Editor only (`MenuItem`, `EditorPrefs`, `PlayerSettings`, `BuildPipeline`) |
| Minimum Unity | 6000.4+ (transitively, via [EditorIO](EditorIO.md)) |
| Changelog | [CHANGELOG.md](CHANGELOG.md) |

## Menu items

| Menu item | Priority | Method | Effect |
| --- | --- | --- | --- |
| `TPF/Update/Build` | 1 | `Build()` | Calls `VersionBuildController.Build()` to produce a player build |
| `TPF/Update/Major` | 2 | `Major()` | `UpdateMajor()` then write `Release()` to `bundleVersion` |
| `TPF/Update/Minor` | 3 | `Minor()` | `UpdateMinor()` then write `Release()` to `bundleVersion` |
| `TPF/Update/Patch` | 4 | `Patch()` | `Build()` transition (`Patch + 1`) then write `Release()` |
| `TPF/Update/Snapshot` | 5 | `Snapshot()` | `Build()` transition then write `Snapshot()` (`X.Y-SNAPSHOT-Z`) |
| `TPF/Update/Clear` | 6 | `Clear()` | Reset both stores to the `AppVersion.Class` baseline |

All six methods are `public static void` and can also be invoked from other editor scripts. `Build()` simply delegates; the other five are menu-driven wrappers around private helpers.

## State model

| Store | Key / setting | Content | Read / write |
| --- | --- | --- | --- |
| `EditorPrefs` | [`EditorPrefsKey.APP_VERSION`](EditorPrefsKey.md) | JSON produced by `AppVersion.Json()` | `GetString` / `SetString` |
| Player settings | `PlayerSettings.bundleVersion` | Display version string | direct property access |

The `EditorPrefs` value is the source of truth for transitions; `bundleVersion` is the rendered output consumed by the build. Neither is validated against the other.

## Clear()

```csharp
[MenuItem("TPF/Update/Clear", priority = 6)]
public static void Clear() {
    EditorPrefs.SetString(EditorPrefsKey.APP_VERSION, AppVersion.Class.Json());
    string raw     = PlayerSettings.bundleVersion;
    string version = AppVersion.Class.Release();   // "0.1.0"
    PlayerSettings.bundleVersion = version;
    EditorIO.Log(LogType.Log, "BUILD: Application has reset from {0} to {1}", raw, version);
}
```

`Clear()` resets to the built-in baseline **`0.1.0`** (`AppVersion.Class`), not to `1.2.0`. Projects that manage `bundleVersion` themselves should treat `Clear` as a "back to baseline" command, not as "restore the released version".

## Update flow

`UpdateInternal(BuildLevel level)` is shared by Major / Minor / Patch / Snapshot:

1. Read `EditorPrefsKey.APP_VERSION` with `AppVersion.Class.Json()` as fallback.
2. Deserialize and cast: `(AppVersion)AppVersion.Class.Json(json)`.
3. Capture the current `PlayerSettings.bundleVersion` as `raw`.
4. Apply the transition and pick the rendering:

| Level | Transition | `bundleVersion` written |
| --- | --- | --- |
| `MAJOR` | `UpdateMajor()` | `Release()` → `X.0.Z` |
| `MINOR` | `UpdateMinor()` | `Release()` → `X.Y.Z` |
| `PATCH` | `Build()` | `Release()` → `X.Y.(Z+1)` |
| `SNAPSHOT` | `Build()` | `Snapshot()` → `X.Y-SNAPSHOT-(Z+1)` |

5. Write `bundleVersion`, persist the updated `AppVersion.Json()` to `EditorPrefs`.
6. Log `BUILD: Application has updated from {0} to {1}`.

`default` in the switch throws `ArgumentOutOfRangeException(nameof(level), level, null)`; this is unreachable from the menu.

> **Behavior boundary:** the `Snapshot` menu writes a `X.Y-SNAPSHOT-Z` string to `bundleVersion`, but the persisted `AppVersion` still carries the previous `IsSnapshot` value (`Build()` only increments `Patch`). The next Major/Minor/Patch command renders `Release()` regardless. `IsSnapshot` mainly influences `ToString()` and the parser defaults, so menu-driven snapshot state is a display convention rather than a persisted flag.

## Build pipeline (VersionBuildController)

`VersionBuildController.Build()` is `internal`; it is reachable only through `VersionControl.Build()` / the menu.

### Output layout

```
<project root>/Build/<product>/Versions/<bundleVersion>-<platformCode>/
```

- `<project root>` = `Path.GetFullPath(Path.Combine(Application.dataPath, ".."))`.
- `<product>` and `<bundleVersion>` are passed through `SafeSegment()`: blank/whitespace becomes `App`; invalid filename characters plus `/` and `\` become `_`.
- `Directory.CreateDirectory(dir)` is called before the build.

| Active build target | Platform code | Output path |
| --- | --- | --- |
| `StandaloneWindows64` | `64` | `<dir>/<product>.exe` |
| `StandaloneWindows` | `8086` | `<dir>/<product>.exe` |
| `Android` | `ANDROID` | `<dir>/<product>.apk` |
| `iOS` | `IOS` | `<dir>` (directory) |
| Any other target | `target.ToString().ToLowerInvariant()` | `<dir>/<product>` |

### Steps

1. Collect **enabled** scenes from `EditorBuildSettings.scenes` (`Where(s => s.enabled).Select(s => s.path)`).
2. If none, log `LogType.Error` (`BUILD: No enabled scenes in Build Settings, abort. VER={0} PLAT={1}`) and return — no build is attempted.
3. `EditorSceneManager.SaveOpenScenes()`.
4. Log the start line with `VER`, `PLAT`, `TARGET` and output directory.
5. Build with `BuildPlayerOptions { scenes, locationPathName, target, targetGroup = BuildPipeline.GetBuildTargetGroup(target), options = BuildOptions.None }`.
6. Inspect `BuildReport.summary`:
   - `BuildResult.Succeeded` → log `BUILD: succeeded  VER=… PLAT=… size=… time=…` plus output path.
   - otherwise → log `LogType.Error` with `result`, `totalErrors`, `totalWarnings` and output path.

All log lines go through [`EditorIO.Log`](EditorIO.md) and therefore carry the UTC timestamp and level tag.

## Log messages

| Scenario | Level | Format |
| --- | --- | --- |
| Reset | `Log` | `BUILD: Application has reset from {0} to {1}` |
| Bump | `Log` | `BUILD: Application has updated from {0} to {1}` |
| Build start | `Log` | `BUILD: start  VER={0} PLAT={1} TARGET={2}\n       output={3}` |
| No enabled scenes | `Error` | `BUILD: No enabled scenes in Build Settings, abort. VER={0} PLAT={1}` |
| Build succeeded | `Log` | `BUILD: succeeded  VER={0} PLAT={1} size={2} time={3}\n       output={4}` |
| Build failed | `Error` | `BUILD: {0}  VER={1} PLAT={2} errors={3} warnings={4}\n       output={5}` |

## Usage

Menu-driven, no caller code required:

```
TPF/Update/Minor      → bundleVersion 1.3.0
TPF/Update/Snapshot   → bundleVersion 1.3-SNAPSHOT-1
TPF/Update/Build      → Build/<product>/Versions/1.3-SNAPSHOT-1-64/...
TPF/Update/Clear      → bundleVersion 0.1.0, EditorPrefs reset
```

Programmatic equivalent from an editor script:

```csharp
using TPF.Editor;
using UnityEditor;

public static class Example {
    public static void BumpAndBuild() {
        VersionControl.Minor();
        VersionControl.Build();
        string current = PlayerSettings.bundleVersion;
    }
}
```

## Compile prerequisites and boundaries

| Item | Detail |
| --- | --- |
| Editor assembly | Requires `UnityEditor` namespaces; must live under an `Editor` folder or editor-only assembly |
| Unity version | `EditorIO` is compiled only under `UNITY_6000_4_OR_NEWER`; on older Unity the type is missing and this file fails to compile |
| Synchronous build | `Build()` blocks the editor until `BuildPipeline.BuildPlayer` returns; long builds are not backgrounded |
| State integrity | Invalid JSON in `APP_VERSION` raises `JsonException` / `FormatException`; the cast assumes the parser produced `AppVersion` |
| Key collisions | `APP_VERSION` is an unprefixed `EditorPrefs` key; other modules using the same key share the value |
| Build options | Hard-coded `BuildOptions.None`; no development build, clean build, compression or scripting-backend overrides |
| Scenes | Only enabled Build Settings scenes; scenes are saved before building; no scene validation beyond the empty check |
| Platform codes | Custom/unlisted targets fall back to a lowercased enum name and a bare product filename |
| Version baseline | `Clear()` resets to `0.1.0`, matching `AppVersion.Class` rather than the 1.2 release number |
| Snapshot flag | The menu's snapshot output is not persisted as `IsSnapshot = true`; see the boundary note above |
| Nullability | No `#nullable enable` in this file |

## Related documentation

- [AppVersion.md](AppVersion.md): transitions, rendering, parsing and JSON schema.
- [IVersion.md](IVersion.md): the version contract.
- [EditorPrefsKey.md](EditorPrefsKey.md): `APP_VERSION` and `COMPILE_TIME` constants.
- [EditorIO.md](EditorIO.md): log formatting and the Unity 6000.4+ requirement.
- [CHANGELOG.md](CHANGELOG.md): version history.
