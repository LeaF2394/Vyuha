# Editor Changelog

> The 1.0 entries were reconstructed from the surviving source and documentation snapshot; dates follow the original records. All entries were rewritten in English for **Editor 1.2**. Current version: **Editor 1.2**.

## File change overview

| File | 1.0 | 1.1 | 1.2 |
| --- | --- | --- | --- |
| `EditorIO.cs` | Added | Modified | Modified (gated to `UNITY_6000_4_OR_NEWER`, legacy palette removed) |
| `CompilationTime.cs` | Added | Modified | Unchanged |
| `EditorPrefsKey.cs` | Added | Unchanged | Modified (`APP_VERSION` added) |
| `BundleBuilder.cs` | — | Added | Unchanged |
| `IVersion.cs` | — | — | Added |
| `AppVersion.cs` | — | — | Added |
| `VersionControl.cs` | — | — | Added |
| `EditorIO.md` / `CompilationTime.md` / `EditorPrefsKey.md` | Added | Refreshed for 1.1 | Rewritten in English, refreshed for 1.2 |
| `BundleBuilder.md` | — | Added | Rewritten in English, refreshed for 1.2 |
| `IVersion.md` / `AppVersion.md` / `VersionControl.md` | — | — | Added (English) |
| `CHANGELOG.md` | Created (date only) | 1.0 / 1.1 bodies filled in | English rewrite + 1.2 entry |

---

## 1.0

Updated at `2026/11/29`

First usable release: editor logging, compilation timing and key-name constants.

### Added

- `EditorIO.cs`: static `TPF.Editor.EditorIO` with `Log(LogType type, string format, params object[] args)`.
    - Each entry combines a UTC millisecond timestamp (`HH:mm:ss.fff`, colored with `Color.gray4`), a level-colored `[LogType]` tag and a `string.Format` body, routed through `Debug.unityLogger.Log`.
    - `[HideInCallstack]` always applied; `[StringFormatMethod("format")]` and `using JetBrains.Annotations` were active only when `JETBRAIN_RIDER` was defined project-wide.
    - File-level `#nullable enable` present.
    - `UNITY_6000_4_OR_NEWER` exposed `ColorPalettes` (crimson / coral / deepPink / cornflowerBlue / orangeRed); older versions used `CompatibleColorPalettes` (red / yellow / blue). Both were get-only properties returning mutable dictionaries.
- `CompilationTime.cs`: `[InitializeOnLoad]` static class subscribing to `CompilationPipeline.compilationStarted` / `compilationFinished`.
    - Private `TimeRecord` (`Serial` + `Stopwatch? Watch`), `_records` dictionary and `_lock` mutex paired start and finish callbacks.
    - Compilation serial stored in `EditorPrefs`, incremented only on the normal completion branch; missing pairing and invalid timer branches logged `Warning` / `Error`.
    - Plain-text logs: `Compiler: Start #{0}`, `Compiler: Invalid Task #{0}`, `Compiler: Finish #{0}. DUR: {1:F2} s ({2:F3} ms)`; `REFERENCE MISSING` colored with `Color.crimson`.
    - File-level `#define JETBRAIN_RIDER` with no matching `#if`, so no practical effect.
- `EditorPrefsKey.cs`: `public const string COMPILE_TIME = nameof(COMPILE_TIME)`.
- API docs `EditorIO.md`, `CompilationTime.md`, `EditorPrefsKey.md`.
- `CHANGELOG.md`: created with the 1.0 date only.

### Known issues

- `EditorIO.cs` misspelled `CompatibleColorPalettes` as `CompatibleColorPalates` in the pre-6000.4 branch, so builds on older Unity versions failed to compile.

---

## 1.1

Updated at `2026/12/2`

Richer log display, a placeholder type, and refreshed documentation.

### Added

- `BundleBuilder.cs`: `TPF.Editor.BundleBuilder`, an empty `public class` with only a compiler-generated `public` parameterless constructor; instantiable, inheritable, side-effect free.
- `BundleBuilder.md`: API documentation for that type, recording the empty public surface.

### Changed

- `CompilationTime.cs`: rich-text compilation logs.
    - Serial `#N`, seconds and milliseconds wrapped in `<color=#RRGGBB>…</color>` with `Color.softYellow`; `REFERENCE MISSING` kept `Color.crimson`.
    - Format strings reuse the `{0}` color placeholder, shifting all parameter indices by one: 1.0 `{0}=serial` became 1.1 `{0}=color, {1}=serial, {2}=seconds, {3}=milliseconds`; the finish log repeats `{0}` four times with a single color computation.
    - Event subscriptions, `_records` / `_lock` pairing, `Stopwatch` handling and serial increment conditions were unchanged.
- `EditorIO.cs`:
    - Added a file-level `#define JETBRAIN_RIDER`, making `using JetBrains.Annotations;` and `[StringFormatMethod("format")]` unconditionally compiled in this file; `JetBrains.Annotations` became a real compile dependency.
    - Removed the file-level `#nullable enable` (no nullable annotations remain in the class).
    - Both palette mappings and the `Log` signature/output flow were unchanged.
- Docs: `EditorIO.md`, `CompilationTime.md`, `EditorPrefsKey.md` refreshed for 1.1; cross-references normalized; `CHANGELOG.md` filled in with 1.0 / 1.1 bodies.

### Unchanged

- `EditorPrefsKey.cs`: `COMPILE_TIME` definition and value unchanged.

### Known issues (carried over and newly recorded)

- The pre-6000.4 `CompatibleColorPalates` typo remained; Unity versions below 6000.4 could not compile.
- `Color.softYellow`, `Color.crimson`, `Color.gray4` and similar named colors are not built-in `UnityEngine.Color` members and must be supplied by the project.
- `Stopwatch?` / `TimeRecord?` in `CompilationTime.cs` lack a `#nullable enable` context and may trigger CS8632 warnings on C# 8+ (warnings only).
- The per-file `JETBRAIN_RIDER` definitions do not propagate across files.

---

## 1.2

Updated at `2026-12-02`

Adds a runtime version model, editor version/build menus, and a full English documentation set. **Minimum supported Unity version is now 6000.4.**

### Added

- `IVersion.cs` — `TPF.Core.Api.IVersion`: version contract with read-only `Major` / `Minor` / `Patch`, `Release()` / `Snapshot()` renderers, `Release(string)` / `Snapshot(string)` parsers and `Json()` / `Json(string)` round-tripping. Runtime-safe, no Unity dependencies.
- `AppVersion.cs` — `TPF.Core.AppVersion`: `[Serializable] readonly record struct` implementing `IVersion`.
    - Primary constructor `(int Major, int Minor, int Patch, bool IsSnapshot = false)` plus a convenience `(major, minor, isSnapshot)` constructor; static baseline `Class = new(0, 1, 0)`.
    - Renderers `Release()` → `X.Y.Z`, `Snapshot()` → `X.Y-SNAPSHOT-Z`, `ToString()` chosen by `IsSnapshot`.
    - Transitions `Build()`, `UpdateMinor()`, `UpdateMajor()`, `ToSnapshot()`, `ToRelease()` returning new values via `with`.
    - Parser accepts `X.Y`, `X.Y.Z` and `X.Y-SNAPSHOT-Z` (case-insensitive marker), rejects `SNAPSHOT` in release strings with `FormatException`, and validates digits with `NumberStyles.None` + `InvariantCulture`.
    - JSON via `System.Text.Json` and a private `VersionDto(int Major, int Minor, int Patch, bool Snapshot)`.
- `VersionControl.cs` — `TPF.Editor.VersionControl` and internal `VersionBuildController`:
    - `TPF/Update` menu: `Build`, `Major`, `Minor`, `Patch`, `Snapshot`, `Clear` (priorities 1–6).
    - Version state persisted as `AppVersion` JSON in `EditorPrefs`, rendered into `PlayerSettings.bundleVersion`.
    - Player builds written to `<project root>/Build/<product>/Versions/<version>-<platform>/`, with platform codes `64` / `8086` / `ANDROID` / `IOS`, target-specific output filenames, enabled-scenes-only input, `SaveOpenScenes()`, and success/failure reporting from `BuildReport.summary`.
- `EditorPrefsKey.APP_VERSION`: second `EditorPrefs` key constant, storing the serialized version state.
- Documentation: new English `IVersion.md`, `AppVersion.md`, `VersionControl.md`; all existing API docs rewritten in English and refreshed against 1.2 sources; this changelog and the commit/PR texts.

### Changed

- `EditorIO.cs`:
    - The entire `EditorIO` type is now inside `#if UNITY_6000_4_OR_NEWER`.
    - `CompatibleColorPalettes` and the legacy color-selection branch were removed; `Log` always uses `ColorPalettes[type]`.
    - This removes the `CompatibleColorPalates` typo by dropping the broken branch rather than fixing it — see Breaking changes.
    - `#define JETBRAIN_RIDER`, `[StringFormatMethod]`, `[HideInCallstack]`, the `Log` signature, timestamp/level-tag formatting and the `ColorPalettes` mapping are unchanged.
- `EditorPrefsKey.cs`: `APP_VERSION` added; `COMPILE_TIME` untouched.
- `CHANGELOG.md` and all API docs: English rewrite, 1.2 version labels, refreshed cross-references.

### Breaking changes

- Unity versions below **6000.4** no longer compile `TPF.Editor.EditorIO`. Because `CompilationTime` and `VersionControl` call `EditorIO.Log`, those files fail with missing-type errors as well. Projects on older Unity must upgrade or supply their own logging shim.
- `EditorIO.CompatibleColorPalettes` no longer exists in any configuration; code referencing it must use `ColorPalettes`.
- `AppVersion.Class` is the baseline `0.1.0`: `TPF/Update/Clear` resets `PlayerSettings.bundleVersion` to `0.1.0`, not to `1.2.0`.

### Unchanged

- `CompilationTime.cs`: identical to 1.1 (rich-text logs, serial rules).
- `BundleBuilder.cs`: identical to 1.1 (empty placeholder class).

### Behavior notes and known limitations

- The `Snapshot` menu writes `X.Y-SNAPSHOT-Z` to `bundleVersion`, but `Build()` only increments `Patch`; the persisted `IsSnapshot` flag is unchanged. Subsequent Major/Minor/Patch commands emit `Release()` regardless. `IsSnapshot` is a display/parser concern, not a persisted menu state.
- `AppVersion.Parse` quirk: with three numeric segments, a trailing `-SNAPSHOT-N` tail is parsed but overridden by the third segment (`1.2.3-SNAPSHOT-4` yields patch `3`). Prefer `X.Y-SNAPSHOT-Z`.
- Parsers return `IVersion`; `VersionControl` hard-casts to `AppVersion`, so alternative `IVersion` implementations are not supported by the menus.
- Invalid JSON under `APP_VERSION` raises `JsonException` / `FormatException`; no validation or recovery is performed.
- `COMPILE_TIME` and `APP_VERSION` are unprefixed global `EditorPrefs` keys and may collide with other modules.
- `VersionBuildController` uses `BuildOptions.None`, builds synchronously, and aborts with an error when Build Settings contains no enabled scenes; there is no custom build-option or scene-validation hook.
- Named colors (`Color.gray4`, `softYellow`, `crimson`, `coral`, `deepPink`, `cornflowerBlue`, `orangeRed`) must be provided by the project/Unity and accepted by `ColorUtility.ToHtmlStringRGB`.
- `CompilationTime.cs` still uses nullable annotations without `#nullable enable` (CS8632 warnings only).
- `System.Text.Json` must be available to the target profile for `AppVersion` serialization.
